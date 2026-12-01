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
        public int taskCount = 0;

        protected void Page_Load(object sender, EventArgs e)
        {
            message.Text = ""; // Clear any previous messages

            if (!IsPostBack)
            {
                List<AkashicBLL.SimpleTask> taskNames = _akashicBLL.GetNames();

                int tempCount = 10;

                if (taskNames.Count < 10) { tempCount = taskNames.Count; }

                var items = Enumerable.Range(1,tempCount).Select(i => new { Name = $"Task {i}: {taskNames[i - 1].Name}", taskID = taskNames[i - 1].TaskID }).ToList();

                questList.DataSource = items;
                questList.DataBind();

                taskCount = tempCount;
            }
            

            userID = Convert.ToInt32(Session["UserId"]);
        }

        protected void QuestList_ItemCommand(object sender, RepeaterCommandEventArgs e) // For Task List: uses a repeater with command function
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
                RewardAmount.Text = Convert.ToString(Convert.ToInt16(Duration.Text) / 25);
                QuestID.Text = Convert.ToString(id); // Store the TaskID for later use

                UpDetails.Update(); // Update the UpdatePanel to reflect changes
            }
        }

        protected void NewQuest_Click(object sender, EventArgs e) // For Create Quest
        {
            message.Text = ""; // Clear any previous messages

            if (!editTitle.Visible) { Switch_Click(sender, e); } // Switch to view mode if currently in edit mode

            editTitle.Text = null;
            editDescription.Text = null;
            editDuration.Text = "0";
            editShort.Text = "0";
            editLong.Text = "0";
            editReward.Text = "0";
            QuestID.Text = Convert.ToString(taskCount + 1);
        }

        protected void Switch_Click(object sender, EventArgs e) // For Edit/View Quest
        {
            message.Text = ""; // Clear any previous messages
            message.Visible = false;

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
                Reward.Text = "Coins"; // for temp, only accepts Coins as type of currency. Will add more types later on to RewardID in the future.
                // Reward.Text = editReward.Text;

                if (string.IsNullOrEmpty(Duration.Text) || !int.TryParse(Duration.Text, out _)) // Check if Duration is empty or not a valid integer
                {
                    message.Text = "Please enter a valid duration";
                    message.Visible = true;
                }else { RewardAmount.Text = Convert.ToString(Convert.ToInt16(Duration.Text)/25); }
                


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

            if (!editTitle.Visible) { Switch_Click(sender, e); } // Switch to edit mode if currently in view mode

            if (editTitle.Text == null || editTitle.Text.Trim() == "")
               {
                message.Text = message.Text + "Please enter a quest name";
                return; // Do not save if the title is empty
            } else if (editDuration.Text == null || editDuration.Text.Trim() == "")
            {
                message.Text = message.Text + "Please enter a duration";
                return; // Do not save if the duration is empty
            }

            int check = _akashicBLL.EditTask(
                TaskID: Convert.ToInt32(QuestID.Text),
                Name: editTitle.Text,
                Description: editDescription.Text,
                Duration: int.Parse(editDuration.Text),
                BreakShort: int.Parse(editShort.Text),
                BreakLong: int.Parse(editLong.Text),
                Progress: 0, // Assuming progress is reset on save
                RewardID: 1, // Assuming a default RewardID for now
                userID: userID
                );

            if (check == 1) { message.Text = "Something happened in the database"; message.Visible = true; }
            if (check == -1) { message.Text = "Invalid input values. Duration must be greater than 0, and other values must be non-negative."; message.Visible = true; }

            // Refresh the quest list to reflect the deletion
            Page_Load(sender, e); // Rebind the quest list to reflect the deletion
        }

        protected void Delete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(QuestID.Text)) { message.Text = "Please select a quest to delete."; return; }
             
            int check = _akashicBLL.DeleteTask(Convert.ToInt32(QuestID.Text), userID);
            if (check == 0)
            {
                // Refresh the quest list to reflect the deletion
                Page_Load(sender, e); // Rebind the quest list to reflect the deletion
            }
            else if (check == -1)
            {
                message.Text = "Failed to delete the quest. Please try again.";
                message.Visible = true;
            }
            else if (check == -2)
            {
                message.Text = "Multiple records found for the selected quest. Please contact support.";
                message.Visible = true;
            }
        }
    }
}