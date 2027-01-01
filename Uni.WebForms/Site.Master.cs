using System;
using System.Collections.Generic;
using System.Linq;

namespace Uni.WebForms
{
    public partial class SiteMaster : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            var user = ApiClient.CurrentUser;
            if (user == null)
            {
                Response.Redirect("~/Login.aspx", true);
                return;
            }

            litUserName.Text = Server.HtmlEncode(user.Name);
            litUserRole.Text = Server.HtmlEncode(user.Role);
            litInitial.Text = string.IsNullOrEmpty(user.Name) ? "U" : Server.HtmlEncode(user.Name.Substring(0, 1).ToUpper());

            var currentPath = Request.AppRelativeCurrentExecutionFilePath ?? "";
            rptNav.DataSource = GetNavItems(user.Role, currentPath);
            rptNav.DataBind();
        }

        private static List<object> GetNavItems(string role, string currentPath)
        {
            var items = new List<Tuple<string, string>>();
            if (role == "Student")
            {
                items.Add(Tuple.Create("Profile", "~/Student/Profile.aspx"));
                items.Add(Tuple.Create("Enroll", "~/Student/Enroll.aspx"));
                items.Add(Tuple.Create("Calc", "~/Student/Calc.aspx"));
                items.Add(Tuple.Create("Schedule", "~/Student/Schedule.aspx"));
            }
            else if (role == "Instructor")
            {
                items.Add(Tuple.Create("Profile", "~/Instructor/Profile.aspx"));
                if (currentPath.Equals("~/Instructor/Students.aspx", StringComparison.OrdinalIgnoreCase))
                    items.Add(Tuple.Create("Section Students", "~/Instructor/Students.aspx"));
            }
            else if (role == "Admin")
            {
                items.Add(Tuple.Create("Profile", "~/Admin/Profile.aspx"));
                items.Add(Tuple.Create("Sections & Courses", "~/Admin/Courses.aspx"));
                items.Add(Tuple.Create("Users", "~/Admin/Users.aspx"));
            }

            return items.Select(i => (object)new
            {
                Label = i.Item1,
                Url = i.Item2,
                IsActive = currentPath.Equals(i.Item2, StringComparison.OrdinalIgnoreCase)
            }).ToList();
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            ApiClient.Post<object>("/auth/logout");
            ApiClient.ClearSession();
            Response.Redirect("~/Login.aspx", true);
        }
    }
}
