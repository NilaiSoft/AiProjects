using System;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AiProjects
{
    /// <summary>
    /// Manages the list of language models (address + model name + optional API key)
    /// and chooses the one that answers. Nothing is hardcoded: add any number of models.
    ///   - API type OpenAI-compatible = the address is used exactly as typed (any path).
    ///   - API type Ollama = "/api/chat" is added to the address.
    ///   - API key empty = the model needs no key.
    /// Open it with:  using (var f = new frmLlmSettings()) { f.ShowDialog(this); }
    /// </summary>
    public class frmLlmSettings : Form
    {
        private readonly LlmSettings _settings = LlmSettings.Load();

        private readonly ListBox _list = new ListBox();
        private readonly Button _btnAdd = new Button();
        private readonly Button _btnDelete = new Button();
        private readonly Button _btnActivate = new Button();

        private readonly TextBox _txtName = new TextBox();
        private readonly TextBox _txtUrl = new TextBox();
        private readonly ComboBox _cmbType = new ComboBox();
        private readonly ComboBox _cmbModel = new ComboBox();
        private readonly Button _btnLoadModels = new Button();
        private readonly TextBox _txtKey = new TextBox();
        private readonly CheckBox _chkShowKey = new CheckBox();
        private readonly Label _lblKind = new Label();

        private readonly Label _lblNote = new Label();
        private readonly Label _lblStatus = new Label();
        private readonly Button _btnTest = new Button();
        private readonly Button _btnSave = new Button();
        private readonly Button _btnClose = new Button();

        private bool _loading;
        private bool _busy;

        public frmLlmSettings()
        {
            BuildUi();
            RefreshList();

            if (_list.Items.Count > 0)
            {
                int active = _settings.Models.FindIndex(m => m.Id == _settings.ActiveId);
                _list.SelectedIndex = active >= 0 ? active : 0;
            }

            LoadSelectedIntoFields();
            UpdateEnabledState();
        }

        // ------------------------------------------------------------------
        // UI construction (no designer file)
        // ------------------------------------------------------------------

        private void BuildUi()
        {
            Text = "مدل‌های زبانی";
            Font = new Font("Tahoma", 9F);
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(760, 500);

            // --- list of models (right side in RTL) ---
            var lblList = new Label { Text = "لیست مدل‌ها (✓ = مدل فعال)", AutoSize = false };
            lblList.SetBounds(520, 10, 230, 22);

            _list.FormattingEnabled = true;
            _list.SetBounds(520, 34, 230, 300);
            _list.Format += (s, e) =>
            {
                var entry = e.ListItem as LlmModelEntry;

                if (entry != null)
                    e.Value = (entry.Id == _settings.ActiveId ? "✓ " : "") + entry.DisplayName;
            };
            _list.SelectedIndexChanged += (s, e) => LoadSelectedIntoFields();

            _btnAdd.Text = "افزودن";
            _btnAdd.SetBounds(660, 340, 90, 28);
            _btnAdd.Click += (s, e) => AddEntry();

            _btnDelete.Text = "حذف";
            _btnDelete.SetBounds(564, 340, 90, 28);
            _btnDelete.Click += (s, e) => DeleteEntry();

            _btnActivate.Text = "فعال‌سازی";
            _btnActivate.SetBounds(520, 374, 230, 28);
            _btnActivate.Click += (s, e) => ToggleActive();

            // --- editor (left side) ---
            AddLabel("عنوان (اختیاری)", 34);
            _txtName.SetBounds(20, 54, 480, 24);
            _txtName.TextChanged += (s, e) => ApplyFields();

            AddLabel("آدرس (URL)", 88);
            ConfigureLtr(_txtUrl, 20, 108, 480);
            _txtUrl.TextChanged += (s, e) => { ApplyFields(); UpdateKind(); };

            AddLabel("نوع API", 142);
            _cmbType.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbType.RightToLeft = RightToLeft.No;
            _cmbType.Items.Add("Ollama (آدرس + /api/chat)");
            _cmbType.Items.Add("سازگار با OpenAI (آدرس دقیقاً همان‌طور که وارد شد)");
            _cmbType.SelectedIndex = 0;
            _cmbType.SetBounds(20, 162, 480, 24);
            _cmbType.SelectedIndexChanged += (s, e) => { ApplyFields(); UpdateKind(); };

            AddLabel("نام مدل", 196);
            _cmbModel.DropDownStyle = ComboBoxStyle.DropDown;
            _cmbModel.RightToLeft = RightToLeft.No;
            _cmbModel.SetBounds(150, 216, 350, 24);
            _cmbModel.TextChanged += (s, e) => ApplyFields();

            _btnLoadModels.Text = "لیست Ollama";
            _btnLoadModels.SetBounds(20, 215, 124, 26);
            _btnLoadModels.Click += async (s, e) => await LoadOllamaModelsAsync();

            AddLabel("کلید API (خالی = مدل کلید نمی‌خواهد)", 250);
            ConfigureLtr(_txtKey, 20, 270, 480);
            _txtKey.UseSystemPasswordChar = true;
            _txtKey.TextChanged += (s, e) => ApplyFields();

            _chkShowKey.Text = "نمایش کلید";
            _chkShowKey.SetBounds(300, 298, 200, 24);
            _chkShowKey.CheckedChanged += (s, e) =>
                _txtKey.UseSystemPasswordChar = !_chkShowKey.Checked;

            _lblKind.ForeColor = SystemColors.GrayText;
            _lblKind.AutoSize = false;
            _lblKind.SetBounds(20, 326, 480, 22);

            _lblNote.Text =
                "توجه: اگر مدل روی سرور خارجی (مثل OpenRouter) باشد، متن سؤال و بخش‌های بازیابی‌شدهٔ اسناد به آن سرور ارسال می‌شود. " +
                "کلیدها با Windows DPAPI (مخصوص همین کاربر ویندوز) رمزنگاری و در دیتابیس SQLite برنامه (جدول LlmModelSettings) ذخیره می‌شوند. " +
                "اگر مدل فعالی نباشد، برنامه مثل قبل کار می‌کند.";
            _lblNote.ForeColor = Color.Firebrick;
            _lblNote.SetBounds(20, 412, 730, 36);

            _lblStatus.AutoSize = false;
            _lblStatus.SetBounds(20, 352, 480, 54);

            // --- buttons ---
            _btnSave.Text = "ذخیره";
            _btnSave.SetBounds(640, 458, 110, 30);
            _btnSave.Click += (s, e) => SaveAndClose();

            _btnTest.Text = "تست اتصال";
            _btnTest.SetBounds(500, 458, 130, 30);
            _btnTest.Click += async (s, e) => await TestConnectionAsync();

            _btnClose.Text = "بستن";
            _btnClose.SetBounds(400, 458, 90, 30);
            _btnClose.DialogResult = DialogResult.Cancel;

            AcceptButton = _btnSave;
            CancelButton = _btnClose;

            Controls.AddRange(new Control[]
            {
                lblList, _list, _btnAdd, _btnDelete, _btnActivate,
                _txtName, _txtUrl, _cmbType, _cmbModel, _btnLoadModels, _txtKey, _chkShowKey,
                _lblKind, _lblStatus, _lblNote, _btnSave, _btnTest, _btnClose
            });
        }

        private void AddLabel(string text, int top)
        {
            var label = new Label { Text = text, AutoSize = false };
            label.SetBounds(20, top, 480, 20);
            Controls.Add(label);
        }

        // URLs, model names and keys are Latin text: keep them left-to-right.
        private static void ConfigureLtr(TextBox box, int left, int top, int width)
        {
            box.RightToLeft = RightToLeft.No;
            box.TextAlign = HorizontalAlignment.Left;
            box.SetBounds(left, top, width, 24);
        }

        // ------------------------------------------------------------------
        // List <-> fields
        // ------------------------------------------------------------------

        private LlmModelEntry Selected
        {
            get { return _list.SelectedItem as LlmModelEntry; }
        }

        private void RefreshList()
        {
            int selected = _list.SelectedIndex;

            _list.BeginUpdate();
            _list.Items.Clear();

            foreach (LlmModelEntry entry in _settings.Models)
                _list.Items.Add(entry);

            if (selected >= 0 && selected < _list.Items.Count)
                _list.SelectedIndex = selected;

            _list.EndUpdate();
        }

        private void RefreshListItem()
        {
            int index = _list.SelectedIndex;

            if (index < 0) return;

            _loading = true;
            _list.Items[index] = _list.Items[index]; // forces the text to be redrawn
            _list.SelectedIndex = index;
            _loading = false;
        }

        private void LoadSelectedIntoFields()
        {
            if (_loading) return;

            _loading = true;

            LlmModelEntry entry = Selected;

            _txtName.Text = entry == null ? string.Empty : entry.Name;
            _txtUrl.Text = entry == null ? string.Empty : entry.Url;
            _cmbType.SelectedIndex = entry != null && entry.IsOpenAiCompatible ? 1 : 0;
            _cmbModel.Text = entry == null ? string.Empty : entry.Model;
            _txtKey.Text = entry == null ? string.Empty : entry.ApiKey;

            _loading = false;

            UpdateKind();
            UpdateEnabledState();
        }

        private void ApplyFields()
        {
            if (_loading) return;

            LlmModelEntry entry = Selected;

            if (entry == null) return;

            entry.Name = _txtName.Text.Trim();
            entry.Url = _txtUrl.Text.Trim();
            entry.ApiType = _cmbType.SelectedIndex == 1 ? LlmApiType.OpenAiCompatible : LlmApiType.Ollama;
            entry.Model = _cmbModel.Text.Trim();
            entry.ApiKey = _txtKey.Text.Trim();

            RefreshListItem();
        }

        private void UpdateKind()
        {
            LlmModelEntry entry = Selected;

            if (entry == null)
            {
                _lblKind.Text = string.Empty;
                return;
            }

            _lblKind.Text =
                (entry.HasApiKey ? "با کلید API" : "بدون کلید") +
                " — آدرس نهایی: " +
                (entry.IsOpenAiCompatible
                    ? (entry.Url ?? string.Empty)
                    : LlmSettings.OllamaBaseUrl(entry.Url) + "/api/chat");
        }

        private void UpdateEnabledState()
        {
            bool free = !_busy;
            bool has = Selected != null;

            _list.Enabled = free;
            _btnAdd.Enabled = free;
            _btnDelete.Enabled = free && has;
            _btnActivate.Enabled = free && has;

            _txtName.Enabled = free && has;
            _txtUrl.Enabled = free && has;
            _cmbType.Enabled = free && has;
            _cmbModel.Enabled = free && has;
            _btnLoadModels.Enabled = free && has;
            _txtKey.Enabled = free && has;
            _chkShowKey.Enabled = free && has;

            _btnTest.Enabled = free && has;
            _btnSave.Enabled = free;

            _btnActivate.Text = has && Selected.Id == _settings.ActiveId
                ? "غیرفعال کردن (بازگشت به حالت قبلی برنامه)"
                : "فعال‌سازی این مدل";
        }

        private void SetBusy(bool busy)
        {
            _busy = busy;
            UseWaitCursor = busy;
            UpdateEnabledState();
        }

        private void ShowStatus(string text, bool isError)
        {
            _lblStatus.ForeColor = isError ? Color.Firebrick : Color.SeaGreen;
            _lblStatus.Text = text;
        }

        // ------------------------------------------------------------------
        // Actions
        // ------------------------------------------------------------------

        private void AddEntry()
        {
            var entry = new LlmModelEntry();

            _settings.Models.Add(entry);
            RefreshList();
            _list.SelectedIndex = _list.Items.Count - 1;
            _txtUrl.Focus();
            ShowStatus("مدل جدید اضافه شد؛ آدرس و نام مدل را وارد کنید.", false);
        }

        private void DeleteEntry()
        {
            LlmModelEntry entry = Selected;

            if (entry == null) return;

            if (MessageBox.Show(
                    "«" + entry.DisplayName + "» حذف شود؟",
                    Text,
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button2,
                    MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign) != DialogResult.Yes)
                return;

            int index = _list.SelectedIndex;

            if (entry.Id == _settings.ActiveId) _settings.ActiveId = string.Empty;

            _settings.Models.Remove(entry);

            _loading = true;
            RefreshList();
            _loading = false;

            if (_list.Items.Count > 0)
                _list.SelectedIndex = Math.Min(index, _list.Items.Count - 1);

            LoadSelectedIntoFields();
        }

        private void ToggleActive()
        {
            LlmModelEntry entry = Selected;

            if (entry == null) return;

            if (entry.Id == _settings.ActiveId)
            {
                _settings.ActiveId = string.Empty;
                ShowStatus("هیچ مدلی فعال نیست؛ برنامه مثل قبل کار می‌کند.", false);
            }
            else
            {
                string error = entry.Validate();

                if (error != null)
                {
                    ShowStatus(error, true);
                    return;
                }

                _settings.ActiveId = entry.Id;
                ShowStatus("«" + entry.DisplayName + "» فعال شد. برای اعمال، «ذخیره» را بزنید.", false);
            }

            RefreshListItem();
            UpdateEnabledState();
        }

        private void SaveAndClose()
        {
            // Every entry must be usable, otherwise a half-filled line would break the questions.
            foreach (LlmModelEntry entry in _settings.Models)
            {
                string error = entry.Validate();

                if (error != null)
                {
                    _list.SelectedItem = entry;
                    ShowStatus("«" + entry.DisplayName + "»: " + error, true);
                    return;
                }
            }

            try
            {
                _settings.Save();
            }
            catch (Exception ex)
            {
                ShowStatus("ذخیره‌سازی ناموفق بود: " + ex.Message, true);
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private async Task TestConnectionAsync()
        {
            LlmModelEntry entry = Selected;

            if (entry == null) return;

            string error = entry.Validate();

            if (error != null)
            {
                ShowStatus(error, true);
                return;
            }

            SetBusy(true);
            ShowStatus("در حال تست اتصال…", false);

            var watch = Stopwatch.StartNew();

            try
            {
                string reply = await LlmChatClient.TestAsync(entry);

                watch.Stop();

                ShowStatus(
                    "اتصال برقرار است (" +
                    (watch.ElapsedMilliseconds / 1000.0).ToString("0.0", CultureInfo.InvariantCulture) +
                    " ثانیه). پاسخ مدل: " +
                    (reply.Length > 80 ? reply.Substring(0, 80) + "…" : reply),
                    false);
            }
            catch (OperationCanceledException)
            {
                ShowStatus("مهلت تست تمام شد. اگر مدل Ollama تازه بارگذاری می‌شود، یک بار دیگر امتحان کنید.", true);
            }
            catch (Exception ex)
            {
                ShowStatus("تست ناموفق: " + ex.Message, true);
            }
            finally
            {
                SetBusy(false);
            }
        }

        private async Task LoadOllamaModelsAsync()
        {
            SetBusy(true);
            ShowStatus("در حال دریافت لیست مدل‌ها از Ollama…", false);

            try
            {
                var models = await LlmChatClient.ListOllamaModelsAsync(_txtUrl.Text);
                string current = _cmbModel.Text;

                _cmbModel.Items.Clear();

                foreach (string name in models)
                    _cmbModel.Items.Add(name);

                _cmbModel.Text = current;
                _cmbModel.DroppedDown = models.Count > 0;

                ShowStatus(
                    models.Count + " مدل پیدا شد. مدل‌های embedding (مثل bge-m3) هم در لیست هستند؛ یک مدل چت انتخاب کنید.",
                    false);
            }
            catch (OperationCanceledException)
            {
                ShowStatus("Ollama در مهلت مقرر پاسخ نداد. آدرس و اجرا بودن آن را بررسی کنید.", true);
            }
            catch (Exception ex)
            {
                ShowStatus("دریافت لیست ناموفق: " + ex.Message, true);
            }
            finally
            {
                SetBusy(false);
            }
        }
    }
}
