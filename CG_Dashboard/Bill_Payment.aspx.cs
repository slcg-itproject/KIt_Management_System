using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;
using iTextSharp.text;
using iTextSharp.text.pdf;
using OfficeOpenXml;
using OfficeOpenXml.Style;

namespace CG_Dashboard
{
    public partial class Bill_Payment : Page
    {
        private static string ConnStr => ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;

        private string CurrentActor => Convert.ToString(Session["Login_ID"] ?? Session["NIC_Number"] ?? "system");

        private string CurrentMode
        {
            get => Convert.ToString(ViewState["BillPayMode"] ?? "Single");
            set => ViewState["BillPayMode"] = value;
        }

        private DataTable StagedItems
        {
            get => ViewState["StagedBillItems"] as DataTable;
            set => ViewState["StagedBillItems"] = value;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            string nic = Session["NIC_Number"] as string;
            if (string.IsNullOrEmpty(nic) || !PermissionManager.IsAccountActive(nic))
            {
                Response.Redirect("~/UserLogin.aspx");
                return;
            }

            if (!AccessControlService.HasAccess("Bill_Payment.aspx"))
            {
                Response.Redirect("~/AccessDenied.aspx");
                return;
            }

            EnsurePaymentTables();

            if (!IsPostBack)
            {
                string station = BarDatabaseHelper.GetCurrentOperatorStation();
                bool hasValidStation = !string.IsNullOrWhiteSpace(station) &&
                                       !station.Equals("Not Assigned", StringComparison.OrdinalIgnoreCase);
                lblCurrentStation.Text = hasValidStation ? station : "UNASSIGNED / INVALID";

                txtBillPeriodFrom.Text = DateTime.Today.AddMonths(-1).ToString("yyyy-MM-dd");
                txtBillPeriodTo.Text = DateTime.Today.ToString("yyyy-MM-dd");
                txtEdlFromDate.Text = DateTime.Today.AddMonths(-1).ToString("yyyy-MM-dd");
                txtEdlToDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
                txtLecoMonth.Text = DateTime.Today.ToString("MMMM yyyy");

                CurrentMode = "Single";
                LoadBillTypes();
                LoadSubCategories();
                LoadRegisteredBills();
                ApplyModeAndFormatUI();
                BindPaymentBatches();
            }
        }

        private bool CanModify()
        {
            if (AccessControlService.HasActions("Bill_Payment.aspx"))
                return true;

            ShowStatus("You have read-only access to Bill Payment.", false);
            return false;
        }

        private void ShowStatus(string message, bool isSuccess)
        {
            pnlStatus.Visible = true;
            pnlStatus.CssClass = isSuccess
                ? "alert alert-success shadow-sm mb-3"
                : "alert alert-danger shadow-sm mb-3";
            lblStatus.Text = Server.HtmlEncode(message);
        }

