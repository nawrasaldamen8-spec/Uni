<%@ Page Title="Sections & Courses" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Courses.aspx.cs" Inherits="Uni.WebForms.Admin.CoursesPage" %>
<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
    <div class="admin-courses-grid">
        <div class="form-stack">
            <div class="page-header">
                <h1 class="page-title">Sections &amp; Courses</h1>
                <asp:Button ID="btnToggleTab" runat="server" Text="Create +" CssClass="btn btn-primary" OnClick="btnToggleTab_Click" />
            </div>

            <asp:Label ID="lblError" runat="server" CssClass="alert alert-error" Visible="false" />
            <asp:Label ID="lblSuccess" runat="server" CssClass="alert alert-success" Visible="false" />

            <section class="card card-flush">
                <div class="accordion-head"><div>CName</div><div>Sections</div></div>
                <asp:Repeater ID="rptCourses" runat="server" OnItemCommand="rptCourses_ItemCommand" OnItemDataBound="rptCourses_ItemDataBound">
                    <ItemTemplate>
                        <div class="accordion-row">
                            <div class="accordion-main">
                                <asp:LinkButton ID="btnCourseToggle" runat="server" CommandName="Toggle" CommandArgument='<%# Eval("CourseId") %>' CssClass="course-toggle">
                                    <span><%# Container.ItemIndex + 1 %>. <%# Eval("CourseName") %>
                                        <span class="badge badge-soft"><%# Eval("DepartmentName") %></span>
                                    </span>
                                    <span><%# IsExpanded(Eval("CourseId")) ? "▾" : "▸" %></span>
                                </asp:LinkButton>

                                <asp:Panel ID="pnlSec" runat="server" CssClass="table-wrap nested-sections" Visible='<%# IsExpanded(Eval("CourseId")) %>'>
                                    <table class="data-table">
                                        <thead><tr><th>CTime</th><th>IName</th><th class="text-center">S#</th><th class="text-center">Cap</th><th></th></tr></thead>
                                        <tbody>
                                            <asp:Repeater ID="rptSections" runat="server" OnItemCommand="rptSections_ItemCommand">
                                                <ItemTemplate>
                                                    <tr>
                                                        <td><span class="cell-time"><%# Uni.WebForms.UiFormat.TimeShort((string)Eval("StartTime")) %>–<%# Uni.WebForms.UiFormat.TimeShort((string)Eval("EndTime")) %>
                                                            <span class='<%# "badge " + Uni.WebForms.UiFormat.BadgeClass(Uni.WebForms.UiFormat.DaysName((int)Eval("Days"))) %>'><%# Uni.WebForms.UiFormat.DaysName((int)Eval("Days")) %></span></span></td>
                                                        <td class="text-muted"><%# Eval("InstructorName") %></td>
                                                        <td class="text-center text-strong"><%# Eval("SectionNum") %></td>
                                                        <td class='<%# "text-center " + ((int)Eval("EnrolledCount") == 0 ? "text-success" : "text-strong") %>'><%# Eval("EnrolledCount") %>/<%# Eval("Capacity") %></td>
                                                        <td class="text-center">
                                                            <asp:Button ID="btnDel" runat="server" Text="Del" CommandName="DeleteSec"
                                                                CommandArgument='<%# Eval("SectionId") %>' Enabled='<%# (int)Eval("EnrolledCount") == 0 %>'
                                                                CssClass="btn btn-danger btn-sm" />
                                                        </td>
                                                    </tr>
                                                </ItemTemplate>
                                            </asp:Repeater>
                                        </tbody>
                                    </table>
                                </asp:Panel>
                            </div>
                            <div class="accordion-side">
                                <span class="badge badge-tint"><%# ((System.Collections.Generic.List<Uni.WebForms.SectionItemDto>)Eval("Sections")).Count %> Sec</span>
                            </div>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </section>
        </div>

        <aside class="card card-accent form-stack">
            <div class="segmented">
                <asp:Button ID="btnTabSections" runat="server" Text="Sections" CssClass="tab-btn active" OnClick="btnTabSections_Click" />
                <asp:Button ID="btnTabCourses" runat="server" Text="Courses" CssClass="tab-btn" OnClick="btnTabCourses_Click" />
            </div>

            <asp:Panel ID="pnlNewSection" runat="server" CssClass="form-stack">
                <h2 class="section-title">New Section</h2>
                <div class="field"><label>Course</label><asp:DropDownList ID="ddlCourse" runat="server" /></div>
                <div class="field"><label>Instructor</label><asp:DropDownList ID="ddlInstructor" runat="server" /></div>
                <div class="time-pair">
                    <div class="field"><label>From</label><asp:TextBox ID="txtFrom" runat="server" TextMode="Time" Text="09:00" /></div>
                    <span style="padding-bottom:0.55rem;">–</span>
                    <div class="field"><label>To</label><asp:TextBox ID="txtTo" runat="server" TextMode="Time" Text="10:30" /></div>
                </div>
                <div class="field">
                    <label>Days</label>
                    <asp:DropDownList ID="ddlDays" runat="server">
                        <asp:ListItem Text="SunMon" Value="0" />
                        <asp:ListItem Text="TueWed" Value="1" />
                    </asp:DropDownList>
                </div>
                <asp:Button ID="btnCreateSection" runat="server" Text="Create Section" CssClass="btn btn-primary btn-block" OnClick="btnCreateSection_Click" />
            </asp:Panel>

            <asp:Panel ID="pnlNewCourse" runat="server" CssClass="form-stack" Visible="false">
                <h2 class="section-title">New Course</h2>
                <div class="field"><label>Course Name</label><asp:TextBox ID="txtCourseName" runat="server" MaxLength="150" placeholder="Course name" /></div>
                <div class="field"><label>Department</label><asp:DropDownList ID="ddlDept" runat="server" /></div>
                <asp:Button ID="btnCreateCourse" runat="server" Text="Create Course" CssClass="btn btn-primary btn-block" OnClick="btnCreateCourse_Click" />

                <hr class="panel-divider" />

                <h2 class="section-title">New Department</h2>
                <div class="field"><label>Department Name</label><asp:TextBox ID="txtDeptName" runat="server" MaxLength="100" placeholder="Department name" /></div>
                <asp:Button ID="btnCreateDept" runat="server" Text="Add Department" CssClass="btn btn-outline btn-block" OnClick="btnCreateDept_Click" />
            </asp:Panel>
        </aside>
    </div>
</asp:Content>
