using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI.WebControls;

namespace Uni.WebForms.Admin
{
    public partial class UsersPage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadDepartments();
                LoadUsers();
            }
        }

        private void LoadDepartments()
        {
            var res = ApiClient.Get<List<DepartmentDto>>("/departments");
            ddlDepartment.Items.Clear();
            ddlDepartment.Items.Add(new ListItem("Department: All", ""));
            if (res.Success && res.Data != null)
            {
                foreach (var d in res.Data)
                    ddlDepartment.Items.Add(new ListItem(d.Name, d.Id.ToString()));
            }
        }

        private void LoadUsers()
        {
            lblError.Visible = false;
            var query = new List<string>();
            if (!string.IsNullOrEmpty(ddlDepartment.SelectedValue))
                query.Add("departmentId=" + HttpUtility.UrlEncode(ddlDepartment.SelectedValue));
            if (!string.IsNullOrEmpty(ddlRole.SelectedValue))
                query.Add("role=" + HttpUtility.UrlEncode(ddlRole.SelectedValue));
            if (!string.IsNullOrWhiteSpace(txtSearch.Text))
                query.Add("search=" + HttpUtility.UrlEncode(txtSearch.Text.Trim()));

            var path = "/users" + (query.Count > 0 ? "?" + string.Join("&", query) : "");
            var res = ApiClient.Get<List<UserListItemDto>>(path);
            if (!res.Success)
            {
                lblError.Text = Server.HtmlEncode(res.Error);
                lblError.Visible = true;
                return;
            }

            gvUsers.DataSource = res.Data ?? new List<UserListItemDto>();
            gvUsers.DataBind();
        }

        protected void btnFilter_Click(object sender, EventArgs e) => LoadUsers();
    }
}