        private void HideStatus()
        {
            pnlStatus.Visible = false;
            lblStatus.Text = string.Empty;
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

        private int ExecuteNonQuery(string sql, params SqlParameter[] parameters)
        {
            using (var con = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(sql, con))
            {
                if (parameters != null && parameters.Length > 0)
                    cmd.Parameters.AddRange(parameters);
                con.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        private void EnsurePaymentTables()
        {
            ExecuteNonQuery(@"
IF OBJECT_ID('dbo.Bill_Payment_Headers', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Bill_Payment_Headers (
        PaymentBatchID INT IDENTITY(1,1) PRIMARY KEY,
        PaymentMode NVARCHAR(20) NOT NULL,
        MasterInvoiceNo NVARCHAR(100) NULL,
        InvoiceTitle NVARCHAR(250) NULL,
        CategorySubtitle NVARCHAR(300) NULL,
        BillTypeID INT NOT NULL CONSTRAINT FK_Bill_PayHdr_Type FOREIGN KEY REFERENCES dbo.Bill_Types(BillTypeID),
        SubCategoryID INT NOT NULL CONSTRAINT FK_Bill_PayHdr_SubCat FOREIGN KEY REFERENCES dbo.Bill_SubCategories(SubCategoryID),
        FormatType NVARCHAR(20) NOT NULL CONSTRAINT DF_Bill_PayHdr_Format DEFAULT ('STANDARD'),
        BillPeriod NVARCHAR(100) NULL,
        BillPeriodFrom DATE NULL,
        BillPeriodTo DATE NULL,
        PaymentDate DATE NOT NULL CONSTRAINT DF_Bill_PayHdr_PayDate DEFAULT (GETDATE()),
        BillImagePath NVARCHAR(500) NULL,
        ImageRotation INT NOT NULL CONSTRAINT DF_Bill_PayHdr_Rot DEFAULT (0),
        TotalPaymentDue DECIMAL(18,2) NOT NULL CONSTRAINT DF_Bill_PayHdr_Due DEFAULT (0),
        TotalNetCharge DECIMAL(18,2) NOT NULL CONSTRAINT DF_Bill_PayHdr_Net DEFAULT (0),
        Remarks NVARCHAR(500) NULL,
        CreatedBy NVARCHAR(100) NULL,
        CreatedDate DATETIME NOT NULL CONSTRAINT DF_Bill_PayHdr_Created DEFAULT (GETDATE())
    );
END;
IF COL_LENGTH('dbo.Bill_Payment_Headers', 'BillPeriod') IS NULL
    ALTER TABLE dbo.Bill_Payment_Headers ADD BillPeriod NVARCHAR(100) NULL;
IF COL_LENGTH('dbo.Bill_Payment_Headers', 'BillPeriodFrom') IS NULL
    ALTER TABLE dbo.Bill_Payment_Headers ADD BillPeriodFrom DATE NULL;
IF COL_LENGTH('dbo.Bill_Payment_Headers', 'BillPeriodTo') IS NULL
    ALTER TABLE dbo.Bill_Payment_Headers ADD BillPeriodTo DATE NULL;
IF OBJECT_ID('dbo.Bill_Payment_Items', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Bill_Payment_Items (
        PaymentItemID INT IDENTITY(1,1) PRIMARY KEY,
        PaymentBatchID INT NOT NULL CONSTRAINT FK_Bill_PayItem_Hdr FOREIGN KEY REFERENCES dbo.Bill_Payment_Headers(PaymentBatchID) ON DELETE CASCADE,
        BillRegID INT NOT NULL CONSTRAINT FK_Bill_PayItem_Reg FOREIGN KEY REFERENCES dbo.Bill_Registrations(BillRegID),
        SerialNo INT NOT NULL,
        RegionCode NVARCHAR(50) NULL,
        LocationName NVARCHAR(150) NOT NULL,
        ConnectionType NVARCHAR(80) NULL,
        AccountNumber NVARCHAR(100) NOT NULL,
        FromDate DATE NULL,
        ToDate DATE NULL,
        Units DECIMAL(18,2) NULL,
        OpeningBalance DECIMAL(18,2) NOT NULL CONSTRAINT DF_Bill_PayItem_Open DEFAULT (0),
        ElectricityCharge DECIMAL(18,2) NOT NULL CONSTRAINT DF_Bill_PayItem_Elec DEFAULT (0),
        FAC DECIMAL(18,2) NOT NULL CONSTRAINT DF_Bill_PayItem_FAC DEFAULT (0),
        TaxAmount DECIMAL(18,2) NOT NULL CONSTRAINT DF_Bill_PayItem_Tax DEFAULT (0),
        DrAdjustment DECIMAL(18,2) NOT NULL CONSTRAINT DF_Bill_PayItem_Dr DEFAULT (0),
        CrAdjustment DECIMAL(18,2) NOT NULL CONSTRAINT DF_Bill_PayItem_Cr DEFAULT (0),
        PaymentsAmount DECIMAL(18,2) NOT NULL CONSTRAINT DF_Bill_PayItem_Pay DEFAULT (0),
        PaymentDue DECIMAL(18,2) NOT NULL CONSTRAINT DF_Bill_PayItem_Due DEFAULT (0),
        NetMonthlyCharge DECIMAL(18,2) NOT NULL CONSTRAINT DF_Bill_PayItem_Net DEFAULT (0),
        BillMonth NVARCHAR(60) NULL,
        MeterReading NVARCHAR(80) NULL,
        MonthlyCharges DECIMAL(18,2) NOT NULL CONSTRAINT DF_Bill_PayItem_Mon DEFAULT (0),
        Remarks NVARCHAR(300) NULL
    );
END;");
        }

        private void LoadBillTypes()
        {
            DataTable dt = QueryTable("SELECT BillTypeID, TypeName FROM dbo.Bill_Types WHERE IsActive = 1 ORDER BY TypeName");
            ddlPayBillType.DataSource = dt;
            ddlPayBillType.DataTextField = "TypeName";
            ddlPayBillType.DataValueField = "BillTypeID";
            ddlPayBillType.DataBind();
        }

        private void LoadSubCategories()
        {
            ddlPaySubCategory.Items.Clear();
            int typeId;
            if (!int.TryParse(ddlPayBillType.SelectedValue, out typeId)) return;

            DataTable dt = QueryTable(
                "SELECT SubCategoryID, SubCategoryName FROM dbo.Bill_SubCategories WHERE BillTypeID = @typeId AND IsActive = 1 ORDER BY SubCategoryName",
                new SqlParameter("@typeId", typeId));
            ddlPaySubCategory.DataSource = dt;
            ddlPaySubCategory.DataTextField = "SubCategoryName";
            ddlPaySubCategory.DataValueField = "SubCategoryID";
            ddlPaySubCategory.DataBind();
        }

        private void LoadRegisteredBills()
        {
            ddlRegisteredBill.Items.Clear();
            int typeId, subId;
            bool hasType = int.TryParse(ddlPayBillType.SelectedValue, out typeId);
            bool hasSub = int.TryParse(ddlPaySubCategory.SelectedValue, out subId);

            string sql = @"
SELECT r.BillRegID,
       ISNULL(l.LocationName, r.StationName) AS LocationDisplay,
       r.AccountNumber,
       ISNULL(r.PhoneNumber, N'') AS PhoneNumber,
       ISNULL(r.CertifyingOfficer, N'') AS CertifyingOfficer
FROM dbo.Bill_Registrations r
LEFT JOIN dbo.Bill_Locations l ON r.LocationID = l.LocationID
WHERE r.IsActive = 1
  AND (@typeId IS NULL OR r.BillTypeID = @typeId)
  AND (@subId IS NULL OR r.SubCategoryID = @subId)
ORDER BY LocationDisplay, r.AccountNumber";

            DataTable dt = QueryTable(sql,
                new SqlParameter("@typeId", hasType ? (object)typeId : DBNull.Value),
                new SqlParameter("@subId", hasSub ? (object)subId : DBNull.Value));

            ddlRegisteredBill.Items.Add(new System.Web.UI.WebControls.ListItem("-- Select Registered Bill --", ""));
            foreach (DataRow row in dt.Rows)
            {
                string ph = Convert.ToString(row["PhoneNumber"]).Trim();
                string label = string.IsNullOrEmpty(ph)
                    ? string.Format("{0} | Acc: {1}", row["LocationDisplay"], row["AccountNumber"])
                    : string.Format("{0} | Acc: {1} | Tel: {2}", row["LocationDisplay"], row["AccountNumber"], ph);
                ddlRegisteredBill.Items.Add(new System.Web.UI.WebControls.ListItem(label, Convert.ToString(row["BillRegID"])));
            }
            txtSelectedBillInfo.Text = string.Empty;
            txtSelectedCertifyingOfficer.Text = string.Empty;
            pnlSelectedPhoneEndUser.Visible = IsTelephoneBillType();
            txtSelectedPhoneNo.Text = string.Empty;
            txtSelectedEndUser.Text = string.Empty;
            pnlStdMaxUsage.Visible = false;
            txtStdMaxUsage.Text = "-";
            txtStdExcessUsage.Text = "0.00";
        }

        private bool IsTelephoneBillType()
        {
            string typeName = ddlPayBillType.SelectedItem != null ? ddlPayBillType.SelectedItem.Text.Trim() : string.Empty;
            return typeName.Equals("Telephone", StringComparison.OrdinalIgnoreCase);
        }

        private bool IsMultipleBillEligible()
        {
            if (IsTelephoneBillType()) return true;
            string typeName = ddlPayBillType.SelectedItem != null ? ddlPayBillType.SelectedItem.Text.Trim() : string.Empty;
            string subName = ddlPaySubCategory.SelectedItem != null ? ddlPaySubCategory.SelectedItem.Text.Trim() : string.Empty;
            bool isElectricity = typeName.Equals("Electricity", StringComparison.OrdinalIgnoreCase);
            bool isEdlOrLeco = subName.IndexOf("EDL", StringComparison.OrdinalIgnoreCase) >= 0 ||
                               subName.IndexOf("LECO", StringComparison.OrdinalIgnoreCase) >= 0;
            return isElectricity && isEdlOrLeco;
        }

        private string GetActiveFormatType()
        {
            if (CurrentMode != "Multiple" || !IsMultipleBillEligible()) return "STANDARD";
            if (IsTelephoneBillType()) return "TEL_BULK";
            string subName = ddlPaySubCategory.SelectedItem != null ? ddlPaySubCategory.SelectedItem.Text.Trim() : string.Empty;
            if (subName.IndexOf("EDL", StringComparison.OrdinalIgnoreCase) >= 0) return "EDL";
            if (subName.IndexOf("LECO", StringComparison.OrdinalIgnoreCase) >= 0) return "LECO";
            return "STANDARD";
        }

        private void ApplyModeAndFormatUI()
        {
            bool multiEligible = IsMultipleBillEligible();
            if (!multiEligible && CurrentMode == "Multiple")
            {
                CurrentMode = "Single";
                StagedItems = null;
            }

            btnModeMultiple.Visible = multiEligible;
            btnModeMultiple.Text = IsTelephoneBillType()
                ? "Bulk Grid Entry (Multiple Telephone Bills)"
                : "Pay as Multiple Bills (Master Invoice)";

            bool isMulti = CurrentMode == "Multiple" && multiEligible;
            btnModeSingle.CssClass = isMulti ? "btn btn-outline-primary mode-btn mr-2" : "btn btn-primary mode-btn mr-2";
            btnModeMultiple.CssClass = isMulti ? "btn btn-primary mode-btn" : "btn btn-outline-primary mode-btn";

            string fmt = GetActiveFormatType();
            bool isTelBulk = fmt == "TEL_BULK";

            lblMasterInvReq.Visible = isMulti;
            pnlSingleBillPicker.Visible = !isTelBulk;
            pnlAddLineBtn.Visible = isMulti && !isTelBulk;
            pnlStagedItems.Visible = isMulti && !isTelBulk;
            btnSavePayment.Text = isTelBulk
                ? "Save Bulk Telephone Payment"
                : (isMulti ? "Save Master Invoice Payment" : "Save Single Bill Payment");

            lblActiveFormatBadge.Text = "Format: " +
                (fmt == "TEL_BULK" ? "TELEPHONE BULK GRID"
                : (fmt == "EDL" ? "EDL (Image 1)"
                : (fmt == "LECO" ? "LECO (Image 2)"
                : (multiEligible ? "STANDARD (Single Bill)" : "STANDARD (Single Bill Only)"))));

            pnlFormatEDL.Visible = fmt == "EDL";
            pnlFormatLECO.Visible = fmt == "LECO";
            pnlFormatStandard.Visible = fmt == "STANDARD";
            pnlFormatTelBulk.Visible = isTelBulk;

            if (isTelBulk)
                BindTelephoneBulkGrid();
            else
                BindStagedGrid();
        }

        private void BindTelephoneBulkGrid()
        {
            int typeId, subId;
            bool hasType = int.TryParse(ddlPayBillType.SelectedValue, out typeId);
            bool hasSub = int.TryParse(ddlPaySubCategory.SelectedValue, out subId);

            string sql = @"
SELECT r.BillRegID,
       ISNULL(l.LocationName, r.StationName) AS LocationDisplay,
       r.AccountNumber,
       ISNULL(r.PhoneNumber, N'') AS PhoneNumber,
       ISNULL(r.EndUser, N'') AS EndUser,
       r.MaxUsageAmount
FROM dbo.Bill_Registrations r
LEFT JOIN dbo.Bill_Locations l ON r.LocationID = l.LocationID
WHERE r.IsActive = 1
  AND (@typeId IS NULL OR r.BillTypeID = @typeId)
  AND (@subId IS NULL OR r.SubCategoryID = @subId)
ORDER BY LocationDisplay, r.AccountNumber";

            DataTable dt = QueryTable(sql,
                new SqlParameter("@typeId", hasType ? (object)typeId : DBNull.Value),
                new SqlParameter("@subId", hasSub ? (object)subId : DBNull.Value));
            gvTelephoneBulk.DataSource = dt;
            gvTelephoneBulk.DataBind();
        }

        protected void gvTelephoneBulk_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType != DataControlRowType.DataRow) return;
            e.Row.Attributes["data-tel-row"] = "1";
            e.Row.Attributes["data-search"] = string.Join(" ",
                Convert.ToString(DataBinder.Eval(e.Row.DataItem, "PhoneNumber")),
                Convert.ToString(DataBinder.Eval(e.Row.DataItem, "LocationDisplay")),
                Convert.ToString(DataBinder.Eval(e.Row.DataItem, "AccountNumber")),
                Convert.ToString(DataBinder.Eval(e.Row.DataItem, "EndUser")));
        }

        protected void btnModeSingle_Click(object sender, EventArgs e)
        {
            HideStatus();
            CurrentMode = "Single";
            StagedItems = null;
            ApplyModeAndFormatUI();
        }

        protected void btnModeMultiple_Click(object sender, EventArgs e)
        {
            HideStatus();
            if (!IsMultipleBillEligible())
            {
                CurrentMode = "Single";
                StagedItems = null;
                ApplyModeAndFormatUI();
                ShowStatus("Multiple Bills mode is available for Electricity → EDL / LECO or Telephone bills.", false);
                return;
            }
            CurrentMode = "Multiple";
            StagedItems = GetActiveFormatType() == "TEL_BULK" ? null : CreateStagedSchema(GetActiveFormatType());
            ApplyModeAndFormatUI();
        }

        protected void ddlPayBillType_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadSubCategories();
            LoadRegisteredBills();
            if (CurrentMode == "Multiple")
            {
                StagedItems = CreateStagedSchema(GetActiveFormatType());
            }
            ApplyModeAndFormatUI();
        }

        protected void ddlPaySubCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadRegisteredBills();
            if (CurrentMode == "Multiple")
            {
                StagedItems = CreateStagedSchema(GetActiveFormatType());
            }
            ApplyModeAndFormatUI();
        }

        protected void ddlRegisteredBill_SelectedIndexChanged(object sender, EventArgs e)
        {
            int regId;
            if (!int.TryParse(ddlRegisteredBill.SelectedValue, out regId))
            {
                txtSelectedBillInfo.Text = string.Empty;
                txtSelectedCertifyingOfficer.Text = string.Empty;
                pnlSelectedPhoneEndUser.Visible = IsTelephoneBillType();
                txtSelectedPhoneNo.Text = string.Empty;
                txtSelectedEndUser.Text = string.Empty;
                pnlStdMaxUsage.Visible = false;
                txtStdMaxUsage.Text = "-";
                txtStdExcessUsage.Text = "0.00";
                return;
            }

            DataTable dt = QueryTable(@"
SELECT r.AccountNumber, ISNULL(l.LocationName, r.StationName) AS LocationDisplay,
       ISNULL(r.CertifyingOfficer, N'') AS CertifyingOfficer,
       ISNULL(r.PhoneNumber, N'') AS PhoneNumber,
       ISNULL(r.EndUser, N'') AS EndUser,
       r.MaxUsageAmount, t.TypeName
FROM dbo.Bill_Registrations r
LEFT JOIN dbo.Bill_Locations l ON r.LocationID = l.LocationID
INNER JOIN dbo.Bill_Types t ON r.BillTypeID = t.BillTypeID
WHERE r.BillRegID = @id", new SqlParameter("@id", regId));
            if (dt.Rows.Count == 0) return;

            string loc = Convert.ToString(dt.Rows[0]["LocationDisplay"]);
            string acc = Convert.ToString(dt.Rows[0]["AccountNumber"]);
            string officer = Convert.ToString(dt.Rows[0]["CertifyingOfficer"]);
            string phoneNo = Convert.ToString(dt.Rows[0]["PhoneNumber"]).Trim();
            string endUser = Convert.ToString(dt.Rows[0]["EndUser"]).Trim();
            string typeName = Convert.ToString(dt.Rows[0]["TypeName"]);
            object maxUsageObj = dt.Rows[0]["MaxUsageAmount"];
            txtSelectedBillInfo.Text = loc + " — " + acc;
            txtSelectedCertifyingOfficer.Text = officer;

            bool hasPhoneOrEndUser = !string.IsNullOrEmpty(phoneNo) || !string.IsNullOrEmpty(endUser);
            pnlSelectedPhoneEndUser.Visible = IsTelephoneBillType() || hasPhoneOrEndUser;
            txtSelectedPhoneNo.Text = string.IsNullOrEmpty(phoneNo) ? "-" : phoneNo;
            txtSelectedEndUser.Text = string.IsNullOrEmpty(endUser) ? "-" : endUser;

            bool showMax = typeName.Equals("Telephone", StringComparison.OrdinalIgnoreCase) && maxUsageObj != DBNull.Value;
            pnlStdMaxUsage.Visible = showMax;
            if (showMax)
            {
                decimal maxVal = Convert.ToDecimal(maxUsageObj);
                txtStdMaxUsage.Text = maxVal.ToString("N2");
                txtStdExcessUsage.Text = "0.00";
            }
            else
            {
                txtStdMaxUsage.Text = "-";
                txtStdExcessUsage.Text = "0.00";
            }
        }

        private DataTable CreateStagedSchema(string fmt)
        {
            var dt = new DataTable();
            dt.Columns.Add("BillRegID", typeof(int));
            dt.Columns.Add("SerialNo", typeof(int));
            if (fmt == "EDL")
            {
                dt.Columns.Add("LocationName", typeof(string));
                dt.Columns.Add("AccountNumber", typeof(string));
                dt.Columns.Add("FromDate", typeof(string));
                dt.Columns.Add("ToDate", typeof(string));
                dt.Columns.Add("Units", typeof(decimal));
                dt.Columns.Add("OpeningBalance", typeof(decimal));
                dt.Columns.Add("ElectricityCharge", typeof(decimal));
                dt.Columns.Add("FAC", typeof(decimal));
                dt.Columns.Add("TaxAmount", typeof(decimal));
                dt.Columns.Add("DrAdjustment", typeof(decimal));
                dt.Columns.Add("CrAdjustment", typeof(decimal));
                dt.Columns.Add("PaymentsAmount", typeof(decimal));
                dt.Columns.Add("PaymentDue", typeof(decimal));
                dt.Columns.Add("NetMonthlyCharge", typeof(decimal));
                dt.Columns.Add("PaidAmount", typeof(decimal));
                dt.Columns.Add("OutstandingAmount", typeof(decimal));
            }
            else if (fmt == "LECO")
            {
                dt.Columns.Add("LocationName", typeof(string));
                dt.Columns.Add("AccountNumber", typeof(string));
                dt.Columns.Add("BillMonth", typeof(string));
                dt.Columns.Add("MeterReading", typeof(string));
                dt.Columns.Add("Units", typeof(decimal));
                dt.Columns.Add("PaymentDue", typeof(decimal));
                dt.Columns.Add("MonthlyCharges", typeof(decimal));
                dt.Columns.Add("PaidAmount", typeof(decimal));
                dt.Columns.Add("OutstandingAmount", typeof(decimal));
            }
            else
            {
                dt.Columns.Add("LocationName", typeof(string));
                dt.Columns.Add("AccountNumber", typeof(string));
                dt.Columns.Add("BillMonth", typeof(string));
                dt.Columns.Add("OpeningBalance", typeof(decimal));
                dt.Columns.Add("MonthlyCharges", typeof(decimal));
                dt.Columns.Add("PaymentDue", typeof(decimal));
                dt.Columns.Add("PaidAmount", typeof(decimal));
                dt.Columns.Add("TaxAmount", typeof(decimal));
                dt.Columns.Add("NetMonthlyCharge", typeof(decimal));
                dt.Columns.Add("OutstandingAmount", typeof(decimal));
            }
            return dt;
        }

        private decimal ParseDec(string val)
        {
            decimal d;
            return decimal.TryParse((val ?? string.Empty).Trim(), out d) ? d : 0m;
        }

        private bool TryBuildLineRow(DataTable target, out string error)
        {
            error = null;
            int regId;
            if (!int.TryParse(ddlRegisteredBill.SelectedValue, out regId))
            {
                error = "Please select a Registered Bill.";
                return false;
            }

            DataTable regDt = QueryTable(@"
SELECT r.AccountNumber, ISNULL(l.LocationName, r.StationName) AS LocationDisplay
FROM dbo.Bill_Registrations r
LEFT JOIN dbo.Bill_Locations l ON r.LocationID = l.LocationID
WHERE r.BillRegID = @id",
                new SqlParameter("@id", regId));
            if (regDt.Rows.Count == 0)
            {
                error = "Selected Registered Bill was not found.";
                return false;
            }
            string accNo = Convert.ToString(regDt.Rows[0]["AccountNumber"]);
            string loc = Convert.ToString(regDt.Rows[0]["LocationDisplay"]);
            string fmt = GetActiveFormatType();
            int nextSerial = target.Rows.Count + 1;
            DataRow row = target.NewRow();
            row["BillRegID"] = regId;
            row["SerialNo"] = nextSerial;

            if (fmt == "EDL")
            {
                decimal openBal = ParseDec(txtEdlOpeningBal.Text);
                decimal elec = ParseDec(txtEdlElecCharge.Text);
                decimal fac = ParseDec(txtEdlFAC.Text);
                decimal tax = ParseDec(txtEdlTax.Text);
                decimal dr = ParseDec(txtEdlDrAdj.Text);
                decimal cr = ParseDec(txtEdlCrAdj.Text);
                decimal pay = ParseDec(txtEdlPayments.Text);
                decimal due = openBal + elec + fac + tax + dr - cr - pay;
                decimal net = elec + tax + dr - cr;

                row["LocationName"] = loc;
                row["AccountNumber"] = accNo;
                row["FromDate"] = txtEdlFromDate.Text;
                row["ToDate"] = txtEdlToDate.Text;
                row["Units"] = ParseDec(txtEdlUnits.Text);
                row["OpeningBalance"] = openBal;
                row["ElectricityCharge"] = elec;
                row["FAC"] = fac;
                row["TaxAmount"] = tax;
                row["DrAdjustment"] = dr;
                row["CrAdjustment"] = cr;
                row["PaymentsAmount"] = pay;
                decimal paid = ParseDec(txtEdlPaidAmount.Text);
                row["PaymentDue"] = due;
                row["NetMonthlyCharge"] = net;
                row["PaidAmount"] = paid;
                row["OutstandingAmount"] = due - paid;
            }
            else if (fmt == "LECO")
            {
                string month = (txtLecoMonth.Text ?? string.Empty).Trim();
                if (string.IsNullOrWhiteSpace(month)) { error = "Month is required."; return false; }

                decimal due = ParseDec(txtLecoPaymentDue.Text);
                decimal paid = ParseDec(txtLecoPaidAmount.Text);
                row["LocationName"] = loc;
                row["AccountNumber"] = accNo;
                row["BillMonth"] = month;
                row["MeterReading"] = (txtLecoReading.Text ?? string.Empty).Trim();
                row["Units"] = ParseDec(txtLecoUnit.Text);
                row["PaymentDue"] = due;
                row["MonthlyCharges"] = ParseDec(txtLecoMonthlyCharges.Text);
                row["PaidAmount"] = paid;
                row["OutstandingAmount"] = due - paid;
            }
            else
            {
                decimal openBal = ParseDec(txtStdOpeningBal.Text);
                decimal charges = ParseDec(txtStdAmount.Text);
                decimal totalDue = openBal + charges;
                decimal paid = ParseDec(txtStdPaidAmount.Text);
                decimal tax = ParseDec(txtStdTax.Text);
                decimal totalToPay = paid + tax;
                row["LocationName"] = loc;
                row["AccountNumber"] = accNo;
                row["BillMonth"] = (txtBillPeriodFrom.Text ?? "") + " - " + (txtBillPeriodTo.Text ?? "");
                row["OpeningBalance"] = openBal;
                row["MonthlyCharges"] = charges;
                row["PaymentDue"] = totalDue;
                row["PaidAmount"] = paid;
                row["TaxAmount"] = tax;
                row["NetMonthlyCharge"] = totalToPay;
                row["OutstandingAmount"] = totalDue - paid;
            }

            target.Rows.Add(row);
            return true;
        }

        protected void btnAddLineItem_Click(object sender, EventArgs e)
        {
            if (!CanModify()) return;
            string fmt = GetActiveFormatType();
            if (StagedItems == null) StagedItems = CreateStagedSchema(fmt);

            string err;
            if (!TryBuildLineRow(StagedItems, out err))
            {
                ShowStatus(err, false);
                return;
            }

            HideStatus();
            BindStagedGrid();
            ClearLineInputsOnly();
        }

        protected void gvStagedItems_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            if (StagedItems == null || e.RowIndex < 0 || e.RowIndex >= StagedItems.Rows.Count) return;
            StagedItems.Rows.RemoveAt(e.RowIndex);
            for (int i = 0; i < StagedItems.Rows.Count; i++)
                StagedItems.Rows[i]["SerialNo"] = i + 1;
            BindStagedGrid();
        }

        private void BindStagedGrid()
        {
            DataTable dt = StagedItems;
            gvStagedItems.DataSource = dt;
            gvStagedItems.DataBind();
            lblStagedCount.Text = dt != null ? dt.Rows.Count.ToString() : "0";
        }

        private void ClearLineInputsOnly()
        {
            ddlRegisteredBill.SelectedIndex = 0;
            txtSelectedBillInfo.Text = string.Empty;
            txtSelectedCertifyingOfficer.Text = string.Empty;
            txtEdlUnits.Text = string.Empty;
            txtEdlOpeningBal.Text = "0.00";
            txtEdlElecCharge.Text = "0.00";
            txtEdlFAC.Text = "0.00";
            txtEdlTax.Text = "0.00";
            txtEdlDrAdj.Text = "0.00";
            txtEdlCrAdj.Text = "0.00";
            txtEdlPayments.Text = "0.00";
            txtEdlPaymentDue.Text = "0.00";
            txtEdlNetCharge.Text = "0.00";
            txtEdlPaidAmount.Text = "0.00";
            txtEdlOutstanding.Text = "0.00";

            txtLecoReading.Text = string.Empty;
            txtLecoUnit.Text = string.Empty;
            txtLecoPaymentDue.Text = "0.00";
            txtLecoMonthlyCharges.Text = "0.00";
            txtLecoPaidAmount.Text = "0.00";
            txtLecoOutstanding.Text = "0.00";

            txtStdOpeningBal.Text = "0.00";
            txtStdAmount.Text = "0.00";
            txtStdPaidAmount.Text = "0.00";
            txtStdTax.Text = "0.00";
            txtStdTotalToPay.Text = "0.00";
            txtStdOutstanding.Text = "0.00";
            pnlStdMaxUsage.Visible = false;
            txtStdMaxUsage.Text = "-";
            txtStdExcessUsage.Text = "0.00";
        }

        private string SaveUploadedBillImage(out int rotationAngle)
        {
            rotationAngle = 0;
            int.TryParse(hfImageRotation.Value, out rotationAngle);
            rotationAngle = ((rotationAngle % 360) + 360) % 360;

            if (!fuBillImage.HasFile) return null;

            string ext = Path.GetExtension(fuBillImage.FileName ?? string.Empty).ToLowerInvariant();
            if (ext != ".jpg" && ext != ".jpeg" && ext != ".png" && ext != ".bmp" && ext != ".gif" && ext != ".webp" && ext != ".pdf")
                throw new InvalidOperationException("Unsupported bill file format. Please upload an Image (JPG, PNG, BMP, GIF, WEBP) or PDF.");

            string folderRel = "~/Uploads/BillImages";
            string folderAbs = Server.MapPath(folderRel);
            if (!Directory.Exists(folderAbs))
                Directory.CreateDirectory(folderAbs);

            string fileName = "bill_" + DateTime.Now.ToString("yyyyMMdd_HHmmss_fff") + ext;
            string absPath = Path.Combine(folderAbs, fileName);
            fuBillImage.SaveAs(absPath);

            if (rotationAngle != 0 && ext != ".webp" && ext != ".pdf")
                ApplyImageRotationToFile(absPath, rotationAngle);

            return folderRel + "/" + fileName;
        }

        private static void ApplyImageRotationToFile(string absPath, int angle)
        {
            RotateFlipType flip = RotateFlipType.RotateNoneFlipNone;
            if (angle == 90) flip = RotateFlipType.Rotate90FlipNone;
            else if (angle == 180) flip = RotateFlipType.Rotate180FlipNone;
            else if (angle == 270) flip = RotateFlipType.Rotate270FlipNone;
            if (flip == RotateFlipType.RotateNoneFlipNone) return;

            byte[] bytes = File.ReadAllBytes(absPath);
            using (var ms = new MemoryStream(bytes))
            using (var img = System.Drawing.Image.FromStream(ms))
            {
                img.RotateFlip(flip);
                ImageFormat fmt = ImageFormat.Png;
                string ext = Path.GetExtension(absPath).ToLowerInvariant();
                if (ext == ".jpg" || ext == ".jpeg") fmt = ImageFormat.Jpeg;
                else if (ext == ".bmp") fmt = ImageFormat.Bmp;
                else if (ext == ".gif") fmt = ImageFormat.Gif;
                img.Save(absPath, fmt);
            }
        }

        protected void btnSavePayment_Click(object sender, EventArgs e)
        {
            if (!CanModify()) return;

            int typeId, subId;
            if (!int.TryParse(ddlPayBillType.SelectedValue, out typeId) ||
                !int.TryParse(ddlPaySubCategory.SelectedValue, out subId))
            {
                ShowStatus("Please select Bill Type and Sub Category.", false);
                return;
            }

            DateTime periodFrom, periodTo;
            if (!DateTime.TryParse(txtBillPeriodFrom.Text, out periodFrom) ||
                !DateTime.TryParse(txtBillPeriodTo.Text, out periodTo))
            {
                ShowStatus("Please select valid Bill Period From and To dates.", false);
                return;
            }
            if (periodTo < periodFrom)
            {
                ShowStatus("Bill Period To date cannot be earlier than From date.", false);
                return;
            }
            string billPeriod = periodFrom.ToString("dd/MM/yyyy") + " - " + periodTo.ToString("dd/MM/yyyy");

            string fmt = GetActiveFormatType();
            string masterInv = (txtMasterInvoiceNo.Text ?? string.Empty).Trim();
            if (CurrentMode == "Multiple" && string.IsNullOrWhiteSpace(masterInv))
            {
                ShowStatus("Invoice Number is required for Multiple Bill Payment.", false);
                return;
            }

            DataTable itemsToSave;
            if (CurrentMode == "Single")
            {
                itemsToSave = CreateStagedSchema("STANDARD");
                string err;
                if (!TryBuildLineRow(itemsToSave, out err))
                {
                    ShowStatus(err, false);
                    return;
                }
            }
            else if (fmt == "TEL_BULK")
            {
                itemsToSave = new DataTable();
                itemsToSave.Columns.Add("BillRegID", typeof(int));
                itemsToSave.Columns.Add("SerialNo", typeof(int));
                itemsToSave.Columns.Add("LocationName", typeof(string));
                itemsToSave.Columns.Add("AccountNumber", typeof(string));
                itemsToSave.Columns.Add("BillMonth", typeof(string));
                itemsToSave.Columns.Add("MeterReading", typeof(string));
                itemsToSave.Columns.Add("MonthlyCharges", typeof(decimal));
                itemsToSave.Columns.Add("TaxAmount", typeof(decimal));
                itemsToSave.Columns.Add("NetMonthlyCharge", typeof(decimal));
                itemsToSave.Columns.Add("PaymentsAmount", typeof(decimal));
                itemsToSave.Columns.Add("PaymentDue", typeof(decimal));
                itemsToSave.Columns.Add("Remarks", typeof(string));

                int sno = 0;
                foreach (GridViewRow gr in gvTelephoneBulk.Rows)
                {
                    if (gr.RowType != DataControlRowType.DataRow) continue;
                    var chk = gr.FindControl("chkTelInclude") as CheckBox;
                    var txtPhone = gr.FindControl("txtTelPhone") as TextBox;
                    var txtChg = gr.FindControl("txtTelCharges") as TextBox;
                    var txtTax = gr.FindControl("txtTelTax") as TextBox;
                    var txtPay = gr.FindControl("txtTelPayment") as TextBox;

                    decimal chg = ParseDec(txtChg?.Text);
                    decimal tax = ParseDec(txtTax?.Text);
                    decimal totalChg = chg + tax;
                    decimal payAmt = ParseDec(txtPay?.Text);

                    bool include = (chk != null && chk.Checked) || chg > 0 || tax > 0 || payAmt > 0;
                    if (!include) continue;

                    sno++;
                    int regId = Convert.ToInt32(gvTelephoneBulk.DataKeys[gr.RowIndex].Values["BillRegID"]);
                    string accNo = Convert.ToString(gvTelephoneBulk.DataKeys[gr.RowIndex].Values["AccountNumber"]);
                    string locDisp = Convert.ToString(gvTelephoneBulk.DataKeys[gr.RowIndex].Values["LocationDisplay"]);
                    object maxObj = gvTelephoneBulk.DataKeys[gr.RowIndex].Values["MaxUsageAmount"];
                    string maxStr = (maxObj == null || maxObj == DBNull.Value) ? "-" : Convert.ToDecimal(maxObj).ToString("N2");
                    string phone = (txtPhone?.Text ?? string.Empty).Trim();

                    DataRow nr = itemsToSave.NewRow();
                    nr["BillRegID"] = regId;
                    nr["SerialNo"] = sno;
                    nr["LocationName"] = locDisp;
                    nr["AccountNumber"] = accNo;
                    nr["BillMonth"] = billPeriod;
                    nr["MeterReading"] = phone;
                    nr["MonthlyCharges"] = chg;
                    nr["TaxAmount"] = tax;
                    nr["NetMonthlyCharge"] = totalChg;
                    nr["PaymentsAmount"] = payAmt;
                    nr["PaymentDue"] = totalChg;
                    nr["Remarks"] = maxStr;
                    itemsToSave.Rows.Add(nr);
                }

                if (itemsToSave.Rows.Count == 0)
                {
                    ShowStatus("Please enter amounts or select at least one Telephone bill row in the grid.", false);
                    return;
                }
            }
            else
            {
                itemsToSave = StagedItems;
                if (itemsToSave == null || itemsToSave.Rows.Count == 0)
                {
                    ShowStatus("Please add at least one bill to the Master Invoice list before saving.", false);
                    return;
                }
            }

            string imagePath;
            int rotAngle;
            try
            {
                imagePath = SaveUploadedBillImage(out rotAngle);
            }
            catch (Exception ex)
            {
                ShowStatus(ex.Message, false);
                return;
            }

            decimal totalDue = 0m;
            decimal totalNet = 0m;
            foreach (DataRow r in itemsToSave.Rows)
            {
                decimal due = Convert.ToDecimal(r["PaymentDue"]);
                totalDue += due;
                if (fmt == "TEL_BULK") totalNet += Convert.ToDecimal(r["PaymentsAmount"]);
                else if (fmt == "EDL" || fmt == "STANDARD") totalNet += Convert.ToDecimal(r["NetMonthlyCharge"]);
                else if (fmt == "LECO") totalNet += Convert.ToDecimal(r["MonthlyCharges"]);
                else totalNet += due;
            }

            using (var con = new SqlConnection(ConnStr))
            {
                con.Open();
                using (var tx = con.BeginTransaction())
                {
                    try
                    {
                        int batchId;
                        using (var cmdHdr = new SqlCommand(@"
INSERT INTO dbo.Bill_Payment_Headers
(PaymentMode, MasterInvoiceNo, InvoiceTitle, CategorySubtitle, BillTypeID, SubCategoryID, FormatType, BillPeriod, BillPeriodFrom, BillPeriodTo, PaymentDate, BillImagePath, ImageRotation, TotalPaymentDue, TotalNetCharge, Remarks, CreatedBy)
VALUES
(@mode, @inv, @title, @subTitle, @typeId, @subId, @fmt, @period, @pFrom, @pTo, @payDate, @imgPath, @rot, @totDue, @totNet, @rem, @actor);
SELECT CAST(SCOPE_IDENTITY() AS INT);", con, tx))
                        {
                            cmdHdr.Parameters.AddWithValue("@mode", CurrentMode);
                            cmdHdr.Parameters.AddWithValue("@inv", string.IsNullOrWhiteSpace(masterInv) ? (object)DBNull.Value : masterInv);
                            string monthLabel = periodTo.ToString("MMMM yyyy").ToUpperInvariant();
                            string subLabel = ddlPaySubCategory.SelectedItem != null ? ddlPaySubCategory.SelectedItem.Text.Trim().ToUpperInvariant() : "";
                            string autoTitle = fmt == "LECO"
                                ? string.Format("MONTH OF {0} MASTER INVOICE (LECO) PAYMENT DETAILS ({1})", monthLabel, billPeriod)
                                : string.Format("MONTH OF {0} MASTER INVOICE ({1}) PAYMENT DETAILS ({2})", monthLabel, subLabel, billPeriod);
                            cmdHdr.Parameters.AddWithValue("@title", autoTitle);
                            cmdHdr.Parameters.AddWithValue("@subTitle", DBNull.Value);
                            cmdHdr.Parameters.AddWithValue("@typeId", typeId);
                            cmdHdr.Parameters.AddWithValue("@subId", subId);
                            cmdHdr.Parameters.AddWithValue("@fmt", fmt);
                            cmdHdr.Parameters.AddWithValue("@period", billPeriod);
                            cmdHdr.Parameters.AddWithValue("@pFrom", periodFrom.Date);
                            cmdHdr.Parameters.AddWithValue("@pTo", periodTo.Date);
                            cmdHdr.Parameters.AddWithValue("@payDate", DateTime.Today);
                            cmdHdr.Parameters.AddWithValue("@imgPath", string.IsNullOrEmpty(imagePath) ? (object)DBNull.Value : imagePath);
                            cmdHdr.Parameters.AddWithValue("@rot", rotAngle);
                            cmdHdr.Parameters.AddWithValue("@totDue", totalDue);
                            cmdHdr.Parameters.AddWithValue("@totNet", totalNet);
                            cmdHdr.Parameters.AddWithValue("@rem", DBNull.Value);
                            cmdHdr.Parameters.AddWithValue("@actor", CurrentActor);
                            batchId = Convert.ToInt32(cmdHdr.ExecuteScalar());
                        }

                        foreach (DataRow r in itemsToSave.Rows)
                        {
                            using (var cmdItem = new SqlCommand(@"
INSERT INTO dbo.Bill_Payment_Items
(PaymentBatchID, BillRegID, SerialNo, RegionCode, LocationName, ConnectionType, AccountNumber, FromDate, ToDate, Units,
 OpeningBalance, ElectricityCharge, FAC, TaxAmount, DrAdjustment, CrAdjustment, PaymentsAmount, PaymentDue, NetMonthlyCharge,
 BillMonth, MeterReading, MonthlyCharges, Remarks)
VALUES
(@batchId, @regId, @sno, @region, @loc, @connType, @acc, @fromDt, @toDt, @units,
 @openBal, @elec, @fac, @tax, @dr, @cr, @payAmt, @due, @net,
 @bMonth, @reading, @monChg, @rem);", con, tx))
                            {
                                cmdItem.Parameters.AddWithValue("@batchId", batchId);
                                cmdItem.Parameters.AddWithValue("@regId", Convert.ToInt32(r["BillRegID"]));
                                cmdItem.Parameters.AddWithValue("@sno", Convert.ToInt32(r["SerialNo"]));
                                cmdItem.Parameters.AddWithValue("@region", HasCol(r, "RegionCode") ? ValOrDbNull(r["RegionCode"]) : DBNull.Value);
                                cmdItem.Parameters.AddWithValue("@loc", Convert.ToString(r["LocationName"]));
                                cmdItem.Parameters.AddWithValue("@connType", HasCol(r, "ConnectionType") ? ValOrDbNull(r["ConnectionType"]) : DBNull.Value);
                                cmdItem.Parameters.AddWithValue("@acc", Convert.ToString(r["AccountNumber"]));
                                cmdItem.Parameters.AddWithValue("@fromDt", HasCol(r, "FromDate") ? ParseDateOrNull(r["FromDate"]) : DBNull.Value);
                                cmdItem.Parameters.AddWithValue("@toDt", HasCol(r, "ToDate") ? ParseDateOrNull(r["ToDate"]) : DBNull.Value);
                                cmdItem.Parameters.AddWithValue("@units", HasCol(r, "Units") ? r["Units"] : DBNull.Value);
                                cmdItem.Parameters.AddWithValue("@openBal", HasCol(r, "OpeningBalance") ? Convert.ToDecimal(r["OpeningBalance"]) : 0m);
                                cmdItem.Parameters.AddWithValue("@elec", HasCol(r, "ElectricityCharge") ? Convert.ToDecimal(r["ElectricityCharge"]) : 0m);
                                cmdItem.Parameters.AddWithValue("@fac", HasCol(r, "FAC") ? Convert.ToDecimal(r["FAC"]) : 0m);
                                cmdItem.Parameters.AddWithValue("@tax", HasCol(r, "TaxAmount") ? Convert.ToDecimal(r["TaxAmount"]) : 0m);
                                cmdItem.Parameters.AddWithValue("@dr", HasCol(r, "DrAdjustment") ? Convert.ToDecimal(r["DrAdjustment"]) : 0m);
                                cmdItem.Parameters.AddWithValue("@cr", HasCol(r, "CrAdjustment") ? Convert.ToDecimal(r["CrAdjustment"]) : 0m);
                                cmdItem.Parameters.AddWithValue("@payAmt", HasCol(r, "PaymentsAmount") ? Convert.ToDecimal(r["PaymentsAmount"]) : Convert.ToDecimal(r["PaidAmount"]));
                                cmdItem.Parameters.AddWithValue("@due", Convert.ToDecimal(r["PaymentDue"]));
                                cmdItem.Parameters.AddWithValue("@net", HasCol(r, "NetMonthlyCharge") ? Convert.ToDecimal(r["NetMonthlyCharge"]) : Convert.ToDecimal(r["PaidAmount"]));
                                cmdItem.Parameters.AddWithValue("@bMonth", HasCol(r, "BillMonth") ? ValOrDbNull(r["BillMonth"]) : DBNull.Value);
                                cmdItem.Parameters.AddWithValue("@reading", HasCol(r, "MeterReading") ? ValOrDbNull(r["MeterReading"]) : DBNull.Value);
                                cmdItem.Parameters.AddWithValue("@monChg", HasCol(r, "MonthlyCharges") ? Convert.ToDecimal(r["MonthlyCharges"]) : 0m);
                                cmdItem.Parameters.AddWithValue("@rem", HasCol(r, "Remarks") ? ValOrDbNull(r["Remarks"]) : (HasCol(r, "PaidAmount") ? ("Paid: " + Convert.ToDecimal(r["PaidAmount"]).ToString("N2")) : (object)DBNull.Value));
                                cmdItem.ExecuteNonQuery();
                            }
                        }

                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }

            ResetEntryForm();
            BindPaymentBatches();
            ShowStatus("Bill payment saved successfully.", true);
        }

        private static bool HasCol(DataRow r, string col) => r.Table.Columns.Contains(col);

        private static object ValOrDbNull(object val)
        {
            string s = Convert.ToString(val);
            return string.IsNullOrWhiteSpace(s) ? (object)DBNull.Value : s.Trim();
        }

        private static object ParseDateOrNull(object val)
        {
            DateTime dt;
            return DateTime.TryParse(Convert.ToString(val), out dt) ? (object)dt.Date : DBNull.Value;
        }

        protected void btnResetPayment_Click(object sender, EventArgs e)
        {
            HideStatus();
            ResetEntryForm();
        }

        private void ResetEntryForm()
        {
            txtMasterInvoiceNo.Text = string.Empty;
            hfImageRotation.Value = "0";
            ClearLineInputsOnly();
            string fmt = GetActiveFormatType();
            StagedItems = (CurrentMode == "Multiple" && fmt != "TEL_BULK") ? CreateStagedSchema(fmt) : null;
            BindStagedGrid();
            if (fmt == "TEL_BULK")
                BindTelephoneBulkGrid();
        }

        // ================= HISTORY, VIEW, ROTATE SAVED, EXCEL & PDF =================

        private void BindPaymentBatches()
        {
            DataTable dt = QueryTable(@"
SELECT h.PaymentBatchID, h.PaymentMode, ISNULL(h.MasterInvoiceNo, N'-') AS MasterInvoiceNo,
       t.TypeName, s.SubCategoryName, h.FormatType,
       ISNULL(NULLIF(LTRIM(RTRIM(h.BillPeriod)), N''), CONVERT(VARCHAR(10), h.PaymentDate, 103)) AS BillPeriodDisplay,
       (SELECT COUNT(*) FROM dbo.Bill_Payment_Items i WHERE i.PaymentBatchID = h.PaymentBatchID) AS ItemCount,
       h.TotalPaymentDue, h.TotalNetCharge, h.BillImagePath
FROM dbo.Bill_Payment_Headers h
INNER JOIN dbo.Bill_Types t ON h.BillTypeID = t.BillTypeID
INNER JOIN dbo.Bill_SubCategories s ON h.SubCategoryID = s.SubCategoryID
ORDER BY h.PaymentBatchID DESC");
            gvPaymentBatches.DataSource = dt;
            gvPaymentBatches.DataBind();
        }

        protected void gvPaymentBatches_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType != DataControlRowType.DataRow) return;
            e.Row.Attributes["data-pay-row"] = "1";
            e.Row.Attributes["data-search"] = string.Join(" ",
                Convert.ToString(DataBinder.Eval(e.Row.DataItem, "PaymentMode")),
                Convert.ToString(DataBinder.Eval(e.Row.DataItem, "MasterInvoiceNo")),
                Convert.ToString(DataBinder.Eval(e.Row.DataItem, "TypeName")),
                Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SubCategoryName")),
                Convert.ToString(DataBinder.Eval(e.Row.DataItem, "FormatType")));
        }

        protected void gvPaymentBatches_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int batchId;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out batchId)) return;

            if (e.CommandName == "ViewBatch")
            {
                LoadBatchDetail(batchId);
            }
            else if (e.CommandName == "ExportExcel")
            {
                ExportBatchToExcel(batchId);
            }
            else if (e.CommandName == "ExportPdf")
            {
                ExportBatchToPdf(batchId);
            }
            else if (e.CommandName == "DeleteBatch")
            {
                if (!CanModify()) return;
                ExecuteNonQuery("DELETE FROM dbo.Bill_Payment_Headers WHERE PaymentBatchID = @id",
                    new SqlParameter("@id", batchId));
                if (hfDetailBatchId.Value == batchId.ToString())
                    pnlBatchDetail.Visible = false;
                BindPaymentBatches();
                ShowStatus("Bill payment batch deleted.", true);
            }
        }

        private void LoadBatchDetail(int batchId)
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
            hfDetailBatchId.Value = batchId.ToString();
            lblDetailTitle.Text = string.Format("Payment #{0} | {1} | {2} - {3} ({4})",
                batchId, hr["MasterInvoiceNo"], hr["TypeName"], hr["SubCategoryName"], fmt);

            string itemSql;
            if (fmt == "EDL")
            {
                itemSql = @"
SELECT SerialNo AS [S/no], LocationName AS [Location],
       AccountNumber AS [Account No], CONVERT(VARCHAR(10), FromDate, 103) AS [From Date], CONVERT(VARCHAR(10), ToDate, 103) AS [To Date],
       Units, OpeningBalance AS [Opening Balance], ElectricityCharge AS [Electricity Charge], FAC, TAX = TaxAmount,
       DrAdjustment AS [DR Adjustment], CrAdjustment AS [CR Adjustment], PaymentsAmount AS [Payments],
       PaymentDue AS [Payment Due], NetMonthlyCharge AS [Elec Charge+Tax+Dr-Cr]
FROM dbo.Bill_Payment_Items WHERE PaymentBatchID = @id ORDER BY SerialNo";
            }
            else if (fmt == "LECO")
            {
                itemSql = @"
SELECT SerialNo AS [Sr.no], LocationName AS [Location],
       AccountNumber AS [Account No], BillMonth AS [Month], MeterReading AS [Reading],
       Units AS [Unit], PaymentDue AS [Payment Due], MonthlyCharges AS [Monthly Charges]
FROM dbo.Bill_Payment_Items WHERE PaymentBatchID = @id ORDER BY SerialNo";
            }
            else if (fmt == "TEL_BULK")
            {
                itemSql = @"
SELECT SerialNo AS [S/No], MeterReading AS [Phone Number],
       (LocationName + N' - ' + AccountNumber) AS [Account / Location],
       ISNULL(Remarks, N'-') AS [Max Usage Limit (Rs.)],
       MonthlyCharges AS [Charges for Bill Period],
       TaxAmount AS [Tax],
       NetMonthlyCharge AS [Total Charges for Bill Period],
       PaymentsAmount AS [Total Payment]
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

            gvBatchDetailItems.DataSource = QueryTable(itemSql, new SqlParameter("@id", batchId));
            gvBatchDetailItems.DataBind();

            string imgPath = Convert.ToString(hr["BillImagePath"]);
            pnlDetailImage.Visible = !string.IsNullOrWhiteSpace(imgPath);
            if (pnlDetailImage.Visible)
            {
                bool isPdf = imgPath.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase);
                string resolvedUrl = ResolveUrl(imgPath) + "?v=" + DateTime.Now.Ticks;
                lnkOpenSavedFile.Visible = true;
                lnkOpenSavedFile.NavigateUrl = resolvedUrl;
                imgSavedBill.Visible = !isPdf;
                frmSavedPdf.Visible = isPdf;
                btnRotateSavedLeft.Visible = !isPdf;
                btnRotateSavedRight.Visible = !isPdf;
                if (isPdf)
                    frmSavedPdf.Attributes["src"] = resolvedUrl;
                else
                    imgSavedBill.ImageUrl = resolvedUrl;
            }

            pnlBatchDetail.Visible = true;
        }

        protected void btnCloseDetail_Click(object sender, EventArgs e)
        {
            pnlBatchDetail.Visible = false;
        }

        protected void btnRotateSavedLeft_Click(object sender, EventArgs e)
        {
            RotateSavedBatchImage(270);
        }

        protected void btnRotateSavedRight_Click(object sender, EventArgs e)
        {
            RotateSavedBatchImage(90);
        }

        private void RotateSavedBatchImage(int delta)
        {
            if (!CanModify()) return;
            int batchId;
            if (!int.TryParse(hfDetailBatchId.Value, out batchId)) return;

            DataTable dt = QueryTable("SELECT BillImagePath, ImageRotation FROM dbo.Bill_Payment_Headers WHERE PaymentBatchID = @id",
                new SqlParameter("@id", batchId));
            if (dt.Rows.Count == 0) return;

            string relPath = Convert.ToString(dt.Rows[0]["BillImagePath"]);
            if (string.IsNullOrWhiteSpace(relPath)) return;
            if (relPath.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
            {
                ShowStatus("Rotation is only available for image files.", false);
                return;
            }

            string absPath = Server.MapPath(relPath);
            if (!File.Exists(absPath))
            {
                ShowStatus("Bill image file not found on server.", false);
                return;
            }

            ApplyImageRotationToFile(absPath, delta);
            int curRot = Convert.ToInt32(dt.Rows[0]["ImageRotation"]);
            int newRot = (curRot + delta) % 360;
            ExecuteNonQuery("UPDATE dbo.Bill_Payment_Headers SET ImageRotation = @rot WHERE PaymentBatchID = @id",
                new SqlParameter("@rot", newRot),
                new SqlParameter("@id", batchId));

            LoadBatchDetail(batchId);
            ShowStatus("Saved bill image rotated.", true);
        }

        protected void btnDetailExcel_Click(object sender, EventArgs e)
        {
            int batchId;
            if (int.TryParse(hfDetailBatchId.Value, out batchId))
                ExportBatchToExcel(batchId);
        }

        protected void btnDetailPdf_Click(object sender, EventArgs e)
        {
            int batchId;
            if (int.TryParse(hfDetailBatchId.Value, out batchId))
                ExportBatchToPdf(batchId);
        }

        private void ExportBatchToExcel(int batchId)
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
            DataTable items = QueryTable("SELECT * FROM dbo.Bill_Payment_Items WHERE PaymentBatchID = @id ORDER BY SerialNo",
                new SqlParameter("@id", batchId));

            ExcelPackage.License.SetNonCommercialOrganization("SLCG");
            using (var pkg = new ExcelPackage())
            {
                var ws = pkg.Workbook.Worksheets.Add("Bill Payment");
                string title = string.IsNullOrWhiteSpace(Convert.ToString(hr["InvoiceTitle"]))
                    ? string.Format("{0} - {1} MASTER INVOICE ({2})", hr["TypeName"], hr["SubCategoryName"], hr["MasterInvoiceNo"])
                    : Convert.ToString(hr["InvoiceTitle"]);
                string subTitle = string.IsNullOrWhiteSpace(Convert.ToString(hr["CategorySubtitle"]))
                    ? string.Format("Invoice Number: {0} | Bill Period: {1}", hr["MasterInvoiceNo"], hr["BillPeriod"])
                    : Convert.ToString(hr["CategorySubtitle"]);

                int totalCols = fmt == "EDL" ? 15 : (fmt == "LECO" ? 8 : (fmt == "TEL_BULK" ? 8 : 10));

                ws.Cells[1, 1, 1, totalCols].Merge = true;
                ws.Cells[1, 1].Value = title;
                ws.Cells[1, 1].Style.Font.Bold = true;
                ws.Cells[1, 1].Style.Font.UnderLine = true;
                ws.Cells[1, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                ws.Cells[3, 1, 3, totalCols].Merge = true;
                ws.Cells[3, 1].Value = subTitle;
                ws.Cells[3, 1].Style.Font.Bold = true;
                ws.Cells[3, 1].Style.Font.UnderLine = true;
                ws.Cells[3, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                int rIdx = 4;
                if (fmt == "EDL")
                {
                    string[] headers = { "S/no", "Location", "Account No", "From Date", "To Date", "Units",
                        "Opening Balance", "Electricity Charge", "FAC", "TAX", "DR Adjustment", "CR Adjustment", "Payments", "Payment Due", "Electricity Charge+Tax+Dr-Cr" };
                    for (int c = 0; c < headers.Length; c++) ws.Cells[rIdx, c + 1].Value = headers[c];
                    StyleHeaderRow(ws, rIdx, totalCols);

                    foreach (DataRow r in items.Rows)
                    {
                        rIdx++;
                        ws.Cells[rIdx, 1].Value = Convert.ToInt32(r["SerialNo"]).ToString("00");
                        ws.Cells[rIdx, 2].Value = Convert.ToString(r["LocationName"]);
                        ws.Cells[rIdx, 3].Value = Convert.ToString(r["AccountNumber"]);
                        ws.Cells[rIdx, 4].Value = r["FromDate"] == DBNull.Value ? "" : Convert.ToDateTime(r["FromDate"]).ToString("dd/MM/yyyy");
                        ws.Cells[rIdx, 5].Value = r["ToDate"] == DBNull.Value ? "" : Convert.ToDateTime(r["ToDate"]).ToString("dd/MM/yyyy");
                        ws.Cells[rIdx, 6].Value = r["Units"] == DBNull.Value ? 0m : Convert.ToDecimal(r["Units"]);
                        ws.Cells[rIdx, 7].Value = Convert.ToDecimal(r["OpeningBalance"]);
                        ws.Cells[rIdx, 8].Value = Convert.ToDecimal(r["ElectricityCharge"]);
                        ws.Cells[rIdx, 9].Value = Convert.ToDecimal(r["FAC"]);
                        ws.Cells[rIdx, 10].Value = Convert.ToDecimal(r["TaxAmount"]);
                        ws.Cells[rIdx, 11].Value = Convert.ToDecimal(r["DrAdjustment"]);
                        ws.Cells[rIdx, 12].Value = Convert.ToDecimal(r["CrAdjustment"]);
                        ws.Cells[rIdx, 13].Value = Convert.ToDecimal(r["PaymentsAmount"]);
                        ws.Cells[rIdx, 14].Value = Convert.ToDecimal(r["PaymentDue"]);
                        ws.Cells[rIdx, 15].Value = Convert.ToDecimal(r["NetMonthlyCharge"]);

                        ws.Cells[rIdx, 7, rIdx, 15].Style.Numberformat.Format = "#,##0.00";
                        ws.Cells[rIdx, 15].Style.Fill.PatternType = ExcelFillStyle.Solid;
                        ws.Cells[rIdx, 15].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(251, 213, 181));
                        ws.Cells[rIdx, 15].Style.Font.Bold = true;
                        StyleDataRow(ws, rIdx, totalCols);
                    }

                    rIdx++;
                    ws.Cells[rIdx, 1].Value = "TOTAL";
                    ws.Cells[rIdx, 1].Style.Font.Bold = true;
                    ws.Cells[rIdx, 14].Value = Convert.ToDecimal(hr["TotalPaymentDue"]);
                    ws.Cells[rIdx, 15].Value = Convert.ToDecimal(hr["TotalNetCharge"]);
                    ws.Cells[rIdx, 14, rIdx, 15].Style.Numberformat.Format = "#,##0.00";
                    ws.Cells[rIdx, 14, rIdx, 15].Style.Font.Bold = true;
                    StyleDataRow(ws, rIdx, totalCols);
                }
                else if (fmt == "LECO")
                {
                    string[] headers = { "Sr.no", "Location", "Account no", "Month", "Reading", "Unit", "Payment Due", "Monthly Charges" };
                    for (int c = 0; c < headers.Length; c++) ws.Cells[rIdx, c + 1].Value = headers[c];
                    StyleHeaderRow(ws, rIdx, totalCols);

                    foreach (DataRow r in items.Rows)
                    {
                        rIdx++;
                        ws.Cells[rIdx, 1].Value = Convert.ToInt32(r["SerialNo"]).ToString("00");
                        ws.Cells[rIdx, 2].Value = Convert.ToString(r["LocationName"]);
                        ws.Cells[rIdx, 3].Value = Convert.ToString(r["AccountNumber"]);
                        ws.Cells[rIdx, 4].Value = Convert.ToString(r["BillMonth"]);
                        ws.Cells[rIdx, 5].Value = Convert.ToString(r["MeterReading"]);
                        ws.Cells[rIdx, 6].Value = r["Units"] == DBNull.Value ? 0m : Convert.ToDecimal(r["Units"]);
                        ws.Cells[rIdx, 7].Value = Convert.ToDecimal(r["PaymentDue"]);
                        ws.Cells[rIdx, 8].Value = Convert.ToDecimal(r["MonthlyCharges"]);

                        ws.Cells[rIdx, 7, rIdx, 8].Style.Numberformat.Format = "#,##0.00";
                        ws.Cells[rIdx, 7].Style.Fill.PatternType = ExcelFillStyle.Solid;
                        ws.Cells[rIdx, 7].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(251, 213, 181));
                        ws.Cells[rIdx, 7].Style.Font.Bold = true;
                        StyleDataRow(ws, rIdx, totalCols);
                    }

                    rIdx++;
                    ws.Cells[rIdx, 1].Value = "TOTAL";
                    ws.Cells[rIdx, 1].Style.Font.Bold = true;
                    ws.Cells[rIdx, 7].Value = Convert.ToDecimal(hr["TotalPaymentDue"]);
                    ws.Cells[rIdx, 8].Value = Convert.ToDecimal(hr["TotalNetCharge"]);
                    ws.Cells[rIdx, 7, rIdx, 8].Style.Numberformat.Format = "#,##0.00";
                    ws.Cells[rIdx, 7, rIdx, 8].Style.Font.Bold = true;
                    StyleDataRow(ws, rIdx, totalCols);
                }
                else if (fmt == "TEL_BULK")
                {
                    string[] headers = { "S/No", "Phone Number", "Account / Location", "Max Usage Limit (Rs.)", "Charges for Bill Period", "Tax", "Total Charges for Bill Period", "Total Payment" };
                    int telCols = headers.Length;
                    for (int c = 0; c < headers.Length; c++) ws.Cells[rIdx, c + 1].Value = headers[c];
                    StyleHeaderRow(ws, rIdx, telCols);

                    foreach (DataRow r in items.Rows)
                    {
                        rIdx++;
                        ws.Cells[rIdx, 1].Value = Convert.ToInt32(r["SerialNo"]).ToString("00");
                        ws.Cells[rIdx, 2].Value = Convert.ToString(r["MeterReading"]);
                        ws.Cells[rIdx, 3].Value = Convert.ToString(r["LocationName"]) + " - " + Convert.ToString(r["AccountNumber"]);
                        ws.Cells[rIdx, 4].Value = Convert.ToString(r["Remarks"]);
                        ws.Cells[rIdx, 5].Value = Convert.ToDecimal(r["MonthlyCharges"]);
                        ws.Cells[rIdx, 6].Value = Convert.ToDecimal(r["TaxAmount"]);
                        ws.Cells[rIdx, 7].Value = Convert.ToDecimal(r["NetMonthlyCharge"]);
                        ws.Cells[rIdx, 8].Value = Convert.ToDecimal(r["PaymentsAmount"]);
                        ws.Cells[rIdx, 5, rIdx, 8].Style.Numberformat.Format = "#,##0.00";
                        ws.Cells[rIdx, 8].Style.Fill.PatternType = ExcelFillStyle.Solid;
                        ws.Cells[rIdx, 8].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(209, 231, 221));
                        ws.Cells[rIdx, 8].Style.Font.Bold = true;
                        StyleDataRow(ws, rIdx, telCols);
                    }

                    rIdx++;
                    ws.Cells[rIdx, 1].Value = "TOTAL";
                    ws.Cells[rIdx, 1].Style.Font.Bold = true;
                    ws.Cells[rIdx, 7].Value = Convert.ToDecimal(hr["TotalPaymentDue"]);
                    ws.Cells[rIdx, 8].Value = Convert.ToDecimal(hr["TotalNetCharge"]);
                    ws.Cells[rIdx, 7, rIdx, 8].Style.Numberformat.Format = "#,##0.00";
                    ws.Cells[rIdx, 7, rIdx, 8].Style.Font.Bold = true;
                    StyleDataRow(ws, rIdx, telCols);
                }
                else
                {
                    string[] headers = { "S/No", "Location", "Account No", "Bill Period", "Opening Balance", "Charges for Bill Period", "Payment for Bill Period", "Tax", "Total to Pay for Bill Period", "Outstanding" };
                    int stdCols = headers.Length;
                    for (int c = 0; c < headers.Length; c++) ws.Cells[rIdx, c + 1].Value = headers[c];
                    StyleHeaderRow(ws, rIdx, stdCols);

                    foreach (DataRow r in items.Rows)
                    {
                        rIdx++;
                        decimal openVal = Convert.ToDecimal(r["OpeningBalance"]);
                        decimal chgVal = Convert.ToDecimal(r["MonthlyCharges"]);
                        decimal dueVal = Convert.ToDecimal(r["PaymentDue"]);
                        decimal paidVal = Convert.ToDecimal(r["PaymentsAmount"]);
                        decimal taxVal = Convert.ToDecimal(r["TaxAmount"]);
                        decimal netVal = Convert.ToDecimal(r["NetMonthlyCharge"]);
                        ws.Cells[rIdx, 1].Value = Convert.ToInt32(r["SerialNo"]).ToString("00");
                        ws.Cells[rIdx, 2].Value = Convert.ToString(r["LocationName"]);
                        ws.Cells[rIdx, 3].Value = Convert.ToString(r["AccountNumber"]);
                        ws.Cells[rIdx, 4].Value = Convert.ToString(r["BillMonth"]);
                        ws.Cells[rIdx, 5].Value = openVal;
                        ws.Cells[rIdx, 6].Value = chgVal;
                        ws.Cells[rIdx, 7].Value = paidVal;
                        ws.Cells[rIdx, 8].Value = taxVal;
                        ws.Cells[rIdx, 9].Value = netVal;
                        ws.Cells[rIdx, 10].Value = dueVal - paidVal;
                        ws.Cells[rIdx, 5, rIdx, 10].Style.Numberformat.Format = "#,##0.00";
                        StyleDataRow(ws, rIdx, stdCols);
                    }
                }

                ws.Cells[ws.Dimension.Address].AutoFitColumns();
                byte[] fileBytes = pkg.GetAsByteArray();
                Response.Clear();
                Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                Response.AddHeader("Content-Disposition", "attachment; filename=BillPayment_" + batchId + ".xlsx");
                Response.BinaryWrite(fileBytes);
                Response.End();
            }
        }

        private static void StyleHeaderRow(ExcelWorksheet ws, int row, int cols)
        {
            var rng = ws.Cells[row, 1, row, cols];
            rng.Style.Font.Bold = true;
            rng.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            rng.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
            rng.Style.Border.Top.Style = ExcelBorderStyle.Thin;
            rng.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
            rng.Style.Border.Left.Style = ExcelBorderStyle.Thin;
            rng.Style.Border.Right.Style = ExcelBorderStyle.Thin;
        }

        private static void StyleDataRow(ExcelWorksheet ws, int row, int cols)
        {
            var rng = ws.Cells[row, 1, row, cols];
            rng.Style.Border.Top.Style = ExcelBorderStyle.Thin;
            rng.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
            rng.Style.Border.Left.Style = ExcelBorderStyle.Thin;
            rng.Style.Border.Right.Style = ExcelBorderStyle.Thin;
        }

        private void ExportBatchToPdf(int batchId)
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
            DataTable items = QueryTable("SELECT * FROM dbo.Bill_Payment_Items WHERE PaymentBatchID = @id ORDER BY SerialNo",
                new SqlParameter("@id", batchId));

            using (var ms = new MemoryStream())
            {
                var doc = new Document(PageSize.A4.Rotate(), 18f, 18f, 20f, 20f);
                var writer = PdfWriter.GetInstance(doc, ms);
                doc.Open();

                var titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12, iTextSharp.text.Font.UNDERLINE);
                var subFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10, iTextSharp.text.Font.UNDERLINE);
                var metaFont = FontFactory.GetFont(FontFactory.HELVETICA, 9);
                var thFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 7.5f, BaseColor.WHITE);
                var tdFont = FontFactory.GetFont(FontFactory.HELVETICA, 7.5f);
                var tdBold = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 7.5f);

