using System.Data;
using System.Data.OleDb;

namespace TimaAssistant
{
    public class MdbTableInfo
    {
        public string TableName { get; set; } = string.Empty;
        public string TableType { get; set; } = string.Empty;
        public int RowCount { get; set; }
        public DateTime CreatedDate { get; set; }
    }

    public class AccessDbService
    {
        public const string WatchDirectory = @"C:\ProgramData\AST\Titan_Inventory_Manager_Advanced\Current Inventories";

        public static string[] ScanForMdbFiles(string directoryPath = WatchDirectory)
        {
            if (!Directory.Exists(directoryPath))
            {
                return Array.Empty<string>();
            }

            return Directory.GetFiles(directoryPath, "*.mdb", SearchOption.AllDirectories);
        }

        public static (bool Success, List<MdbTableInfo> Tables, string ProviderUsed, string ErrorMessage) GetMdbTables(string mdbFilePath)
        {
            var tables = new List<MdbTableInfo>();
            if (!File.Exists(mdbFilePath))
            {
                return (false, tables, string.Empty, $"File not found: '{mdbFilePath}'");
            }

            // Connection string candidates (ACE OLEDB 12.0 first, then Jet OLEDB 4.0)
            string[] connectionStrings = new string[]
            {
                $"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={mdbFilePath};Persist Security Info=False;",
                $"Provider=Microsoft.ACE.OLEDB.16.0;Data Source={mdbFilePath};Persist Security Info=False;",
                $"Provider=Microsoft.Jet.OLEDB.4.0;Data Source={mdbFilePath};"
            };

            Exception? lastEx = null;

            foreach (var connStr in connectionStrings)
            {
                try
                {
                    using (var conn = new OleDbConnection(connStr))
                    {
                        conn.Open();

                        string providerName = connStr.Split(';')[0];
                        DataTable schemaTable = conn.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, new object?[] { null, null, null, "TABLE" })!;

                        if (schemaTable != null)
                        {
                            foreach (DataRow row in schemaTable.Rows)
                            {
                                string tableName = row["TABLE_NAME"]?.ToString() ?? string.Empty;
                                string tableType = row["TABLE_TYPE"]?.ToString() ?? "TABLE";

                                if (string.IsNullOrWhiteSpace(tableName)) continue;

                                int rowCount = GetTableRowCount(conn, tableName);

                                tables.Add(new MdbTableInfo
                                {
                                    TableName = tableName,
                                    TableType = tableType,
                                    RowCount = rowCount,
                                    CreatedDate = File.GetLastWriteTime(mdbFilePath)
                                });
                            }
                        }

                        return (true, tables, providerName, string.Empty);
                    }
                }
                catch (Exception ex)
                {
                    lastEx = ex;
                }
            }

            return (false, tables, string.Empty, lastEx?.Message ?? "Unable to connect via ACE or Jet OLEDB providers. Please ensure Microsoft Access Database Engine (ACE OLEDB) is installed.");
        }

        public static (bool Success, DataTable? Data, string ErrorMessage) ReadTablePreview(string mdbFilePath, string tableName, int maxRows = 100)
        {
            if (!File.Exists(mdbFilePath))
            {
                return (false, null, "File not found.");
            }

            string[] connectionStrings = new string[]
            {
                $"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={mdbFilePath};Persist Security Info=False;",
                $"Provider=Microsoft.ACE.OLEDB.16.0;Data Source={mdbFilePath};Persist Security Info=False;",
                $"Provider=Microsoft.Jet.OLEDB.4.0;Data Source={mdbFilePath};"
            };

            foreach (var connStr in connectionStrings)
            {
                try
                {
                    using (var conn = new OleDbConnection(connStr))
                    {
                        conn.Open();
                        string query = $"SELECT TOP {maxRows} * FROM [{tableName}]";
                        using (var adapter = new OleDbDataAdapter(query, conn))
                        {
                            var dt = new DataTable();
                            adapter.Fill(dt);
                            return (true, dt, string.Empty);
                        }
                    }
                }
                catch
                {
                    // Try next connection string
                }
            }

            return (false, null, "Failed to read table contents.");
        }

        private static int GetTableRowCount(OleDbConnection conn, string tableName)
        {
            try
            {
                using (var cmd = new OleDbCommand($"SELECT COUNT(*) FROM [{tableName}]", conn))
                {
                    object? result = cmd.ExecuteScalar();
                    if (result != null && int.TryParse(result.ToString(), out int count))
                    {
                        return count;
                    }
                }
            }
            catch
            {
                // Return 0 if count query fails
            }
            return 0;
        }
    }
}
