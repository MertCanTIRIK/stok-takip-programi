using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;

namespace mert_can_stok_takip_sistemi
{
    internal static class Database
    {
        private static string ConnectionString =>
            ConfigurationManager.ConnectionStrings["DefaultConnection"]?.ConnectionString;

        public static void EnsureConnection()
        {
            if (string.IsNullOrWhiteSpace(ConnectionString))
                throw new InvalidOperationException("App.config içinde DefaultConnection bulunamadı.");

            using (var con = new SqlConnection(ConnectionString))
            {
                con.Open();
            }

            EnsureSchema();
        }

        private static void EnsureSchema()
        {
            using (var con = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand(@"
IF COL_LENGTH('dbo.StockItems', 'CreatedAt') IS NULL
BEGIN
    ALTER TABLE dbo.StockItems ADD CreatedAt DATETIME2(0) NOT NULL CONSTRAINT DF_StockItems_CreatedAt DEFAULT (SYSDATETIME());
END
IF COL_LENGTH('dbo.StockItems', 'ImagePath') IS NULL
BEGIN
    ALTER TABLE dbo.StockItems ADD ImagePath NVARCHAR(260) NULL;
END", con))
            {
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static bool UsernameExists(string username)
        {
            using (var con = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand("SELECT COUNT(1) FROM dbo.Users WHERE Username=@u", con))
            {
                cmd.Parameters.AddWithValue("@u", username);
                con.Open();
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        public static void CreateUser(string username, string password)
        {
            using (var con = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand(@"
INSERT INTO dbo.Users(Username, PasswordHash, IsActive)
VALUES(@u, @p, 1);", con))
            {
                cmd.Parameters.AddWithValue("@u", username);
                cmd.Parameters.AddWithValue("@p", password);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static bool ValidateUser(string username, string password)
        {
            using (var con = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand(@"
SELECT COUNT(1)
FROM dbo.Users
WHERE Username=@u AND PasswordHash=@p AND IsActive=1;", con))
            {
                cmd.Parameters.AddWithValue("@u", username);
                cmd.Parameters.AddWithValue("@p", password);
                con.Open();
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        public static List<Warehouse> LoadWarehouses()
        {
            var list = new List<Warehouse>();
            using (var con = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand(@"
SELECT WarehouseId, Name, CreatedAt
FROM dbo.Warehouses
WHERE IsDeleted=0
ORDER BY Name;", con))
            {
                con.Open();
                using (var rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        var id = rd.GetInt32(0);
                        var name = rd.GetString(1);
                        var createdAt = rd.GetDateTime(2);
                        list.Add(new Warehouse(id, name, createdAt));
                    }
                }
            }
            return list;
        }

        public static List<StockItem> LoadStockItems(int warehouseId)
        {
            var list = new List<StockItem>();
            using (var con = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand(@"
SELECT StockItemId, ProductName, Quantity, UnitPrice, CreatedAt, UpdatedAt, ImagePath
FROM dbo.StockItems
WHERE WarehouseId=@wid AND IsDeleted=0
ORDER BY ProductName;", con))
            {
                cmd.Parameters.AddWithValue("@wid", warehouseId);
                con.Open();
                using (var rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        var item = new StockItem(
                            rd.GetInt32(0),
                            rd.GetString(1),
                            rd.GetInt32(2),
                            rd.GetDecimal(3))
                        {
                            CreatedAt = rd.GetDateTime(4),
                            UpdatedAt = rd.GetDateTime(5),
                            ImagePath = rd.IsDBNull(6) ? null : rd.GetString(6)
                        };
                        list.Add(item);
                    }
                }
            }
            return list;
        }

        public static int InsertWarehouse(string name)
        {
            using (var con = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand(@"
INSERT INTO dbo.Warehouses(Name, IsDeleted)
OUTPUT INSERTED.WarehouseId
VALUES(@n, 0);", con))
            {
                cmd.Parameters.AddWithValue("@n", name);
                con.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public static void SoftDeleteWarehouse(int warehouseId)
        {
            using (var con = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand("UPDATE dbo.Warehouses SET IsDeleted=1 WHERE WarehouseId=@id;", con))
            {
                cmd.Parameters.AddWithValue("@id", warehouseId);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static int InsertStockItem(int warehouseId, string name, int qty, decimal unitPrice, string imagePath)
        {
            using (var con = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand(@"
INSERT INTO dbo.StockItems(WarehouseId, ProductName, Quantity, UnitPrice, CreatedAt, UpdatedAt, ImagePath, IsDeleted)
OUTPUT INSERTED.StockItemId
VALUES(@wid, @n, @q, @p, SYSDATETIME(), SYSDATETIME(), @img, 0);", con))
            {
                cmd.Parameters.AddWithValue("@wid", warehouseId);
                cmd.Parameters.AddWithValue("@n", name);
                cmd.Parameters.AddWithValue("@q", qty);
                cmd.Parameters.AddWithValue("@p", unitPrice);
                cmd.Parameters.AddWithValue("@img", (object)imagePath ?? DBNull.Value);
                con.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public static void UpdateStockItem(int stockItemId, string name, int qty, decimal unitPrice, string imagePath)
        {
            using (var con = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand(@"
UPDATE dbo.StockItems
SET ProductName=@n, Quantity=@q, UnitPrice=@p, ImagePath=@img, UpdatedAt=SYSDATETIME()
WHERE StockItemId=@id;", con))
            {
                cmd.Parameters.AddWithValue("@id", stockItemId);
                cmd.Parameters.AddWithValue("@n", name);
                cmd.Parameters.AddWithValue("@q", qty);
                cmd.Parameters.AddWithValue("@p", unitPrice);
                cmd.Parameters.AddWithValue("@img", (object)imagePath ?? DBNull.Value);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static void SoftDeleteStockItem(int stockItemId)
        {
            using (var con = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand("UPDATE dbo.StockItems SET IsDeleted=1, UpdatedAt=SYSDATETIME() WHERE StockItemId=@id;", con))
            {
                cmd.Parameters.AddWithValue("@id", stockItemId);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}

