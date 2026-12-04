using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data_Access_Layer
{

    public class TaskData
    {
        public int TaskID { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int Duration { get; set; }
        public int BreakShort { get; set; }
        public int BreakLong { get; set; }
        public int Progress { get; set; }
        public int RewardID { get; set; }
        public int RewardAmt { get; set; }
    }

    public class AkashicDAL
	{
        private static string ConnStr
        {
            get
            {
                return ConfigurationManager.ConnectionStrings["TestDatabase"].ConnectionString;
            }
        }

		public List<TaskData> GetAllTasks(int userID)
		{
			var records = new List<TaskData>();
			using (var conn = new SqlConnection(ConnStr))
			using (var cmd = new SqlCommand("SELECT TaskID, Name FROM USER_TASKS WHERE UserId = @UserID ORDER BY TaskID", conn))
			{
				cmd.Parameters.AddWithValue("@UserID", userID);
				conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        records.Add(new TaskData
                        {
                            TaskID = (int)reader["TaskID"],
                            Name = (string)reader["Name"]
                        });
                    }
                }
            }
            return records;
        }

        public int GetNextTaskID(int userID)
        {
            using (var conn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand("SELECT ISNULL(MAX(TaskID), 0) + 1 FROM USER_TASKS WHERE UserId = @UserID", conn))
            {
                cmd.Parameters.AddWithValue("@UserID", userID);
                conn.Open();
                return (int)cmd.ExecuteScalar();
            }
        }

        public TaskData GetSpecific(int taskID, int userID)
        {
            var task = new TaskData();
            using (var conn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand("SELECT Name, Description, Duration, BreakShort, BreakLong, Progress, RewardID, RewardAmt FROM USER_TASKS WHERE UserId = @UserID AND TaskID = @TaskID", conn))
            {
                cmd.Parameters.AddWithValue("@TaskID", taskID);
                cmd.Parameters.AddWithValue("@UserID", userID);
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        task = new TaskData
                        {
                            Name = (string)reader["Name"],
                            Description = (string)reader["Description"],
                            Duration = (int)reader["Duration"],
                            BreakShort = (int)reader["BreakShort"],
                            BreakLong = (int)reader["BreakLong"],
                            Progress = (int)reader["Progress"],
                            RewardID = (int)reader["RewardID"],
                            RewardAmt = (int)reader["RewardAmt"]
                        };
                    }
                }
            }
            return task;
        }


        public int InsertRecord(TaskData task, int userID)
        {
            using (var conn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(@"INSERT INTO USER_TASKS (TaskID, Name, Description, Duration, BreakShort, BreakLong, Progress, RewardID, RewardAmt, UserId) VALUES (@TaskID, @Name, @Description, @Duration, @BreakShort, @BreakLong, @Progress, @RewardID, @RewardAmt, @UserID)", conn))
            {
                cmd.Parameters.AddWithValue("@TaskID", task.TaskID);
                cmd.Parameters.AddWithValue("@Name", task.Name);
                cmd.Parameters.AddWithValue("@Description", task.Description);
                cmd.Parameters.AddWithValue("@Duration", task.Duration);
                cmd.Parameters.AddWithValue("@BreakShort", task.BreakShort);
                cmd.Parameters.AddWithValue("@BreakLong", task.BreakLong);
                cmd.Parameters.AddWithValue("@Progress", task.Progress);
                cmd.Parameters.AddWithValue("@RewardID", task.RewardID);
                cmd.Parameters.AddWithValue("@RewardAmt", task.RewardAmt);
                cmd.Parameters.AddWithValue("@UserID", userID);

                conn.Open();
                return (int)cmd.ExecuteNonQuery();
            }
        }

        public int AutoUpdateRecord(int taskID, int newProgress, int userID)
        {
            using (var conn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(@"UPDATE USER_TASKS SET Progress = @NewProgress WHERE UserId = @UserID AND TaskID = @TaskID", conn))
            {
                cmd.Parameters.AddWithValue("@TaskID", taskID);
                cmd.Parameters.AddWithValue("@NewProgress", newProgress);
                cmd.Parameters.AddWithValue("@UserID", userID);

                conn.Open();
                return (int)cmd.ExecuteNonQuery();
            }
        }

        public int EditRecord(TaskData task, int newProgress, int userID)
        {
            using (var conn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(@"UPDATE USER_TASKS SET Name = @Name, Description = @Description, Duration = @Duration, BreakShort = @BreakShort, BreakLong = @BreakLong, Progress = @Progress, RewardID = @RewardID, RewardAmt = @RewardAmt WHERE UserId = @UserID AND TaskID = @TaskID", conn))
            {
                cmd.Parameters.AddWithValue("@TaskID", task.TaskID);
                cmd.Parameters.AddWithValue("@Name", task.Name);
                cmd.Parameters.AddWithValue("@Description", task.Description);
                cmd.Parameters.AddWithValue("@Duration", task.Duration);
                cmd.Parameters.AddWithValue("@BreakShort", task.BreakShort);
                cmd.Parameters.AddWithValue("@BreakLong", task.BreakLong);
                cmd.Parameters.AddWithValue("@Progress", newProgress);
                cmd.Parameters.AddWithValue("@RewardID", task.RewardID);
                cmd.Parameters.AddWithValue("@RewardAmt", task.RewardAmt);
                cmd.Parameters.AddWithValue("@UserID", userID);
                conn.Open();
                return (int)cmd.ExecuteNonQuery();
            }
        }

        public int DeleteRecord(int taskID, int userID)
        {
            using (var conn = new SqlConnection(ConnStr))

            using (var cmd = new SqlCommand(@"SELECT * FROM USER_TASKS WHERE UserId = @UserID AND TaskID = @TaskID", conn))
            {
                cmd.Parameters.AddWithValue("@TaskID", taskID);
                cmd.Parameters.AddWithValue("@UserID", userID);
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (!reader.HasRows) { return -1; }// No record found to delete
                    
                    int rowCount = 0;
                    while (reader.Read()) { rowCount++; }
                    if (rowCount > 1) { return -2; } // More than one record found, something went wrong
                }
            }
            
            // If we reach here, it means the task exists and is completed, so we can proceed to delete it
            
            using (var conn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(@"DELETE FROM USER_TASKS WHERE UserId = @UserID AND TaskID = @TaskID", conn))
            {
                cmd.Parameters.AddWithValue("@TaskID", taskID);
                cmd.Parameters.AddWithValue("@UserID", userID);
                conn.Open();
                return (int)cmd.ExecuteNonQuery();
            }
        }
    }
}
