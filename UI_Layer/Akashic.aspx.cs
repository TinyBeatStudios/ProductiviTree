using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

using Business_Logic_Layer;
using Microsoft.Ajax.Utilities;

namespace UI_Layer
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        private readonly AkashicBLL _akashicBLL = new AkashicBLL();
        public int userID = 1; // need to replace with actual user ID from session or authentication context

        protected void Page_Load(object sender, EventArgs e)
        {
            message.Text = ""; // Clear any previous messages

            if (!IsPostBack)
            {
                List<AkashicBLL.SimpleTask> taskNames = _akashicBLL.GetNames();

                int count = 10;

                if (taskNames.Count < 10) { count = taskNames.Count; }

                var items = Enumerable.Range(1,count).Select(i => new { Name = $"Task {i}: {taskNames[i - 1].Name}", TaskID = taskNames[i - 1].TaskID }).ToList();

                questList.DataSource = items;
                questList.DataBind();
            }
            
            userID = Convert.ToInt32(Session["UserId"]);
        }

        protected void QuestList_ItemCommand(object sender, RepeaterCommandEventArgs e)
        {
            message.Text = ""; // Clear any previous messages

            if (e.CommandName == "SelectQuest")
            {
                LinkButton clickedLink = (LinkButton)e.CommandSource;
                int id = Convert.ToInt32(clickedLink.CommandArgument);

                var data = _akashicBLL.GetRec(id, userID);
                
                // Alter the HTML element's content and styling
                QuestTitle.Text = $@"{data.Name}";
                Description.Text = $@"{data.Description}";
                Duration.Text = $@"{data.Duration}";
                Short.Text = $@"{data.BreakShort}";
                Long.Text = $@"{data.BreakLong}";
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
            message.Text = ""; // Clear any previous messages

            if (!editTitle.Visible) { Switch_Click(sender, e); } // Switch to view mode if currently in edit mode

            editTitle.Text = null;
            editDescription.Text = null;
            editDuration.Text = "0";
            editShort.Text = "0";
            editLong.Text = "0";
            editReward.Text = "0";


            // Refresh the quest list to include the new task
            Page_Load(sender, e); // Rebind the quest list to include the new task
        }

        protected void Switch_Click(object sender, EventArgs e)
        {
            message.Text = ""; // Clear any previous messages

            if (QuestTitle.Visible)
            {
                editTitle.Text=QuestTitle.Text;
                editDescription.Text=Description.Text;
                editDuration.Text=Duration.Text;
                editShort.Text = Short.Text;
                editLong.Text = Long.Text;
                editReward.Text = Reward.Text;

                // Switch to edit mode
                QuestTitle.Visible = false;
                Description.Visible = false;
                Duration.Visible = false;
                Short.Visible = false;
                Long.Visible = false;
                Reward.Visible = false;
                editTitle.Visible = true;
                editDescription.Visible = true;
                editDuration.Visible = true;
                editShort.Visible = true;
                editLong.Visible = true;
                editReward.Visible = true;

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

                // Switch to view mode
                QuestTitle.Visible = true;
                Description.Visible = true;
                Duration.Visible = true;
                Short.Visible = true;
                Long.Visible = true;
                Reward.Visible = true;
                editTitle.Visible = false;
                editDescription.Visible = false;
                editDuration.Visible = false;
                editShort.Visible = false;
                editLong.Visible = false;
                editReward.Visible = false;

                // Change text for view button to edit
                view.Text = "Edit Quests";
            }
        }

        protected void Save_Click(object sender, EventArgs e)
        {
            message.Text = ""; // Clear any previous messages

            if (editTitle.Visible)
            {
                if (editTitle.Text == null || editTitle.Text.Trim() == "")
                {
                    message.Text = message.Text + "Please enter a quest name";
                    message.Visible = true;

                    return; // Do not save if the title is empty
                } else if (editReward.Text == null || editReward.Text.Trim() == "")
                {
                    message.Text = message.Text + "Please enter a reward amount";
                    message.Visible = true;
                    return; // Do not save if the reward is empty
                }
            }

            int check = _akashicBLL.EditTask(
                TaskID: Convert.ToInt32(QuestTitle.Attributes["data-taskid"] ?? "0"), // Assuming you store TaskID in a data attribute
                Name: editTitle.Text,
                Description: editDescription.Text,
                Duration: int.Parse(editDuration.Text),
                BreakShort: int.Parse(editShort.Text),
                BreakLong: int.Parse(editLong.Text),
                Progress: 0, // Assuming progress is reset on save
                RewardID: 1, // Assuming a default RewardID for now
                userID: userID
                );


            TaskView data = new TaskView
            {
                Name = QuestTitle.Text,
                Description = editDescription.Text,
                Duration = int.Parse(editDuration.Text),
                BreakShort = int.Parse(editShort.Text),
                BreakLong = int.Parse(editLong.Text),
                Progress = 0,
                RewardID = 1,
                RewardAmt = 100
            };
            
            if(editTitle.Visible) { Switch_Click(sender, e); }
        }
    }
}