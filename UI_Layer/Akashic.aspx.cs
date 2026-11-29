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
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                List<string> taskNames = _akashicBLL.GetNames();

                // Populate the list with 10 scrollable items on initial load
                for (int i = 1; i <= 10; i++)
                {
                    questList.Items.Add(new ListItem($"{taskNames[i - 1]}", $"Full description and status for Project #{i}."));
                }
            }
        }

        protected void questList_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Grab the clicked item's text and hidden value
            string title = questList.SelectedItem.Text;
            string description = questList.SelectedItem.Value;

            // Alter the HTML element's content and styling
            QuestDetails.InnerHtml = $"<h3 style='margin-top:0;'>{title}</h3><p>{description}</p>";
            QuestDetails.Style["background-color"] = "#eef6ff";
            QuestDetails.Style["border-color"] = "#0066cc";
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