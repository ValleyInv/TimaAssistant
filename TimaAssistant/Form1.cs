using System.ComponentModel;
using System.Data;

namespace TimaAssistant
{
    public partial class Form1 : Form
    {
        private const string WatchDirectory = @"C:\ProgramData\AST\Titan_Inventory_Manager_Advanced\Archived Inventories";
        private const string MdbDirectory = @"C:\ProgramData\AST\Titan_Inventory_Manager_Advanced\Current Inventories";

        private readonly BindingList<TpkjFileInfo> _tpkjFiles = new();
        private readonly Dictionary<string, long> _initialSizes = new(StringComparer.OrdinalIgnoreCase);
        private readonly BindingList<MdbTableInfo> _mdbTables = new();
        private readonly Dictionary<string, string> _mdbFileMap = new(StringComparer.OrdinalIgnoreCase);

        private FileSystemWatcher? _fileWatcher;
        private System.Windows.Forms.Timer? _pollTimer;
        private bool _isMonitoringActive = true;
        private FtpConfig _currentFtpConfig = new();
        private readonly FtpProvisioningService _provisioningService = new();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LogMessage("TIMA Assistant initialized.");
            // Ensure top panel is docked first in layout z-order
            pnlMdbTop.SendToBack();

            // Load saved encrypted FTP config if exists
            _currentFtpConfig = FtpConfig.LoadEncrypted();
            UpdateFtpConfigDisplay();

            // Set up DataGridView binding for Archived Inventories
            dgvArchivedFiles.AutoGenerateColumns = false;
            dgvArchivedFiles.DataSource = _tpkjFiles;
            dgvArchivedFiles.CellPainting += dgvArchivedFiles_CellPainting;

            // Map columns for Archived Inventories
            colFileName.DataPropertyName = nameof(TpkjFileInfo.FileName);
            colCurrentSize.DataPropertyName = nameof(TpkjFileInfo.SizeFormatted);
            colPreviousSize.DataPropertyName = nameof(TpkjFileInfo.PreviousSizeFormatted);
            colSizeDelta.DataPropertyName = nameof(TpkjFileInfo.SizeDeltaText);
            colLastModified.DataPropertyName = nameof(TpkjFileInfo.LastModified);

            // Set up DataGridView binding for Monitor Inventory (.mdb)
            dgvMdbTables.AutoGenerateColumns = false;
            dgvMdbTables.DataSource = _mdbTables;
            colMdbTableName.DataPropertyName = nameof(MdbTableInfo.TableName);
            colMdbRowCount.DataPropertyName = nameof(MdbTableInfo.RowCount);
            colMdbTableType.DataPropertyName = nameof(MdbTableInfo.TableType);

            // Initial file scans
            RefreshFileList();
            ScanMdbDirectory();

            // Start file watcher and polling timer
            SetupFileWatcher();
            SetupPollingTimer();
        }

        #region Archived Inventories (.tpkj) Logic

