<%@ Page Title="Users Directory" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Users.aspx.cs" Inherits="Uni.WebForms.Admin.UsersPage" %>
<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
    <div class="page-header">
        <h1 class="page-title">Users Directory</h1>
    </div>

    <div class="filter-card filter-bar">
        <asp:DropDownList ID="ddlDepartment" runat="server" CssClass="filter-select" />
        <asp:DropDownList ID="ddlRole" runat="server" CssClass="filter-select">
            <asp:ListItem Text="Role: All" Value="" />
            <asp:ListItem Text="Admin" Value="0" />
            <asp:ListItem Text="Instructor" Value="2" />
            <asp:ListItem Text="Student" Value="1" />
        </asp:DropDownList>
        <asp:TextBox ID="txtSearch" runat="server" CssClass="input filter-grow" placeholder="Search..." />
        <asp:Button ID="btnFilter" runat="server" Text="Apply Filter" CssClass="btn btn-primary" OnClick="btnFilter_Click" />
    </div>

    <asp:Label ID="lblError" runat="server" CssClass="alert alert-error" Visible="false" />

    <div class="table-wrap">
        <asp:GridView ID="gvUsers" runat="server" AutoGenerateColumns="false"
            CssClass="data-table" GridLines="None" EmptyDataText="No users found.">
            <Columns>
                <asp:BoundField DataField="UserNumber" HeaderText="User Number" ItemStyle-CssClass="text-primary" />
                <asp:BoundField DataField="Name" HeaderText="Name" ItemStyle-CssClass="text-strong" />
                <asp:TemplateField HeaderText="Role">
                    <ItemTemplate>
                        <span class='<%# "badge " + Uni.WebForms.UiFormat.BadgeClass(Uni.WebForms.UiFormat.RoleName((int)Eval("Role"))) %>'>
                            <%# Uni.WebForms.UiFormat.RoleName((int)Eval("Role")) %>
                        </span>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField DataField="DepartmentName" HeaderText="Department" ItemStyle-CssClass="text-muted" />
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>
