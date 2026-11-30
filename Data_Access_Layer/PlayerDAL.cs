using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data_Access_Layer
{
    public class PlayerStats
    {
        public string Username { get; set; }
        public int Currency { get; set; }
        public long LifetimeCurrency { get; set; }
    }

    public class PlayerDAL
    {
        private readonly string ConnStr = ConfigurationManager.ConnectionStrings["TestDatabase"].ConnectionString;

        public PlayerStats GetPlayerStats(int userId)
        {
            using (var conn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(
                "SELECT Username, Currency, LifetimeCurrency FROM USERS WHERE UserId = @UserId", conn))
            {
                cmd.Parameters.AddWithValue("@UserId", userId);
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        return null;
                    }
                    return new PlayerStats
                    {
                        Username = (string)reader["Username"],
                        Currency = Convert.ToInt32(reader["Currency"]),
                        LifetimeCurrency = Convert.ToInt64(reader["LifetimeCurrency"])
                    };
                }
            }
        }

    }
}
