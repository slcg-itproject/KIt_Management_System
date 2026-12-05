<%@ Page Title="Sri Lanka Coast Guard | Sign In" Language="C#" AutoEventWireup="true" CodeBehind="UserLogin.aspx.cs" Inherits="CG_Dashboard.UserLogin" %>
<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <meta name="theme-color" content="#f4f7fa" />
    <title>Sri Lanka Coast Guard | Organisational Management System</title>
    <link rel="stylesheet" href="css/user-login.css?v=20261205c" />
    <script src="js/user-login.js?v=20261205c" defer></script>
</head>
<body>
    <form id="form1" runat="server" class="login-page">
        <header class="login-topbar">
            <div class="topbar-brand">
                <span class="brand-mark" aria-hidden="true">
                    <svg width="20" height="20" viewBox="0 0 24 24" aria-hidden="true"><path d="M12 2a2.5 2.5 0 0 1 1.5 4.5V9h3v2h-3v6.8a6 6 0 0 0 4.3-4.3l-1.5-.6 2.5-2.7 2.2 3-1.4-.4A8 8 0 0 1 12 20a8 8 0 0 1-7.6-7.2L3 13.2l2.2-3 2.5 2.7-1.5.6A6 6 0 0 0 10.5 17.8V11h-3V9h3V6.5A2.5 2.5 0 0 1 12 2Zm0 2a.75.75 0 1 0 0 1.5A.75.75 0 0 0 12 4Z"/></svg>
                </span>
                <div>
                    <strong>SRI LANKA COAST GUARD</strong>
                    <span>ORGANISATIONAL MANAGEMENT SYSTEM</span>
                </div>
            </div>
            <a class="topbar-link" href="UserSignup.aspx">New User Registration</a>
        </header>

        <main class="login-main">
            <section class="form-side" aria-label="Sign in">
                <div class="login-card">
                    <div class="security-status"><span class="status-dot" aria-hidden="true"></span> Secure Sign In</div>
                    <div class="form-heading">
                        <h2>Welcome back</h2>
                        <p>Enter your login ID and password to access your account.</p>
                    </div>

                    <div class="field-group">
                        <label for="TextBox1">Login ID</label>
                        <div class="input-shell">
                            <svg width="17" height="17" viewBox="0 0 24 24" aria-hidden="true"><path d="M12 12a4.25 4.25 0 1 0 0-8.5A4.25 4.25 0 0 0 12 12Zm0-6.5a2.25 2.25 0 1 1 0 4.5 2.25 2.25 0 0 1 0-4.5Zm0 8c-4.6 0-8 2.3-8 5.5V21h16v-2c0-3.2-3.4-5.5-8-5.5Zm6 5.5H6c0-1.9 2.6-3.5 6-3.5s6 1.6 6 3.5Z"/></svg>
                            <asp:TextBox ID="TextBox1" runat="server" ClientIDMode="Static" placeholder="Enter your login ID" autocomplete="username" MaxLength="100" required="required" />
                        </div>
                    </div>

                    <div class="field-group password-group">
                        <label for="TextBox2">Password</label>
                        <div class="input-shell">
                            <svg width="17" height="17" viewBox="0 0 24 24" aria-hidden="true"><path d="M18 9h-1V7a5 5 0 0 0-10 0v2H6a2 2 0 0 0-2 2v9a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V9ZM9 7a3 3 0 0 1 6 0v2H9V7Zm9 13H6v-9h12v9Zm-6-2a2 2 0 1 0 0-4 2 2 0 0 0 0 4Z"/></svg>
                            <asp:TextBox ID="TextBox2" runat="server" ClientIDMode="Static" TextMode="Password" placeholder="Enter your password" autocomplete="current-password" required="required" />
                            <button type="button" id="passwordToggle" class="password-toggle" aria-label="Show password" aria-controls="TextBox2" aria-pressed="false">
                                <svg class="eye-open" width="18" height="18" viewBox="0 0 24 24" aria-hidden="true"><path d="M12 5c5.3 0 9.3 4.1 10.5 7-1.2 2.9-5.2 7-10.5 7S2.7 14.9 1.5 12C2.7 9.1 6.7 5 12 5Zm0 2C8.4 7 5.4 9.5 3.7 12c1.7 2.5 4.7 5 8.3 5s6.6-2.5 8.3-5C18.6 9.5 15.6 7 12 7Zm0 1.5a3.5 3.5 0 1 1 0 7 3.5 3.5 0 0 1 0-7Zm0 2a1.5 1.5 0 1 0 0 3 1.5 1.5 0 0 0 0-3Z"/></svg>
                                <svg class="eye-closed" width="18" height="18" viewBox="0 0 24 24" aria-hidden="true"><path d="m3.4 2 18.6 18.6-1.4 1.4-3.1-3.1A11.6 11.6 0 0 1 12 20C6.7 20 2.7 15.9 1.5 13a15 15 0 0 1 3.3-4.7L2 3.4 3.4 2ZM6.2 9.7A13 13 0 0 0 3.7 13c1.7 2.5 4.7 5 8.3 5 1.4 0 2.7-.4 3.9-1l-2.1-2.1a3.5 3.5 0 0 1-4.7-4.7L6.2 9.7ZM12 6c5.3 0 9.3 4.1 10.5 7a14.5 14.5 0 0 1-2.8 4.2l-1.4-1.4a13 13 0 0 0 2-2.8c-1.7-2.5-4.7-5-8.3-5-.8 0-1.7.1-2.5.4L7.9 6.8C9.2 6.3 10.6 6 12 6Z"/></svg>
                            </button>
                        </div>
                    </div>

                    <asp:Button ID="Button1" runat="server" Text="Sign In" CssClass="sign-in-button" OnClick="Button1_Click" />
                    <p class="account-help">Need an account? <a href="UserSignup.aspx">Register here</a></p>
                    <div class="card-divider"></div>
                    <p class="support-note">For login or permission assistance, please contact your Bar Administrator or SLCG IT.</p>
                </div>
            </section>
        </main>

        <footer class="login-footer">
            <span>SRI LANKA COAST GUARD &middot; ORGANISATIONAL MANAGEMENT SYSTEM</span>
            <span>v<%= typeof(CG_Dashboard.UserLogin).Assembly.GetName().Version.ToString() %></span>
        </footer>
    </form>
</body>
</html>
