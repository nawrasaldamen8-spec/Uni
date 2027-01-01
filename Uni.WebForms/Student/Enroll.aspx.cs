using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;

namespace Uni.WebForms.Student
{
    public partial class EnrollPage : System.Web.UI.Page
    {
        private HashSet<string> _enrolledIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        private string ExpandedCourseId
        {
            get => ViewState["ExpandedCourseId"] as string;
            set => ViewState["ExpandedCourseId"] = value;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadDepartments();
                LoadData();
            }
        }

        private void LoadDepartments()
        {
            var res = ApiClient.Get<List<DepartmentDto>>("/departments");
            ddlDepartment.Items.Clear();
            ddlDepartment.Items.Add(new ListItem("All Departments", ""));
            if (res.Success && res.Data != null)
            {
                foreach (var d in res.Data)
                    ddlDepartment.Items.Add(new ListItem(d.Name, d.Id.ToString()));
            }
        }

        private void LoadData()
        {
            lblError.Visible = false;
            var profileRes = ApiClient.Get<StudentProfileDto>("/users/student/profile");
            _enrolledIds = new HashSet<string>(
                (profileRes.Data?.Enrollments ?? new List<StudentEnrollmentRowDto>()).Select(e => e.SectionId.ToString()),
                StringComparer.OrdinalIgnoreCase);

            var query = new List<string>();
            if (!string.IsNullOrWhiteSpace(txtSearch.Text))
                query.Add("search=" + HttpUtility.UrlEncode(txtSearch.Text.Trim()));
            if (!string.IsNullOrEmpty(ddlDepartment.SelectedValue))
                query.Add("departmentId=" + HttpUtility.UrlEncode(ddlDepartment.SelectedValue));

            var path = "/courses" + (query.Count > 0 ? "?" + string.Join("&", query) : "");
            var res = ApiClient.Get<List<CourseWithSectionsDto>>(path);
            if (!res.Success)
            {
                lblError.Text = Server.HtmlEncode(res.Error);
                lblError.Visible = true;
                return;
            }

            var courses = res.Data ?? new List<CourseWithSectionsDto>();
            if (!courses.Any(c => c.CourseId.ToString() == ExpandedCourseId))
                ExpandedCourseId = courses.FirstOrDefault()?.CourseId.ToString();

            litCount.Text = $"{courses.Count} course{(courses.Count == 1 ? "" : "s")} found";
            rptCourses.DataSource = courses;
            rptCourses.DataBind();
        }

        protected bool IsExpanded(object courseId) => string.Equals(courseId?.ToString(), ExpandedCourseId, StringComparison.OrdinalIgnoreCase);
        protected bool IsEnrolled(object sectionId) => _enrolledIds.Contains(sectionId?.ToString() ?? "");

        protected void btnFilter_Click(object sender, EventArgs e)
        {
            lblSuccess.Visible = false;
            LoadData();
        }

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
            if (e.CommandName == "Toggle")
            {
                var id = e.CommandArgument.ToString();
                ExpandedCourseId = ExpandedCourseId == id ? null : id;
                LoadData();
            }
        }

        protected void rptSections_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName != "Enroll") return;
            lblError.Visible = false;
            lblSuccess.Visible = false;

            var res = ApiClient.Post<object>("/enrollments", new { sectionId = Guid.Parse(e.CommandArgument.ToString()) });
            if (!res.Success)
            {
                lblError.Text = Server.HtmlEncode(res.Error);
                lblError.Visible = true;
            }
            else
            {
                lblSuccess.Text = "Enrolled successfully.";
                lblSuccess.Visible = true;
            }
            LoadData();
        }
    }
}
