<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="Uni.WebForms.LoginPage" %>
<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Sign In — Uni Portal</title>
    <link rel="stylesheet" href="~/Styles/site.css" runat="server" />
</head>
<body>
    <form id="LoginForm" runat="server">
        <div class="auth-page">
            <div class="auth-card">
                <div class="auth-brand">
                    <span class="badge badge-primary" style="align-self:flex-start;">UNI PORTAL</span>
                    <h1>University Course &amp; Registration Portal</h1>
                </div>

                <div class="auth-form-pane">
                    <h2>Welcome Back</h2>

                    <asp:Label ID="lblError" runat="server" CssClass="alert alert-error" Visible="false" />

                    <div class="form-stack">
                        <div class="field">
                            <label for="txtUserNumber">User Number</label>
                            <asp:TextBox ID="txtUserNumber" runat="server" placeholder="STU2600147" />
                        </div>

                        <div class="field">
                            <label for="txtPassword">Password</label>
                            <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" MaxLength="12" placeholder="6–12 characters" />
                        </div>

                        <asp:Button ID="btnLogin" runat="server" Text="Sign In"
                            CssClass="btn btn-primary btn-block" OnClick="btnLogin_Click" />
                    </div>

                    <div class="auth-footer">
                        Don&apos;t have an account? <a href="~/Register.aspx" runat="server"><strong>Register</strong></a>
                    </div>
                </div>
            </div>
        </div>
    </form>
</body>
</html>
