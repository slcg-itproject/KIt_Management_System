using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CG_Dashboard
{
    public partial class Uniform_Stock_Entry : System.Web.UI.Page
    {
        string connectionString = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
        private string currentUser = "";

        protected void Page_Load(object sender, EventArgs e)
        {
            this.MaintainScrollPositionOnPostBack = true;

            if (Session["UserNIC"] != null)
                currentUser = Session["UserNIC"].ToString();
            else
                currentUser = "SYSTEM";

            if (!IsPostBack)
            {
                lblDateTime.Text = DateTime.Now.ToString("dd MMM yyyy HH:mm");
                LoadUniformSizes();
                InitializeItems();
                LoadRecentStock();
                LoadAuthorizationPersonnel();
            }
            // NOTE: Do NOT restore txtOrderNo / txtBillNo / txtSupplier / txtDate from ViewState here.
            // ASP.NET preserves TextBox.Text across postbacks automatically. Manually restoring them
            // causes stale values to overwrite the user's fresh input on subsequent records.
        }

        #region Database Methods

        private DataTable ExecuteQuery(string query, SqlParameter[] parameters = null)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.CommandType = CommandType.Text;
                    if (parameters != null)
                        cmd.Parameters.AddRange(parameters);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }

        private int ExecuteNonQuery(string query, SqlParameter[] parameters = null)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.CommandType = CommandType.Text;
                    if (parameters != null)
                        cmd.Parameters.AddRange(parameters);

                    conn.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        private object ExecuteScalar(string query, SqlParameter[] parameters = null)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.CommandType = CommandType.Text;
                    if (parameters != null)
                        cmd.Parameters.AddRange(parameters);

                    conn.Open();
                    return cmd.ExecuteScalar();
                }
            }
        }

        #endregion

        #region Load Data

        private void LoadUniformSizes()
        {
            try
            {
                string query = @"SELECT 
                                    us.SizeID, 
                                    us.KitGroup, 
                                    us.KitSize, 
                                    us.Gender,
                                    uk.GroupID
                                 FROM UniformSizes us
                                 INNER JOIN UniformKitGroups uk ON us.KitGroup = uk.GroupName
                                 WHERE us.IsActive = 1 AND uk.IsActive = 1
                                 ORDER BY uk.GroupID, us.Priority";

                DataTable dt = ExecuteQuery(query);

                DataTable displayDt = new DataTable();
                displayDt.Columns.Add("SizeID", typeof(int));
                displayDt.Columns.Add("KitGroup", typeof(string));
                displayDt.Columns.Add("KitSize", typeof(string));
                displayDt.Columns.Add("Gender", typeof(string));
                displayDt.Columns.Add("GroupID", typeof(int));
                displayDt.Columns.Add("DisplayName", typeof(string));
                displayDt.Columns.Add("ItemName", typeof(string));

                foreach (DataRow row in dt.Rows)
                {
                    DataRow newRow = displayDt.NewRow();
                    newRow["SizeID"] = row["SizeID"];
                    newRow["KitGroup"] = row["KitGroup"];
                    newRow["KitSize"] = row["KitSize"];
                    newRow["Gender"] = row["Gender"];
                    newRow["GroupID"] = row["GroupID"];
                    newRow["DisplayName"] = row["KitGroup"].ToString() + " - " + row["KitSize"].ToString() + " (" + row["Gender"].ToString() + ")";
                    newRow["ItemName"] = row["KitGroup"].ToString() + " - " + row["KitSize"].ToString();
                    displayDt.Rows.Add(newRow);
                }

                ViewState["UniformSizes"] = displayDt;
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading uniform sizes: " + ex.Message, "danger");
            }
        }

        private void LoadAuthorizationPersonnel()
        {
            try
            {
                string query = @"SELECT 
                                    AuthID, 
                                    NationalID, 
                                    FullName, 
                                    RankRate 
                                 FROM AuthorizationPersonnel 
                                 WHERE Status = 'Active' 
                                 ORDER BY FullName";

                DataTable dt = ExecuteQuery(query);

                if (dt.Rows.Count > 0)
                {
                    dt.Columns.Add("DisplayName", typeof(string));
                    foreach (DataRow row in dt.Rows)
                    {
                        string rank = row["RankRate"]?.ToString() ?? "";
                        string name = row["FullName"].ToString();
                        row["DisplayName"] = name + (string.IsNullOrEmpty(rank) ? "" : " (" + rank + ")");
                    }

                    rblAuthPersonnel.DataSource = dt;
                    rblAuthPersonnel.DataTextField = "DisplayName";
                    rblAuthPersonnel.DataValueField = "NationalID";
                    rblAuthPersonnel.DataBind();

                    if (rblAuthPersonnel.Items.Count > 0)
                    {
                        rblAuthPersonnel.Items[0].Selected = true;
                    }

                    divNoAuthPersonnel.Visible = false;
                }
                else
                {
                    divNoAuthPersonnel.Visible = true;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error loading authorization personnel: " + ex.Message);
                divNoAuthPersonnel.Visible = true;
            }
        }

        private void LoadRecentStock()
        {
            try
            {
                string query = @"SELECT 
                                    ReferenceNo, 
                                    OrderNo, 
                                    SupplierName, 
                                    EntryDate,
                                    COUNT(*) AS TotalItems,
                                    SUM(Total) AS TotalAmount,
                                    Status
                                 FROM (
                                     SELECT 
                                         sse.ReferenceNo, 
                                         sse.OrderNo, 
                                         sse.SupplierName, 
                                         sse.EntryDate,
                                         ssi.Total, 
                                         sse.Status
                                     FROM Staging_Stock_Entry sse
                                     INNER JOIN Staging_Stock_Items ssi ON sse.StagingID = ssi.StagingID
                                 ) t
                                 GROUP BY ReferenceNo, OrderNo, SupplierName, EntryDate, Status
                                 ORDER BY EntryDate DESC, ReferenceNo DESC";

                DataTable dt = ExecuteQuery(query);
                gvRecentStock.DataSource = dt;
                gvRecentStock.DataBind();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error loading recent stock: " + ex.Message);
                gvRecentStock.DataSource = null;
                gvRecentStock.DataBind();
            }
        }

        #endregion

        #region Item Management

        /// <summary>
        /// Creates the standard in-memory DataTable schema for items.
        /// Includes SizeID (real insertable DB column) and ItemCode (display only).
        /// </summary>
        private DataTable CreateItemsTable()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("SizeID", typeof(int));          // real DB column
            dt.Columns.Add("ItemCode", typeof(string));     // display only (derived)
            dt.Columns.Add("ItemName", typeof(string));
            dt.Columns.Add("ItemDisplayName", typeof(string));
            dt.Columns.Add("GroupID", typeof(string));
            dt.Columns.Add("Quantity", typeof(int));
            dt.Columns.Add("Price", typeof(decimal));
            dt.Columns.Add("Total", typeof(decimal));
            return dt;
        }

        private void InitializeItems()
        {
            DataTable dt = CreateItemsTable();

            DataRow newRow = dt.NewRow();
            newRow["SizeID"] = DBNull.Value;
            newRow["ItemCode"] = "";
            newRow["ItemName"] = "";
            newRow["ItemDisplayName"] = "";
            newRow["GroupID"] = "";
            newRow["Quantity"] = 1;
            newRow["Price"] = 0.00m;
            newRow["Total"] = 0.00m;
            dt.Rows.Add(newRow);

            ViewState["Items"] = dt;
            BindItems();
        }

        private DataTable GetItemDataTable()
        {
            if (ViewState["Items"] != null)
            {
                DataTable dt = (DataTable)ViewState["Items"];

                // Safety: if the schema is missing SizeID (e.g., old ViewState), add it
                if (!dt.Columns.Contains("SizeID"))
                {
                    dt.Columns.Add("SizeID", typeof(int));
                    foreach (DataRow r in dt.Rows)
                        r["SizeID"] = DBNull.Value;
                }
                return dt;
            }
            else
            {
                return CreateItemsTable();
            }
        }

        private void SaveCurrentItemValues()
        {
            DataTable dt = GetItemDataTable();

            foreach (RepeaterItem item in rptItems.Items)
            {
                int index = item.ItemIndex;
                if (dt.Rows.Count > index)
                {
                    DataRow row = dt.Rows[index];

                    DropDownList ddlItemName = (DropDownList)item.FindControl("ddlItemName");
                    TextBox txtItemCode = (TextBox)item.FindControl("txtItemCode");
                    TextBox txtQuantity = (TextBox)item.FindControl("txtQuantity");
                    TextBox txtPrice = (TextBox)item.FindControl("txtPrice");
                    TextBox txtTotal = (TextBox)item.FindControl("txtTotal");

                    if (ddlItemName != null)
                    {
                        string selectedValue = ddlItemName.SelectedValue;
                        if (!string.IsNullOrEmpty(selectedValue) && selectedValue != "-- Select Item --")
                        {
                            int sizeId;
                            if (int.TryParse(selectedValue, out sizeId))
                                row["SizeID"] = sizeId;
                            else
                                row["SizeID"] = DBNull.Value;

                            string displayName = ddlItemName.SelectedItem.Text;
                            row["ItemName"] = displayName;
                            row["ItemDisplayName"] = displayName;
                            row["GroupID"] = selectedValue;
                        }
                        else
                        {
                            row["SizeID"] = DBNull.Value;
                            row["ItemName"] = "";
                            row["ItemDisplayName"] = "";
                            row["GroupID"] = "";
                        }
                    }

                    if (txtItemCode != null)
                        row["ItemCode"] = txtItemCode.Text;

                    if (txtQuantity != null)
                    {
                        int qty = 1;
                        int.TryParse(txtQuantity.Text, out qty);
                        if (qty < 0) qty = 0;
                        row["Quantity"] = qty;
                    }

                    if (txtPrice != null)
                    {
                        decimal price = 0;
                        decimal.TryParse(txtPrice.Text, out price);
                        if (price < 0) price = 0;
                        row["Price"] = price;
                    }

                    // Always compute total on server side
                    decimal computedTotal = 0m;
                    try
                    {
                        int qtyVal = Convert.ToInt32(row["Quantity"]);
                        decimal priceVal = Convert.ToDecimal(row["Price"]);
                        computedTotal = qtyVal * priceVal;
                    }
                    catch { computedTotal = 0m; }
                    row["Total"] = computedTotal;
                }
            }

            ViewState["Items"] = dt;

            // NOTE: Header fields (OrderNo/BillNo/Supplier/Date) are persisted automatically
            // by ASP.NET via the TextBox's own ViewState. Do NOT copy them into our own
            // ViewState keys — that caused stale values to leak across records.
        }

        private void BindItems()
        {
            DataTable dt = GetItemDataTable();

            if (dt.Rows.Count == 0)
            {
                DataRow newRow = dt.NewRow();
                newRow["SizeID"] = DBNull.Value;
                newRow["ItemCode"] = "";
                newRow["ItemName"] = "";
                newRow["ItemDisplayName"] = "";
                newRow["GroupID"] = "";
                newRow["Quantity"] = 1;
                newRow["Price"] = 0.00m;
                newRow["Total"] = 0.00m;
                dt.Rows.Add(newRow);
                ViewState["Items"] = dt;
            }

            rptItems.DataSource = dt;
            rptItems.DataBind();

            foreach (RepeaterItem item in rptItems.Items)
            {
                int index = item.ItemIndex;
                if (dt.Rows.Count > index)
                {
                    DataRow row = dt.Rows[index];

                    DropDownList ddlItemName = (DropDownList)item.FindControl("ddlItemName");
                    TextBox txtItemCode = (TextBox)item.FindControl("txtItemCode");
                    TextBox txtQuantity = (TextBox)item.FindControl("txtQuantity");
                    TextBox txtPrice = (TextBox)item.FindControl("txtPrice");
                    TextBox txtTotal = (TextBox)item.FindControl("txtTotal");

                    if (ddlItemName != null)
                    {
                        DataTable sizes = (DataTable)ViewState["UniformSizes"];
                        if (sizes != null && sizes.Rows.Count > 0)
                        {
                            ddlItemName.DataSource = sizes;
                            ddlItemName.DataTextField = "DisplayName";
                            ddlItemName.DataValueField = "SizeID";
                            ddlItemName.DataBind();
                            ddlItemName.Items.Insert(0, new ListItem("-- Select Item --", ""));
                        }

                        // Prefer SizeID for selection; fall back to GroupID (legacy)
                        string sizeIdStr = "";
                        if (row["SizeID"] != DBNull.Value && row["SizeID"] != null)
                            sizeIdStr = row["SizeID"].ToString();

                        if (!string.IsNullOrEmpty(sizeIdStr))
                        {
                            try { ddlItemName.SelectedValue = sizeIdStr; } catch { }
                        }
                        else if (!string.IsNullOrEmpty(row["GroupID"].ToString()))
                        {
                            try { ddlItemName.SelectedValue = row["GroupID"].ToString(); } catch { }
                        }

                        try
                        {
                            Page.ClientScript.RegisterForEventValidation(ddlItemName.UniqueID);
                        }
                        catch { }
                    }

                    if (txtItemCode != null)
                        txtItemCode.Text = row["ItemCode"].ToString();

                    if (txtQuantity != null)
                    {
                        txtQuantity.Text = row["Quantity"].ToString();
                        txtQuantity.Attributes["class"] = "form-control form-control-custom qty-input";
                        txtQuantity.Attributes["oninput"] = "calculateRowTotal(this);";
                        txtQuantity.Attributes["onchange"] = "calculateRowTotal(this);";
                    }

                    if (txtPrice != null)
                    {
                        txtPrice.Text = row["Price"].ToString();
                        txtPrice.Attributes["class"] = "form-control form-control-custom price-input";
                        txtPrice.Attributes["oninput"] = "calculateRowTotal(this);";
                        txtPrice.Attributes["onchange"] = "calculateRowTotal(this);";
                    }

                    if (txtTotal != null)
                    {
                        txtTotal.Text = row["Total"].ToString();
                        txtTotal.Attributes["class"] = "form-control form-control-custom total-input";
                    }
                }
            }

            ClientScript.RegisterStartupScript(this.GetType(), "calculateTotals",
                "setTimeout(function() { calculateBillTotal(); }, 500);", true);
        }

        protected void rptItems_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "RemoveItem")
            {
                SaveCurrentItemValues();

                int index = Convert.ToInt32(e.CommandArgument);
                DataTable dt = GetItemDataTable();

                if (dt.Rows.Count > 1)
                {
                    dt.Rows.RemoveAt(index);
                    ViewState["Items"] = dt;
                    BindItems();

                    ClientScript.RegisterStartupScript(this.GetType(), "removeCalc",
                        "setTimeout(function() { calculateBillTotal(); }, 500);", true);
                }
                else
                {
                    ClientScript.RegisterStartupScript(this.GetType(), "info",
                        "showInfoMessage('At least one item is required.');", true);
                }
            }
        }

        protected void ddlItemName_SelectedIndexChanged(object sender, EventArgs e)
        {
            SaveCurrentItemValues();

            DropDownList ddl = (DropDownList)sender;
            RepeaterItem item = (RepeaterItem)ddl.NamingContainer;
            int index = item.ItemIndex;

            DataTable dt = GetItemDataTable();
            if (dt.Rows.Count > index)
            {
                DataRow row = dt.Rows[index];

                string selectedValue = ddl.SelectedValue;
                if (!string.IsNullOrEmpty(selectedValue) && selectedValue != "-- Select Item --")
                {
                    DataTable sizes = (DataTable)ViewState["UniformSizes"];
                    DataRow[] found = sizes.Select("SizeID = " + selectedValue);
                    if (found.Length > 0)
                    {
                        int groupID = Convert.ToInt32(found[0]["GroupID"]);
                        string displayName = found[0]["DisplayName"].ToString();
                        string itemName = found[0]["ItemName"].ToString();

                        row["SizeID"] = Convert.ToInt32(selectedValue);   // REAL DB value
                        row["ItemName"] = itemName;
                        row["ItemDisplayName"] = displayName;
                        row["GroupID"] = selectedValue;
                        row["ItemCode"] = groupID.ToString();             // display only
                    }
                }
                else
                {
                    row["SizeID"] = DBNull.Value;
                    row["ItemName"] = "";
                    row["ItemDisplayName"] = "";
                    row["GroupID"] = "";
                    row["ItemCode"] = "";
                }

                ViewState["Items"] = dt;
                BindItems();
            }
        }

        protected void btnAddItem_Click(object sender, EventArgs e)
        {
            SaveCurrentItemValues();

            DataTable dt = GetItemDataTable();
            DataRow newRow = dt.NewRow();
            newRow["SizeID"] = DBNull.Value;
            newRow["ItemCode"] = "";
            newRow["ItemName"] = "";
            newRow["ItemDisplayName"] = "";
            newRow["GroupID"] = "";
            newRow["Quantity"] = 1;
            newRow["Price"] = 0.00m;
            newRow["Total"] = 0.00m;
            dt.Rows.Add(newRow);

            ViewState["Items"] = dt;
            BindItems();
            CalculateAndSetTotalsOnClient();
        }

        private void CalculateAndSetTotalsOnClient()
        {
            DataTable dt = GetItemDataTable();
            decimal totalAmount = 0m;
            int totalItems = 0;
            foreach (DataRow row in dt.Rows)
            {
                decimal t = 0m;
                try { t = Convert.ToDecimal(row["Total"]); } catch { t = 0m; }
                totalAmount += t;
                totalItems++;
            }

            string script = $@"
                document.getElementById('spanTotalItems').innerText = '{totalItems}';
                document.getElementById('spanTotalAmount').innerText = '{totalAmount:F2}';
                document.getElementById('itemCount').innerText = '{totalItems} Items';
            ";

            ClientScript.RegisterStartupScript(this.GetType(), "setTotals", script, true);
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            DataTable dt = GetItemDataTable();
            dt.Rows.Clear();

            DataRow newRow = dt.NewRow();
            newRow["SizeID"] = DBNull.Value;
            newRow["ItemCode"] = "";
            newRow["ItemName"] = "";
            newRow["ItemDisplayName"] = "";
            newRow["GroupID"] = "";
            newRow["Quantity"] = 1;
            newRow["Price"] = 0.00m;
            newRow["Total"] = 0.00m;
            dt.Rows.Add(newRow);

            ViewState["Items"] = dt;
            BindItems();

            // Reset header fields — this is the ONLY place (besides a successful save)
            // where we blank them out.
            txtOrderNo.Text = "";
            txtBillNo.Text = "";
            txtSupplier.Text = "";
            txtDate.Text = DateTime.Now.ToString("yyyy-MM-dd");

            // Clear any stale ViewState references (defensive; harmless if unused)
            ViewState["LoadedReference"] = null;
            ViewState["OrderNo"] = null;
            ViewState["BillNo"] = null;
            ViewState["SupplierName"] = null;
            ViewState["EntryDate"] = null;

            ClientScript.RegisterStartupScript(this.GetType(), "clear",
                "showSuccessMessage('Form cleared.'); setTimeout(function() { calculateBillTotal(); }, 500);", true);
        }

        #endregion

        #region Load Previous Record

        private void LoadPreviousRecord(string referenceNo)
        {
            try
            {
                string checkQuery = "SELECT COUNT(*) FROM Staging_Stock_Entry WHERE ReferenceNo = @Ref";
                int count = Convert.ToInt32(ExecuteScalar(checkQuery, new SqlParameter[] { new SqlParameter("@Ref", referenceNo) }));

                if (count == 0)
                {
                    ShowMessage("Record not found: " + referenceNo, "warning");
                    return;
                }

                string headerQuery = @"SELECT 
                                        ReferenceNo, 
                                        OrderNo, 
                                        BillNumber, 
                                        SupplierName, 
                                        EntryDate, 
                                        SubmittedBy, 
                                        Status
                                       FROM Staging_Stock_Entry 
                                       WHERE ReferenceNo = @Ref";

                DataTable headerDt = ExecuteQuery(headerQuery, new SqlParameter[] { new SqlParameter("@Ref", referenceNo) });

                if (headerDt.Rows.Count > 0)
                {
                    DataRow h = headerDt.Rows[0];

                    txtOrderNo.Text = h["OrderNo"]?.ToString() ?? "";
                    txtBillNo.Text = h["BillNumber"]?.ToString() ?? "";
                    txtSupplier.Text = h["SupplierName"]?.ToString() ?? "";
                    txtDate.Text = h["EntryDate"] != DBNull.Value ? Convert.ToDateTime(h["EntryDate"]).ToString("yyyy-MM-dd") : "";

                    ViewState["LoadedReference"] = referenceNo;

                    string itemsQuery = @"SELECT 
                                            SizeID,
                                            ItemCode, 
                                            ItemName, 
                                            Quantity, 
                                            Price, 
                                            Total
                                          FROM Staging_Stock_Items 
                                          WHERE StagingID = (SELECT StagingID FROM Staging_Stock_Entry WHERE ReferenceNo = @Ref)";

                    DataTable itemsDt = ExecuteQuery(itemsQuery, new SqlParameter[] { new SqlParameter("@Ref", referenceNo) });

                    DataTable dt = CreateItemsTable();

                    if (itemsDt.Rows.Count > 0)
                    {
                        foreach (DataRow r in itemsDt.Rows)
                        {
                            DataRow nr = dt.NewRow();

                            if (r["SizeID"] != DBNull.Value)
                                nr["SizeID"] = Convert.ToInt32(r["SizeID"]);
                            else
                                nr["SizeID"] = DBNull.Value;

                            nr["ItemCode"] = r["ItemCode"]?.ToString() ?? "";
                            nr["ItemName"] = r["ItemName"]?.ToString() ?? "";
                            nr["ItemDisplayName"] = r["ItemName"]?.ToString() ?? "";

                            if (nr["SizeID"] != DBNull.Value)
                                nr["GroupID"] = nr["SizeID"].ToString();
                            else
                                nr["GroupID"] = "";

                            nr["Quantity"] = Convert.ToInt32(r["Quantity"]);
                            nr["Price"] = Convert.ToDecimal(r["Price"]);
                            nr["Total"] = Convert.ToDecimal(r["Total"]);
                            dt.Rows.Add(nr);
                        }
                    }
                    else
                    {
                        DataRow nr = dt.NewRow();
                        nr["SizeID"] = DBNull.Value;
                        nr["ItemCode"] = "";
                        nr["ItemName"] = "";
                        nr["ItemDisplayName"] = "";
                        nr["GroupID"] = "";
                        nr["Quantity"] = 1;
                        nr["Price"] = 0.00m;
                        nr["Total"] = 0.00m;
                        dt.Rows.Add(nr);
                    }

                    ViewState["Items"] = dt;
                    BindItems();
                    CalculateAndSetTotalsOnClient();

                    string status = h["Status"]?.ToString() ?? "Unknown";
                    ClientScript.RegisterStartupScript(this.GetType(), "loadSuccess",
                        $"showSuccessMessage('Record loaded successfully! Reference: {referenceNo} (Status: {status})');", true);

                    ClientScript.RegisterStartupScript(this.GetType(), "scrollToTop",
                        "window.scrollTo({ top: 0, behavior: 'smooth' });", true);
                }
                else
                {
                    ShowMessage("Record not found: " + referenceNo, "warning");
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading record: " + ex.Message, "danger");
                System.Diagnostics.Debug.WriteLine($"Error loading record {referenceNo}: {ex.Message}");
            }
        }

        #endregion

        #region Save Stock Entry

        protected void btnSave_Click(object sender, EventArgs e)
        {
            // server-side action guard: ensure current user may perform actions on this page
            if (!((Site1)Master).UserHasActionPermission(Request.RawUrl))
            {
                // audit and deny
                var nic = Session["NIC_Number"] as string;
                try
                {
                    using (var conn = new SqlConnection(connectionString))
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = "INSERT INTO PermissionAuditLog (TargetLoginID, ActionType, PermissionDetails, PerformedBy) VALUES (@t,@a,@d,@by)";
                        cmd.Parameters.AddWithValue("@t", nic ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@a", "AccessDenied");
                        cmd.Parameters.AddWithValue("@d", Request.RawUrl + " - Attempted save without AllowActions");
                        cmd.Parameters.AddWithValue("@by", Session["Login_ID"] ?? (object)"system");
                        conn.Open(); cmd.ExecuteNonQuery();
                    }
                }
                catch { }
                Response.Redirect("~/AccessDenied.aspx");
                return;
            }
            try
            {
                SaveCurrentItemValues();

                string orderNo = txtOrderNo.Text.Trim();
                if (string.IsNullOrEmpty(orderNo))
                {
                    ShowMessage("Please enter Order Number.", "warning");
                    txtOrderNo.Focus();
                    return;
                }

                DataTable dt = GetItemDataTable();
                bool hasValidItems = false;

                foreach (DataRow row in dt.Rows)
                {
                    string itemName = row["ItemName"]?.ToString() ?? "";
                    int qty = Convert.ToInt32(row["Quantity"]);
                    decimal price = Convert.ToDecimal(row["Price"]);

                    if (!string.IsNullOrEmpty(itemName) && qty > 0 && price > 0)
                    {
                        hasValidItems = true;
                        break;
                    }
                }

                if (!hasValidItems)
                {
                    ShowMessage("Please add at least one valid item with quantity and price.", "warning");
                    return;
                }

                DataTable authDt = GetAuthorizationPersonnelList();
                if (authDt.Rows.Count == 0)
                {
                    ShowMessage("No active authorization personnel found. Please add authorized personnel first.", "warning");
                    return;
                }

                Session["PendingStockEntry_OrderNo"] = orderNo;
                Session["PendingStockEntry_BillNumber"] = txtBillNo.Text.Trim();
                Session["PendingStockEntry_SupplierName"] = txtSupplier.Text.Trim();
                Session["PendingStockEntry_EntryDate"] = txtDate.Text;
                Session["PendingStockEntry_Items"] = dt;

                ClientScript.RegisterStartupScript(this.GetType(), "showAuthModal",
                    "setTimeout(function() { $('#selectAuthModal').modal('show'); }, 300);", true);
            }
            catch (Exception ex)
            {
                ShowMessage("Error: " + ex.Message, "danger");
            }
        }

        private DataTable GetAuthorizationPersonnelList()
        {
            string query = @"SELECT 
                                AuthID, 
                                NationalID, 
                                FullName, 
                                RankRate 
                             FROM AuthorizationPersonnel 
                             WHERE Status = 'Active' 
                             ORDER BY FullName";
            return ExecuteQuery(query);
        }

        protected void btnConfirmSend_Click(object sender, EventArgs e)
        {
            // guard: action permission
            if (!((Site1)Master).UserHasActionPermission(Request.RawUrl))
            {
                var nic = Session["NIC_Number"] as string;
                try
                {
                    using (var conn = new SqlConnection(connectionString))
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = "INSERT INTO PermissionAuditLog (TargetLoginID, ActionType, PermissionDetails, PerformedBy) VALUES (@t,@a,@d,@by)";
                        cmd.Parameters.AddWithValue("@t", nic ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@a", "AccessDenied");
                        cmd.Parameters.AddWithValue("@d", Request.RawUrl + " - Attempted confirm send without AllowActions");
                        cmd.Parameters.AddWithValue("@by", Session["Login_ID"] ?? (object)"system");
                        conn.Open(); cmd.ExecuteNonQuery();
                    }
                }
                catch { }
                Response.Redirect("~/AccessDenied.aspx");
                return;
            }
            try
            {
                string selectedAuthPerson = rblAuthPersonnel.SelectedValue;

                if (string.IsNullOrEmpty(selectedAuthPerson))
                {
                    ShowMessage("Please select an authorization person.", "warning");
                    return;
                }

                string orderNo = Session["PendingStockEntry_OrderNo"]?.ToString();
                string billNumber = Session["PendingStockEntry_BillNumber"]?.ToString() ?? "";
                string supplierName = Session["PendingStockEntry_SupplierName"]?.ToString() ?? "";
                string entryDate = Session["PendingStockEntry_EntryDate"]?.ToString();
                DataTable dt = (DataTable)Session["PendingStockEntry_Items"];

                if (string.IsNullOrEmpty(orderNo) || dt == null)
                {
                    ShowMessage("No pending stock entry found. Please try again.", "warning");
                    return;
                }

                string referenceNo = GenerateReferenceNumber();

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlTransaction transaction = conn.BeginTransaction();

                    try
                    {
                        // Insert header
                        string entryQuery = @"INSERT INTO Staging_Stock_Entry 
                                              (ReferenceNo, OrderNo, BillNumber, SupplierName, EntryDate, SubmittedBy)
                                              VALUES (@ReferenceNo, @OrderNo, @BillNumber, @SupplierName, @EntryDate, @SubmittedBy);
                                              SELECT SCOPE_IDENTITY();";

                        SqlCommand entryCmd = new SqlCommand(entryQuery, conn, transaction);
                        entryCmd.Parameters.AddWithValue("@ReferenceNo", referenceNo);
                        entryCmd.Parameters.AddWithValue("@OrderNo", orderNo);
                        entryCmd.Parameters.AddWithValue("@BillNumber", string.IsNullOrEmpty(billNumber) ? DBNull.Value : (object)billNumber);
                        entryCmd.Parameters.AddWithValue("@SupplierName", string.IsNullOrEmpty(supplierName) ? DBNull.Value : (object)supplierName);
                        entryCmd.Parameters.AddWithValue("@EntryDate", DateTime.Parse(entryDate));
                        entryCmd.Parameters.AddWithValue("@SubmittedBy", currentUser);

                        int stagingID = Convert.ToInt32(entryCmd.ExecuteScalar());

                        // Insert items — MUST use SizeID (ItemCode is a computed column)
                        foreach (DataRow row in dt.Rows)
                        {
                            string itemName = row["ItemName"]?.ToString() ?? "";
                            int qty = Convert.ToInt32(row["Quantity"]);
                            decimal price = Convert.ToDecimal(row["Price"]);

                            if (string.IsNullOrEmpty(itemName) || qty <= 0 || price <= 0)
                                continue;

                            object sizeIdParam = DBNull.Value;
                            if (dt.Columns.Contains("SizeID") && row["SizeID"] != DBNull.Value)
                            {
                                int tmp;
                                if (int.TryParse(row["SizeID"].ToString(), out tmp))
                                    sizeIdParam = tmp;
                            }

                            string itemQuery = @"INSERT INTO Staging_Stock_Items 
                                                (StagingID, SizeID, ItemName, Quantity, Price)
                                                VALUES (@StagingID, @SizeID, @ItemName, @Quantity, @Price)";

                            SqlCommand itemCmd = new SqlCommand(itemQuery, conn, transaction);
                            itemCmd.Parameters.AddWithValue("@StagingID", stagingID);
                            itemCmd.Parameters.AddWithValue("@SizeID", sizeIdParam);
                            itemCmd.Parameters.AddWithValue("@ItemName", itemName);
                            itemCmd.Parameters.AddWithValue("@Quantity", qty);
                            itemCmd.Parameters.AddWithValue("@Price", price);
                            itemCmd.ExecuteNonQuery();
                        }

                        // Insert into INBOX
                        string inboxQuery = @"INSERT INTO INBOX 
                                              (MSG_RefID, MSG_Type, Certified_officer_ID, MSG_Status)
                                              VALUES (@MSG_RefID, @MSG_Type, @Certified_officer_ID, 'Pending')";

                        SqlCommand inboxCmd = new SqlCommand(inboxQuery, conn, transaction);
                        inboxCmd.Parameters.AddWithValue("@MSG_RefID", referenceNo);
                        inboxCmd.Parameters.AddWithValue("@MSG_Type", "Item Oncharg");
                        inboxCmd.Parameters.AddWithValue("@Certified_officer_ID", selectedAuthPerson);
                        inboxCmd.ExecuteNonQuery();

                        transaction.Commit();

                        // Clear session
                        Session["PendingStockEntry_OrderNo"] = null;
                        Session["PendingStockEntry_BillNumber"] = null;
                        Session["PendingStockEntry_SupplierName"] = null;
                        Session["PendingStockEntry_EntryDate"] = null;
                        Session["PendingStockEntry_Items"] = null;

                        // Reset header fields for the NEXT record
                        txtOrderNo.Text = "";
                        txtBillNo.Text = "";
                        txtSupplier.Text = "";
                        txtDate.Text = DateTime.Now.ToString("yyyy-MM-dd");

                        // Clear stale ViewState refs
                        ViewState["LoadedReference"] = null;
                        ViewState["OrderNo"] = null;
                        ViewState["BillNo"] = null;
                        ViewState["SupplierName"] = null;
                        ViewState["EntryDate"] = null;

                        InitializeItems();
                        LoadRecentStock();

                        ClientScript.RegisterStartupScript(this.GetType(), "success",
                            "$('#selectAuthModal').modal('hide'); showSuccessMessage('Stock entry sent for authorization! Reference: " + referenceNo + "');", true);
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        throw new Exception("Transaction failed: " + ex.Message);
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error saving stock entry: " + ex.Message, "danger");
            }
        }

        private string GenerateReferenceNumber()
        {
            try
            {
                string query = "EXEC sp_GenerateReferenceNumber @Prefix = 'REF', @ReferenceNo = @Ref OUTPUT";
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@Ref", SqlDbType.VarChar, 50)
                    {
                        Direction = ParameterDirection.Output
                    }
                };

                ExecuteNonQuery(query, parameters);
                string refNo = parameters[0].Value?.ToString();

                if (!string.IsNullOrEmpty(refNo))
                    return refNo;
            }
            catch { }

            string datePart = DateTime.Now.ToString("yyyyMMddHHmmss");
            string seq = new Random().Next(100, 999).ToString();
            return "REF-" + datePart + "-" + seq;
        }

        #endregion

        #region GridView Events

        protected void gvRecentStock_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvRecentStock.PageIndex = e.NewPageIndex;
            LoadRecentStock();
        }

        protected void gvRecentStock_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                string refNo = DataBinder.Eval(e.Row.DataItem, "ReferenceNo").ToString();

                e.Row.Attributes["onmouseover"] = "this.style.backgroundColor='#f7fafc'";
                e.Row.Attributes["onmouseout"] = "this.style.backgroundColor=''";
                e.Row.Attributes["style"] = "cursor:pointer;";

                try
                {
                    Page.ClientScript.RegisterForEventValidation(
                        gvRecentStock.UniqueID,
                        "View$" + refNo
                    );
                    Page.ClientScript.RegisterForEventValidation(
                        gvRecentStock.UniqueID,
                        "ViewRecord$" + refNo
                    );
                }
                catch { }
            }
        }

        protected void gvRecentStock_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            string commandName = e.CommandName;
            string argument = e.CommandArgument?.ToString() ?? string.Empty;

            if (commandName == "ViewRecord")
            {
                if (!string.IsNullOrEmpty(argument))
                {
                    LoadPreviousRecord(argument);
                }
                return;
            }

            if (!string.IsNullOrEmpty(commandName) && commandName.StartsWith("View$"))
            {
                string refNo = commandName.Substring(5);
                if (!string.IsNullOrEmpty(refNo))
                {
                    LoadPreviousRecord(refNo);
                }
                return;
            }

            if (string.IsNullOrEmpty(commandName) && !string.IsNullOrEmpty(argument) && argument.StartsWith("View$"))
            {
                string refNo = argument.Substring(5);
                if (!string.IsNullOrEmpty(refNo))
                {
                    LoadPreviousRecord(refNo);
                }
                return;
            }
        }

        #endregion

        #region Helper Methods

        protected string GetStatusIcon(string status)
        {
            if (string.IsNullOrEmpty(status))
                return "fa-clock";

            switch (status.ToLower())
            {
                case "pending":
                    return "fa-clock";
                case "approved":
                    return "fa-check-circle";
                case "rejected":
                    return "fa-times-circle";
                default:
                    return "fa-circle";
            }
        }

        #endregion

        #region UI Helpers

        private void ShowMessage(string message, string type)
        {
            lblMessage.Text = message;
            pnlMessage.CssClass = $"alert alert-{type} alert-dismissible fade show";
            pnlMessage.Visible = true;
        }

        #endregion
    }
}