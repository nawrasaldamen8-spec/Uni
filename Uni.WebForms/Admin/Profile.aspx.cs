using System;
using System.Collections.Generic;
using System.Linq;

namespace Uni.WebForms.Admin
{
    public partial class ProfilePage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                LoadOverview();
        }

        private void LoadOverview()
        {
            var prof = ApiClient.Get<UserProfileHeaderDto>("/users/admin/profile");
            if (prof.Success && prof.Data != null)
            {
                litName.Text = Server.HtmlEncode(prof.Data.Name);
                litInitial.Text = string.IsNullOrEmpty(prof.Data.Name) ? "A" : Server.HtmlEncode(prof.Data.Name.Substring(0, 1).ToUpper());
                litUserNumber.Text = Server.HtmlEncode(prof.Data.UserNumber);
                litDepartment.Text = Server.HtmlEncode(prof.Data.DepartmentName);
            }

            var depts = ApiClient.Get<List<DepartmentDto>>("/departments").Data ?? new List<DepartmentDto>();
            var users = ApiClient.Get<List<UserListItemDto>>("/users").Data ?? new List<UserListItemDto>();
            var courses = ApiClient.Get<List<CourseWithSectionsDto>>("/courses").Data ?? new List<CourseWithSectionsDto>();

            litUsers.Text = users.Count.ToString();
            litCourses.Text = courses.Count.ToString();
            litSections.Text = courses.Sum(c => (c.Sections ?? new List<SectionItemDto>()).Count).ToString();
            litDepts.Text = depts.Count.ToString();

            rptDepts.DataSource = depts;
            rptDepts.DataBind();
        }

        protected void btnUpdatePwd_Click(object sender, EventArgs e)
        {
            lblError.Visible = false;
            lblSuccess.Visible = false;

            if (txtNewPwd.Text.Length < 6 || txtNewPwd.Text.Length > 12 || txtNewPwd.Text != txtConfirmPwd.Text)
            {
                lblError.Text = "Passwords must match and be 6–12 characters.";
                lblError.Visible = true;
                return;
            }

            var res = ApiClient.Put("/auth/password", new { newPassword = txtNewPwd.Text });
            if (!res.Success)
            {
                lblError.Text = Server.HtmlEncode(res.Error);
                lblError.Visible = true;
                return;
            }

            txtNewPwd.Text = "";
            txtConfirmPwd.Text = "";
            lblSuccess.Text = "Password updated.";
            lblSuccess.Visible = true;
        }
    }
}
