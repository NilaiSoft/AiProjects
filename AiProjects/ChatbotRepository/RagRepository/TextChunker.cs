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
            int chunkSize = 800,
            int overlap = 100)
        {
            if (chunkSize <= 0)
                throw new ArgumentException(
                    "chunkSize نامعتبر است.");

            if (overlap < 0 ||
                overlap >= chunkSize)
            {
                throw new ArgumentException(
                    "overlap نامعتبر است.");
            }

            _chunkSize = chunkSize;
            _overlap = overlap;
        }


        /// <summary>
        /// Identifies the chunking settings. Bump the trailing version if the splitting algorithm
        /// itself changes, so stored indexes are rebuilt on purpose and never silently mixed.
        /// </summary>
        public string Signature
        {
            get { return "size" + _chunkSize + "-overlap" + _overlap + "-v1"; }
        }

        public List<string> Split(
            string text)
        {
            List<string> chunks =
                new List<string>();

            if (string.IsNullOrWhiteSpace(text))
                return chunks;


            // =========================================
            // NORMALIZE
            // =========================================

            text =
                text
                    .Normalize()
                    .NormalizeDocumentText()
                    .Trim();


            // =========================================
            // SPLIT BY PARAGRAPHS
            // =========================================

            string[] paragraphs =
                text.Split(
                    new string[]
                    {
                    "\r\n\r\n",
                    "\n\n"
                    },
                    StringSplitOptions.RemoveEmptyEntries);


            StringBuilder currentChunk =
                new StringBuilder();


            foreach (string paragraph in paragraphs)
            {
                string cleanParagraph =
                    paragraph.Trim();


                if (string.IsNullOrWhiteSpace(
                    cleanParagraph))
                {
                    continue;
                }


                // =====================================
                // SMALL ENOUGH PARAGRAPH
                // =====================================

                if (
                    currentChunk.Length > 0 &&
                    currentChunk.Length +
                    cleanParagraph.Length +
                    2 >
                    _chunkSize)
                {
                    AddChunk(
                        chunks,
                        currentChunk.ToString());


                    currentChunk.Clear();
                }


                // =====================================
                // VERY LARGE PARAGRAPH
                // =====================================

                if (
                    cleanParagraph.Length >
                    _chunkSize)
                {
                    if (currentChunk.Length > 0)
                    {
                        AddChunk(
                            chunks,
                            currentChunk.ToString());

                        currentChunk.Clear();
                    }


                    List<string> largeParts =
                        SplitLargeText(
                            cleanParagraph);


                    foreach (string part
                        in largeParts)
                    {
                        AddChunk(
                            chunks,
                            part);
                    }


                    continue;
                }


                // =====================================
                // ADD PARAGRAPH
                // =====================================

                if (currentChunk.Length > 0)
                {
                    currentChunk.AppendLine();
                    currentChunk.AppendLine();
                }


                currentChunk.Append(
                    cleanParagraph);
            }


            // =========================================
            // LAST CHUNK
            // =========================================

            if (currentChunk.Length > 0)
            {
                AddChunk(
                    chunks,
                    currentChunk.ToString());
            }


            return chunks;
        }


        // =============================================
        // ADD CHUNK
        // =============================================

        private void AddChunk(
            List<string> chunks,
            string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return;


            string clean =
                text.Trim();


            if (!string.IsNullOrWhiteSpace(clean))
            {
                chunks.Add(clean);
            }
        }


        // =============================================
        // SPLIT LARGE TEXT
        // =============================================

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


                if (
                    start + length >=
                    text.Length)
                {
                    break;
                }


                start +=
                    _chunkSize - _overlap;
            }


            return result;
        }
    }
}
