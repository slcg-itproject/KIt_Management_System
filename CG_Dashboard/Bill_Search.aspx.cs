using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CG_Dashboard
{
    public partial class Bill_Search : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            string nic = Session["NIC_Number"] as string;
            if (string.IsNullOrEmpty(nic) || !PermissionManager.IsAccountActive(nic))
            {
                Response.Redirect("~/UserLogin.aspx");
                return;
            }

            if (!AccessControlService.HasAccess("Bill_Search.aspx"))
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

                LoadFilterDropdowns();
                BindBillSearchResults();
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

        private void LoadFilterDropdowns()
        {
            ddlSearchLocation.DataSource = QueryTable("SELECT LocationID, LocationName FROM dbo.Bill_Locations ORDER BY LocationName");
            ddlSearchLocation.DataTextField = "LocationName";
            ddlSearchLocation.DataValueField = "LocationID";
            ddlSearchLocation.DataBind();
            ddlSearchLocation.Items.Insert(0, new ListItem("-- All Locations --", ""));

            ddlSearchBillType.DataSource = QueryTable("SELECT BillTypeID, TypeName FROM dbo.Bill_Types ORDER BY TypeName");
            ddlSearchBillType.DataTextField = "TypeName";
            ddlSearchBillType.DataValueField = "BillTypeID";
            ddlSearchBillType.DataBind();
            ddlSearchBillType.Items.Insert(0, new ListItem("-- All Bill Types --", ""));

            LoadSubCategoryFilter();
        }

        private void LoadSubCategoryFilter()
        {
            string prev = ddlSearchSubCategory.SelectedValue;
            int typeId;
            bool hasType = int.TryParse(ddlSearchBillType.SelectedValue, out typeId);
            DataTable dt = QueryTable(@"
SELECT SubCategoryID, SubCategoryName
FROM dbo.Bill_SubCategories
WHERE (@typeId IS NULL OR BillTypeID = @typeId)
ORDER BY SubCategoryName",
                new SqlParameter("@typeId", hasType ? (object)typeId : DBNull.Value));
            ddlSearchSubCategory.DataSource = dt;
            ddlSearchSubCategory.DataTextField = "SubCategoryName";
            ddlSearchSubCategory.DataValueField = "SubCategoryID";
            ddlSearchSubCategory.DataBind();
            ddlSearchSubCategory.Items.Insert(0, new ListItem("-- All Sub Categories --", ""));
            if (!string.IsNullOrEmpty(prev) && ddlSearchSubCategory.Items.FindByValue(prev) != null)
                ddlSearchSubCategory.SelectedValue = prev;
        }

        protected void ddlSearchBillType_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadSubCategoryFilter();
            BindBillSearchResults();
        }

        protected void btnSearchBill_Click(object sender, EventArgs e)
        {
            BindBillSearchResults();
        }

        protected void btnClearSearch_Click(object sender, EventArgs e)
        {
            txtSearchQuery.Text = string.Empty;
            ddlSearchLocation.SelectedIndex = 0;
            ddlSearchBillType.SelectedIndex = 0;
            LoadSubCategoryFilter();
            ddlSearchSubCategory.SelectedIndex = 0;
            ddlSearchStatus.SelectedIndex = 0;
            pnlBillDetail.Visible = false;
            BindBillSearchResults();
        }

        protected string GetBillStatusBadgeClass(string status)
        {
            if (string.Equals(status, "Payment Complete", StringComparison.OrdinalIgnoreCase))
                return "badge badge-success bg-success text-white";
            if (!string.IsNullOrEmpty(status) && status.StartsWith("Pending Approval", StringComparison.OrdinalIgnoreCase))
                return "badge badge-warning bg-warning text-dark";
            if (string.Equals(status, "Rejected", StringComparison.OrdinalIgnoreCase))
                return "badge badge-danger bg-danger text-white";
            if (string.Equals(status, "Pending to Certify", StringComparison.OrdinalIgnoreCase))
                return "badge badge-info bg-info text-white";
            if (string.Equals(status, "Pending Payment", StringComparison.OrdinalIgnoreCase))
                return "badge badge-primary bg-primary text-white";
            return "badge badge-secondary bg-secondary text-white";
        }

        private const string OverallStatusSql = @"
