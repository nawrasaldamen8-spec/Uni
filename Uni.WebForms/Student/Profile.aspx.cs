using System;
using System.Collections.Generic;
using System.Linq;

namespace Uni.WebForms.Student
{
    public partial class ProfilePage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                LoadProfile();
        }

        private void LoadProfile()
        {
            var result = ApiClient.Get<StudentProfileDto>("/users/student/profile");
            if (!result.Success)
            {
                lblError.Text = Server.HtmlEncode(result.Error);
                lblError.Visible = true;
                return;
            }

            var p = result.Data.Profile;
            litName.Text = Server.HtmlEncode(p.Name);
            litInitial.Text = string.IsNullOrEmpty(p.Name) ? "S" : Server.HtmlEncode(p.Name.Substring(0, 1).ToUpper());
            litUserNumber.Text = Server.HtmlEncode(p.UserNumber);
            litDepartment.Text = Server.HtmlEncode(p.DepartmentName);

            var rows = result.Data.Enrollments ?? new List<StudentEnrollmentRowDto>();
            gvEnrollments.DataSource = rows;
            gvEnrollments.DataBind();

            var enrolled = rows.Count(r => r.State == (int)EnrollmentState.Enrolled);
            var completed = rows.Count(r => r.State == (int)EnrollmentState.Completed);
            var dropped = rows.Count(r => r.State == (int)EnrollmentState.Dropped);
            var graded = rows.Where(r => r.State != (int)EnrollmentState.Dropped && r.Grade.HasValue).ToList();

            litEnrolled.Text = $"{enrolled} Course{(enrolled == 1 ? "" : "s")}";
            litCompleted.Text = $"{completed} Course{(completed == 1 ? "" : "s")}";
            litDropped.Text = $"{dropped} Course{(dropped == 1 ? "" : "s")}";
            litAvg.Text = graded.Count > 0 ? $"{graded.Average(r => r.Grade.Value):0.00}%" : "—";
        }
    }
}
