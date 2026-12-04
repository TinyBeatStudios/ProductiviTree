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
        public int TotalStudyMinutes { get; set; }
        public int CompletedFocusSessions { get; set; }
        public long LifetimeCurrency { get; set; }
    }

    public class PlayerDAL
    {
        private readonly string ConnStr = ConfigurationManager.ConnectionStrings["TestDatabase"].ConnectionString;

        public int rewardAmt = 100;

        public PlayerStats GetPlayerStats(int userId)
        {
            using (var conn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(
                "SELECT Username, Currency, TotalStudyMinutes, CompletedFocusSessions, LifetimeCurrency FROM USERS WHERE UserId = @UserId", conn))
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
                        TotalStudyMinutes = Convert.ToInt32(reader["TotalStudyMinutes"]),
                        CompletedFocusSessions = Convert.ToInt32(reader["CompletedFocusSessions"]),
                        LifetimeCurrency = Convert.ToInt64(reader["LifetimeCurrency"])
                    };
                }
            }
        }

        public int UpdateFocusSessions(int userId, int minutes)
        {
            using (var conn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(
                "UPDATE dbo.USERS SET TotalStudyMinutes = TotalStudyMinutes + @Minutes, CompletedFocusSessions = CompletedFocusSessions + 1, Currency = Currency + @RewardAmt, LifetimeCurrency = LifetimeCurrency + @RewardAmt WHERE UserId = @UserId", conn))
            {
                cmd.Parameters.AddWithValue("@UserId", userId);
                cmd.Parameters.AddWithValue("@Minutes", minutes);
                cmd.Parameters.AddWithValue("@RewardAmt", rewardAmt);
                conn.Open();

                return cmd.ExecuteNonQuery();
            }
        }
    }
}
