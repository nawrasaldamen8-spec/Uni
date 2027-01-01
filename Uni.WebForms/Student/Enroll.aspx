<%@ Page Title="Enroll" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Enroll.aspx.cs" Inherits="Uni.WebForms.Student.EnrollPage" %>
<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
    <div class="page-header">
        <h1 class="page-title">Enroll in Courses</h1>
    </div>

    <div class="filter-bar">
        <asp:TextBox ID="txtSearch" runat="server" CssClass="input filter-grow" placeholder="Search..." />
        <asp:DropDownList ID="ddlDepartment" runat="server" CssClass="filter-select" />
        <asp:Button ID="btnFilter" runat="server" Text="Filter" CssClass="btn btn-primary" OnClick="btnFilter_Click" />
        <span class="text-muted" style="font-size:0.85rem;"><asp:Literal ID="litCount" runat="server" /></span>
    </div>

    <asp:Label ID="lblError" runat="server" CssClass="alert alert-error" Visible="false" />
    <asp:Label ID="lblSuccess" runat="server" CssClass="alert alert-success" Visible="false" />

    <section class="card card-flush">
        <div class="accordion-head">
            <div>CName</div>
            <div>Sections</div>
        </div>

        <asp:Repeater ID="rptCourses" runat="server" OnItemCommand="rptCourses_ItemCommand" OnItemDataBound="rptCourses_ItemDataBound">
            <ItemTemplate>
                <div class="accordion-row">
                    <div class="accordion-main">
                        <asp:LinkButton ID="btnToggle" runat="server" CommandName="Toggle" CommandArgument='<%# Eval("CourseId") %>' CssClass="course-toggle">
                            <span><%# Container.ItemIndex + 1 %>. <%# Eval("CourseName") %>
                                <span class="badge badge-soft"><%# Eval("DepartmentName") %></span>
                            </span>
                            <span><%# IsExpanded(Eval("CourseId")) ? "▾" : "▸" %></span>
                        </asp:LinkButton>

                        <asp:Panel ID="pnlSections" runat="server" CssClass="table-wrap nested-sections" Visible='<%# IsExpanded(Eval("CourseId")) %>'>
                            <table class="data-table">
                                <thead>
                                    <tr>
                                        <th>CTime</th>
                                        <th>IName</th>
                                        <th class="text-center">SNumber</th>
                                        <th class="text-center">Capacity</th>
                                        <th class="text-center">Action</th>
                                    </tr>
                                </thead>
                                <tbody>
                                    <asp:Repeater ID="rptSections" runat="server" OnItemCommand="rptSections_ItemCommand">
                                        <ItemTemplate>
                                            <tr>
                                                <td>
                                                    <span class="cell-time">
                                                        <span><%# Uni.WebForms.UiFormat.TimeShort((string)Eval("StartTime")) %> - <%# Uni.WebForms.UiFormat.TimeShort((string)Eval("EndTime")) %></span>
                                                        <span class='<%# "badge " + Uni.WebForms.UiFormat.BadgeClass(Uni.WebForms.UiFormat.DaysName((int)Eval("Days"))) %>'>
                                                            <%# Uni.WebForms.UiFormat.DaysName((int)Eval("Days")) %>
                                                        </span>
                                                    </span>
                                                </td>
                                                <td><%# Eval("InstructorName") %></td>
                                                <td class="text-center text-strong"><%# Eval("SectionNum") %></td>
                                                <td class='<%# "text-center " + ((int)Eval("EnrolledCount") >= (int)Eval("Capacity") ? "text-danger" : "text-success") %>'>
                                                    <%# Eval("EnrolledCount") %> / <%# Eval("Capacity") %>
                                                </td>
                                                <td class="text-center">
                                                    <asp:Button ID="btnEnroll" runat="server"
                                                        CommandName="Enroll" CommandArgument='<%# Eval("SectionId") %>'
                                                        Text='<%# IsEnrolled(Eval("SectionId")) ? "Enrolled" : ((int)Eval("EnrolledCount") >= (int)Eval("Capacity") ? "Full" : "Enroll") %>'
                                                        Enabled='<%# !IsEnrolled(Eval("SectionId")) && (int)Eval("EnrolledCount") < (int)Eval("Capacity") %>'
                                                        CssClass='<%# "btn btn-sm " + (IsEnrolled(Eval("SectionId")) || (int)Eval("EnrolledCount") >= (int)Eval("Capacity") ? "" : "btn-primary") %>' />
                                                </td>
                                            </tr>
                                        </ItemTemplate>
                                    </asp:Repeater>
                                </tbody>
                            </table>
                        </asp:Panel>
                    </div>
                    <div class="accordion-side">
                        <span class='<%# "badge " + (IsExpanded(Eval("CourseId")) ? "badge-tint" : "badge-soft") %>'>
                            <%# ((System.Collections.Generic.List<Uni.WebForms.SectionItemDto>)Eval("Sections")).Count %> Sec
                        </span>
                    </div>
                </div>
            </ItemTemplate>
        </asp:Repeater>
    </section>
</asp:Content>
