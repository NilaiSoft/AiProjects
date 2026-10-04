using System;
using System.Collections.Generic;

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
                throw new ArgumentException("chunkSize نامعتبر است.");

            if (overlap < 0 || overlap >= chunkSize)
                throw new ArgumentException("overlap نامعتبر است.");

            _chunkSize = chunkSize;
            _overlap = overlap;
        }

        public List<string> Split(string text)
        {
            List<string> chunks =
                new List<string>();

            if (string.IsNullOrWhiteSpace(text))
                return chunks;

            text = text.Normalize().NormalizeText();

            int start = 0;

            while (start < text.Length)
            {
                int length =
                    Math.Min(
                        _chunkSize,
                        text.Length - start);

                string chunk =
                    text.Substring(start, length).Trim();

                if (!string.IsNullOrWhiteSpace(chunk))
                {
                    chunks.Add(chunk);
                }

                if (start + length >= text.Length)
                    break;

                start +=
                    _chunkSize - _overlap;
            }

            return chunks;
        }
    }
}