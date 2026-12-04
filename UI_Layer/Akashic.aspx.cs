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
        public int userID = 1;
        public int taskCount = 0;

        private bool IsCreatingNewQuest
        {
            get { return ViewState["IsCreatingNewQuest"] as bool? ?? false; }
            set { ViewState["IsCreatingNewQuest"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            message.Text = "";

            if (Session["UserId"] == null || !int.TryParse(Session["UserId"].ToString(), out userID))
            {
                message.Text = "Please log in before managing quests.";
                message.Visible = true;
                return;
            }

            BindTaskList();
        }

        private void BindTaskList()
        {
            List<AkashicBLL.SimpleTask> taskNames = _akashicBLL.GetNames(userID);
            var items = taskNames.Select(task => new
            {
                Name = $"Task {task.TaskID}: {task.Name}",
                TaskID = task.TaskID
            }).ToList();

            questList.DataSource = items;
            questList.DataBind();
            taskCount = taskNames.Count;
            UpList.Update();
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
                RewardAmount.Text = Convert.ToString(data.Duration / 25);
                QuestID.Text = Convert.ToString(id); // Store the TaskID for later use
                IsCreatingNewQuest = false;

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
            QuestID.Text = "";
            IsCreatingNewQuest = true;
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

                if (!int.TryParse(Duration.Text, out int duration) || duration <= 0)
                {
                    message.Text = "Please enter a valid duration greater than 0";
                    message.Visible = true;
                }
                else
                {
                    RewardAmount.Text = Convert.ToString(duration / 25);
                }
                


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

            if (string.IsNullOrWhiteSpace(editTitle.Text))
            {
                message.Text = "Please enter a quest name";
                message.Visible = true;
                return;
            }

            int taskID = 0;
            if (!IsCreatingNewQuest && (!int.TryParse(QuestID.Text, out taskID) || taskID <= 0))
            {
                message.Text = "Please select or create a quest before saving";
                message.Visible = true;
                return;
            }

            if (!int.TryParse(editDuration.Text, out int duration) || duration <= 0)
            {
                message.Text = "Please enter a valid duration greater than 0";
                message.Visible = true;
                return;
            }

            if (!int.TryParse(editShort.Text, out int breakShort) || breakShort < 0)
            {
                message.Text = "Please enter a valid non-negative short break duration";
                message.Visible = true;
                return;
            }

            if (!int.TryParse(editLong.Text, out int breakLong) || breakLong < 0)
            {
                message.Text = "Please enter a valid non-negative long break duration";
                message.Visible = true;
                return;
            }

            if (IsCreatingNewQuest)
            {
                try
                {
                    bool created = _akashicBLL.InsertTask(
                        editTitle.Text,
                        editDescription.Text,
                        duration.ToString(),
                        breakShort.ToString(),
                        breakLong.ToString(),
                        "1",
                        userID);

                    if (created)
                    {
                        IsCreatingNewQuest = false;
                        message.Text = "Quest created successfully.";
                        message.Visible = true;
                        BindTaskList();
                    }
                }
                catch (ArgumentException ex)
                {
                    message.Text = ex.Message;
                    message.Visible = true;
                }
                return;
            }

            TaskView existing = _akashicBLL.GetRec(taskID, userID);
            int check = _akashicBLL.EditTask(
                TaskID: taskID,
                Name: editTitle.Text,
                Description: editDescription.Text,
                Duration: duration,
                BreakShort: breakShort,
                BreakLong: breakLong,
                Progress: existing.Progress,
                RewardID: 1,
                userID: userID
                );

            if (check == 1) { message.Text = "Something happened in the database"; message.Visible = true; }
            if (check == -1) { message.Text = "Invalid input values. Duration must be greater than 0, and other values must be non-negative."; message.Visible = true; }
            if (check == 0) { message.Text = "Quest updated successfully."; message.Visible = true; }

            BindTaskList();
        }

        protected void Delete_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(QuestID.Text, out int taskID) || taskID <= 0)
            {
                message.Text = "Please select a quest to delete.";
                message.Visible = true;
                return;
            }

            int check = _akashicBLL.DeleteTask(taskID, userID);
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