using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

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
            var chunks = new List<string>();

            if (string.IsNullOrWhiteSpace(text))
                return chunks;

            text = text
                .Normalize()
                .NormalizeDocumentText()
                .Trim();

            // حفظ مرز پاراگراف‌ها
            string[] paragraphs = Regex.Split(
                text,
                @"\r?\n\s*\r?\n+");

            var current = new StringBuilder();

            foreach (string rawParagraph in paragraphs)
            {
                string paragraph = rawParagraph.Trim();

                if (string.IsNullOrWhiteSpace(paragraph))
                    continue;

                // پاراگراف بزرگ را جداگانه تقسیم کن.
                if (paragraph.Length > _chunkSize)
                {
                    FlushCurrent(chunks, current);

                    List<string> parts =
                        SplitLargeParagraph(paragraph);

                    foreach (string part in parts)
                        chunks.Add(part);

                    continue;
                }

                int requiredLength =
                    current.Length == 0
                        ? paragraph.Length
                        : current.Length + 2 + paragraph.Length;

                if (requiredLength > _chunkSize)
                {
                    string previous = current.ToString().Trim();

                    FlushCurrent(chunks, current);

                    // هم‌پوشانی بین چانک‌ها
                    string overlapText =
                        GetTail(previous, _overlap);

                    if (!string.IsNullOrWhiteSpace(overlapText))
                    {
                        current.Append(overlapText);
                        current.AppendLine();
                        current.AppendLine();
                    }
                }

                if (current.Length > 0)
                {
                    current.AppendLine();
                    current.AppendLine();
                }

                // اگر overlap باعث پر شدن چانک شد،
                // پاراگراف را در چانک بعدی قرار بده.
                if (current.Length + paragraph.Length > _chunkSize)
                {
                    FlushCurrent(chunks, current);
                }

                current.Append(paragraph);
            }

            FlushCurrent(chunks, current);

            return chunks;
        }

        private List<string> SplitLargeParagraph(string text)
        {
            var result = new List<string>();

            // ابتدا بر اساس مرز جمله‌ها تقسیم می‌کنیم.
            string[] sentences = Regex.Split(
                text,
                @"(?<=[.!?؟؛])\s+");

            var current = new StringBuilder();

            foreach (string rawSentence in sentences)
            {
                string sentence = rawSentence.Trim();

                if (sentence.Length == 0)
                    continue;

                if (sentence.Length > _chunkSize)
                {
                    FlushCurrent(result, current);

                    SplitByWindow(sentence, result);
                    continue;
                }

                if (current.Length > 0 &&
                    current.Length + 1 + sentence.Length > _chunkSize)
                {
                    string previous = current.ToString().Trim();

                    FlushCurrent(result, current);

                    string tail = GetTail(previous, _overlap);

                    if (tail.Length > 0)
                    {
                        current.Append(tail);
                        current.Append(' ');
                    }
                }

                if (current.Length + sentence.Length > _chunkSize)
                    FlushCurrent(result, current);

                if (current.Length > 0)
                    current.Append(' ');

                current.Append(sentence);
            }

            FlushCurrent(result, current);

            return result;
        }

        private void SplitByWindow(
            string text,
            List<string> output)
        {
            int start = 0;
            int step = _chunkSize - _overlap;

            while (start < text.Length)
            {
                int length = Math.Min(
                    _chunkSize,
                    text.Length - start);

                string part = text
                    .Substring(start, length)
                    .Trim();

                if (part.Length > 0)
                    output.Add(part);

                if (start + length >= text.Length)
                    break;

                start += step;
            }
        }

        private string GetTail(string text, int length)
        {
            if (string.IsNullOrEmpty(text) || length == 0)
                return string.Empty;

            if (text.Length <= length)
                return text;

            return text.Substring(text.Length - length);
        }

        private void FlushCurrent(
            List<string> chunks,
            StringBuilder current)
        {
            string value = current.ToString().Trim();

            if (value.Length > 0)
                chunks.Add(value);

            current.Clear();
        }
    }
}