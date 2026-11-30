using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data_Access_Layer
{
    public class ShopItemData
    {
        public int ItemId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public string CssFile { get; set; }
        public string ItemType { get; set; }
    }

    public class ShopDAL
    {
        private readonly string ConnStr = ConfigurationManager.ConnectionStrings["TestDatabase"].ConnectionString;

        public List<ShopItemData> GetAllShopItems()
        {
            var shopItems = new List<ShopItemData>();
            using (var conn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(
                "SELECT ItemId, Name, Description, Price, CssFile, ItemType FROM SHOP_ITEMS ORDER BY Price", conn))
            {
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        shopItems.Add(new ShopItemData
                        {
                            ItemId = (int)reader["ItemId"],
                            Name = (string)reader["Name"],
                            Description = (string)reader["Description"],
                            Price = (int)reader["Price"],
                            CssFile = (string)reader["CssFile"],
                            ItemType = (string)reader["ItemType"]
                        });
                    }
                }
            }
            return shopItems;
        }

        public List<int> GetOwnedItemIds(int userId)
        {
            var shopItemIds = new List<int>();
            using (var conn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(
                "SELECT ItemId FROM USER_ITEMS WHERE UserId = @UserId", conn))
            {
                cmd.Parameters.AddWithValue("@UserId", userId);
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        shopItemIds.Add((int)reader["ItemId"]);
                    }
                }
            }
            return shopItemIds;
        }

        public int GetCurrency(int userId)
        {
            using (var conn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(
                "SELECT Currency FROM USERS WHERE UserId = @UserId", conn))
            {
                cmd.Parameters.AddWithValue("@UserId", userId);
                conn.Open();
                object result = cmd.ExecuteScalar();
                if (result == null)
                {
                    return 0;
                } 
                else
                {
                    return (int)result;
                }
            }
        }

        public int? GetEquippedItemId(int userId, string itemType)
        {
            string equippedColumn = GetEquippedColumn(itemType);
            using (var conn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(
                "SELECT " + equippedColumn + " FROM USERS WHERE UserId = @UserId", conn))
            {
                cmd.Parameters.AddWithValue("@UserId", userId);
                conn.Open();
                object result = cmd.ExecuteScalar();
                if (result == null || result == System.DBNull.Value)
                {
                    return (int?)null;
                }
                else
                {
                    return (int)result;
                }
            }
        }

        public string GetEquippedCssFile(int userId, string itemType)
        {
            string equippedColumn = GetEquippedColumn(itemType);
            using (var conn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(
                @"SELECT s.CssFile FROM USERS u
                  JOIN SHOP_ITEMS s ON s.ItemId = u." + equippedColumn + @"
                  WHERE u.UserId = @UserId AND s.ItemType = @ItemType", conn))
            {
                cmd.Parameters.AddWithValue("@UserId", userId);
                cmd.Parameters.AddWithValue("@ItemType", itemType);
                conn.Open();
                return cmd.ExecuteScalar() as string;
            }
        }

        private static string GetEquippedColumn(string itemType)
        {
            if (string.Equals(itemType, "Themes", StringComparison.OrdinalIgnoreCase))
            {
                return "EquippedThemeId";
            }

            if (string.Equals(itemType, "Hats", StringComparison.OrdinalIgnoreCase))
            {
                return "EquippedHatId";
            }

            throw new ArgumentException("Unsupported shop item type.", nameof(itemType));
        }

        public bool TryPurchase(int userId, int ItemId)
        {
            using (var conn = new SqlConnection(ConnStr))
            {
                conn.Open();
                using (var transaction = conn.BeginTransaction())
                {
                    const string deductSql =
                        @"UPDATE u SET u.Currency = u.Currency - s.Price
                          FROM USERS u, SHOP_ITEMS s
                          WHERE u.UserId = @UserId AND s.ItemId = @ItemId
                          AND u.Currency >= s.Price";

                    using (var deduct = new SqlCommand(deductSql, conn, transaction))
                    {
                        deduct.Parameters.AddWithValue("@UserId", userId);
                        deduct.Parameters.AddWithValue("@ItemId", ItemId);
                        
                        if (deduct.ExecuteNonQuery() == 0)
                        {
                            transaction.Rollback();
                            return false;
                        }
                    }

                    using (var grant = new SqlCommand(
                        "INSERT INTO USER_ITEMS (UserId, ItemId) VALUES (@UserId, @ItemId)", conn, transaction))
                    {
                        grant.Parameters.AddWithValue("@UserId", userId);
                        grant.Parameters.AddWithValue("@ItemId", ItemId);
                        grant.ExecuteNonQuery();
                    }

                    transaction.Commit();
                    return true;
                }
            }
        }

        public bool Equip(int userId, int itemId, string itemType)
        {
            string equippedColumn = GetEquippedColumn(itemType);
            string sql =
                @"UPDATE USERS SET " + equippedColumn + @" = @ItemId
                  WHERE UserId = @UserId
                    AND EXISTS (
                        SELECT 1 FROM SHOP_ITEMS s
                        WHERE s.ItemId = @ItemId AND s.ItemType = @ItemType
                          AND (s.Price = 0 OR EXISTS (
                              SELECT 1 FROM USER_ITEMS ui
                              WHERE ui.UserId = @UserId AND ui.ItemId = @ItemId)))";

            using (var conn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@UserId", userId);
                cmd.Parameters.AddWithValue("@ItemId", itemId);
                cmd.Parameters.AddWithValue("@ItemType", itemType);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
