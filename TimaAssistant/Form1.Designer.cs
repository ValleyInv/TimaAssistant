namespace TimaAssistant
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            fileToolStripMenuItem = new ToolStripMenuItem();
            newToolStripMenuItem = new ToolStripMenuItem();
            openToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator = new ToolStripSeparator();
            saveToolStripMenuItem = new ToolStripMenuItem();
            saveAsToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            printToolStripMenuItem = new ToolStripMenuItem();
            printPreviewToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator2 = new ToolStripSeparator();
            exitToolStripMenuItem = new ToolStripMenuItem();
            editToolStripMenuItem = new ToolStripMenuItem();
            undoToolStripMenuItem = new ToolStripMenuItem();
            redoToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator3 = new ToolStripSeparator();
            cutToolStripMenuItem = new ToolStripMenuItem();
            copyToolStripMenuItem = new ToolStripMenuItem();
            pasteToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator4 = new ToolStripSeparator();
            selectAllToolStripMenuItem = new ToolStripMenuItem();
            toolsToolStripMenuItem = new ToolStripMenuItem();
            fetchFtpSettingsToolStripMenuItem = new ToolStripMenuItem();
            customizeToolStripMenuItem = new ToolStripMenuItem();
            optionsToolStripMenuItem = new ToolStripMenuItem();
            helpToolStripMenuItem = new ToolStripMenuItem();
            contentsToolStripMenuItem = new ToolStripMenuItem();
            indexToolStripMenuItem = new ToolStripMenuItem();
            searchToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator5 = new ToolStripSeparator();
            aboutToolStripMenuItem = new ToolStripMenuItem();
            toolStrip1 = new ToolStrip();
            newToolStripButton = new ToolStripButton();
            openToolStripButton = new ToolStripButton();
            saveToolStripButton = new ToolStripButton();
            printToolStripButton = new ToolStripButton();
            toolStripSeparator6 = new ToolStripSeparator();
            btnRefreshGrid = new ToolStripButton();
            btnToggleMonitoring = new ToolStripButton();
            toolStripSeparator7 = new ToolStripSeparator();
            helpToolStripButton = new ToolStripButton();
            statusStrip1 = new StatusStrip();
            toolStripStatusLabel1 = new ToolStripStatusLabel();
            toolStripStatusLabelMonitoring = new ToolStripStatusLabel();
            tabControlMain = new TabControl();
            tabInventories = new TabPage();
            dgvArchivedFiles = new DataGridView();
            colFileName = new DataGridViewTextBoxColumn();
            colCurrentSize = new DataGridViewTextBoxColumn();
            colPreviousSize = new DataGridViewTextBoxColumn();
            colSizeDelta = new DataGridViewTextBoxColumn();
            colLastModified = new DataGridViewTextBoxColumn();
            colAction = new DataGridViewButtonColumn();
            tabMonitorInventory = new TabPage();
            splitMdbMain = new SplitContainer();
            gbTables = new GroupBox();
            dgvMdbTables = new DataGridView();
            colMdbTableName = new DataGridViewTextBoxColumn();
            colMdbRowCount = new DataGridViewTextBoxColumn();
            colMdbTableType = new DataGridViewTextBoxColumn();
            gbTableData = new GroupBox();
            dgvTableData = new DataGridView();
            pnlMdbTop = new Panel();
            lblMdbStatus = new Label();
            btnScanMdb = new Button();
            cboMdbFiles = new ComboBox();
            lblSelectMdb = new Label();
            lblMdbDirPath = new Label();
            lblMdbDirHeader = new Label();
            tabSettings = new TabPage();
            gbActiveFtp = new GroupBox();
            lblStatusValue = new Label();
            lblStatusHeader = new Label();
            chkFtpPassive = new CheckBox();
            txtFtpRemotePath = new TextBox();
            lblFtpRemotePath = new Label();
            txtFtpPassword = new TextBox();
            lblFtpPassword = new Label();
            txtFtpUser = new TextBox();
            lblFtpUser = new Label();
            txtFtpPort = new TextBox();
            lblFtpPort = new Label();
            txtFtpHost = new TextBox();
            lblFtpHost = new Label();
            btnSaveFtpConfig = new Button();
            btnTestFtp = new Button();
            gbApiProvisioning = new GroupBox();
            lblProvisionStatus = new Label();
            btnFetchApiSettings = new Button();
            txtApiToken = new TextBox();
            lblApiToken = new Label();
            txtApiEndpoint = new TextBox();
            lblApiEndpoint = new Label();
            tabLogs = new TabPage();
            btnClearLogs = new Button();
            rtbLogs = new RichTextBox();
            menuStrip1.SuspendLayout();
            toolStrip1.SuspendLayout();
            statusStrip1.SuspendLayout();
            tabControlMain.SuspendLayout();
            tabInventories.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvArchivedFiles).BeginInit();
            tabMonitorInventory.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitMdbMain).BeginInit();
            splitMdbMain.Panel1.SuspendLayout();
            splitMdbMain.Panel2.SuspendLayout();
            splitMdbMain.SuspendLayout();
            gbTables.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMdbTables).BeginInit();
            gbTableData.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTableData).BeginInit();
            pnlMdbTop.SuspendLayout();
            tabSettings.SuspendLayout();
            gbActiveFtp.SuspendLayout();
            gbApiProvisioning.SuspendLayout();
            tabLogs.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem, editToolStripMenuItem, toolsToolStripMenuItem, helpToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(984, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { newToolStripMenuItem, openToolStripMenuItem, toolStripSeparator, saveToolStripMenuItem, saveAsToolStripMenuItem, toolStripSeparator1, printToolStripMenuItem, printPreviewToolStripMenuItem, toolStripSeparator2, exitToolStripMenuItem });
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new Size(37, 20);
            fileToolStripMenuItem.Text = "&File";
            // 
            // newToolStripMenuItem
            // 
            newToolStripMenuItem.Name = "newToolStripMenuItem";
            newToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.N;
            newToolStripMenuItem.Size = new Size(146, 22);
            newToolStripMenuItem.Text = "&New";
            // 
            // openToolStripMenuItem
            // 
            openToolStripMenuItem.Name = "openToolStripMenuItem";
            openToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.O;
            openToolStripMenuItem.Size = new Size(146, 22);
            openToolStripMenuItem.Text = "&Open";
            // 
            // toolStripSeparator
            // 
            toolStripSeparator.Name = "toolStripSeparator";
            toolStripSeparator.Size = new Size(143, 6);
            // 
            // saveToolStripMenuItem
            // 
            saveToolStripMenuItem.Name = "saveToolStripMenuItem";
            saveToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.S;
            saveToolStripMenuItem.Size = new Size(146, 22);
            saveToolStripMenuItem.Text = "&Save";
            // 
            // saveAsToolStripMenuItem
            // 
            saveAsToolStripMenuItem.Name = "saveAsToolStripMenuItem";
            saveAsToolStripMenuItem.Size = new Size(146, 22);
            saveAsToolStripMenuItem.Text = "Save &As";
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(143, 6);
            // 
            // printToolStripMenuItem
            // 
            printToolStripMenuItem.Name = "printToolStripMenuItem";
            printToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.P;
            printToolStripMenuItem.Size = new Size(146, 22);
            printToolStripMenuItem.Text = "&Print";
            // 
            // printPreviewToolStripMenuItem
            // 
            printPreviewToolStripMenuItem.Name = "printPreviewToolStripMenuItem";
            printPreviewToolStripMenuItem.Size = new Size(146, 22);
            printPreviewToolStripMenuItem.Text = "Print Pre&view";
            // 
            // toolStripSeparator2
            // 
            toolStripSeparator2.Name = "toolStripSeparator2";
            toolStripSeparator2.Size = new Size(143, 6);
            // 
            // exitToolStripMenuItem
            // 
            exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            exitToolStripMenuItem.Size = new Size(146, 22);
            exitToolStripMenuItem.Text = "E&xit";
            exitToolStripMenuItem.Click += exitToolStripMenuItem_Click;
            // 
            // editToolStripMenuItem
            // 
            editToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { undoToolStripMenuItem, redoToolStripMenuItem, toolStripSeparator3, cutToolStripMenuItem, copyToolStripMenuItem, pasteToolStripMenuItem, toolStripSeparator4, selectAllToolStripMenuItem });
            editToolStripMenuItem.Name = "editToolStripMenuItem";
            editToolStripMenuItem.Size = new Size(39, 20);
            editToolStripMenuItem.Text = "&Edit";
            // 
            // undoToolStripMenuItem
            // 
            undoToolStripMenuItem.Name = "undoToolStripMenuItem";
            undoToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.Z;
            undoToolStripMenuItem.Size = new Size(144, 22);
            undoToolStripMenuItem.Text = "&Undo";
            // 
            // redoToolStripMenuItem
            // 
            redoToolStripMenuItem.Name = "redoToolStripMenuItem";
            redoToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.Y;
            redoToolStripMenuItem.Size = new Size(144, 22);
            redoToolStripMenuItem.Text = "&Redo";
            // 
            // toolStripSeparator3
            // 
            toolStripSeparator3.Name = "toolStripSeparator3";
            toolStripSeparator3.Size = new Size(141, 6);
            // 
            // cutToolStripMenuItem
            // 
            cutToolStripMenuItem.Name = "cutToolStripMenuItem";
            cutToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.X;
            cutToolStripMenuItem.Size = new Size(144, 22);
            cutToolStripMenuItem.Text = "Cu&t";
            // 
            // copyToolStripMenuItem
            // 
            copyToolStripMenuItem.Name = "copyToolStripMenuItem";
            copyToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.C;
            copyToolStripMenuItem.Size = new Size(144, 22);
            copyToolStripMenuItem.Text = "&Copy";
            // 
            // pasteToolStripMenuItem
            // 
            pasteToolStripMenuItem.Name = "pasteToolStripMenuItem";
            pasteToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.V;
            pasteToolStripMenuItem.Size = new Size(144, 22);
            pasteToolStripMenuItem.Text = "&Paste";
            // 
            // toolStripSeparator4
            // 
            toolStripSeparator4.Name = "toolStripSeparator4";
            toolStripSeparator4.Size = new Size(141, 6);
            // 
            // selectAllToolStripMenuItem
            // 
            selectAllToolStripMenuItem.Name = "selectAllToolStripMenuItem";
            selectAllToolStripMenuItem.Size = new Size(144, 22);
            selectAllToolStripMenuItem.Text = "Select &All";
            // 
            // toolsToolStripMenuItem
            // 
            toolsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { fetchFtpSettingsToolStripMenuItem, customizeToolStripMenuItem, optionsToolStripMenuItem });
            toolsToolStripMenuItem.Name = "toolsToolStripMenuItem";
            toolsToolStripMenuItem.Size = new Size(46, 20);
            toolsToolStripMenuItem.Text = "&Tools";
            // 
            // fetchFtpSettingsToolStripMenuItem
            // 
            fetchFtpSettingsToolStripMenuItem.Name = "fetchFtpSettingsToolStripMenuItem";
            fetchFtpSettingsToolStripMenuItem.Size = new Size(197, 22);
            fetchFtpSettingsToolStripMenuItem.Text = "Fetch &FTP Settings (API)";
            fetchFtpSettingsToolStripMenuItem.Click += fetchFtpSettingsToolStripMenuItem_Click;
            // 
            // customizeToolStripMenuItem
            // 
            customizeToolStripMenuItem.Name = "customizeToolStripMenuItem";
            customizeToolStripMenuItem.Size = new Size(197, 22);
            customizeToolStripMenuItem.Text = "&Customize";
            // 
            // optionsToolStripMenuItem
            // 
            optionsToolStripMenuItem.Name = "optionsToolStripMenuItem";
            optionsToolStripMenuItem.Size = new Size(197, 22);
            optionsToolStripMenuItem.Text = "&Options";
            // 
            // helpToolStripMenuItem
            // 
            helpToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { contentsToolStripMenuItem, indexToolStripMenuItem, searchToolStripMenuItem, toolStripSeparator5, aboutToolStripMenuItem });
            helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            helpToolStripMenuItem.Size = new Size(44, 20);
            helpToolStripMenuItem.Text = "&Help";
            // 
            // contentsToolStripMenuItem
            // 
            contentsToolStripMenuItem.Name = "contentsToolStripMenuItem";
            contentsToolStripMenuItem.Size = new Size(122, 22);
            contentsToolStripMenuItem.Text = "&Contents";
            // 
            // indexToolStripMenuItem
            // 
            indexToolStripMenuItem.Name = "indexToolStripMenuItem";
            indexToolStripMenuItem.Size = new Size(122, 22);
            indexToolStripMenuItem.Text = "&Index";
            // 
            // searchToolStripMenuItem
            // 
            searchToolStripMenuItem.Name = "searchToolStripMenuItem";
            searchToolStripMenuItem.Size = new Size(122, 22);
            searchToolStripMenuItem.Text = "&Search";
            // 
            // toolStripSeparator5
            // 
            toolStripSeparator5.Name = "toolStripSeparator5";
            toolStripSeparator5.Size = new Size(119, 6);
            // 
            // aboutToolStripMenuItem
            // 
            aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            aboutToolStripMenuItem.Size = new Size(122, 22);
            aboutToolStripMenuItem.Text = "&About...";
            // 
            // toolStrip1
            // 
            toolStrip1.Items.AddRange(new ToolStripItem[] { newToolStripButton, openToolStripButton, saveToolStripButton, printToolStripButton, toolStripSeparator6, btnRefreshGrid, btnToggleMonitoring, toolStripSeparator7, helpToolStripButton });
            toolStrip1.Location = new Point(0, 24);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(984, 25);
            toolStrip1.TabIndex = 1;
            toolStrip1.Text = "toolStrip1";
            // 
            // newToolStripButton
            // 
            newToolStripButton.DisplayStyle = ToolStripItemDisplayStyle.ImageAndText;
            newToolStripButton.Name = "newToolStripButton";
            newToolStripButton.Size = new Size(51, 22);
            newToolStripButton.Text = "&New";
            // 
            // openToolStripButton
            // 
            openToolStripButton.DisplayStyle = ToolStripItemDisplayStyle.ImageAndText;
            openToolStripButton.Name = "openToolStripButton";
            openToolStripButton.Size = new Size(56, 22);
            openToolStripButton.Text = "&Open";
            // 
            // saveToolStripButton
            // 
            saveToolStripButton.DisplayStyle = ToolStripItemDisplayStyle.ImageAndText;
            saveToolStripButton.Name = "saveToolStripButton";
            saveToolStripButton.Size = new Size(51, 22);
            saveToolStripButton.Text = "&Save";
            // 
            // printToolStripButton
            // 
            printToolStripButton.DisplayStyle = ToolStripItemDisplayStyle.ImageAndText;
            printToolStripButton.Name = "printToolStripButton";
            printToolStripButton.Size = new Size(52, 22);
            printToolStripButton.Text = "&Print";
            // 
            // toolStripSeparator6
            // 
            toolStripSeparator6.Name = "toolStripSeparator6";
            toolStripSeparator6.Size = new Size(6, 25);
            // 
            // btnRefreshGrid
            // 
            btnRefreshGrid.DisplayStyle = ToolStripItemDisplayStyle.ImageAndText;
            btnRefreshGrid.Name = "btnRefreshGrid";
            btnRefreshGrid.Size = new Size(88, 22);
            btnRefreshGrid.Text = "↻ Refresh List";
            btnRefreshGrid.Click += btnRefreshGrid_Click;
            // 
            // btnToggleMonitoring
            // 
            btnToggleMonitoring.DisplayStyle = ToolStripItemDisplayStyle.ImageAndText;
            btnToggleMonitoring.Name = "btnToggleMonitoring";
            btnToggleMonitoring.Size = new Size(130, 22);
            btnToggleMonitoring.Text = "⏸ Pause Monitoring";
            btnToggleMonitoring.Click += btnToggleMonitoring_Click;
            // 
            // toolStripSeparator7
            // 
            toolStripSeparator7.Name = "toolStripSeparator7";
            toolStripSeparator7.Size = new Size(6, 25);
            // 
            // helpToolStripButton
            // 
            helpToolStripButton.DisplayStyle = ToolStripItemDisplayStyle.ImageAndText;
            helpToolStripButton.Name = "helpToolStripButton";
            helpToolStripButton.Size = new Size(52, 22);
            helpToolStripButton.Text = "He&lp";
            // 
            // statusStrip1
            // 
            statusStrip1.Items.AddRange(new ToolStripItem[] { toolStripStatusLabel1, toolStripStatusLabelMonitoring });
            statusStrip1.Location = new Point(0, 578);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(984, 22);
            statusStrip1.TabIndex = 2;
            statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusLabel1
            // 
            toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            toolStripStatusLabel1.Size = new Size(39, 17);
            toolStripStatusLabel1.Text = "Ready";
            // 
            // toolStripStatusLabelMonitoring
            // 
            toolStripStatusLabelMonitoring.Margin = new Padding(20, 3, 0, 2);
            toolStripStatusLabelMonitoring.Name = "toolStripStatusLabelMonitoring";
            toolStripStatusLabelMonitoring.Size = new Size(137, 17);
            toolStripStatusLabelMonitoring.Text = "● File Monitoring: Active";
            toolStripStatusLabelMonitoring.ForeColor = Color.Green;
            // 
            // tabControlMain
            // 
            tabControlMain.Controls.Add(tabInventories);
            tabControlMain.Controls.Add(tabMonitorInventory);
            tabControlMain.Controls.Add(tabSettings);
            tabControlMain.Controls.Add(tabLogs);
            tabControlMain.Dock = DockStyle.Fill;
            tabControlMain.Location = new Point(0, 49);
            tabControlMain.Name = "tabControlMain";
            tabControlMain.SelectedIndex = 0;
            tabControlMain.Size = new Size(984, 529);
            tabControlMain.TabIndex = 3;
            // 
            // tabInventories
            // 
            tabInventories.Controls.Add(dgvArchivedFiles);
            tabInventories.Location = new Point(4, 24);
            tabInventories.Name = "tabInventories";
            tabInventories.Padding = new Padding(3);
            tabInventories.Size = new Size(976, 501);
            tabInventories.TabIndex = 0;
            tabInventories.Text = "Archived Inventories (.tpkj)";
            tabInventories.UseVisualStyleBackColor = true;
            // 
            // dgvArchivedFiles
            // 
            dgvArchivedFiles.AllowUserToAddRows = false;
            dgvArchivedFiles.AllowUserToDeleteRows = false;
            dgvArchivedFiles.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvArchivedFiles.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvArchivedFiles.Columns.AddRange(new DataGridViewColumn[] { colFileName, colCurrentSize, colPreviousSize, colSizeDelta, colLastModified, colAction });
            dgvArchivedFiles.Dock = DockStyle.Fill;
            dgvArchivedFiles.Location = new Point(3, 3);
            dgvArchivedFiles.MultiSelect = false;
            dgvArchivedFiles.Name = "dgvArchivedFiles";
            dgvArchivedFiles.ReadOnly = true;
            dgvArchivedFiles.RowHeadersVisible = false;
            dgvArchivedFiles.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvArchivedFiles.Size = new Size(970, 495);
            dgvArchivedFiles.TabIndex = 0;
            dgvArchivedFiles.CellContentClick += dgvArchivedFiles_CellContentClick;
            // 
            // colFileName
            // 
            colFileName.FillWeight = 160F;
            colFileName.HeaderText = "File Name";
            colFileName.Name = "colFileName";
            colFileName.ReadOnly = true;
            // 
            // colCurrentSize
            // 
            colCurrentSize.FillWeight = 85F;
            colCurrentSize.HeaderText = "Current Size";
            colCurrentSize.Name = "colCurrentSize";
            colCurrentSize.ReadOnly = true;
            // 
            // colPreviousSize
            // 
            colPreviousSize.FillWeight = 85F;
            colPreviousSize.HeaderText = "Initial Size";
            colPreviousSize.Name = "colPreviousSize";
            colPreviousSize.ReadOnly = true;
            // 
            // colSizeDelta
            // 
            colSizeDelta.FillWeight = 110F;
            colSizeDelta.HeaderText = "Size Status / Delta";
            colSizeDelta.Name = "colSizeDelta";
            colSizeDelta.ReadOnly = true;
            // 
            // colLastModified
            // 
            colLastModified.FillWeight = 120F;
            colLastModified.HeaderText = "Last Modified";
            colLastModified.Name = "colLastModified";
            colLastModified.ReadOnly = true;
            // 
            // colAction
            // 
            colAction.FillWeight = 100F;
            colAction.HeaderText = "Action";
            colAction.Name = "colAction";
            colAction.ReadOnly = true;
            colAction.Text = "Send To FTP";
            colAction.UseColumnTextForButtonValue = false;
            // 
            // tabMonitorInventory
            // 
            tabMonitorInventory.Controls.Add(splitMdbMain);
            tabMonitorInventory.Controls.Add(pnlMdbTop);
            tabMonitorInventory.Location = new Point(4, 24);
            tabMonitorInventory.Name = "tabMonitorInventory";
            tabMonitorInventory.Padding = new Padding(5);
            tabMonitorInventory.Size = new Size(976, 501);
            tabMonitorInventory.TabIndex = 3;
            tabMonitorInventory.Text = "Monitor Inventory (.mdb)";
            tabMonitorInventory.UseVisualStyleBackColor = true;
            // 
            // splitMdbMain
            // 
            splitMdbMain.Dock = DockStyle.Fill;
            splitMdbMain.Location = new Point(5, 80);
            splitMdbMain.Name = "splitMdbMain";
            // 
            // splitMdbMain.Panel1
            // 
            splitMdbMain.Panel1.Controls.Add(gbTables);
            // 
            // splitMdbMain.Panel2
            // 
            splitMdbMain.Panel2.Controls.Add(gbTableData);
            splitMdbMain.Size = new Size(966, 416);
            splitMdbMain.SplitterDistance = 330;
            splitMdbMain.TabIndex = 1;
            // 
            // gbTables
            // 
            gbTables.Controls.Add(dgvMdbTables);
            gbTables.Dock = DockStyle.Fill;
            gbTables.Location = new Point(0, 0);
            gbTables.Name = "gbTables";
            gbTables.Padding = new Padding(5);
            gbTables.Size = new Size(330, 416);
            gbTables.TabIndex = 0;
            gbTables.TabStop = false;
            gbTables.Text = "Database Tables (ACE OLEDB)";
            // 
            // dgvMdbTables
            // 
            dgvMdbTables.AllowUserToAddRows = false;
            dgvMdbTables.AllowUserToDeleteRows = false;
            dgvMdbTables.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMdbTables.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMdbTables.Columns.AddRange(new DataGridViewColumn[] { colMdbTableName, colMdbRowCount, colMdbTableType });
            dgvMdbTables.Dock = DockStyle.Fill;
            dgvMdbTables.Location = new Point(5, 21);
            dgvMdbTables.MultiSelect = false;
            dgvMdbTables.Name = "dgvMdbTables";
            dgvMdbTables.ReadOnly = true;
            dgvMdbTables.RowHeadersVisible = false;
            dgvMdbTables.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMdbTables.Size = new Size(320, 390);
            dgvMdbTables.TabIndex = 0;
            dgvMdbTables.SelectionChanged += dgvMdbTables_SelectionChanged;
            // 
            // colMdbTableName
            // 
            colMdbTableName.FillWeight = 140F;
            colMdbTableName.HeaderText = "Table Name";
            colMdbTableName.Name = "colMdbTableName";
            colMdbTableName.ReadOnly = true;
            // 
            // colMdbRowCount
            // 
            colMdbRowCount.FillWeight = 70F;
            colMdbRowCount.HeaderText = "Rows";
            colMdbRowCount.Name = "colMdbRowCount";
            colMdbRowCount.ReadOnly = true;
            // 
            // colMdbTableType
            // 
            colMdbTableType.FillWeight = 70F;
            colMdbTableType.HeaderText = "Type";
            colMdbTableType.Name = "colMdbTableType";
            colMdbTableType.ReadOnly = true;
            // 
            // gbTableData
            // 
            gbTableData.Controls.Add(dgvTableData);
            gbTableData.Dock = DockStyle.Fill;
            gbTableData.Location = new Point(0, 0);
            gbTableData.Name = "gbTableData";
            gbTableData.Padding = new Padding(5);
            gbTableData.Size = new Size(632, 416);
            gbTableData.TabIndex = 0;
            gbTableData.TabStop = false;
            gbTableData.Text = "Table Content Preview";
            // 
            // dgvTableData
            // 
            dgvTableData.AllowUserToAddRows = false;
            dgvTableData.AllowUserToDeleteRows = false;
            dgvTableData.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTableData.Dock = DockStyle.Fill;
            dgvTableData.Location = new Point(5, 21);
            dgvTableData.Name = "dgvTableData";
            dgvTableData.ReadOnly = true;
            dgvTableData.RowHeadersVisible = false;
            dgvTableData.Size = new Size(622, 390);
            dgvTableData.TabIndex = 0;
            // 
            // pnlMdbTop
            // 
            pnlMdbTop.Controls.Add(lblMdbStatus);
            pnlMdbTop.Controls.Add(btnScanMdb);
            pnlMdbTop.Controls.Add(cboMdbFiles);
            pnlMdbTop.Controls.Add(lblSelectMdb);
            pnlMdbTop.Controls.Add(lblMdbDirPath);
            pnlMdbTop.Controls.Add(lblMdbDirHeader);
            pnlMdbTop.Dock = DockStyle.Top;
            pnlMdbTop.Location = new Point(5, 5);
            pnlMdbTop.Name = "pnlMdbTop";
            pnlMdbTop.Size = new Size(966, 75);
            pnlMdbTop.TabIndex = 0;
            // 
            // lblMdbStatus
            // 
            lblMdbStatus.AutoSize = true;
            lblMdbStatus.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            lblMdbStatus.ForeColor = Color.Blue;
            lblMdbStatus.Location = new Point(560, 43);
            lblMdbStatus.Name = "lblMdbStatus";
            lblMdbStatus.Size = new Size(183, 15);
            lblMdbStatus.Text = "Select an .mdb file to load tables.";
            // 
            // btnScanMdb
            // 
            btnScanMdb.BackColor = Color.FromArgb(0, 120, 215);
            btnScanMdb.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnScanMdb.Location = new Point(390, 37);
            btnScanMdb.Name = "btnScanMdb";
            btnScanMdb.Size = new Size(150, 27);
            btnScanMdb.TabIndex = 4;
            btnScanMdb.Text = "↻ Scan & Connect";
            btnScanMdb.UseVisualStyleBackColor = true;
            btnScanMdb.Click += btnScanMdb_Click;
            // 
            // cboMdbFiles
            // 
            cboMdbFiles.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMdbFiles.FormattingEnabled = true;
            cboMdbFiles.Location = new Point(140, 39);
            cboMdbFiles.Name = "cboMdbFiles";
            cboMdbFiles.Size = new Size(240, 23);
            cboMdbFiles.TabIndex = 3;
            cboMdbFiles.SelectedIndexChanged += cboMdbFiles_SelectedIndexChanged;
            // 
            // lblSelectMdb
            // 
            lblSelectMdb.AutoSize = true;
            lblSelectMdb.Location = new Point(10, 42);
            lblSelectMdb.Name = "lblSelectMdb";
            lblSelectMdb.Size = new Size(90, 15);
            lblSelectMdb.Text = "Select .mdb File:";
            // 
            // lblMdbDirPath
            // 
            lblMdbDirPath.AutoSize = true;
            lblMdbDirPath.Font = new Font("Consolas", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblMdbDirPath.Location = new Point(140, 12);
            lblMdbDirPath.Name = "lblMdbDirPath";
            lblMdbDirPath.Size = new Size(497, 14);
            lblMdbDirPath.Text = "C:\\ProgramData\\AST\\Titan_Inventory_Manager_Advanced\\Current Inventories";
            // 
            // lblMdbDirHeader
            // 
            lblMdbDirHeader.AutoSize = true;
            lblMdbDirHeader.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblMdbDirHeader.Location = new Point(10, 12);
            lblMdbDirHeader.Name = "lblMdbDirHeader";
            lblMdbDirHeader.Size = new Size(111, 15);
            lblMdbDirHeader.Text = "Target Directory:";
            // 
            // tabSettings
            // 
            tabSettings.Controls.Add(gbActiveFtp);
            tabSettings.Controls.Add(gbApiProvisioning);
            tabSettings.Location = new Point(4, 24);
            tabSettings.Name = "tabSettings";
            tabSettings.Padding = new Padding(15);
            tabSettings.Size = new Size(976, 501);
            tabSettings.TabIndex = 1;
            tabSettings.Text = "FTP & API Settings";
            tabSettings.UseVisualStyleBackColor = true;
            // 
            // gbActiveFtp
            // 
            gbActiveFtp.Controls.Add(lblStatusValue);
            gbActiveFtp.Controls.Add(lblStatusHeader);
            gbActiveFtp.Controls.Add(chkFtpPassive);
            gbActiveFtp.Controls.Add(txtFtpRemotePath);
            gbActiveFtp.Controls.Add(lblFtpRemotePath);
            gbActiveFtp.Controls.Add(txtFtpPassword);
            gbActiveFtp.Controls.Add(lblFtpPassword);
            gbActiveFtp.Controls.Add(txtFtpUser);
            gbActiveFtp.Controls.Add(lblFtpUser);
            gbActiveFtp.Controls.Add(txtFtpPort);
            gbActiveFtp.Controls.Add(lblFtpPort);
            gbActiveFtp.Controls.Add(txtFtpHost);
            gbActiveFtp.Controls.Add(lblFtpHost);
            gbActiveFtp.Controls.Add(btnSaveFtpConfig);
            gbActiveFtp.Controls.Add(btnTestFtp);
            gbActiveFtp.Location = new Point(18, 160);
            gbActiveFtp.Name = "gbActiveFtp";
            gbActiveFtp.Size = new Size(900, 270);
            gbActiveFtp.TabIndex = 1;
            gbActiveFtp.TabStop = false;
            gbActiveFtp.Text = "Active FTP Configuration (Editable with Windows DPAPI Encryption)";
            // 
            // lblStatusValue
            // 
            lblStatusValue.AutoSize = true;
            lblStatusValue.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblStatusValue.ForeColor = Color.Red;
            lblStatusValue.Location = new Point(140, 225);
            lblStatusValue.Name = "lblStatusValue";
            lblStatusValue.Size = new Size(175, 15);
            lblStatusValue.Text = "Not Provisioned / Unconfigured";
            // 
            // lblStatusHeader
            // 
            lblStatusHeader.AutoSize = true;
            lblStatusHeader.Location = new Point(20, 225);
            lblStatusHeader.Name = "lblStatusHeader";
            lblStatusHeader.Size = new Size(111, 15);
            lblStatusHeader.Text = "Configuration State:";
            // 
            // chkFtpPassive
            // 
            chkFtpPassive.AutoSize = true;
            chkFtpPassive.Checked = true;
            chkFtpPassive.CheckState = CheckState.Checked;
            chkFtpPassive.Location = new Point(140, 185);
            chkFtpPassive.Name = "chkFtpPassive";
            chkFtpPassive.Size = new Size(147, 19);
            chkFtpPassive.TabIndex = 11;
            chkFtpPassive.Text = "Use Passive Mode (PASV)";
            chkFtpPassive.UseVisualStyleBackColor = true;
            // 
            // txtFtpRemotePath
            // 
            txtFtpRemotePath.Location = new Point(140, 145);
            txtFtpRemotePath.Name = "txtFtpRemotePath";
            txtFtpRemotePath.Size = new Size(420, 23);
            txtFtpRemotePath.TabIndex = 9;
            txtFtpRemotePath.Text = "/ArchivedInventories/";
            // 
            // lblFtpRemotePath
            // 
            lblFtpRemotePath.AutoSize = true;
            lblFtpRemotePath.Location = new Point(20, 148);
            lblFtpRemotePath.Name = "lblFtpRemotePath";
            lblFtpRemotePath.Size = new Size(78, 15);
            lblFtpRemotePath.Text = "Remote Path:";
            // 
            // txtFtpPassword
            // 
            txtFtpPassword.Location = new Point(140, 108);
            txtFtpPassword.Name = "txtFtpPassword";
            txtFtpPassword.PasswordChar = '●';
            txtFtpPassword.Size = new Size(420, 23);
            txtFtpPassword.TabIndex = 7;
            // 
            // lblFtpPassword
            // 
            lblFtpPassword.AutoSize = true;
            lblFtpPassword.Location = new Point(20, 111);
            lblFtpPassword.Name = "lblFtpPassword";
            lblFtpPassword.Size = new Size(60, 15);
            lblFtpPassword.Text = "Password:";
            // 
            // txtFtpUser
            // 
            txtFtpUser.Location = new Point(140, 71);
            txtFtpUser.Name = "txtFtpUser";
            txtFtpUser.Size = new Size(420, 23);
            txtFtpUser.TabIndex = 5;
            // 
            // lblFtpUser
            // 
            lblFtpUser.AutoSize = true;
            lblFtpUser.Location = new Point(20, 74);
            lblFtpUser.Name = "lblFtpUser";
            lblFtpUser.Size = new Size(63, 15);
            lblFtpUser.Text = "FTP User:";
            // 
            // txtFtpPort
            // 
            txtFtpPort.Location = new Point(480, 34);
            txtFtpPort.Name = "txtFtpPort";
            txtFtpPort.Size = new Size(80, 23);
            txtFtpPort.TabIndex = 3;
            txtFtpPort.Text = "21";
            // 
            // lblFtpPort
            // 
            lblFtpPort.AutoSize = true;
            lblFtpPort.Location = new Point(440, 37);
            lblFtpPort.Name = "lblFtpPort";
            lblFtpPort.Size = new Size(32, 15);
            lblFtpPort.Text = "Port:";
            // 
            // txtFtpHost
            // 
            txtFtpHost.Location = new Point(140, 34);
            txtFtpHost.Name = "txtFtpHost";
            txtFtpHost.Size = new Size(280, 23);
            txtFtpHost.TabIndex = 1;
            // 
            // lblFtpHost
            // 
            lblFtpHost.AutoSize = true;
            lblFtpHost.Location = new Point(20, 37);
            lblFtpHost.Name = "lblFtpHost";
            lblFtpHost.Size = new Size(81, 15);
            lblFtpHost.Text = "FTP Host:";
            // 
            // btnSaveFtpConfig
            // 
            btnSaveFtpConfig.BackColor = Color.FromArgb(0, 122, 204);
            btnSaveFtpConfig.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSaveFtpConfig.Location = new Point(620, 175);
            btnSaveFtpConfig.Name = "btnSaveFtpConfig";
            btnSaveFtpConfig.Size = new Size(260, 32);
            btnSaveFtpConfig.TabIndex = 12;
            btnSaveFtpConfig.Text = "💾 Save Configuration (DPAPI Encrypted)";
            btnSaveFtpConfig.UseVisualStyleBackColor = true;
            btnSaveFtpConfig.Click += btnSaveFtpConfig_Click;
            // 
            // btnTestFtp
            // 
            btnTestFtp.Location = new Point(620, 215);
            btnTestFtp.Name = "btnTestFtp";
            btnTestFtp.Size = new Size(260, 30);
            btnTestFtp.TabIndex = 13;
            btnTestFtp.Text = "⚡ Test FTP Connection";
            btnTestFtp.UseVisualStyleBackColor = true;
            btnTestFtp.Click += btnTestFtp_Click;
            // 
            // gbApiProvisioning
            // 
            gbApiProvisioning.Controls.Add(lblProvisionStatus);
            gbApiProvisioning.Controls.Add(btnFetchApiSettings);
            gbApiProvisioning.Controls.Add(txtApiToken);
            gbApiProvisioning.Controls.Add(lblApiToken);
            gbApiProvisioning.Controls.Add(txtApiEndpoint);
            gbApiProvisioning.Controls.Add(lblApiEndpoint);
            gbApiProvisioning.Location = new Point(18, 15);
            gbApiProvisioning.Name = "gbApiProvisioning";
            gbApiProvisioning.Size = new Size(900, 130);
            gbApiProvisioning.TabIndex = 0;
            gbApiProvisioning.TabStop = false;
            gbApiProvisioning.Text = "Dynamic Provisioning Endpoint (audits.valleycount.com)";
            // 
            // lblProvisionStatus
            // 
            lblProvisionStatus.AutoSize = true;
            lblProvisionStatus.ForeColor = Color.Gray;
            lblProvisionStatus.Location = new Point(140, 98);
            lblProvisionStatus.Name = "lblProvisionStatus";
            lblProvisionStatus.Size = new Size(335, 15);
            lblProvisionStatus.Text = "Enter security token and click Fetch to provision FTP settings.";
            // 
            // btnFetchApiSettings
            // 
            btnFetchApiSettings.BackColor = Color.FromArgb(0, 120, 215);
            btnFetchApiSettings.FlatStyle = FlatStyle.System;
            btnFetchApiSettings.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnFetchApiSettings.Location = new Point(730, 60);
            btnFetchApiSettings.Name = "btnFetchApiSettings";
            btnFetchApiSettings.Size = new Size(150, 32);
            btnFetchApiSettings.TabIndex = 4;
            btnFetchApiSettings.Text = "Fetch FTP Settings";
            btnFetchApiSettings.UseVisualStyleBackColor = false;
            btnFetchApiSettings.Click += btnFetchApiSettings_Click;
            // 
            // txtApiToken
            // 
            txtApiToken.Location = new Point(140, 65);
            txtApiToken.Name = "txtApiToken";
            txtApiToken.PasswordChar = '●';
            txtApiToken.Size = new Size(570, 23);
            txtApiToken.TabIndex = 3;
            txtApiToken.Text = "VCT-TOKEN-883921-X9";
            // 
            // lblApiToken
            // 
            lblApiToken.AutoSize = true;
            lblApiToken.Location = new Point(20, 68);
            lblApiToken.Name = "lblApiToken";
            lblApiToken.Size = new Size(84, 15);
            lblApiToken.Text = "Security Token:";
            // 
            // txtApiEndpoint
            // 
            txtApiEndpoint.Location = new Point(140, 30);
            txtApiEndpoint.Name = "txtApiEndpoint";
            txtApiEndpoint.Size = new Size(570, 23);
            txtApiEndpoint.TabIndex = 1;
            txtApiEndpoint.Text = "https://audits.valleycount.com/api/v1/ftp-provision";
            // 
            // lblApiEndpoint
            // 
            lblApiEndpoint.AutoSize = true;
            lblApiEndpoint.Location = new Point(20, 33);
            lblApiEndpoint.Name = "lblApiEndpoint";
            lblApiEndpoint.Size = new Size(79, 15);
            lblApiEndpoint.Text = "API Endpoint:";
            // 
            // tabLogs
            // 
            tabLogs.Controls.Add(btnClearLogs);
            tabLogs.Controls.Add(rtbLogs);
            tabLogs.Location = new Point(4, 24);
            tabLogs.Name = "tabLogs";
            tabLogs.Padding = new Padding(10);
            tabLogs.Size = new Size(976, 501);
            tabLogs.TabIndex = 2;
            tabLogs.Text = "Activity Logs";
            tabLogs.UseVisualStyleBackColor = true;
            // 
            // btnClearLogs
            // 
            btnClearLogs.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnClearLogs.Location = new Point(864, 460);
            btnClearLogs.Name = "btnClearLogs";
            btnClearLogs.Size = new Size(100, 30);
            btnClearLogs.TabIndex = 1;
            btnClearLogs.Text = "Clear Logs";
            btnClearLogs.UseVisualStyleBackColor = true;
            btnClearLogs.Click += btnClearLogs_Click;
            // 
            // rtbLogs
            // 
            rtbLogs.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            rtbLogs.BackColor = Color.Black;
            rtbLogs.Font = new Font("Consolas", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rtbLogs.ForeColor = Color.LimeGreen;
            rtbLogs.Location = new Point(10, 10);
            rtbLogs.Name = "rtbLogs";
            rtbLogs.ReadOnly = true;
            rtbLogs.Size = new Size(954, 440);
            rtbLogs.TabIndex = 0;
            rtbLogs.Text = "";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(984, 600);
            Controls.Add(tabControlMain);
            Controls.Add(statusStrip1);
            Controls.Add(toolStrip1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "TIMA Assistant";
            Load += Form1_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            tabControlMain.ResumeLayout(false);
            tabInventories.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvArchivedFiles).EndInit();
            tabMonitorInventory.ResumeLayout(false);
            splitMdbMain.Panel1.ResumeLayout(false);
            splitMdbMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitMdbMain).EndInit();
            splitMdbMain.ResumeLayout(false);
            gbTables.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvMdbTables).EndInit();
            gbTableData.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvTableData).EndInit();
            pnlMdbTop.ResumeLayout(false);
            pnlMdbTop.PerformLayout();
            tabSettings.ResumeLayout(false);
            gbActiveFtp.ResumeLayout(false);
            gbActiveFtp.PerformLayout();
            gbApiProvisioning.ResumeLayout(false);
            gbApiProvisioning.PerformLayout();
            tabLogs.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem newToolStripMenuItem;
        private ToolStripMenuItem openToolStripMenuItem;
        private ToolStripSeparator toolStripSeparator;
        private ToolStripMenuItem saveToolStripMenuItem;
        private ToolStripMenuItem saveAsToolStripMenuItem;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripMenuItem printToolStripMenuItem;
        private ToolStripMenuItem printPreviewToolStripMenuItem;
        private ToolStripSeparator toolStripSeparator2;
        private ToolStripMenuItem exitToolStripMenuItem;
        private ToolStripMenuItem editToolStripMenuItem;
        private ToolStripMenuItem undoToolStripMenuItem;
        private ToolStripMenuItem redoToolStripMenuItem;
        private ToolStripSeparator toolStripSeparator3;
        private ToolStripMenuItem cutToolStripMenuItem;
        private ToolStripMenuItem copyToolStripMenuItem;
        private ToolStripMenuItem pasteToolStripMenuItem;
        private ToolStripSeparator toolStripSeparator4;
        private ToolStripMenuItem selectAllToolStripMenuItem;
        private ToolStripMenuItem toolsToolStripMenuItem;
        private ToolStripMenuItem fetchFtpSettingsToolStripMenuItem;
        private ToolStripMenuItem customizeToolStripMenuItem;
        private ToolStripMenuItem optionsToolStripMenuItem;
        private ToolStripMenuItem helpToolStripMenuItem;
        private ToolStripMenuItem contentsToolStripMenuItem;
        private ToolStripMenuItem indexToolStripMenuItem;
        private ToolStripMenuItem searchToolStripMenuItem;
        private ToolStripSeparator toolStripSeparator5;
        private ToolStripMenuItem aboutToolStripMenuItem;
        private ToolStrip toolStrip1;
        private ToolStripButton newToolStripButton;
        private ToolStripButton openToolStripButton;
        private ToolStripButton saveToolStripButton;
        private ToolStripButton printToolStripButton;
        private ToolStripSeparator toolStripSeparator6;
        private ToolStripButton btnRefreshGrid;
        private ToolStripButton btnToggleMonitoring;
        private ToolStripSeparator toolStripSeparator7;
        private ToolStripButton helpToolStripButton;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel toolStripStatusLabel1;
        private ToolStripStatusLabel toolStripStatusLabelMonitoring;
        private TabControl tabControlMain;
        private TabPage tabInventories;
        private TabPage tabMonitorInventory;
        private TabPage tabSettings;
        private TabPage tabLogs;
        private DataGridView dgvArchivedFiles;
        private DataGridViewTextBoxColumn colFileName;
        private DataGridViewTextBoxColumn colCurrentSize;
        private DataGridViewTextBoxColumn colPreviousSize;
        private DataGridViewTextBoxColumn colSizeDelta;
        private DataGridViewTextBoxColumn colLastModified;
        private DataGridViewButtonColumn colAction;
        private Panel pnlMdbTop;
        private Label lblMdbDirHeader;
        private Label lblMdbDirPath;
        private Label lblSelectMdb;
        private ComboBox cboMdbFiles;
        private Button btnScanMdb;
        private Label lblMdbStatus;
        private SplitContainer splitMdbMain;
        private GroupBox gbTables;
        private DataGridView dgvMdbTables;
        private DataGridViewTextBoxColumn colMdbTableName;
        private DataGridViewTextBoxColumn colMdbRowCount;
        private DataGridViewTextBoxColumn colMdbTableType;
        private GroupBox gbTableData;
        private DataGridView dgvTableData;
        private GroupBox gbApiProvisioning;
        private Label lblApiEndpoint;
        private TextBox txtApiEndpoint;
        private Label lblApiToken;
        private TextBox txtApiToken;
        private Button btnFetchApiSettings;
        private Label lblProvisionStatus;
        private GroupBox gbActiveFtp;
        private Label lblFtpHost;
        private TextBox txtFtpHost;
        private Label lblFtpPort;
        private TextBox txtFtpPort;
        private Label lblFtpUser;
        private TextBox txtFtpUser;
        private Label lblFtpPassword;
        private TextBox txtFtpPassword;
        private Label lblFtpRemotePath;
        private TextBox txtFtpRemotePath;
        private CheckBox chkFtpPassive;
        private Button btnSaveFtpConfig;
        private Label lblStatusHeader;
        private Label lblStatusValue;
        private Button btnTestFtp;
        private RichTextBox rtbLogs;
        private Button btnClearLogs;
    }
}