                string title = string.IsNullOrWhiteSpace(Convert.ToString(hr["InvoiceTitle"]))
                    ? string.Format("{0} - {1} MASTER INVOICE ({2})", hr["TypeName"], hr["SubCategoryName"], hr["MasterInvoiceNo"])
                    : Convert.ToString(hr["InvoiceTitle"]);
                string subTitle = string.IsNullOrWhiteSpace(Convert.ToString(hr["CategorySubtitle"]))
                    ? string.Format("Invoice Number: {0} | Bill Period: {1}", hr["MasterInvoiceNo"], hr["BillPeriod"])
                    : Convert.ToString(hr["CategorySubtitle"]);

                var p1 = new Paragraph(title, titleFont) { Alignment = Element.ALIGN_CENTER, SpacingAfter = 4f };
                var p2 = new Paragraph(subTitle, subFont) { Alignment = Element.ALIGN_CENTER, SpacingAfter = 6f };
                var pMeta = new Paragraph(
                    string.Format("Invoice Number: {0}   |   Bill Type: {1} ({2})   |   Bill Period: {3}",
                        hr["MasterInvoiceNo"], hr["TypeName"], hr["SubCategoryName"], hr["BillPeriod"]),
                    metaFont) { Alignment = Element.ALIGN_CENTER, SpacingAfter = 8f };

