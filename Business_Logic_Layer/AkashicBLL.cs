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

        public List<SimpleTask> GetNames()
        {
            List<SimpleTask> taskNames = new List<SimpleTask>();
            foreach (var task in _akashicDAL.GetAllTasks())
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
            int Duration = Convert.ToInt16(Dur);
            int BreakShort = Convert.ToInt16(BS);
            int BreakLong = Convert.ToInt16(BL);
            int RewardID = Convert.ToInt16(RID);
            int Progress = 0; // Default progress for a new task

            if (Duration <= 0 && (BreakShort < 0 || BreakLong < 0) && RewardID < 0 )
            {
                throw new ArgumentException("Invalid input values. Duration must be greater than 0, and other values must be non-negative.");
            }
            
            int RewardAmt = Duration/25; // Calculate RewardAmt based on Duration (1 reward for every 25 minutes)
            
            List<SimpleTask> taskNames = GetNames();
            int TaskID = taskNames.Count + 1; // Assign TaskID based on the count of existing tasks

            var task = new TaskData
            {
                TaskID = TaskID,
                Name = Name,
                Description = Description,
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
            if (Duration <= 0 && (BreakShort < 0 || BreakLong < 0) && RewardID < 0) { return -1; }// Invalid input values


            int RewardAmt = Duration / 25; // Calculate RewardAmt based on Duration (1 reward for every 25 minutes)
            var task = new TaskData
            {
                TaskID = TaskID,
                Name = Name,
                Description = Description,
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
            if (Progress > 100) { return false; } //something went wrong, progress should not exceed 100%
            if(Progress < 0) { return false; } //something went wrong, progress should not be negative

            if (Progress == 100) { return true; } // Task is already complete, no need to update

            if (1 == _akashicDAL.AutoUpdateRecord(TaskID, Progress, userID)) { return true; }
            return false;
        }
    }
}