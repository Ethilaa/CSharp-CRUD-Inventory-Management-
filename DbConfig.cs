using System;
using System.IO;
using System.Linq;
using System.Xml.Linq;

namespace InventoryOOP2
{
    public static class DbConfig
    {
        // Default Connection String (LocalDB, SQL Express, or Localhost can be configured)
        public static string ConnectionString { get; set; } = @"Server=(localdb)\MSSQLLocalDB;Database=InventoryDB;Integrated Security=True;TrustServerCertificate=True;";

        static DbConfig()
        {
            LoadFromConfigFile();
        }

        public static void LoadFromConfigFile()
        {
            try
            {
                string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                string[] possibleConfigPaths = new[]
                {
                    Path.Combine(baseDir, "App.config"),
                    Path.Combine(baseDir, "InventoryOOP2.dll.config"),
                    Path.Combine(baseDir, "..", "..", "..", "App.config")
                };

                foreach (string configPath in possibleConfigPaths)
                {
                    if (File.Exists(configPath))
                    {
                        XDocument doc = XDocument.Load(configPath);
                        var addElement = doc.Descendants("connectionStrings")
                                            .Descendants("add")
                                            .FirstOrDefault(x => (string)x.Attribute("name") == "InventoryDbConn");
                        if (addElement != null)
                        {
                            string conn = (string)addElement.Attribute("connectionString");
                            if (!string.IsNullOrWhiteSpace(conn))
                            {
                                ConnectionString = conn;
                                break;
                            }
                        }
                    }
                }
            }
            catch
            {
                // Fall back to default
            }
        }
    }
}
