using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

using Business_Logic_Layer;

namespace UI_Layer
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        private readonly AkashicBLL _akashicBLL = new AkashicBLL();
        public readonly int userID = 1; // need to replace with actual user ID from session or authentication context


        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                List<AkashicBLL.SimpleTask> taskNames = _akashicBLL.GetNames();

                int count = 10;

                if (taskNames.Count < 10) { count = taskNames.Count; }

                var items = Enumerable.Range(1,count).Select(i => new { Name = $"Task {i}: {taskNames[i - 1].Name}", TaskID = taskNames[i - 1].TaskID }).ToList();

                questList.DataSource = items;
                questList.DataBind();
            }
        }

        protected void QuestList_ItemCommand(object sender, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "SelectQuest")
            {
                LinkButton clickedLink = (LinkButton)e.CommandSource;
                string name = clickedLink.Text;
                int id = Convert.ToInt32(clickedLink.CommandArgument);
                
                var data = _akashicBLL.GetRec(id, userID);
                
                // Alter the HTML element's content and styling
                QuestTitle.Text = $@"{data.Name}";
                Description.Text = $@"{data.Description}";
                Duration.Text = $@"{data.Duration}";
                Short.Text = $@"{data.BreakShort}";
                Long.Text = $@"{data.BreakLong}";
                Type.Text = $@"{data.RewardID}";
                Reward.Text = $@"{data.RewardAmt}";

                UpDetails.Update(); // Update the UpdatePanel to reflect changes
            }
        }

        //protected void QuestLinkButton_Click(object sender, EventArgs e)
        //{
        //    // Get the task ID from the CommandArgument of the clicked LinkButton
        //    LinkButton clickedButton = (LinkButton)sender;
        //    int taskId = Convert.ToInt32(clickedButton.CommandArgument);
        //    // Now you can use the taskId to fetch and display the task details on the right page
        //    // For example, you might want to call a method in your BLL to get the task details
        //    AkashicBLL bll = new AkashicBLL();
        //    // Assuming you have a method like GetTaskDetails(int taskId) in your BLL
        //    // var taskDetails = bll.GetTaskDetails(taskId);
        //    // Then you can update the right page with the task details
        //    // For example:
        //    // RightPageTitleLabel.Text = taskDetails.Name;
        //    // RightPageDescriptionLabel.Text = taskDetails.Description;
        //}

        protected void NewQuest_Click(object sender, EventArgs e)
        {
            if (editTitle.Visible) { Switch_Click(sender, e); } // Switch to view mode if currently in edit mode

            int userID = 1; // Replace with actual user ID from session or authentication context
            
            _akashicBLL.InsertTask(QuestTitle.Text, Description.Text, Convert.ToInt32(Duration.Text), Convert.ToInt32(Short.Text), Convert.ToInt32(Long.Text), Convert.ToInt32(Reward.Text), Convert.ToInt32(Type.Text), userID);

            // Refresh the quest list to include the new task
            Page_Load(sender, e); // Rebind the quest list to include the new task
        }

        protected void Switch_Click(object sender, EventArgs e)
        {
            if (QuestTitle.Visible)
            {
                editTitle.Text=QuestTitle.Text;
                editDescription.Text=Description.Text;
                editDuration.Text=Duration.Text;
                editShort.Text = Short.Text;
                editLong.Text = Long.Text;
                editReward.Text = Reward.Text;
                editType.Text = Type.Text;

                // Switch to edit mode
                QuestTitle.Visible = false;
                Description.Visible = false;
                Duration.Visible = false;
                Short.Visible = false;
                Long.Visible = false;
                Reward.Visible = false;
                Type.Visible = false;
                editTitle.Visible = true;
                editDescription.Visible = true;
                editDuration.Visible = true;
                editShort.Visible = true;
                editLong.Visible = true;
                editReward.Visible = true;
                editType.Visible = true;

                // Change text for edit button to view
                view.Text = "View Quests";
            }
            else
            {
                // Save changes from edit mode to view mode
                QuestTitle.Text = editTitle.Text;
                Description.Text = editDescription.Text;
                Duration.Text = editDuration.Text;
                Short.Text = editShort.Text;
                Long.Text = editLong.Text;
                Reward.Text = editReward.Text;
                Type.Text = editType.Text;

                // Switch to view mode
                QuestTitle.Visible = true;
                Description.Visible = true;
                Duration.Visible = true;
                Short.Visible = true;
                Long.Visible = true;
                Reward.Visible = true;
                Type.Visible = true;
                editTitle.Visible = false;
                editDescription.Visible = false;
                editDuration.Visible = false;
                editShort.Visible = false;
                editLong.Visible = false;
                editReward.Visible = false;
                editType.Visible = false;

                // Change text for view button to edit
                view.Text = "Edit Quests";
            }
        }

        protected void Update_Click(object sender, EventArgs e)
        {
            if(QuestTitle.Visible)
            {
                editTitle.Text = QuestTitle.Text;
                editDescription.Text = Description.Text;
                editDuration.Text = Duration.Text;
                editShort.Text = Short.Text;
                editLong.Text = Long.Text;
                editReward.Text = Reward.Text;
            }

            TaskView data = new TaskView
            {
                Name = "New Task Name",
                Description = "New Task Description",
                Duration = 30,
                BreakShort = 5,
                BreakLong = 15,
                Progress = 0,
                RewardID = 1,
                RewardAmt = 100
            };
        }
    }
}