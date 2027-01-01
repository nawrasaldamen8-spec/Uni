using System;
using System.Collections.Generic;
using System.Web.UI.WebControls;

namespace Uni.WebForms.Instructor
{
    public partial class StudentsPage : System.Web.UI.Page
    {
        private Guid SectionId
        {
            get
            {
                Guid id;
                Guid.TryParse(Request.QueryString["sectionId"], out id);
                return id;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (SectionId == Guid.Empty)
            {
                Response.Redirect("~/Instructor/Profile.aspx", true);
                return;
            }
            if (!IsPostBack)
                LoadStudents();
        }

        private void LoadStudents()
        {
            var res = ApiClient.Get<List<SectionStudentDto>>($"/sections/{SectionId}/students");
            if (!res.Success)
            {
                ShowError(res.Error);
                return;
            }
            rptStudents.DataSource = res.Data ?? new List<SectionStudentDto>();
            rptStudents.DataBind();
        }

        protected void rptStudents_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType != ListItemType.Item && e.Item.ItemType != ListItemType.AlternatingItem) return;
            var student = (SectionStudentDto)e.Item.DataItem;
            var ddl = (DropDownList)e.Item.FindControl("ddlState");
            if (ddl == null) return;

            ddl.SelectedValue = student.State.ToString();
            // Disable domain-forbidden transitions: Completed <-> Dropped.
            if (student.State == 1) ddl.Items.FindByValue("2").Enabled = false;
            if (student.State == 2) ddl.Items.FindByValue("1").Enabled = false;
        }

        protected void rptStudents_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            lblError.Visible = false;
            lblSuccess.Visible = false;
            var studentId = Guid.Parse(e.CommandArgument.ToString());

            if (e.CommandName == "SaveState")
            {
                var ddl = (DropDownList)e.Item.FindControl("ddlState");
                var res = ApiClient.Put($"/enrollments/{SectionId}/students/{studentId}/state", new
                {
                    state = int.Parse(ddl.SelectedValue)
                });
                if (!res.Success) ShowError(res.Error);
                else ShowSuccess("State updated.");
            }
            else if (e.CommandName == "SaveGrade")
            {
                var txt = (TextBox)e.Item.FindControl("txtGrade");
                decimal grade;
                if (!decimal.TryParse(txt.Text, out grade) || grade < 0 || grade > 100)
                {
                    ShowError("Grade must be between 0 and 100.");
                    return;
                }
                var res = ApiClient.Put($"/enrollments/{SectionId}/students/{studentId}/grade", new { grade });
                if (!res.Success) ShowError(res.Error);
                else ShowSuccess("Grade saved.");
            }

            LoadStudents();
        }

        private void ShowError(string msg) { lblError.Text = Server.HtmlEncode(msg); lblError.Visible = true; }
        private void ShowSuccess(string msg) { lblSuccess.Text = Server.HtmlEncode(msg); lblSuccess.Visible = true; }
    }
}
