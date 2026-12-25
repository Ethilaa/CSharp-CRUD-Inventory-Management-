using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace InventoryOOP2
{
    public class InventoryDb
    {
        private string connectionString;
        public string ActiveConnectionString => connectionString;
        public string ActiveServerName { get; private set; } = "";

        public InventoryDb(string connStr = null)
        {
            connectionString = connStr ?? DbConfig.ConnectionString;
        }

        private SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }

        public bool EnsureDatabaseAndTable(out string message)
        {
            message = "";
            var candidates = new List<string>();

            // 1. User-configured string from App.config
            if (!string.IsNullOrWhiteSpace(DbConfig.ConnectionString))
            {
                candidates.Add(DbConfig.ConnectionString);
            }

            // 2. Common local SQL Server instances for automatic probing
            string[] commonServers = new[]
            {
                @"(localdb)\MSSQLLocalDB",
                "localhost",
                ".",
                @".\SQLEXPRESS",
                @"(localdb)\ProjectsV13"
            };

            foreach (var s in commonServers)
            {
                string connStr = $"Server={s};Database=InventoryDB;Integrated Security=True;TrustServerCertificate=True;Connection Timeout=3;";
                if (!candidates.Contains(connStr))
                {
                    candidates.Add(connStr);
                }
            }

            string lastError = "";

            foreach (var candidate in candidates)
            {
                try
                {
                    using (var conn = new SqlConnection(candidate))
                    {
                        conn.Open();
                        connectionString = candidate;
                        ActiveServerName = conn.DataSource;

                        EnsureTableAndSeed(conn);

                        message = $"Connected to SQL Server: {ActiveServerName} (Database: InventoryDB)";
                        return true;
                    }
                }
                catch (SqlException sex)
                {
                    lastError = sex.Message;

                    // If error is 4060: Cannot open database "InventoryDB".
                    // The server is alive, but InventoryDB is not yet created. Let's create it via master!
                    if (sex.Number == 4060)
                    {
                        try
                        {
                            var builder = new SqlConnectionStringBuilder(candidate)
                            {
                                InitialCatalog = "master",
                                ConnectTimeout = 3
                            };

                            using (var masterConn = new SqlConnection(builder.ConnectionString))
                            {
                                masterConn.Open();
                                using (var cmd = new SqlCommand("IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'InventoryDB') CREATE DATABASE InventoryDB;", masterConn))
                                {
                                    cmd.ExecuteNonQuery();
                                }
                            }

                            // Now reconnect to the newly created InventoryDB
                            using (var conn = new SqlConnection(candidate))
                            {
                                conn.Open();
                                connectionString = candidate;
                                ActiveServerName = conn.DataSource;

                                EnsureTableAndSeed(conn);

                                message = $"Connected to SQL Server: {ActiveServerName} (Database: InventoryDB created automatically)";
                                return true;
                            }
                        }
                        catch (Exception ex2)
                        {
                            lastError = ex2.Message;
                        }
                    }
                }
                catch (Exception ex)
                {
                    lastError = ex.Message;
                }
            }

            message = lastError;
            return false;
        }

        private void EnsureTableAndSeed(SqlConnection conn)
        {
            string createTableSql = @"
                IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Products')
                BEGIN
                    CREATE TABLE Products (
                        Id NVARCHAR(50) PRIMARY KEY,
                        Name NVARCHAR(100) NOT NULL,
                        Price DECIMAL(18, 2) NOT NULL,
                        Quantity INT NOT NULL,
                        Type NVARCHAR(50) NOT NULL,
                        ExpiryDate DATETIME NULL,
                        StockStatus NVARCHAR(50) NULL
                    );
                END";

            using (var cmd = new SqlCommand(createTableSql, conn))
            {
                cmd.ExecuteNonQuery();
            }

            // Ensure StockStatus column exists if table was created previously without it
            string alterColSql = @"
                IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Products') AND name = 'StockStatus')
                BEGIN
                    ALTER TABLE Products ADD StockStatus NVARCHAR(50) NULL;
                END";

            using (var cmd = new SqlCommand(alterColSql, conn))
            {
                cmd.ExecuteNonQuery();
            }

            // Migrate legacy IDs to P01, P02, P03, P04 if they exist
            string migrateSql = @"
                IF EXISTS (SELECT 1 FROM Products WHERE Id = 'P101') UPDATE Products SET Id = 'P01' WHERE Id = 'P101';
                IF EXISTS (SELECT 1 FROM Products WHERE Id = 'P102') UPDATE Products SET Id = 'P02' WHERE Id = 'P102';
                IF EXISTS (SELECT 1 FROM Products WHERE Id = 'P201') UPDATE Products SET Id = 'P03' WHERE Id = 'P201';
                IF EXISTS (SELECT 1 FROM Products WHERE Id = 'P202') UPDATE Products SET Id = 'P04' WHERE Id = 'P202';";

            using (var cmd = new SqlCommand(migrateSql, conn))
            {
                cmd.ExecuteNonQuery();
            }

            // Check if table is empty; if so, populate with initial data
            string checkSql = "SELECT COUNT(1) FROM Products";
            using (var cmd = new SqlCommand(checkSql, conn))
            {
                int count = (int)cmd.ExecuteScalar();
                if (count == 0)
                {
                    SeedInitialData(conn);
                }
            }
        }

        private void SeedInitialData(SqlConnection conn)
        {
            var seedProducts = new Product[]
            {
                new GeneralProduct("P01", "Rice 5kg", 450, 30, "In Stock"),
                new GeneralProduct("P02", "Soybean Oil 2L", 380, 18, "In Stock"),
                new PerishableProduct("P03", "Fresh Milk 1L", 95, 40, DateTime.Today.AddDays(2), "In Stock"),
                new PerishableProduct("P04", "Bread", 60, 25, DateTime.Today.AddDays(6), "In Stock")
            };

            foreach (var p in seedProducts)
            {
                string insertSql = @"
                    INSERT INTO Products (Id, Name, Price, Quantity, Type, ExpiryDate, StockStatus)
                    VALUES (@Id, @Name, @Price, @Quantity, @Type, @ExpiryDate, @StockStatus)";

                using (var cmd = new SqlCommand(insertSql, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", p.Id);
                    cmd.Parameters.AddWithValue("@Name", p.Name);
                    cmd.Parameters.AddWithValue("@Price", p.Price);
                    cmd.Parameters.AddWithValue("@Quantity", p.Quantity);
                    cmd.Parameters.AddWithValue("@Type", p.Type);
                    cmd.Parameters.AddWithValue("@StockStatus", (object)p.StockStatus ?? DBNull.Value);

                    if (p is PerishableProduct peri)
                    {
                        cmd.Parameters.AddWithValue("@ExpiryDate", peri.ExpiryDate);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@ExpiryDate", DBNull.Value);
                    }

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public List<Product> GetAll()
        {
            var list = new List<Product>();

            using (var conn = GetConnection())
            {
                conn.Open();
                string sql = "SELECT Id, Name, Price, Quantity, Type, ExpiryDate, StockStatus FROM Products ORDER BY Id";

                using (var cmd = new SqlCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string id = reader["Id"].ToString();
                        string name = reader["Name"].ToString();
                        decimal price = Convert.ToDecimal(reader["Price"]);
                        int qty = Convert.ToInt32(reader["Quantity"]);
                        string type = reader["Type"].ToString();
                        string stockStatus = reader["StockStatus"] != DBNull.Value ? reader["StockStatus"].ToString() : null;

                        if (type.Equals("Perishable", StringComparison.OrdinalIgnoreCase))
                        {
                            DateTime expiry = reader["ExpiryDate"] != DBNull.Value
                                ? Convert.ToDateTime(reader["ExpiryDate"])
                                : DateTime.Today;
                            list.Add(new PerishableProduct(id, name, price, qty, expiry, stockStatus));
                        }
                        else
                        {
                            list.Add(new GeneralProduct(id, name, price, qty, stockStatus));
                        }
                    }
                }
            }

            return list;
        }

        public bool Exists(string id)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                string sql = "SELECT COUNT(1) FROM Products WHERE UPPER(Id) = @Id";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id.Trim().ToUpper());
                    return ((int)cmd.ExecuteScalar()) > 0;
                }
            }
        }

        public void Insert(Product p)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                string sql = @"
                    INSERT INTO Products (Id, Name, Price, Quantity, Type, ExpiryDate, StockStatus)
                    VALUES (@Id, @Name, @Price, @Quantity, @Type, @ExpiryDate, @StockStatus)";

                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", p.Id);
                    cmd.Parameters.AddWithValue("@Name", p.Name);
                    cmd.Parameters.AddWithValue("@Price", p.Price);
                    cmd.Parameters.AddWithValue("@Quantity", p.Quantity);
                    cmd.Parameters.AddWithValue("@Type", p.Type);
                    cmd.Parameters.AddWithValue("@StockStatus", (object)p.StockStatus ?? DBNull.Value);

                    if (p is PerishableProduct peri)
                    {
                        cmd.Parameters.AddWithValue("@ExpiryDate", peri.ExpiryDate);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@ExpiryDate", DBNull.Value);
                    }

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Update(Product p)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                string sql = @"
                    UPDATE Products 
                    SET Name = @Name, 
                        Price = @Price, 
                        Quantity = @Quantity, 
                        Type = @Type, 
                        ExpiryDate = @ExpiryDate,
                        StockStatus = @StockStatus 
                    WHERE Id = @Id";

                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", p.Id);
                    cmd.Parameters.AddWithValue("@Name", p.Name);
                    cmd.Parameters.AddWithValue("@Price", p.Price);
                    cmd.Parameters.AddWithValue("@Quantity", p.Quantity);
                    cmd.Parameters.AddWithValue("@Type", p.Type);
                    cmd.Parameters.AddWithValue("@StockStatus", (object)p.StockStatus ?? DBNull.Value);

                    if (p is PerishableProduct peri)
                    {
                        cmd.Parameters.AddWithValue("@ExpiryDate", peri.ExpiryDate);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@ExpiryDate", DBNull.Value);
                    }

                    int affected = cmd.ExecuteNonQuery();
                    if (affected == 0)
                    {
                        throw new InvalidOperationException("Product " + p.Id + " was not found in the database.");
                    }
                }
            }
        }

        public void Delete(string id)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                string sql = "DELETE FROM Products WHERE UPPER(Id) = @Id";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id.Trim().ToUpper());
                    int affected = cmd.ExecuteNonQuery();
                    if (affected == 0)
                    {
                        throw new InvalidOperationException("Product " + id + " was not found in the database.");
                    }
                }
            }
        }
    }
}