                doc.Add(p1);
                doc.Add(p2);
                doc.Add(pMeta);

                string[] headers;
                if (fmt == "EDL")
                    headers = new[] { "S/no", "Location", "Account No", "From", "To", "Units", "Open Bal", "Elec Chg", "FAC", "TAX", "DR Adj", "CR Adj", "Payments", "Pay Due", "Elec+Tax+Dr-Cr" };
                else if (fmt == "LECO")
                    headers = new[] { "Sr.no", "Location", "Account No", "Month", "Reading", "Unit", "Payment Due", "Monthly Charges" };
                else if (fmt == "TEL_BULK")
                    headers = new[] { "S/No", "Phone Number", "Account / Location", "Max Limit (Rs.)", "Charges", "Tax", "Total Charges", "Total Payment" };
                else
                    headers = new[] { "S/No", "Location", "Account No", "Bill Period", "Opening Bal", "Charges", "Payment for Period", "Tax", "Total to Pay for Period", "Outstanding" };

                var tbl = new PdfPTable(headers.Length) { WidthPercentage = 100 };
                var hdrBg = new BaseColor(13, 59, 102);
                foreach (string h in headers)
                {
                    var cell = new PdfPCell(new Phrase(h, thFont))
                    {
                        BackgroundColor = hdrBg,
                        HorizontalAlignment = Element.ALIGN_CENTER,
                        Padding = 4f
                    };
                    tbl.AddCell(cell);
                }

