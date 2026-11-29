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
        public int TimeReq { get; set; }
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

        public List<TaskData> GetAllTasks()
		{
            var records = new List<TaskData>();
            using (var conn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand("SELECT TaskID, Name FROM Tasks", conn))
            {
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
        public TaskData GetSpecific(int taskID)
        {
            var task = new TaskData();
            using (var conn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand("SELECT Name, Description, TimeReq, Progress, RewardID, RewardAmt FROM USER_TASKS WHERE TaskID = @TaskID", conn))
            {
                cmd.Parameters.AddWithValue("@TaskID", taskID);
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        task = new TaskData
                        {
                            Name = (string)reader["Name"],
                            Description = (string)reader["Description"],
                            TimeReq = (int)reader["TimeReq"],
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
            using (var cmd = new SqlCommand(@"INSERT INTO USER_TASKS (TaskID, Name, Description, TimeReq, Progress, RewardID, RewardAmt, UserId) VALUES (@TaskID, @Name, @Description, @TimeReq, @Progress, @RewardID, @RewardAmt, @UserID)", conn))
            {
                cmd.Parameters.AddWithValue("@TaskID", task.TaskID);
                cmd.Parameters.AddWithValue("@Name", task.Name);
                cmd.Parameters.AddWithValue("@Description", task.Description);
                cmd.Parameters.AddWithValue("@TimeReq", task.TimeReq);
                cmd.Parameters.AddWithValue("@Progress", task.Progress);
                cmd.Parameters.AddWithValue("@RewardID", task.RewardID);
                cmd.Parameters.AddWithValue("@RewardAmt", task.RewardAmt);
                cmd.Parameters.AddWithValue("@UserID", userID);

                conn.Open();
                return (int)cmd.ExecuteNonQuery();
            }
        }

        public int UpdateRecord(TaskData task, int newProgress)
        {
            using (var conn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(@"UPDATE USER_TASKS SET Progress = @NewProgress WHERE TaskID = @TaskID", conn))
            {
                cmd.Parameters.AddWithValue("@TaskID", task.TaskID);
                cmd.Parameters.AddWithValue("@NewProgress", newProgress);

                conn.Open();
                return (int)cmd.ExecuteNonQuery();
            }
        }
    }
}
