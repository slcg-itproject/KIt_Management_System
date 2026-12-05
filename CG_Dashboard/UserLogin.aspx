<%@ Page Title="Sri Lanka Coast Guard | Sign In" Language="C#" AutoEventWireup="true" CodeBehind="UserLogin.aspx.cs" Inherits="CG_Dashboard.UserLogin" %>
<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <meta name="theme-color" content="#071524" />
    <title>Sri Lanka Coast Guard | Internal Technology Platform</title>
    <link rel="icon" type="image/png" href="imgs/slcg-crest.png" />
    <link rel="stylesheet" href="css/user-login.css" />
    <script src="js/user-login.js" defer></script>
</head>
<body>
    <form id="form1" runat="server" class="login-page">
        <div class="ambient ambient-one" aria-hidden="true"></div>
        <div class="ambient ambient-two" aria-hidden="true"></div>
        <div class="tech-grid" aria-hidden="true"></div>
        <nav style="position:relative;z-index:2;padding:12px 24px;text-align:right;background:#071524;color:white;font:14px Arial,sans-serif">
            CG Forms &nbsp; <a href="PersonnelDetails.aspx" style="color:#d6ecfb">SLCG HRMS Request Form</a>
        </nav>

        <main class="login-layout">
            <section class="brand-panel" aria-label="Sri Lanka Coast Guard platform">
                <div class="brand-lockup">
                    <div class="crest-frame"><img src="imgs/slcg-crest.png" alt="Sri Lanka Coast Guard crest" class="crest" /></div>
                    <div class="brand-name"><strong>SRI LANKA COAST GUARD</strong><span>INTERNAL TECHNOLOGY PLATFORM</span></div>
                </div>

                <div class="brand-message">
                    <div class="eyebrow"><span class="eyebrow-line"></span> INTERNAL SYSTEM ACCESS</div>
                    <h1>One platform.<br /><span>Connected operations.</span></h1>
                    <p>Access the Sri Lanka Coast Guard internal technology platform with your assigned login credentials.</p>
                </div>

                <div class="network-art" aria-hidden="true">
                    <div class="network-ring ring-one"></div><div class="network-ring ring-two"></div>
                    <div class="network-core"><span></span></div>
                    <i class="node node-one"></i><i class="node node-two"></i><i class="node node-three"></i><i class="node node-four"></i>
                    <i class="trace trace-one"></i><i class="trace trace-two"></i><i class="trace trace-three"></i>
                </div>
                <div class="brand-footnote">SLCG &nbsp;/&nbsp; AUTHORIZED PERSONNEL</div>
            </section>

            <section class="form-side" aria-label="Sign in">
                <div class="login-card">
                    <div class="mobile-brand"><img src="imgs/slcg-crest.png" alt="Sri Lanka Coast Guard crest" /><div><strong>SRI LANKA COAST GUARD</strong><span>INTERNAL TECHNOLOGY PLATFORM</span></div></div>
                    <div class="security-status"><span class="status-dot" aria-hidden="true"></span> Secure Authentication <svg viewBox="0 0 24 24" aria-hidden="true"><path d="M12 2 4.5 5v6.2c0 5 3.1 8.7 7.5 10.8 4.4-2.1 7.5-5.8 7.5-10.8V5L12 2Zm0 2.2 5.5 2.2v4.8c0 3.8-2.1 6.8-5.5 8.6-3.4-1.8-5.5-4.8-5.5-8.6V6.4L12 4.2Z"/></svg></div>
                    <div class="form-heading"><p class="form-kicker">WELCOME BACK</p><h2>Sign in to your account</h2><p>Enter your login ID and password to continue.</p></div>

                    <div class="field-group">
                        <label for="TextBox1">Username / Login ID</label>
                        <div class="input-shell">
                            <svg viewBox="0 0 24 24" aria-hidden="true"><path d="M12 12a4.25 4.25 0 1 0 0-8.5A4.25 4.25 0 0 0 12 12Zm0-6.5a2.25 2.25 0 1 1 0 4.5 2.25 2.25 0 0 1 0-4.5Zm0 8c-4.6 0-8 2.3-8 5.5V21h16v-2c0-3.2-3.4-5.5-8-5.5Zm6 5.5H6c0-1.9 2.6-3.5 6-3.5s6 1.6 6 3.5Z"/></svg>
                            <asp:TextBox ID="TextBox1" runat="server" ClientIDMode="Static" placeholder="Enter your login ID" autocomplete="username" MaxLength="100" required="required" />
                        </div>
                    </div>

                    <div class="field-group password-group">
                        <label for="TextBox2">Password</label>
                        <div class="input-shell">
                            <svg viewBox="0 0 24 24" aria-hidden="true"><path d="M18 9h-1V7a5 5 0 0 0-10 0v2H6a2 2 0 0 0-2 2v9a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V9ZM9 7a3 3 0 0 1 6 0v2H9V7Zm9 13H6v-9h12v9Zm-6-2a2 2 0 1 0 0-4 2 2 0 0 0 0 4Z"/></svg>
                            <asp:TextBox ID="TextBox2" runat="server" ClientIDMode="Static" TextMode="Password" placeholder="Enter your password" autocomplete="current-password" required="required" />
                            <button type="button" id="passwordToggle" class="password-toggle" aria-label="Show password" aria-controls="TextBox2" aria-pressed="false">
                                <svg class="eye-open" viewBox="0 0 24 24" aria-hidden="true"><path d="M12 5c5.3 0 9.3 4.1 10.5 7-1.2 2.9-5.2 7-10.5 7S2.7 14.9 1.5 12C2.7 9.1 6.7 5 12 5Zm0 2C8.4 7 5.4 9.5 3.7 12c1.7 2.5 4.7 5 8.3 5s6.6-2.5 8.3-5C18.6 9.5 15.6 7 12 7Zm0 1.5a3.5 3.5 0 1 1 0 7 3.5 3.5 0 0 1 0-7Zm0 2a1.5 1.5 0 1 0 0 3 1.5 1.5 0 0 0 0-3Z"/></svg>
                                <svg class="eye-closed" viewBox="0 0 24 24" aria-hidden="true"><path d="m3.4 2 18.6 18.6-1.4 1.4-3.1-3.1A11.6 11.6 0 0 1 12 20C6.7 20 2.7 15.9 1.5 13a15 15 0 0 1 3.3-4.7L2 3.4 3.4 2ZM6.2 9.7A13 13 0 0 0 3.7 13c1.7 2.5 4.7 5 8.3 5 1.4 0 2.7-.4 3.9-1l-2.1-2.1a3.5 3.5 0 0 1-4.7-4.7L6.2 9.7ZM12 6c5.3 0 9.3 4.1 10.5 7a14.5 14.5 0 0 1-2.8 4.2l-1.4-1.4a13 13 0 0 0 2-2.8c-1.7-2.5-4.7-5-8.3-5-.8 0-1.7.1-2.5.4L7.9 6.8C9.2 6.3 10.6 6 12 6Z"/></svg>
                            </button>
                        </div>
                    </div>

                    <asp:Button ID="Button1" runat="server" Text="Sign In" CssClass="sign-in-button" OnClick="Button1_Click" />
                    <p class="account-help">Need an account? <a href="UserSignup.aspx">Sign up</a></p>
                    <div class="card-divider"></div>
                    <p class="support-note"><svg viewBox="0 0 24 24" aria-hidden="true"><path d="M12 2a9 9 0 0 0-9 9v6a3 3 0 0 0 3 3h2v-8H5v-1a7 7 0 0 1 14 0v1h-3v8h2a3 3 0 0 0 3-3v-6a9 9 0 0 0-9-9Z"/></svg> For account assistance, contact the SLCG IT Department.</p>
                </div>
                <footer class="login-footer"><span>SRI LANKA COAST GUARD &nbsp;&middot;&nbsp; INTERNAL TECHNOLOGY PLATFORM</span><span>v<%= typeof(CG_Dashboard.UserLogin).Assembly.GetName().Version.ToString() %></span></footer>
            </section>
        </main>
    </form>
</body>
</html>
