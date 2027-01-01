<%@ Page Title="Instructor Profile" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Profile.aspx.cs" Inherits="Uni.WebForms.Instructor.ProfilePage" %>
<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
    <asp:Label ID="lblError" runat="server" CssClass="alert alert-error" Visible="false" />

    <section class="card card-accent profile-header">
        <div class="profile-main">
            <div class="avatar avatar-lg"><asp:Literal ID="litInitial" runat="server" /></div>
            <div>
                <h1 style="font-size:1.35rem;"><asp:Literal ID="litName" runat="server" /></h1>
                <div class="profile-badges">
                    <span class="badge badge-info">Instructor</span>
                    <span class="badge badge-tint"><asp:Literal ID="litUserNumber" runat="server" /></span>
                    <span class="badge badge-soft"><asp:Literal ID="litDepartment" runat="server" /></span>
                </div>
            </div>
        </div>
    </section>

    <h2 class="section-title">My Teaching Sections</h2>

    <div class="table-wrap">
        <asp:GridView ID="gvSections" runat="server" AutoGenerateColumns="false"
            CssClass="data-table" GridLines="None" EmptyDataText="No sections assigned.">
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
                <asp:BoundField DataField="SectionNum" HeaderText="SNumber" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center text-strong" />
                <asp:TemplateField HeaderText="Capacity" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center">
                    <ItemTemplate>
                        <a class='<%# "btn btn-sm " + (Container.DataItemIndex == 0 ? "btn-primary" : "btn-soft") %>'
                           href='<%# ResolveUrl("~/Instructor/Students.aspx?sectionId=" + Eval("SectionId")) %>'>
                            <%# Eval("EnrolledCount") %> / <%# Eval("Capacity") %> →
                        </a>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>
