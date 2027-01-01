using System;
using System.Collections.Generic;
using System.Web.UI.WebControls;

namespace Uni.WebForms
{
    public partial class RegisterPage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                LoadDepartments();
        }

        private void LoadDepartments()
        {
            var result = ApiClient.Get<List<DepartmentDto>>("/departments");
            if (!result.Success)
            {
                ShowError(result.Error);
                return;
            }

            ddlDepartment.Items.Clear();
            foreach (var d in result.Data ?? new List<DepartmentDto>())
                ddlDepartment.Items.Add(new ListItem(d.Name, d.Id.ToString()));
        }

        protected void btnRoleStudent_Click(object sender, EventArgs e) => SetRole(1);
        protected void btnRoleInstructor_Click(object sender, EventArgs e) => SetRole(2);

        private void SetRole(int role)
        {
            hfRole.Value = role.ToString();
            btnRoleStudent.CssClass = role == 1 ? "tab-btn active" : "tab-btn";
            btnRoleInstructor.CssClass = role == 2 ? "tab-btn active" : "tab-btn";
        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            lblError.Visible = false;
            var name = txtName.Text.Trim();
            var password = txtPassword.Text;

            if (string.IsNullOrEmpty(name) || password.Length < 6 || password.Length > 12)
            {
                ShowError("Enter a valid name and password (6–12 characters).");
                return;
            }

            Guid departmentId;
            if (!Guid.TryParse(ddlDepartment.SelectedValue, out departmentId))
            {
                ShowError("Select a department.");
                return;
            }

            var result = ApiClient.Post<RegisterUserResponseDto>("/auth/register", new
            {
                name,
                role = int.Parse(hfRole.Value),
                departmentId,
                password
            });

            if (!result.Success)
            {
                ShowError(result.Error);
                return;
            }

            litUserNumber.Text = Server.HtmlEncode(result.Data.UserNumber);
            pnlForm.Visible = false;
            pnlSuccess.Visible = true;
        }

        private void ShowError(string message)
        {
            lblError.Text = Server.HtmlEncode(message);
            lblError.Visible = true;
        }
    }
}
