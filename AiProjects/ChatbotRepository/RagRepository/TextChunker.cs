using System;
using System.Collections.Generic;
using System.Text;

namespace AiProjects
{
    public class TextChunker
    {
        private readonly int _chunkSize;
        private readonly int _overlap;
        public TextChunker(
            int chunkSize = 1000,
            int overlap = 150)
        {
            if (chunkSize <= 0)
                throw new ArgumentException(
                    "chunkSize نامعتبر است.");

            if (overlap < 0 || overlap >= chunkSize)
                throw new ArgumentException(
                    "overlap نامعتبر است.");

            _chunkSize = chunkSize;
            _overlap = overlap;
        }

        public List<string> Split(string text)
        {
            List<string> chunks =
                new List<string>();

            if (string.IsNullOrWhiteSpace(text))
                return chunks;

            text =
                text.Normalize()
                    .NormalizeText();

            string[] paragraphs =
                text.Split(
                    new[]
                    {
                    "\r\n\r\n",
                    "\n\n"
                    },
                    StringSplitOptions.RemoveEmptyEntries);

            StringBuilder current =
                new StringBuilder();

            foreach (string paragraphRaw in paragraphs)
            {
                string paragraph =
                    paragraphRaw.Trim();

                if (string.IsNullOrWhiteSpace(paragraph))
                    continue;

                if (
                    current.Length > 0 &&
                    current.Length +
                    paragraph.Length + 2 >
                    _chunkSize)
                {
                    AddChunk(
                        chunks,
                        current.ToString());

                    string overlapText =
                        GetOverlap(
                            current.ToString());

                    current.Clear();

                    if (!string.IsNullOrWhiteSpace(
                        overlapText))
                    {
                        current.Append(
                            overlapText);

                        current.AppendLine();
                    }
                }

                if (current.Length > 0)
                {
                    current.AppendLine();
                }

                current.Append(paragraph);

                // اگر یک پاراگراف به تنهایی خیلی بزرگ باشد
                if (current.Length >= _chunkSize)
                {
                    List<string> largeChunks =
                        SplitLargeText(
                            current.ToString());

                    foreach (string chunk in largeChunks)
                    {
                        chunks.Add(chunk);
                    }

                    current.Clear();
                }
            }

            if (current.Length > 0)
            {
                AddChunk(
                    chunks,
                    current.ToString());
            }

            return chunks;
        }

        private void AddChunk(
            List<string> chunks,
            string text)
        {
            string value =
                text.Trim();

            if (!string.IsNullOrWhiteSpace(value))
            {
                chunks.Add(value);
            }
        }

        private string GetOverlap(
            string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return string.Empty;

            if (text.Length <= _overlap)
                return text;

            return text.Substring(
                text.Length - _overlap,
                _overlap);
        }

        private List<string> SplitLargeText(
            string text)
        {
            List<string> result =
                new List<string>();

            int start = 0;

            while (start < text.Length)
            {
                int length =
                    Math.Min(
                        _chunkSize,
                        text.Length - start);

                string chunk =
                    text.Substring(
                        start,
                        length)
                    .Trim();

                if (!string.IsNullOrWhiteSpace(chunk))
                {
                    result.Add(chunk);
                }

                if (start + length >= text.Length)
                    break;

                start +=
                    _chunkSize - _overlap;
            }

            return result;
        }
    }
}
