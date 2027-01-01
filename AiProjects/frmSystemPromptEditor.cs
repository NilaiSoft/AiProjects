
using System;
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
            public string PromptType { get; set; }
            public string Scope { get; set; }
            public bool IsActive { get; set; }

            public override string ToString()
            {
                if (Scope == PromptStore.ScopeGeneral)
                {
                    return "[چت عمومی] " + PromptKey +
                        (IsActive ? " (نقش پیش‌فرض)" : "");
                }

                return "[دیتا RAG - " + PromptType + "] " + PromptKey + " " +
                    (IsActive ? "فعال" : "غیرفعال");
            }
        }

        // ترتیب آیتم‌های cmbScope
        private const int ScopeIndexRag = 0;
        private const int ScopeIndexGeneral = 1;

        private string SelectedScope
        {
            get
            {
                return cmbScope.SelectedIndex == ScopeIndexGeneral
                    ? PromptStore.ScopeGeneral
                    : PromptStore.ScopeRag;
            }
        }

        private void SetScope(string scope)
        {
            cmbScope.SelectedIndex = scope == PromptStore.ScopeGeneral
                ? ScopeIndexGeneral
                : ScopeIndexRag;

            FillPromptTypes();
        }

        // پرامپت چت عمومی همیشه از نوع Role است؛ پرامپت RAG از نوع System یا Analyzer.
        private void FillPromptTypes()
        {
            cmbPromptType.Items.Clear();

            if (SelectedScope == PromptStore.ScopeGeneral)
                cmbPromptType.Items.Add(PromptStore.RoleType);
            else
                cmbPromptType.Items.AddRange(new object[] { "System", "Analyzer" });

            cmbPromptType.SelectedIndex = 0;
        }

        private void cmbScope_SelectedIndexChanged(object sender, EventArgs e)
        {
            FillPromptTypes();

            lblKey.Text = SelectedScope == PromptStore.ScopeGeneral
                ? "نام نقش:"
                : "کلید Prompt:";
        }

        public frmSystemPromptEditor()
        {
            InitializeComponent();

            _databaseFile = Path.Combine(
                Application.StartupPath,
                "Data",
                "knowledge.db");

            CreateTable();
            PromptStore.EnsureSchema();
            LoadPromptList();
        }

        // =========================================
        // DATABASE CONNECTION
        // =========================================

        private SQLiteConnection GetConnection()
        {
            return new SQLiteConnection(
                "Data Source=" + _databaseFile + ";Version=3;");
        }

        // =========================================
        // CREATE TABLE
        // =========================================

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
                        IsActive INTEGER NOT NULL DEFAULT 0,
                        PromptType TEXT NOT NULL DEFAULT 'System'
                    );";

                using (SQLiteCommand command =
                    new SQLiteCommand(createSql, connection))
                {
                    command.ExecuteNonQuery();
                }

                // بررسی وجود ستون IsActive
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

                // بررسی وجود ستون PromptType
                bool hasPromptType = false;

                using (SQLiteCommand command = new SQLiteCommand(
                    "PRAGMA table_info(SystemPrompts);", connection))
                using (SQLiteDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        if (reader["name"].ToString() == "PromptType")
                        {
                            hasPromptType = true;
                            break;
                        }
                    }
                }

                if (!hasPromptType)
                {
                    using (SQLiteCommand command = new SQLiteCommand(
                        @"ALTER TABLE SystemPrompts
                          ADD COLUMN PromptType TEXT NOT NULL DEFAULT 'System';",
                        connection))
                    {
                        command.ExecuteNonQuery();
                    }
                }

                // حذف ایندکس قبلی که فقط یک Prompt فعال در کل جدول مجاز می‌دانست
                using (SQLiteCommand command = new SQLiteCommand(
                    @"DROP INDEX IF EXISTS UX_SystemPrompts_OneActive;",
                    connection))
                {
                    command.ExecuteNonQuery();
                }

                // اگر از هر نوع چند رکورد فعال وجود داشته باشد،
                // فقط آخرین رکورد فعال باقی می‌ماند.
                using (SQLiteCommand command = new SQLiteCommand(@"
                    UPDATE SystemPrompts
                    SET IsActive = 0
                    WHERE IsActive = 1
                      AND Id NOT IN
                      (
                          SELECT MAX(Id)
                          FROM SystemPrompts
                          WHERE IsActive = 1
                          GROUP BY PromptType
                      );", connection))
                {
                    command.ExecuteNonQuery();
                }

                // اگر یک نوع هیچ Prompt فعالی نداشته باشد،
                // آخرین رکورد آن نوع فعال می‌شود.
                using (SQLiteCommand command = new SQLiteCommand(@"
                    UPDATE SystemPrompts
                    SET IsActive = 1
                    WHERE Id IN
                    (
                        SELECT MAX(Id)
                        FROM SystemPrompts
                        GROUP BY PromptType
                        HAVING SUM(IsActive) = 0
                    );", connection))
                {
                    command.ExecuteNonQuery();
                }

                // تضمین فعال بودن حداکثر یک رکورد از هر نوع
                using (SQLiteCommand command = new SQLiteCommand(@"
                    CREATE UNIQUE INDEX IF NOT EXISTS
                    UX_SystemPrompts_OneActivePerType
                    ON SystemPrompts(PromptType)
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
                        SELECT Id, PromptKey, PromptType, Scope, IsActive
                        FROM SystemPrompts
                        ORDER BY Scope, PromptType, Id DESC;";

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
                                PromptType = reader["PromptType"].ToString(),
                                Scope = reader["Scope"].ToString(),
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
                        SELECT PromptKey, PromptText,
                               PromptType, Scope, IsActive, UpdatedAt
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

                                SetScope(reader["Scope"].ToString());

                                cmbPromptType.SelectedItem =
                                    reader["PromptType"].ToString();

                                // نوع و کاربرد Prompt ذخیره‌شده قابل تغییر نیست.
                                cmbScope.Enabled = false;
                                cmbPromptType.Enabled = false;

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

                                lblStatus.Text =
                                    "Prompt انتخاب‌شده بارگذاری شد.";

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

            SetScope(PromptStore.ScopeRag);
            cmbScope.Enabled = true;
            cmbPromptType.Enabled = true;

            lblUpdatedAt.Text = "Prompt جدید";

            lblActive.Text = "وضعیت: هنوز ذخیره نشده";
            lblActive.ForeColor = Color.Gray;

            btnSetActive.Enabled = false;

            lblStatus.Text = "اطلاعات Prompt جدید را وارد کنید.";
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
                MessageBox.Show("لطفاً کلید Prompt را وارد کنید.");
                txtPromptKey.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(promptText))
            {
                MessageBox.Show("متن Prompt نمی‌تواند خالی باشد.");
                txtPrompt.Focus();
                return;
            }

            if (cmbPromptType.SelectedItem == null)
            {
                MessageBox.Show("نوع Prompt را انتخاب کنید.");
                return;
            }

            string promptType = cmbPromptType.SelectedItem.ToString();

            string scope = SelectedScope;

            bool validType = scope == PromptStore.ScopeGeneral
                ? promptType == PromptStore.RoleType
                : promptType == "System" || promptType == "Analyzer";

            if (!validType)
            {
                MessageBox.Show("نوع Prompt معتبر نیست.");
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
                                PromptType,
                                Scope,
                                IsActive,
                                UpdatedAt
                            )
                            VALUES
                            (
                                @key,
                                @prompt,
                                @type,
                                @scope,
                                0,
                                @updatedAt
                            );";

                        using (SQLiteCommand command =
                            new SQLiteCommand(sql, connection))
                        {
                            command.Parameters.AddWithValue("@key", promptKey);
                            command.Parameters.AddWithValue("@prompt", promptText);
                            command.Parameters.AddWithValue("@type", promptType);
                            command.Parameters.AddWithValue("@scope", scope);
                            command.Parameters.AddWithValue("@updatedAt", updatedAt);

                            command.ExecuteNonQuery();
                        }

                        _selectedPromptId =
                            Convert.ToInt32(connection.LastInsertRowId);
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

                if (message.IndexOf("UNIQUE",
                    StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    message =
                        "این PromptKey قبلاً ثبت شده است. یک کلید دیگر انتخاب کنید.";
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

            PromptItem item = cmbPrompts.SelectedItem as PromptItem;

            if (item == null)
                return;

            DialogResult result = MessageBox.Show(
                "Prompt فعال قبلی از همین نوع غیرفعال خواهد شد. ادامه می‌دهید؟",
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
                        // غیرفعال کردن Prompt فعال قبلی از همین نوع
                        using (SQLiteCommand command =
                            new SQLiteCommand(connection))
                        {
                            command.Transaction = transaction;

                            command.CommandText = @"
                                UPDATE SystemPrompts
                                SET IsActive = 0
                                WHERE PromptType = @type;";

                            command.Parameters.AddWithValue(
                                "@type", item.PromptType);

                            command.ExecuteNonQuery();

                            // فعال کردن Prompt انتخاب‌شده
                            command.Parameters.Clear();

                            command.CommandText = @"
                                UPDATE SystemPrompts
                                SET IsActive = 1,
                                    UpdatedAt = @updatedAt
                                WHERE Id = @id
                                  AND PromptType = @type;";

                            command.Parameters.AddWithValue(
                                "@updatedAt",
                                DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));

                            command.Parameters.AddWithValue(
                                "@id", _selectedPromptId);

                            command.Parameters.AddWithValue(
                                "@type", item.PromptType);

                            int affectedRows = command.ExecuteNonQuery();

                            if (affectedRows == 0)
                                throw new Exception("Prompt انتخاب‌شده پیدا نشد.");

                            transaction.Commit();
                        }
                    }
                }

                LoadPromptList(_selectedPromptId);

                lblStatus.Text = "Prompt با موفقیت فعال شد.";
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

            PromptItem item = cmbPrompts.SelectedItem as PromptItem;

            if (item == null)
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
                        bool wasActive = false;

                        using (SQLiteCommand check = new SQLiteCommand(
                            @"SELECT IsActive
                              FROM SystemPrompts
                              WHERE Id = @id;",
                            connection,
                            transaction))
                        {
                            check.Parameters.AddWithValue(
                                "@id", _selectedPromptId);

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
                            delete.Parameters.AddWithValue(
                                "@id", _selectedPromptId);

                            delete.ExecuteNonQuery();
                        }

                        // اگر Prompt فعال حذف شد،
                        // آخرین Prompt باقی‌مانده از همان نوع فعال شود.
                        if (wasActive)
                        {
                            using (SQLiteCommand activate = new SQLiteCommand(@"
                                UPDATE SystemPrompts
                                SET IsActive = 1
                                WHERE Id =
                                (
                                    SELECT Id
                                    FROM SystemPrompts
                                    WHERE PromptType = @type
                                    ORDER BY Id DESC
                                    LIMIT 1
                                );", connection, transaction))
                            {
                                activate.Parameters.AddWithValue(
                                    "@type", item.PromptType);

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

        // =========================================
        // COMBOBOX EVENT
        // =========================================

        private void cmbPrompts_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            LoadSelectedPrompt();
        }

        // =========================================
        // CLEAR EDITOR
        // =========================================

        private void ClearEditor()
        {
            _selectedPromptId = 0;

            txtPromptKey.Clear();
            txtPrompt.Clear();

            SetScope(PromptStore.ScopeRag);
            cmbScope.Enabled = true;
            cmbPromptType.Enabled = true;

            lblUpdatedAt.Text = "";
            lblActive.Text = "Prompt انتخاب نشده";
            lblActive.ForeColor = Color.Gray;

            btnSetActive.Enabled = false;
        }
    }
}
