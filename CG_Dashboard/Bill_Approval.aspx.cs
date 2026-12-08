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

            if (!AccessControlService.HasAccess("Bill_Approval.aspx"))
            {
                Response.Redirect("~/AccessDenied.aspx");
                return;
            }

            EnsureApprovalColumns();

            if (!IsPostBack)
            {
                string station = BarDatabaseHelper.GetCurrentOperatorStation();
                bool hasValidStation = !string.IsNullOrWhiteSpace(station) &&
                                       !station.Equals("Not Assigned", StringComparison.OrdinalIgnoreCase);
                lblCurrentStation.Text = hasValidStation ? station : "UNASSIGNED / INVALID";

                bool canSetupOfficers = PermissionManager.CanAccessUrlForCurrentUser("Bill_Officer_Setup.aspx");
                lnkOfficerSetup.Visible = canSetupOfficers;
                lnkBannerOfficerSetup.Visible = canSetupOfficers;

                LoadApprovingOfficersBanner();
                BindQueue();
            }
        }

        private void EnsureApprovalColumns()
        {
            using (var con = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(@"
IF OBJECT_ID('dbo.Bill_Payment_Headers', 'U') IS NOT NULL
BEGIN
    IF COL_LENGTH('dbo.Bill_Payment_Headers', 'ApprovalStatus') IS NULL
        ALTER TABLE dbo.Bill_Payment_Headers ADD ApprovalStatus NVARCHAR(30) NOT NULL CONSTRAINT DF_Bill_PayHdr_AppStatus DEFAULT (N'Pending');
    IF COL_LENGTH('dbo.Bill_Payment_Headers', 'ApprovedBy') IS NULL
        ALTER TABLE dbo.Bill_Payment_Headers ADD ApprovedBy NVARCHAR(100) NULL;
    IF COL_LENGTH('dbo.Bill_Payment_Headers', 'ApprovedDate') IS NULL
        ALTER TABLE dbo.Bill_Payment_Headers ADD ApprovedDate DATETIME NULL;
    IF COL_LENGTH('dbo.Bill_Payment_Headers', 'ApprovalRemarks') IS NULL
        ALTER TABLE dbo.Bill_Payment_Headers ADD ApprovalRemarks NVARCHAR(500) NULL;
END;
IF OBJECT_ID('dbo.Bill_Designated_Officers', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Bill_Designated_Officers (
        OfficerAssignID INT IDENTITY(1,1) PRIMARY KEY,
        OfficerNIC NVARCHAR(25) NOT NULL,
        OfficerRole NVARCHAR(30) NOT NULL,
        OfficerName NVARCHAR(200) NOT NULL,
        OfficialNo NVARCHAR(50) NULL,
        RankRate NVARCHAR(100) NULL,
        LoginID NVARCHAR(50) NULL,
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

        private bool IsCurrentUserAuthorizedApprover(out string reason)
        {
            if (AccessControlService.IsAdministratorForCurrentUser())
            {
                reason = "System Administrator";
                return true;
            }

            string nic = Convert.ToString(Session["NIC_Number"] ?? "").Trim();
            if (!string.IsNullOrEmpty(nic))
            {
                DataTable dt = QueryTable(@"
SELECT COUNT(*)
FROM dbo.Bill_Designated_Officers
WHERE OfficerNIC = @nic AND OfficerRole = N'Approving' AND IsActive = 1",
                    new SqlParameter("@nic", nic));
                if (dt.Rows.Count > 0 && Convert.ToInt32(dt.Rows[0][0]) > 0)
                {
                    reason = "Designated Approving Officer";
                    return true;
                }
            }

            reason = "Only designated Approving Officers or Administrators can grant or reject bill approvals.";
            return false;
        }

        private void LoadApprovingOfficersBanner()
        {
            DataTable dtApprovers = QueryTable(@"
SELECT LTRIM(RTRIM(
    ISNULL(NULLIF(LTRIM(RTRIM(RankRate)), '') + ' ', '')
    + LTRIM(RTRIM(OfficerName))
    + CASE WHEN NULLIF(LTRIM(RTRIM(OfficialNo)), '') IS NOT NULL
           THEN ' (' + LTRIM(RTRIM(OfficialNo)) + ')'
           ELSE '' END
)) AS OfficerDisplay
FROM dbo.Bill_Designated_Officers
WHERE OfficerRole = N'Approving' AND IsActive = 1
ORDER BY OfficerName");

            if (dtApprovers.Rows.Count > 0)
            {
                var names = new List<string>();
                foreach (DataRow r in dtApprovers.Rows)
                {
                    string display = Convert.ToString(r["OfficerDisplay"]).Trim();
                    if (!string.IsNullOrEmpty(display))
                        names.Add(Server.HtmlEncode(display));
                }
                lblDesignatedApprovers.Text = string.Join(" &nbsp;|&nbsp; ", names);
                pnlApprovingOfficersBanner.CssClass = "alert alert-info shadow-sm mb-3 d-flex justify-content-between align-items-center flex-wrap";
            }
            else
            {
                lblDesignatedApprovers.Text = "No designated Approving Officers assigned yet. Configure Certifying &amp; Approving Officers in Bill Officers Setup first.";
                pnlApprovingOfficersBanner.CssClass = "alert alert-warning shadow-sm mb-3 d-flex justify-content-between align-items-center flex-wrap";
            }

            string authReason;
            bool canApprove = IsCurrentUserAuthorizedApprover(out authReason);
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

        protected string GetStatusBadgeClass(string status)
        {
            if (string.Equals(status, "Approved", StringComparison.OrdinalIgnoreCase))
                return "badge badge-success bg-success text-white";
            if (string.Equals(status, "Rejected", StringComparison.OrdinalIgnoreCase))
                return "badge badge-danger bg-danger text-white";
            return "badge badge-warning bg-warning text-dark";
        }

        private void BindQueue()
        {
            if (QueryTable("SELECT OBJECT_ID('dbo.Bill_Payment_Headers', 'U')").Rows[0][0] == DBNull.Value)
            {
                gvApprovalQueue.DataSource = null;
                gvApprovalQueue.DataBind();
                return;
            }

            string statusFilter = ddlApprovalFilter.SelectedValue ?? "Pending";
            DataTable dt = QueryTable(@"
SELECT h.PaymentBatchID, h.PaymentMode, ISNULL(h.MasterInvoiceNo, N'-') AS MasterInvoiceNo,
       t.TypeName, s.SubCategoryName,
       ISNULL(NULLIF(LTRIM(RTRIM(h.BillPeriod)), N''), CONVERT(VARCHAR(10), h.PaymentDate, 103)) AS BillPeriodDisplay,
       (SELECT COUNT(*) FROM dbo.Bill_Payment_Items i WHERE i.PaymentBatchID = h.PaymentBatchID) AS ItemCount,
       h.TotalPaymentDue, h.TotalNetCharge,
       ISNULL(h.CreatedBy, N'-') AS CreatedBy,
       ISNULL(h.ApprovalStatus, N'Pending') AS ApprovalStatus
FROM dbo.Bill_Payment_Headers h
INNER JOIN dbo.Bill_Types t ON h.BillTypeID = t.BillTypeID
INNER JOIN dbo.Bill_SubCategories s ON h.SubCategoryID = s.SubCategoryID
WHERE (@status = N'All' OR ISNULL(h.ApprovalStatus, N'Pending') = @status)
ORDER BY h.PaymentBatchID DESC",
                new SqlParameter("@status", statusFilter));
            gvApprovalQueue.DataSource = dt;
            gvApprovalQueue.DataBind();
        }

        protected void ddlApprovalFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            pnlReviewDetail.Visible = false;
            BindQueue();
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
            hfReviewBatchId.Value = batchId.ToString();
            lblReviewTitle.Text = string.Format("Payment #{0} | Invoice: {1} | {2} - {3} ({4})",
                batchId, hr["MasterInvoiceNo"], hr["TypeName"], hr["SubCategoryName"], appStatus);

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
       BillMonth AS [Bill Period], OpeningBalance AS [Opening Balance], MonthlyCharges AS [Charges for Bill Period],
       PaymentsAmount AS [Payment for Bill Period], TaxAmount AS [Tax], NetMonthlyCharge AS [Total to Pay for Bill Period],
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
                string resolvedUrl = ResolveUrl(imgPath) + "?v=" + DateTime.Now.Ticks;
                lnkReviewOpenFile.NavigateUrl = resolvedUrl;
                imgReviewBill.Visible = !isPdf;
                frmReviewPdf.Visible = isPdf;
                if (isPdf) frmReviewPdf.Attributes["src"] = resolvedUrl;
                else imgReviewBill.ImageUrl = resolvedUrl;
            }

            txtApprovalRemarks.Text = Convert.ToString(hr["ApprovalRemarks"]);
            bool isPending = string.Equals(appStatus, "Pending", StringComparison.OrdinalIgnoreCase);
            bool hasActions = AccessControlService.HasActions("Bill_Approval.aspx");
            string authReason;
            bool canApprove = IsCurrentUserAuthorizedApprover(out authReason);

            btnApproveBatch.Enabled = isPending && hasActions && canApprove;
            btnRejectBatch.Enabled = isPending && hasActions && canApprove;
            if (!isPending)
            {
                lblDecisionNotice.Visible = true;
                lblDecisionNotice.CssClass = "small font-weight-bold text-muted d-block mb-2";
                lblDecisionNotice.Text = Server.HtmlEncode("This payment batch has already been marked as " + appStatus + ".");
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
                lblDecisionNotice.Visible = false;
                lblDecisionNotice.Text = string.Empty;
            }
            pnlReviewDetail.Visible = true;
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

            string authReason;
            if (!IsCurrentUserAuthorizedApprover(out authReason))
            {
                ShowStatus(authReason, false);
                return;
            }

            int batchId;
            if (!int.TryParse(hfReviewBatchId.Value, out batchId)) return;

            int updated = 0;
            using (var con = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(@"
UPDATE dbo.Bill_Payment_Headers
SET ApprovalStatus = @status,
    ApprovedBy = @actor,
    ApprovedDate = GETDATE(),
    ApprovalRemarks = @rem
WHERE PaymentBatchID = @id AND ISNULL(ApprovalStatus, N'Pending') = N'Pending'", con))
            {
                cmd.Parameters.AddWithValue("@status", decision);
                cmd.Parameters.AddWithValue("@actor", CurrentActor);
                cmd.Parameters.AddWithValue("@rem", string.IsNullOrWhiteSpace(txtApprovalRemarks.Text) ? (object)DBNull.Value : txtApprovalRemarks.Text.Trim());
                cmd.Parameters.AddWithValue("@id", batchId);
                con.Open();
                updated = cmd.ExecuteNonQuery();
            }

            pnlReviewDetail.Visible = false;
            LoadApprovingOfficersBanner();
            BindQueue();
            if (updated > 0)
                ShowStatus("Bill payment #" + batchId + " marked as " + decision + ".", true);
            else
                ShowStatus("Bill payment #" + batchId + " was already processed and cannot be modified.", false);
        }
    }
}