                var highlightBg = new BaseColor(251, 213, 181);
                foreach (DataRow r in items.Rows)
                {
                    if (fmt == "EDL")
                    {
                        string[] vals = {
                            Convert.ToInt32(r["SerialNo"]).ToString("00"),
                            Convert.ToString(r["LocationName"]),
                            Convert.ToString(r["AccountNumber"]),
                            r["FromDate"] == DBNull.Value ? "" : Convert.ToDateTime(r["FromDate"]).ToString("dd/MM/yyyy"),
                            r["ToDate"] == DBNull.Value ? "" : Convert.ToDateTime(r["ToDate"]).ToString("dd/MM/yyyy"),
                            (r["Units"] == DBNull.Value ? 0m : Convert.ToDecimal(r["Units"])).ToString("N0"),
                            Convert.ToDecimal(r["OpeningBalance"]).ToString("N2"),
                            Convert.ToDecimal(r["ElectricityCharge"]).ToString("N2"),
                            Convert.ToDecimal(r["FAC"]).ToString("N2"),
                            Convert.ToDecimal(r["TaxAmount"]).ToString("N2"),
                            Convert.ToDecimal(r["DrAdjustment"]).ToString("N2"),
                            Convert.ToDecimal(r["CrAdjustment"]).ToString("N2"),
                            Convert.ToDecimal(r["PaymentsAmount"]).ToString("N2"),
                            Convert.ToDecimal(r["PaymentDue"]).ToString("N2"),
                            Convert.ToDecimal(r["NetMonthlyCharge"]).ToString("N2")
                        };
                        for (int i = 0; i < vals.Length; i++)
                        {
                            var cell = new PdfPCell(new Phrase(vals[i], i == 14 ? tdBold : tdFont)) { Padding = 3.5f };
                            if (i >= 5) cell.HorizontalAlignment = Element.ALIGN_RIGHT;
                            if (i == 14) cell.BackgroundColor = highlightBg;
                            tbl.AddCell(cell);
                        }
                    }
                    else if (fmt == "LECO")
                    {
                        string[] vals = {
                            Convert.ToInt32(r["SerialNo"]).ToString("00"),
                            Convert.ToString(r["LocationName"]),
                            Convert.ToString(r["AccountNumber"]),
                            Convert.ToString(r["BillMonth"]),
                            Convert.ToString(r["MeterReading"]),
                            (r["Units"] == DBNull.Value ? 0m : Convert.ToDecimal(r["Units"])).ToString("N0"),
                            Convert.ToDecimal(r["PaymentDue"]).ToString("N2"),
                            Convert.ToDecimal(r["MonthlyCharges"]).ToString("N2")
                        };
                        for (int i = 0; i < vals.Length; i++)
                        {
                            var cell = new PdfPCell(new Phrase(vals[i], i == 6 ? tdBold : tdFont)) { Padding = 4f };
                            if (i >= 5) cell.HorizontalAlignment = Element.ALIGN_RIGHT;
                            if (i == 6) cell.BackgroundColor = highlightBg;
                            tbl.AddCell(cell);
                        }
                    }
                    else if (fmt == "TEL_BULK")
                    {
                        string[] vals = {
                            Convert.ToInt32(r["SerialNo"]).ToString("00"),
                            Convert.ToString(r["MeterReading"]),
                            Convert.ToString(r["LocationName"]) + " - " + Convert.ToString(r["AccountNumber"]),
                            Convert.ToString(r["Remarks"]),
                            Convert.ToDecimal(r["MonthlyCharges"]).ToString("N2"),
                            Convert.ToDecimal(r["TaxAmount"]).ToString("N2"),
                            Convert.ToDecimal(r["NetMonthlyCharge"]).ToString("N2"),
                            Convert.ToDecimal(r["PaymentsAmount"]).ToString("N2")
                        };
                        for (int i = 0; i < vals.Length; i++)
                        {
                            var cell = new PdfPCell(new Phrase(vals[i], i == 7 ? tdBold : tdFont)) { Padding = 4f };
                            if (i >= 3) cell.HorizontalAlignment = Element.ALIGN_RIGHT;
                            if (i == 7) cell.BackgroundColor = new BaseColor(209, 231, 221);
                            tbl.AddCell(cell);
                        }
                    }
                    else
                    {
                        decimal openVal = Convert.ToDecimal(r["OpeningBalance"]);
                        decimal chgVal = Convert.ToDecimal(r["MonthlyCharges"]);
                        decimal dueVal = Convert.ToDecimal(r["PaymentDue"]);
                        decimal paidVal = Convert.ToDecimal(r["PaymentsAmount"]);
                        decimal taxVal = Convert.ToDecimal(r["TaxAmount"]);
                        decimal netVal = Convert.ToDecimal(r["NetMonthlyCharge"]);
                        string[] vals = {
                            Convert.ToInt32(r["SerialNo"]).ToString("00"),
                            Convert.ToString(r["LocationName"]),
                            Convert.ToString(r["AccountNumber"]),
                            Convert.ToString(r["BillMonth"]),
                            openVal.ToString("N2"),
                            chgVal.ToString("N2"),
                            paidVal.ToString("N2"),
                            taxVal.ToString("N2"),
                            netVal.ToString("N2"),
                            (dueVal - paidVal).ToString("N2")
                        };
                        for (int i = 0; i < vals.Length; i++)
                        {
                            var cell = new PdfPCell(new Phrase(vals[i], tdFont)) { Padding = 4f };
                            if (i >= 4) cell.HorizontalAlignment = Element.ALIGN_RIGHT;
                            tbl.AddCell(cell);
                        }
                    }
                }

