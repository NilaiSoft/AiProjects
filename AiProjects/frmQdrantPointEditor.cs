using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using System.Web.Script.Serialization;

namespace AiProjects
{
    /// <summary>
    /// Edits one Qdrant point (chunk), or creates a new one. The controls live in
    /// frmQdrantPointEditor.Designer.cs. Saving happens here (so a failure keeps the text on screen):
    ///  - add         : the text is embedded (Ollama) and the new point is written.
    ///  - edit        : only the payload is rewritten; with "re-embed" the vector is rebuilt too.
    /// Open it with:  using (var f = new frmQdrantPointEditor(client, collection, point, vectorSize)) { ... }
    /// point = null means "add".
    /// </summary>
    public partial class frmQdrantPointEditor : Form
    {
        private static readonly string[] KnownKeys = { "file_name", "batch_id", "chunk_index", "content", "date" };

        private readonly QdrantAdminClient _client;
        private readonly string _collection;
        private readonly QdrantPointInfo _existing;
        private readonly int _vectorSize;
        private readonly string _originalContent;
        private readonly string _originalDateText;
        private readonly string _originalDateRaw;
        private readonly JavaScriptSerializer _json = new JavaScriptSerializer { MaxJsonLength = int.MaxValue };

        private bool _busy;

        /// <summary>Id of the point that was written (set when the dialog closes with OK).</summary>
        public string SavedId { get; private set; }

        public frmQdrantPointEditor(QdrantAdminClient client, string collection, QdrantPointInfo existing, int vectorSize)
        {
            InitializeComponent();

            _client = client;
            _collection = collection;
            _existing = existing;
            _vectorSize = vectorSize;

            if (existing == null)
            {
                Text = "افزودن چانک جدید";
                lblTitle.Text = "افزودن چانک جدید";
                lblSubTitle.Text = "collection: " + collection + "   ·   شناسهٔ جدید به‌صورت خودکار ساخته می‌شود";

                numIndex.Value = 0;
                txtDate.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);

                chkReembed.Checked = true;
                chkReembed.Enabled = false;
                chkReembed.Text = "بردار (Embedding) از روی متن ساخته می‌شود (برای چانک جدید الزامی است)";
            }
            else
            {
                Text = "ویرایش چانک";
                lblTitle.Text = "ویرایش چانک";
                lblSubTitle.Text = "ID: " + existing.IdText + "   ·   collection: " + collection;

                txtFileName.Text = existing.GetText("file_name");
                txtBatchId.Text = existing.GetText("batch_id");

                int index;
                int.TryParse(existing.GetText("chunk_index"), NumberStyles.Integer, CultureInfo.InvariantCulture, out index);
                numIndex.Value = Math.Max(numIndex.Minimum, Math.Min(numIndex.Maximum, index));

                _originalDateRaw = existing.GetText("date");
                _originalDateText = DisplayDate(_originalDateRaw);
                txtDate.Text = _originalDateText;

                _originalContent = existing.GetText("content");
                txtContent.Text = _originalContent;

                var extra = new Dictionary<string, object>();

                foreach (KeyValuePair<string, object> pair in existing.Payload)
                {
                    if (!KnownKeys.Contains(pair.Key)) extra[pair.Key] = pair.Value;
                }

                txtExtra.Text = extra.Count == 0
                    ? string.Empty
                    : QdrantJson.Readable(QdrantJson.Pretty(_json.Serialize(extra)));

                chkReembed.Text = "ساخت دوبارهٔ بردار (Embedding) از متن — برای تغییر متن پیشنهاد می‌شود";
                txtContent.TextChanged += (s, e) =>
                {
                    // Changed text = the old vector no longer matches it.
                    if (!chkReembed.Checked && txtContent.Text != _originalContent)
                        chkReembed.Checked = true;
                };
            }

            txtContent.RightToLeft = QdrantUi.IsRtlText(txtContent.Text) ? RightToLeft.Yes : RightToLeft.No;
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (_busy) return;

            string error;
            Dictionary<string, object> payload = BuildPayload(out error);

