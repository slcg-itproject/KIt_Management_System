using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CG_Dashboard
{
    public partial class Bill_Officer_Setup : Page
    {
        private static string ConnStr => ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;

        private string CurrentActor => Convert.ToString(Session["Login_ID"] ?? Session["NIC_Number"] ?? "system");

        protected void Page_Load(object sender, EventArgs e)
        {
            string nic = Session["NIC_Number"] as string;
            if (string.IsNullOrEmpty(nic) || !PermissionManager.IsAccountActive(nic))
            {
                Response.Redirect("~/UserLogin.aspx");
                return;
            }

            if (!AccessControlService.HasAccess("Bill_Officer_Setup.aspx"))
            {
                Response.Redirect("~/AccessDenied.aspx");
                return;
            }

            EnsureDesignatedOfficersTable();

            if (!IsPostBack)
            {
                string station = BarDatabaseHelper.GetCurrentOperatorStation();
                bool hasValidStation = !string.IsNullOrWhiteSpace(station) &&
                                       !station.Equals("Not Assigned", StringComparison.OrdinalIgnoreCase);
                lblCurrentStation.Text = hasValidStation ? station : "UNASSIGNED / INVALID";

                LoadCandidateOfficers(string.Empty);
                BindDesignatedOfficers();
            }
        }

        private void EnsureDesignatedOfficersTable()
        {
            using (var con = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(@"
IF OBJECT_ID('dbo.Bill_Designated_Officers', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Bill_Designated_Officers (
        OfficerAssignID INT IDENTITY(1,1) PRIMARY KEY,
        OfficerNIC NVARCHAR(50) NOT NULL,
        OfficerRole NVARCHAR(50) NOT NULL,
        OfficerName NVARCHAR(200) NOT NULL,
        OfficialNo NVARCHAR(60) NULL,
        RankRate NVARCHAR(80) NULL,
        LoginID NVARCHAR(100) NULL,
        IsActive BIT NOT NULL CONSTRAINT DF_Bill_DesigOff_Active DEFAULT (1),
        AssignedBy NVARCHAR(100) NULL,
        AssignedDate DATETIME NOT NULL CONSTRAINT DF_Bill_DesigOff_Date DEFAULT (GETDATE()),
        CONSTRAINT UQ_Bill_DesigOff_NIC_Role UNIQUE (OfficerNIC, OfficerRole)
    );
END;", con))
            {
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private DataTable QueryTable(string sql, params SqlParameter[] parameters)
        {
            using (var con = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(sql, con))
            {
                if (parameters != null && parameters.Length > 0)
                    cmd.Parameters.AddRange(parameters);
                using (var da = new SqlDataAdapter(cmd))
                {
                    var dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }

        private void ShowStatus(string message, bool isSuccess)
        {
            pnlStatus.Visible = true;
            pnlStatus.CssClass = isSuccess ? "alert alert-success shadow-sm mb-3" : "alert alert-danger shadow-sm mb-3";
            lblStatus.Text = Server.HtmlEncode(message);
        }

        private void LoadCandidateOfficers(string search)
        {
            ddlCandidateOfficers.Items.Clear();
            string term = (search ?? string.Empty).Trim();

            DataTable dt = QueryTable(@"
SELECT TOP 100
    m.NIC_Number,
    LTRIM(RTRIM(ISNULL(m.Login_ID, ''))) AS Login_ID,
    LTRIM(RTRIM(COALESCE(NULLIF(m.SLCG_Official_Number, ''), NULLIF(m.NAVY_Official_Number, ''), ''))) AS OfficialNo,
    LTRIM(RTRIM(COALESCE(NULLIF(m.Name_with_Initials, ''), LTRIM(RTRIM(ISNULL(m.Initials,'') + ' ' + ISNULL(m.SurName,'')))))) AS FullName
FROM dbo.Member_Sign_Up m
WHERE m.U_Status = 'Active'
  AND (@q = N'' OR m.Name_with_Initials LIKE N'%' + @q + N'%'
       OR m.SurName LIKE N'%' + @q + N'%'
       OR m.Login_ID LIKE N'%' + @q + N'%'
       OR m.NIC_Number LIKE N'%' + @q + N'%'
       OR m.NAVY_Official_Number LIKE N'%' + @q + N'%'
       OR m.SLCG_Official_Number LIKE N'%' + @q + N'%')
ORDER BY FullName",
                new SqlParameter("@q", term));

            ddlCandidateOfficers.Items.Add(new ListItem("-- Select Officer --", ""));
            foreach (DataRow row in dt.Rows)
            {
                string nic = Convert.ToString(row["NIC_Number"]).Trim();
                string offNo = Convert.ToString(row["OfficialNo"]).Trim();
                string name = Convert.ToString(row["FullName"]).Trim();
                string login = Convert.ToString(row["Login_ID"]).Trim();
                string text = string.Format("{0} ({1} | {2})",
                    name, string.IsNullOrEmpty(offNo) ? nic : offNo, login);
                ddlCandidateOfficers.Items.Add(new ListItem(text, nic));
            }
        }

        protected void btnSearchOfficer_Click(object sender, EventArgs e)
        {
            LoadCandidateOfficers(txtSearchOfficer.Text);
        }

        protected void btnShowAllOfficers_Click(object sender, EventArgs e)
        {
            txtSearchOfficer.Text = string.Empty;
            LoadCandidateOfficers(string.Empty);
        }

        protected void btnAssignOfficer_Click(object sender, EventArgs e)
        {
            if (!AccessControlService.HasActions("Bill_Officer_Setup.aspx"))
            {
                ShowStatus("You have read-only access to Bill Officers Setup.", false);
                return;
            }

            string nic = ddlCandidateOfficers.SelectedValue;
            if (string.IsNullOrWhiteSpace(nic))
            {
                ShowStatus("Please select an officer to assign.", false);
                return;
            }

            DataTable dt = QueryTable(@"
SELECT TOP 1
    m.NIC_Number,
    LTRIM(RTRIM(ISNULL(m.Login_ID, ''))) AS Login_ID,
    LTRIM(RTRIM(COALESCE(NULLIF(m.SLCG_Official_Number, ''), NULLIF(m.NAVY_Official_Number, ''), ''))) AS OfficialNo,
    LTRIM(RTRIM(COALESCE(NULLIF(m.Name_with_Initials, ''), LTRIM(RTRIM(ISNULL(m.Initials,'') + ' ' + ISNULL(m.SurName,'')))))) AS FullName
FROM dbo.Member_Sign_Up m
WHERE m.NIC_Number = @nic AND m.U_Status = 'Active'", new SqlParameter("@nic", nic));

            if (dt.Rows.Count == 0)
            {
                ShowStatus("Selected officer was not found or is not active.", false);
                return;
            }

            string name = Convert.ToString(dt.Rows[0]["FullName"]).Trim();
            string offNo = Convert.ToString(dt.Rows[0]["OfficialNo"]).Trim();
            string loginId = Convert.ToString(dt.Rows[0]["Login_ID"]).Trim();
            string roleSel = ddlOfficerRole.SelectedValue;

            string[] rolesToAssign = roleSel == "Both" ? new[] { "Certifying", "Approving" } : new[] { roleSel };

            using (var con = new SqlConnection(ConnStr))
            {
                con.Open();
                foreach (string role in rolesToAssign)
                {
                    using (var cmd = new SqlCommand(@"
IF EXISTS (SELECT 1 FROM dbo.Bill_Designated_Officers WHERE OfficerNIC = @nic AND OfficerRole = @role)
    UPDATE dbo.Bill_Designated_Officers
    SET OfficerName = @name, OfficialNo = @offNo, LoginID = @login, IsActive = 1, AssignedBy = @actor, AssignedDate = GETDATE()
    WHERE OfficerNIC = @nic AND OfficerRole = @role
ELSE
    INSERT INTO dbo.Bill_Designated_Officers (OfficerNIC, OfficerRole, OfficerName, OfficialNo, LoginID, IsActive, AssignedBy)
    VALUES (@nic, @role, @name, @offNo, @login, 1, @actor);", con))
                    {
                        cmd.Parameters.AddWithValue("@nic", nic);
                        cmd.Parameters.AddWithValue("@role", role);
                        cmd.Parameters.AddWithValue("@name", name);
                        cmd.Parameters.AddWithValue("@offNo", string.IsNullOrEmpty(offNo) ? (object)DBNull.Value : offNo);
                        cmd.Parameters.AddWithValue("@login", string.IsNullOrEmpty(loginId) ? (object)DBNull.Value : loginId);
                        cmd.Parameters.AddWithValue("@actor", CurrentActor);
                        cmd.ExecuteNonQuery();
                    }
                }
            }

            BindDesignatedOfficers();
            ShowStatus(string.Format("Assigned {0} ({1}) as {2}.", name, offNo, roleSel), true);
        }

        private void BindDesignatedOfficers()
        {
            DataTable counts = QueryTable(@"
SELECT
    SUM(CASE WHEN OfficerRole = 'Certifying' AND IsActive = 1 THEN 1 ELSE 0 END) AS CertCount,
    SUM(CASE WHEN OfficerRole = 'Approving' AND IsActive = 1 THEN 1 ELSE 0 END) AS AppCount
FROM dbo.Bill_Designated_Officers");
            if (counts.Rows.Count > 0)
            {
                lblCertifyingCount.Text = counts.Rows[0]["CertCount"] == DBNull.Value ? "0" : Convert.ToString(counts.Rows[0]["CertCount"]);
                lblApprovingCount.Text = counts.Rows[0]["AppCount"] == DBNull.Value ? "0" : Convert.ToString(counts.Rows[0]["AppCount"]);
            }

            string roleFilter = ddlRoleFilter.SelectedValue ?? "All";
            DataTable dt = QueryTable(@"
SELECT OfficerAssignID, OfficerRole, ISNULL(OfficialNo, OfficerNIC) AS OfficialNo,
       OfficerName, ISNULL(LoginID, '-') AS LoginID, IsActive
FROM dbo.Bill_Designated_Officers
WHERE (@role = N'All' OR OfficerRole = @role)
ORDER BY OfficerRole, OfficerName",
                new SqlParameter("@role", roleFilter));
            gvDesignatedOfficers.DataSource = dt;
            gvDesignatedOfficers.DataBind();
        }

        protected void ddlRoleFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindDesignatedOfficers();
        }

        protected void gvDesignatedOfficers_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (!AccessControlService.HasActions("Bill_Officer_Setup.aspx"))
            {
                ShowStatus("You have read-only access to Bill Officers Setup.", false);
                return;
            }

            int id;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out id)) return;

            using (var con = new SqlConnection(ConnStr))
            {
                con.Open();
                if (e.CommandName == "ToggleOfficer")
                {
                    using (var cmd = new SqlCommand("UPDATE dbo.Bill_Designated_Officers SET IsActive = CASE WHEN IsActive = 1 THEN 0 ELSE 1 END WHERE OfficerAssignID = @id", con))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                    ShowStatus("Officer status updated.", true);
                }
                else if (e.CommandName == "RemoveOfficer")
                {
                    using (var cmd = new SqlCommand("DELETE FROM dbo.Bill_Designated_Officers WHERE OfficerAssignID = @id", con))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                    ShowStatus("Officer assignment removed.", true);
                }
            }

            BindDesignatedOfficers();
        }
    }
}