                doc.Add(tbl);

                var pTot = new Paragraph(
                    string.Format("Total Payment Due: {0:N2}    |    Total Net / Monthly Charge: {1:N2}",
                        Convert.ToDecimal(hr["TotalPaymentDue"]), Convert.ToDecimal(hr["TotalNetCharge"])),
                    tdBold) { Alignment = Element.ALIGN_RIGHT, SpacingBefore = 8f };
                doc.Add(pTot);

                string relImg = Convert.ToString(hr["BillImagePath"]);
                if (!string.IsNullOrWhiteSpace(relImg))
                {
                    string absImg = Server.MapPath(relImg);
                    if (File.Exists(absImg))
                    {
                        try
                        {
                            if (absImg.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
                            {
                                using (var reader = new PdfReader(absImg))
                                {
                                    PdfContentByte cb = writer.DirectContent;
                                    for (int p = 1; p <= reader.NumberOfPages; p++)
                                    {
                                        iTextSharp.text.Rectangle pSize = reader.GetPageSizeWithRotation(p);
                                        doc.SetPageSize(pSize);
                                        doc.NewPage();
                                        PdfImportedPage page = writer.GetImportedPage(reader, p);
                                        int rot = reader.GetPageRotation(p);
                                        if (rot == 90 || rot == 270)
                                            cb.AddTemplate(page, 0, -1f, 1f, 0, 0, pSize.Height);
                                        else
                                            cb.AddTemplate(page, 1f, 0, 0, 1f, 0, 0);
                                    }
                                }
                            }
                            else
                            {
                                doc.NewPage();
                                doc.Add(new Paragraph("Attached Bill Photo", subFont) { SpacingAfter = 8f });
                                var pdfImg = iTextSharp.text.Image.GetInstance(absImg);
                                pdfImg.ScaleToFit(doc.PageSize.Width - 60f, doc.PageSize.Height - 90f);
                                pdfImg.Alignment = Element.ALIGN_CENTER;
                                doc.Add(pdfImg);
                            }
                        }
                        catch { }
                    }
                }

                doc.Close();
                byte[] pdfBytes = ms.ToArray();
                Response.Clear();
                Response.ContentType = "application/pdf";
                Response.AddHeader("Content-Disposition", "attachment; filename=BillPayment_" + batchId + ".pdf");
                Response.BinaryWrite(pdfBytes);
                Response.End();
            }
        }
    }
}
