<%@ Page Title="Student Profile" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Profile.aspx.cs" Inherits="Uni.WebForms.Student.ProfilePage" %>
<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
    <asp:Label ID="lblError" runat="server" CssClass="alert alert-error" Visible="false" />

    <section class="card card-accent profile-header">
        <div class="profile-main">
            <div class="avatar avatar-lg"><asp:Literal ID="litInitial" runat="server" /></div>
            <div>
                <h1 style="font-size:1.35rem;"><asp:Literal ID="litName" runat="server" /></h1>
                <div class="profile-badges">
                    <span class="badge badge-tint">Student</span>
                    <span class="badge badge-tint"><asp:Literal ID="litUserNumber" runat="server" /></span>
                    <span class="badge badge-soft"><asp:Literal ID="litDepartment" runat="server" /></span>
                </div>
            </div>
        </div>
    </section>

    <h2 class="section-title">My Enrolled Courses</h2>

    <div class="table-wrap">
        <asp:GridView ID="gvEnrollments" runat="server" AutoGenerateColumns="false"
            CssClass="data-table" GridLines="None" EmptyDataText="No courses yet.">
            <Columns>
                <asp:BoundField DataField="CourseName" HeaderText="CName" ItemStyle-CssClass="text-strong" />
                <asp:TemplateField HeaderText="CTime">
                    <ItemTemplate>
                        <span class="cell-time">
                            <span><%# Uni.WebForms.UiFormat.TimeShort((string)Eval("StartTime")) %> - <%# Uni.WebForms.UiFormat.TimeShort((string)Eval("EndTime")) %></span>
                            <span class='<%# "badge " + Uni.WebForms.UiFormat.BadgeClass(Uni.WebForms.UiFormat.DaysName((int)Eval("Days"))) %>'>
                                <%# Uni.WebForms.UiFormat.DaysName((int)Eval("Days")) %>
                            </span>
                        </span>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField DataField="InstructorName" HeaderText="IName" ItemStyle-CssClass="text-muted" />
                <asp:BoundField DataField="SectionNum" HeaderText="SNumber" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center text-strong" />
                <asp:TemplateField HeaderText="State" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center">
                    <ItemTemplate>
                        <span class='<%# "badge " + Uni.WebForms.UiFormat.BadgeClass(Uni.WebForms.UiFormat.StateName((int)Eval("State"))) %>'>
                            <%# Uni.WebForms.UiFormat.StateName((int)Eval("State")) %>
                        </span>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Grade" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center text-primary">
                    <ItemTemplate><%# Eval("Grade") == null ? "—" : string.Format("{0:0.00}", Eval("Grade")) %></ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>

    <section class="stats-strip">
        <div class="stat-item"><div class="stat-label">Enrolled</div><div class="stat-value"><asp:Literal ID="litEnrolled" runat="server" /></div></div>
        <div class="stat-item"><div class="stat-label">Completed</div><div class="stat-value"><asp:Literal ID="litCompleted" runat="server" /></div></div>
        <div class="stat-item"><div class="stat-label">Dropped</div><div class="stat-value"><asp:Literal ID="litDropped" runat="server" /></div></div>
        <div class="stat-item"><div class="stat-label">Average</div><div class="stat-value"><asp:Literal ID="litAvg" runat="server" /></div></div>
    </section>
</asp:Content>
