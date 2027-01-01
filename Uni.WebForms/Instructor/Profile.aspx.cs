using System;
using System.Collections.Generic;

namespace Uni.WebForms.Instructor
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
            var res = ApiClient.Get<InstructorProfileDto>("/users/instructor/profile");
            if (!res.Success)
            {
                lblError.Text = Server.HtmlEncode(res.Error);
                lblError.Visible = true;
                return;
            }

            var p = res.Data.Profile;
            litName.Text = Server.HtmlEncode(p.Name);
            litInitial.Text = string.IsNullOrEmpty(p.Name) ? "I" : Server.HtmlEncode(p.Name.Substring(0, 1).ToUpper());
            litUserNumber.Text = Server.HtmlEncode(p.UserNumber);
            litDepartment.Text = Server.HtmlEncode(p.DepartmentName);

            gvSections.DataSource = res.Data.Sections ?? new List<InstructorSectionRowDto>();
            gvSections.DataBind();
        }
    }
}
