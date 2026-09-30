using System;
using System.IO;
using System.Text;

namespace AiProjects
{
    public class DocumentTextExtractor
    {
        public string ExtractText(string filePath)
        {
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException(
                    "فایل پیدا نشد.",
                    filePath);
            }


            string extension =
                Path.GetExtension(filePath)
                    .ToLowerInvariant();


            if (extension == ".txt")
            {
                return File.ReadAllText(
                    filePath,
                    Encoding.UTF8);
            }


            if (extension == ".docx")
            {
                return ExtractDocx(
                    filePath);
            }


            throw new NotSupportedException(
                "فرمت فایل پشتیبانی نمی‌شود: " +
                extension);
        }


        private string ExtractDocx(
            string filePath)
        {
            StringBuilder text =
                new StringBuilder();


            using (
                WordprocessingDocument document =
                    WordprocessingDocument.Open(
                        filePath,
                        false))
            {
                if (
                    document.MainDocumentPart == null ||
                    document.MainDocumentPart.Document == null)
                {
                    return string.Empty;
                }


                Body body =
                    document.MainDocumentPart
                        .Document.Body;


                if (body == null)
                {
                    return string.Empty;
                }


                foreach (
                    Paragraph paragraph
                    in body.Elements<Paragraph>())
                {
                    string paragraphText =
                        paragraph.InnerText;


                    if (
                        !string.IsNullOrWhiteSpace(
                            paragraphText))
                    {
                        text.AppendLine(
                            paragraphText);
                    }
                }
            }


            return text.ToString();
        }
    }
}