# TIMA Assistant (Titan Inventory Manager Assistant)

**TIMA Assistant** is a Windows Desktop Application built with .NET 10 WinForms designed to work alongside Titan Inventory Manager Advanced. It monitors archived inventory files, inspects customer Access database files via ACE OLEDB, and securely handles file uploads to remote FTP servers using token-based provisioning and Windows DPAPI encryption.

---

## 🌟 Key Features

### 1. Archived Inventories Monitor (`.tpkj`)
* **Real-time File Watching**: Automatically monitors `C:\ProgramData\AST\Titan_Inventory_Manager_Advanced\Archived Inventories` for `.tpkj` files using a combination of `FileSystemWatcher` and a 10-second background polling timer.
* **File Size Growth Detection**: Tracks baseline file sizes vs. current file sizes. Any file whose size increases is highlighted in **bold warning formatting**.
* **One-Click FTP Upload**: Features custom-styled **Send To FTP** action buttons for uploading updated inventory archives directly to the configured FTP vault.

### 2. Monitor Inventory (`.mdb` via ACE OLEDB)
* **Recursive Customer Subdirectory Scanning**: Recursively scans `C:\ProgramData\AST\Titan_Inventory_Manager_Advanced\Current Inventories` across customer subfolders (e.g. `Current Inventories\<CustomerName>\*.mdb`).
* **ACE OLEDB Database Reader**: Connects to Access `.mdb` databases using `Microsoft.ACE.OLEDB.12.0` / `Microsoft.ACE.OLEDB.16.0` (with `Microsoft.Jet.OLEDB.4.0` fallback).
* **Table Schema & Data Preview**: Displays all database tables, record counts, and table types in an interactive table grid, alongside a live preview grid of top records.

### 3. Dynamic & Manual Encrypted FTP Provisioning
* **Token-Based Provisioning (`audits.valleycount.com`)**: Supports fetching remote FTP settings dynamically over HTTPS using a security token, keeping plain-text FTP credentials out of application installers.
* **Local DPAPI Encryption**: Encrypts cached and manually edited FTP credentials locally using **Windows DPAPI** (`System.Security.Cryptography.ProtectedData`), ensuring passwords remain secure on disk.
* **Editable Configuration Panel**: Allows manual editing of host, port, username, password, remote directory, and passive mode settings with a dedicated **Test Connection** utility.

### 4. Tabbed Interface & Activity Logging
* **TabControl Layout**: Clean tabbed navigation separating **Archived Inventories**, **Monitor Inventory**, **FTP & API Settings**, and **Activity Logs**.
* **Terminal Activity Logs**: Real-time log viewer tracking file watcher events, OLEDB database queries, and FTP upload statuses.

---

## 🛠️ Technology Stack

* **Framework**: .NET 10.0 (Windows Forms)
* **Language**: C# 13
* **Database Provider**: `System.Data.OleDb` (v10.0.10)
* **Security & Encryption**: Windows DPAPI (`System.Security.Cryptography.ProtectedData`)

---

## 🚀 Building and Running

### Prerequisites
1. [.NET 10.0 SDK](https://dotnet.microsoft.com/download)
2. Microsoft Access Database Engine (ACE OLEDB 12.0/16.0) or Microsoft Jet OLEDB 4.0

### Build & Run
```bash
# Clone the repository
git clone https://github.com/ValleyInv/TimaAssistant.git
cd TimaAssistant/TimaAssistant

# Build the project
dotnet build

# Run the application
dotnet run
```
