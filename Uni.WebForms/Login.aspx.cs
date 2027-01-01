using System;

namespace Uni.WebForms
{
    public partial class LoginPage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack && ApiClient.CurrentUser != null)
                RedirectByRole(ApiClient.CurrentUser.Role);
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            var userNumber = txtUserNumber.Text.Trim();
            var password = txtPassword.Text;

            if (string.IsNullOrEmpty(userNumber) || string.IsNullOrEmpty(password))
            {
                ShowError("User Number and password are required.");
                return;
            }

            var result = ApiClient.Post<LoginResponseDto>("/auth/login", new
            {
                userNumber,
                password
            });

            if (!result.Success)
            {
                ShowError(result.Error);
                return;
            }

            var role = UiFormat.RoleName(result.Data.Role);
            ApiClient.CurrentUser = new AuthUser
            {
                UserId = result.Data.UserId,
                UserNumber = result.Data.UserNumber,
                Name = result.Data.Name,
                Role = role
            };

            RedirectByRole(role);
        }

        private void RedirectByRole(string role)
        {
            if (role == "Admin") Response.Redirect("~/Admin/Profile.aspx", true);
            else if (role == "Instructor") Response.Redirect("~/Instructor/Profile.aspx", true);
            else Response.Redirect("~/Student/Profile.aspx", true);
        }

        private void ShowError(string message)
        {
            lblError.Text = Server.HtmlEncode(message);
            lblError.Visible = true;
        }
    }
}