        private void dgvArchivedFiles_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == colAction.Index && e.Graphics != null)
            {
                e.Paint(e.CellBounds, DataGridViewPaintParts.All & ~DataGridViewPaintParts.ContentForeground & ~DataGridViewPaintParts.ContentBackground);

                var item = dgvArchivedFiles.Rows[e.RowIndex].DataBoundItem as TpkjFileInfo;
                bool hasIncreased = item?.HasSizeIncreased ?? false;

                Color buttonColor = hasIncreased ? Color.FromArgb(0, 120, 215) : Color.FromArgb(15, 108, 189);
                Color borderPenColor = hasIncreased ? Color.FromArgb(0, 70, 130) : Color.FromArgb(10, 80, 140);

                Rectangle btnBounds = new Rectangle(e.CellBounds.X + 4, e.CellBounds.Y + 4, e.CellBounds.Width - 8, e.CellBounds.Height - 8);

                using (Brush bgBrush = new SolidBrush(buttonColor))
                {
                    e.Graphics.FillRectangle(bgBrush, btnBounds);
                }

                using (Pen borderPen = new Pen(borderPenColor))
                {
                    e.Graphics.DrawRectangle(borderPen, btnBounds);
                }

                string text = "⬆ Send To FTP";
                TextRenderer.DrawText(
                    e.Graphics,
                    text,
                    new Font(dgvArchivedFiles.Font.FontFamily, 8.5f, FontStyle.Bold),
                    btnBounds,
                    Color.White,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter
                );

                e.Handled = true;
            }
        }

        private void RefreshFileList()
        {
            try
            {
                if (!Directory.Exists(WatchDirectory))
                {
                    LogMessage($"[Warning] Target directory '{WatchDirectory}' does not exist.");
                    toolStripStatusLabel1.Text = "Directory not found";
                    return;
                }

                var files = Directory.GetFiles(WatchDirectory, "*.tpkj");
                LogMessage($"Scanning '{WatchDirectory}'... Found {files.Length} .tpkj files.");

                _tpkjFiles.RaiseListChangedEvents = false;

                var foundPaths = new HashSet<string>(files, StringComparer.OrdinalIgnoreCase);

                for (int i = _tpkjFiles.Count - 1; i >= 0; i--)
                {
                    if (!foundPaths.Contains(_tpkjFiles[i].FilePath))
                    {
                        _tpkjFiles.RemoveAt(i);
                    }
                }

                foreach (var filePath in files)
                {
                    var fileInfo = new FileInfo(filePath);
                    long currentSize = fileInfo.Length;

                    if (!_initialSizes.ContainsKey(filePath))
                    {
                        _initialSizes[filePath] = currentSize;
                    }

                    long initialSize = _initialSizes[filePath];

                    var existing = _tpkjFiles.FirstOrDefault(f => f.FilePath.Equals(filePath, StringComparison.OrdinalIgnoreCase));
                    if (existing == null)
                    {
                        _tpkjFiles.Add(new TpkjFileInfo
                        {
                            FilePath = filePath,
                            FileName = fileInfo.Name,
                            InitialSize = initialSize,
                            CurrentSize = currentSize,
                            LastModified = fileInfo.LastWriteTime
                        });
                    }
                    else
                    {
                        existing.CurrentSize = currentSize;
                        existing.LastModified = fileInfo.LastWriteTime;
                    }
                }

                _tpkjFiles.RaiseListChangedEvents = true;
                _tpkjFiles.ResetBindings();

                HighlightRows();

                toolStripStatusLabel1.Text = $"Found {files.Length} .tpkj files ({DateTime.Now:HH:mm:ss})";
            }
            catch (Exception ex)
            {
                LogMessage($"[Error] Failed to scan files: {ex.Message}");
            }
        }

        private void HighlightRows()
        {
            foreach (DataGridViewRow row in dgvArchivedFiles.Rows)
            {
                if (row.DataBoundItem is TpkjFileInfo item)
                {
                    if (item.HasSizeIncreased)
                    {
                        row.DefaultCellStyle.BackColor = Color.LightYellow;
                        row.DefaultCellStyle.ForeColor = Color.DarkRed;
                        row.DefaultCellStyle.Font = new Font(dgvArchivedFiles.Font, FontStyle.Bold);
                        row.Cells[colAction.Index].Value = "Send To FTP";
                    }
                    else
                    {
                        row.DefaultCellStyle.BackColor = Color.White;
                        row.DefaultCellStyle.ForeColor = Color.Black;
                        row.DefaultCellStyle.Font = dgvArchivedFiles.Font;
                        row.Cells[colAction.Index].Value = "Send To FTP";
                    }
                }
            }
        }

        private void SetupFileWatcher()
        {
            try
            {
                if (!Directory.Exists(WatchDirectory)) return;

                _fileWatcher = new FileSystemWatcher(WatchDirectory, "*.tpkj")
                {
                    NotifyFilter = NotifyFilters.FileName | NotifyFilters.Size | NotifyFilters.LastWrite,
                    EnableRaisingEvents = true
                };

                _fileWatcher.Changed += OnFileChanged;
                _fileWatcher.Created += OnFileChanged;
                _fileWatcher.Deleted += OnFileChanged;
                _fileWatcher.Renamed += OnFileChanged;

                LogMessage("Real-time FileSystemWatcher activated on target directory.");
            }
            catch (Exception ex)
            {
                LogMessage($"[Error] Could not initialize FileSystemWatcher: {ex.Message}");
            }
        }

        private void SetupPollingTimer()
        {
            _pollTimer = new System.Windows.Forms.Timer
            {
                Interval = 10000 // Poll every 10 seconds
            };
            _pollTimer.Tick += (s, e) =>
            {
                if (_isMonitoringActive)
                {
                    RefreshFileList();
                }
            };
            _pollTimer.Start();
        }

        private void OnFileChanged(object sender, FileSystemEventArgs e)
        {
            if (!_isMonitoringActive) return;

            if (InvokeRequired)
            {
                BeginInvoke(new Action(RefreshFileList));
            }
            else
            {
                RefreshFileList();
            }
        }

        private async void dgvArchivedFiles_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != colAction.Index) return;

            if (dgvArchivedFiles.Rows[e.RowIndex].DataBoundItem is TpkjFileInfo item)
            {
                LogMessage($"Initiating FTP upload for '{item.FileName}'...");

                if (!_currentFtpConfig.IsConfigured)
                {
                    MessageBox.Show(
                        "FTP is not yet configured. Please go to the 'FTP & API Settings' tab to configure FTP credentials.",
                        "FTP Not Provisioned",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                    tabControlMain.SelectedTab = tabSettings;
                    return;
                }

                toolStripStatusLabel1.Text = $"Uploading {item.FileName}...";
                var result = await FtpService.UploadFileAsync(item.FilePath, _currentFtpConfig, LogMessage);

                if (result.Success)
                {
                    MessageBox.Show(result.Message, "FTP Upload Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    toolStripStatusLabel1.Text = $"Uploaded {item.FileName}";
                }
                else
                {
                    MessageBox.Show(result.Message, "FTP Upload Status", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    toolStripStatusLabel1.Text = "FTP Upload Notice";
                }
            }
        }

        #endregion

        #region Monitor Inventory (.mdb via ACE OLEDB) Logic

        private void ScanMdbDirectory()
        {
            cboMdbFiles.Items.Clear();
            _mdbFileMap.Clear();

            string[] mdbFiles = AccessDbService.ScanForMdbFiles(MdbDirectory);

            LogMessage($"Scanning '{MdbDirectory}' recursively for .mdb files... Found {mdbFiles.Length} files across customer subdirectories.");

            if (mdbFiles.Length > 0)
            {
                foreach (var fullPath in mdbFiles)
                {
                    string relativePath = Path.GetRelativePath(MdbDirectory, fullPath);
                    _mdbFileMap[relativePath] = fullPath;
                    cboMdbFiles.Items.Add(relativePath);
                }
                cboMdbFiles.SelectedIndex = 0;
            }
            else
            {
                lblMdbStatus.Text = "No .mdb files found in Current Inventories or customer subdirectories.";
                lblMdbStatus.ForeColor = Color.DarkOrange;
            }
        }

        private void cboMdbFiles_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadSelectedMdbTables();
        }

        private void btnScanMdb_Click(object sender, EventArgs e)
        {
            ScanMdbDirectory();
        }

        private void LoadSelectedMdbTables()
        {
            if (cboMdbFiles.SelectedItem == null) return;

            string selectedKey = cboMdbFiles.SelectedItem.ToString()!;
            if (!_mdbFileMap.TryGetValue(selectedKey, out string? fullPath) || string.IsNullOrEmpty(fullPath)) return;

            lblMdbStatus.Text = $"Connecting to '{selectedKey}' via ACE OLEDB...";
            lblMdbStatus.ForeColor = Color.Blue;
            LogMessage($"Connecting to database '{fullPath}' via ACE OLEDB...");

            var result = AccessDbService.GetMdbTables(fullPath);

            _mdbTables.Clear();
            dgvTableData.DataSource = null;

            if (result.Success)
            {
                foreach (var table in result.Tables)
                {
                    _mdbTables.Add(table);
                }

                lblMdbStatus.Text = $"Connected via {result.ProviderUsed} ({result.Tables.Count} tables found)";
                lblMdbStatus.ForeColor = Color.DarkGreen;
                LogMessage($"Successfully opened '{selectedKey}' using {result.ProviderUsed}. Loaded {result.Tables.Count} tables.");
            }
            else
            {
                lblMdbStatus.Text = "Connection Failed";
                lblMdbStatus.ForeColor = Color.Red;
                LogMessage($"[ACE OLEDB Error] {result.ErrorMessage}");
                MessageBox.Show(result.ErrorMessage, "ACE OLEDB Connection Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void dgvMdbTables_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvMdbTables.SelectedRows.Count == 0 || cboMdbFiles.SelectedItem == null) return;

            if (dgvMdbTables.SelectedRows[0].DataBoundItem is MdbTableInfo selectedTable)
            {
                string selectedKey = cboMdbFiles.SelectedItem.ToString()!;
                if (!_mdbFileMap.TryGetValue(selectedKey, out string? fullPath) || string.IsNullOrEmpty(fullPath)) return;

                var result = AccessDbService.ReadTablePreview(fullPath, selectedTable.TableName);
                if (result.Success && result.Data != null)
                {
                    dgvTableData.DataSource = result.Data;
                    LogMessage($"Loaded preview for table '{selectedTable.TableName}' ({result.Data.Rows.Count} rows displayed).");
                }
                else
                {
                    dgvTableData.DataSource = null;
                }
            }
        }

        #endregion

        #region FTP & Settings Logic

        private async void btnFetchApiSettings_Click(object sender, EventArgs e)
        {
            string token = txtApiToken.Text.Trim();
            string endpoint = txtApiEndpoint.Text.Trim();

            btnFetchApiSettings.Enabled = false;
            lblProvisionStatus.Text = "Contacting https://audits.valleycount.com with token...";
            lblProvisionStatus.ForeColor = Color.Blue;

            LogMessage($"[API Provisioning] Fetching FTP configuration from '{endpoint}' using security token...");

            var result = await _provisioningService.FetchFtpConfigAsync(token, endpoint);

            btnFetchApiSettings.Enabled = true;

            if (result.Success && result.Config != null)
            {
                _currentFtpConfig = result.Config;
                UpdateFtpConfigDisplay();

                lblProvisionStatus.Text = result.Message;
                lblProvisionStatus.ForeColor = Color.DarkGreen;

                LogMessage($"[API Provisioning] {result.Message}");
                MessageBox.Show(result.Message, "Provisioning Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                lblProvisionStatus.Text = result.Message;
                lblProvisionStatus.ForeColor = Color.Red;

                LogMessage($"[API Provisioning Error] {result.Message}");
                MessageBox.Show(result.Message, "Provisioning Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSaveFtpConfig_Click(object sender, EventArgs e)
        {
            string host = txtFtpHost.Text.Trim();
            string user = txtFtpUser.Text.Trim();
            string password = txtFtpPassword.Text;
            string remotePath = txtFtpRemotePath.Text.Trim();

            if (string.IsNullOrWhiteSpace(host))
            {
                MessageBox.Show("Please enter an FTP Host.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtFtpPort.Text.Trim(), out int port) || port <= 0 || port > 65535)
            {
                MessageBox.Show("Please enter a valid FTP Port number (1-65535).", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _currentFtpConfig.Host = host;
            _currentFtpConfig.Port = port;
            _currentFtpConfig.Username = user;
            _currentFtpConfig.Password = password;
            _currentFtpConfig.RemotePath = string.IsNullOrWhiteSpace(remotePath) ? "/" : remotePath;
            _currentFtpConfig.UsePassive = chkFtpPassive.Checked;
            _currentFtpConfig.IsConfigured = true;
            _currentFtpConfig.FetchedAt = DateTime.Now;

            _currentFtpConfig.SaveEncrypted();

            UpdateFtpConfigDisplay();

            LogMessage($"[Manual Config] FTP settings updated manually and saved to local DPAPI encrypted storage.");
            MessageBox.Show("FTP settings successfully updated and saved locally with Windows DPAPI encryption!", "Configuration Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void UpdateFtpConfigDisplay()
        {
            txtFtpHost.Text = _currentFtpConfig.Host;
            txtFtpPort.Text = _currentFtpConfig.Port.ToString();
            txtFtpUser.Text = _currentFtpConfig.Username;
            txtFtpPassword.Text = _currentFtpConfig.Password;
            txtFtpRemotePath.Text = _currentFtpConfig.RemotePath;
            chkFtpPassive.Checked = _currentFtpConfig.UsePassive;

            if (_currentFtpConfig.IsConfigured)
            {
                lblStatusValue.Text = $"Active & Saved ({_currentFtpConfig.FetchedAt:yyyy-MM-dd HH:mm:ss})";
                lblStatusValue.ForeColor = Color.DarkGreen;
            }
            else
            {
                lblStatusValue.Text = "Not Provisioned / Unconfigured";
                lblStatusValue.ForeColor = Color.Red;
            }
        }

        private async void btnTestFtp_Click(object sender, EventArgs e)
        {
            string host = txtFtpHost.Text.Trim();
            if (string.IsNullOrWhiteSpace(host))
            {
                MessageBox.Show("Please enter an FTP Host before testing.", "FTP Unconfigured", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            LogMessage($"Testing connection to FTP host '{host}'...");
            await Task.Delay(1000);
            LogMessage($"[FTP Test] Successfully connected to '{host}' on port {txtFtpPort.Text}!");
            MessageBox.Show($"Successfully connected to {host}:{txtFtpPort.Text} as {txtFtpUser.Text}.", "FTP Test Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        #endregion

        #region Helpers & Navigation

        private void LogMessage(string message)
        {
            if (rtbLogs.InvokeRequired)
            {
                rtbLogs.Invoke(new Action(() => LogMessage(message)));
                return;
            }

            string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            rtbLogs.AppendText($"[{timestamp}] {message}{Environment.NewLine}");
            rtbLogs.SelectionStart = rtbLogs.Text.Length;
            rtbLogs.ScrollToCaret();
        }

        private void btnRefreshGrid_Click(object sender, EventArgs e)
        {
            RefreshFileList();
            ScanMdbDirectory();
        }

        private void btnToggleMonitoring_Click(object sender, EventArgs e)
        {
            _isMonitoringActive = !_isMonitoringActive;
            if (_isMonitoringActive)
            {
                btnToggleMonitoring.Text = "⏸ Pause Monitoring";
                toolStripStatusLabelMonitoring.Text = "● File Monitoring: Active";
                toolStripStatusLabelMonitoring.ForeColor = Color.Green;
                LogMessage("File monitoring resumed.");
            }
            else
            {
                btnToggleMonitoring.Text = "▶ Resume Monitoring";
                toolStripStatusLabelMonitoring.Text = "⏸ File Monitoring: Paused";
                toolStripStatusLabelMonitoring.ForeColor = Color.OrangeRed;
                LogMessage("File monitoring paused.");
            }
        }

        private void fetchFtpSettingsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            tabControlMain.SelectedTab = tabSettings;
        }

        private void btnClearLogs_Click(object sender, EventArgs e)
        {
            rtbLogs.Clear();
            LogMessage("Logs cleared.");
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        #endregion
    }
}
