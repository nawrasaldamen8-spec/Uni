<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="Uni.WebForms.RegisterPage" %>
<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Register — Uni Portal</title>
    <link rel="stylesheet" href="~/Styles/site.css" runat="server" />
</head>
<body>
    <form id="RegisterForm" runat="server">
        <div class="auth-page">
            <div class="auth-card">
                <div class="auth-brand">
                    <span class="badge badge-primary" style="align-self:flex-start;">NEW ACCOUNT</span>
                    <h1>Join the Uni Portal</h1>
                </div>

                <div class="auth-form-pane">
                    <h2>Create Account</h2>

                    <asp:Label ID="lblError" runat="server" CssClass="alert alert-error" Visible="false" />

                    <asp:Panel ID="pnlSuccess" runat="server" Visible="false" CssClass="form-stack">
                        <div class="generated-box">
                            <span>User Number</span>
                            <strong><asp:Literal ID="litUserNumber" runat="server" /></strong>
                        </div>
                        <a href="~/Login.aspx" runat="server" class="btn btn-primary btn-block">Sign In</a>
                    </asp:Panel>

                    <asp:Panel ID="pnlForm" runat="server" CssClass="form-stack">
                        <div class="field">
                            <label for="txtName">Full Name</label>
                            <asp:TextBox ID="txtName" runat="server" MaxLength="100" placeholder="Full name" />
                        </div>

                        <div class="field">
                            <label>Role</label>
                            <div class="segmented">
                                <asp:Button ID="btnRoleStudent" runat="server" Text="Student"
                                    CssClass="tab-btn active" CausesValidation="false" OnClick="btnRoleStudent_Click" />
                                <asp:Button ID="btnRoleInstructor" runat="server" Text="Instructor"
                                    CssClass="tab-btn" CausesValidation="false" OnClick="btnRoleInstructor_Click" />
                            </div>
                            <asp:HiddenField ID="hfRole" runat="server" Value="1" />
                        </div>

                        <div class="field">
                            <label for="ddlDepartment">Department</label>
                            <asp:DropDownList ID="ddlDepartment" runat="server" />
                        </div>

                        <div class="field">
                            <label for="txtPassword">Password</label>
                            <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" MaxLength="12" placeholder="6–12 characters" />
                        </div>

                        <asp:Button ID="btnRegister" runat="server" Text="Create Account"
                            CssClass="btn btn-primary btn-block" OnClick="btnRegister_Click" />
                    </asp:Panel>

                    <div class="auth-footer">
                        Already have an account? <a href="~/Login.aspx" runat="server"><strong>Sign In</strong></a>
                    </div>
                </div>
            </div>
        </div>
    </form>
</body>
</html>
