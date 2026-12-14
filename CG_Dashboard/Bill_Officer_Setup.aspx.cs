using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CG_Dashboard
{
    public partial class Bill_Officer_Setup : Page
    {
        private static string ConnStr => BillDatabase.ConnectionString;

        private string CurrentActor => Convert.ToString(Session["Login_ID"] ?? Session["NIC_Number"] ?? "system");

        private string SelectedRole
        {
            get { return Convert.ToString(ViewState["SelectedRole"] ?? string.Empty); }
            set { ViewState["SelectedRole"] = value ?? string.Empty; }
        }

        private int? SelectedApprovalLevel
        {
            get { return ViewState["SelectedApprovalLevel"] as int?; }
            set { ViewState["SelectedApprovalLevel"] = value; }
        }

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

            BillDatabase.EnsureSchema();

            if (!IsPostBack)
            {
                string station = BarDatabaseHelper.GetCurrentOperatorStation();
                bool hasValidStation = !string.IsNullOrWhiteSpace(station) &&
                                       !station.Equals("Not Assigned", StringComparison.OrdinalIgnoreCase);
                lblCurrentStation.Text = hasValidStation ? station : "UNASSIGNED / INVALID";

                LoadCandidateOfficers(string.Empty);
                BindDesignatedOfficers();
                SyncWizardState();
            }
        }

        private int GetConfiguredApprovalLevels()
        {
            DataTable dt = QueryTable("SELECT TOP 1 TotalLevels FROM dbo.Bill_Approval_Config WHERE ConfigID = 1");
            if (dt.Rows.Count == 0 || dt.Rows[0]["TotalLevels"] == DBNull.Value)
                return 1;
            int levels = Convert.ToInt32(dt.Rows[0]["TotalLevels"]);
            return levels < 1 ? 1 : (levels > 5 ? 5 : levels);
        }

        private Dictionary<int, int> GetActiveApprovingLevelCounts()
        {
            DataTable dtLevelCounts = QueryTable(@"
SELECT ISNULL(ApprovalLevel, 1) AS ApprovalLevel, COUNT(*) AS Cnt
FROM dbo.Bill_Designated_Officers
WHERE OfficerRole = N'Approving' AND IsActive = 1
GROUP BY ISNULL(ApprovalLevel, 1)");
            var levelCountMap = new Dictionary<int, int>();
            foreach (DataRow lr in dtLevelCounts.Rows)
            {
                levelCountMap[Convert.ToInt32(lr["ApprovalLevel"])] = Convert.ToInt32(lr["Cnt"]);
            }
            return levelCountMap;
        }

        private void BindApprovalLevelChoices(int totalLevels)
        {
            int? selected = SelectedApprovalLevel;
            if (selected.HasValue && (selected.Value < 1 || selected.Value > totalLevels))
            {
                SelectedApprovalLevel = null;
                selected = null;
            }

            var counts = GetActiveApprovingLevelCounts();
            var items = new List<object>();
            for (int lvl = 1; lvl <= totalLevels; lvl++)
            {
                items.Add(new
                {
                    Level = lvl,
                    DisplayText = GetLevelDisplayName(lvl, totalLevels),
                    ActiveCount = counts.ContainsKey(lvl) ? counts[lvl] : 0,
                    IsSelected = selected.HasValue && selected.Value == lvl
                });
            }

            rptApprovalLevels.DataSource = items;
            rptApprovalLevels.DataBind();
        }

        private static string GetLevelDisplayName(int level, int totalLevels)
        {
            string ordinal;
            switch (level)
            {
                case 1: ordinal = "First Level"; break;
                case 2: ordinal = "Second Level"; break;
                case 3: ordinal = "Third Level"; break;
                case 4: ordinal = "Fourth Level"; break;
                case 5: ordinal = "Fifth Level"; break;
                default: ordinal = "Level " + level; break;
            }
            string suffix = level == totalLevels ? "Final Approval" : ordinal;
            return totalLevels == 1
                ? "Level 1 (" + ordinal + " / Final)"
                : "Level " + level + " (" + (level == totalLevels ? ordinal + " / Final" : suffix) + ")";
        }

        private void SyncWizardState()
        {
            SyncWizardState(GetConfiguredApprovalLevels());
        }

        private void SyncWizardState(int totalLevels)
        {
            string role = SelectedRole;
            bool isCertifying = string.Equals(role, "Certifying", StringComparison.OrdinalIgnoreCase);
            bool isApproving = string.Equals(role, "Approving", StringComparison.OrdinalIgnoreCase);

            lnkSelectCertifying.CssClass = isCertifying ? "role-choice-card active" : "role-choice-card";
            lnkSelectApproving.CssClass = isApproving ? "role-choice-card active" : "role-choice-card";

            BindApprovalLevelChoices(totalLevels);

            if (!isCertifying && !isApproving)
            {
                pnlRolePrompt.Visible = true;
                pnlApprovalLevelSelect.Visible = false;
                pnlOfficerAllocate.Visible = false;
                return;
            }

            pnlRolePrompt.Visible = false;

            if (isCertifying)
            {
                pnlApprovalLevelSelect.Visible = false;
                pnlOfficerAllocate.Visible = true;
                litAllocateStepNo.Text = "STEP 2";
                litAllocateStepTitle.Text = "Allocate Certifying Officer";
                btnAssignOfficer.Text = "Assign as Certifying Officer";
                return;
            }

            pnlApprovalLevelSelect.Visible = true;
            int? level = SelectedApprovalLevel;
            bool hasLevel = level.HasValue && level.Value >= 1 && level.Value <= totalLevels;
            pnlLevelPrompt.Visible = !hasLevel;
            pnlOfficerAllocate.Visible = hasLevel;

            if (hasLevel)
            {
                litAllocateStepNo.Text = "STEP 3";
                litAllocateStepTitle.Text = string.Format("Allocate Level {0} Approving Officer", level.Value);
                btnAssignOfficer.Text = string.Format("Assign to Approval Level {0}", level.Value);
            }
        }

        protected void lnkSelectCertifying_Click(object sender, EventArgs e)
        {
            SelectedRole = "Certifying";
            SelectedApprovalLevel = null;
            SyncWizardState();
        }

        protected void lnkSelectApproving_Click(object sender, EventArgs e)
        {
            SelectedRole = "Approving";
            SyncWizardState();
        }

        protected void rptApprovalLevels_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName != "SelectLevel") return;

            int level;
            int totalLevels = GetConfiguredApprovalLevels();
            if (int.TryParse(Convert.ToString(e.CommandArgument), out level) && level >= 1 && level <= totalLevels)
            {
                SelectedRole = "Approving";
                SelectedApprovalLevel = level;
                SyncWizardState(totalLevels);
            }
        }

        private DataTable QueryTable(string sql, params SqlParameter[] parameters)
        {
            using (var con = BillDatabase.CreateConnection())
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

            DataTable dt = BillDatabase.QuerySharedUsers(@"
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

            string roleSel = SelectedRole;
            if (roleSel != "Certifying" && roleSel != "Approving")
            {
                ShowStatus("Please select Certify Bill or Grant Approval first.", false);
                SyncWizardState();
                return;
            }

            int totalLevels = GetConfiguredApprovalLevels();
            int approvalLevel = 1;
            if (roleSel == "Approving")
            {
                if (!SelectedApprovalLevel.HasValue || SelectedApprovalLevel.Value < 1 || SelectedApprovalLevel.Value > totalLevels)
                {
                    ShowStatus("Please select an approval level before allocating an officer.", false);
                    SyncWizardState(totalLevels);
                    return;
                }
                approvalLevel = SelectedApprovalLevel.Value;
            }

            string nic = ddlCandidateOfficers.SelectedValue;
            if (string.IsNullOrWhiteSpace(nic))
            {
                ShowStatus("Please select an officer to assign.", false);
                return;
            }

            DataTable dt = BillDatabase.QuerySharedUsers(@"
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

            string[] rolesToAssign = new[] { roleSel };

            using (var con = BillDatabase.CreateConnection())
            {
                con.Open();
                foreach (string role in rolesToAssign)
                {
                    using (var cmd = new SqlCommand(@"
IF EXISTS (SELECT 1 FROM dbo.Bill_Designated_Officers WHERE OfficerNIC = @nic AND OfficerRole = @role)
    UPDATE dbo.Bill_Designated_Officers
    SET OfficerName = @name, OfficialNo = @offNo, LoginID = @login, ApprovalLevel = @level, IsActive = 1, AssignedBy = @actor, AssignedDate = GETDATE()
    WHERE OfficerNIC = @nic AND OfficerRole = @role
ELSE
    INSERT INTO dbo.Bill_Designated_Officers (OfficerNIC, OfficerRole, OfficerName, OfficialNo, LoginID, ApprovalLevel, IsActive, AssignedBy)
    VALUES (@nic, @role, @name, @offNo, @login, @level, 1, @actor);", con))
                    {
                        cmd.Parameters.AddWithValue("@nic", nic);
                        cmd.Parameters.AddWithValue("@role", role);
                        cmd.Parameters.AddWithValue("@name", name);
                        cmd.Parameters.AddWithValue("@offNo", string.IsNullOrEmpty(offNo) ? (object)DBNull.Value : offNo);
                        cmd.Parameters.AddWithValue("@login", string.IsNullOrEmpty(loginId) ? (object)DBNull.Value : loginId);
                        cmd.Parameters.AddWithValue("@level", approvalLevel);
                        cmd.Parameters.AddWithValue("@actor", CurrentActor);
                        cmd.ExecuteNonQuery();
                    }
                }
            }

            ddlCandidateOfficers.SelectedIndex = 0;
            BindDesignatedOfficers();
            SyncWizardState(totalLevels);
            string roleDesc = roleSel == "Approving"
                ? string.Format("Approving Officer (Level {0})", approvalLevel)
                : "Certifying Officer";
            ShowStatus(string.Format("Assigned {0} ({1}) as {2}.", name, offNo, roleDesc), true);
        }

        private void BindDesignatedOfficers()
        {
            int totalLevels = GetConfiguredApprovalLevels();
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

            var levelCountMap = GetActiveApprovingLevelCounts();

            var breakdownParts = new List<string>();
            for (int lvl = 1; lvl <= totalLevels; lvl++)
            {
                int cnt = levelCountMap.ContainsKey(lvl) ? levelCountMap[lvl] : 0;
                breakdownParts.Add("L" + lvl + ": " + cnt);
            }
            lblApprovalLevelBreakdown.Text = string.Format("Configured: {0} Level(s) ({1})", totalLevels, string.Join(" | ", breakdownParts));

            string roleFilter = ddlRoleFilter.SelectedValue ?? "All";
            DataTable dt = QueryTable(@"
SELECT OfficerAssignID, OfficerRole, ISNULL(ApprovalLevel, 1) AS ApprovalLevel,
       ISNULL(OfficialNo, OfficerNIC) AS OfficialNo,
       OfficerName, ISNULL(LoginID, '-') AS LoginID, IsActive
FROM dbo.Bill_Designated_Officers
WHERE (@role = N'All' OR OfficerRole = @role)
ORDER BY OfficerRole, ISNULL(ApprovalLevel, 1), OfficerName",
                new SqlParameter("@role", roleFilter));
            gvDesignatedOfficers.DataSource = dt;
            gvDesignatedOfficers.DataBind();
        }

        protected void ddlRoleFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindDesignatedOfficers();
            SyncWizardState();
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

            using (var con = BillDatabase.CreateConnection())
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
                    using (var cmd = new SqlCommand("UPDATE dbo.Bill_Designated_Officers SET IsActive = 0 WHERE OfficerAssignID = @id", con))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                    ShowStatus("Officer assignment deactivated; history retained.", true);
                }
            }

            BindDesignatedOfficers();
            SyncWizardState();
        }
    }
}
