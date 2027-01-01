<%@ Page Title="Section Students" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Students.aspx.cs" Inherits="Uni.WebForms.Instructor.StudentsPage" %>
<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
    <div><a href="~/Instructor/Profile.aspx" runat="server"><strong>← Back to Teaching Sections</strong></a></div>

    <section class="card card-accent">
        <h1 class="page-title"><asp:Literal ID="litSectionTitle" runat="server" Text="Section Students" /></h1>
    </section>

    <asp:Label ID="lblError" runat="server" CssClass="alert alert-error" Visible="false" />
    <asp:Label ID="lblSuccess" runat="server" CssClass="alert alert-success" Visible="false" />

    <div class="table-wrap">
        <table class="data-table">
            <thead>
                <tr>
                    <th>SName</th>
                    <th>SNumber</th>
                    <th>State ✎</th>
                    <th>Grade ✎</th>
                </tr>
            </thead>
            <tbody>
                <asp:Repeater ID="rptStudents" runat="server" OnItemDataBound="rptStudents_ItemDataBound" OnItemCommand="rptStudents_ItemCommand">
                    <ItemTemplate>
                        <tr>
                            <td class="text-strong"><%# Eval("StudentName") %></td>
                            <td class="text-muted"><%# Eval("UserNumber") %></td>
                            <td>
                                <div class="inline-actions">
                                    <asp:DropDownList ID="ddlState" runat="server" style="max-width:160px;min-height:36px;">
                                        <asp:ListItem Text="Enrolled" Value="0" />
                                        <asp:ListItem Text="Completed" Value="1" />
                                        <asp:ListItem Text="Dropped" Value="2" />
                                    </asp:DropDownList>
                                    <asp:Button ID="btnSaveState" runat="server" Text="Save" CommandName="SaveState"
                                        CommandArgument='<%# Eval("StudentId") %>' CssClass="btn btn-soft btn-sm" />
                                </div>
                            </td>
                            <td>
                                <div class="inline-actions">
                                    <asp:TextBox ID="txtGrade" runat="server" CssClass="input-grade" style="width:104px;"
                                        Enabled='<%# (int)Eval("State") != 2 %>'
                                        Text='<%# Eval("Grade") == null || (int)Eval("State") == 2 ? "" : string.Format("{0:0.##}", Eval("Grade")) %>' />
                                    <asp:Button ID="btnSaveGrade" runat="server" Text="Save" CommandName="SaveGrade"
                                        CommandArgument='<%# Eval("StudentId") %>' Visible='<%# (int)Eval("State") != 2 %>'
                                        CssClass="btn btn-soft btn-sm" />
                                </div>
                            </td>
                        </tr>
                    </ItemTemplate>
                </asp:Repeater>
            </tbody>
        </table>
    </div>
</asp:Content>
