using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace AiProjects
{
    /// <summary>
    /// Settings window: which language model answers the RAG questions.
    ///  - Ollama (local models), or
    ///  - OpenRouter (cloud, e.g. openai/gpt-4o-mini) with a personal API key.
    /// It only reads and writes <see cref="LlmSettings"/>; it does not change any other form.
    ///
    /// Open it with:  using (var f = new frmLlmSettings()) { f.ShowDialog(this); }
    /// Read the choice with:  LlmSettings settings = LlmSettings.Load();
    /// </summary>
    public class frmLlmSettings : Form
    {
        private readonly RadioButton _rbOllama = new RadioButton();
        private readonly RadioButton _rbOpenRouter = new RadioButton();

        private readonly GroupBox _gbOllama = new GroupBox();
        private readonly TextBox _txtOllamaUrl = new TextBox();
        private readonly ComboBox _cmbOllamaModel = new ComboBox();
        private readonly Button _btnLoadModels = new Button();

        private readonly GroupBox _gbOpenRouter = new GroupBox();
        private readonly TextBox _txtOpenRouterUrl = new TextBox();
        private readonly TextBox _txtOpenRouterModel = new TextBox();
        private readonly TextBox _txtApiKey = new TextBox();
        private readonly CheckBox _chkShowKey = new CheckBox();

        private readonly Label _lblNote = new Label();
        private readonly Label _lblStatus = new Label();
        private readonly Button _btnTest = new Button();
        private readonly Button _btnSave = new Button();
        private readonly Button _btnClose = new Button();

        private bool _busy;

        public frmLlmSettings()
        {
            BuildUi();
            LoadIntoForm(LlmSettings.Load());
        }

        // ------------------------------------------------------------------
        // UI construction (no designer file: everything is created here)
        // ------------------------------------------------------------------

        private void BuildUi()
        {
            Text = "تنظیم مدل زبانی";
            Font = new Font("Tahoma", 9F);
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(600, 520);

            // --- provider choice ---
            _rbOllama.Text = "Ollama (مدل محلی)";
            _rbOllama.SetBounds(300, 14, 284, 24);
            _rbOllama.CheckedChanged += (s, e) => UpdateEnabledState();

            _rbOpenRouter.Text = "OpenRouter (مدل ابری با کلید API)";
            _rbOpenRouter.SetBounds(16, 14, 280, 24);
            _rbOpenRouter.CheckedChanged += (s, e) => UpdateEnabledState();

            // --- Ollama group ---
            _gbOllama.Text = "Ollama";
            _gbOllama.SetBounds(12, 48, 576, 132);

            AddLabel(_gbOllama, "آدرس Ollama", 28);
            ConfigureLtrTextBox(_txtOllamaUrl, 164, 24, 396);
            _gbOllama.Controls.Add(_txtOllamaUrl);

            AddLabel(_gbOllama, "نام مدل", 66);
            _cmbOllamaModel.DropDownStyle = ComboBoxStyle.DropDown;
            _cmbOllamaModel.RightToLeft = RightToLeft.No;
            _cmbOllamaModel.SetBounds(164, 62, 290, 24);
            _gbOllama.Controls.Add(_cmbOllamaModel);

            _btnLoadModels.Text = "دریافت لیست مدل‌ها";
            _btnLoadModels.SetBounds(462, 61, 98, 26);
            _btnLoadModels.Click += async (s, e) => await LoadOllamaModelsAsync();
            _gbOllama.Controls.Add(_btnLoadModels);

            var ollamaHint = new Label
            {
                Text = "اگر Ollama روی همین سیستم است، آدرس پیش‌فرض را نگه دارید.",
                ForeColor = SystemColors.GrayText,
                AutoSize = false
            };
            ollamaHint.SetBounds(16, 98, 544, 22);
            _gbOllama.Controls.Add(ollamaHint);

            // --- OpenRouter group ---
            _gbOpenRouter.Text = "OpenRouter";
            _gbOpenRouter.SetBounds(12, 190, 576, 178);

            AddLabel(_gbOpenRouter, "آدرس API", 28);
            ConfigureLtrTextBox(_txtOpenRouterUrl, 164, 24, 396);
            _gbOpenRouter.Controls.Add(_txtOpenRouterUrl);

            AddLabel(_gbOpenRouter, "نام مدل", 66);
            ConfigureLtrTextBox(_txtOpenRouterModel, 164, 62, 396);
            _gbOpenRouter.Controls.Add(_txtOpenRouterModel);

            AddLabel(_gbOpenRouter, "کلید API", 104);
            ConfigureLtrTextBox(_txtApiKey, 164, 100, 396);
            _txtApiKey.UseSystemPasswordChar = true;
            _gbOpenRouter.Controls.Add(_txtApiKey);

            _chkShowKey.Text = "نمایش کلید";
            _chkShowKey.SetBounds(164, 134, 200, 24);
            _chkShowKey.CheckedChanged += (s, e) =>
                _txtApiKey.UseSystemPasswordChar = !_chkShowKey.Checked;
            _gbOpenRouter.Controls.Add(_chkShowKey);

            // --- notes and status ---
            _lblNote.Text =
                "توجه: با OpenRouter، متن سؤال و بخش‌های بازیابی‌شدهٔ اسناد به سرور خارجی ارسال می‌شود. " +
                "کلید API رمزنگاری‌شده (Windows DPAPI، مخصوص همین کاربر ویندوز) در پوشهٔ AppData ذخیره می‌شود، نه در پروژه.";
            _lblNote.ForeColor = Color.Firebrick;
            _lblNote.SetBounds(16, 376, 568, 48);

            _lblStatus.AutoSize = false;
            _lblStatus.SetBounds(16, 432, 568, 36);

            // --- buttons ---
            _btnSave.Text = "ذخیره";
            _btnSave.SetBounds(16, 478, 110, 30);
            _btnSave.Click += (s, e) => SaveAndClose();

            _btnTest.Text = "تست اتصال";
            _btnTest.SetBounds(134, 478, 130, 30);
            _btnTest.Click += async (s, e) => await TestConnectionAsync();

            _btnClose.Text = "بستن";
            _btnClose.SetBounds(272, 478, 90, 30);
            _btnClose.DialogResult = DialogResult.Cancel;

            AcceptButton = _btnSave;
            CancelButton = _btnClose;

            Controls.AddRange(new Control[]
            {
                _rbOllama, _rbOpenRouter, _gbOllama, _gbOpenRouter,
                _lblNote, _lblStatus, _btnSave, _btnTest, _btnClose
            });
        }

        private static void AddLabel(GroupBox parent, string text, int top)
        {
            var label = new Label { Text = text, AutoSize = false };
            label.SetBounds(16, top, 140, 22);
            parent.Controls.Add(label);
        }

        // URLs, model names and keys are Latin text: keep them left-to-right.
        private static void ConfigureLtrTextBox(TextBox box, int left, int top, int width)
        {
            box.RightToLeft = RightToLeft.No;
            box.TextAlign = HorizontalAlignment.Left;
            box.SetBounds(left, top, width, 24);
        }

        // ------------------------------------------------------------------
        // Form <-> settings
        // ------------------------------------------------------------------

        private void LoadIntoForm(LlmSettings settings)
        {
            _rbOllama.Checked = settings.Provider == LlmProvider.Ollama;
            _rbOpenRouter.Checked = settings.Provider == LlmProvider.OpenRouter;

            _txtOllamaUrl.Text = settings.OllamaUrl;
            _cmbOllamaModel.Text = settings.OllamaModel;

            _txtOpenRouterUrl.Text = settings.OpenRouterUrl;
            _txtOpenRouterModel.Text = settings.OpenRouterModel;
            _txtApiKey.Text = settings.ApiKey;

            UpdateEnabledState();
        }

        private LlmSettings ReadFromForm()
        {
            return new LlmSettings
            {
                Provider = _rbOpenRouter.Checked ? LlmProvider.OpenRouter : LlmProvider.Ollama,
                OllamaUrl = _txtOllamaUrl.Text.Trim(),
                OllamaModel = _cmbOllamaModel.Text.Trim(),
                OpenRouterUrl = _txtOpenRouterUrl.Text.Trim(),
                OpenRouterModel = _txtOpenRouterModel.Text.Trim(),
                ApiKey = _txtApiKey.Text.Trim()
            };
        }

        private void UpdateEnabledState()
        {
            bool free = !_busy;

            _gbOllama.Enabled = free && _rbOllama.Checked;
            _gbOpenRouter.Enabled = free && _rbOpenRouter.Checked;
            _rbOllama.Enabled = free;
            _rbOpenRouter.Enabled = free;
            _btnSave.Enabled = free;
            _btnTest.Enabled = free;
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

        private void SaveAndClose()
        {
            LlmSettings settings = ReadFromForm();
            string error = settings.Validate();

            if (error != null)
            {
                ShowStatus(error, true);
                return;
            }

            try
            {
                settings.Save();
            }
            catch (Exception ex)
            {
                ShowStatus("ذخیره‌سازی ناموفق بود: " + ex.Message, true);
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private async System.Threading.Tasks.Task TestConnectionAsync()
        {
            LlmSettings settings = ReadFromForm();
            string error = settings.Validate();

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
                string reply = await LlmChatClient.TestAsync(settings);

                watch.Stop();

                ShowStatus(
                    "اتصال برقرار است (" + (watch.ElapsedMilliseconds / 1000.0).ToString("0.0",
                        System.Globalization.CultureInfo.InvariantCulture) + " ثانیه). پاسخ مدل: " +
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

        private async System.Threading.Tasks.Task LoadOllamaModelsAsync()
        {
            SetBusy(true);
            ShowStatus("در حال دریافت لیست مدل‌ها از Ollama…", false);

            try
            {
                var models = await LlmChatClient.ListOllamaModelsAsync(_txtOllamaUrl.Text);
                string current = _cmbOllamaModel.Text;

                _cmbOllamaModel.Items.Clear();

                foreach (string name in models)
                    _cmbOllamaModel.Items.Add(name);

                _cmbOllamaModel.Text = current;

                ShowStatus(
                    models.Count + " مدل پیدا شد. مدل‌های embedding (مثل bge-m3) هم در این لیست هستند؛ یک مدل چت انتخاب کنید.",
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
