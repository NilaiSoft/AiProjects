namespace AiProjects
{
    partial class frmQdrantBrowser
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlMain = new System.Windows.Forms.Panel();
            this.lblEmpty = new System.Windows.Forms.Label();
            this.flowChunks = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlPager = new System.Windows.Forms.Panel();
            this.lblPageInfo = new System.Windows.Forms.Label();
            this.btnPrev = new System.Windows.Forms.Button();
            this.btnNext = new System.Windows.Forms.Button();
            this.lblStatus = new System.Windows.Forms.Label();
            this.pnlToolbar = new System.Windows.Forms.Panel();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnClearSearch = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.lblPageSize = new System.Windows.Forms.Label();
            this.cmbPageSize = new System.Windows.Forms.ComboBox();
            this.chkSelectAll = new System.Windows.Forms.CheckBox();
            this.btnDeleteSelected = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.pnlTitle = new System.Windows.Forms.Panel();
            this.lblCollectionName = new System.Windows.Forms.Label();
            this.pnlChips = new System.Windows.Forms.Panel();
            this.pnlTitleLine = new System.Windows.Forms.Panel();
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.lstCollections = new System.Windows.Forms.ListBox();
            this.pnlConnection = new System.Windows.Forms.Panel();
            this.lblUrlCaption = new System.Windows.Forms.Label();
            this.txtQdrantUrl = new System.Windows.Forms.TextBox();
            this.btnConnect = new System.Windows.Forms.Button();
            this.lblConnStatus = new System.Windows.Forms.Label();
            this.lblCollections = new System.Windows.Forms.Label();
            this.pnlBrand = new System.Windows.Forms.Panel();
            this.lblBrandSub = new System.Windows.Forms.Label();
            this.lblBrand = new System.Windows.Forms.Label();
            this.pnlBrandAccent = new System.Windows.Forms.Panel();
            this.BtnRebuildVectors = new System.Windows.Forms.Button();
            this.pnlMain.SuspendLayout();
            this.pnlPager.SuspendLayout();
            this.pnlToolbar.SuspendLayout();
            this.pnlTitle.SuspendLayout();
            this.pnlSidebar.SuspendLayout();
            this.pnlConnection.SuspendLayout();
            this.pnlBrand.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlMain
            // 
            this.pnlMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.pnlMain.Controls.Add(this.lblEmpty);
            this.pnlMain.Controls.Add(this.flowChunks);
            this.pnlMain.Controls.Add(this.pnlPager);
            this.pnlMain.Controls.Add(this.lblStatus);
            this.pnlMain.Controls.Add(this.pnlToolbar);
            this.pnlMain.Controls.Add(this.pnlTitle);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(0, 0);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(960, 760);
            this.pnlMain.TabIndex = 0;
            // 
            // lblEmpty
            // 
            this.lblEmpty.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEmpty.Font = new System.Drawing.Font("Tahoma", 11F);
            this.lblEmpty.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblEmpty.Location = new System.Drawing.Point(0, 196);
            this.lblEmpty.Name = "lblEmpty";
            this.lblEmpty.Size = new System.Drawing.Size(960, 480);
            this.lblEmpty.TabIndex = 5;
            this.lblEmpty.Text = "در حال اتصال به Qdrant...";
            this.lblEmpty.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // flowChunks
            // 
            this.flowChunks.AutoScroll = true;
            this.flowChunks.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.flowChunks.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowChunks.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowChunks.Location = new System.Drawing.Point(0, 196);
            this.flowChunks.Name = "flowChunks";
            this.flowChunks.Padding = new System.Windows.Forms.Padding(20, 16, 20, 8);
            this.flowChunks.Size = new System.Drawing.Size(960, 480);
            this.flowChunks.TabIndex = 4;
            this.flowChunks.Visible = false;
            this.flowChunks.WrapContents = false;
            this.flowChunks.SizeChanged += new System.EventHandler(this.flowChunks_SizeChanged);
            // 
            // pnlPager
            // 
            this.pnlPager.BackColor = System.Drawing.Color.White;
            this.pnlPager.Controls.Add(this.lblPageInfo);
            this.pnlPager.Controls.Add(this.btnPrev);
            this.pnlPager.Controls.Add(this.btnNext);
            this.pnlPager.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlPager.Location = new System.Drawing.Point(0, 676);
            this.pnlPager.Name = "pnlPager";
            this.pnlPager.Padding = new System.Windows.Forms.Padding(14, 9, 14, 9);
            this.pnlPager.Size = new System.Drawing.Size(960, 58);
            this.pnlPager.TabIndex = 3;
            // 
            // lblPageInfo
            // 
            this.lblPageInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPageInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(90)))));
            this.lblPageInfo.Location = new System.Drawing.Point(134, 9);
            this.lblPageInfo.Name = "lblPageInfo";
            this.lblPageInfo.Size = new System.Drawing.Size(692, 40);
            this.lblPageInfo.TabIndex = 0;
            this.lblPageInfo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnPrev
            // 
            this.btnPrev.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPrev.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnPrev.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrev.Location = new System.Drawing.Point(826, 9);
            this.btnPrev.Name = "btnPrev";
            this.btnPrev.Size = new System.Drawing.Size(120, 40);
            this.btnPrev.TabIndex = 1;
            this.btnPrev.Text = "صفحهٔ قبل";
            this.btnPrev.UseVisualStyleBackColor = true;
            this.btnPrev.Click += new System.EventHandler(this.btnPrev_Click);
            // 
            // btnNext
            // 
            this.btnNext.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNext.Dock = System.Windows.Forms.DockStyle.Left;
            this.btnNext.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNext.Location = new System.Drawing.Point(14, 9);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(120, 40);
            this.btnNext.TabIndex = 2;
            this.btnNext.Text = "صفحهٔ بعد";
            this.btnNext.UseVisualStyleBackColor = true;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            // 
            // lblStatus
            // 
            this.lblStatus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.lblStatus.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblStatus.Location = new System.Drawing.Point(0, 734);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Padding = new System.Windows.Forms.Padding(20, 0, 20, 0);
            this.lblStatus.Size = new System.Drawing.Size(960, 26);
            this.lblStatus.TabIndex = 2;
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlToolbar
            // 
            this.pnlToolbar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.pnlToolbar.Controls.Add(this.BtnRebuildVectors);
            this.pnlToolbar.Controls.Add(this.txtSearch);
            this.pnlToolbar.Controls.Add(this.btnSearch);
            this.pnlToolbar.Controls.Add(this.btnClearSearch);
            this.pnlToolbar.Controls.Add(this.btnRefresh);
            this.pnlToolbar.Controls.Add(this.lblPageSize);
            this.pnlToolbar.Controls.Add(this.cmbPageSize);
            this.pnlToolbar.Controls.Add(this.chkSelectAll);
            this.pnlToolbar.Controls.Add(this.btnDeleteSelected);
            this.pnlToolbar.Controls.Add(this.btnAdd);
            this.pnlToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlToolbar.Location = new System.Drawing.Point(0, 96);
            this.pnlToolbar.Name = "pnlToolbar";
            this.pnlToolbar.Size = new System.Drawing.Size(960, 100);
            this.pnlToolbar.TabIndex = 1;
            // 
            // txtSearch
            // 
            this.txtSearch.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSearch.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.txtSearch.Location = new System.Drawing.Point(20, 15);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(780, 29);
            this.txtSearch.TabIndex = 0;
            this.txtSearch.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtSearch_KeyDown);
            // 
            // btnSearch
            // 
            this.btnSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(29)))), ((int)(((byte)(53)))));
            this.btnSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSearch.FlatAppearance.BorderSize = 0;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Location = new System.Drawing.Point(850, 13);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(90, 32);
            this.btnSearch.TabIndex = 1;
            this.btnSearch.Text = "جستجو";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // btnClearSearch
            // 
            this.btnClearSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClearSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClearSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearSearch.Location = new System.Drawing.Point(808, 13);
            this.btnClearSearch.Name = "btnClearSearch";
            this.btnClearSearch.Size = new System.Drawing.Size(36, 32);
            this.btnClearSearch.TabIndex = 2;
            this.btnClearSearch.Text = "✕";
            this.btnClearSearch.UseVisualStyleBackColor = true;
            this.btnClearSearch.Click += new System.EventHandler(this.btnClearSearch_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Location = new System.Drawing.Point(20, 56);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(96, 34);
            this.btnRefresh.TabIndex = 3;
            this.btnRefresh.Text = "بازخوانی";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // lblPageSize
            // 
            this.lblPageSize.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblPageSize.Location = new System.Drawing.Point(124, 56);
            this.lblPageSize.Name = "lblPageSize";
            this.lblPageSize.Size = new System.Drawing.Size(96, 34);
            this.lblPageSize.TabIndex = 4;
            this.lblPageSize.Text = "تعداد در هر صفحه";
            this.lblPageSize.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbPageSize
            // 
            this.cmbPageSize.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPageSize.FormattingEnabled = true;
            this.cmbPageSize.Items.AddRange(new object[] {
            "10",
            "20",
            "50",
            "100"});
            this.cmbPageSize.Location = new System.Drawing.Point(226, 61);
            this.cmbPageSize.Name = "cmbPageSize";
            this.cmbPageSize.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.cmbPageSize.Size = new System.Drawing.Size(70, 26);
            this.cmbPageSize.TabIndex = 5;
            this.cmbPageSize.SelectedIndexChanged += new System.EventHandler(this.cmbPageSize_SelectedIndexChanged);
            // 
            // chkSelectAll
            // 
            this.chkSelectAll.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.chkSelectAll.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkSelectAll.Location = new System.Drawing.Point(352, 56);
            this.chkSelectAll.Name = "chkSelectAll";
            this.chkSelectAll.Size = new System.Drawing.Size(120, 34);
            this.chkSelectAll.TabIndex = 6;
            this.chkSelectAll.Text = "انتخاب همه";
            this.chkSelectAll.UseVisualStyleBackColor = true;
            this.chkSelectAll.CheckedChanged += new System.EventHandler(this.chkSelectAll_CheckedChanged);
            // 
            // btnDeleteSelected
            // 
            this.btnDeleteSelected.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDeleteSelected.BackColor = System.Drawing.Color.White;
            this.btnDeleteSelected.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDeleteSelected.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(36)))), ((int)(((byte)(76)))));
            this.btnDeleteSelected.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteSelected.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(36)))), ((int)(((byte)(76)))));
            this.btnDeleteSelected.Location = new System.Drawing.Point(478, 56);
            this.btnDeleteSelected.Name = "btnDeleteSelected";
            this.btnDeleteSelected.Size = new System.Drawing.Size(170, 34);
            this.btnDeleteSelected.TabIndex = 7;
            this.btnDeleteSelected.Text = "حذف انتخاب‌شده‌ها (0)";
            this.btnDeleteSelected.UseVisualStyleBackColor = false;
            this.btnDeleteSelected.Click += new System.EventHandler(this.btnDeleteSelected_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(36)))), ((int)(((byte)(76)))));
            this.btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAdd.FlatAppearance.BorderSize = 0;
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.Location = new System.Drawing.Point(654, 56);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(140, 34);
            this.btnAdd.TabIndex = 8;
            this.btnAdd.Text = "+ افزودن چانک";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // pnlTitle
            // 
            this.pnlTitle.BackColor = System.Drawing.Color.White;
            this.pnlTitle.Controls.Add(this.lblCollectionName);
            this.pnlTitle.Controls.Add(this.pnlChips);
            this.pnlTitle.Controls.Add(this.pnlTitleLine);
            this.pnlTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTitle.Location = new System.Drawing.Point(0, 0);
            this.pnlTitle.Name = "pnlTitle";
            this.pnlTitle.Size = new System.Drawing.Size(960, 96);
            this.pnlTitle.TabIndex = 0;
            // 
            // lblCollectionName
            // 
            this.lblCollectionName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCollectionName.Font = new System.Drawing.Font("Tahoma", 16F, System.Drawing.FontStyle.Bold);
            this.lblCollectionName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblCollectionName.Location = new System.Drawing.Point(0, 0);
            this.lblCollectionName.Name = "lblCollectionName";
            this.lblCollectionName.Padding = new System.Windows.Forms.Padding(20, 12, 20, 0);
            this.lblCollectionName.Size = new System.Drawing.Size(960, 54);
            this.lblCollectionName.TabIndex = 0;
            this.lblCollectionName.Text = "—";
            // 
            // pnlChips
            // 
            this.pnlChips.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlChips.Location = new System.Drawing.Point(0, 54);
            this.pnlChips.Name = "pnlChips";
            this.pnlChips.Size = new System.Drawing.Size(960, 41);
            this.pnlChips.TabIndex = 1;
            this.pnlChips.Resize += new System.EventHandler(this.pnlChips_Resize);
            // 
            // pnlTitleLine
            // 
            this.pnlTitleLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(229)))), ((int)(((byte)(238)))));
            this.pnlTitleLine.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlTitleLine.Location = new System.Drawing.Point(0, 95);
            this.pnlTitleLine.Name = "pnlTitleLine";
            this.pnlTitleLine.Size = new System.Drawing.Size(960, 1);
            this.pnlTitleLine.TabIndex = 2;
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(29)))), ((int)(((byte)(53)))));
            this.pnlSidebar.Controls.Add(this.lstCollections);
            this.pnlSidebar.Controls.Add(this.pnlConnection);
            this.pnlSidebar.Controls.Add(this.lblCollections);
            this.pnlSidebar.Controls.Add(this.pnlBrand);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlSidebar.Location = new System.Drawing.Point(960, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(280, 760);
            this.pnlSidebar.TabIndex = 1;
            // 
            // lstCollections
            // 
            this.lstCollections.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(29)))), ((int)(((byte)(53)))));
            this.lstCollections.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lstCollections.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstCollections.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.lstCollections.FormattingEnabled = true;
            this.lstCollections.IntegralHeight = false;
            this.lstCollections.ItemHeight = 60;
            this.lstCollections.Location = new System.Drawing.Point(0, 112);
            this.lstCollections.Name = "lstCollections";
            this.lstCollections.Size = new System.Drawing.Size(280, 428);
            this.lstCollections.TabIndex = 0;
            this.lstCollections.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.lstCollections_DrawItem);
            this.lstCollections.SelectedIndexChanged += new System.EventHandler(this.lstCollections_SelectedIndexChanged);
            // 
            // pnlConnection
            // 
            this.pnlConnection.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(23)))), ((int)(((byte)(43)))));
            this.pnlConnection.Controls.Add(this.lblUrlCaption);
            this.pnlConnection.Controls.Add(this.txtQdrantUrl);
            this.pnlConnection.Controls.Add(this.btnConnect);
            this.pnlConnection.Controls.Add(this.lblConnStatus);
            this.pnlConnection.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlConnection.Location = new System.Drawing.Point(0, 540);
            this.pnlConnection.Name = "pnlConnection";
            this.pnlConnection.Size = new System.Drawing.Size(280, 220);
            this.pnlConnection.TabIndex = 1;
            // 
            // lblUrlCaption
            // 
            this.lblUrlCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(160)))), ((int)(((byte)(185)))));
            this.lblUrlCaption.Location = new System.Drawing.Point(16, 14);
            this.lblUrlCaption.Name = "lblUrlCaption";
            this.lblUrlCaption.Size = new System.Drawing.Size(248, 22);
            this.lblUrlCaption.TabIndex = 0;
            this.lblUrlCaption.Text = "آدرس Qdrant (محلی)";
            // 
            // txtQdrantUrl
            // 
            this.txtQdrantUrl.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(70)))));
            this.txtQdrantUrl.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtQdrantUrl.Font = new System.Drawing.Font("Consolas", 10F);
            this.txtQdrantUrl.ForeColor = System.Drawing.Color.White;
            this.txtQdrantUrl.Location = new System.Drawing.Point(16, 40);
            this.txtQdrantUrl.Name = "txtQdrantUrl";
            this.txtQdrantUrl.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtQdrantUrl.Size = new System.Drawing.Size(248, 27);
            this.txtQdrantUrl.TabIndex = 1;
            this.txtQdrantUrl.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtQdrantUrl_KeyDown);
            // 
            // btnConnect
            // 
            this.btnConnect.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(36)))), ((int)(((byte)(76)))));
            this.btnConnect.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnConnect.FlatAppearance.BorderSize = 0;
            this.btnConnect.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConnect.Font = new System.Drawing.Font("Tahoma", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnConnect.ForeColor = System.Drawing.Color.White;
            this.btnConnect.Location = new System.Drawing.Point(16, 76);
            this.btnConnect.Name = "btnConnect";
            this.btnConnect.Size = new System.Drawing.Size(248, 36);
            this.btnConnect.TabIndex = 2;
            this.btnConnect.Text = "ذخیره و اتصال";
            this.btnConnect.UseVisualStyleBackColor = false;
            this.btnConnect.Click += new System.EventHandler(this.btnConnect_Click);
            // 
            // lblConnStatus
            // 
            this.lblConnStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(160)))), ((int)(((byte)(185)))));
            this.lblConnStatus.Location = new System.Drawing.Point(16, 124);
            this.lblConnStatus.Name = "lblConnStatus";
            this.lblConnStatus.Size = new System.Drawing.Size(248, 84);
            this.lblConnStatus.TabIndex = 3;
            this.lblConnStatus.Text = "● در حال اتصال...";
            // 
            // lblCollections
            // 
            this.lblCollections.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblCollections.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.lblCollections.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(160)))), ((int)(((byte)(185)))));
            this.lblCollections.Location = new System.Drawing.Point(0, 82);
            this.lblCollections.Name = "lblCollections";
            this.lblCollections.Padding = new System.Windows.Forms.Padding(16, 0, 16, 0);
            this.lblCollections.Size = new System.Drawing.Size(280, 30);
            this.lblCollections.TabIndex = 2;
            this.lblCollections.Text = "کالکشن‌ها";
            this.lblCollections.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlBrand
            // 
            this.pnlBrand.Controls.Add(this.lblBrandSub);
            this.pnlBrand.Controls.Add(this.lblBrand);
            this.pnlBrand.Controls.Add(this.pnlBrandAccent);
            this.pnlBrand.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBrand.Location = new System.Drawing.Point(0, 0);
            this.pnlBrand.Name = "pnlBrand";
            this.pnlBrand.Size = new System.Drawing.Size(280, 82);
            this.pnlBrand.TabIndex = 3;
            // 
            // lblBrandSub
            // 
            this.lblBrandSub.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblBrandSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(160)))), ((int)(((byte)(185)))));
            this.lblBrandSub.Location = new System.Drawing.Point(0, 44);
            this.lblBrandSub.Name = "lblBrandSub";
            this.lblBrandSub.Padding = new System.Windows.Forms.Padding(16, 0, 16, 0);
            this.lblBrandSub.Size = new System.Drawing.Size(280, 35);
            this.lblBrandSub.TabIndex = 1;
            this.lblBrandSub.Text = "مرورگر داده‌های برداری";
            // 
            // lblBrand
            // 
            this.lblBrand.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblBrand.ForeColor = System.Drawing.Color.White;
            this.lblBrand.Location = new System.Drawing.Point(0, 0);
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Padding = new System.Windows.Forms.Padding(16, 8, 16, 0);
            this.lblBrand.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblBrand.Size = new System.Drawing.Size(280, 44);
            this.lblBrand.TabIndex = 0;
            this.lblBrand.Text = "Qdrant";
            this.lblBrand.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // pnlBrandAccent
            // 
            this.pnlBrandAccent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(36)))), ((int)(((byte)(76)))));
            this.pnlBrandAccent.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBrandAccent.Location = new System.Drawing.Point(0, 79);
            this.pnlBrandAccent.Name = "pnlBrandAccent";
            this.pnlBrandAccent.Size = new System.Drawing.Size(280, 3);
            this.pnlBrandAccent.TabIndex = 2;
            // 
            // BtnRebuildVectors
            // 
            this.BtnRebuildVectors.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.BtnRebuildVectors.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(36)))), ((int)(((byte)(76)))));
            this.BtnRebuildVectors.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnRebuildVectors.FlatAppearance.BorderSize = 0;
            this.BtnRebuildVectors.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnRebuildVectors.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.BtnRebuildVectors.ForeColor = System.Drawing.Color.White;
            this.BtnRebuildVectors.Location = new System.Drawing.Point(800, 56);
            this.BtnRebuildVectors.Name = "BtnRebuildVectors";
            this.BtnRebuildVectors.Size = new System.Drawing.Size(140, 34);
            this.BtnRebuildVectors.TabIndex = 9;
            this.BtnRebuildVectors.Text = "افزودن فایل";
            this.BtnRebuildVectors.UseVisualStyleBackColor = false;
            this.BtnRebuildVectors.Click += new System.EventHandler(this.btnIndexDocument_Click);
            // 
            // frmQdrantBrowser
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1240, 760);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlSidebar);
            this.Font = new System.Drawing.Font("Tahoma", 9F);
            this.MinimumSize = new System.Drawing.Size(1080, 640);
            this.Name = "frmQdrantBrowser";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Qdrant — مرورگر داده‌ها";
            this.pnlMain.ResumeLayout(false);
            this.pnlPager.ResumeLayout(false);
            this.pnlToolbar.ResumeLayout(false);
            this.pnlToolbar.PerformLayout();
            this.pnlTitle.ResumeLayout(false);
            this.pnlSidebar.ResumeLayout(false);
            this.pnlConnection.ResumeLayout(false);
            this.pnlConnection.PerformLayout();
            this.pnlBrand.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.Label lblEmpty;
        private System.Windows.Forms.FlowLayoutPanel flowChunks;
        private System.Windows.Forms.Panel pnlPager;
        private System.Windows.Forms.Label lblPageInfo;
        private System.Windows.Forms.Button btnPrev;
        private System.Windows.Forms.Button btnNext;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Panel pnlToolbar;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnClearSearch;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Label lblPageSize;
        private System.Windows.Forms.ComboBox cmbPageSize;
        private System.Windows.Forms.CheckBox chkSelectAll;
        private System.Windows.Forms.Button btnDeleteSelected;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Panel pnlTitle;
        private System.Windows.Forms.Label lblCollectionName;
        private System.Windows.Forms.Panel pnlChips;
        private System.Windows.Forms.Panel pnlTitleLine;
        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.ListBox lstCollections;
        private System.Windows.Forms.Panel pnlConnection;
        private System.Windows.Forms.Label lblUrlCaption;
        private System.Windows.Forms.TextBox txtQdrantUrl;
        private System.Windows.Forms.Button btnConnect;
        private System.Windows.Forms.Label lblConnStatus;
        private System.Windows.Forms.Label lblCollections;
        private System.Windows.Forms.Panel pnlBrand;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.Label lblBrandSub;
        private System.Windows.Forms.Panel pnlBrandAccent;
        private System.Windows.Forms.Button BtnRebuildVectors;
    }
}
