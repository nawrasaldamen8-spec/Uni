using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;

namespace Uni.WebForms.Admin
{
    public partial class CoursesPage : System.Web.UI.Page
    {
        private string ExpandedCourseId
        {
            get => ViewState["ExpandedCourseId"] as string;
            set => ViewState["ExpandedCourseId"] = value;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["tab"] == "courses") SetTab("courses");
                LoadAll();
            }
        }

        private void LoadAll()
        {
            var courses = ApiClient.Get<List<CourseWithSectionsDto>>("/courses").Data ?? new List<CourseWithSectionsDto>();
            var depts = ApiClient.Get<List<DepartmentDto>>("/departments").Data ?? new List<DepartmentDto>();
            var insts = ApiClient.Get<List<InstructorLookupDto>>("/users/instructors").Data ?? new List<InstructorLookupDto>();

            if (!courses.Any(c => c.CourseId.ToString() == ExpandedCourseId))
                ExpandedCourseId = courses.FirstOrDefault()?.CourseId.ToString();

            rptCourses.DataSource = courses;
            rptCourses.DataBind();

            ddlCourse.Items.Clear();
            foreach (var c in courses) ddlCourse.Items.Add(new ListItem(c.CourseName, c.CourseId.ToString()));

            ddlDept.Items.Clear();
            foreach (var d in depts) ddlDept.Items.Add(new ListItem(d.Name, d.Id.ToString()));

            ddlInstructor.Items.Clear();
            foreach (var i in insts) ddlInstructor.Items.Add(new ListItem(i.Name, i.Id.ToString()));
        }

        protected bool IsExpanded(object courseId) => string.Equals(courseId?.ToString(), ExpandedCourseId, StringComparison.OrdinalIgnoreCase);

        private void SetTab(string tab)
        {
            var isSections = tab == "sections";
            pnlNewSection.Visible = isSections;
            pnlNewCourse.Visible = !isSections;
            btnTabSections.CssClass = isSections ? "tab-btn active" : "tab-btn";
            btnTabCourses.CssClass = !isSections ? "tab-btn active" : "tab-btn";
        }

        protected void btnTabSections_Click(object sender, EventArgs e) => SetTab("sections");
        protected void btnTabCourses_Click(object sender, EventArgs e) => SetTab("courses");
        protected void btnToggleTab_Click(object sender, EventArgs e) => SetTab(pnlNewSection.Visible ? "courses" : "sections");

        protected void rptCourses_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType != ListItemType.Item && e.Item.ItemType != ListItemType.AlternatingItem) return;
            var course = (CourseWithSectionsDto)e.Item.DataItem;
            var nested = (Repeater)e.Item.FindControl("rptSections");
            if (nested != null)
            {
                nested.DataSource = course.Sections ?? new List<SectionItemDto>();
                nested.DataBind();
            }
        }

        protected void rptCourses_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName != "Toggle") return;
            var id = e.CommandArgument.ToString();
            ExpandedCourseId = ExpandedCourseId == id ? null : id;
            LoadAll();
        }

        protected void rptSections_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName != "DeleteSec") return;
            var res = ApiClient.Delete($"/sections/{e.CommandArgument}");
            ShowResult(res.Success, res.Error, "Section deleted.");
            LoadAll();
        }

        protected void btnCreateSection_Click(object sender, EventArgs e)
        {
            var res = ApiClient.Post<object>("/sections", new
            {
                startTime = UiFormat.ToApiTime(txtFrom.Text),
                endTime = UiFormat.ToApiTime(txtTo.Text),
                days = int.Parse(ddlDays.SelectedValue),
                courseId = Guid.Parse(ddlCourse.SelectedValue),
                instructorId = Guid.Parse(ddlInstructor.SelectedValue)
            });
            ShowResult(res.Success, res.Error, "Section created.");
            LoadAll();
        }

        protected void btnCreateCourse_Click(object sender, EventArgs e)
        {
            var res = ApiClient.Post<object>("/courses", new
            {
                name = txtCourseName.Text.Trim(),
                departmentId = Guid.Parse(ddlDept.SelectedValue)
            });
            if (res.Success) txtCourseName.Text = "";
            ShowResult(res.Success, res.Error, "Course created.");
            LoadAll();
        }

        protected void btnCreateDept_Click(object sender, EventArgs e)
        {
            var res = ApiClient.Post<object>("/departments", new { name = txtDeptName.Text.Trim() });
            if (res.Success) txtDeptName.Text = "";
            ShowResult(res.Success, res.Error, "Department added.");
            LoadAll();
        }

        private void ShowResult(bool ok, string err, string success)
        {
            lblError.Visible = !ok;
            lblSuccess.Visible = ok;
            lblError.Text = ok ? "" : Server.HtmlEncode(err);
            lblSuccess.Text = ok ? success : "";
        }
    }
}
