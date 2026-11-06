using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace AiProjects
{
    public partial class frmSystemPromptEditor : Form
    {
        private readonly string _databaseFile;
        private int _selectedPromptId = 0;

        private class PromptItem
        {
            public int Id { get; set; }
            public string PromptKey { get; set; }
            public bool IsActive { get; set; }

            public override string ToString()
            {
                return PromptKey +
                    (IsActive ? "  [فعال]" : "  [غیرفعال]");
            }
        }

        public frmSystemPromptEditor()
        {
            InitializeComponent();

            _databaseFile = Path.Combine(
                Application.StartupPath,
                "Data",
                "knowledge.db");

            CreateTable();
            LoadPromptList();
        }

        // =========================================
        // DATABASE
        // =========================================

        private SQLiteConnection GetConnection()
        {
            return new SQLiteConnection(
                "Data Source=" + _databaseFile + ";Version=3;");
        }

        private void CreateTable()
        {
            string folder = Path.GetDirectoryName(_databaseFile);

            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            using (SQLiteConnection connection = GetConnection())
            {
                connection.Open();

                string createSql = @"
                    CREATE TABLE IF NOT EXISTS SystemPrompts
                    (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        PromptKey TEXT NOT NULL UNIQUE,
                        PromptText TEXT NOT NULL,
                        UpdatedAt TEXT NOT NULL,
                        IsActive INTEGER NOT NULL DEFAULT 0
                    );";

                using (SQLiteCommand command =
                    new SQLiteCommand(createSql, connection))
                {
                    command.ExecuteNonQuery();
                }

                // بررسی وجود ستون IsActive برای دیتابیس قدیمی
                bool hasIsActive = false;

                using (SQLiteCommand command = new SQLiteCommand(
                    "PRAGMA table_info(SystemPrompts);", connection))
                using (SQLiteDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        if (reader["name"].ToString() == "IsActive")
                        {
                            hasIsActive = true;
                            break;
                        }
                    }
                }

                if (!hasIsActive)
                {
                    using (SQLiteCommand command = new SQLiteCommand(
                        @"ALTER TABLE SystemPrompts
                          ADD COLUMN IsActive INTEGER NOT NULL DEFAULT 0;",
                        connection))
                    {
                        command.ExecuteNonQuery();
                    }
                }

                // اگر هیچ Prompt فعالی وجود ندارد، اولین رکورد فعال شود.
                using (SQLiteCommand command = new SQLiteCommand(
                    "SELECT COUNT(*) FROM SystemPrompts WHERE IsActive = 1;",
                    connection))
                {
                    int activeCount = Convert.ToInt32(
                        command.ExecuteScalar());

                    if (activeCount == 0)
                    {
                        using (SQLiteCommand activate = new SQLiteCommand(@"
                            UPDATE SystemPrompts
                            SET IsActive = 1
                            WHERE Id = (
                                SELECT Id
                                FROM SystemPrompts
                                WHERE PromptKey = 'Default'
                                LIMIT 1
                            );", connection))
                        {
                            activate.ExecuteNonQuery();
                        }
                    }
                }

                // تضمین فعال بودن حداکثر یک رکورد
                using (SQLiteCommand command = new SQLiteCommand(@"
                    CREATE UNIQUE INDEX IF NOT EXISTS
                    UX_SystemPrompts_OneActive
                    ON SystemPrompts(IsActive)
                    WHERE IsActive = 1;", connection))
                {
                    command.ExecuteNonQuery();
                }
            }
        }

        // =========================================
        // LOAD PROMPT LIST
        // =========================================

        private void LoadPromptList(int selectedId = 0)
        {
            try
            {
                cmbPrompts.Items.Clear();

                using (SQLiteConnection connection = GetConnection())
                {
                    connection.Open();

                    string sql = @"
                        SELECT Id, PromptKey, IsActive
                        FROM SystemPrompts
                        ORDER BY Id DESC;";

                    using (SQLiteCommand command =
                        new SQLiteCommand(sql, connection))
                    using (SQLiteDataReader reader = command.ExecuteReader())
                    {
                        int selectedIndex = -1;

                        while (reader.Read())
                        {
                            PromptItem item = new PromptItem
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                PromptKey = reader["PromptKey"].ToString(),
                                IsActive = Convert.ToInt32(reader["IsActive"]) == 1
                            };

                            cmbPrompts.Items.Add(item);

                            if (item.Id == selectedId)
                                selectedIndex = cmbPrompts.Items.Count - 1;
                        }

                        if (selectedIndex >= 0)
                            cmbPrompts.SelectedIndex = selectedIndex;
                        else if (cmbPrompts.Items.Count > 0)
                            cmbPrompts.SelectedIndex = 0;
                        else
                            ClearEditor();
                    }
                }

                lblStatus.Text = "فهرست Promptها بارگذاری شد.";
                lblStatus.ForeColor = Color.Green;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "خطا در بارگذاری فهرست Promptها:\r\n" + ex.Message,
                    "خطا",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =========================================
        // LOAD SELECTED PROMPT
        // =========================================

        private void LoadSelectedPrompt()
        {
            PromptItem item = cmbPrompts.SelectedItem as PromptItem;

            if (item == null)
                return;

            try
            {
                using (SQLiteConnection connection = GetConnection())
                {
                    connection.Open();

                    string sql = @"
                        SELECT PromptKey, PromptText, IsActive, UpdatedAt
                        FROM SystemPrompts
                        WHERE Id = @id
                        LIMIT 1;";

                    using (SQLiteCommand command =
                        new SQLiteCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@id", item.Id);

                        using (SQLiteDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                _selectedPromptId = item.Id;

                                txtPromptKey.Text =
                                    reader["PromptKey"].ToString();

                                txtPrompt.Text =
                                    reader["PromptText"].ToString();

                                bool isActive =
                                    Convert.ToInt32(reader["IsActive"]) == 1;

                                lblUpdatedAt.Text =
                                    "آخرین ویرایش: " +
                                    reader["UpdatedAt"].ToString();

                                lblActive.Text = isActive
                                    ? "وضعیت: فعال"
                                    : "وضعیت: غیرفعال";

                                lblActive.ForeColor = isActive
                                    ? Color.Green
                                    : Color.DarkOrange;

                                btnSetActive.Enabled = !isActive;

                                lblStatus.Text = "Prompt انتخاب‌شده بارگذاری شد.";
                                lblStatus.ForeColor = Color.Green;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "خطا در بارگذاری Prompt:\r\n" + ex.Message,
                    "خطا",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =========================================
        // NEW PROMPT
        // =========================================

        private void btnNew_Click(object sender, EventArgs e)
        {
            _selectedPromptId = 0;

            cmbPrompts.SelectedIndex = -1;

            txtPromptKey.Clear();
            txtPrompt.Clear();

            lblUpdatedAt.Text = "Prompt جدید";
            lblActive.Text = "وضعیت: هنوز ذخیره نشده";
            lblActive.ForeColor = Color.Gray;

            btnSetActive.Enabled = false;

            lblStatus.Text = "متن و کلید Prompt جدید را وارد کنید.";
            lblStatus.ForeColor = Color.Blue;

            txtPromptKey.Focus();
        }

        // =========================================
        // SAVE PROMPT
        // =========================================

        private void btnSave_Click(object sender, EventArgs e)
        {
            string promptKey = txtPromptKey.Text.Trim();
            string promptText = txtPrompt.Text;

            if (string.IsNullOrWhiteSpace(promptKey))
            {
                MessageBox.Show(
                    "لطفاً نام یا کلید Prompt را وارد کنید.");

                txtPromptKey.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(promptText))
            {
                MessageBox.Show(
                    "متن System Prompt نمی‌تواند خالی باشد.");

                txtPrompt.Focus();
                return;
            }

            try
            {
                using (SQLiteConnection connection = GetConnection())
                {
                    connection.Open();

                    string updatedAt =
                        DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                    if (_selectedPromptId == 0)
                    {
                        string sql = @"
                            INSERT INTO SystemPrompts
                            (
                                PromptKey,
                                PromptText,
                                IsActive,
                                UpdatedAt
                            )
                            VALUES
                            (
                                @key,
                                @prompt,
                                0,
                                @updatedAt
                            );";

                        using (SQLiteCommand command =
                            new SQLiteCommand(sql, connection))
                        {
                            command.Parameters.AddWithValue("@key", promptKey);
                            command.Parameters.AddWithValue("@prompt", promptText);
                            command.Parameters.AddWithValue("@updatedAt", updatedAt);

                            command.ExecuteNonQuery();
                        }

                        _selectedPromptId = Convert.ToInt32(
                            connection.LastInsertRowId);
                    }
                    else
                    {
                        string sql = @"
                            UPDATE SystemPrompts
                            SET PromptKey = @key,
                                PromptText = @prompt,
                                UpdatedAt = @updatedAt
                            WHERE Id = @id;";

                        using (SQLiteCommand command =
                            new SQLiteCommand(sql, connection))
                        {
                            command.Parameters.AddWithValue("@key", promptKey);
                            command.Parameters.AddWithValue("@prompt", promptText);
                            command.Parameters.AddWithValue("@updatedAt", updatedAt);
                            command.Parameters.AddWithValue("@id", _selectedPromptId);

                            command.ExecuteNonQuery();
                        }
                    }
                }

                LoadPromptList(_selectedPromptId);

                lblStatus.Text = "Prompt با موفقیت ذخیره شد.";
                lblStatus.ForeColor = Color.Green;

                MessageBox.Show(
                    "Prompt با موفقیت ذخیره شد.",
                    "ذخیره موفق",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (SQLiteException ex)
            {
                string message = ex.Message;

                if (message.Contains("UNIQUE"))
                {
                    message = "این PromptKey قبلاً ثبت شده است. یک کلید دیگر انتخاب کنید.";
                }

                MessageBox.Show(
                    message,
                    "خطا در ذخیره",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "خطا در ذخیره Prompt:\r\n" + ex.Message,
                    "خطا",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =========================================
        // SET ACTIVE PROMPT
        // =========================================

        private void btnSetActive_Click(object sender, EventArgs e)
        {
            if (_selectedPromptId <= 0)
                return;

            DialogResult result = MessageBox.Show(
                "با فعال‌سازی این Prompt، Prompt فعال قبلی غیرفعال خواهد شد. ادامه می‌دهید؟",
                "تأیید فعال‌سازی",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                using (SQLiteConnection connection = GetConnection())
                {
                    connection.Open();

                    using (SQLiteTransaction transaction =
                        connection.BeginTransaction())
                    {
                        using (SQLiteCommand command =
                            new SQLiteCommand(connection))
                        {
                            command.Transaction = transaction;

                            command.CommandText = @"
                                UPDATE SystemPrompts
                                SET IsActive = 0;";

                            command.ExecuteNonQuery();

                            command.CommandText = @"
                                UPDATE SystemPrompts
                                SET IsActive = 1,
                                    UpdatedAt = @updatedAt
                                WHERE Id = @id;";

                            command.Parameters.AddWithValue(
                                "@updatedAt",
                                DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));

                            command.Parameters.AddWithValue(
                                "@id", _selectedPromptId);

                            int affectedRows = command.ExecuteNonQuery();

                            if (affectedRows == 0)
                                throw new Exception("Prompt انتخاب‌شده پیدا نشد.");

                            transaction.Commit();
                        }
                    }
                }

                LoadPromptList(_selectedPromptId);

                lblStatus.Text = "Prompt انتخاب‌شده فعال شد.";
                lblStatus.ForeColor = Color.Green;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "خطا در فعال‌سازی Prompt:\r\n" + ex.Message,
                    "خطا",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =========================================
        // DELETE PROMPT
        // =========================================

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedPromptId <= 0)
                return;

            DialogResult result = MessageBox.Show(
                "آیا از حذف این Prompt اطمینان دارید؟",
                "تأیید حذف",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            try
            {
                using (SQLiteConnection connection = GetConnection())
                {
                    connection.Open();

                    using (SQLiteTransaction transaction =
                        connection.BeginTransaction())
                    {
                        bool wasActive;

                        using (SQLiteCommand check = new SQLiteCommand(
                            @"SELECT IsActive FROM SystemPrompts WHERE Id = @id;",
                            connection,
                            transaction))
                        {
                            check.Parameters.AddWithValue("@id", _selectedPromptId);

                            object value = check.ExecuteScalar();

                            if (value == null)
                                throw new Exception("Prompt پیدا نشد.");

                            wasActive = Convert.ToInt32(value) == 1;
                        }

                        using (SQLiteCommand delete = new SQLiteCommand(
                            "DELETE FROM SystemPrompts WHERE Id = @id;",
                            connection,
                            transaction))
                        {
                            delete.Parameters.AddWithValue("@id", _selectedPromptId);
                            delete.ExecuteNonQuery();
                        }

                        // اگر Prompt حذف‌شده فعال بود، اولین رکورد باقی‌مانده فعال شود.
                        if (wasActive)
                        {
                            using (SQLiteCommand activate = new SQLiteCommand(@"
                                UPDATE SystemPrompts
                                SET IsActive = 1
                                WHERE Id = (
                                    SELECT Id
                                    FROM SystemPrompts
                                    ORDER BY Id DESC
                                    LIMIT 1
                                );", connection, transaction))
                            {
                                activate.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();
                    }
                }

                _selectedPromptId = 0;
                LoadPromptList();

                lblStatus.Text = "Prompt حذف شد.";
                lblStatus.ForeColor = Color.Green;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "خطا در حذف Prompt:\r\n" + ex.Message,
                    "خطا",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =========================================
        // RELOAD
        // =========================================

        private void btnReload_Click(object sender, EventArgs e)
        {
            LoadPromptList(_selectedPromptId);
        }

        private void cmbPrompts_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            LoadSelectedPrompt();
        }

        private void ClearEditor()
        {
            _selectedPromptId = 0;

            txtPromptKey.Clear();
            txtPrompt.Clear();

            lblUpdatedAt.Text = "";
            lblActive.Text = "وضعیت: Prompt انتخاب نشده";
            lblActive.ForeColor = Color.Gray;

            btnSetActive.Enabled = false;
        }
    }
}