using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using System.Web.Script.Serialization;

namespace AiProjects
{
    /// <summary>
    /// Read-only JSON view of one Qdrant point (like the "JSON" view of the Qdrant dashboard).
    /// Only the first values of the vector are shown; "کپی کامل بردار" copies all of them.
    /// Open it with:  using (var f = new frmQdrantJsonView(collection, point)) { f.ShowDialog(this); }
    /// </summary>
    public partial class frmQdrantJsonView : Form
    {
        private const int PreviewValues = 12;

        private readonly QdrantPointInfo _point;
        private readonly string _fullJson;

        public frmQdrantJsonView(string collection, QdrantPointInfo point)
        {
            InitializeComponent();

            _point = point;

            Text = "JSON چانک — " + collection;

            var serializer = new JavaScriptSerializer { MaxJsonLength = int.MaxValue };

            var shown = new Dictionary<string, object>
            {
                { "id", point.Id },
                { "payload", point.Payload }
            };

            var full = new Dictionary<string, object>(shown);

            if (point.Vector != null)
            {
                shown["vector_length"] = point.Vector.Length;

                var preview = new List<object>();

                foreach (float v in point.Vector.Take(PreviewValues)) preview.Add(v);

                if (point.Vector.Length > PreviewValues) preview.Add("...");

                shown["vector"] = preview;

                full["vector"] = point.Vector;
            }

            txtJson.Text = QdrantJson.Readable(QdrantJson.Pretty(serializer.Serialize(shown)));
            _fullJson = QdrantJson.Readable(QdrantJson.Pretty(serializer.Serialize(full)));

            btnCopyVector.Enabled = point.Vector != null;

            txtJson.SelectionStart = 0;
            txtJson.SelectionLength = 0;
        }

        private void btnCopy_Click(object sender, EventArgs e)
        {
            CopyToClipboard(_fullJson);
        }

        private void btnCopyVector_Click(object sender, EventArgs e)
        {
            if (_point.Vector == null) return;

            CopyToClipboard("[" + string.Join(", ",
                _point.Vector.Select(v => v.ToString("R", CultureInfo.InvariantCulture))) + "]");
        }

        private void CopyToClipboard(string text)
        {
            try
            {
                Clipboard.SetText(text);
                MessageBox.Show(this, "کپی شد.", "JSON", MessageBoxButtons.OK, MessageBoxIcon.Information,
                    MessageBoxDefaultButton.Button1, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "کپی انجام نشد:\r\n" + ex.Message, "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
