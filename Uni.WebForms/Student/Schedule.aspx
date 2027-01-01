<%@ Page Title="Weekly Schedule" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Schedule.aspx.cs" Inherits="Uni.WebForms.Student.SchedulePage" %>
<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
    <div class="page-header">
        <h1 class="page-title">Weekly Schedule</h1>
        <div class="inline-actions">
            <span class="badge badge-tint">SunMon</span>
            <span class="badge badge-accent">TueWed</span>
        </div>
    </div>

    <asp:Label ID="lblError" runat="server" CssClass="alert alert-error" Visible="false" />

    <asp:Panel ID="pnlEmpty" runat="server" CssClass="card empty-state" Visible="false">
        No active scheduled courses.
    </asp:Panel>

    <asp:Panel ID="pnlGrid" runat="server" CssClass="table-wrap">
        <table class="data-table">
            <thead>
                <tr>
                    <th style="width:140px;">Time / Day</th>
                    <th class="text-center">Sunday</th>
                    <th class="text-center">Monday</th>
                    <th class="text-center">Tuesday</th>
                    <th class="text-center">Wednesday</th>
                </tr>
            </thead>
            <tbody>
                <asp:Repeater ID="rptSlots" runat="server">
                    <ItemTemplate>
                        <tr>
                            <th style="background:var(--surface-soft);"><%# Eval("Slot") %></th>
                            <td class="schedule-cell"><%# Eval("SunHtml") %></td>
                            <td class="schedule-cell"><%# Eval("MonHtml") %></td>
                            <td class="schedule-cell"><%# Eval("TueHtml") %></td>
                            <td class="schedule-cell"><%# Eval("WedHtml") %></td>
                        </tr>
                    </ItemTemplate>
                </asp:Repeater>
            </tbody>
        </table>
    </asp:Panel>
</asp:Content>
