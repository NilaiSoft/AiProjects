using System;
using System.IO;
using System.Text;
using System.Linq;
using System.IO.Compression;
using System.Xml.Linq;

namespace AiProjects
{
    public static class DocumentTextReader
    {
        public static string ReadText(string filePath)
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

            switch (extension)
            {
                case ".txt":
                    return File.ReadAllText(
                        filePath,
                        Encoding.UTF8);

                case ".docx":
                    return ReadDocx(filePath);

                case ".doc":
                    throw new NotSupportedException(
                        "فایل DOC قدیمی مستقیماً پشتیبانی نمی‌شود. " +
                        "آن را در Microsoft Word به DOCX تبدیل کن.");

                default:
                    throw new NotSupportedException(
                        "فرمت فایل پشتیبانی نمی‌شود: " +
                        extension);
            }
        }

        private static string ReadDocx(string filePath)
        {
            using (ZipArchive archive =
                ZipFile.OpenRead(filePath))
            {
                ZipArchiveEntry entry =
                    archive.GetEntry(
                        "word/document.xml");

                if (entry == null)
                {
                    throw new InvalidDataException(
                        "ساختار فایل DOCX معتبر نیست.");
                }

                using (Stream stream = entry.Open())
                {
                    XDocument document =
                        XDocument.Load(stream);

                    XNamespace ns =
                        "http://schemas.openxmlformats.org/" +
                        "wordprocessingml/2006/main";

                    StringBuilder result =
                        new StringBuilder();

                    foreach (XElement paragraph in
                        document.Descendants(ns + "p"))
                    {
                        string paragraphText =
                            string.Concat(
                                paragraph
                                    .Descendants()
                                    .Where(e =>
                                        e.Name == ns + "t" ||
                                        e.Name == ns + "tab" ||
                                        e.Name == ns + "br")
                                    .Select(e =>
                                    {
                                        if (e.Name == ns + "tab")
                                            return "\t";

                                        if (e.Name == ns + "br")
                                            return "\n";

                                        return e.Value;
                                    }));

                        result.AppendLine(paragraphText);
                    }

                    return result.ToString();
                }
            }
        }
    }
}