using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AiProjects
{
    public partial class frmSystemPromptEditor : Form
    {
        private readonly string _databaseFile;
        public frmSystemPromptEditor()
        {
            _databaseFile = Path.Combine(
                Application.StartupPath,
                "Data",
                "knowledge.db");

            InitializeComponent();

            CreateTable();
            LoadPrompt();
        }

        private void btnReload_Click(object sender, EventArgs e)
        {
            LoadPrompt();
        }

        private void CreateTable()
        {
            using (SQLiteConnection connection =
                new SQLiteConnection(
                    "Data Source=" + _databaseFile + ";Version=3;"))
            {
                connection.Open();

                string sql = @"
            CREATE TABLE IF NOT EXISTS SystemPrompts
            (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                PromptKey TEXT NOT NULL UNIQUE,
                PromptText TEXT NOT NULL,
                UpdatedAt TEXT NOT NULL
            );";

                using (SQLiteCommand command =
                    new SQLiteCommand(sql, connection))
                {
                    command.ExecuteNonQuery();
                }
            }
        }

        private void LoadPrompt()
        {
            try
            {
                if (!File.Exists(_databaseFile))
                {
                    lblStatus.Text = "فایل دیتابیس پیدا نشد.";
                    return;
                }

                using (SQLiteConnection connection =
                    new SQLiteConnection(
                        "Data Source=" + _databaseFile + ";Version=3;"))
                {
                    connection.Open();

                    string sql = @"
                SELECT PromptText, UpdatedAt
                FROM SystemPrompts
                WHERE PromptKey = @key
                LIMIT 1;";

                    using (SQLiteCommand command =
                        new SQLiteCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@key", "Default");

                        using (SQLiteDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                txtPrompt.Text = reader["PromptText"].ToString();

                                lblUpdatedAt.Text =
                                    "آخرین ویرایش: " +
                                    reader["UpdatedAt"].ToString();

                                lblStatus.Text = "متن System Prompt بارگذاری شد.";
                            }
                            else
                            {
                                txtPrompt.Clear();

                                lblUpdatedAt.Text = "هنوز ثبت نشده است.";
                                lblStatus.Text = "System Prompt در دیتابیس وجود ندارد.";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                lblStatus.Text = "خطا در بارگذاری System Prompt";

                MessageBox.Show(
                    "خطا در بارگذاری اطلاعات:\r\n" + ex.Message,
                    "خطا",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string prompt = txtPrompt.Text;

            if (string.IsNullOrWhiteSpace(prompt))
            {
                MessageBox.Show(
                    "متن System Prompt نمی‌تواند خالی باشد.",
                    "هشدار",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            DialogResult result = MessageBox.Show(
                "آیا از ذخیره تغییرات System Prompt اطمینان دارید؟",
                "تأیید ذخیره",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                using (SQLiteConnection connection =
                    new SQLiteConnection(
                        "Data Source=" + _databaseFile + ";Version=3;"))
                {
                    connection.Open();

                    using (SQLiteTransaction transaction =
                        connection.BeginTransaction())
                    {
                        string sql = @"
                    INSERT INTO SystemPrompts
                    (
                        PromptKey,
                        PromptText,
                        UpdatedAt
                    )
                    VALUES
                    (
                        @key,
                        @prompt,
                        @updatedAt
                    )
                    ON CONFLICT(PromptKey)
                    DO UPDATE SET
                        PromptText = excluded.PromptText,
                        UpdatedAt = excluded.UpdatedAt;";

                        using (SQLiteCommand command =
                            new SQLiteCommand(sql, connection, transaction))
                        {
                            command.Parameters.Add(
                                "@key", DbType.String).Value = "Default";

                            command.Parameters.Add(
                                "@prompt", DbType.String).Value = prompt;

                            command.Parameters.Add(
                                "@updatedAt", DbType.String).Value =
                                DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                            command.ExecuteNonQuery();
                        }

                        transaction.Commit();
                    }

                    // بررسی صحت ذخیره‌سازی
                    string savedPrompt;

                    using (SQLiteCommand command =
                        new SQLiteCommand(
                            "SELECT PromptText FROM SystemPrompts WHERE PromptKey=@key",
                            connection))
                    {
                        command.Parameters.AddWithValue("@key", "Default");

                        savedPrompt = Convert.ToString(
                            command.ExecuteScalar());
                    }

                    if (savedPrompt != prompt)
                    {
                        throw new Exception(
                            "متن ذخیره‌شده با متن اصلی مطابقت ندارد.");
                    }
                }

                lblStatus.Text = "تغییرات با موفقیت ذخیره شد.";
                lblStatus.ForeColor = Color.Green;

                lblUpdatedAt.Text =
                    "آخرین ویرایش: " +
                    DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                MessageBox.Show(
                    "System Prompt با موفقیت ذخیره شد.\r\n\r\n" +
                    "تعداد کاراکترها: " + prompt.Length.ToString("N0"),
                    "ذخیره موفق",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                lblStatus.Text = "خطا در ذخیره اطلاعات";
                lblStatus.ForeColor = Color.Red;

                MessageBox.Show(
                    "خطا در ذخیره System Prompt:\r\n" + ex.ToString(),
                    "خطا",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
