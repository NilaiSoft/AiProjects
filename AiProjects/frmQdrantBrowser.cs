using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AiProjects
{
    /// <summary>
    /// A data browser for Qdrant, in the spirit of Qdrant's own web dashboard:
    ///  - collections on the side (with point counts),
    ///  - every point (chunk) in its own scrollable card with its payload and tags,
    ///  - search, paging, edit, add, delete (one or many), JSON view,
    ///  - the address of the local Qdrant server is a setting (saved in the SQLite settings table).
    /// The controls live in frmQdrantBrowser.Designer.cs; this file only holds the behaviour.
    /// Open it with:  new frmQdrantBrowser().Show(this);
    /// </summary>
    public partial class frmQdrantBrowser : Form
    {
        private QdrantAdminClient _client;
        private string _collection;
        private QdrantCollectionInfo _info;

        // _offsets[i] = the scroll offset that loads page i (page 0 = null).
        private readonly List<object> _offsets = new List<object> { null };
        private int _pageIndex;
        private object _nextOffset;
        private string _activeSearch = string.Empty;

        private readonly List<QdrantChunkCard> _cards = new List<QdrantChunkCard>();
        private readonly List<Label> _headerChips = new List<Label>();

        private int _loadVersion;
        private bool _busy;
        private bool _updatingList;
        private bool _updatingSelectAll;

        private readonly Font _listNameFont = new Font("Tahoma", 10.5F, FontStyle.Bold);
        private readonly Font _listSubFont = new Font("Tahoma", 8.75F);

        private QdrantService _qdrant;
        private OllamaEmbedding _embedding;
        private TextChunker _chunker;
        private KnowledgeIndexer _indexer;

        public frmQdrantBrowser()
        {
            InitializeComponent();

            txtQdrantUrl.Text = QdrantSettings.LoadUrl();
            cmbPageSize.SelectedIndex = 1; // 20

            UpdateSelectionUi();
            ApplyEnabledState();

            _qdrant = new QdrantService();

            _embedding = new OllamaEmbedding();

            _chunker = new TextChunker(1000, 150);

            _indexer = new KnowledgeIndexer(
    _chunker,
    _embedding,
    _qdrant);
        }

        // ------------------------------------------------------------------
        // Start / stop
        // ------------------------------------------------------------------

        protected override async void OnShown(EventArgs e)
        {
            base.OnShown(e);

            await ConnectAsync();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _loadVersion++;

            DisposeClient();

            base.OnFormClosed(e);
        }

        private void DisposeClient()
        {
            if (_client != null)
            {
                _client.Dispose();
                _client = null;
            }
        }

        // ------------------------------------------------------------------
        // Connection and collections
        // ------------------------------------------------------------------

        private async Task ConnectAsync()
        {
            _loadVersion++;

            SetBusy(true, "در حال اتصال به Qdrant...");

            DisposeClient();
            ClearCards();

            _collection = null;
            _info = null;
            ResetPaging();
            UpdateHeader();

            lstCollections.Items.Clear();
            ShowEmpty("در حال اتصال به Qdrant...");

            string target = null;

            try
            {
                string error;
                string url = QdrantSettings.TryNormalize(txtQdrantUrl.Text, out error);

                if (url == null) throw new Exception(error);

                _client = new QdrantAdminClient(url);

                string version = await _client.GetServerVersionAsync();
                List<string> names = await _client.ListCollectionNamesAsync();

                if (IsDisposed) return;

                var infos = new List<QdrantCollectionInfo>();

                foreach (string name in names)
                {
                    try
                    {
                        infos.Add(await _client.GetCollectionAsync(name));
                    }
                    catch (Exception)
                    {
                        infos.Add(new QdrantCollectionInfo { Name = name, Status = "unknown" });
                    }
                }

                if (IsDisposed) return;

                _updatingList = true;
                lstCollections.BeginUpdate();

                foreach (QdrantCollectionInfo item in infos) lstCollections.Items.Add(item);

                int preferred = infos.FindIndex(i => i.Name == "knowledge_base");

                if (preferred < 0 && infos.Count > 0) preferred = 0;

                if (preferred >= 0)
                {
                    lstCollections.SelectedIndex = preferred;
                    target = infos[preferred].Name;
                }

                lstCollections.EndUpdate();
                _updatingList = false;

                SetConnection(true,
                    "Qdrant " + (string.IsNullOrEmpty(version) ? string.Empty : version + "  ·  ") +
                    infos.Count + " کالکشن\r\n" + url);

                if (target == null)
                    ShowEmpty("هیچ کالکشنی روی این سرور وجود ندارد.\r\nابتدا از برنامه اسناد را Index کنید.");
            }
            catch (Exception ex)
            {
                _updatingList = false;

                if (IsDisposed) return;

                SetConnection(false, ex.Message);
                ShowEmpty("اتصال به Qdrant برقرار نشد.\r\n\r\nآدرس را در پایین فهرست کناری بررسی کنید\r\nو مطمئن شوید Qdrant روشن است.");
            }
            finally
            {
                if (!IsDisposed) SetBusy(false, string.Empty);
            }

            if (target != null && !IsDisposed)
                await LoadCollectionAsync(target);
        }

        private async Task LoadCollectionAsync(string name)
        {
            if (_client == null) return;

            _collection = name;
            _info = null;

            txtSearch.Clear();
            _activeSearch = string.Empty;
            ResetPaging();

            SetBusy(true, "در حال خواندن کالکشن...");

            try
            {
                _info = await _client.GetCollectionAsync(name);
            }
            catch (Exception ex)
            {
                if (IsDisposed) return;

                SetBusy(false, string.Empty);
                ClearCards();
                UpdateHeader();
                ShowEmpty("خواندن کالکشن ممکن نشد:\r\n" + ex.Message);
                return;
            }

            if (IsDisposed) return;

            UpdateHeader();

            await LoadPageAsync(null);
        }

        private async Task RefreshInfoAsync()
        {
            if (_client == null || _collection == null) return;

            try
            {
                QdrantCollectionInfo fresh = await _client.GetCollectionAsync(_collection);

                if (IsDisposed) return;

                _info = fresh;

                _updatingList = true;

                for (int i = 0; i < lstCollections.Items.Count; i++)
                {
                    var item = lstCollections.Items[i] as QdrantCollectionInfo;

                    if (item != null && item.Name == fresh.Name)
                    {
                        lstCollections.Items[i] = fresh;
                        lstCollections.SelectedIndex = i;
                        break;
                    }
                }

                _updatingList = false;

                UpdateHeader();
            }
            catch (Exception)
            {
                _updatingList = false;
            }
        }

        // ------------------------------------------------------------------
        // Points (cards)
        // ------------------------------------------------------------------

        private async Task LoadPageAsync(string doneMessage)
        {
            if (_client == null || _collection == null) return;

            int version = ++_loadVersion;

            SetBusy(true, "در حال بارگذاری چانک‌ها...");

            try
            {
                QdrantPage page = await _client.ScrollAsync(
                    _collection, PageSize(), _offsets[_pageIndex], _activeSearch);

                if (version != _loadVersion || IsDisposed) return;

                _nextOffset = page.NextOffset;

                BuildCards(page.Points);
                UpdatePager(page.Points.Count);
            }
            catch (Exception ex)
            {
                if (version != _loadVersion || IsDisposed) return;

                _nextOffset = null;
                ClearCards();
                UpdatePager(0);
                ShowEmpty("خطا در خواندن چانک‌ها:\r\n" + ex.Message);
            }
            finally
            {
                if (version == _loadVersion && !IsDisposed) SetBusy(false, doneMessage);
            }
        }

        private void BuildCards(List<QdrantPointInfo> points)
        {
            ClearCards();

            if (points.Count == 0)
            {
                ShowEmpty(_activeSearch.Length > 0
                    ? "چانکی با این جستجو پیدا نشد."
                    : "این کالکشن چانکی ندارد.");
                return;
            }

            lblEmpty.Visible = false;
            flowChunks.Visible = true;

            flowChunks.SuspendLayout();

            int width = CardWidth();

            foreach (QdrantPointInfo point in points)
            {
                var card = new QdrantChunkCard(point);

                card.ApplyWidth(width);
                card.EditRequested += async (s, e) => await EditCardAsync(card);
                card.DeleteRequested += async (s, e) => await DeleteCardsAsync(new List<QdrantChunkCard> { card });
                card.JsonRequested += async (s, e) => await ShowJsonAsync(card);
                card.SelectionChanged += (s, e) => UpdateSelectionUi();

                _cards.Add(card);
                flowChunks.Controls.Add(card);
            }

            flowChunks.ResumeLayout(true);
            flowChunks.AutoScrollPosition = new Point(0, 0);

            // The scroll bar may have appeared: fit the cards to the real width.
            BeginInvoke(new Action(ResizeCards));

            UpdateSelectionUi();
        }

        private void ClearCards()
        {
            flowChunks.SuspendLayout();

            foreach (QdrantChunkCard card in _cards)
            {
                flowChunks.Controls.Remove(card);
                card.Dispose();
            }

            _cards.Clear();

            flowChunks.ResumeLayout(true);

            UpdateSelectionUi();
        }

        private int CardWidth()
        {
            return Math.Max(320, flowChunks.ClientSize.Width - flowChunks.Padding.Horizontal);
        }

        private void ResizeCards()
        {
            if (IsDisposed || _cards.Count == 0) return;

            int width = CardWidth();

            flowChunks.SuspendLayout();

            foreach (QdrantChunkCard card in _cards)
            {
                if (card.Width != width) card.ApplyWidth(width);
            }

            flowChunks.ResumeLayout(true);
        }

        private void ShowEmpty(string text)
        {
            lblEmpty.Text = text;
            lblEmpty.Visible = true;
            flowChunks.Visible = false;
        }

        // ------------------------------------------------------------------
        // Card actions
        // ------------------------------------------------------------------

        private async Task EditCardAsync(QdrantChunkCard card)
        {
            if (_busy || _client == null) return;

            using (var editor = new frmQdrantPointEditor(
                _client, _collection, card.Data, _info != null ? _info.VectorSize : 0))
            {
                if (editor.ShowDialog(this) != DialogResult.OK) return;
            }

            await AfterChangeAsync("✔ تغییرات چانک ذخیره شد.");
        }

        private async Task AddChunkAsync()
        {
            if (_busy || _client == null || _collection == null) return;

            string newId;

            using (var editor = new frmQdrantPointEditor(
                _client, _collection, null, _info != null ? _info.VectorSize : 0))
            {
                if (editor.ShowDialog(this) != DialogResult.OK) return;

                newId = editor.SavedId;
            }

            // Show the new chunk: filter by its id.
            txtSearch.Text = newId;
            _activeSearch = newId;
            ResetPaging();

            await AfterChangeAsync("✔ چانک جدید افزوده شد (با شناسهٔ آن فیلتر شده است؛ برای دیدن همه، ✕ را بزنید).");
        }

        private async Task DeleteCardsAsync(List<QdrantChunkCard> targets)
        {
            if (_busy || _client == null || targets.Count == 0) return;

            string question;

            if (targets.Count == 1)
            {
                string content = targets[0].Data.GetText("content").Replace("\r", " ").Replace("\n", " ");

                if (content.Length > 140) content = content.Substring(0, 140) + "…";

                question = "این چانک برای همیشه حذف شود؟\r\n\r\n«" + content + "»\r\n\r\nID: " + targets[0].Data.IdText;
            }
            else
            {
                question = targets.Count + " چانک انتخاب‌شده برای همیشه حذف شود؟";
            }

            if (Ask(question, "حذف چانک") != DialogResult.Yes) return;

            bool wholePage = targets.Count == _cards.Count;

            try
            {
                SetBusy(true, "در حال حذف...");

                await _client.DeletePointsAsync(_collection, targets.Select(c => c.Data.Id).ToList());
            }
            catch (Exception ex)
            {
                if (IsDisposed) return;

                SetBusy(false, string.Empty);
                ShowError("حذف انجام نشد:\r\n\r\n" + ex.Message);
                return;
            }

            if (IsDisposed) return;

            // Deleted the whole last page: step back one page.
            if (wholePage && _pageIndex > 0)
            {
                _offsets.RemoveAt(_pageIndex);
                _pageIndex--;
            }

            await AfterChangeAsync("✔ " + targets.Count + " چانک حذف شد.");
        }

        private async Task ShowJsonAsync(QdrantChunkCard card)
        {
            if (_busy || _client == null) return;

            QdrantPointInfo point;

            try
            {
                SetBusy(true, "در حال خواندن چانک...");

                point = await _client.GetPointAsync(_collection, card.Data.Id, true);
            }
            catch (Exception ex)
            {
                if (IsDisposed) return;

                SetBusy(false, string.Empty);
                ShowError(ex.Message);
                return;
            }

            if (IsDisposed) return;

            SetBusy(false, string.Empty);

            using (var viewer = new frmQdrantJsonView(_collection, point))
                viewer.ShowDialog(this);
        }

        private async Task AfterChangeAsync(string message)
        {
            await RefreshInfoAsync();

            if (IsDisposed) return;

            await LoadPageAsync(message);
        }

        // ------------------------------------------------------------------
        // Toolbar, pager, sidebar events (wired in the designer file)
        // ------------------------------------------------------------------

        private async void lstCollections_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_updatingList || _busy) return;

            var item = lstCollections.SelectedItem as QdrantCollectionInfo;

            if (item == null || item.Name == _collection) return;

            await LoadCollectionAsync(item.Name);
        }

        private async void btnConnect_Click(object sender, EventArgs e)
        {
            string error;
            string url = QdrantSettings.TryNormalize(txtQdrantUrl.Text, out error);

            if (url == null)
            {
                ShowError(error);
                return;
            }

            try
            {
                QdrantSettings.SaveUrl(url);
            }
            catch (Exception ex)
            {
                ShowError("ذخیرهٔ آدرس انجام نشد:\r\n" + ex.Message);
            }

            txtQdrantUrl.Text = url;

            await ConnectAsync();
        }

        private void txtQdrantUrl_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnConnect.PerformClick();
            }
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            await RefreshInfoAsync();

            if (!IsDisposed) await LoadPageAsync(string.Empty);
        }

        private async void btnSearch_Click(object sender, EventArgs e)
        {
            await RunSearchAsync();
        }

        private async void btnClearSearch_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();

            await RunSearchAsync();
        }

        private async void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;

                await RunSearchAsync();
            }
        }

        private async Task RunSearchAsync()
        {
            if (_busy || _client == null || _collection == null) return;

            _activeSearch = txtSearch.Text.Trim();
            ResetPaging();

            await LoadPageAsync(string.Empty);
        }

        private async void cmbPageSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_client == null || _collection == null || _busy) return;

            ResetPaging();

            await LoadPageAsync(string.Empty);
        }

        private async void btnPrev_Click(object sender, EventArgs e)
        {
            if (_busy || _pageIndex <= 0) return;

            _offsets.RemoveAt(_pageIndex);
            _pageIndex--;

            await LoadPageAsync(string.Empty);
        }

        private async void btnNext_Click(object sender, EventArgs e)
        {
            if (_busy || _nextOffset == null) return;

            _pageIndex++;

            if (_offsets.Count > _pageIndex) _offsets.RemoveRange(_pageIndex, _offsets.Count - _pageIndex);

            _offsets.Add(_nextOffset);

            await LoadPageAsync(string.Empty);
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            await AddChunkAsync();
        }

        private async void btnDeleteSelected_Click(object sender, EventArgs e)
        {
            await DeleteCardsAsync(_cards.Where(c => c.Selected).ToList());
        }

        private void chkSelectAll_CheckedChanged(object sender, EventArgs e)
        {
            if (_updatingSelectAll) return;

            foreach (QdrantChunkCard card in _cards) card.Selected = chkSelectAll.Checked;
        }

        private void flowChunks_SizeChanged(object sender, EventArgs e)
        {
            ResizeCards();
        }

        private void pnlChips_Resize(object sender, EventArgs e)
        {
            QdrantUi.LayoutChips(_headerChips, 20, pnlChips.Width - 20, 6);
        }

        // ------------------------------------------------------------------
        // Header, pager, state
        // ------------------------------------------------------------------

        private void ResetPaging()
        {
            _offsets.Clear();
            _offsets.Add(null);
            _pageIndex = 0;
            _nextOffset = null;
        }

        private int PageSize()
        {
            int size;

            return int.TryParse(Convert.ToString(cmbPageSize.SelectedItem), out size) ? size : 20;
        }

        private void UpdateHeader()
        {
            lblCollectionName.Text = _collection ?? "کالکشنی انتخاب نشده";

            foreach (Label chip in _headerChips)
            {
                pnlChips.Controls.Remove(chip);
                chip.Dispose();
            }

            _headerChips.Clear();

            if (_info != null)
            {
                Font font = new Font("Tahoma", 8.75F);

                _headerChips.Add(QdrantUi.MakeChip(
                    "تعداد چانک: " + (_info.PointsCount >= 0
                        ? _info.PointsCount.ToString("N0", CultureInfo.InvariantCulture) : "؟"),
                    QdrantUi.ChipBack, QdrantUi.ChipText, font));

                if (_info.VectorSize > 0)
                    _headerChips.Add(QdrantUi.MakeChip("بُعد بردار: " + _info.VectorSize,
                        QdrantUi.ChipBack, QdrantUi.ChipText, font));

                if (_info.Distance.Length > 0)
                    _headerChips.Add(QdrantUi.MakeChip("Distance: " + _info.Distance,
                        QdrantUi.ChipBack, QdrantUi.ChipText, font));

                if (_info.Status.Length > 0)
                {
                    bool green = string.Equals(_info.Status, "green", StringComparison.OrdinalIgnoreCase);

                    _headerChips.Add(QdrantUi.MakeChip("وضعیت: " + _info.Status,
                        green ? Color.FromArgb(220, 252, 231) : Color.FromArgb(254, 243, 199),
                        green ? Color.FromArgb(21, 128, 61) : Color.FromArgb(146, 80, 10), font));
                }
            }

            foreach (Label chip in _headerChips) pnlChips.Controls.Add(chip);

            QdrantUi.LayoutChips(_headerChips, 20, pnlChips.Width - 20, 6);
        }

        private void UpdatePager(int shownCount)
        {
            int size = PageSize();
            int start = _pageIndex * size;

            string text = "صفحهٔ " + (_pageIndex + 1);

            bool totalKnown = _activeSearch.Length == 0 && _info != null && _info.PointsCount >= 0;

            if (totalKnown)
            {
                long pages = Math.Max(1, (_info.PointsCount + size - 1) / size);
                text += " از " + pages;
            }

            if (shownCount > 0)
            {
                text += "   ·   نمایش " + (start + 1) + " تا " + (start + shownCount);

                if (totalKnown) text += " از " + _info.PointsCount.ToString("N0", CultureInfo.InvariantCulture);
                else if (_activeSearch.Length > 0) text += "   ·   نتایج جستجو";
            }

            lblPageInfo.Text = text;
        }

        private void UpdateSelectionUi()
        {
            int selected = _cards.Count(c => c.Selected);

            btnDeleteSelected.Text = "حذف انتخاب‌شده‌ها (" + selected + ")";
            btnDeleteSelected.Enabled = selected > 0 && !_busy;

            _updatingSelectAll = true;
            //chkSelectAll.Checked = _cards.Count > 0 && selected == _cards.Count;
            _updatingSelectAll = false;
        }

        private async Task btnIndexDocument_Click()
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = "Documents|*.txt;*.docx";
                dialog.Multiselect = true;
                dialog.Title = "انتخاب اسناد برای ایندکس";

                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                DialogResult result = MessageBox.Show("برای بازسازی اطلاعات اطمینان دارید؟", "بازسازی اطلاعات"
                    , MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (
                    result !=
                    DialogResult.Yes)
                {
                    return;
                }

                // Unchanged files are skipped; hold Shift while clicking to index them anyway.
                bool forceIndex = (Control.ModifierKeys & Keys.Shift) == Keys.Shift;
                _indexer.ResetStats();

                BtnRebuildVectors.Enabled = false;
                int processedFiles = 0;
                try
                {
                    int totalChunks = 0;

                    foreach (string file in dialog.FileNames)
                    {
                        string fileName = Path.GetFileName(file);

                        lblStatus.Text = "● در حال Index کردن: "
                            + fileName + "\r\n"
                            + processedFiles
                            + " از "
                            + dialog.FileNames.Length;

                        lblStatus.Refresh();

                        int count = await _indexer.IndexFileAsync(file, forceIndex);

                        processedFiles++;
                        lblStatus.Text = "● در حال Index کردن: "
                            + fileName + "\r\n"
                            + processedFiles
                            + " از "
                            + dialog.FileNames.Length;

                        lblStatus.Refresh();

                        totalChunks += count;
                    }

                    MessageBox.Show(Owner == null ? this : Owner,
                        "ایندکس با موفقیت انجام شد.\n\n" +
                        "تعداد فایل‌ها: " + dialog.FileNames.Length + "\n" +
                        "فایل‌های بدون تغییر (رد شد): " + _indexer.SkippedFiles + "\n" +
                        "قطعات جدید امبد‌شده: " + _indexer.EmbeddedChunks +
                        (_indexer.ReusedChunks > 0 ? "  |  قطعات بازاستفاده‌شده: " + _indexer.ReusedChunks : "") + "\n" +
                        "تعداد قطعات ذخیره‌شده: " + totalChunks +
                        (_indexer.SkippedFiles == dialog.FileNames.Length
                            ? "\n\nهمهٔ فایل‌ها بدون تغییر بودند. برای ایندکس اجباری هنگام کلیک Shift را نگه دارید."
                            : string.Empty),
                        "Index Completed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        ex.ToString(),
                        "Index Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
                finally
                {
                    await RefreshInfoAsync();

                    if (!IsDisposed) await LoadPageAsync(string.Empty);

                    BtnRebuildVectors.Enabled = true;
                }
            }
        }

        private void SetBusy(bool busy, string message)
        {
            _busy = busy;

            UseWaitCursor = busy;
            lblStatus.Text = message ?? string.Empty;

            ApplyEnabledState();
        }

        private void ApplyEnabledState()
        {
            bool ready = !_busy && _client != null && _collection != null;

            txtSearch.Enabled = ready;
            btnSearch.Enabled = ready;
            btnClearSearch.Enabled = ready;
            btnRefresh.Enabled = ready;
            cmbPageSize.Enabled = ready;
            chkSelectAll.Enabled = ready && _cards.Count > 0;
            btnAdd.Enabled = ready;
            btnPrev.Enabled = ready && _pageIndex > 0;
            btnNext.Enabled = ready && _nextOffset != null;

            lstCollections.Enabled = !_busy;
            btnConnect.Enabled = !_busy;
            txtQdrantUrl.Enabled = !_busy;

            btnDeleteSelected.Enabled = ready && _cards.Any(c => c.Selected);
        }

        private void SetConnection(bool ok, string text)
        {
            lblConnStatus.ForeColor = ok ? Color.FromArgb(74, 222, 128) : Color.FromArgb(248, 113, 113);
            lblConnStatus.Text = (ok ? "● متصل" : "● قطع") + "\r\n" + text;
        }

        // ------------------------------------------------------------------
        // Owner-drawn collection list
        // ------------------------------------------------------------------

        private void lstCollections_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;

            var info = lstCollections.Items[e.Index] as QdrantCollectionInfo;

            if (info == null) return;

            bool selected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;

            using (var back = new SolidBrush(selected ? QdrantUi.NavySelected : QdrantUi.Navy))
                e.Graphics.FillRectangle(back, e.Bounds);

            if (selected)
            {
                using (var bar = new SolidBrush(QdrantUi.Accent))
                    e.Graphics.FillRectangle(bar, e.Bounds.Right - 4, e.Bounds.Y, 4, e.Bounds.Height);
            }

            // status dot (left side)
            Color dot = string.Equals(info.Status, "green", StringComparison.OrdinalIgnoreCase)
                ? Color.FromArgb(74, 222, 128)
                : Color.FromArgb(251, 191, 36);

            using (var dotBrush = new SolidBrush(dot))
                e.Graphics.FillEllipse(dotBrush, e.Bounds.X + 16, e.Bounds.Y + e.Bounds.Height / 2 - 5, 10, 10);

            var nameRect = new Rectangle(e.Bounds.X + 36, e.Bounds.Y + 9, e.Bounds.Width - 56, 24);
            var subRect = new Rectangle(e.Bounds.X + 36, e.Bounds.Y + 33, e.Bounds.Width - 56, 20);

            const TextFormatFlags flags =
                TextFormatFlags.Right | TextFormatFlags.RightToLeft |
                TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix;

            TextRenderer.DrawText(e.Graphics, info.Name, _listNameFont, nameRect, Color.White, flags);

            string sub = (info.PointsCount >= 0
                ? info.PointsCount.ToString("N0", CultureInfo.InvariantCulture) + " چانک"
                : "—") + (info.VectorSize > 0 ? "  ·  بُعد " + info.VectorSize : string.Empty);

            TextRenderer.DrawText(e.Graphics, sub, _listSubFont, subRect, Color.FromArgb(150, 160, 185), flags);
        }

        // ------------------------------------------------------------------
        // Messages
        // ------------------------------------------------------------------

        private DialogResult Ask(string text, string title)
        {
            return MessageBox.Show(this, text, title, MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
        }

        private void ShowError(string text)
        {
            MessageBox.Show(this, text, "Qdrant", MessageBoxButtons.OK, MessageBoxIcon.Error,
                MessageBoxDefaultButton.Button1, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
        }

        private async void btnIndexDocument_Click(object sender, EventArgs e)
        {
            await btnIndexDocument_Click();
        }
    }
}
