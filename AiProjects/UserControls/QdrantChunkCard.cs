using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace AiProjects
{
    /// <summary>Colors and small helpers shared by the Qdrant forms.</summary>
    internal static class QdrantUi
    {
        public static readonly Color Accent = Color.FromArgb(220, 36, 76);
        public static readonly Color Navy = Color.FromArgb(20, 29, 53);
        public static readonly Color NavySelected = Color.FromArgb(38, 54, 98);
        public static readonly Color PageBack = Color.FromArgb(243, 245, 249);
        public static readonly Color Border = Color.FromArgb(225, 229, 238);
        public static readonly Color Ink = Color.FromArgb(31, 41, 55);
        public static readonly Color Muted = Color.FromArgb(107, 114, 128);
        public static readonly Color ChipBack = Color.FromArgb(238, 241, 248);
        public static readonly Color ChipText = Color.FromArgb(55, 65, 90);
        public static readonly Color Blue = Color.FromArgb(37, 99, 235);
        public static readonly Color Green = Color.FromArgb(22, 163, 74);
        public static readonly Color Amber = Color.FromArgb(217, 119, 6);

        /// <summary>True when the text is mostly Persian / Arabic letters.</summary>
        public static bool IsRtlText(string text)
        {
            if (string.IsNullOrEmpty(text)) return false;

            int rtl = 0;
            int ltr = 0;

            foreach (char c in text)
            {
                if (c >= '\u0600' && c <= '\u06FF') rtl++;
                else if ((c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z')) ltr++;
            }

            return rtl > 0 && rtl >= ltr;
        }

        /// <summary>A small rounded-look "tag" label sized to its text.</summary>
        public static Label MakeChip(string text, Color back, Color fore, Font font)
        {
            Size size = TextRenderer.MeasureText(
                text, font, new Size(2000, 100),
                TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);

            return new Label
            {
                AutoSize = false,
                UseMnemonic = false,
                Text = text,
                Font = font,
                BackColor = back,
                ForeColor = fore,
                RightToLeft = RightToLeft.Yes,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(size.Width + 20, 24)
            };
        }

        /// <summary>
        /// Places chips in rows starting from the right edge (Persian reading order).
        /// Returns the bottom of the last row.
        /// </summary>
        public static int LayoutChips(List<Label> chips, int left, int right, int top)
        {
            int x = right;
            int y = top;
            const int gap = 8;
            const int rowHeight = 30;

            foreach (Label chip in chips)
            {
                if (x - chip.Width < left && x != right)
                {
                    x = right;
                    y += rowHeight;
                }

                chip.Location = new Point(x - chip.Width, y);
                x -= chip.Width + gap;
            }

            return chips.Count == 0 ? top : y + 24;
        }

        public static Button MakeFlatButton(string text, Color fore, Color back, Color hover, int width)
        {
            var button = new Button
            {
                Text = text,
                Width = width,
                Height = 28,
                FlatStyle = FlatStyle.Flat,
                ForeColor = fore,
                BackColor = back,
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false,
                TabStop = false,
                Font = new Font("Tahoma", 8.75F)
            };

            button.FlatAppearance.BorderColor = Border;
            button.FlatAppearance.BorderSize = 1;
            button.FlatAppearance.MouseOverBackColor = hover;

            return button;
        }
    }

    /// <summary>
    /// One Qdrant point (chunk) in its own card: file name, tags (chunk number, date, batch, id,
    /// other payload fields), the text with "show more", and edit / JSON / delete buttons.
    /// </summary>
    public sealed class QdrantChunkCard : Panel
    {
        private static readonly Color[] Bars =
        {
            Color.FromArgb(220, 36, 76),
            Color.FromArgb(37, 99, 235),
            Color.FromArgb(22, 163, 74),
            Color.FromArgb(217, 119, 6),
            Color.FromArgb(124, 58, 237),
            Color.FromArgb(8, 145, 178)
        };

        private const int Pad = 16;
        private const int BarWidth = 5;
        private const int CollapsedLines = 6;
        private const int MaxExpandedHeight = 520;

        private readonly CheckBox _check;
        private readonly Label _fileLabel;
        private readonly Button _editButton;
        private readonly Button _jsonButton;
        private readonly Button _deleteButton;
        private readonly List<Label> _chips = new List<Label>();
        private readonly Panel _contentPanel;
        private readonly TextBox _contentBox;
        private readonly Label _toggle;
        private readonly string _content;
        private readonly Color _bar;

        private bool _expanded;

        public QdrantPointInfo Data { get; private set; }

        public event EventHandler EditRequested;
        public event EventHandler DeleteRequested;
        public event EventHandler JsonRequested;
        public event EventHandler SelectionChanged;

        public bool Selected
        {
            get { return _check.Checked; }
            set { _check.Checked = value; }
        }

        public QdrantChunkCard(QdrantPointInfo data)
        {
            Data = data;

            DoubleBuffered = true;
            BackColor = Color.White;
            RightToLeft = RightToLeft.Yes;
            Margin = new Padding(0, 0, 0, 12);
            Height = 140;

            string fileName = data.GetText("file_name");
            _content = data.GetText("content");

            _bar = Bars[Math.Abs((fileName ?? string.Empty).GetHashCode() % Bars.Length)];

            // ---- header
            _check = new CheckBox
            {
                Text = string.Empty,
                AutoSize = false,
                Size = new Size(20, 24),
                Cursor = Cursors.Hand,
                TabStop = false
            };
            _check.CheckedChanged += (s, e) =>
            {
                BackColor = _check.Checked ? Color.FromArgb(255, 247, 249) : Color.White;
                Invalidate();

                EventHandler handler = SelectionChanged;
                if (handler != null) handler(this, EventArgs.Empty);
            };

            _fileLabel = new Label
            {
                AutoSize = false,
                UseMnemonic = false,
                AutoEllipsis = true,
                Height = 24,
                Font = new Font("Tahoma", 10.5F, FontStyle.Bold),
                ForeColor = QdrantUi.Ink,
                RightToLeft = RightToLeft.Yes,
                TextAlign = ContentAlignment.MiddleLeft, // mirrored by RightToLeft: sits at the right
                Text = string.IsNullOrWhiteSpace(fileName) ? "(بدون نام فایل)" : fileName
            };

            _editButton = QdrantUi.MakeFlatButton("ویرایش", QdrantUi.Blue, Color.White, Color.FromArgb(235, 242, 255), 68);
            _jsonButton = QdrantUi.MakeFlatButton("JSON", QdrantUi.Ink, Color.White, Color.FromArgb(240, 242, 247), 58);
            _deleteButton = QdrantUi.MakeFlatButton("حذف", QdrantUi.Accent, Color.White, Color.FromArgb(255, 236, 240), 58);

            _editButton.Click += (s, e) => Raise(EditRequested);
            _jsonButton.Click += (s, e) => Raise(JsonRequested);
            _deleteButton.Click += (s, e) => Raise(DeleteRequested);

            // ---- tags
            Font chipFont = new Font("Tahoma", 8.5F);
            Font monoFont = new Font("Consolas", 8.5F);

            string index = data.GetText("chunk_index");

            if (index.Length > 0)
                _chips.Add(QdrantUi.MakeChip("قطعه شمارهٔ " + index, QdrantUi.ChipBack, QdrantUi.ChipText, chipFont));

            string dateText = FormatDate(data.GetText("date"));

            if (dateText.Length > 0)
                _chips.Add(QdrantUi.MakeChip(dateText, QdrantUi.ChipBack, QdrantUi.ChipText, monoFont));

            string batch = data.GetText("batch_id");

            if (batch.Length > 0)
                _chips.Add(QdrantUi.MakeChip("batch: " + Shorten(batch, 12), QdrantUi.ChipBack, QdrantUi.ChipText, monoFont));

            foreach (KeyValuePair<string, object> pair in data.Payload)
            {
                if (pair.Key == "file_name" || pair.Key == "content" || pair.Key == "chunk_index" ||
                    pair.Key == "date" || pair.Key == "batch_id")
                    continue;

                string value = Convert.ToString(pair.Value, CultureInfo.InvariantCulture) ?? string.Empty;

                _chips.Add(QdrantUi.MakeChip(
                    pair.Key + ": " + Shorten(value.Replace("\r", " ").Replace("\n", " "), 28),
                    Color.FromArgb(254, 243, 226), Color.FromArgb(146, 80, 10), chipFont));
            }

            Label idChip = QdrantUi.MakeChip("ID  " + data.IdText, Color.FromArgb(230, 236, 250), Color.FromArgb(40, 60, 130), monoFont);
            idChip.Cursor = Cursors.Hand;
            idChip.Click += (s, e) =>
            {
                try
                {
                    Clipboard.SetText(data.IdText);
                    idChip.Text = "کپی شد ✓";
                }
                catch (Exception) { }
            };
            _chips.Add(idChip);

            // ---- content
            _contentPanel = new Panel { BackColor = Color.FromArgb(248, 250, 252), Padding = new Padding(10) };
            _contentPanel.Paint += (s, e) =>
            {
                using (var pen = new Pen(QdrantUi.Border))
                    e.Graphics.DrawRectangle(pen, 0, 0, _contentPanel.Width - 1, _contentPanel.Height - 1);
            };

            _contentBox = new TextBox
            {
                Multiline = true,
                ReadOnly = true,
                BorderStyle = BorderStyle.None,
                BackColor = _contentPanel.BackColor,
                ForeColor = QdrantUi.Ink,
                Font = new Font("Tahoma", 9.75F),
                WordWrap = true,
                TabStop = false,
                ScrollBars = ScrollBars.None,
                RightToLeft = QdrantUi.IsRtlText(_content) ? RightToLeft.Yes : RightToLeft.No,
                Text = _content
            };
            _contentPanel.Controls.Add(_contentBox);

            _toggle = new Label
            {
                AutoSize = false,
                UseMnemonic = false,
                Height = 22,
                Cursor = Cursors.Hand,
                ForeColor = QdrantUi.Blue,
                Font = new Font("Tahoma", 8.75F, FontStyle.Bold),
                RightToLeft = RightToLeft.Yes,
                TextAlign = ContentAlignment.MiddleLeft,
                Visible = false
            };
            _toggle.Click += (s, e) =>
            {
                _expanded = !_expanded;
                ApplyWidth(Width);
            };

            Controls.Add(_check);
            Controls.Add(_fileLabel);
            Controls.Add(_editButton);
            Controls.Add(_jsonButton);
            Controls.Add(_deleteButton);

            foreach (Label chip in _chips) Controls.Add(chip);

            Controls.Add(_contentPanel);
            Controls.Add(_toggle);

            ApplyWidth(700);
        }

        /// <summary>Sets the width and lays everything out again (the height follows the text).</summary>
        public void ApplyWidth(int width)
        {
            SuspendLayout();

            Width = width;

            int left = Pad;
            int right = width - Pad - BarWidth;

            // header row
            _check.Location = new Point(right - _check.Width, 12);

            _deleteButton.Location = new Point(left, 10);
            _jsonButton.Location = new Point(_deleteButton.Right + 6, 10);
            _editButton.Location = new Point(_jsonButton.Right + 6, 10);

            int nameRight = _check.Left - 8;
            int nameLeft = _editButton.Right + 12;

            _fileLabel.SetBounds(nameLeft, 12, Math.Max(60, nameRight - nameLeft), 24);

            // tag rows
            int chipsBottom = QdrantUi.LayoutChips(_chips, left, right, 46);

            // text
            int contentTop = chipsBottom + 8;
            int boxWidth = Math.Max(100, right - left - 20);

            _contentBox.Width = boxWidth;
            _contentBox.Location = new Point(10, 10);

            Size full = TextRenderer.MeasureText(
                _content + " ", _contentBox.Font, new Size(boxWidth, 100000),
                TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl);

            int lineHeight = TextRenderer.MeasureText("Ag", _contentBox.Font).Height;
            int collapsedHeight = lineHeight * CollapsedLines + 6;
            int fullHeight = full.Height + 6;
            bool longText = fullHeight > collapsedHeight + lineHeight;

            int boxHeight;

            if (!longText)
            {
                boxHeight = Math.Max(lineHeight + 6, fullHeight);
                _contentBox.ScrollBars = ScrollBars.None;
            }
            else if (_expanded)
            {
                boxHeight = Math.Min(fullHeight, MaxExpandedHeight);
                _contentBox.ScrollBars = fullHeight > MaxExpandedHeight ? ScrollBars.Vertical : ScrollBars.None;
            }
            else
            {
                boxHeight = collapsedHeight;
                _contentBox.ScrollBars = ScrollBars.None;
            }

            _contentBox.Height = boxHeight;

            _contentPanel.SetBounds(left, contentTop, right - left, boxHeight + 20);

            int bottom = _contentPanel.Bottom;

            _toggle.Visible = longText;

            if (longText)
            {
                _toggle.Text = _expanded
                    ? "▲ بستن متن"
                    : "▼ نمایش کامل متن (" + _content.Length.ToString("N0", CultureInfo.InvariantCulture) + " کاراکتر)";
                _toggle.SetBounds(left, bottom + 4, right - left, 22);
                bottom = _toggle.Bottom;
            }

            Height = bottom + 14;

            ResumeLayout(true);
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            using (var border = new Pen(_check != null && _check.Checked ? QdrantUi.Accent : QdrantUi.Border))
                e.Graphics.DrawRectangle(border, 0, 0, Width - 1, Height - 1);

            using (var bar = new SolidBrush(_bar))
                e.Graphics.FillRectangle(bar, Width - BarWidth, 0, BarWidth, Height);
        }

        private void Raise(EventHandler handler)
        {
            if (handler != null) handler(this, EventArgs.Empty);
        }

        private static string Shorten(string text, int max)
        {
            if (string.IsNullOrEmpty(text) || text.Length <= max) return text ?? string.Empty;

            return text.Substring(0, max) + "…";
        }

        private static string FormatDate(string raw)
        {
            DateTime date;

            if (!string.IsNullOrWhiteSpace(raw) &&
                DateTime.TryParse(raw, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out date))
            {
                return date.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
            }

            return raw ?? string.Empty;
        }
    }
}
