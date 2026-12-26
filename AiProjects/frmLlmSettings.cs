using System;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AiProjects
{
    /// <summary>
    /// Manages the list of language models (complete API address + model name + optional
    /// token) and chooses the one that answers. Nothing is hardcoded: add any number of models
    /// from any provider. The address is used exactly as typed.
    /// The controls live in frmLlmSettings.Designer.cs; this file only holds the behaviour.
    ///
    /// Open it with:  using (var f = new frmLlmSettings()) { f.ShowDialog(this); }
    /// </summary>
    public partial class frmLlmSettings : Form
    {
        private readonly LlmSettings _settings = LlmSettings.Load();

        private bool _loading;
        private bool _busy;

        public frmLlmSettings()
        {
            InitializeComponent();

            chkStreamAnswer.Checked = _settings.StreamAnswer;
            chkAlarmAgent.Checked = _settings.AlarmAgent;
            chkAlarmMcp.Checked = _settings.AlarmMcp;
            txtMcpUrl.Text = _settings.McpUrl;
            chkWindowsAlarm.Checked = _settings.WindowsAlarm;

            RefreshList();

            if (lstModels.Items.Count > 0)
            {
                int active = _settings.Models.FindIndex(m => m.Id == _settings.ActiveId);
                lstModels.SelectedIndex = active >= 0 ? active : 0;
            }

            LoadSelectedIntoFields();
            UpdateEnabledState();
        }

        // ------------------------------------------------------------------
        // Event handlers (wired in the designer file)
        // ------------------------------------------------------------------

        private void lstModels_Format(object sender, ListControlConvertEventArgs e)
        {
            var entry = e.ListItem as LlmModelEntry;

            if (entry != null)
                e.Value = (entry.Id == _settings.ActiveId ? "✓ " : "") + entry.DisplayName;
        }

        private void lstModels_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadSelectedIntoFields();
        }

        private void Field_Changed(object sender, EventArgs e)
        {
            ApplyFields();
            UpdateKind();
        }

        private void chkShowKey_CheckedChanged(object sender, EventArgs e)
        {
            txtKey.UseSystemPasswordChar = !chkShowKey.Checked;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            AddEntry();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            DeleteEntry();
        }

        private void btnActivate_Click(object sender, EventArgs e)
        {
            ToggleActive();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SaveAndClose();
        }

        private async void btnTest_Click(object sender, EventArgs e)
        {
            await TestConnectionAsync();
        }

        private async void btnLoadModels_Click(object sender, EventArgs e)
        {
            await LoadOllamaModelsAsync();
        }

        // ------------------------------------------------------------------
        // List <-> fields
        // ------------------------------------------------------------------

        private LlmModelEntry Selected
        {
            get { return lstModels.SelectedItem as LlmModelEntry; }
        }

        private void RefreshList()
        {
            int selected = lstModels.SelectedIndex;

            lstModels.BeginUpdate();
            lstModels.Items.Clear();

            foreach (LlmModelEntry entry in _settings.Models)
                lstModels.Items.Add(entry);

            if (selected >= 0 && selected < lstModels.Items.Count)
                lstModels.SelectedIndex = selected;

            lstModels.EndUpdate();
        }

        private void RefreshListItem()
        {
            int index = lstModels.SelectedIndex;

            if (index < 0) return;

            _loading = true;
            lstModels.Items[index] = lstModels.Items[index]; // forces the text to be redrawn
            lstModels.SelectedIndex = index;
            _loading = false;
        }

        private void LoadSelectedIntoFields()
        {
            if (_loading) return;

            _loading = true;

            LlmModelEntry entry = Selected;

            txtName.Text = entry == null ? string.Empty : entry.Name;
            txtUrl.Text = entry == null ? string.Empty : entry.Url;
            cmbModel.Text = entry == null ? string.Empty : entry.Model;
            txtKey.Text = entry == null ? string.Empty : entry.ApiKey;

            _loading = false;

            UpdateKind();
            UpdateEnabledState();
        }

        private void ApplyFields()
        {
            if (_loading) return;

            LlmModelEntry entry = Selected;

            if (entry == null) return;

            entry.Name = txtName.Text.Trim();
            entry.Url = txtUrl.Text.Trim();
            entry.Model = cmbModel.Text.Trim();
            entry.ApiKey = txtKey.Text.Trim();

            RefreshListItem();
        }

        private void UpdateKind()
        {
            LlmModelEntry entry = Selected;

            lblKind.Text = entry == null
                ? string.Empty
                : (entry.HasApiKey ? "با توکن API" : "بدون توکن") +
                  " — درخواست POST به همین آدرس: " + (entry.Url ?? string.Empty);
        }

        private void UpdateEnabledState()
        {
            bool free = !_busy;
            bool has = Selected != null;

            lstModels.Enabled = free;
            btnAdd.Enabled = free;
            btnDelete.Enabled = free && has;
            btnActivate.Enabled = free && has;

            txtName.Enabled = free && has;
            txtUrl.Enabled = free && has;
            cmbModel.Enabled = free && has;
            btnLoadModels.Enabled = free && has;
            txtKey.Enabled = free && has;
            chkShowKey.Enabled = free && has;

            btnTest.Enabled = free && has;
            btnSave.Enabled = free;

            btnActivate.Text = has && Selected.Id == _settings.ActiveId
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
            lblStatus.ForeColor = isError ? Color.Firebrick : Color.SeaGreen;
            lblStatus.Text = text;
        }

        // ------------------------------------------------------------------
        // Actions
        // ------------------------------------------------------------------

        private void AddEntry()
        {
            var entry = new LlmModelEntry();

            _settings.Models.Add(entry);
            RefreshList();
            lstModels.SelectedIndex = lstModels.Items.Count - 1;
            txtUrl.Focus();
            ShowStatus("مدل جدید اضافه شد؛ آدرس کامل، نام مدل و (در صورت نیاز) توکن را وارد کنید.", false);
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

            int index = lstModels.SelectedIndex;

            if (entry.Id == _settings.ActiveId) _settings.ActiveId = string.Empty;

            _settings.Models.Remove(entry);

            _loading = true;
            RefreshList();
            _loading = false;

            if (lstModels.Items.Count > 0)
                lstModels.SelectedIndex = Math.Min(index, lstModels.Items.Count - 1);

            LoadSelectedIntoFields();
        }

        private void ToggleActive()
        {
            LlmModelEntry entry = Selected;

            if (entry == null) return;

            if (entry.Id == _settings.ActiveId)
            {
                _settings.ActiveId = string.Empty;
                ShowStatus("هیچ مدلی فعال نیست؛ برنامه مثل قبل کار می‌کند. برای اعمال، «ذخیره» را بزنید.", false);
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
                
                // به‌روزرسانی علامت تیک در تمام آیتم‌ها
                RefreshList();

                // حفظ انتخاب مدل فعلی
                int index = _settings.Models.FindIndex(m => m.Id == entry.Id);

                if (index >= 0)
                    lstModels.SelectedIndex = index;

                UpdateEnabledState();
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
                    lstModels.SelectedItem = entry;
                    ShowStatus("«" + entry.DisplayName + "»: " + error, true);
                    return;
                }
            }

            _settings.StreamAnswer = chkStreamAnswer.Checked;
            _settings.AlarmAgent = chkAlarmAgent.Checked;
            _settings.AlarmMcp = chkAlarmMcp.Checked;
            _settings.McpUrl = txtMcpUrl.Text.Trim();
            _settings.WindowsAlarm = chkWindowsAlarm.Checked;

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

        // Helper for Ollama only: asks the server (address taken from the typed URL) for its installed models.
        private async Task LoadOllamaModelsAsync()
        {
            SetBusy(true);
            ShowStatus("در حال دریافت لیست مدل‌ها از Ollama…", false);

            try
            {
                var models = await LlmChatClient.ListOllamaModelsAsync(txtUrl.Text);
                string current = cmbModel.Text;

                cmbModel.Items.Clear();

                foreach (string name in models)
                    cmbModel.Items.Add(name);

                cmbModel.Text = current;
                cmbModel.DroppedDown = models.Count > 0;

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
