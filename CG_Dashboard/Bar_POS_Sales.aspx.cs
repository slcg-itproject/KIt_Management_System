using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing.Printing;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CG_Dashboard
{
    public partial class Bar_POS_Sales : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Verify Authentication & Account Status
            string nic = Session["NIC_Number"] as string;
            if (string.IsNullOrEmpty(nic) || !PermissionManager.IsAccountActive(nic))
            {
                Response.Redirect("~/UserLogin.aspx");
                return;
            }
            if (!PermissionManager.CanAccessUrlForCurrentUser(
                $"Bar_POS_Sales.aspx?bar={BarDatabaseHelper.GetActiveBarSystem()}"))
            {
                Response.Redirect("~/AccessDenied.aspx");
                return;
            }

            // Check if Super Admin or Admin to show System Switcher
            bool isAdmin = PermissionManager.IsSuperAdminNic(nic) ||
                           string.Equals(Session["User_type"] as string, "Admin", StringComparison.OrdinalIgnoreCase);

            divSystemSwitcher.Visible = isAdmin;

            if (!IsPostBack)
            {
                string activeSystem = BarDatabaseHelper.GetActiveBarSystem();
                if (isAdmin && ddlSystemSelector.Items.FindByValue(activeSystem) != null)
                {
                    ddlSystemSelector.SelectedValue = activeSystem;
                }

                UpdateUIForActiveSystem();
                LoadAvailablePrinters();
                InitSharedMembersTable();
                InitCartTable();
                LoadCategories();
                LoadItemsByCategory();
                LoadTodaySales();

                if (string.IsNullOrEmpty(txtBillDate.Text))
                {
                    txtBillDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
                }
                txtBillDate.Attributes["max"] = DateTime.Today.ToString("yyyy-MM-dd");
                UpdateBillDateDisplay();
                FocusInitialCustomerInput();
            }
        }

        private void FocusControlByClientId(Control ctrl, bool selectText = false)
        {
            if (ctrl == null || !ctrl.Visible) return;
            string script = selectText
                ? $"setTimeout(function(){{ var el=document.getElementById('{ctrl.ClientID}'); if(el && !el.disabled){{ el.focus(); if(el.select) el.select(); }} }}, 40);"
                : $"setTimeout(function(){{ var el=document.getElementById('{ctrl.ClientID}'); if(el && !el.disabled){{ el.focus(); }} }}, 40);";
            ScriptManager.RegisterStartupScript(this, GetType(), "posFocus_" + ctrl.ClientID, script, true);
        }

        private void FocusInitialCustomerInput()
        {
            FocusControlByClientId(txtCustomerSearch, false);
        }

        private void UpdateUIForActiveSystem()
        {
            string activeSystem = BarDatabaseHelper.GetActiveBarSystem();
            string station = BarDatabaseHelper.GetCurrentOperatorStation();
            bool hasValidStation = !string.IsNullOrWhiteSpace(station) && !station.Equals("Not Assigned", StringComparison.OrdinalIgnoreCase);

            lblCurrentStation.Text = hasValidStation ? station : "UNASSIGNED / INVALID";
            lblPageTitle.Text = (activeSystem == BarDatabaseHelper.SystemSeniorSailors)
                ? "Senior Sailors' Bar - Daily POS Sales Entry"
                : "Officers' Bar - Daily POS Sales Entry";

            // Enforce station validity
            if (!hasValidStation)
            {
                btnProcessSale.Enabled = false;
                btnAddToCart.Enabled = false;
                ShowAlert("<strong>Station Unresolved:</strong> Your user account is not currently assigned to a verified Coast Guard Station. POS sales transactions are disabled until your station is assigned.", "warning");
                return;
            }

            // Enforce Allow Actions permission check
            bool canPerformActions = PermissionManager.CanPerformActionsForCurrentUser($"Bar_POS_Sales.aspx?bar={activeSystem}");
            if (!canPerformActions)
            {
                btnProcessSale.Enabled = false;
                btnProcessSale.CssClass = "btn btn-secondary btn-lg btn-block w-100 font-weight-bold shadow-sm disabled";
                btnProcessSale.ToolTip = "Allow Actions permission required to complete and issue receipts.";
                ShowAlert("<strong>Read-Only Access:</strong> You have viewing permission, but you are not authorized to process or issue sales transactions.", "info");
            }
            else
            {
                btnProcessSale.Enabled = true;
                btnProcessSale.CssClass = "btn btn-primary btn-lg btn-block w-100 font-weight-bold shadow-sm";
            }
        }

        protected void ddlSystemSelector_SelectedIndexChanged(object sender, EventArgs e)
        {
            string nic = Session["NIC_Number"] as string;
            if (!(PermissionManager.IsSuperAdminNic(nic) ||
                  string.Equals(Session["User_type"] as string, "Admin", StringComparison.OrdinalIgnoreCase)))
            {
                Response.Redirect("~/AccessDenied.aspx");
                return;
            }
            Session["Bar_System_Mode"] = ddlSystemSelector.SelectedValue;
            pnlSelectLotModal.Visible = false;
            pnlPreviousSalesModal.Visible = false;
            pnlVoidConfirmModal.Visible = false;
            txtVoidPassword.Text = "";
            txtVoidReason.Text = "";
            lblLotModalNotice.Text = "";
            UpdateUIForActiveSystem();
            ClearCart();
            ResetCustomerInfo();
            LoadCategories();
            LoadItemsByCategory();
            LoadTodaySales();
        }

        #region POS Printer Configuration

        private void LoadAvailablePrinters()
        {
            try
            {
                ddlPosPrinters.Items.Clear();

                string defaultPrinter = "";
                try
                {
                    PrinterSettings ps = new PrinterSettings();
                    defaultPrinter = ps.PrinterName;
                }
                catch { }

                if (PrinterSettings.InstalledPrinters.Count == 0)
                {
                    ListItem noneItem = new ListItem("-- No Printers Installed / Found --", "");
                    ddlPosPrinters.Items.Add(noneItem);
                    return;
                }

                string savedPrinter = Session["SelectedPosPrinter"] as string;

                foreach (string printer in PrinterSettings.InstalledPrinters)
                {
                    bool isDefault = !string.IsNullOrEmpty(defaultPrinter) &&
                                     string.Equals(printer, defaultPrinter, StringComparison.OrdinalIgnoreCase);
                    string displayName = isDefault ? $"{printer} (Default Windows Printer)" : printer;

                    ddlPosPrinters.Items.Add(new ListItem(displayName, printer));
                }

                // Restore saved printer from session or default to system default
                string targetToSelect = !string.IsNullOrEmpty(savedPrinter) ? savedPrinter : defaultPrinter;
                if (!string.IsNullOrEmpty(targetToSelect))
                {
                    if (ddlPosPrinters.Items.FindByValue(targetToSelect) != null)
                    {
                        ddlPosPrinters.SelectedValue = targetToSelect;
                    }
                }

                string savedWidth = Session["SelectedThermalPaperSize"] as string;
                if (!string.IsNullOrEmpty(savedWidth) && ddlThermalPaperSize.Items.FindByValue(savedWidth) != null)
                {
                    ddlThermalPaperSize.SelectedValue = savedWidth;
                }
            }
            catch (Exception ex)
            {
                ddlPosPrinters.Items.Clear();
                ddlPosPrinters.Items.Add(new ListItem("Error detecting printers: " + ex.Message, ""));
            }
        }

        protected void ddlPosPrinters_SelectedIndexChanged(object sender, EventArgs e)
        {
            Session["SelectedPosPrinter"] = ddlPosPrinters.SelectedValue;
        }

        protected void ddlThermalPaperSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            Session["SelectedThermalPaperSize"] = ddlThermalPaperSize.SelectedValue;
        }

        #endregion

        #region Bill Date Selection & Validation

        protected void txtBillDate_TextChanged(object sender, EventArgs e)
        {
            UpdateBillDateDisplay();
        }

        private void UpdateBillDateDisplay()
        {
            DateTime bDate;
            if (DateTime.TryParse(txtBillDate.Text.Trim(), out bDate))
            {
                if (bDate.Date > DateTime.Today)
                {
                    txtBillDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
                    bDate = DateTime.Today;
                    ShowAlert("<strong>Validation Notice:</strong> Future transaction dates are not permitted. Bill Date has been reset to today.", "warning");
                }
                else if (bDate.Date < DateTime.Today.AddDays(-365))
                {
                    txtBillDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
                    bDate = DateTime.Today;
                    ShowAlert("<strong>Validation Notice:</strong> Selected date cannot be more than 1 year in the past. Date reset to today.", "warning");
                }

                if (bDate.Date == DateTime.Today)
                {
                    lblBillDateBadge.Text = "Today's Date";
                    lblBillDateBadge.CssClass = "badge badge-success px-2 py-1";
                }
                else
                {
                    int daysAgo = (DateTime.Today - bDate.Date).Days;
                    lblBillDateBadge.Text = $"Delayed Entry ({daysAgo} day{(daysAgo > 1 ? "s" : "")} ago)";
                    lblBillDateBadge.CssClass = "badge badge-warning text-dark px-2 py-1";
                }

                lblSummaryBillDate.Text = bDate.ToString("dd-MMM-yyyy (dddd)");
            }
            else
            {
                txtBillDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
                lblBillDateBadge.Text = "Today's Date";
                lblBillDateBadge.CssClass = "badge badge-success px-2 py-1";
                lblSummaryBillDate.Text = DateTime.Today.ToString("dd-MMM-yyyy (dddd)");
            }
        }

        #endregion

        #region Customer Handling & Verification

        protected void rblCustomerType_SelectedIndexChanged(object sender, EventArgs e)
        {
            string ctype = rblCustomerType.SelectedValue;
            pnlCustomerSearch.Visible = true;
            btnAddSharedMember.Visible = false;
            divAddFromDropdownAppend.Visible = false;
            ddlCustomerResults.AutoPostBack = !string.Equals(ctype, "SharedBill", StringComparison.OrdinalIgnoreCase);
            if (ctype == "MonthlyAccount")
            {
                pnlCashCustomer.Visible = false;
                pnlCashCalculation.Visible = false;
                pnlSharedBillMembers.Visible = false;
                ClearSharedMembers();
                txtCustomerSearch.Attributes["placeholder"] = "Customer Name, Official No, or NIC *";
                lblSecondKpiTitle.Text = "Month Bill";
                ResetCustomerInfo();
                RecalculateSharedShares();
                FocusControlByClientId(txtCustomerSearch, false);
            }
            else if (ctype == "SharedBill")
            {
                pnlCashCustomer.Visible = false;
                pnlCashCalculation.Visible = false;
                pnlSharedBillMembers.Visible = true;
                txtCustomerSearch.Attributes["placeholder"] = "Search Personnel (Name, Official No, NIC) to add *";
                ResetCustomerInfo();
                RecalculateSharedShares();
                FocusControlByClientId(txtCustomerSearch, false);
            }
            else // DirectCash
            {
                pnlCashCustomer.Visible = true;
                pnlCashCalculation.Visible = true;
                pnlSharedBillMembers.Visible = false;
                ClearSharedMembers();
                txtCustomerSearch.Attributes["placeholder"] = "Search Member/Visitor (Name, Official No, NIC) or leave blank for Walk-In";
                lblSecondKpiTitle.Text = "Month Bill";
                ResetCustomerInfo();
                RecalculateSharedShares();
                FocusControlByClientId(txtCustomerSearch, false);
            }
        }

        private DataTable GetSharedMembersTable()
        {
            DataTable dt = ViewState["SharedMembersTable"] as DataTable;
            if (dt == null)
            {
                dt = new DataTable();
                dt.Columns.Add("CustomerNIC", typeof(string));
                dt.Columns.Add("CustomerOfficialNo", typeof(string));
                dt.Columns.Add("CustomerName", typeof(string));
                dt.Columns.Add("Rank", typeof(string));
                dt.Columns.Add("Station", typeof(string));
                dt.Columns.Add("ShareAmount", typeof(decimal));
                ViewState["SharedMembersTable"] = dt;
            }
            return dt;
        }

        private void InitSharedMembersTable()
        {
            GetSharedMembersTable();
            RecalculateSharedShares();
        }

        private void ClearSharedMembers()
        {
            DataTable dt = GetSharedMembersTable();
            dt.Rows.Clear();
            ViewState["SharedMembersTable"] = dt;
        }

        private void RecalculateSharedShares()
        {
            DataTable dtCart = ViewState["CartDataTable"] as DataTable;
            decimal grandTotal = 0m;
            if (dtCart != null)
            {
                foreach (DataRow r in dtCart.Rows)
                {
                    grandTotal += Convert.ToDecimal(r["SubTotal"]);
                }
            }

            DataTable dtMembers = GetSharedMembersTable();
            int count = dtMembers.Rows.Count;
            decimal perPersonDisplay = 0m;

            if (count > 0)
            {
                long totalCents = (long)Math.Round(grandTotal * 100m, MidpointRounding.AwayFromZero);
                long baseCents = totalCents / count;
                long remCents = totalCents % count;

                for (int i = 0; i < count; i++)
                {
                    long shareCents = baseCents + (i < remCents ? 1L : 0L);
                    dtMembers.Rows[i]["ShareAmount"] = shareCents / 100m;
                }
                perPersonDisplay = Math.Round(grandTotal / count, 2, MidpointRounding.AwayFromZero);
            }

            ViewState["SharedMembersTable"] = dtMembers;
            gvSharedMembers.DataSource = dtMembers;
            gvSharedMembers.DataBind();

            lblSharedMemberCount.Text = count.ToString();
            lblSharedPerPerson.Text = perPersonDisplay.ToString("N2");

            bool isSharedMode = string.Equals(rblCustomerType.SelectedValue, "SharedBill", StringComparison.OrdinalIgnoreCase);
            if (isSharedMode)
            {
                lblSecondKpiTitle.Text = $"Each Share ({count})";
                lblCustOutstanding.Text = perPersonDisplay.ToString("N2");
                pnlSharedCheckoutSummary.Visible = true;
                if (count < 2)
                {
                    lblSharedCheckoutNote.Text = $"Add at least <strong>{2 - count} more member(s)</strong> for a Shared Bill ({count} selected).";
                }
                else
                {
                    lblSharedCheckoutNote.Text = $"Splitting <strong>Rs. {grandTotal:N2}</strong> equally among <strong>{count} members</strong> (<strong>Rs. {perPersonDisplay:N2}</strong> each on Monthly A/C).";
                }
            }
            else
            {
                pnlSharedCheckoutSummary.Visible = false;
            }
        }

        private bool AddMemberFromDropdownValue(string val, bool showDuplicateAlert)
        {
            if (string.IsNullOrWhiteSpace(val) || val.StartsWith("VISITOR:", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            string[] parts = val.Split('|');
            if (parts.Length < 4) return false;

            string nic = parts[0].Trim();
            string offNo = parts[1].Trim();
            string name = parts[2].Trim();
            string station = parts[3].Trim();
            string rank = parts.Length > 4 ? parts[4].Trim() : "";

            return AddMemberToSharedBill(nic, offNo, name, station, rank, showDuplicateAlert);
        }

        private bool AddMemberToSharedBill(string nic, string offNo, string name, string station, string rank, bool showDuplicateAlert)
        {
            if (string.IsNullOrWhiteSpace(nic) || string.IsNullOrWhiteSpace(name))
            {
                ShowAlert("Selected personnel record is missing NIC or Name.", "warning");
                return false;
            }

            DataTable dt = GetSharedMembersTable();
            foreach (DataRow existing in dt.Rows)
            {
                if (string.Equals(Convert.ToString(existing["CustomerNIC"]).Trim(), nic, StringComparison.OrdinalIgnoreCase))
                {
                    if (showDuplicateAlert)
                    {
                        ShowAlert($"<strong>{Server.HtmlEncode(name)}</strong> is already added to the Shared Bill list.", "info");
                    }
                    return false;
                }
            }

            if (dt.Rows.Count >= 50)
            {
                ShowAlert("Maximum 50 members allowed on a single Shared Bill.", "warning");
                return false;
            }

            DataRow nr = dt.NewRow();
            nr["CustomerNIC"] = nic;
            nr["CustomerOfficialNo"] = offNo;
            nr["CustomerName"] = name;
            nr["Rank"] = rank;
            nr["Station"] = station;
            nr["ShareAmount"] = 0m;
            dt.Rows.Add(nr);

            ViewState["SharedMembersTable"] = dt;
            RecalculateSharedShares();
            return true;
        }

        protected void btnAddSharedMember_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(lblCustNIC.Text) || string.IsNullOrWhiteSpace(lblCustName.Text))
            {
                ShowAlert("Please search and select a member first.", "warning");
                return;
            }

            if (AddMemberToSharedBill(lblCustNIC.Text.Trim(), lblCustOfficialNo.Text.Trim(), lblCustName.Text.Trim(), lblCustStation.Text.Trim(), lblCustRank.Text.Trim(), showDuplicateAlert: true))
            {
                string addedName = lblCustName.Text.Trim();
                ResetCustomerInfo();
                ShowAlert($"<i class='fas fa-user-check mr-1'></i> Added <strong>{Server.HtmlEncode(addedName)}</strong> to Shared Bill.", "success");
                FocusControlByClientId(txtCustomerSearch, true);
            }
        }

        protected void btnAddFromDropdown_Click(object sender, EventArgs e)
        {
            AddSelectedDropdownMemberToSharedBill();
        }

        private void AddSelectedDropdownMemberToSharedBill()
        {
            string val = ddlCustomerResults.SelectedValue;
            if (string.IsNullOrWhiteSpace(val))
            {
                ShowAlert("Please choose a member from the dropdown list first.", "warning");
                FocusControlByClientId(ddlCustomerResults, false);
                return;
            }

            string[] parts = val.Split('|');
            string addedName = parts.Length > 2 ? parts[2].Trim() : "Selected member";
            int addedIdx = ddlCustomerResults.SelectedIndex;

            bool added = AddMemberFromDropdownValue(val, showDuplicateAlert: true);
            if (added)
            {
                if (addedIdx >= 0 && addedIdx < ddlCustomerResults.Items.Count)
                {
                    ddlCustomerResults.Items.RemoveAt(addedIdx);
                }

                // Count remaining selectable items (excluding placeholder at index 0)
                int remainingSelectable = 0;
                foreach (ListItem li in ddlCustomerResults.Items)
                {
                    if (!string.IsNullOrWhiteSpace(li.Value)) remainingSelectable++;
                }

                if (remainingSelectable > 0)
                {
                    if (ddlCustomerResults.Items.Count > 0 && string.IsNullOrEmpty(ddlCustomerResults.Items[0].Value))
                    {
                        ddlCustomerResults.Items[0].Text = $"-- Added! Select next or search new ({remainingSelectable} left) --";
                    }
                    ddlCustomerResults.SelectedIndex = 0;
                    ddlCustomerResults.Visible = true;
                    divAddFromDropdownAppend.Visible = true;
                    divCustomerPrompt.Visible = false;
                    ShowAlert($"<i class='fas fa-user-check mr-1'></i> Added <strong>{Server.HtmlEncode(addedName)}</strong> to Shared Bill. Pick another from the list or search a new member.", "success");
                    FocusControlByClientId(ddlCustomerResults, false);
                }
                else
                {
                    ResetCustomerInfo();
                    ShowAlert($"<i class='fas fa-user-check mr-1'></i> Added <strong>{Server.HtmlEncode(addedName)}</strong> to Shared Bill. Search the next member.", "success");
                    FocusControlByClientId(txtCustomerSearch, true);
                }
            }
            else
            {
                if (ddlCustomerResults.Items.Count > 0 && string.IsNullOrEmpty(ddlCustomerResults.Items[0].Value))
                {
                    ddlCustomerResults.SelectedIndex = 0;
                }
                FocusControlByClientId(ddlCustomerResults, false);
            }
        }

        protected void btnClearSharedMembers_Click(object sender, EventArgs e)
        {
            ClearSharedMembers();
            RecalculateSharedShares();
            FocusControlByClientId(txtCustomerSearch, false);
        }

        protected void gvSharedMembers_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "RemoveSharedMember")
            {
                string nic = Convert.ToString(e.CommandArgument).Trim();
                DataTable dt = GetSharedMembersTable();
                for (int i = dt.Rows.Count - 1; i >= 0; i--)
                {
                    if (string.Equals(Convert.ToString(dt.Rows[i]["CustomerNIC"]).Trim(), nic, StringComparison.OrdinalIgnoreCase))
                    {
                        dt.Rows.RemoveAt(i);
                    }
                }
                ViewState["SharedMembersTable"] = dt;
                RecalculateSharedShares();
            }
        }

        protected void btnClearCustomer_Click(object sender, EventArgs e)
        {
            ResetCustomerInfo();
            FocusInitialCustomerInput();
        }

        protected void btnShowTodaySales_Click(object sender, EventArgs e)
        {
            lblTodaySalesModalAlert.Text = "";
            LoadTodaySales();
            pnlTodaySalesModal.Visible = true;
        }

        protected void btnCloseTodaySales_Click(object sender, EventArgs e)
        {
            pnlTodaySalesModal.Visible = false;
            lblTodaySalesModalAlert.Text = "";
        }

        protected void btnShowPreviousSales_Click(object sender, EventArgs e)
        {
            lblPrevSalesModalAlert.Text = "";
            txtPrevFromDate.Text = "";
            txtPrevToDate.Text = "";
            txtPrevPersonSearch.Text = "";
            ddlPrevPersonResults.Items.Clear();
            divPrevPersonSelectRow.Visible = false;
            LoadPreviousSales();
            pnlPreviousSalesModal.Visible = true;
        }

        protected void btnClosePreviousSales_Click(object sender, EventArgs e)
        {
            pnlPreviousSalesModal.Visible = false;
            lblPrevSalesModalAlert.Text = "";
        }

        protected void btnSearchPreviousSales_Click(object sender, EventArgs e)
        {
            LoadPreviousSales();
        }

        protected void btnResetPreviousSales_Click(object sender, EventArgs e)
        {
            txtPrevFromDate.Text = "";
            txtPrevToDate.Text = "";
            txtPrevPersonSearch.Text = "";
            ddlPrevPersonResults.Items.Clear();
            divPrevPersonSelectRow.Visible = false;
            LoadPreviousSales();
        }

        protected void btnFindPrevPerson_Click(object sender, EventArgs e)
        {
            string query = (txtPrevPersonSearch.Text ?? "").Trim();
            ddlPrevPersonResults.Items.Clear();
            divPrevPersonSelectRow.Visible = false;

            if (string.IsNullOrEmpty(query))
            {
                LoadPreviousSales();
                return;
            }

            string activeSystem = BarDatabaseHelper.GetActiveBarSystem();
            bool isOfficers = (activeSystem == BarDatabaseHelper.SystemOfficers);
            var seenKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            string hrmsConnStr = ConfigurationManager.ConnectionStrings["CGHRMS"]?.ConnectionString;
            if (!string.IsNullOrEmpty(hrmsConnStr))
            {
                string hrmsSql = @"
                    SELECT TOP 20
                        NATIONAL_ID,
                        ISNULL(OFFICIAL_NO_Navy, '') AS OFFICIAL_NO_Navy,
                        ISNULL(OCGN_SLCG_number, '') AS OCGN_SLCG_number,
                        ISNULL(NAME_initial, '') AS NAME_initial,
                        ISNULL(NAME_surname, '') AS NAME_surname,
                        ISNULL(FULL_NAME, '') AS FULL_NAME,
                        ISNULL(RANK_RATE, '') AS RANK_RATE,
                        ISNULL(Station, '') AS Station
                    FROM dbo.SLCG_Person
                    WHERE (OFFICIAL_NO_Navy LIKE @q
                        OR OCGN_SLCG_number LIKE @q
                        OR NATIONAL_ID LIKE @q
                        OR FULL_NAME LIKE @q
                        OR NAME_initial LIKE @q
                        OR NAME_surname LIKE @q)
                      AND " + (isOfficers ? "(SLCG_ID_TYPE LIKE '%OCGN%')" : "(SLCG_ID_TYPE LIKE '%SCGN%')") + @"
                    ORDER BY CASE WHEN OFFICIAL_NO_Navy <> '' THEN OFFICIAL_NO_Navy ELSE OCGN_SLCG_number END";

                try
                {
                    using (var conn = new SqlConnection(hrmsConnStr))
                    using (var cmd = new SqlCommand(hrmsSql, conn))
                    {
                        cmd.Parameters.AddWithValue("@q", "%" + query + "%");
                        conn.Open();
                        using (var rdr = cmd.ExecuteReader())
                        {
                            while (rdr.Read())
                            {
                                string rank = Convert.ToString(rdr["RANK_RATE"]).Trim();
                                if (!isOfficers && !BarDatabaseHelper.IsSeniorSailorRank(rank)) continue;

                                string nic = Convert.ToString(rdr["NATIONAL_ID"]).Trim();
                                string offNavy = Convert.ToString(rdr["OFFICIAL_NO_Navy"]).Trim();
                                string ocgnNo = Convert.ToString(rdr["OCGN_SLCG_number"]).Trim();
                                string offNo = !string.IsNullOrEmpty(offNavy) ? offNavy : ocgnNo;
                                if (!string.IsNullOrEmpty(offNavy) && !string.IsNullOrEmpty(ocgnNo) &&
                                    !offNavy.Equals(ocgnNo, StringComparison.OrdinalIgnoreCase))
                                {
                                    offNo = $"{offNavy} ({ocgnNo})";
                                }

                                string init = Convert.ToString(rdr["NAME_initial"]).Trim();
                                string surname = Convert.ToString(rdr["NAME_surname"]).Trim();
                                string full = Convert.ToString(rdr["FULL_NAME"]).Trim();
                                string name = (!string.IsNullOrEmpty(init) || !string.IsNullOrEmpty(surname))
                                    ? $"{init} {surname}".Trim()
                                    : full;
                                string station = Convert.ToString(rdr["Station"]).Trim();

                                string key = !string.IsNullOrEmpty(nic) ? ("NIC:" + nic) : ("OFF:" + offNo + "|" + name);
                                if (seenKeys.Add(key))
                                {
                                    string label = $"{offNo} - {rank} {name} [{station}]".Trim();
                                    string val = $"{nic}|{offNo}|{name}";
                                    ddlPrevPersonResults.Items.Add(new ListItem(label, val));
                                }
                            }
                        }
                    }
                }
                catch { }
            }

            try
            {
                using (var conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();
                    int locId = BarDatabaseHelper.GetOrCreateLocationId(conn, BarDatabaseHelper.GetCurrentOperatorStation());
                    string histSql = @"
                        SELECT DISTINCT TOP 20
                            LTRIM(RTRIM(ISNULL(CustomerNIC, ''))) AS CustomerNIC,
                            LTRIM(RTRIM(ISNULL(CustomerOfficialNo, ''))) AS CustomerOfficialNo,
                            LTRIM(RTRIM(ISNULL(CustomerName, ''))) AS CustomerName
                        FROM dbo.Bar_Sales_Headers
                        WHERE LocationID = @locId
                          AND (ISNULL(CustomerOfficialNo, '') LIKE @q
                               OR ISNULL(CustomerName, '') LIKE @q
                               OR ISNULL(CustomerNIC, '') LIKE @q)
                        ORDER BY CustomerName";
                    using (var cmd = new SqlCommand(histSql, conn))
                    {
                        cmd.Parameters.AddWithValue("@locId", locId);
                        cmd.Parameters.AddWithValue("@q", "%" + query + "%");
                        using (var rdr = cmd.ExecuteReader())
                        {
                            while (rdr.Read())
                            {
                                string nic = Convert.ToString(rdr["CustomerNIC"]).Trim();
                                string offNo = Convert.ToString(rdr["CustomerOfficialNo"]).Trim();
                                string name = Convert.ToString(rdr["CustomerName"]).Trim();
                                if (string.IsNullOrEmpty(nic) && string.IsNullOrEmpty(offNo) && string.IsNullOrEmpty(name))
                                    continue;

                                string key = !string.IsNullOrEmpty(nic) ? ("NIC:" + nic) : ("OFF:" + offNo + "|" + name);
                                if (seenKeys.Add(key))
                                {
                                    string idPart = !string.IsNullOrEmpty(offNo) ? offNo : (!string.IsNullOrEmpty(nic) ? nic : "WALK-IN");
                                    string label = $"{idPart} - {name}".Trim();
                                    string val = $"{nic}|{offNo}|{name}";
                                    ddlPrevPersonResults.Items.Add(new ListItem(label, val));
                                }
                            }
                        }
                    }
                }
            }
            catch { }

            if (ddlPrevPersonResults.Items.Count > 0)
            {
                divPrevPersonSelectRow.Visible = true;
                ddlPrevPersonResults.SelectedIndex = 0;
            }
            else
            {
                divPrevPersonSelectRow.Visible = false;
            }

            LoadPreviousSales();
        }

        protected void ddlPrevPersonResults_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadPreviousSales();
        }

        protected void btnClearPrevPerson_Click(object sender, EventArgs e)
        {
            txtPrevPersonSearch.Text = "";
            ddlPrevPersonResults.Items.Clear();
            divPrevPersonSelectRow.Visible = false;
            LoadPreviousSales();
        }

        private void ShowPrevSalesModalAlert(string htmlMessage, string alertType)
        {
            lblPrevSalesModalAlert.Text = $"<div class='alert alert-{alertType} alert-dismissible fade show py-2 mb-2 small' role='alert'>{htmlMessage}<button type='button' class='close py-2' data-dismiss='alert' aria-label='Close'><span aria-hidden='true'>&times;</span></button></div>";
        }

        private void LoadPreviousSales()
        {
            lblPrevSalesModalAlert.Text = "";
            DateTime fromDate = DateTime.MinValue;
            DateTime toDate = DateTime.MinValue;
            bool hasFrom = !string.IsNullOrWhiteSpace(txtPrevFromDate.Text) &&
                           DateTime.TryParse(txtPrevFromDate.Text.Trim(), out fromDate);
            bool hasTo = !string.IsNullOrWhiteSpace(txtPrevToDate.Text) &&
                         DateTime.TryParse(txtPrevToDate.Text.Trim(), out toDate);

            if (!string.IsNullOrWhiteSpace(txtPrevFromDate.Text) && !hasFrom)
            {
                ShowPrevSalesModalAlert("Please enter a valid From Date.", "warning");
                return;
            }
            if (!string.IsNullOrWhiteSpace(txtPrevToDate.Text) && !hasTo)
            {
                ShowPrevSalesModalAlert("Please enter a valid To Date.", "warning");
                return;
            }
            if (hasFrom && hasTo && fromDate.Date > toDate.Date)
            {
                ShowPrevSalesModalAlert("From Date cannot be later than To Date.", "warning");
                return;
            }

            bool hasSelectedPerson = divPrevPersonSelectRow.Visible &&
                                     ddlPrevPersonResults.Items.Count > 0 &&
                                     ddlPrevPersonResults.SelectedIndex >= 0 &&
                                     !string.IsNullOrEmpty(ddlPrevPersonResults.SelectedValue);

            string selNic = "", selOffNo = "", selName = "";
            if (hasSelectedPerson)
            {
                string[] parts = ddlPrevPersonResults.SelectedValue.Split('|');
                selNic = parts.Length > 0 ? parts[0].Trim() : "";
                selOffNo = parts.Length > 1 ? parts[1].Trim() : "";
                selName = parts.Length > 2 ? parts[2].Trim() : "";
            }
            string personText = hasSelectedPerson ? "" : (txtPrevPersonSearch.Text ?? "").Trim();

            try
            {
                using (var conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();
                    int locId = BarDatabaseHelper.GetOrCreateLocationId(conn, BarDatabaseHelper.GetCurrentOperatorStation());

                    var whereParts = new List<string> { "LocationID = @locId" };
                    if (hasFrom) whereParts.Add("CAST(SaleDate AS DATE) >= @fromDate");
                    if (hasTo) whereParts.Add("CAST(SaleDate AS DATE) <= @toDate");

                    if (hasSelectedPerson)
                    {
                        if (!string.IsNullOrEmpty(selNic))
                        {
                            whereParts.Add("LTRIM(RTRIM(ISNULL(CustomerNIC, ''))) = @selNic");
                        }
                        else
                        {
                            whereParts.Add("LTRIM(RTRIM(ISNULL(CustomerOfficialNo, ''))) = @selOffNo AND LTRIM(RTRIM(ISNULL(CustomerName, ''))) = @selName");
                        }
                    }
                    else if (!string.IsNullOrEmpty(personText))
                    {
                        whereParts.Add("(ISNULL(CustomerOfficialNo, '') LIKE @personQ OR ISNULL(CustomerName, '') LIKE @personQ OR ISNULL(CustomerNIC, '') LIKE @personQ)");
                    }

                    string sql = $@"
                        SELECT TOP 300
                            SaleID,
                            ReceiptNo,
                            SaleDate,
                            CustomerType,
                            ISNULL(CustomerOfficialNo, '') AS CustomerOfficialNo,
                            ISNULL(CustomerName, '') AS CustomerName,
                            TotalAmount,
                            OperatorLoginID,
                            IsReprinted,
                            IsCancelled
                        FROM dbo.Bar_Sales_Headers
                        WHERE {string.Join(" AND ", whereParts)}
                        ORDER BY SaleDate DESC, SaleID DESC";

                    DataTable dt = new DataTable();
                    using (var cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@locId", locId);
                        if (hasFrom) cmd.Parameters.AddWithValue("@fromDate", fromDate.Date);
                        if (hasTo) cmd.Parameters.AddWithValue("@toDate", toDate.Date);
                        if (hasSelectedPerson)
                        {
                            if (!string.IsNullOrEmpty(selNic))
                            {
                                cmd.Parameters.AddWithValue("@selNic", selNic);
                            }
                            else
                            {
                                cmd.Parameters.AddWithValue("@selOffNo", selOffNo);
                                cmd.Parameters.AddWithValue("@selName", selName);
                            }
                        }
                        else if (!string.IsNullOrEmpty(personText))
                        {
                            cmd.Parameters.AddWithValue("@personQ", "%" + personText + "%");
                        }

                        new SqlDataAdapter(cmd).Fill(dt);
                    }

                    gvPreviousSales.DataSource = dt;
                    gvPreviousSales.DataBind();

                    decimal activeTotal = 0m;
                    foreach (DataRow r in dt.Rows)
                    {
                        if (!Convert.ToBoolean(r["IsCancelled"]))
                        {
                            activeTotal += Convert.ToDecimal(r["TotalAmount"]);
                        }
                    }

                    string rangeLabel = (hasFrom || hasTo)
                        ? $"{(hasFrom ? fromDate.ToString("yyyy-MM-dd") : "Beginning")} to {(hasTo ? toDate.ToString("yyyy-MM-dd") : "Latest")}"
                        : "Latest to history";
                    string personLabel = hasSelectedPerson
                        ? $" for {ddlPrevPersonResults.SelectedItem.Text}"
                        : (!string.IsNullOrEmpty(personText) ? $" matching '{personText}'" : "");
                    lblPrevSalesSummary.Text = $"Showing {dt.Rows.Count} transaction(s) ({rangeLabel}{personLabel})";
                    lblPrevSalesTotal.Text = activeTotal.ToString("N2");
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Error loading previous sales: " + Server.HtmlEncode(ex.Message), "danger");
            }
        }

        protected void btnShowPrinterSettings_Click(object sender, EventArgs e)
        {
            pnlPosSettingsModal.Visible = true;
        }

        protected void btnClosePosSettings_Click(object sender, EventArgs e)
        {
            pnlPosSettingsModal.Visible = false;
        }

        protected void btnSearchCustomer_Click(object sender, EventArgs e)
        {
            string search = txtCustomerSearch.Text.Trim();
            if (string.IsNullOrEmpty(search))
            {
                if (string.Equals(rblCustomerType.SelectedValue, "DirectCash", StringComparison.OrdinalIgnoreCase))
                {
                    ResetCustomerInfo();
                    FocusControlByClientId(txtCashCustomerName, true);
                    return;
                }
                ShowAlert("Please enter an Official Number, NIC, or Name to search.", "warning");
                return;
            }

            SearchCustomerInHRMS(search);
        }

        private void SearchCustomerInHRMS(string query)
        {
            string hrmsConnStr = ConfigurationManager.ConnectionStrings["CGHRMS"]?.ConnectionString;
            if (string.IsNullOrEmpty(hrmsConnStr))
            {
                ShowAlert("HRMS database connection not configured.", "danger");
                return;
            }

            string activeSystem = BarDatabaseHelper.GetActiveBarSystem();
            bool isOfficers = (activeSystem == BarDatabaseHelper.SystemOfficers);

            ddlCustomerResults.Items.Clear();

            // 1. Search in SLCG_Person HRMS table
            string sql = @"
                SELECT TOP 25 
                    NATIONAL_ID, 
                    ISNULL(OFFICIAL_NO_Navy, '') AS OFFICIAL_NO_Navy, 
                    ISNULL(OCGN_SLCG_number, '') AS OCGN_SLCG_number, 
                    ISNULL(NAME_initial, '') AS NAME_initial, 
                    ISNULL(NAME_surname, '') AS NAME_surname, 
                    ISNULL(FULL_NAME, '') AS FULL_NAME, 
                    ISNULL(RANK_RATE, '') AS RANK_RATE, 
                    ISNULL(Station, '') AS Station, 
                    ISNULL(SLCG_ID_TYPE, '') AS SLCG_ID_TYPE 
                FROM dbo.SLCG_Person 
                WHERE (OFFICIAL_NO_Navy LIKE @q 
                    OR OCGN_SLCG_number LIKE @q 
                    OR NATIONAL_ID LIKE @q 
                    OR FULL_NAME LIKE @q 
                    OR NAME_initial LIKE @q 
                    OR NAME_surname LIKE @q) ";

            if (isOfficers)
            {
                sql += " AND (SLCG_ID_TYPE LIKE '%OCGN%') ";
            }
            else
            {
                sql += " AND (SLCG_ID_TYPE LIKE '%SCGN%') ";
            }

            sql += " ORDER BY CASE WHEN OFFICIAL_NO_Navy <> '' THEN OFFICIAL_NO_Navy ELSE OCGN_SLCG_number END";

            try
            {
                using (SqlConnection conn = new SqlConnection(hrmsConnStr))
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@q", "%" + query + "%");
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    foreach (DataRow r in dt.Rows)
                    {
                        string rank = r["RANK_RATE"]?.ToString() ?? "";
                        if (!isOfficers && !BarDatabaseHelper.IsSeniorSailorRank(rank))
                        {
                            continue; // Skip junior ratings
                        }

                        string offNavy = r["OFFICIAL_NO_Navy"]?.ToString().Trim() ?? "";
                        string ocgnNo = r["OCGN_SLCG_number"]?.ToString().Trim() ?? "";
                        string offNo = !string.IsNullOrEmpty(offNavy) ? offNavy : ocgnNo;
                        if (!string.IsNullOrEmpty(offNavy) && !string.IsNullOrEmpty(ocgnNo) && !offNavy.Equals(ocgnNo, StringComparison.OrdinalIgnoreCase))
                        {
                            offNo = $"{offNavy} ({ocgnNo})";
                        }

                        string init = r["NAME_initial"]?.ToString().Trim() ?? "";
                        string surname = r["NAME_surname"]?.ToString().Trim() ?? "";
                        string full = r["FULL_NAME"]?.ToString().Trim() ?? "";
                        string name = (!string.IsNullOrEmpty(init) || !string.IsNullOrEmpty(surname)) ? $"{init} {surname}".Trim() : full;

                        string nic = r["NATIONAL_ID"]?.ToString().Trim() ?? "";
                        if (string.IsNullOrEmpty(nic) && !string.IsNullOrEmpty(offNo))
                        {
                            nic = "OFFNO-" + offNo;
                        }
                        string station = r["Station"]?.ToString().Trim() ?? "";

                        string text = $"[MEMBER] {offNo} - {rank} {name} [{station}]";
                        string val = $"{nic}|{offNo}|{rank} {name}|{station}|{rank}";
                        ddlCustomerResults.Items.Add(new ListItem(text, val));
                    }
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Error searching personnel in HRMS: " + ex.Message, "danger");
            }

            // 2. Also search registered Visitor Customers in active Bar DB (skip in SharedBill mode since Monthly A/C split applies to personnel)
            bool isSharedBillMode = string.Equals(rblCustomerType.SelectedValue, "SharedBill", StringComparison.OrdinalIgnoreCase);
            if (!isSharedBillMode)
            {
                try
                {
                    using (SqlConnection barConn = BarDatabaseHelper.GetBarConnection())
                    using (SqlCommand cmdV = new SqlCommand(@"
                        SELECT TOP 15 VisitorID, VisitorName, ISNULL(OfficialNo, '') AS OfficialNo, ISNULL(NIC_Number, '') AS NIC_Number, 
                               ISNULL(ContactNumber, '') AS ContactNumber, ISNULL(Organization, '') AS Organization
                        FROM dbo.Bar_Visitor_Customers
                        WHERE IsActive = 1 AND (VisitorName LIKE @q OR OfficialNo LIKE @q OR NIC_Number LIKE @q OR Organization LIKE @q)
                        ORDER BY VisitorName", barConn))
                    {
                        cmdV.Parameters.AddWithValue("@q", "%" + query + "%");
                        barConn.Open();
                        using (SqlDataReader vr = cmdV.ExecuteReader())
                        {
                            while (vr.Read())
                            {
                                int vid = Convert.ToInt32(vr["VisitorID"]);
                                string vName = vr["VisitorName"].ToString();
                                string vOff = vr["OfficialNo"].ToString();
                                string vNic = vr["NIC_Number"].ToString();
                                string vOrg = vr["Organization"].ToString();

                                string displayOff = !string.IsNullOrEmpty(vOff) ? vOff : (!string.IsNullOrEmpty(vNic) ? vNic : "VISITOR");
                                string displayOrg = !string.IsNullOrEmpty(vOrg) ? $" [{vOrg}]" : "";
                                string itemText = $"[VISITOR] {vName} ({displayOff}){displayOrg}";
                                string itemVal = $"VISITOR:{vid}|{vOff}|{vName}|{vOrg}|Visitor / External Customer|{vNic}";
                                ddlCustomerResults.Items.Add(new ListItem(itemText, itemVal));
                            }
                        }
                    }
                }
                catch { }
            }

            ddlCustomerResults.AutoPostBack = !isSharedBillMode;
            if (ddlCustomerResults.Items.Count > 0)
            {
                if (isSharedBillMode)
                {
                    if (ddlCustomerResults.Items.Count == 1)
                    {
                        string onlyVal = ddlCustomerResults.Items[0].Value;
                        string[] parts = onlyVal.Split('|');
                        string addedName = parts.Length > 2 ? parts[2].Trim() : "Selected member";
                        if (AddMemberFromDropdownValue(onlyVal, showDuplicateAlert: true))
                        {
                            ResetCustomerInfo();
                            ShowAlert($"<i class='fas fa-user-check mr-1'></i> Added <strong>{Server.HtmlEncode(addedName)}</strong> to Shared Bill. Search the next member.", "success");
                        }
                        else
                        {
                            ResetCustomerInfo();
                        }
                        FocusControlByClientId(txtCustomerSearch, true);
                    }
                    else
                    {
                        ddlCustomerResults.Items.Insert(0, new ListItem($"-- Select member to add ({ddlCustomerResults.Items.Count} matches) --", ""));
                        ddlCustomerResults.SelectedIndex = 0;
                        divCustomerPrompt.Visible = false;
                        ddlCustomerResults.Visible = true;
                        divAddFromDropdownAppend.Visible = true;
                        pnlCustomerDetails.Visible = false;
                        FocusControlByClientId(ddlCustomerResults, false);
                    }
                    return;
                }

                divCustomerPrompt.Visible = false;
                ddlCustomerResults.Visible = true;
                divAddFromDropdownAppend.Visible = false;
                SelectCustomerFromValue(ddlCustomerResults.Items[0].Value);
                FocusControlByClientId(ddlCustomerResults, false);
            }
            else
            {
                divCustomerPrompt.Visible = true;
                ddlCustomerResults.Visible = false;
                divAddFromDropdownAppend.Visible = false;
                pnlCustomerDetails.Visible = false;
                bool isDirectCash = string.Equals(rblCustomerType.SelectedValue, "DirectCash", StringComparison.OrdinalIgnoreCase);
                bool isMonthly = string.Equals(rblCustomerType.SelectedValue, "MonthlyAccount", StringComparison.OrdinalIgnoreCase);
                pnlCashCustomer.Visible = isDirectCash;
                pnlUnregisteredMonthlyCustomer.Visible = isMonthly;

                if (isMonthly)
                {
                    txtUnregOfficialNo.Text = query;
                    txtUnregName.Text = "";
                    ShowAlert($"No matching personnel found in HRMS for '<strong>{Server.HtmlEncode(query)}</strong>'. Enter Official Number &amp; Name below to continue under Monthly Account.", "warning");
                    FocusControlByClientId(txtUnregName, true);
                }
                else
                {
                    ShowAlert($"No matching personnel found for '<strong>{Server.HtmlEncode(query)}</strong>'.", "warning");
                    FocusControlByClientId(txtCustomerSearch, true);
                }
            }
        }

        protected void btnUseUnregMember_Click(object sender, EventArgs e)
        {
            string offNo = txtUnregOfficialNo.Text.Trim().ToUpper();
            string name = txtUnregName.Text.Trim();

            if (string.IsNullOrEmpty(offNo) || string.IsNullOrEmpty(name))
            {
                ShowAlert("Please enter both Official Number and Full Name for the unregistered member.", "warning");
                FocusControlByClientId(string.IsNullOrEmpty(offNo) ? txtUnregOfficialNo : txtUnregName, true);
                return;
            }

            string cleanOffNo = System.Text.RegularExpressions.Regex.Replace(offNo, @"\s+", "");
            lblCustTypeBadge.Text = "UNREGISTERED";
            lblCustTypeBadge.CssClass = "badge badge-warning text-dark mr-1";
            lblCustNIC.Text = "UNREG-" + cleanOffNo;
            lblCustOfficialNo.Text = offNo;
            lblCustName.Text = name;
            lblCustStation.Text = "Unregistered / Manual";
            lblCustRank.Text = "Unregistered";

            pnlCustomerDetails.Visible = true;
            pnlUnregisteredMonthlyCustomer.Visible = false;
            pnlCashCustomer.Visible = false;
            divCustomerPrompt.Visible = false;

            lblCustOutstanding.Text = "0.00";
            FocusControlByClientId(txtPosItemSearch, true);
        }

        protected void ddlCustomerResults_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (string.Equals(rblCustomerType.SelectedValue, "SharedBill", StringComparison.OrdinalIgnoreCase))
            {
                AddSelectedDropdownMemberToSharedBill();
                return;
            }
            if (!string.IsNullOrEmpty(ddlCustomerResults.SelectedValue))
            {
                SelectCustomerFromValue(ddlCustomerResults.SelectedValue);
                FocusControlByClientId(txtPosItemSearch, true);
            }
        }

        private void SelectCustomerFromValue(string val)
        {
            if (val.StartsWith("VISITOR:"))
            {
                // Format: VISITOR:{vid}|{offNo}|{name}|{organization}|Visitor / External Customer|{nic}
                string[] parts = val.Split('|');
                string vidStr = parts[0].Substring("VISITOR:".Length);
                string offNo = parts.Length > 1 ? parts[1] : "";
                string name = parts.Length > 2 ? parts[2] : "";
                string org = parts.Length > 3 ? parts[3] : "";
                string rank = parts.Length > 4 ? parts[4] : "Visitor";
                string nic = parts.Length > 5 ? parts[5] : "";

                bool isDirectCashVisitor = string.Equals(rblCustomerType.SelectedValue, "DirectCash", StringComparison.OrdinalIgnoreCase);
                lblCustTypeBadge.Text = isDirectCashVisitor ? "VISITOR (CASH)" : "VISITOR";
                lblCustTypeBadge.CssClass = isDirectCashVisitor ? "badge badge-success mr-1" : "badge badge-warning text-dark mr-1";

                lblCustNIC.Text = !string.IsNullOrEmpty(nic) ? nic : $"VISITOR-{vidStr}";
                lblCustOfficialNo.Text = !string.IsNullOrEmpty(offNo) ? offNo : "VISITOR";
                lblCustName.Text = name;
                lblCustStation.Text = !string.IsNullOrEmpty(org) ? org : "Visitor / Guest";
                lblCustRank.Text = rank;
                lblCustOutstanding.Text = "0.00";

                pnlCustomerDetails.Visible = true;
                pnlCashCalculation.Visible = true;
                pnlCustomerSearch.Visible = true;
                pnlCashCustomer.Visible = false;
                return;
            }

            // Member val format: nic|offNo|name|station|rank
            string[] memberParts = val.Split('|');
            if (memberParts.Length >= 4)
            {
                bool isDirectCash = string.Equals(rblCustomerType.SelectedValue, "DirectCash", StringComparison.OrdinalIgnoreCase);
                lblCustTypeBadge.Text = isDirectCash ? "MEMBER (CASH)" : "MEMBER";
                lblCustTypeBadge.CssClass = isDirectCash ? "badge badge-success mr-1" : "badge badge-primary mr-1";

                lblCustNIC.Text = memberParts[0];
                lblCustOfficialNo.Text = memberParts[1];
                lblCustName.Text = memberParts[2];
                lblCustStation.Text = memberParts[3];
                lblCustRank.Text = memberParts.Length > 4 ? memberParts[4] : "";

                bool isSharedMode = string.Equals(rblCustomerType.SelectedValue, "SharedBill", StringComparison.OrdinalIgnoreCase);
                if (!isSharedMode)
                {
                    // Look up current month pending bill or balance in the active bar database
                    LoadCustomerCurrentBill(memberParts[0]);
                }

                btnAddSharedMember.Visible = isSharedMode;
                pnlCustomerDetails.Visible = true;
                pnlCashCalculation.Visible = isDirectCash;
                pnlCashCustomer.Visible = false;
            }
        }

        private void LoadCustomerCurrentBill(string nic)
        {
            try
            {
                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();
                    string currentMonth = DateTime.Now.ToString("yyyy-MM");
                    string sql = "SELECT TOP 1 ConsolidatedTotal, PendingRecoveryBalance FROM dbo.Bar_Monthly_Bills WHERE CustomerNIC = @nic AND BillingMonthYear = @month";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@nic", nic);
                        cmd.Parameters.AddWithValue("@month", currentMonth);
                        using (SqlDataReader rdr = cmd.ExecuteReader())
                        {
                            if (rdr.Read())
                            {
                                decimal pending = Convert.ToDecimal(rdr["PendingRecoveryBalance"] != DBNull.Value ? rdr["PendingRecoveryBalance"] : 0);
                                lblCustOutstanding.Text = pending.ToString("N2");
                            }
                            else
                            {
                                lblCustOutstanding.Text = "0.00";
                            }
                        }
                    }
                }
            }
            catch
            {
                lblCustOutstanding.Text = "0.00";
            }
        }

        private void ResetCustomerInfo()
        {
            txtCustomerSearch.Text = "";
            ddlCustomerResults.Items.Clear();
            ddlCustomerResults.Visible = false;
            divAddFromDropdownAppend.Visible = false;
            ddlCustomerResults.AutoPostBack = !string.Equals(rblCustomerType.SelectedValue, "SharedBill", StringComparison.OrdinalIgnoreCase);
            divCustomerPrompt.Visible = true;
            pnlCustomerDetails.Visible = false;
            pnlCashCustomer.Visible = string.Equals(rblCustomerType.SelectedValue, "DirectCash", StringComparison.OrdinalIgnoreCase);
            lblCustNIC.Text = "";
            lblCustOfficialNo.Text = "";
            lblCustName.Text = "";
            lblCustStation.Text = "";
            lblCustRank.Text = "";
            if (!string.Equals(rblCustomerType.SelectedValue, "SharedBill", StringComparison.OrdinalIgnoreCase))
            {
                lblCustOutstanding.Text = "0.00";
            }
            btnAddSharedMember.Visible = false;
            lblCustTypeBadge.Text = "";
        }

        #endregion

        #region Beverage & Item Dropdowns

        private void LoadCategories()
        {
            try
            {
                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                using (SqlCommand cmd = new SqlCommand("SELECT CategoryID, CategoryName FROM dbo.Bar_Item_Categories WHERE IsActive = 1 ORDER BY DisplayOrder, CategoryName", conn))
                {
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    ddlCategory.Items.Clear();
                    ddlCategory.Items.Add(new ListItem("-- All Categories --", "0"));

                    foreach (DataRow r in dt.Rows)
                    {
                        ddlCategory.Items.Add(new ListItem(r["CategoryName"].ToString(), r["CategoryID"].ToString()));
                    }
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Error loading categories: " + ex.Message, "danger");
            }
        }

        protected void ddlCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadItemsByCategory();
        }

        private void LoadItemsByCategory()
        {
            int catId = 0;
            int.TryParse(ddlCategory.SelectedValue, out catId);

            try
            {
                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();
                    int locationId = BarDatabaseHelper.GetOrCreateLocationId(conn,
                        BarDatabaseHelper.GetCurrentOperatorStation());
                    string sql = @"
                        SELECT 
                            i.ItemID, 
                            i.ItemCode, 
                            i.ItemName, 
                            i.SalesUnit, 
                            ISNULL((SELECT TOP 1 b.SellingPricePerSalesUnit FROM dbo.Bar_Stock_Batches b
                                    WHERE b.LocationID=@loc AND b.ItemID=i.ItemID AND b.RemainingQuantity>0
                                    ORDER BY b.ReceivedDate,b.BatchID), 0) AS SellingPrice,
                            ISNULL((SELECT SUM(b.RemainingQuantity) FROM dbo.Bar_Stock_Batches b
                                    WHERE b.LocationID=@loc AND b.ItemID=i.ItemID AND b.RemainingQuantity>0), 0) AS AvailableStock,
                            ISNULL((SELECT COUNT(*) FROM dbo.Bar_Stock_Batches b
                                    WHERE b.LocationID=@loc AND b.ItemID=i.ItemID AND b.RemainingQuantity>0), 0) AS ActiveBatchCount,
                            ISNULL((SELECT COUNT(DISTINCT b.SellingPricePerSalesUnit) FROM dbo.Bar_Stock_Batches b
                                    WHERE b.LocationID=@loc AND b.ItemID=i.ItemID AND b.RemainingQuantity>0), 0) AS DistinctPriceCount
                        FROM dbo.Bar_Items i 
                        WHERE i.IsActive = 1 ";

                    if (catId > 0)
                    {
                        sql += " AND i.CategoryID = @catId ";
                    }

                    sql += @" ORDER BY CASE WHEN ISNULL((SELECT SUM(b.RemainingQuantity) FROM dbo.Bar_Stock_Batches b
                                    WHERE b.LocationID=@loc AND b.ItemID=i.ItemID AND b.RemainingQuantity>0), 0) > 0 THEN 0 ELSE 1 END, i.ItemName";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@loc", locationId);
                        if (catId > 0) cmd.Parameters.AddWithValue("@catId", catId);

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        ddlItem.Items.Clear();
                        ddlItem.Items.Add(new ListItem("-- Select Beverage Item --", "0"));

                        foreach (DataRow r in dt.Rows)
                        {
                            string id = r["ItemID"].ToString();
                            string name = r["ItemName"].ToString();
                            string unit = r["SalesUnit"].ToString();
                            decimal price = Convert.ToDecimal(r["SellingPrice"]);

                            string itemText = $"{name} ({unit} @ Rs. {price:N2})";
                            ddlItem.Items.Add(new ListItem(itemText, id));
                        }

                        rptSearchProducts.DataSource = dt;
                        rptSearchProducts.DataBind();
                    }
                }

                ClearItemDetails();
            }
            catch (Exception ex)
            {
                ShowAlert("Error loading items: " + ex.Message, "danger");
            }
        }

        protected void ddlItem_SelectedIndexChanged(object sender, EventArgs e)
        {
            int itemId = 0;
            if (int.TryParse(ddlItem.SelectedValue, out itemId) && itemId > 0)
            {
                LoadItemDetails(itemId);
            }
            else
            {
                ClearItemDetails();
            }
        }

        private void LoadItemDetails(int itemId)
        {
            try
            {
                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();
                    int locId = BarDatabaseHelper.GetOrCreateLocationId(conn, BarDatabaseHelper.GetCurrentOperatorStation());

                    // Get Item details & current selling price from verified Bar_Items schema
                    string sql = @"
                        SELECT 
                            i.ItemID, 
                            i.ItemCode, 
                            i.ItemName, 
                            i.SalesUnit, 
                            ISNULL((SELECT TOP 1 b.SellingPricePerSalesUnit FROM dbo.Bar_Stock_Batches b
                                    WHERE b.LocationID=@locId AND b.ItemID=i.ItemID AND b.RemainingQuantity>0
                                    ORDER BY b.ReceivedDate,b.BatchID), 0) AS SellingPrice,
                            ISNULL((SELECT SUM(b.RemainingQuantity) FROM dbo.Bar_Stock_Batches b
                                    WHERE b.LocationID=@locId AND b.ItemID=i.ItemID), 0) AS AvailableStock
                        FROM dbo.Bar_Items i
                        WHERE i.ItemID = @itemId";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@locId", locId);
                        cmd.Parameters.AddWithValue("@itemId", itemId);

                        using (SqlDataReader rdr = cmd.ExecuteReader())
                        {
                            if (rdr.Read())
                            {
                                string unit = rdr["SalesUnit"].ToString();
                                txtServingUnit.Text = unit;
                                decimal price = Convert.ToDecimal(rdr["SellingPrice"]);
                                txtUnitPrice.Text = price.ToString("F2");
                                decimal stock = Convert.ToDecimal(rdr["AvailableStock"]);
                                txtAvailableStock.Text = stock.ToString("F2");
                                lblUnitAvailMini.Text = $"{unit} / {stock:0.##}";
                                txtQuantity.Text = "1";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Error loading item details: " + ex.Message, "danger");
            }
        }

        private void ClearItemDetails()
        {
            txtServingUnit.Text = "";
            txtUnitPrice.Text = "0.00";
            txtAvailableStock.Text = "0.00";
            lblUnitAvailMini.Text = "-";
            txtQuantity.Text = "1";
        }

        #endregion

        #region Cart & Order Processing

        private void InitCartTable()
        {
            if (ViewState["CartDataTable"] == null)
            {
                DataTable dt = new DataTable();
                dt.Columns.Add("ItemID", typeof(int));
                dt.Columns.Add("ItemCode", typeof(string));
                dt.Columns.Add("ItemName", typeof(string));
                dt.Columns.Add("ServingUnit", typeof(string));
                dt.Columns.Add("Quantity", typeof(decimal));
                dt.Columns.Add("UnitPrice", typeof(decimal));
                dt.Columns.Add("SubTotal", typeof(decimal));
                dt.Columns.Add("BatchID", typeof(long));
                dt.Columns.Add("LotLabel", typeof(string));

                ViewState["CartDataTable"] = dt;
            }
            else
            {
                EnsureCartColumns(ViewState["CartDataTable"] as DataTable);
            }
            BindCartGrid();
        }

        private void EnsureCartColumns(DataTable dt)
        {
            if (dt == null) return;
            if (!dt.Columns.Contains("BatchID"))
            {
                dt.Columns.Add("BatchID", typeof(long));
                foreach (DataRow r in dt.Rows) r["BatchID"] = 0L;
            }
            if (!dt.Columns.Contains("LotLabel"))
            {
                dt.Columns.Add("LotLabel", typeof(string));
                foreach (DataRow r in dt.Rows) r["LotLabel"] = "";
            }
        }

        private Dictionary<long, decimal> GetReservedBatchesForItem(DataTable dt, int itemId)
        {
            var reserved = new Dictionary<long, decimal>();
            if (dt == null) return reserved;
            foreach (DataRow r in dt.Rows)
            {
                if (Convert.ToInt32(r["ItemID"]) != itemId) continue;
                long bid = r["BatchID"] == DBNull.Value ? 0L : Convert.ToInt64(r["BatchID"]);
                if (bid > 0)
                {
                    decimal q = Convert.ToDecimal(r["Quantity"]);
                    reserved[bid] = reserved.ContainsKey(bid) ? (reserved[bid] + q) : q;
                }
            }
            return reserved;
        }

        private void BindCartGrid()
        {
            DataTable dt = ViewState["CartDataTable"] as DataTable;
            gvCart.DataSource = dt;
            gvCart.DataBind();

            decimal grandTotal = 0;
            if (dt != null)
            {
                foreach (DataRow r in dt.Rows)
                {
                    grandTotal += Convert.ToDecimal(r["SubTotal"]);
                }
            }
            lblCartGrandTotal.Text = grandTotal.ToString("N2");
            RecalculateSharedShares();
        }

        protected void rptSearchProducts_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int itemId = 0;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out itemId) || itemId <= 0) return;

            TextBox rowQtyBox = e.Item.FindControl("txtRowQty") as TextBox;
            decimal qty = 1m;
            string rawQty = rowQtyBox != null ? rowQtyBox.Text.Trim() : "1";

            if (e.CommandName == "ChooseLot")
            {
                if (!decimal.TryParse(rawQty, out qty) || qty <= 0) qty = 1m;
                OpenSelectLotModal(itemId, qty);
                return;
            }

            if (e.CommandName == "QuickAdd")
            {
                if (!decimal.TryParse(rawQty, out qty) || qty <= 0)
                {
                    ShowAlert("Please enter a valid positive selling quantity.", "warning");
                    return;
                }

                if (ddlItem.Items.FindByValue(itemId.ToString()) != null)
                {
                    ddlItem.SelectedValue = itemId.ToString();
                }
                AddItemToCart(itemId, qty);
                if (rowQtyBox != null) rowQtyBox.Text = "1";
                LoadItemDetails(itemId);
                FocusControlByClientId(txtPosItemSearch, true);
            }
        }

        private void OpenSelectLotModal(int itemId, decimal defaultQty)
        {
            hfLotModalItemId.Value = itemId.ToString();
            txtLotModalQty.Text = defaultQty > 0 ? defaultQty.ToString("0.##") : "1";
            lblLotModalNotice.Text = "";
            if (LoadItemLotsModal(itemId))
            {
                pnlSelectLotModal.Visible = true;
            }
        }

        private bool LoadItemLotsModal(int itemId)
        {
            try
            {
                DataTable cartDt = ViewState["CartDataTable"] as DataTable;
                EnsureCartColumns(cartDt);
                var directReserved = GetReservedBatchesForItem(cartDt, itemId);
                decimal fifoQtyInCart = 0m;
                if (cartDt != null)
                {
                    foreach (DataRow r in cartDt.Rows)
                    {
                        if (Convert.ToInt32(r["ItemID"]) == itemId &&
                            (r["BatchID"] == DBNull.Value || Convert.ToInt64(r["BatchID"]) <= 0))
                        {
                            fifoQtyInCart += Convert.ToDecimal(r["Quantity"]);
                        }
                    }
                }

                using (var conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();
                    int locId = BarDatabaseHelper.GetOrCreateLocationId(conn, BarDatabaseHelper.GetCurrentOperatorStation());

                    using (var icmd = new SqlCommand(
                        "SELECT ItemName, SalesUnit FROM dbo.Bar_Items WHERE ItemID=@item AND IsActive=1", conn))
                    {
                        icmd.Parameters.AddWithValue("@item", itemId);
                        using (var rdr = icmd.ExecuteReader())
                        {
                            if (!rdr.Read())
                            {
                                ShowAlert("Selected item is no longer active.", "warning");
                                return false;
                            }
                            lblLotModalItemName.Text = rdr["ItemName"].ToString();
                            lblLotModalServingUnit.Text = rdr["SalesUnit"].ToString();
                        }
                    }

                    string sql = @"
                        SELECT
                            b.BatchID,
                            b.ReceivedDate,
                            b.RemainingQuantity,
                            b.SellingPricePerSalesUnit,
                            CASE
                                WHEN p.PurchaseID IS NOT NULL THEN
                                    COALESCE(NULLIF(LTRIM(RTRIM(p.PurchaseReference)), ''), '#' + CONVERT(varchar(20), p.PurchaseID))
                                    + CASE WHEN ISNULL(LTRIM(RTRIM(p.InvoiceNumber)), '') <> '' THEN ' (Inv: ' + p.InvoiceNumber + ')' ELSE '' END
                                WHEN b.IsOpeningStock = 1 THEN 'Opening Stock'
                                ELSE 'Stock Adjustment / Receipt'
                            END AS SourceReference
                        FROM dbo.Bar_Stock_Batches b
                        LEFT JOIN dbo.Bar_Purchase_Items pi ON b.PurchaseItemID = pi.PurchaseItemID
                        LEFT JOIN dbo.Bar_Purchases p ON pi.PurchaseID = p.PurchaseID
                        WHERE b.LocationID = @loc AND b.ItemID = @item AND b.RemainingQuantity > 0
                        ORDER BY b.ReceivedDate, b.BatchID";

                    DataTable dt = new DataTable();
                    using (var cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@loc", locId);
                        cmd.Parameters.AddWithValue("@item", itemId);
                        new SqlDataAdapter(cmd).Fill(dt);
                    }

                    dt.Columns.Add("InCartQty", typeof(decimal));
                    dt.Columns.Add("AvailableForCart", typeof(decimal));

                    // First reserve specifically selected lots, then simulate FIFO cart reservation.
                    decimal remainingFifoToReserve = fifoQtyInCart;
                    foreach (DataRow row in dt.Rows)
                    {
                        long bid = Convert.ToInt64(row["BatchID"]);
                        decimal rem = Convert.ToDecimal(row["RemainingQuantity"]);
                        decimal specRes = directReserved.ContainsKey(bid) ? directReserved[bid] : 0m;
                        decimal afterSpec = Math.Max(0m, rem - specRes);
                        decimal fifoTaken = Math.Min(remainingFifoToReserve, afterSpec);
                        remainingFifoToReserve -= fifoTaken;

                        row["InCartQty"] = specRes + fifoTaken;
                        row["AvailableForCart"] = Math.Max(0m, afterSpec - fifoTaken);
                    }

                    gvItemLots.DataSource = dt;
                    gvItemLots.DataBind();
                }
                return true;
            }
            catch (Exception ex)
            {
                ShowAlert("Error loading stock lots: " + Server.HtmlEncode(ex.Message), "danger");
                return false;
            }
        }

        protected void btnCloseSelectLotModal_Click(object sender, EventArgs e)
        {
            pnlSelectLotModal.Visible = false;
            lblLotModalNotice.Text = "";
        }

        protected void btnAddAutoFifoFromModal_Click(object sender, EventArgs e)
        {
            int itemId = 0;
            decimal qty = 0m;
            if (!int.TryParse(hfLotModalItemId.Value, out itemId) || itemId <= 0)
            {
                pnlSelectLotModal.Visible = false;
                return;
            }
            if (!decimal.TryParse(txtLotModalQty.Text.Trim(), out qty) || qty <= 0)
            {
                ShowLotModalAlert("Please enter a valid positive selling quantity.", "warning");
                return;
            }

            string err;
            if (AddItemToCart(itemId, qty, null, out err))
            {
                pnlSelectLotModal.Visible = false;
                lblLotModalNotice.Text = "";
                LoadItemDetails(itemId);
                FocusControlByClientId(txtPosItemSearch, true);
            }
            else
            {
                ShowLotModalAlert(err, "warning");
            }
        }

        protected void gvItemLots_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "SelectLot") return;

            int itemId = 0;
            long batchId = 0;
            if (!int.TryParse(hfLotModalItemId.Value, out itemId) || itemId <= 0 ||
                !long.TryParse(Convert.ToString(e.CommandArgument), out batchId) || batchId <= 0)
            {
                return;
            }

            decimal qty = 0m;
            if (!decimal.TryParse(txtLotModalQty.Text.Trim(), out qty) || qty <= 0)
            {
                ShowLotModalAlert("Please enter a valid positive selling quantity.", "warning");
                return;
            }

            string err;
            if (AddItemToCart(itemId, qty, batchId, out err))
            {
                pnlSelectLotModal.Visible = false;
                lblLotModalNotice.Text = "";
                LoadItemDetails(itemId);
                FocusControlByClientId(txtPosItemSearch, true);
            }
            else
            {
                LoadItemLotsModal(itemId);
                ShowLotModalAlert(err, "warning");
            }
        }

        private void ShowLotModalAlert(string htmlMessage, string alertType)
        {
            lblLotModalNotice.Text = $"<div class='alert alert-{alertType} alert-dismissible fade show py-2 mb-3 small' role='alert'>{htmlMessage}<button type='button' class='close py-2' data-dismiss='alert' aria-label='Close'><span aria-hidden='true'>&times;</span></button></div>";
        }

        protected void btnAddToCart_Click(object sender, EventArgs e)
        {
            int itemId = 0;
            int.TryParse(ddlItem.SelectedValue, out itemId);
            if (itemId <= 0)
            {
                ShowAlert("Please select a beverage item first.", "warning");
                return;
            }

            decimal qty = 0;
            if (!decimal.TryParse(txtQuantity.Text.Trim(), out qty) || qty <= 0)
            {
                ShowAlert("Please enter a valid positive quantity.", "warning");
                return;
            }

            AddItemToCart(itemId, qty);
        }

        private void AddItemToCart(int itemId, decimal qty)
        {
            string err;
            if (!AddItemToCart(itemId, qty, null, out err) && !string.IsNullOrEmpty(err))
            {
                ShowAlert(err, "warning");
            }
        }

        private bool AddItemToCart(int itemId, decimal qty, long? specificBatchId, out string errorMessage)
        {
            errorMessage = null;
            if (!PermissionManager.CanPerformActionsForCurrentUser(
                $"Bar_POS_Sales.aspx?bar={BarDatabaseHelper.GetActiveBarSystem()}"))
            {
                errorMessage = "Allow Actions permission is required to add items.";
                return false;
            }

            DataTable dt = ViewState["CartDataTable"] as DataTable;
            if (dt == null)
            {
                InitCartTable();
                dt = ViewState["CartDataTable"] as DataTable;
            }
            EnsureCartColumns(dt);

            var reservedByBatch = GetReservedBatchesForItem(dt, itemId);
            decimal existingFifoQty = 0m;
            foreach (DataRow existing in dt.Rows)
            {
                if (Convert.ToInt32(existing["ItemID"]) == itemId &&
                    (existing["BatchID"] == DBNull.Value || Convert.ToInt64(existing["BatchID"]) <= 0))
                {
                    existingFifoQty += Convert.ToDecimal(existing["Quantity"]);
                }
            }

            string itemName, servingUnit;
            try
            {
                using (var conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();
                    int locationId = BarDatabaseHelper.GetOrCreateLocationId(conn,
                        BarDatabaseHelper.GetCurrentOperatorStation());
                    using (var cmd = new SqlCommand(
                        "SELECT ItemName,SalesUnit FROM dbo.Bar_Items WHERE ItemID=@item AND IsActive=1", conn))
                    {
                        cmd.Parameters.AddWithValue("@item", itemId);
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (!reader.Read()) throw new InvalidOperationException("Item is not available.");
                            itemName = reader.GetString(0);
                            servingUnit = reader.GetString(1);
                        }
                    }

                    if (specificBatchId.HasValue && specificBatchId.Value > 0)
                    {
                        long targetBatchId = specificBatchId.Value;
                        decimal batchRem = 0m;
                        decimal batchPrice = 0m;
                        using (var bcmd = new SqlCommand(@"
                            SELECT RemainingQuantity, SellingPricePerSalesUnit
                            FROM dbo.Bar_Stock_Batches
                            WHERE BatchID=@bid AND LocationID=@loc AND ItemID=@item AND RemainingQuantity>0", conn))
                        {
                            bcmd.Parameters.AddWithValue("@bid", targetBatchId);
                            bcmd.Parameters.AddWithValue("@loc", locationId);
                            bcmd.Parameters.AddWithValue("@item", itemId);
                            using (var br = bcmd.ExecuteReader())
                            {
                                if (!br.Read())
                                    throw new InvalidOperationException("Selected stock lot #" + targetBatchId + " has no remaining stock.");
                                batchRem = Convert.ToDecimal(br["RemainingQuantity"]);
                                batchPrice = Convert.ToDecimal(br["SellingPricePerSalesUnit"]);
                            }
                        }

                        decimal alreadyInBatch = reservedByBatch.ContainsKey(targetBatchId) ? reservedByBatch[targetBatchId] : 0m;
                        if (alreadyInBatch + qty > batchRem)
                        {
                            decimal remLeft = Math.Max(0m, batchRem - alreadyInBatch);
                            throw new InvalidOperationException("Selected Lot #" + targetBatchId + " only has " + remLeft.ToString("0.##") + " available for this sale.");
                        }

                        reservedByBatch[targetBatchId] = alreadyInBatch + qty;

                        DataTable refreshedFifo = null;
                        if (existingFifoQty > 0)
                        {
                            refreshedFifo = BarInventoryService.PreviewSale(conn, locationId, itemId, existingFifoQty, reservedByBatch);
                        }

                        DataRow existingBatchRow = null;
                        foreach (DataRow r in dt.Rows)
                        {
                            if (Convert.ToInt32(r["ItemID"]) == itemId &&
                                r["BatchID"] != DBNull.Value &&
                                Convert.ToInt64(r["BatchID"]) == targetBatchId)
                            {
                                existingBatchRow = r;
                                break;
                            }
                        }

                        if (existingBatchRow != null)
                        {
                            decimal newQty = Convert.ToDecimal(existingBatchRow["Quantity"]) + qty;
                            existingBatchRow["Quantity"] = newQty;
                            existingBatchRow["UnitPrice"] = batchPrice;
                            existingBatchRow["SubTotal"] = newQty * batchPrice;
                        }
                        else
                        {
                            DataRow line = dt.NewRow();
                            line["ItemID"] = itemId;
                            line["ItemCode"] = "";
                            line["ItemName"] = itemName;
                            line["ServingUnit"] = servingUnit;
                            line["Quantity"] = qty;
                            line["UnitPrice"] = batchPrice;
                            line["SubTotal"] = qty * batchPrice;
                            line["BatchID"] = targetBatchId;
                            line["LotLabel"] = "Lot #" + targetBatchId;
                            dt.Rows.Add(line);
                        }

                        if (refreshedFifo != null)
                        {
                            for (int i = dt.Rows.Count - 1; i >= 0; i--)
                            {
                                if (Convert.ToInt32(dt.Rows[i]["ItemID"]) == itemId &&
                                    (dt.Rows[i]["BatchID"] == DBNull.Value || Convert.ToInt64(dt.Rows[i]["BatchID"]) <= 0))
                                {
                                    dt.Rows.RemoveAt(i);
                                }
                            }
                            foreach (DataRow part in refreshedFifo.Rows)
                            {
                                decimal partQty = Convert.ToDecimal(part["Quantity"]);
                                decimal partPrice = Convert.ToDecimal(part["UnitPrice"]);
                                DataRow fifoLine = dt.NewRow();
                                fifoLine["ItemID"] = itemId;
                                fifoLine["ItemCode"] = "";
                                fifoLine["ItemName"] = itemName;
                                fifoLine["ServingUnit"] = servingUnit;
                                fifoLine["Quantity"] = partQty;
                                fifoLine["UnitPrice"] = partPrice;
                                fifoLine["SubTotal"] = partQty * partPrice;
                                fifoLine["BatchID"] = 0L;
                                fifoLine["LotLabel"] = "FIFO";
                                dt.Rows.Add(fifoLine);
                            }
                        }
                    }
                    else
                    {
                        decimal combinedFifoQuantity = existingFifoQty + qty;
                        DataTable preview = BarInventoryService.PreviewSale(conn, locationId, itemId, combinedFifoQuantity, reservedByBatch);
                        bool hasSpecificLotsInCart = reservedByBatch.Count > 0;

                        for (int i = dt.Rows.Count - 1; i >= 0; i--)
                        {
                            if (Convert.ToInt32(dt.Rows[i]["ItemID"]) == itemId &&
                                (dt.Rows[i]["BatchID"] == DBNull.Value || Convert.ToInt64(dt.Rows[i]["BatchID"]) <= 0))
                            {
                                dt.Rows.RemoveAt(i);
                            }
                        }
                        foreach (DataRow part in preview.Rows)
                        {
                            decimal partQty = Convert.ToDecimal(part["Quantity"]);
                            decimal partPrice = Convert.ToDecimal(part["UnitPrice"]);
                            DataRow line = dt.NewRow();
                            line["ItemID"] = itemId;
                            line["ItemCode"] = "";
                            line["ItemName"] = itemName;
                            line["ServingUnit"] = servingUnit;
                            line["Quantity"] = partQty;
                            line["UnitPrice"] = partPrice;
                            line["SubTotal"] = partQty * partPrice;
                            line["BatchID"] = 0L;
                            line["LotLabel"] = (hasSpecificLotsInCart || preview.Rows.Count > 1) ? "FIFO" : "";
                            dt.Rows.Add(line);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                errorMessage = Server.HtmlEncode(ex.Message);
                return false;
            }

            ViewState["CartDataTable"] = dt;
            BindCartGrid();

            // Reset quantity to 1
            txtQuantity.Text = "1";
            return true;
        }

        protected void gvCart_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            DataTable dt = ViewState["CartDataTable"] as DataTable;
            if (dt == null) return;
            EnsureCartColumns(dt);

            int index = -1;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out index) || index < 0 || index >= dt.Rows.Count)
                return;

            if (e.CommandName == "RemoveItem")
            {
                dt.Rows.RemoveAt(index);
                ViewState["CartDataTable"] = dt;
                BindCartGrid();
            }
            else if (e.CommandName == "IncQty" || e.CommandName == "DecQty")
            {
                DataRow targetRow = dt.Rows[index];
                int itemId = Convert.ToInt32(targetRow["ItemID"]);
                long batchId = targetRow["BatchID"] == DBNull.Value ? 0L : Convert.ToInt64(targetRow["BatchID"]);

                if (e.CommandName == "IncQty")
                {
                    string err;
                    if (!AddItemToCart(itemId, 1, batchId > 0 ? (long?)batchId : null, out err) && !string.IsNullOrEmpty(err))
                    {
                        ShowAlert(err, "warning");
                    }
                    return;
                }

                if (batchId > 0)
                {
                    decimal nextQty = Convert.ToDecimal(targetRow["Quantity"]) - 1;
                    if (nextQty <= 0)
                    {
                        dt.Rows.RemoveAt(index);
                    }
                    else
                    {
                        targetRow["Quantity"] = nextQty;
                        targetRow["SubTotal"] = nextQty * Convert.ToDecimal(targetRow["UnitPrice"]);
                    }
                    ViewState["CartDataTable"] = dt;
                    BindCartGrid();
                    return;
                }

                decimal currentTotal = 0;
                string itemName = Convert.ToString(targetRow["ItemName"]);
                string servingUnit = Convert.ToString(targetRow["ServingUnit"]);
                foreach (DataRow r in dt.Rows)
                {
                    if (Convert.ToInt32(r["ItemID"]) == itemId &&
                        (r["BatchID"] == DBNull.Value || Convert.ToInt64(r["BatchID"]) <= 0))
                    {
                        currentTotal += Convert.ToDecimal(r["Quantity"]);
                    }
                }
                decimal nextTotal = currentTotal - 1;
                var reservedByBatch = GetReservedBatchesForItem(dt, itemId);
                for (int i = dt.Rows.Count - 1; i >= 0; i--)
                {
                    if (Convert.ToInt32(dt.Rows[i]["ItemID"]) == itemId &&
                        (dt.Rows[i]["BatchID"] == DBNull.Value || Convert.ToInt64(dt.Rows[i]["BatchID"]) <= 0))
                    {
                        dt.Rows.RemoveAt(i);
                    }
                }

                if (nextTotal > 0)
                {
                    try
                    {
                        using (var conn = BarDatabaseHelper.GetBarConnection())
                        {
                            conn.Open();
                            int locationId = BarDatabaseHelper.GetOrCreateLocationId(conn, BarDatabaseHelper.GetCurrentOperatorStation());
                            DataTable preview = BarInventoryService.PreviewSale(conn, locationId, itemId, nextTotal, reservedByBatch);
                            bool hasSpecificLotsInCart = reservedByBatch.Count > 0;
                            foreach (DataRow part in preview.Rows)
                            {
                                decimal partQty = Convert.ToDecimal(part["Quantity"]);
                                decimal partPrice = Convert.ToDecimal(part["UnitPrice"]);
                                DataRow line = dt.NewRow();
                                line["ItemID"] = itemId;
                                line["ItemCode"] = "";
                                line["ItemName"] = itemName;
                                line["ServingUnit"] = servingUnit;
                                line["Quantity"] = partQty;
                                line["UnitPrice"] = partPrice;
                                line["SubTotal"] = partQty * partPrice;
                                line["BatchID"] = 0L;
                                line["LotLabel"] = (hasSpecificLotsInCart || preview.Rows.Count > 1) ? "FIFO" : "";
                                dt.Rows.Add(line);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        ShowAlert(Server.HtmlEncode(ex.Message), "warning");
                        return;
                    }
                }
                ViewState["CartDataTable"] = dt;
                BindCartGrid();
            }
        }

        protected void btnClearCart_Click(object sender, EventArgs e)
        {
            ClearCart();
        }

        private void ClearCart()
        {
            DataTable dt = ViewState["CartDataTable"] as DataTable;
            if (dt != null)
            {
                dt.Rows.Clear();
                ViewState["CartDataTable"] = dt;
            }
            BindCartGrid();
        }

        protected void btnProcessSale_Click(object sender, EventArgs e)
        {
            if (!PermissionManager.CanPerformActionsForCurrentUser(
                $"Bar_POS_Sales.aspx?bar={BarDatabaseHelper.GetActiveBarSystem()}"))
            {
                ShowAlert("Allow Actions permission is required to process a sale.", "danger");
                return;
            }
            DataTable dt = ViewState["CartDataTable"] as DataTable;
            if (dt == null || dt.Rows.Count == 0)
            {
                ShowAlert("The order cart is empty. Please add items before checking out.", "warning");
                return;
            }

            string customerType = rblCustomerType.SelectedValue;
            if (customerType == "MonthlyAccount" && string.Equals(lblCustTypeBadge.Text.Trim(), "VISITOR", StringComparison.OrdinalIgnoreCase))
            {
                customerType = "Visitor";
            }

            List<SharedBillMemberInfo> sharedMembers = null;
            string custNIC = null;
            string custOffNo = null;
            string custName = null;

            if (customerType == "SharedBill")
            {
                DataTable dtMembers = GetSharedMembersTable();
                if (dtMembers.Rows.Count < 2)
                {
                    ShowAlert("Shared Bill requires at least <strong>2 personnel</strong>. Please add another member or use Monthly Account for a single member.", "warning");
                    FocusControlByClientId(txtCustomerSearch, true);
                    return;
                }

                sharedMembers = new List<SharedBillMemberInfo>();
                foreach (DataRow mRow in dtMembers.Rows)
                {
                    sharedMembers.Add(new SharedBillMemberInfo
                    {
                        CustomerNIC = Convert.ToString(mRow["CustomerNIC"]).Trim(),
                        CustomerOfficialNo = Convert.ToString(mRow["CustomerOfficialNo"]).Trim(),
                        CustomerName = Convert.ToString(mRow["CustomerName"]).Trim()
                    });
                }
            }
            else if (customerType == "MonthlyAccount")
            {
                custNIC = lblCustNIC.Text.Trim();
                custOffNo = lblCustOfficialNo.Text.Trim();
                custName = lblCustName.Text.Trim();

                if (string.IsNullOrEmpty(custNIC))
                {
                    ShowAlert("Monthly Account sale requires customer identification. Please search and select an authorized member.", "danger");
                    return;
                }
            }
            else if (customerType == "Visitor")
            {
                custName = lblCustName.Text.Trim();
                custOffNo = lblCustOfficialNo.Text.Trim();
                custNIC = lblCustNIC.Text.Trim();

                if (string.IsNullOrEmpty(custName))
                {
                    ShowAlert("Visitor customer identification missing. Please register or select the visitor before checking out.", "danger");
                    return;
                }
                if (string.IsNullOrEmpty(custOffNo)) custOffNo = "VISITOR";
            }
            else // DirectCash (supports both searched existing Member/Visitor and Walk-In guest)
            {
                if (pnlCustomerDetails.Visible && !string.IsNullOrWhiteSpace(lblCustName.Text))
                {
                    custNIC = string.IsNullOrWhiteSpace(lblCustNIC.Text) ? null : lblCustNIC.Text.Trim();
                    custOffNo = string.IsNullOrWhiteSpace(lblCustOfficialNo.Text) ? "CASH-SALE" : lblCustOfficialNo.Text.Trim();
                    custName = lblCustName.Text.Trim();
                }
                else if (!string.IsNullOrWhiteSpace(txtCustomerSearch.Text))
                {
                    ShowAlert($"Please press Enter or click Search to select customer '<strong>{Server.HtmlEncode(txtCustomerSearch.Text.Trim())}</strong>', or clear the search box for a Walk-In Cash sale.", "warning");
                    FocusControlByClientId(txtCustomerSearch, true);
                    return;
                }
                else
                {
                    custName = txtCashCustomerName.Text.Trim();
                    if (string.IsNullOrEmpty(custName))
                    {
                        custName = "CASH GUEST / WALK-IN";
                    }
                    custOffNo = !string.IsNullOrWhiteSpace(txtCashOfficialNo.Text)
                        ? txtCashOfficialNo.Text.Trim()
                        : "CASH-SALE";
                    custNIC = !string.IsNullOrWhiteSpace(txtCashNIC.Text)
                        ? txtCashNIC.Text.Trim()
                        : null;
                }
            }

            decimal grandTotal = 0;
            foreach (DataRow r in dt.Rows)
            {
                grandTotal += Convert.ToDecimal(r["SubTotal"]);
            }

            decimal cashReceived = grandTotal;
            decimal changeReturned = 0;

            if (customerType == "DirectCash" || customerType == "Visitor")
            {
                decimal cr = 0;
                if (decimal.TryParse(txtCashReceived.Text.Trim(), out cr))
                {
                    if (cr < grandTotal)
                    {
                        ShowAlert($"Cash received (Rs. {cr:N2}) is less than total amount (Rs. {grandTotal:N2}).", "warning");
                        return;
                    }
                    cashReceived = cr;
                    changeReturned = cr - grandTotal;
                }
                else
                {
                    cashReceived = grandTotal;
                    changeReturned = 0;
                }
            }

            string operatorNic = Session["NIC_Number"] as string;
            string station = BarDatabaseHelper.GetCurrentOperatorStation() ?? "SLCG ROHANA";

            // Validate and parse selected Bill Date
            DateTime selectedBillDate;
            if (!DateTime.TryParse(txtBillDate.Text.Trim(), out selectedBillDate))
            {
                ShowAlert("Please enter or select a valid Bill Date.", "warning");
                return;
            }

            if (selectedBillDate.Date > DateTime.Today)
            {
                ShowAlert("Future transaction dates are not permitted. Please select today or a valid past date.", "danger");
                return;
            }

            if (selectedBillDate.Date < DateTime.Today.AddDays(-365))
            {
                ShowAlert("Selected Bill Date cannot be more than 1 year in the past.", "warning");
                return;
            }

            // Combine selected date with current time
            DateTime billDateTime = (selectedBillDate.Date == DateTime.Today)
                ? DateTime.Now
                : selectedBillDate.Date.Add(DateTime.Now.TimeOfDay);

            // Generate unique receipt number: POS-YYYYMMDDHHmmss-RAND
            string receiptNo = $"POS-{DateTime.Now:yyyyMMdd}-{DateTime.Now:HHmmss}";

            try
            {
                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();
                    int locationId = BarDatabaseHelper.GetOrCreateLocationId(conn, station);

                    using (SqlTransaction tran = conn.BeginTransaction(IsolationLevel.Serializable))
                    {
                        try
                        {
                            if (customerType == "SharedBill")
                            {
                                decimal sharedGrandTotal;
                                long firstSaleId = BarInventoryService.AllocateSharedBillSale(
                                    conn, tran, locationId, billDateTime, receiptNo, operatorNic, dt, sharedMembers, out sharedGrandTotal);
                                tran.Commit();

                                ResetPosWorkspace(clearAlert: true);
                                LoadTodaySales();
                                LoadPosBillModal(firstSaleId, isReprint: false);
                                return;
                            }

                            // 1. Insert into Bar_Sales_Headers (SaleDate = selected bill date, CreatedDate = current timestamp)
                            long saleId = 0;
                            string headerSql = @"
                                INSERT INTO dbo.Bar_Sales_Headers 
                                (ReceiptNo, SaleDate, LocationID, CustomerType, CustomerNIC, CustomerOfficialNo, CustomerName, TotalAmount, CashReceived, BalanceReturned, OperatorLoginID, IsReprinted, ReprintCount, IsCancelled, CreatedDate)
                                VALUES
                                (@ReceiptNo, @SaleDate, @LocationID, @CustomerType, @CustomerNIC, @CustomerOfficialNo, @CustomerName, @TotalAmount, @CashReceived, @BalanceReturned, @OperatorLoginID, 0, 0, 0, GETDATE());
                                SELECT SCOPE_IDENTITY();";

                            using (SqlCommand cmd = new SqlCommand(headerSql, conn, tran))
                            {
                                cmd.Parameters.AddWithValue("@ReceiptNo", receiptNo);
                                cmd.Parameters.AddWithValue("@SaleDate", billDateTime);
                                cmd.Parameters.AddWithValue("@LocationID", locationId);
                                cmd.Parameters.AddWithValue("@CustomerType", customerType);
                                cmd.Parameters.AddWithValue("@CustomerNIC", (object)custNIC ?? DBNull.Value);
                                cmd.Parameters.AddWithValue("@CustomerOfficialNo", (object)custOffNo ?? DBNull.Value);
                                cmd.Parameters.AddWithValue("@CustomerName", custName);
                                cmd.Parameters.AddWithValue("@TotalAmount", grandTotal);
                                cmd.Parameters.AddWithValue("@CashReceived", cashReceived);
                                cmd.Parameters.AddWithValue("@BalanceReturned", changeReturned);
                                cmd.Parameters.AddWithValue("@OperatorLoginID", operatorNic);

                                object res = cmd.ExecuteScalar();
                                saleId = Convert.ToInt64(res);
                            }

                            // Allocate explicitly selected lot rows first so FIFO rows consume only remaining non-reserved stock.
                            EnsureCartColumns(dt);
                            grandTotal = 0;
                            foreach (DataRow r in dt.Rows)
                            {
                                long batchId = r["BatchID"] == DBNull.Value ? 0L : Convert.ToInt64(r["BatchID"]);
                                if (batchId > 0)
                                {
                                    grandTotal += BarInventoryService.AllocateSale(conn, tran, saleId, locationId,
                                        Convert.ToInt32(r["ItemID"]), Convert.ToString(r["ServingUnit"]),
                                        Convert.ToDecimal(r["Quantity"]), billDateTime, receiptNo, operatorNic, batchId);
                                }
                            }
                            foreach (DataRow r in dt.Rows)
                            {
                                long batchId = r["BatchID"] == DBNull.Value ? 0L : Convert.ToInt64(r["BatchID"]);
                                if (batchId <= 0)
                                {
                                    grandTotal += BarInventoryService.AllocateSale(conn, tran, saleId, locationId,
                                        Convert.ToInt32(r["ItemID"]), Convert.ToString(r["ServingUnit"]),
                                        Convert.ToDecimal(r["Quantity"]), billDateTime, receiptNo, operatorNic, null);
                                }
                            }
                            if (customerType == "DirectCash" || customerType == "Visitor")
                            {
                                decimal tendered;
                                if (!decimal.TryParse(txtCashReceived.Text.Trim(), out tendered))
                                    tendered = grandTotal;
                                if (tendered < grandTotal)
                                    throw new InvalidOperationException("Cash received is less than the FIFO-priced total (Rs. " + grandTotal.ToString("N2") + ").");
                                cashReceived = tendered;
                                changeReturned = tendered - grandTotal;
                            }
                            else
                            {
                                cashReceived = grandTotal;
                                changeReturned = 0;
                            }
                            using (SqlCommand cmd = new SqlCommand(@"
                                UPDATE dbo.Bar_Sales_Headers
                               SET TotalAmount=@total,CashReceived=@cash,BalanceReturned=@change
                               WHERE SaleID=@sale", conn, tran))
                            {
                                cmd.Parameters.AddWithValue("@total", grandTotal);
                                cmd.Parameters.AddWithValue("@cash", cashReceived);
                                cmd.Parameters.AddWithValue("@change", changeReturned);
                                cmd.Parameters.AddWithValue("@sale", saleId);
                                cmd.ExecuteNonQuery();
                            }
                            // 3. If Direct Cash or Visitor Sale, log in Bar_Cash_Transactions using the selected transaction date
                            if (customerType == "DirectCash" || customerType == "Visitor")
                            {
                                string cashSql = @"
                                    DECLARE @lastBal DECIMAL(18,2) = 0;
                                    SELECT TOP 1 @lastBal = Balance FROM dbo.Bar_Cash_Transactions WHERE LocationID = @LocationID ORDER BY CashTransID DESC;
                                    
                                    INSERT INTO dbo.Bar_Cash_Transactions 
                                    (LocationID, TransactionDate, TransType, CashIn, CashOut, Balance, ReferenceNo, Description, OperatorLoginID)
                                    VALUES
                                    (@LocationID, @TransactionDate, 'CASH_SALE', @Amount, 0.00, (@lastBal + @Amount), @ReferenceNo, @Desc, @OperatorLoginID);";

                                using (SqlCommand cmd = new SqlCommand(cashSql, conn, tran))
                                {
                                    cmd.Parameters.AddWithValue("@LocationID", locationId);
                                    cmd.Parameters.AddWithValue("@TransactionDate", billDateTime);
                                    cmd.Parameters.AddWithValue("@Amount", grandTotal);
                                    cmd.Parameters.AddWithValue("@ReferenceNo", receiptNo);
                                    string desc = (customerType == "Visitor")
                                        ? $"POS Visitor Sale: {receiptNo} ({custName}) - Bill Date: {selectedBillDate:yyyy-MM-dd}"
                                        : $"POS Cash Sale: {receiptNo} - Bill Date: {selectedBillDate:yyyy-MM-dd}";
                                    cmd.Parameters.AddWithValue("@Desc", desc);
                                    cmd.Parameters.AddWithValue("@OperatorLoginID", operatorNic);
                                    cmd.ExecuteNonQuery();
                                }
                            }

                            // Commit Transaction
                            tran.Commit();

                            // Reset workspace back to original clean state (updated stock, empty search & cart, reset customer) and show bill preview
                            ResetPosWorkspace(clearAlert: true);
                            LoadTodaySales();
                            LoadPosBillModal(saleId, isReprint: false);
                        }
                        catch (Exception exInner)
                        {
                            tran.Rollback();
                            ShowAlert("Failed to process transaction: " + exInner.Message, "danger");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Database error during transaction: " + ex.Message, "danger");
            }
        }

        #endregion

        #region Today's Sales & Direct Reprint

        protected void btnRefreshTodaySales_Click(object sender, EventArgs e)
        {
            LoadTodaySales();
        }

        private void LoadTodaySales()
        {
            try
            {
                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();
                    int locId = BarDatabaseHelper.GetOrCreateLocationId(conn, BarDatabaseHelper.GetCurrentOperatorStation());

                    string sql = @"
                        SELECT TOP 25 
                            SaleID, 
                            ReceiptNo, 
                            SaleDate, 
                            CustomerType, 
                            CustomerOfficialNo, 
                            CustomerName, 
                            TotalAmount, 
                            OperatorLoginID,
                            IsReprinted,
                            IsCancelled
                        FROM dbo.Bar_Sales_Headers 
                        WHERE LocationID = @locId AND (CAST(CreatedDate AS DATE) = CAST(GETDATE() AS DATE) OR CAST(SaleDate AS DATE) = CAST(GETDATE() AS DATE))
                        ORDER BY SaleID DESC";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@locId", locId);
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        gvTodaySales.DataSource = dt;
                        gvTodaySales.DataBind();
                    }
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Error loading today's sales: " + ex.Message, "danger");
            }
        }

        protected void gvTodaySales_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            long saleId = 0;
            if (!long.TryParse(Convert.ToString(e.CommandArgument), out saleId) || saleId <= 0) return;

            if (e.CommandName == "VoidSale" || e.CommandName == "CancelSale")
            {
                OpenVoidConfirmModal(saleId, "Today");
                return;
            }
            if (e.CommandName == "ViewBill")
            {
                pnlTodaySalesModal.Visible = false;
                LoadPosBillModal(saleId, isReprint: true);
                return;
            }
            if (e.CommandName == "ReprintSale")
            {
                ExecuteSaleReprint(saleId, () => LoadTodaySales(), ShowTodaySalesModalAlert);
            }
        }

        protected void gvPreviousSales_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            long saleId = 0;
            if (!long.TryParse(Convert.ToString(e.CommandArgument), out saleId) || saleId <= 0) return;

            if (e.CommandName == "VoidSale" || e.CommandName == "CancelSale")
            {
                OpenVoidConfirmModal(saleId, "Previous");
                return;
            }
            if (e.CommandName == "ViewBill")
            {
                pnlPreviousSalesModal.Visible = false;
                LoadPosBillModal(saleId, isReprint: true);
                return;
            }
            if (e.CommandName == "ReprintSale")
            {
                ExecuteSaleReprint(saleId, () =>
                {
                    LoadPreviousSales();
                    LoadTodaySales();
                }, ShowPrevSalesModalAlert);
            }
        }

        private void ShowTodaySalesModalAlert(string htmlMessage, string alertType)
        {
            lblTodaySalesModalAlert.Text = $"<div class='alert alert-{alertType} alert-dismissible fade show py-2 mb-2 small' role='alert'>{htmlMessage}<button type='button' class='close py-2' data-dismiss='alert' aria-label='Close'><span aria-hidden='true'>&times;</span></button></div>";
        }

        private void ShowVoidModalAlert(string htmlMessage, string alertType)
        {
            lblVoidModalAlert.Text = $"<div class='alert alert-{alertType} alert-dismissible fade show py-2 mb-2 small' role='alert'>{htmlMessage}<button type='button' class='close py-2' data-dismiss='alert' aria-label='Close'><span aria-hidden='true'>&times;</span></button></div>";
        }

        private void OpenVoidConfirmModal(long saleId, string sourceModal)
        {
            Action<string, string> sourceNotify = string.Equals(sourceModal, "Previous", StringComparison.OrdinalIgnoreCase)
                ? (Action<string, string>)ShowPrevSalesModalAlert
                : ShowTodaySalesModalAlert;

            if (!PermissionManager.CanPerformActionsForCurrentUser(
                $"Bar_POS_Sales.aspx?bar={BarDatabaseHelper.GetActiveBarSystem()}"))
            {
                sourceNotify("Allow Actions permission is required to void a transaction.", "danger");
                return;
            }

            try
            {
                using (var conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();
                    int locationId = BarDatabaseHelper.GetOrCreateLocationId(conn, BarDatabaseHelper.GetCurrentOperatorStation());
                    using (var cmd = new SqlCommand(@"
                        SELECT TOP 1 ReceiptNo, SaleDate, ISNULL(CustomerOfficialNo, '') AS CustomerOfficialNo,
                               ISNULL(CustomerName, '') AS CustomerName, TotalAmount, IsCancelled
                        FROM dbo.Bar_Sales_Headers
                        WHERE SaleID = @saleId AND LocationID = @locId", conn))
                    {
                        cmd.Parameters.AddWithValue("@saleId", saleId);
                        cmd.Parameters.AddWithValue("@locId", locationId);
                        using (var rdr = cmd.ExecuteReader())
                        {
                            if (!rdr.Read())
                            {
                                sourceNotify("Transaction could not be found at this station.", "warning");
                                return;
                            }
                            if (Convert.ToBoolean(rdr["IsCancelled"]))
                            {
                                sourceNotify("This transaction has already been voided.", "warning");
                                return;
                            }

                            hfVoidSaleId.Value = saleId.ToString();
                            hfVoidSourceModal.Value = sourceModal;
                            lblVoidReceiptNo.Text = Convert.ToString(rdr["ReceiptNo"]);
                            lblVoidBillDate.Text = Convert.ToDateTime(rdr["SaleDate"]).ToString("yyyy-MM-dd HH:mm");
                            string offNo = Convert.ToString(rdr["CustomerOfficialNo"]).Trim();
                            string custName = Convert.ToString(rdr["CustomerName"]).Trim();
                            lblVoidCustomer.Text = string.IsNullOrEmpty(offNo) ? custName : $"{custName} ({offNo})";
                            lblVoidAmount.Text = Convert.ToDecimal(rdr["TotalAmount"]).ToString("N2");
                        }
                    }

                    // If this sale is part of a Shared Bill, show all linked shares notice
                    using (var cmdSh = new SqlCommand(@"
                        IF OBJECT_ID('dbo.Bar_Shared_Bill_Links', 'U') IS NOT NULL
                        BEGIN
                            SELECT l1.SharedGroupCode, l1.TotalMembers, l1.GrandTotal
                            FROM dbo.Bar_Shared_Bill_Links l1
                            WHERE l1.SaleID = @saleId;
                        END;", conn))
                    {
                        cmdSh.Parameters.AddWithValue("@saleId", saleId);
                        using (var sr = cmdSh.ExecuteReader())
                        {
                            if (sr.Read())
                            {
                                string grp = Convert.ToString(sr["SharedGroupCode"]);
                                int cnt = Convert.ToInt32(sr["TotalMembers"]);
                                decimal gt = Convert.ToDecimal(sr["GrandTotal"]);
                                lblVoidCustomer.Text += $" — [Shared Bill {grp}: voids all {cnt} shares]";
                                lblVoidAmount.Text = gt.ToString("N2");
                            }
                        }
                    }
                }

                string loginId = (Session["Login_ID"] as string ?? "").Trim();
                string nic = (Session["NIC_Number"] as string ?? "").Trim();
                lblVoidUserLogin.Text = !string.IsNullOrEmpty(loginId) ? loginId : nic;

                txtVoidReason.Text = "";
                txtVoidPassword.Text = "";
                lblVoidModalAlert.Text = "";
                pnlVoidConfirmModal.Visible = true;
                FocusControlByClientId(txtVoidReason, false);
            }
            catch (Exception ex)
            {
                sourceNotify("Error loading transaction for void: " + Server.HtmlEncode(ex.Message), "danger");
            }
        }

        protected void btnCloseVoidModal_Click(object sender, EventArgs e)
        {
            pnlVoidConfirmModal.Visible = false;
            txtVoidReason.Text = "";
            txtVoidPassword.Text = "";
            lblVoidModalAlert.Text = "";
        }

        protected void btnConfirmVoidSale_Click(object sender, EventArgs e)
        {
            if (!PermissionManager.CanPerformActionsForCurrentUser(
                $"Bar_POS_Sales.aspx?bar={BarDatabaseHelper.GetActiveBarSystem()}"))
            {
                ShowVoidModalAlert("Allow Actions permission is required to void a transaction.", "danger");
                return;
            }

            long saleId = 0;
            if (!long.TryParse(hfVoidSaleId.Value, out saleId) || saleId <= 0)
            {
                pnlVoidConfirmModal.Visible = false;
                return;
            }

            string reason = (txtVoidReason.Text ?? "").Trim();
            if (string.IsNullOrWhiteSpace(reason))
            {
                ShowVoidModalAlert("Please enter a void reason.", "warning");
                FocusControlByClientId(txtVoidReason, false);
                return;
            }

            string enteredPassword = txtVoidPassword.Text ?? "";
            if (string.IsNullOrWhiteSpace(enteredPassword))
            {
                ShowVoidModalAlert("Please enter your account password to verify and void this transaction.", "warning");
                FocusControlByClientId(txtVoidPassword, false);
                return;
            }

            string pwdError;
            if (!VerifyLoggedUserPassword(enteredPassword, out pwdError))
            {
                txtVoidPassword.Text = "";
                ShowVoidModalAlert(pwdError, "danger");
                FocusControlByClientId(txtVoidPassword, false);
                return;
            }

            try
            {
                string receiptNo = lblVoidReceiptNo.Text;
                using (var conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();
                    int locationId = BarDatabaseHelper.GetOrCreateLocationId(conn,
                        BarDatabaseHelper.GetCurrentOperatorStation());
                    using (var tx = conn.BeginTransaction(IsolationLevel.Serializable))
                    {
                        try
                        {
                            BarInventoryService.ReverseSale(conn, tx, saleId,
                                locationId, Session["NIC_Number"] as string, reason);
                            tx.Commit();
                        }
                        catch { tx.Rollback(); throw; }
                    }
                }

                bool fromPrevious = string.Equals(hfVoidSourceModal.Value, "Previous", StringComparison.OrdinalIgnoreCase);
                pnlVoidConfirmModal.Visible = false;
                txtVoidReason.Text = "";
                txtVoidPassword.Text = "";
                lblVoidModalAlert.Text = "";

                LoadTodaySales();
                if (pnlPreviousSalesModal.Visible || fromPrevious)
                {
                    LoadPreviousSales();
                    ShowPrevSalesModalAlert($"Transaction <strong>{Server.HtmlEncode(receiptNo)}</strong> voided and original FIFO batches restored.", "success");
                }
                else
                {
                    ShowTodaySalesModalAlert($"Transaction <strong>{Server.HtmlEncode(receiptNo)}</strong> voided and original FIFO batches restored.", "success");
                }
            }
            catch (Exception ex)
            {
                ShowVoidModalAlert("Void transaction failed: " + Server.HtmlEncode(ex.Message), "danger");
            }
        }

        private bool VerifyLoggedUserPassword(string enteredPassword, out string errorMessage)
        {
            return PermissionManager.VerifyActiveUserPassword(
                Session["NIC_Number"] as string,
                Session["Login_ID"] as string,
                enteredPassword,
                out errorMessage);
        }

        private void ExecuteSaleReprint(long saleId, Action reloadAfter, Action<string, string> notify)
        {
            string printer = ddlPosPrinters.SelectedValue;
            string paperWidth = ddlThermalPaperSize.SelectedValue;
            string printMsg = "";
            string rNo = "";
            bool printed = BarThermalPrinter.PrintReceiptDirect(saleId, printer, paperWidth, isReprint: true, out printMsg, out rNo);
            reloadAfter?.Invoke();

            if (printed)
            {
                notify($"<i class='fas fa-print mr-1'></i> <strong>Duplicate Receipt Printed:</strong> Receipt <strong>{Server.HtmlEncode(rNo)}</strong> was sent directly to <strong>{Server.HtmlEncode(printer)}</strong>.", "info");
            }
            else
            {
                notify($"<i class='fas fa-exclamation-triangle mr-1'></i> <strong>Reprint Alert (Receipt: {Server.HtmlEncode(rNo)}):</strong> {Server.HtmlEncode(printMsg)}", "warning");
            }
        }

        protected void gvTodaySales_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType != DataControlRowType.DataRow) return;
            bool cancelled = Convert.ToBoolean(DataBinder.Eval(e.Row.DataItem, "IsCancelled"));
            var cancel = (e.Row.FindControl("btnCancelSale") ?? e.Row.FindControl("btnPrevCancelSale")) as LinkButton;
            var reprint = (e.Row.FindControl("btnReprintSale") ?? e.Row.FindControl("btnPrevReprintSale")) as LinkButton;
            if (cancel != null) cancel.Visible = !cancelled && PermissionManager.CanPerformActionsForCurrentUser(
                $"Bar_POS_Sales.aspx?bar={BarDatabaseHelper.GetActiveBarSystem()}");
            if (reprint != null) reprint.Visible = !cancelled;
        }

        protected void btnPrintBillThermal_Click(object sender, EventArgs e)
        {
            long saleId = 0;
            if (!long.TryParse(hfActiveBillSaleId.Value, out saleId) || saleId <= 0)
            {
                ShowAlert("No active bill selected to print.", "warning");
                pnlPosBillModal.Visible = false;
                return;
            }

            bool isReprint = hfActiveBillIsReprint.Value == "1";
            string printer = ddlPosPrinters.SelectedValue;
            string paperWidth = ddlThermalPaperSize.SelectedValue;
            string printMsg = "";
            string rNo = "";

            bool printed = BarThermalPrinter.PrintReceiptDirect(saleId, printer, paperWidth, isReprint: isReprint, out printMsg, out rNo);
            LoadTodaySales();

            if (printed)
            {
                pnlPosBillModal.Visible = false;
                if (!isReprint)
                {
                    ResetPosWorkspace(clearAlert: true);
                    FocusInitialCustomerInput();
                }
                else
                {
                    ShowAlert($"<i class='fas fa-print mr-1'></i> <strong>Duplicate Receipt Printed:</strong> Bill <strong>{Server.HtmlEncode(rNo)}</strong> sent directly to <strong>{Server.HtmlEncode(printer)}</strong>.", "info");
                }
            }
            else
            {
                lblBillModalNotice.Visible = true;
                lblBillModalNotice.Text = $"<div class='alert alert-warning py-2 px-3 mb-0 small'><i class='fas fa-exclamation-triangle mr-1'></i> Thermal printer notice: {Server.HtmlEncode(printMsg)}. You can use <strong>Browser / PDF Print</strong> or check printer settings.</div>";
            }
        }

        protected void btnCloseBillModal_Click(object sender, EventArgs e)
        {
            pnlPosBillModal.Visible = false;
            if (hfActiveBillIsReprint.Value != "1")
            {
                ResetPosWorkspace(clearAlert: true);
                FocusInitialCustomerInput();
            }
        }

        private void ResetPosWorkspace(bool clearAlert)
        {
            pnlSelectLotModal.Visible = false;
            pnlPreviousSalesModal.Visible = false;
            pnlVoidConfirmModal.Visible = false;
            txtVoidReason.Text = "";
            txtVoidPassword.Text = "";
            lblLotModalNotice.Text = "";
            ClearCart();
            ClearSharedMembers();
            pnlSharedBillMembers.Visible = false;
            pnlSharedCheckoutSummary.Visible = false;

            txtPosItemSearch.Text = "";
            if (ddlCategory.Items.FindByValue("0") != null)
            {
                ddlCategory.SelectedValue = "0";
            }
            LoadItemsByCategory();

            txtCashCustomerName.Text = "CASH GUEST / WALK-IN";
            txtCashOfficialNo.Text = "";
            txtCashNIC.Text = "";
            txtCashRemarks.Text = "";
            txtCashReceived.Text = "";
            txtChangeReturned.Text = "0.00";

            rblCustomerType.SelectedValue = "MonthlyAccount";
            txtCustomerSearch.Attributes["placeholder"] = "Customer Name, Official No, or NIC *";
            pnlCustomerSearch.Visible = true;
            pnlCashCustomer.Visible = false;
            pnlCashCalculation.Visible = false;
            lblSecondKpiTitle.Text = "Month Bill";
            ResetCustomerInfo();
            RecalculateSharedShares();

            if (clearAlert)
            {
                lblMessage.Text = "";
            }
        }

        private void LoadPosBillModal(long saleId, bool isReprint)
        {
            try
            {
                using (SqlConnection conn = BarDatabaseHelper.GetBarConnection())
                {
                    conn.Open();
                    int locId = BarDatabaseHelper.GetOrCreateLocationId(conn, BarDatabaseHelper.GetCurrentOperatorStation());

                    string headerSql = @"
                        SELECT TOP 1
                            s.SaleID,
                            s.ReceiptNo,
                            s.SaleDate,
                            s.CustomerType,
                            ISNULL(s.CustomerOfficialNo, '') AS CustomerOfficialNo,
                            ISNULL(s.CustomerName, '') AS CustomerName,
                            s.TotalAmount,
                            s.CashReceived,
                            s.BalanceReturned,
                            ISNULL(s.OperatorLoginID, '') AS OperatorLoginID
                        FROM dbo.Bar_Sales_Headers s
                        WHERE s.SaleID = @saleId AND s.LocationID = @locId AND s.IsCancelled = 0";

                    using (SqlCommand cmd = new SqlCommand(headerSql, conn))
                    {
                        cmd.Parameters.AddWithValue("@saleId", saleId);
                        cmd.Parameters.AddWithValue("@locId", locId);
                        using (SqlDataReader rdr = cmd.ExecuteReader())
                        {
                            if (!rdr.Read())
                            {
                                ShowAlert("Unable to load bill preview for this transaction.", "warning");
                                return;
                            }

                            string activeSystem = BarDatabaseHelper.GetActiveBarSystem();
                            lblBillBarTitle.Text = (activeSystem == BarDatabaseHelper.SystemSeniorSailors)
                                ? "SENIOR SAILORS' WARDROOM BAR"
                                : "OFFICERS' WARDROOM BAR";
                            lblBillStation.Text = BarDatabaseHelper.GetCurrentOperatorStation() ?? "-";
                            lblBillReceiptNo.Text = rdr["ReceiptNo"].ToString();
                            lblBillDateTime.Text = Convert.ToDateTime(rdr["SaleDate"]).ToString("yyyy-MM-dd HH:mm");

                            string paperWidth = ddlThermalPaperSize.SelectedValue;
                            bool is58mm = string.Equals(paperWidth, "58mm", StringComparison.OrdinalIgnoreCase);
                            lblBillPaperBadge.Text = is58mm ? "58mm" : "80mm";
                            posBillPrintArea.Attributes["class"] = is58mm
                                ? "pos-receipt-paper roll-58"
                                : "pos-receipt-paper roll-80";
                            divBillReprintWatermark.Visible = isReprint;

                            string cType = rdr["CustomerType"].ToString();
                            lblBillCustomerType.Text = string.Equals(cType, "DirectCash", StringComparison.OrdinalIgnoreCase)
                                ? "DIRECT CASH"
                                : (string.Equals(cType, "Visitor", StringComparison.OrdinalIgnoreCase) ? "VISITOR" : "MONTHLY ACCOUNT");

                            string cName = rdr["CustomerName"].ToString().Trim();
                            string cOff = rdr["CustomerOfficialNo"].ToString().Trim();
                            lblBillCustomerName.Text = string.IsNullOrEmpty(cName) ? "Walk-in Cash Customer" : cName;
                            divBillOfficialRow.Visible = !string.IsNullOrEmpty(cOff);
                            lblBillCustomerOfficialNo.Text = cOff;
                            lblBillOperator.Text = rdr["OperatorLoginID"].ToString();

                            decimal totalAmt = Convert.ToDecimal(rdr["TotalAmount"]);
                            decimal cashRec = Convert.ToDecimal(rdr["CashReceived"]);
                            decimal changeRet = Convert.ToDecimal(rdr["BalanceReturned"]);
                            lblBillTotal.Text = totalAmt.ToString("N2");

                            bool isCash = string.Equals(cType, "DirectCash", StringComparison.OrdinalIgnoreCase);
                            pnlBillCashRow.Visible = isCash;
                            lblBillCashReceived.Text = cashRec.ToString("N2");
                            lblBillChangeReturned.Text = changeRet.ToString("N2");
                        }
                    }

                    bool isSharedBill = false;
                    string sharedGroupCode = "";
                    decimal sharedGrandTotal = 0m;
                    DataTable dtSharedMembers = new DataTable();

                    using (SqlCommand cmdShared = new SqlCommand(@"
                        IF OBJECT_ID('dbo.Bar_Shared_Bill_Links', 'U') IS NOT NULL
                        BEGIN
                            SELECT l2.MemberOrder,
                                   ISNULL(s.CustomerOfficialNo, '') AS CustomerOfficialNo,
                                   s.CustomerName,
                                   l2.ShareAmount,
                                   l1.SharedGroupCode,
                                   l1.GrandTotal
                            FROM dbo.Bar_Shared_Bill_Links l1
                            INNER JOIN dbo.Bar_Shared_Bill_Links l2 ON l2.SharedGroupCode = l1.SharedGroupCode
                            INNER JOIN dbo.Bar_Sales_Headers s ON s.SaleID = l2.SaleID
                            WHERE l1.SaleID = @saleId
                            ORDER BY l2.MemberOrder;
                        END;", conn))
                    {
                        cmdShared.Parameters.AddWithValue("@saleId", saleId);
                        new SqlDataAdapter(cmdShared).Fill(dtSharedMembers);
                    }

                    if (dtSharedMembers.Rows.Count > 0)
                    {
                        isSharedBill = true;
                        sharedGroupCode = Convert.ToString(dtSharedMembers.Rows[0]["SharedGroupCode"]);
                        sharedGrandTotal = Convert.ToDecimal(dtSharedMembers.Rows[0]["GrandTotal"]);

                        lblBillReceiptNo.Text = sharedGroupCode;
                        lblBillCustomerType.Text = $"SHARED BILL ({dtSharedMembers.Rows.Count} MEMBERS)";
                        lblBillCustomerName.Text = "Equal Share Split (Monthly A/C)";
                        divBillOfficialRow.Visible = false;
                        lblBillTotal.Text = sharedGrandTotal.ToString("N2");
                        pnlBillCashRow.Visible = false;

                        pnlBillSharedSplit.Visible = true;
                        lblBillSharedHeader.Text = $"SHARED EQUAL SPLIT ({dtSharedMembers.Rows.Count} MEMBERS)";
                        gvBillSharedMembers.DataSource = dtSharedMembers;
                        gvBillSharedMembers.DataBind();
                    }
                    else
                    {
                        pnlBillSharedSplit.Visible = false;
                    }

                    string itemsSql = isSharedBill
                        ? @"
                            SELECT
                                i.ItemName,
                                ISNULL(d.ServingUnit, '') AS ServingUnit,
                                SUM(d.Quantity) AS Quantity,
                                d.UnitPrice,
                                SUM(d.SubTotal) AS SubTotal
                            FROM dbo.Bar_Shared_Bill_Links l
                            INNER JOIN dbo.Bar_Sale_Details d ON d.SaleID = l.SaleID
                            INNER JOIN dbo.Bar_Items i ON d.ItemID = i.ItemID
                            WHERE l.SharedGroupCode = @groupCode
                            GROUP BY i.ItemID, i.ItemName, ISNULL(d.ServingUnit, ''), d.UnitPrice
                            ORDER BY i.ItemName"
                        : @"
                            SELECT
                                i.ItemName,
                                ISNULL(d.ServingUnit, '') AS ServingUnit,
                                d.Quantity,
                                d.UnitPrice,
                                d.SubTotal
                            FROM dbo.Bar_Sale_Details d
                            INNER JOIN dbo.Bar_Items i ON d.ItemID = i.ItemID
                            WHERE d.SaleID = @saleId
                            ORDER BY d.SaleDetailID";

                    using (SqlCommand icmd = new SqlCommand(itemsSql, conn))
                    {
                        if (isSharedBill)
                            icmd.Parameters.AddWithValue("@groupCode", sharedGroupCode);
                        else
                            icmd.Parameters.AddWithValue("@saleId", saleId);
                        SqlDataAdapter da = new SqlDataAdapter(icmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        gvBillItems.DataSource = dt;
                        gvBillItems.DataBind();
                    }
                }

                hfActiveBillSaleId.Value = saleId.ToString();
                hfActiveBillIsReprint.Value = isReprint ? "1" : "0";
                lblBillModalNotice.Visible = false;
                lblBillModalNotice.Text = "";
                pnlPosBillModal.Visible = true;
                FocusControlByClientId(btnPrintBillThermal, false);
            }
            catch (Exception ex)
            {
                ShowAlert("Error loading bill details: " + Server.HtmlEncode(ex.Message), "danger");
            }
        }

        public string GetCustomerTypeBadge(string cType)
        {
            if (string.Equals(cType, "Visitor", StringComparison.OrdinalIgnoreCase))
            {
                return "<span class='badge badge-warning text-dark'>Visitor</span>";
            }
            else if (string.Equals(cType, "DirectCash", StringComparison.OrdinalIgnoreCase))
            {
                return "<span class='badge badge-success'>Direct Cash</span>";
            }
            else
            {
                return "<span class='badge badge-primary'>Monthly Account</span>";
            }
        }

        #endregion

        private void ShowAlert(string message, string alertType)
        {
            lblMessage.Text = $"<div class='alert alert-{alertType} alert-dismissible fade show' role='alert'>{message}<button type='button' class='close' data-dismiss='alert' aria-label='Close'><span aria-hidden='true'>&times;</span></button></div>";
        }
    }
}

