using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CG_Dashboard
{
    public partial class Bill_Approval : Page
    {
        private static string ConnStr => BillDatabase.ConnectionString;

        private string CurrentActor => Convert.ToString(Session["Login_ID"] ?? Session["NIC_Number"] ?? "system");

        protected void Page_Load(object sender, EventArgs e)
        {
            string nic = Session["NIC_Number"] as string;
            if (string.IsNullOrEmpty(nic) || !PermissionManager.IsAccountActive(nic))
            {
                Response.Redirect("~/UserLogin.aspx");
                return;
            }

            if (!AccessControlService.HasAccess("Bill_Approval.aspx"))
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

                bool canSetupOfficers = PermissionManager.CanAccessUrlForCurrentUser("Bill_Officer_Setup.aspx");
                lnkBannerOfficerSetup.Visible = canSetupOfficers;

                LoadApprovingOfficersBanner();
                BindQueue();
                BindApprovalHistory();
            }
        }

        protected override void OnPreRender(EventArgs e)
        {
            base.OnPreRender(e);
            BindPendingNotificationBell();
        }

        private void BindPendingNotificationBell()
        {
            try
            {
                DataTable dtPending = QueryApprovalBatches(
                    "WHERE ISNULL(h.ApprovalStatus, N'Pending') = N'Pending'",
                    "ORDER BY h.PaymentBatchID DESC");

                int totalPending = dtPending == null ? 0 : dtPending.Rows.Count;
                int actionCount = totalPending;

                bool isAdmin;
                int? assignedLevel;
                string actorName, reason;
                bool hasAuth = GetCurrentUserApprovalAuthority(out isAdmin, out assignedLevel, out actorName, out reason);
                if (hasAuth && !isAdmin && assignedLevel.HasValue && dtPending != null)
                {
                    int myLevelCount = 0;
                    foreach (DataRow r in dtPending.Rows)
                    {
                        if (Convert.ToInt32(r["CurrentApprovalLevel"]) == assignedLevel.Value)
                            myLevelCount++;
                    }
                    actionCount = myLevelCount;
                    lblBillNotifSummary.Text = string.Format("{0} at Level {1} / {2} total", myLevelCount, assignedLevel.Value, totalPending);
                }
                else
                {
                    lblBillNotifSummary.Text = totalPending + " Pending";
                }

                lblBillNotifBadge.Text = actionCount.ToString();
                lblBillNotifBadge.CssClass = actionCount > 0
                    ? "badge badge-danger badge-pill bill-notif-badge"
                    : "badge badge-secondary badge-pill bill-notif-badge";

                if (dtPending != null && totalPending > 0)
                {
                    DataTable topRows = dtPending.Clone();
                    int limit = Math.Min(8, dtPending.Rows.Count);
                    for (int i = 0; i < limit; i++)
                        topRows.ImportRow(dtPending.Rows[i]);

                    rptBillNotifItems.DataSource = topRows;
                    rptBillNotifItems.DataBind();
                    pnlBillNotifEmpty.Visible = false;
                }
                else
                {
                    rptBillNotifItems.DataSource = null;
                    rptBillNotifItems.DataBind();
                    pnlBillNotifEmpty.Visible = true;
                }
            }
            catch
            {
                lblBillNotifBadge.Text = "0";
                lblBillNotifBadge.CssClass = "badge badge-secondary badge-pill bill-notif-badge";
                lblBillNotifSummary.Text = "0 Pending";
                pnlBillNotifEmpty.Visible = true;
            }
        }

        protected void rptBillNotifItems_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int batchId;
            if (e.CommandName == "ReviewBatch" && int.TryParse(Convert.ToString(e.CommandArgument), out batchId))
            {
                LoadReviewPanel(batchId);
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

        private bool GetCurrentUserApprovalAuthority(out bool isAdmin, out int? assignedLevel, out string actorDisplayName, out string reason)
        {
            actorDisplayName = CurrentActor;
            if (AccessControlService.IsAdministratorForCurrentUser())
            {
                isAdmin = true;
                assignedLevel = null;
                reason = "System Administrator (All Levels)";
                return true;
            }

            isAdmin = false;
            assignedLevel = null;
            string nic = Convert.ToString(Session["NIC_Number"] ?? "").Trim();
            if (!string.IsNullOrEmpty(nic))
            {
                DataTable dt = QueryTable(@"
SELECT TOP 1 ISNULL(ApprovalLevel, 1) AS ApprovalLevel,
       LTRIM(RTRIM(ISNULL(NULLIF(LTRIM(RTRIM(RankRate)), '') + ' ', '') + LTRIM(RTRIM(OfficerName)))) AS OfficerDisplay
FROM dbo.Bill_Designated_Officers
WHERE OfficerNIC = @nic AND OfficerRole = N'Approving' AND IsActive = 1",
                    new SqlParameter("@nic", nic));
                if (dt.Rows.Count > 0)
                {
                    assignedLevel = Convert.ToInt32(dt.Rows[0]["ApprovalLevel"]);
                    string disp = Convert.ToString(dt.Rows[0]["OfficerDisplay"]).Trim();
                    if (!string.IsNullOrEmpty(disp))
                        actorDisplayName = disp;
                    reason = "Level " + assignedLevel.Value + " Approving Officer";
                    return true;
                }
            }

            reason = "Only designated Approving Officers or Administrators can grant or reject bill approvals.";
            return false;
        }

        private bool IsCurrentUserAuthorizedForLevel(int targetLevel, out string actorDisplayName, out string reason)
        {
            bool isAdmin;
            int? assignedLevel;
            if (!GetCurrentUserApprovalAuthority(out isAdmin, out assignedLevel, out actorDisplayName, out reason))
                return false;

            if (isAdmin)
            {
                reason = "System Administrator (Level " + targetLevel + ")";
                return true;
            }

            if (assignedLevel.HasValue && assignedLevel.Value == targetLevel)
            {
                reason = "Level " + targetLevel + " Approving Officer";
                return true;
            }

            reason = string.Format("This payment batch is waiting for Level {0} approval. You are authorized for Level {1}.",
                targetLevel, assignedLevel.HasValue ? assignedLevel.Value : 0);
            return false;
        }

        private void LoadApprovingOfficersBanner()
        {
            int totalLevels = GetConfiguredApprovalLevels();
            DataTable dtApprovers = QueryTable(@"
SELECT ISNULL(ApprovalLevel, 1) AS ApprovalLevel,
       LTRIM(RTRIM(
           ISNULL(NULLIF(LTRIM(RTRIM(RankRate)), '') + ' ', '')
           + LTRIM(RTRIM(OfficerName))
           + CASE WHEN NULLIF(LTRIM(RTRIM(OfficialNo)), '') IS NOT NULL
                  THEN ' (' + LTRIM(RTRIM(OfficialNo)) + ')'
                  ELSE '' END
       )) AS OfficerDisplay
FROM dbo.Bill_Designated_Officers
WHERE OfficerRole = N'Approving' AND IsActive = 1
ORDER BY ISNULL(ApprovalLevel, 1), OfficerName");

            if (dtApprovers.Rows.Count > 0)
            {
                var names = new List<string>();
                foreach (DataRow r in dtApprovers.Rows)
                {
                    string display = Convert.ToString(r["OfficerDisplay"]).Trim();
                    int lvl = Convert.ToInt32(r["ApprovalLevel"]);
                    if (!string.IsNullOrEmpty(display))
                        names.Add("<strong>Level " + lvl + ":</strong> " + Server.HtmlEncode(display));
                }
                lblDesignatedApprovers.Text = string.Format("<strong>Configured Levels: {0}</strong> &nbsp;|&nbsp; {1}",
                    totalLevels, string.Join(" &nbsp;|&nbsp; ", names));
                pnlApprovingOfficersBanner.CssClass = "alert alert-info shadow-sm mb-3 d-flex justify-content-between align-items-center flex-wrap";
            }
            else
            {
                lblDesignatedApprovers.Text = string.Format("<strong>Configured Levels: {0}</strong> &mdash; No designated Approving Officers assigned yet. Configure Certifying &amp; Approving Officers in Bill Officers Setup first.", totalLevels);
                pnlApprovingOfficersBanner.CssClass = "alert alert-warning shadow-sm mb-3 d-flex justify-content-between align-items-center flex-wrap";
            }

            bool isAdmin;
            int? assignedLevel;
            string actorName, authReason;
            bool canApprove = GetCurrentUserApprovalAuthority(out isAdmin, out assignedLevel, out actorName, out authReason);
            if (canApprove)
            {
                lblCurrentUserApproverStatus.Text = "Authorized: " + authReason;
                lblCurrentUserApproverStatus.CssClass = "badge badge-success px-3 py-2 mr-2";
            }
            else
            {
                lblCurrentUserApproverStatus.Text = "View Only (Not Designated Approving Officer)";
                lblCurrentUserApproverStatus.CssClass = "badge badge-secondary px-3 py-2 mr-2";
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

        protected string GetStatusBadgeClass(string status)
        {
            if (string.Equals(status, "Approved", StringComparison.OrdinalIgnoreCase))
                return "badge badge-success bg-success text-white";
            if (string.Equals(status, "Rejected", StringComparison.OrdinalIgnoreCase))
                return "badge badge-danger bg-danger text-white";
            return "badge badge-warning bg-warning text-dark";
        }

        private DataTable QueryApprovalBatches(string whereClause, string orderByClause, params SqlParameter[] parameters)
        {
            if (QueryTable("SELECT OBJECT_ID('dbo.Bill_Payment_Headers', 'U')").Rows[0][0] == DBNull.Value)
                return null;

            string sql = @"
SELECT h.PaymentBatchID, h.PaymentMode, ISNULL(h.MasterInvoiceNo, N'-') AS MasterInvoiceNo,
       t.TypeName, s.SubCategoryName,
       ISNULL(NULLIF(LTRIM(RTRIM(h.BillPeriod)), N''), CONVERT(VARCHAR(10), h.PaymentDate, 103)) AS BillPeriodDisplay,
       (SELECT COUNT(*) FROM dbo.Bill_Payment_Items i WHERE i.PaymentBatchID = h.PaymentBatchID) AS ItemCount,
       h.TotalPaymentDue, h.TotalNetCharge,
       ISNULL(h.CreatedBy, N'-') AS CreatedBy,
       ISNULL(h.ApprovalStatus, N'Pending') AS ApprovalStatus,
       ISNULL(h.CurrentApprovalLevel, 1) AS CurrentApprovalLevel,
       ISNULL(h.TotalApprovalLevels, 1) AS TotalApprovalLevels,
       CASE
           WHEN ISNULL(h.ApprovalStatus, N'Pending') = N'Approved' THEN
               CASE WHEN ISNULL(h.TotalApprovalLevels, 1) > 1
                    THEN N'Approved (' + CONVERT(NVARCHAR(10), ISNULL(h.TotalApprovalLevels, 1)) + N'/' + CONVERT(NVARCHAR(10), ISNULL(h.TotalApprovalLevels, 1)) + N')'
                    ELSE N'Approved' END
           WHEN ISNULL(h.ApprovalStatus, N'Pending') = N'Rejected' THEN
               CASE WHEN ISNULL(h.TotalApprovalLevels, 1) > 1
                    THEN N'Rejected (Level ' + CONVERT(NVARCHAR(10), ISNULL(h.CurrentApprovalLevel, 1)) + N' of ' + CONVERT(NVARCHAR(10), ISNULL(h.TotalApprovalLevels, 1)) + N')'
                    ELSE N'Rejected' END
           ELSE
               CASE WHEN ISNULL(h.TotalApprovalLevels, 1) > 1
                    THEN N'Pending (Level ' + CONVERT(NVARCHAR(10), ISNULL(h.CurrentApprovalLevel, 1)) + N' of ' + CONVERT(NVARCHAR(10), ISNULL(h.TotalApprovalLevels, 1)) + N')'
                    ELSE N'Pending' END
       END AS ApprovalStageDisplay,
       ISNULL(NULLIF(LTRIM(RTRIM(h.ApprovedBy)), N''), N'-') AS ApprovedByDisplay,
       h.ApprovedDate,
       ISNULL(NULLIF(LTRIM(RTRIM(h.ApprovalRemarks)), N''), N'-') AS ApprovalRemarksDisplay
FROM dbo.Bill_Payment_Headers h
INNER JOIN dbo.Bill_Types t ON h.BillTypeID = t.BillTypeID
INNER JOIN dbo.Bill_SubCategories s ON h.SubCategoryID = s.SubCategoryID
" + whereClause + @"
" + orderByClause;

            return QueryTable(sql, parameters);
        }

        private void BindQueue()
        {
            string statusFilter = ddlApprovalFilter.SelectedValue ?? "Pending";
            DataTable dt = QueryApprovalBatches(
                "WHERE (@status = N'All' OR ISNULL(h.ApprovalStatus, N'Pending') = @status)",
                "ORDER BY h.PaymentBatchID DESC",
                new SqlParameter("@status", statusFilter));
            gvApprovalQueue.DataSource = dt;
            gvApprovalQueue.DataBind();
        }

        private void BindApprovalHistory()
        {
            string decisionFilter = ddlHistoryFilter.SelectedValue ?? "All";
            DataTable dt = QueryApprovalBatches(
                @"WHERE (ISNULL(h.ApprovalStatus, N'Pending') IN (N'Approved', N'Rejected')
                     OR EXISTS (SELECT 1 FROM dbo.Bill_Payment_Approval_Steps st WHERE st.PaymentBatchID = h.PaymentBatchID))
                  AND (@decision = N'All' OR ISNULL(h.ApprovalStatus, N'Pending') = @decision)",
                "ORDER BY ISNULL(h.ApprovedDate, h.CreatedDate) DESC, h.PaymentBatchID DESC",
                new SqlParameter("@decision", decisionFilter));
            gvApprovalHistory.DataSource = dt;
            gvApprovalHistory.DataBind();
            lblHistoryCount.Text = dt == null ? "0" : dt.Rows.Count.ToString();
        }

        protected void ddlApprovalFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            pnlReviewDetail.Visible = false;
            BindQueue();
        }

        protected void ddlHistoryFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindApprovalHistory();
        }

        protected void gvApprovalQueue_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType != DataControlRowType.DataRow) return;
            e.Row.Attributes["data-app-row"] = "1";
            e.Row.Attributes["data-search"] = string.Join(" ",
                Convert.ToString(DataBinder.Eval(e.Row.DataItem, "MasterInvoiceNo")),
                Convert.ToString(DataBinder.Eval(e.Row.DataItem, "TypeName")),
                Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SubCategoryName")),
                Convert.ToString(DataBinder.Eval(e.Row.DataItem, "CreatedBy")),
                Convert.ToString(DataBinder.Eval(e.Row.DataItem, "ApprovalStatus")));
        }

        protected void gvApprovalQueue_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int batchId;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out batchId)) return;
            if (e.CommandName == "ReviewBatch")
                LoadReviewPanel(batchId);
        }

        protected void gvApprovalHistory_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType != DataControlRowType.DataRow) return;
            e.Row.Attributes["data-hist-row"] = "1";
            e.Row.Attributes["data-search"] = string.Join(" ",
                Convert.ToString(DataBinder.Eval(e.Row.DataItem, "PaymentBatchID")),
                Convert.ToString(DataBinder.Eval(e.Row.DataItem, "MasterInvoiceNo")),
                Convert.ToString(DataBinder.Eval(e.Row.DataItem, "TypeName")),
                Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SubCategoryName")),
                Convert.ToString(DataBinder.Eval(e.Row.DataItem, "CreatedBy")),
                Convert.ToString(DataBinder.Eval(e.Row.DataItem, "ApprovalStatus")),
                Convert.ToString(DataBinder.Eval(e.Row.DataItem, "ApprovedByDisplay")),
                Convert.ToString(DataBinder.Eval(e.Row.DataItem, "ApprovalRemarksDisplay")));
        }

        protected void gvApprovalHistory_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int batchId;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out batchId)) return;
            if (e.CommandName == "ReviewBatch")
                LoadReviewPanel(batchId);
        }

        private void LoadReviewPanel(int batchId)
        {
            DataTable hdr = QueryTable(@"
SELECT h.*, t.TypeName, s.SubCategoryName
FROM dbo.Bill_Payment_Headers h
INNER JOIN dbo.Bill_Types t ON h.BillTypeID = t.BillTypeID
INNER JOIN dbo.Bill_SubCategories s ON h.SubCategoryID = s.SubCategoryID
WHERE h.PaymentBatchID = @id", new SqlParameter("@id", batchId));
            if (hdr.Rows.Count == 0) return;

            DataRow hr = hdr.Rows[0];
            string fmt = Convert.ToString(hr["FormatType"]);
            string appStatus = Convert.ToString(hr["ApprovalStatus"]);
            int currentLevel = hr["CurrentApprovalLevel"] == DBNull.Value ? 1 : Convert.ToInt32(hr["CurrentApprovalLevel"]);
            int totalLevels = hr["TotalApprovalLevels"] == DBNull.Value ? 1 : Convert.ToInt32(hr["TotalApprovalLevels"]);
            hfReviewBatchId.Value = batchId.ToString();
            string levelSuffix = totalLevels > 1 ? string.Format(" | Level {0} of {1}", currentLevel, totalLevels) : string.Empty;
            lblReviewTitle.Text = string.Format("Payment #{0} | Invoice: {1} | {2} - {3} ({4}{5})",
                batchId, hr["MasterInvoiceNo"], hr["TypeName"], hr["SubCategoryName"], appStatus, levelSuffix);

            string itemSql;
            if (fmt == "EDL")
            {
                itemSql = @"
SELECT SerialNo AS [S/no], LocationName AS [Location], AccountNumber AS [Account No],
       CONVERT(VARCHAR(10), FromDate, 103) AS [From Date], CONVERT(VARCHAR(10), ToDate, 103) AS [To Date],
       Units, OpeningBalance AS [Opening Balance], ElectricityCharge AS [Electricity Charge], FAC, TaxAmount AS [TAX],
       DrAdjustment AS [DR Adjustment], CrAdjustment AS [CR Adjustment], PaymentsAmount AS [Payments],
       PaymentDue AS [Payment Due], NetMonthlyCharge AS [Elec Charge+Tax+Dr-Cr]
FROM dbo.Bill_Payment_Items WHERE PaymentBatchID = @id ORDER BY SerialNo";
            }
            else if (fmt == "LECO")
            {
                itemSql = @"
SELECT SerialNo AS [Sr.no], LocationName AS [Location], AccountNumber AS [Account No],
       BillMonth AS [Month], MeterReading AS [Reading], Units AS [Unit],
       PaymentDue AS [Payment Due], MonthlyCharges AS [Monthly Charges]
FROM dbo.Bill_Payment_Items WHERE PaymentBatchID = @id ORDER BY SerialNo";
            }
            else if (fmt == "TEL_BULK")
            {
                itemSql = @"
SELECT SerialNo AS [S/No], MeterReading AS [Phone Number], (LocationName + N' - ' + AccountNumber) AS [Account / Location],
       ISNULL(Remarks, N'-') AS [Max Usage Limit (Rs.)], MonthlyCharges AS [Charges for Bill Period],
       TaxAmount AS [Tax], NetMonthlyCharge AS [Total Charges for Bill Period], PaymentsAmount AS [Total Payment]
FROM dbo.Bill_Payment_Items WHERE PaymentBatchID = @id ORDER BY SerialNo";
            }
            else
            {
                itemSql = @"
SELECT SerialNo AS [S/No], LocationName AS [Location], AccountNumber AS [Account No],
       BillMonth AS [Bill Period], OpeningBalance AS [Opening Balance], MonthlyCharges AS [Charges for Bill Period with Tax],
       PaymentsAmount AS [Payment for Bill Period], TaxAmount AS [Charged for Bill Period without TAX], NetMonthlyCharge AS [Total to Pay for Bill Period],
       (PaymentDue - PaymentsAmount) AS [Outstanding]
FROM dbo.Bill_Payment_Items WHERE PaymentBatchID = @id ORDER BY SerialNo";
            }

            gvReviewItems.DataSource = QueryTable(itemSql, new SqlParameter("@id", batchId));
            gvReviewItems.DataBind();

            string imgPath = Convert.ToString(hr["BillImagePath"]);
            pnlReviewAttachment.Visible = !string.IsNullOrWhiteSpace(imgPath);
            if (pnlReviewAttachment.Visible)
            {
                bool isPdf = imgPath.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase);
                string resolvedUrl = ResolveUrl("~/Bill_Document.ashx?id=" + batchId) + "&v=" + DateTime.Now.Ticks;
                lnkReviewOpenFile.NavigateUrl = resolvedUrl;
                imgReviewBill.Visible = !isPdf;
                frmReviewPdf.Visible = isPdf;
                if (isPdf) frmReviewPdf.Attributes["src"] = resolvedUrl;
                else imgReviewBill.ImageUrl = resolvedUrl;
            }

            BindReviewApprovalSteps(batchId, totalLevels, currentLevel, appStatus, hr);

            txtApprovalRemarks.Text = string.Empty;
            bool isPending = string.Equals(appStatus, "Pending", StringComparison.OrdinalIgnoreCase);
            bool hasActions = AccessControlService.HasActions("Bill_Approval.aspx");
            string actorDisplayName, authReason;
            bool canApprove = IsCurrentUserAuthorizedForLevel(currentLevel, out actorDisplayName, out authReason);

            btnApproveBatch.Text = totalLevels > 1
                ? (currentLevel >= totalLevels
                    ? string.Format("Grant Final Approval (Level {0})", currentLevel)
                    : string.Format("Grant Level {0} Approval", currentLevel))
                : "Grant Approval";
            btnApproveBatch.Enabled = isPending && hasActions && canApprove;
            btnRejectBatch.Enabled = isPending && hasActions && canApprove;
            if (!isPending)
            {
                txtApprovalRemarks.Text = Convert.ToString(hr["ApprovalRemarks"]);
                string approvedBy = Convert.ToString(hr["ApprovedBy"]).Trim();
                string approvedOn = hr["ApprovedDate"] == DBNull.Value
                    ? string.Empty
                    : " on " + Convert.ToDateTime(hr["ApprovedDate"]).ToString("dd/MM/yyyy HH:mm");
                string byClause = string.IsNullOrEmpty(approvedBy) ? string.Empty : " by " + approvedBy;
                lblDecisionNotice.Visible = true;
                lblDecisionNotice.CssClass = "small font-weight-bold text-muted d-block mb-2";
                lblDecisionNotice.Text = Server.HtmlEncode("This payment batch was marked as " + appStatus + byClause + approvedOn + ".");
            }
            else if (!hasActions)
            {
                lblDecisionNotice.Visible = true;
                lblDecisionNotice.CssClass = "small font-weight-bold text-danger d-block mb-2";
                lblDecisionNotice.Text = "You have read-only permission on Grant Bill Approval.";
            }
            else if (!canApprove)
            {
                lblDecisionNotice.Visible = true;
                lblDecisionNotice.CssClass = "small font-weight-bold text-danger d-block mb-2";
                lblDecisionNotice.Text = Server.HtmlEncode(authReason);
            }
            else
            {
                lblDecisionNotice.Visible = true;
                lblDecisionNotice.CssClass = "small font-weight-bold text-primary d-block mb-2";
                lblDecisionNotice.Text = Server.HtmlEncode(string.Format("Ready for Level {0} of {1} approval ({2}).", currentLevel, totalLevels, authReason));
            }
            pnlReviewDetail.Visible = true;
        }

        private void BindReviewApprovalSteps(int batchId, int totalLevels, int currentLevel, string appStatus, DataRow headerRow)
        {
            DataTable dtSteps = QueryTable(@"
SELECT ApprovalLevel, Decision,
       COALESCE(NULLIF(LTRIM(RTRIM(DecidedByName)), N''), NULLIF(LTRIM(RTRIM(DecidedByLogin)), N''), N'-') AS DecidedByDisplay,
       DecisionDate,
       ISNULL(NULLIF(LTRIM(RTRIM(Remarks)), N''), N'-') AS RemarksDisplay
FROM dbo.Bill_Payment_Approval_Steps
WHERE PaymentBatchID = @id
ORDER BY ApprovalLevel",
                new SqlParameter("@id", batchId));

            var stepByLevel = new Dictionary<int, DataRow>();
            foreach (DataRow sr in dtSteps.Rows)
            {
                stepByLevel[Convert.ToInt32(sr["ApprovalLevel"])] = sr;
            }

            DataTable dtOfficers = QueryTable(@"
SELECT ISNULL(ApprovalLevel, 1) AS ApprovalLevel,
       LTRIM(RTRIM(ISNULL(NULLIF(LTRIM(RTRIM(RankRate)), '') + ' ', '') + LTRIM(RTRIM(OfficerName)))) AS OfficerDisplay
FROM dbo.Bill_Designated_Officers
WHERE OfficerRole = N'Approving' AND IsActive = 1
ORDER BY ISNULL(ApprovalLevel, 1), OfficerName");

            var officersByLevel = new Dictionary<int, List<string>>();
            foreach (DataRow orow in dtOfficers.Rows)
            {
                int lvl = Convert.ToInt32(orow["ApprovalLevel"]);
                if (!officersByLevel.ContainsKey(lvl))
                    officersByLevel[lvl] = new List<string>();
                officersByLevel[lvl].Add(Convert.ToString(orow["OfficerDisplay"]));
            }

            var table = new DataTable();
            table.Columns.Add("LevelLabel");
            table.Columns.Add("StepStatus");
            table.Columns.Add("OfficerDisplay");
            table.Columns.Add("DecisionDateDisplay");
            table.Columns.Add("RemarksDisplay");

            for (int lvl = 1; lvl <= totalLevels; lvl++)
            {
                string levelLabel = totalLevels > 1 && lvl == totalLevels
                    ? string.Format("Level {0} (Final)", lvl)
                    : "Level " + lvl;

                if (stepByLevel.ContainsKey(lvl))
                {
                    DataRow sr = stepByLevel[lvl];
                    table.Rows.Add(
                        levelLabel,
                        Convert.ToString(sr["Decision"]),
                        Convert.ToString(sr["DecidedByDisplay"]),
                        sr["DecisionDate"] == DBNull.Value ? "-" : Convert.ToDateTime(sr["DecisionDate"]).ToString("dd/MM/yyyy HH:mm"),
                        Convert.ToString(sr["RemarksDisplay"]));
                }
                else if (totalLevels == 1 && !string.Equals(appStatus, "Pending", StringComparison.OrdinalIgnoreCase))
                {
                    string by = Convert.ToString(headerRow["ApprovedBy"]).Trim();
                    string dt = headerRow["ApprovedDate"] == DBNull.Value ? "-" : Convert.ToDateTime(headerRow["ApprovedDate"]).ToString("dd/MM/yyyy HH:mm");
                    string rem = Convert.ToString(headerRow["ApprovalRemarks"]).Trim();
                    table.Rows.Add(levelLabel, appStatus, string.IsNullOrEmpty(by) ? "-" : by, dt, string.IsNullOrEmpty(rem) ? "-" : rem);
                }
                else
                {
                    string assigned = officersByLevel.ContainsKey(lvl) && officersByLevel[lvl].Count > 0
                        ? "Assigned: " + string.Join(", ", officersByLevel[lvl])
                        : "No officer assigned";
                    string st = string.Equals(appStatus, "Rejected", StringComparison.OrdinalIgnoreCase)
                        ? "Stopped"
                        : (lvl == currentLevel ? "Pending (Current)" : "Waiting");
                    table.Rows.Add(levelLabel, st, assigned, "-", "-");
                }
            }

            gvReviewApprovalSteps.DataSource = table;
            gvReviewApprovalSteps.DataBind();
        }

        protected void btnCloseReview_Click(object sender, EventArgs e)
        {
            pnlReviewDetail.Visible = false;
        }

        protected void btnApproveBatch_Click(object sender, EventArgs e)
        {
            UpdateBatchDecision("Approved");
        }

        protected void btnRejectBatch_Click(object sender, EventArgs e)
        {
            UpdateBatchDecision("Rejected");
        }

        private void UpdateBatchDecision(string decision)
        {
            if (!AccessControlService.HasActions("Bill_Approval.aspx"))
            {
                ShowStatus("You have read-only access to Bill Approval.", false);
                return;
            }

            int batchId;
            if (!int.TryParse(hfReviewBatchId.Value, out batchId)) return;

            string remarks = string.IsNullOrWhiteSpace(txtApprovalRemarks.Text) ? null : txtApprovalRemarks.Text.Trim();
            string nic = Convert.ToString(Session["NIC_Number"] ?? "").Trim();
            string statusMessage;
            bool statusSuccess;

            using (var con = BillDatabase.CreateConnection())
            {
                con.Open();
                using (var tx = con.BeginTransaction())
                {
                    string curStatus = null;
                    int curLevel = 1;
                    int totalLevels = 1;
                    using (var cmdRead = new SqlCommand(@"
SELECT TOP 1 ISNULL(ApprovalStatus, N'Pending') AS ApprovalStatus,
       ISNULL(CurrentApprovalLevel, 1) AS CurrentApprovalLevel,
       ISNULL(TotalApprovalLevels, 1) AS TotalApprovalLevels
FROM dbo.Bill_Payment_Headers WITH (UPDLOCK, HOLDLOCK)
WHERE PaymentBatchID = @id", con, tx))
                    {
                        cmdRead.Parameters.AddWithValue("@id", batchId);
                        using (var rd = cmdRead.ExecuteReader())
                        {
                            if (!rd.Read())
                            {
                                tx.Rollback();
                                ShowStatus("Bill payment #" + batchId + " was not found.", false);
                                return;
                            }
                            curStatus = Convert.ToString(rd["ApprovalStatus"]);
                            curLevel = Convert.ToInt32(rd["CurrentApprovalLevel"]);
                            totalLevels = Convert.ToInt32(rd["TotalApprovalLevels"]);
                        }
                    }

                    if (!string.Equals(curStatus, "Pending", StringComparison.OrdinalIgnoreCase))
                    {
                        tx.Rollback();
                        pnlReviewDetail.Visible = false;
                        BindQueue();
                        BindApprovalHistory();
                        ShowStatus("Bill payment #" + batchId + " was already processed and cannot be modified.", false);
                        return;
                    }

                    string actorDisplayName, authReason;
                    if (!IsCurrentUserAuthorizedForLevel(curLevel, out actorDisplayName, out authReason))
                    {
                        tx.Rollback();
                        ShowStatus(authReason, false);
                        return;
                    }

                    using (var cmdStep = new SqlCommand(@"
IF EXISTS (SELECT 1 FROM dbo.Bill_Payment_Approval_Steps WHERE PaymentBatchID = @id AND ApprovalLevel = @lvl)
    UPDATE dbo.Bill_Payment_Approval_Steps
    SET Decision = @dec, DecidedByNIC = @nic, DecidedByName = @name, DecidedByLogin = @actor, DecisionDate = GETDATE(), Remarks = @rem
    WHERE PaymentBatchID = @id AND ApprovalLevel = @lvl;
ELSE
    INSERT INTO dbo.Bill_Payment_Approval_Steps (PaymentBatchID, ApprovalLevel, Decision, DecidedByNIC, DecidedByName, DecidedByLogin, Remarks)
    VALUES (@id, @lvl, @dec, @nic, @name, @actor, @rem);", con, tx))
                    {
                        cmdStep.Parameters.AddWithValue("@id", batchId);
                        cmdStep.Parameters.AddWithValue("@lvl", curLevel);
                        cmdStep.Parameters.AddWithValue("@dec", decision);
                        cmdStep.Parameters.AddWithValue("@nic", string.IsNullOrEmpty(nic) ? (object)DBNull.Value : nic);
                        cmdStep.Parameters.AddWithValue("@name", actorDisplayName);
                        cmdStep.Parameters.AddWithValue("@actor", CurrentActor);
                        cmdStep.Parameters.AddWithValue("@rem", (object)remarks ?? DBNull.Value);
                        cmdStep.ExecuteNonQuery();
                    }

                    bool isRejection = string.Equals(decision, "Rejected", StringComparison.OrdinalIgnoreCase);
                    bool isFinalApproval = !isRejection && curLevel >= totalLevels;
                    string nextStatus = isRejection ? "Rejected" : (isFinalApproval ? "Approved" : "Pending");
                    int nextLevel = (!isRejection && curLevel < totalLevels) ? (curLevel + 1) : curLevel;

                    using (var cmdHdr = new SqlCommand(@"
UPDATE dbo.Bill_Payment_Headers
SET ApprovalStatus = @status,
    CurrentApprovalLevel = @nextLvl,
    ApprovedBy = @actor,
    ApprovedDate = GETDATE(),
    ApprovalRemarks = @rem
WHERE PaymentBatchID = @id AND ISNULL(ApprovalStatus, N'Pending') = N'Pending'", con, tx))
                    {
                        cmdHdr.Parameters.AddWithValue("@status", nextStatus);
                        cmdHdr.Parameters.AddWithValue("@nextLvl", nextLevel);
                        cmdHdr.Parameters.AddWithValue("@actor", CurrentActor);
                        cmdHdr.Parameters.AddWithValue("@rem", (object)remarks ?? DBNull.Value);
                        cmdHdr.Parameters.AddWithValue("@id", batchId);
                        int updated = cmdHdr.ExecuteNonQuery();
                        if (updated == 0)
                        {
                            tx.Rollback();
                            ShowStatus("Bill payment #" + batchId + " was already processed and cannot be modified.", false);
                            return;
                        }
                    }

                    tx.Commit();
                    statusSuccess = true;
                    if (isRejection)
                    {
                        statusMessage = totalLevels > 1
                            ? string.Format("Bill payment #{0} rejected at Level {1} of {2}.", batchId, curLevel, totalLevels)
                            : string.Format("Bill payment #{0} marked as Rejected.", batchId);
                    }
                    else if (isFinalApproval)
                    {
                        statusMessage = totalLevels > 1
                            ? string.Format("Bill payment #{0} approved at Level {1} of {2} (Final Approval Complete).", batchId, curLevel, totalLevels)
                            : string.Format("Bill payment #{0} marked as Approved.", batchId);
                    }
                    else
                    {
                        statusMessage = string.Format("Bill payment #{0} approved at Level {1} of {2}. Forwarded to Level {3} for approval.",
                            batchId, curLevel, totalLevels, nextLevel);
                    }
                }
            }

            pnlReviewDetail.Visible = false;
            LoadApprovingOfficersBanner();
            BindQueue();
            BindApprovalHistory();
            ShowStatus(statusMessage, statusSuccess);
        }
    }
}
