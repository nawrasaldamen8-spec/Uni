<%@ Page Title="Admin Profile" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Profile.aspx.cs" Inherits="Uni.WebForms.Admin.ProfilePage" %>
<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
    <section class="card card-accent profile-header">
        <div class="profile-main">
            <div class="avatar avatar-lg"><asp:Literal ID="litInitial" runat="server" /></div>
            <div>
                <h1 style="font-size:1.35rem;"><asp:Literal ID="litName" runat="server" /></h1>
                <div class="profile-badges">
                    <span class="badge badge-primary">Admin</span>
                    <span class="badge badge-tint"><asp:Literal ID="litUserNumber" runat="server" /></span>
                    <span class="badge badge-soft"><asp:Literal ID="litDepartment" runat="server" /></span>
                </div>
            </div>
        </div>
    </section>

    <h2 class="section-title">System Overview</h2>
    <section class="kpi-grid">
        <div class="kpi-card"><div class="stat-label">Total Users</div><div class="kpi-num"><asp:Literal ID="litUsers" runat="server" /></div></div>
        <div class="kpi-card"><div class="stat-label">Courses</div><div class="kpi-num"><asp:Literal ID="litCourses" runat="server" /></div></div>
        <div class="kpi-card"><div class="stat-label">Active Sections</div><div class="kpi-num"><asp:Literal ID="litSections" runat="server" /></div></div>
        <div class="kpi-card"><div class="stat-label">Departments</div><div class="kpi-num"><asp:Literal ID="litDepts" runat="server" /></div></div>
    </section>

    <div class="admin-profile-grid">
        <section class="card">
            <div class="page-header" style="margin-bottom:1rem;">
                <h2 class="section-title">Departments</h2>
                <a href="~/Admin/Courses.aspx?tab=courses" runat="server" class="btn btn-soft btn-sm">+ Add Department</a>
            </div>
            <div class="dept-list">
                <asp:Repeater ID="rptDepts" runat="server">
                    <ItemTemplate><div class="dept-row"><%# Eval("Name") %></div></ItemTemplate>
                </asp:Repeater>
            </div>
        </section>

        <section class="card">
            <h2 class="section-title" style="margin-bottom:1rem;">Quick Account Actions</h2>
            <asp:Label ID="lblError" runat="server" CssClass="alert alert-error" Visible="false" style="margin-bottom:0.75rem;" />
            <asp:Label ID="lblSuccess" runat="server" CssClass="alert alert-success" Visible="false" style="margin-bottom:0.75rem;" />
            <div class="form-stack">
                <div class="field">
                    <label for="txtNewPwd">New Password</label>
                    <asp:TextBox ID="txtNewPwd" runat="server" TextMode="Password" MaxLength="12" placeholder="6–12 characters" />
                </div>
                <div class="field">
                    <label for="txtConfirmPwd">Confirm Password</label>
                    <asp:TextBox ID="txtConfirmPwd" runat="server" TextMode="Password" MaxLength="12" placeholder="Re-enter password" />
                </div>
                <asp:Button ID="btnUpdatePwd" runat="server" Text="Update Password" CssClass="btn btn-primary btn-block" OnClick="btnUpdatePwd_Click" />
            </div>
        </section>
    </div>
</asp:Content>
