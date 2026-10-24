using System;
using System.IO;
using System.Linq;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

public static class DocumentTextReader
{
    public static string ReadText(string filePath)
    {
        string extension = Path.GetExtension(filePath)
            .ToLowerInvariant();

        switch (extension)
        {
            case ".txt":
                return File.ReadAllText(filePath);

            case ".docx":
                return ReadDocx(filePath);

            default:
                throw new NotSupportedException(
                    "فرمت فایل پشتیبانی نمی‌شود: " + extension);
        }
    }

    private static string ReadDocx(string filePath)
    {
        using (var document =
            WordprocessingDocument.Open(filePath, false))
        {
            var body = document.MainDocumentPart?
                .Document?.Body;

            if (body == null)
                return string.Empty;

            return string.Join(
                Environment.NewLine,
                body.Descendants<Paragraph>()
                    .Select(p => p.InnerText));
        }
    }
}