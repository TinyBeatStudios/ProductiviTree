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
        public int TaskID { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int TimeReq { get; set; }
        public int Progress { get; set; }
        public int RewardID { get; set; }
        public int RewardAmt { get; set; }
    }


    public class AkashicBLL
    {
        private readonly AkashicDAL _akashicDAL = new AkashicDAL();


        public List<string> GetNames()
        {
            List<string> taskNames = new List<string>();
            foreach (var task in _akashicDAL.GetTasks())
            {
                taskNames.Add(task.Name);
            }

            return taskNames; // Return the list of task names
        }

        public List<TaskData> GetRec(int userId)
        {
            var records = new List<TaskData>();

            return records = _akashicDAL.GetAllTasks();
        }

        public bool InsertRecord(string userId, int TaskID, string Name, string Description, int TimeReq, int Progress, int RewardID)
        {
            bool check = false;

            return check;
        }

        public bool UpdateRecord(string userId, string recordData)
        {
            bool check = false;

            return check;
        }
    }
}