CASE
    WHEN EXISTS (
        SELECT 1 FROM dbo.Bill_Payment_Items i2
        INNER JOIN dbo.Bill_Payment_Headers h2 ON i2.PaymentBatchID = h2.PaymentBatchID
        WHERE i2.BillRegID = r.BillRegID AND ISNULL(h2.ApprovalStatus, N'Pending') = N'Pending'
    ) THEN N'Pending Approval'
    WHEN latest.LatestApprovalStatus = N'Approved' THEN N'Payment Complete'
    WHEN latest.LatestApprovalStatus = N'Rejected' THEN N'Rejected'
    WHEN r.IsActive = 0 THEN N'Inactive'
    WHEN NULLIF(LTRIM(RTRIM(ISNULL(r.CertifyingOfficer, N''))), N'') IS NULL THEN N'Pending to Certify'
    ELSE N'Pending Payment'
END";

        private void BindBillSearchResults()
        {
            string keyword = (txtSearchQuery.Text ?? string.Empty).Trim();
            int locId, typeId, subId;
            bool hasLoc = int.TryParse(ddlSearchLocation.SelectedValue, out locId);
            bool hasType = int.TryParse(ddlSearchBillType.SelectedValue, out typeId);
            bool hasSub = int.TryParse(ddlSearchSubCategory.SelectedValue, out subId);
            string statusFilter = (ddlSearchStatus.SelectedValue ?? string.Empty).Trim();

            string sql = @"
;WITH BillRows AS (
    SELECT r.BillRegID,
           ISNULL(l.LocationName, r.StationName) AS LocationDisplay,
           t.TypeName,
           s.SubCategoryName,
           r.AccountNumber,
           ISNULL(r.PhoneNumber, N'') AS PhoneNumber,
           ISNULL(NULLIF(LTRIM(RTRIM(r.EndUser)), N''), N'-') AS EndUserDisplay,
           ISNULL(NULLIF(LTRIM(RTRIM(r.CertifyingOfficer)), N''), N'-') AS CertifyingOfficerDisplay,
           ISNULL(stats.PaymentCount, 0) AS PaymentCount,
           ISNULL(stats.TotalPaidAmount, 0) AS TotalPaidAmount,
           CASE WHEN latest.PaymentBatchID IS NULL THEN N'No payments yet'
                ELSE N'#' + CONVERT(NVARCHAR(20), latest.PaymentBatchID)
                     + N' | Inv: ' + ISNULL(NULLIF(LTRIM(RTRIM(latest.MasterInvoiceNo)), N''), N'-')
                     + N' (' + CONVERT(NVARCHAR(10), latest.PaymentDate, 103) + N')'
           END AS LatestPaymentSummary,
           " + OverallStatusSql + @" AS OverallStatus
    FROM dbo.Bill_Registrations r
    LEFT JOIN dbo.Bill_Locations l ON r.LocationID = l.LocationID
    INNER JOIN dbo.Bill_Types t ON r.BillTypeID = t.BillTypeID
    INNER JOIN dbo.Bill_SubCategories s ON r.SubCategoryID = s.SubCategoryID
    OUTER APPLY (
        SELECT COUNT(*) AS PaymentCount,
               ISNULL(SUM(i.PaymentsAmount), 0) AS TotalPaidAmount
        FROM dbo.Bill_Payment_Items i
        WHERE i.BillRegID = r.BillRegID
    ) stats
    OUTER APPLY (
        SELECT TOP 1 h.PaymentBatchID, h.MasterInvoiceNo, h.PaymentDate,
               ISNULL(h.ApprovalStatus, N'Pending') AS LatestApprovalStatus
        FROM dbo.Bill_Payment_Items i
        INNER JOIN dbo.Bill_Payment_Headers h ON i.PaymentBatchID = h.PaymentBatchID
        WHERE i.BillRegID = r.BillRegID
        ORDER BY h.PaymentDate DESC, h.PaymentBatchID DESC
    ) latest
    WHERE (@locId IS NULL OR r.LocationID = @locId)
      AND (@typeId IS NULL OR r.BillTypeID = @typeId)
      AND (@subId IS NULL OR r.SubCategoryID = @subId)
      AND (@q = N'' OR r.AccountNumber LIKE N'%' + @q + N'%'
           OR ISNULL(r.PhoneNumber, N'') LIKE N'%' + @q + N'%'
           OR ISNULL(l.LocationName, r.StationName) LIKE N'%' + @q + N'%'
           OR t.TypeName LIKE N'%' + @q + N'%'
           OR s.SubCategoryName LIKE N'%' + @q + N'%'
           OR ISNULL(r.EndUser, N'') LIKE N'%' + @q + N'%'
           OR ISNULL(r.CertifyingOfficer, N'') LIKE N'%' + @q + N'%'
           OR ISNULL(r.Remarks, N'') LIKE N'%' + @q + N'%'
           OR CONVERT(NVARCHAR(20), r.BillRegID) = @q
           OR EXISTS (
               SELECT 1 FROM dbo.Bill_Payment_Items i3
               INNER JOIN dbo.Bill_Payment_Headers h3 ON i3.PaymentBatchID = h3.PaymentBatchID
               WHERE i3.BillRegID = r.BillRegID
                 AND (ISNULL(h3.MasterInvoiceNo, N'') LIKE N'%' + @q + N'%'
                      OR ISNULL(h3.InvoiceTitle, N'') LIKE N'%' + @q + N'%')
           ))
)
SELECT *
FROM BillRows
WHERE (@status = N'' OR OverallStatus = @status)
ORDER BY BillRegID DESC";

            DataTable dt = QueryTable(sql,
                new SqlParameter("@locId", hasLoc ? (object)locId : DBNull.Value),
                new SqlParameter("@typeId", hasType ? (object)typeId : DBNull.Value),
                new SqlParameter("@subId", hasSub ? (object)subId : DBNull.Value),
                new SqlParameter("@q", keyword),
                new SqlParameter("@status", statusFilter));

            gvSearchBills.DataSource = dt;
            gvSearchBills.DataBind();
            lblSearchResultCount.Text = dt.Rows.Count + (dt.Rows.Count == 1 ? " bill" : " bills");

            if (dt.Rows.Count == 1)
            {
                LoadBillDetails(Convert.ToInt32(dt.Rows[0]["BillRegID"]));
            }
        }

        protected void gvSearchBills_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "ViewDetails") return;
            int billRegId;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out billRegId)) return;
            LoadBillDetails(billRegId);
        }

        protected void btnCloseDetail_Click(object sender, EventArgs e)
        {
            pnlBillDetail.Visible = false;
        }

        private void LoadBillDetails(int billRegId)
        {
            DataTable dtBill = QueryTable(@"
SELECT TOP 1 r.BillRegID,
       ISNULL(l.LocationName, r.StationName) AS LocationDisplay,
       t.TypeName, s.SubCategoryName,
       r.AccountNumber, ISNULL(NULLIF(LTRIM(RTRIM(r.PhoneNumber)), N''), N'-') AS PhoneDisplay,
       ISNULL(NULLIF(LTRIM(RTRIM(r.EndUser)), N''), N'-') AS EndUserDisplay,
       ISNULL(NULLIF(LTRIM(RTRIM(r.CertifyingOfficer)), N''), N'-') AS CertifyingOfficerDisplay,
       r.BillingCycle, r.MaxUsageAmount, r.IsActive,
       ISNULL(NULLIF(LTRIM(RTRIM(r.CreatedBy)), N''), N'-') AS CreatedByDisplay,
       r.CreatedDate,
       ISNULL(NULLIF(LTRIM(RTRIM(r.Remarks)), N''), N'-') AS RemarksDisplay,
       " + OverallStatusSql + @" AS OverallStatus
FROM dbo.Bill_Registrations r
LEFT JOIN dbo.Bill_Locations l ON r.LocationID = l.LocationID
INNER JOIN dbo.Bill_Types t ON r.BillTypeID = t.BillTypeID
INNER JOIN dbo.Bill_SubCategories s ON r.SubCategoryID = s.SubCategoryID
OUTER APPLY (
    SELECT TOP 1 ISNULL(h.ApprovalStatus, N'Pending') AS LatestApprovalStatus
    FROM dbo.Bill_Payment_Items i
    INNER JOIN dbo.Bill_Payment_Headers h ON i.PaymentBatchID = h.PaymentBatchID
    WHERE i.BillRegID = r.BillRegID
    ORDER BY h.PaymentDate DESC, h.PaymentBatchID DESC
) latest
WHERE r.BillRegID = @id",
                new SqlParameter("@id", billRegId));

            if (dtBill.Rows.Count == 0)
            {
                pnlBillDetail.Visible = false;
                return;
            }

            DataRow br = dtBill.Rows[0];
            string acc = Convert.ToString(br["AccountNumber"]);
            string loc = Convert.ToString(br["LocationDisplay"]);
            string overallStatus = Convert.ToString(br["OverallStatus"]);

            lblDetailTitle.Text = Server.HtmlEncode("Bill Details — " + acc + " (" + loc + ")");
            lblDetRegId.Text = "#" + billRegId;
            lblDetLocation.Text = Server.HtmlEncode(loc);
            lblDetCategory.Text = Server.HtmlEncode(br["TypeName"] + " / " + br["SubCategoryName"]);
            lblDetAccount.Text = Server.HtmlEncode(acc);
            lblDetPhone.Text = Server.HtmlEncode(Convert.ToString(br["PhoneDisplay"]));
            lblDetEndUser.Text = Server.HtmlEncode(Convert.ToString(br["EndUserDisplay"]));
            lblDetCertifyingOfficer.Text = Server.HtmlEncode(Convert.ToString(br["CertifyingOfficerDisplay"]));

            string cycle = Convert.ToString(br["BillingCycle"]);
            string maxLimit = br["MaxUsageAmount"] == DBNull.Value
                ? "No Limit"
                : "Rs. " + Convert.ToDecimal(br["MaxUsageAmount"]).ToString("N2");
            lblDetCycleLimit.Text = Server.HtmlEncode(cycle + " / " + maxLimit);

            bool isActive = Convert.ToBoolean(br["IsActive"]);
            lblDetRegStatus.Text = isActive ? "Active" : "Inactive";
            lblDetOverallStatus.Text = Server.HtmlEncode(overallStatus);
            lblDetOverallStatus.CssClass = GetBillStatusBadgeClass(overallStatus);
            lblDetRegisteredInfo.Text = Server.HtmlEncode(br["CreatedByDisplay"] + " (" + Convert.ToDateTime(br["CreatedDate"]).ToString("dd/MM/yyyy") + ")");
            lblDetRemarks.Text = Server.HtmlEncode(Convert.ToString(br["RemarksDisplay"]));

            DataTable dtPayments = QueryTable(@"
SELECT h.PaymentBatchID,
       ISNULL(NULLIF(LTRIM(RTRIM(h.MasterInvoiceNo)), N''), N'-') AS MasterInvoiceNoDisplay,
       h.PaymentMode + N' (' + ISNULL(h.FormatType, N'STANDARD') + N')' AS ModeFormatDisplay,
       COALESCE(NULLIF(LTRIM(RTRIM(i.BillMonth)), N''), NULLIF(LTRIM(RTRIM(h.BillPeriod)), N''), CONVERT(VARCHAR(10), h.PaymentDate, 103)) AS PeriodDisplay,
       h.PaymentDate,
       i.NetMonthlyCharge,
       i.TaxAmount,
       i.PaymentsAmount,
       i.PaymentDue,
       CASE ISNULL(h.ApprovalStatus, N'Pending')
            WHEN N'Approved' THEN N'Payment Complete'
            WHEN N'Rejected' THEN N'Rejected'
            ELSE CASE WHEN ISNULL(h.TotalApprovalLevels, 1) > 1
                      THEN N'Pending Approval (Level ' + CONVERT(NVARCHAR(10), ISNULL(h.CurrentApprovalLevel, 1)) + N'/' + CONVERT(NVARCHAR(10), ISNULL(h.TotalApprovalLevels, 1)) + N')'
                      ELSE N'Pending Approval' END
       END AS PaymentStatusLabel,
       ISNULL(NULLIF(LTRIM(RTRIM(h.CreatedBy)), N''), N'-') AS SubmittedByDisplay,
       ISNULL(NULLIF(LTRIM(RTRIM(h.ApprovedBy)), N''), N'-') AS DecisionByDisplay,
       h.ApprovedDate,
       ISNULL(NULLIF(LTRIM(RTRIM(h.ApprovalRemarks)), N''), N'-') AS ApprovalRemarksDisplay,
       ISNULL(h.BillImagePath, N'') AS BillImagePath
FROM dbo.Bill_Payment_Items i
INNER JOIN dbo.Bill_Payment_Headers h ON i.PaymentBatchID = h.PaymentBatchID
WHERE i.BillRegID = @id
ORDER BY h.PaymentDate DESC, h.PaymentBatchID DESC",
                new SqlParameter("@id", billRegId));

            int approvedCount = 0;
            int pendingCount = 0;
            int rejectedCount = 0;
            decimal totalPaid = 0m;
            foreach (DataRow pr in dtPayments.Rows)
            {
                string st = Convert.ToString(pr["PaymentStatusLabel"]);
                if (st == "Payment Complete") approvedCount++;
                else if (st.StartsWith("Pending Approval", StringComparison.OrdinalIgnoreCase)) pendingCount++;
                else if (st == "Rejected") rejectedCount++;
                totalPaid += pr["PaymentsAmount"] == DBNull.Value ? 0m : Convert.ToDecimal(pr["PaymentsAmount"]);
            }

            lblDetPayCount.Text = dtPayments.Rows.Count.ToString();
            lblDetApprovedCount.Text = approvedCount.ToString();
            lblDetPendingCount.Text = pendingCount.ToString();
            lblDetRejectedCount.Text = rejectedCount.ToString();
            lblDetTotalPaid.Text = totalPaid.ToString("N2");

            gvBillPaymentDetails.DataSource = dtPayments;
            gvBillPaymentDetails.DataBind();
            pnlBillDetail.Visible = true;
        }
    }
}
