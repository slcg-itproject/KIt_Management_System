<%@ Control Language="C#" %>
<script runat="server">
    protected string SessionText(string key)
    {
        return Server.HtmlEncode(Convert.ToString(Session[key]));
    }

    protected bool HasSessionText(string key)
    {
        return !string.IsNullOrWhiteSpace(Convert.ToString(Session[key]));
    }

    protected void Logout_Click(object sender, EventArgs e)
    {
        Session.Clear();
        Session.Abandon();
        if (Request.Cookies["ASP.NET_SessionId"] != null)
            Response.Cookies["ASP.NET_SessionId"].Expires = DateTime.Now.AddDays(-1);
        Response.Redirect("~/Home.aspx");
    }
</script>
<header class="slcg-review-header">
    <a class="slcg-review-brand" href="Home.aspx"><img src="imgs/slcg-crest.png" alt="Sri Lanka Coast Guard crest" /><span><strong>SRI LANKA COAST GUARD</strong><small>INTERNAL TECHNOLOGY PLATFORM</small></span></a>
    <div class="slcg-review-actions"><a href="Home.aspx">Home</a><asp:LinkButton ID="LogoutButton" runat="server" OnClick="Logout_Click" Text="Logout" /></div>
</header>
<% if (HasSessionText("NIC_Number") || HasSessionText("User_type")) { %>
<div class="slcg-review-session" aria-label="Current session information">
    <% if (HasSessionText("Name_with_Initials")) { %><span><b>Name</b> <%= SessionText("Name_with_Initials") %></span><% } %>
    <% if (HasSessionText("Login_ID")) { %><span><b>Login ID</b> <%= SessionText("Login_ID") %></span><% } %>
    <% if (HasSessionText("NIC_Number")) { %><span><b>NIC Number</b> <%= SessionText("NIC_Number") %></span><% } %>
    <% if (HasSessionText("User_type")) { %><span><b>User type</b> <%= SessionText("User_type") %></span><% } %>
    <% if (HasSessionText("Clearance_level")) { %><span><b>Clearance level</b> <%= SessionText("Clearance_level") %></span><% } %>
    <% if (HasSessionText("U_Status")) { %><span><b>U Status</b> <%= SessionText("U_Status") %></span><% } %>
    <% if (HasSessionText("Station")) { %><span><b>Present station</b> <%= SessionText("Station") %></span><% } %>
    <% if (HasSessionText("BASE")) { %><span><b>Base</b> <%= SessionText("BASE") %></span><% } %>
</div>
<% } %>
