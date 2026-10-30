using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using System.Windows.Forms;

namespace AiProjects.ChatbotRepository
{
    public class ConvertDataRag
    {
        private void MigrateJsonToSqlite()
        {
            string jsonPath =
                Path.Combine(
                    Application.StartupPath,
                    "Data",
                    "vectors.json");

            string databasePath =
                Path.Combine(
                    Application.StartupPath,
                    "Data",
                    "knowledge.db");

            if (!File.Exists(jsonPath))
            {
                MessageBox.Show("فایل vectors.json پیدا نشد.");
                return;
            }

            if (File.Exists(databasePath))
            {
                MessageBox.Show(
                    "فایل دیتابیس از قبل وجود دارد. " +
                    "برای جلوگیری از درج تکراری، انتقال لغو شد.");
                return;
            }

            string json =
                File.ReadAllText(jsonPath, Encoding.UTF8);

            JavaScriptSerializer serializer =
                new JavaScriptSerializer();

            serializer.MaxJsonLength = int.MaxValue;

            List<KnowledgeChunk> chunks =
                serializer.Deserialize<List<KnowledgeChunk>>(json);

            if (chunks == null)
                chunks = new List<KnowledgeChunk>();

            LocalVectorStore store =
                new LocalVectorStore(databasePath);

            store.AddRange(chunks);

            MessageBox.Show(
                "انتقال با موفقیت انجام شد.\r\n" +
                "تعداد قطعه‌های منتقل‌شده: " +
                chunks.Count);
        }
    }
}
