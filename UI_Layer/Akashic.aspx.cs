using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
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

                var items = Enumerable.Range(1,10).Select(i => new { Name = $"Task {i}", TaskID = i }).ToList();

                questList.DataSource = items;
                questList.DataBind();

                //// Populate the list with scrollable items on initial load
                //for (int i = 0; i < taskNames.Count; i++)
                //{
                //    questList.Items.Add(new ListItem($"{taskNames[i].Name}", $"{taskNames[i].TaskID}"));
                //}
                
                //// Grab the clicked item's text and hidden value
                //string name = questList.SelectedItem.Text;
                //int id = Convert.ToInt32(questList.SelectedItem.Value);
                
                //QuestDetails.InnerHtml = $@"<h1>{data.Name}</h1><p>{data.Description}</p>";
                //QuestDetails.Style["background-color"] = "#eef6ff";
                //QuestDetails.Style["border-color"] = "#0066cc";
            }
        }

        protected void questList_ItemCommand(object sender, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "SelectQuest")
            {
                LinkButton clickedLink = (LinkButton)e.CommandSource;
                string name = clickedLink.Text;
                int id = Convert.ToInt32(clickedLink.CommandArgument);
                
                var data = _akashicBLL.GetRec(id, userID);
                
                // Alter the HTML element's content and styling
                QuestDetails.InnerHtml = $@"<h1>{name}</h1><p>Task ID: {id}</p>";


                UpDetails.Update(); // Update the UpdatePanel to reflect changes
            }
        }

        protected void TaskLinkButton_Click(object sender, EventArgs e)
        {
            // Get the task ID from the CommandArgument of the clicked LinkButton
            LinkButton clickedButton = (LinkButton)sender;
            int taskId = Convert.ToInt32(clickedButton.CommandArgument);
            // Now you can use the taskId to fetch and display the task details on the right page
            // For example, you might want to call a method in your BLL to get the task details
            AkashicBLL bll = new AkashicBLL();
            // Assuming you have a method like GetTaskDetails(int taskId) in your BLL
            // var taskDetails = bll.GetTaskDetails(taskId);
            // Then you can update the right page with the task details
            // For example:
            // RightPageTitleLabel.Text = taskDetails.Name;
            // RightPageDescriptionLabel.Text = taskDetails.Description;
        }
    }
}