            if (payload == null)
            {
                MessageBox.Show(this, error, "ورودی نامعتبر", MessageBoxButtons.OK, MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button1, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
                return;
            }

            SetBusy(true, "در حال ذخیره...");

            try
            {
                string content = txtContent.Text;

                if (_existing == null)
                {
                    SetBusy(true, "در حال ساخت بردار (Embedding)...");
                    float[] vector = await CreateVectorAsync(content);

                    string newId = Guid.NewGuid().ToString();

                    SetBusy(true, "در حال نوشتن در Qdrant...");
                    await _client.UpsertPointAsync(_collection, newId, vector, payload);

                    SavedId = newId;
                }
                else if (chkReembed.Checked)
                {
                    SetBusy(true, "در حال ساخت بردار (Embedding)...");
                    float[] vector = await CreateVectorAsync(content);

                    SetBusy(true, "در حال نوشتن در Qdrant...");
                    await _client.UpsertPointAsync(_collection, _existing.Id, vector, payload);

                    SavedId = _existing.IdText;
                }
                else
                {
                    SetBusy(true, "در حال نوشتن در Qdrant...");
                    await _client.OverwritePayloadAsync(_collection, _existing.Id, payload);

                    SavedId = _existing.IdText;
                }

                if (IsDisposed) return;

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                if (IsDisposed) return;

                SetBusy(false, string.Empty);

                MessageBox.Show(this, "ذخیره انجام نشد:\r\n\r\n" + ex.Message, "خطا",
                    MessageBoxButtons.OK, MessageBoxIcon.Error,
                    MessageBoxDefaultButton.Button1, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
            }
        }

        private async System.Threading.Tasks.Task<float[]> CreateVectorAsync(string content)
        {
            if (string.IsNullOrWhiteSpace(content))
                throw new Exception("برای ساخت بردار، متن چانک نباید خالی باشد.");

            float[] vector = await new OllamaEmbedding().CreateEmbeddingAsync(content);

            if (vector == null || vector.Length == 0)
                throw new Exception("مدل Embedding بردار خالی برگرداند. Ollama را بررسی کنید.");

            if (_vectorSize > 0 && vector.Length != _vectorSize)
            {
                throw new Exception(
                    "ابعاد بردار با کالکشن یکی نیست. کالکشن: " + _vectorSize +
                    "، مدل Embedding: " + vector.Length);
            }

            return vector;
        }

        /// <summary>The payload to write, or null (with a message) when a field is not valid.</summary>
        private Dictionary<string, object> BuildPayload(out string error)
        {
            error = null;

            if (string.IsNullOrWhiteSpace(txtContent.Text))
            {
                error = "متن چانک (content) نباید خالی باشد.";
                return null;
            }

            var payload = new Dictionary<string, object>();

            string extraText = txtExtra.Text.Trim();

            if (extraText.Length > 0)
            {
                Dictionary<string, object> extra = null;

                try
                {
                    extra = _json.DeserializeObject(extraText) as Dictionary<string, object>;
                }
                catch (Exception)
                {
                }

                if (extra == null)
                {
                    error = "«فیلدهای دیگر» باید یک شیء JSON معتبر باشد؛ مثل {\"key\": \"value\"}.";
                    return null;
                }

                foreach (KeyValuePair<string, object> pair in extra) payload[pair.Key] = pair.Value;
            }

            string dateValue;

            if (_existing != null && txtDate.Text == _originalDateText)
            {
                dateValue = _originalDateRaw; // untouched: keep the stored text exactly
            }
            else
            {
                DateTime date;

                if (!DateTime.TryParse(txtDate.Text.Trim(), CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
                {
                    error = "تاریخ معتبر نیست. نمونه: 2026-12-25 13:30:00";
                    return null;
                }

                dateValue = date.ToString("o", CultureInfo.InvariantCulture);
            }

            payload["file_name"] = txtFileName.Text.Trim();
            payload["batch_id"] = txtBatchId.Text.Trim();
            payload["chunk_index"] = (int)numIndex.Value;
            payload["content"] = txtContent.Text;
            payload["date"] = dateValue;

            return payload;
        }

        private static string DisplayDate(string raw)
        {
            DateTime date;

            if (!string.IsNullOrWhiteSpace(raw) &&
                DateTime.TryParse(raw, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out date))
            {
                return date.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
            }

            return raw ?? string.Empty;
        }

        private void SetBusy(bool busy, string message)
        {
            _busy = busy;

            btnSave.Enabled = !busy;
            btnCancel.Enabled = !busy;
            txtFileName.Enabled = !busy;
            txtBatchId.Enabled = !busy;
            numIndex.Enabled = !busy;
            txtDate.Enabled = !busy;
            txtContent.Enabled = !busy;
            txtExtra.Enabled = !busy;
            lblStatus.Text = message;
            UseWaitCursor = busy;
        }
    }
}
