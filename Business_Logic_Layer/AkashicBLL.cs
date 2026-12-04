using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Data_Access_Layer;

namespace Business_Logic_Layer
{
    public class TaskView
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public int Duration { get; set; }
        public int BreakShort { get; set; }
        public int BreakLong { get; set; }
        public int Progress { get; set; }
        public int RewardID { get; set; }
        public int RewardAmt { get; set; }
    }


    public class AkashicBLL
    {
        private readonly AkashicDAL _akashicDAL = new AkashicDAL();

        public class SimpleTask
        {
            public int TaskID { get; set; }
            public string Name { get; set; }
        }

        public List<SimpleTask> GetNames(int userID)
        {
            List<SimpleTask> taskNames = new List<SimpleTask>();
            foreach (var task in _akashicDAL.GetAllTasks(userID))
            {
                taskNames.Add(new SimpleTask { TaskID = task.TaskID, Name = task.Name });
            }

            return taskNames; // Return the list of task names
        }

        public TaskView GetRec(int taskID, int userID)
        {
            TaskData data = _akashicDAL.GetSpecific(taskID, userID);
            var record = new TaskView
                {
                    Name = data.Name,
                    Description = data.Description,
                    Duration = data.Duration,
                    BreakShort = data.BreakShort,
                    BreakLong = data.BreakLong,
                    Progress = data.Progress,
                    RewardID = data.RewardID,
                    RewardAmt = data.RewardAmt
                };

            return record; // Return the task data record
        }

        public bool InsertTask(string Name, string Description, string Dur, string BS, string BL, string RID, int userID)
        {
            if (string.IsNullOrWhiteSpace(Name))
            {
                throw new ArgumentException("Quest name is required.");
            }

            if (!int.TryParse(Dur, out int Duration) || Duration <= 0)
            {
                throw new ArgumentException("Duration must be a positive integer.");
            }
            if (!int.TryParse(BS, out int BreakShort) || BreakShort < 0)
            {
                throw new ArgumentException("Short break duration must be a non-negative integer.");
            }
            if (!int.TryParse(BL, out int BreakLong) || BreakLong < 0)
            {
                throw new ArgumentException("Long break duration must be a non-negative integer.");
            }
            if (!int.TryParse(RID, out int RewardID) || RewardID < 0)
            {
                throw new ArgumentException("Reward ID must be a non-negative integer.");
            }

            int Progress = 0;
            int RewardAmt = Duration / 25;
            int TaskID = _akashicDAL.GetNextTaskID(userID);

            var task = new TaskData
            {
                TaskID = TaskID,
                Name = Name.Trim(),
                Description = Description ?? string.Empty,
                Duration = Duration,
                BreakShort = BreakShort,
                BreakLong = BreakLong,
                Progress = Progress,
                RewardID = RewardID,
                RewardAmt = RewardAmt
            };

            if (1 == _akashicDAL.InsertRecord(task, userID)) { return true; }
            else { throw new ArgumentException("Something wrong occurred while inserting the task."); }
        }

        public int EditTask(int TaskID, string Name, string Description, int Duration, int BreakShort, int BreakLong, int Progress, int RewardID, int userID)
        {
            if (TaskID <= 0 || string.IsNullOrWhiteSpace(Name) || Duration <= 0 || BreakShort < 0 || BreakLong < 0 || Progress < 0 || Progress > 100 || RewardID < 0) { return -1; }// Invalid input values


            int RewardAmt = Duration; // Calculate RewardAmt based on Duration (1 reward for every 25 minutes)
            var task = new TaskData
            {
                TaskID = TaskID,
                Name = Name.Trim(),
                Description = Description ?? string.Empty,
                Duration = Duration,
                BreakShort = BreakShort,
                BreakLong = BreakLong,
                Progress = Progress,
                RewardID = RewardID,
                RewardAmt = RewardAmt
            };
            if (1 == _akashicDAL.EditRecord(task, Progress, userID)) { return 0; }
            return 1;
        }

        public int DeleteTask(int TaskID, int userID)
        {
            int check = _akashicDAL.DeleteRecord(TaskID, userID);

            if (check == 1) { return 0; }
            if (check == 0) { return -1; } // No record found to delete
            if (check == -2) { return -2; } // More than one record found, something went wrong
            return 1;
        }

        public bool AutoUpdateTask(int TaskID, int Progress, int userID)
        {
            if (TaskID <= 0 || userID <= 0) { return false; }
            if (Progress > 100) { return false; } //something went wrong, progress should not exceed 100%
            if (Progress < 0) { return false; } //something went wrong, progress should not be negative

            if (1 == _akashicDAL.AutoUpdateRecord(TaskID, Progress, userID)) { return true; }
            return false;
        }
    }
}