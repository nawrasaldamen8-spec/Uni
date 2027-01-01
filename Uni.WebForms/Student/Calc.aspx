<%@ Page Title="GPA Calculator" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Calc.aspx.cs" Inherits="Uni.WebForms.Student.CalcPage" %>
<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
    <div class="page-header">
        <h1 class="page-title">GPA / Grade Calculator</h1>
        <asp:Button ID="btnReset" runat="server" Text="Reset to Actual" CssClass="btn btn-outline" OnClick="btnReset_Click" />
    </div>

    <asp:Label ID="lblError" runat="server" CssClass="alert alert-error" Visible="false" />

    <div class="calc-grid">
        <section class="card card-flush">
            <div class="table-wrap" style="border:none;box-shadow:none;border-radius:0;">
                <table class="data-table">
                    <thead>
                        <tr>
                            <th>Course</th>
                            <th class="text-center">Grade (0–100)</th>
                            <th class="text-center">State</th>
                            <th class="text-center">Source</th>
                            <th></th>
                        </tr>
                    </thead>
                    <tbody>
                        <asp:Repeater ID="rptReal" runat="server">
                            <ItemTemplate>
                                <tr class='<%# (int)Eval("State") == 2 ? "calc-row-dropped" : "" %>'>
                                    <td class="text-strong"><%# Eval("CourseName") %></td>
                                    <td class="text-center">
                                        <asp:HiddenField ID="hfKey" runat="server" Value='<%# Eval("CourseName") + "__" + Container.ItemIndex %>' />
                                        <asp:HiddenField ID="hfIsExpected" runat="server" Value='<%# ((int)Eval("State") != 2 && Eval("Grade") == null).ToString() %>' />
                                        <asp:TextBox ID="txtExpected" runat="server"
                                            CssClass='<%# "input-grade " + (Eval("Grade") != null ? "input-grade-actual" : "") %>'
                                            ReadOnly='<%# Eval("Grade") != null || (int)Eval("State") == 2 %>'
                                            Visible='<%# (int)Eval("State") != 2 %>'
                                            Text='<%# GetRowGradeText(Container.ItemIndex, Eval("CourseName"), Eval("Grade")) %>' />
                                        <%# (int)Eval("State") == 2 ? "—" : "" %>
                                    </td>
                                    <td class="text-center">
                                        <span class='<%# "badge " + Uni.WebForms.UiFormat.BadgeClass(Uni.WebForms.UiFormat.StateName((int)Eval("State"))) %>'>
                                            <%# Uni.WebForms.UiFormat.StateName((int)Eval("State")) %>
                                        </span>
                                    </td>
                                    <td class="text-center">
                                        <span class='<%# "badge " + Uni.WebForms.UiFormat.BadgeClass((int)Eval("State") == 2 ? "Excluded" : (Eval("Grade") == null ? "Expected" : "Actual")) %>'>
                                            <%# (int)Eval("State") == 2 ? "Excluded" : (Eval("Grade") == null ? "Expected" : "Actual") %>
                                        </span>
                                    </td>
                                    <td></td>
                                </tr>
                            </ItemTemplate>
                        </asp:Repeater>

                        <asp:Repeater ID="rptTemp" runat="server" OnItemCommand="rptTemp_ItemCommand">
                            <ItemTemplate>
                                <tr class="calc-row-temp">
                                    <td class="text-strong"><%# Eval("Name") %></td>
                                    <td class="text-center text-primary"><%# string.Format("{0:0.00}", Eval("Grade")) %></td>
                                    <td class="text-center"><span class="badge badge-accent">Planned</span></td>
                                    <td class="text-center"><span class="badge badge-primary">Temp</span></td>
                                    <td class="text-center">
                                        <asp:Button ID="btnRemove" runat="server" Text="×" CommandName="Remove"
                                            CommandArgument='<%# Eval("Id") %>' CssClass="btn btn-danger icon-btn" />
                                    </td>
                                </tr>
                            </ItemTemplate>
                        </asp:Repeater>
                    </tbody>
                </table>
            </div>

            <div class="add-course-bar">
                <span class="stat-label" style="color:var(--primary);">Add Course</span>
                <div class="add-course-form">
                    <asp:TextBox ID="txtTempName" runat="server" placeholder="Course name" />
                    <asp:TextBox ID="txtTempGrade" runat="server" TextMode="Number" placeholder="Grade (0–100)" />
                    <asp:Button ID="btnAddTemp" runat="server" Text="+ Add Course" CssClass="btn btn-primary" OnClick="btnAddTemp_Click" />
                </div>
            </div>
        </section>

        <aside class="calc-summary">
            <div class="hero-avg">
                <div class="hero-avg-label">PROJECTED AVERAGE</div>
                <div class="hero-avg-value"><asp:Literal ID="litProjected" runat="server" /></div>
                <asp:Label ID="lblDelta" runat="server" CssClass="badge badge-tint" Visible="false" />
            </div>

            <div class="card">
                <div class="stat-label" style="color:var(--primary);margin-bottom:0.85rem;">ACTUAL VS PROJECTED</div>
                <div class="compare-row"><span class="text-muted">Current Actual</span><span><asp:Literal ID="litActual" runat="server" /></span></div>
                <div class="bar-track"><div class="bar-fill-actual" id="barActual" runat="server"></div></div>
                <div class="compare-row"><span class="text-primary">Projected</span><span style="color:var(--primary);"><asp:Literal ID="litProjectedSmall" runat="server" /></span></div>
                <div class="bar-track"><div class="bar-fill-proj" id="barProj" runat="server"></div></div>
                <div class="mini-counts">
                    <div><div class="mini-count-num"><asp:Literal ID="litCompleted" runat="server" /></div><div class="stat-label">Completed</div></div>
                    <div><div class="mini-count-num"><asp:Literal ID="litEnrolled" runat="server" /></div><div class="stat-label">Enrolled</div></div>
                    <div><div class="mini-count-num"><asp:Literal ID="litDropped" runat="server" /></div><div class="stat-label">Dropped</div></div>
                    <div><div class="mini-count-num" style="color:var(--primary);"><asp:Literal ID="litTemp" runat="server" /></div><div class="stat-label">Temp</div></div>
                </div>
            </div>

            <div class="goal-card">
                <div class="stat-label" style="color:var(--primary);">GOAL CHECK</div>
                <div class="goal-row">
                    <label for="txtTarget" class="text-primary" style="font-size:0.85rem;">Target average (%)</label>
                    <asp:TextBox ID="txtTarget" runat="server" CssClass="input-grade" Text="90" AutoPostBack="true" OnTextChanged="Recalc_Click" />
                </div>
                <hr class="panel-divider" />
                <div class="text-primary"><asp:Literal ID="litGoalResult" runat="server" /></div>
                <asp:Button ID="btnRecalc" runat="server" Text="Recalculate" CssClass="btn btn-soft btn-sm" OnClick="Recalc_Click" />
            </div>
        </aside>
    </div>
</asp:Content>
