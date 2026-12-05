$ErrorActionPreference = 'Stop'
$source = (Resolve-Path 'CG_Dashboard').Path
$target = Join-Path (Resolve-Path 'tests').Path 'site-staging'
if (Test-Path $target) { throw 'Staging site already exists; refusing to overwrite it.' }
New-Item -ItemType Directory -Path $target | Out-Null
New-Item -ItemType Directory -Path (Join-Path $target 'bin') | Out-Null
foreach ($file in @('Global.asax','Site1.Master','Web.config','Bar_Item_Management.aspx',
                    'Bar_Purchase_Management.aspx','Bar_Purchase_Approval.aspx',
                    'Bar_POS_Sales.aspx','Inbox.aspx','Stock_Authorization_Management.aspx',
                    'Stock_Authorization_Dashboard.aspx','Officer_Bar_Stock_Authorization.aspx',
                    'Senior_Sailors_Bar_Stock_Authorization.aspx','Bar_Reports.aspx')) {
    Copy-Item (Join-Path $source $file) (Join-Path $target $file)
}
Get-ChildItem (Join-Path $source 'bin') -File | Where-Object {
    $_.Extension -in @('.dll','.pdb')
} | Copy-Item -Destination (Join-Path $target 'bin')
Copy-Item (Join-Path $source 'bin\roslyn') (Join-Path $target 'bin\roslyn') -Recurse
[xml]$web = Get-Content (Join-Path $target 'Web.config')
foreach ($entry in $web.configuration.connectionStrings.add) {
    $database = switch ($entry.name) {
        'OfficersBar' { 'OfficersBarDB' }
        'SeniorSailorsBar' { 'SeniorSailorsBarDB' }
        'CGDash' { 'CG_Dashboard' }
        'CGHRMS' { 'SLCG_HRMS' }
        default { $null }
    }
    if ($database) {
        $entry.connectionString = "Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=$database;Integrated Security=True;Encrypt=False"
    }
}
$web.Save((Join-Path $target 'Web.config'))
@'
<%@ Page Language="C#" %>
<script runat="server">
protected void Page_Load(object sender, EventArgs e) {
    string user = Request.QueryString["user"];
    if (user != "TEST-NO" && user != "TEST-OTHER" && user != "TEST-APP" && user != "TEST-APP2" && user != "TEST-SUB" && user != "TEST-ADMIN" && user != "882403211v")
        throw new System.InvalidOperationException("Unknown test user");
    Session["NIC_Number"] = user;
    Session["User_type"] = user == "TEST-ADMIN" || user == "882403211v" ? "Admin" : "User";
    Session["Login_ID"] = user;
    Session["Station"] = "SLCG ROHANA";
    Session["Bar_System_Mode"] = Request.QueryString["bar"] == "SeniorSailors" ? "SeniorSailors" : "Officers";
    if (Request.QueryString["ticket"] == "1")
        CG_Dashboard.PermissionManager.IssueDirectiveTemporaryTicket(user,
            "/Bar_Purchase_Approval.aspx", "TEST-RECORD", "BAR-O-TEST");
    Response.Write("Test session: " + Server.HtmlEncode(user));
}
</script>
'@ | Set-Content (Join-Path $target 'Home.aspx')
Write-Output "Staged isolated Web Forms site at $target"
