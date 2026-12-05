using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CG_Dashboard
{
    public partial class CreateUniformRequest : System.Web.UI.Page
    {
        string strcon = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
        string strcon2 = ConfigurationManager.ConnectionStrings["CGHRMS"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["NIC_Number"] == null)
            {
                Response.Redirect("UserLogin.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadUserInfo();
                LoadPersonalKit();
                CheckUserCategory();
                LoadRequestItemsFromViewState();
                LoadSelectedOfficerFromSession();
            }

            if (!PermissionManager.CanPerformActionsForCurrentUser(Request.RawUrl))
            {
                btnCreateRequest.Visible = false;
                btnAddSelected.Visible = false;
                btnClearAll.Visible = false;
            }
        }

        private void CheckUserCategory()
        {
            string slcgType = Session["SLCG_ID_TYPE"]?.ToString() ?? "";

            if (SLCGPersonnelHelper.IsOfficer(slcgType))
            {
                divOfficerSelection.Visible = false;
            }
            else
            {
                divOfficerSelection.Visible = true;

                if (!string.IsNullOrEmpty(Session["SelectedOfficerNIC"]?.ToString()))
                {
                    LoadSelectedOfficerFromSession();
                }
            }
        }

        private void LoadUserInfo()
        {
            try
            {
                string nic = Session["NIC_Number"].ToString();
                lblNIC.Text = nic;
                lblFullName.Text = Session["Name_with_Initials"]?.ToString() ?? "N/A";
                lblRank.Text = Session["Rank_Rate"]?.ToString() ?? "N/A";
                lblSLCGType.Text = Session["SLCG_ID_TYPE"]?.ToString() ?? "N/A";

                LoadUserFromDatabase(nic);
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error loading user info: " + ex.Message;
            }
        }

        private void LoadUserFromDatabase(string nic)
        {
            try
            {
                string query = @"
                    SELECT FULL_NAME, RANK_RATE, SLCG_ID_TYPE, OCGN_SLCG_number, OFFICIAL_NO_Navy, BASE, Station
                    FROM SLCG_Person
                    WHERE NATIONAL_ID = @NIC";

                DataTable dt = GetData(strcon2, query, new Dictionary<string, object> { { "@NIC", nic } });
                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    Session["FULL_NAME"] = row["FULL_NAME"]?.ToString() ?? "";
                    Session["RANK_RATE"] = row["RANK_RATE"]?.ToString() ?? "";
                    Session["SLCG_ID_TYPE"] = row["SLCG_ID_TYPE"]?.ToString() ?? "";
                    Session["OCGN_SLCG_number"] = row["OCGN_SLCG_number"]?.ToString() ?? "";
                    Session["OFFICIAL_NO_Navy"] = row["OFFICIAL_NO_Navy"]?.ToString() ?? "";
                    Session["BASE"] = row["BASE"]?.ToString() ?? "";
                    Session["Station"] = row["Station"]?.ToString() ?? "";
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error loading user from database: " + ex.Message);
            }
        }

        private void LoadPersonalKit()
        {
            try
            {
                string nic = Session["NIC_Number"].ToString();

                string query = @"
                    SELECT 
                        p.ID,
                        p.NATIONAL_ID,
                        p.SizeID,
                        p.Quantity AS AssignedQuantity,
                        p.Date_Assigned,
                        p.Remarks,
                        p.Status,
                        p.Created_Date,
                        u.KitGroup,
                        u.KitSize,
                        u.Gender,
                        u.Priority
                    FROM Personal_Uniform_Size p
                    INNER JOIN UniformSizes u ON p.SizeID = u.SizeID
                    WHERE p.NATIONAL_ID = @NICNumber AND p.Status = 'Active'
                    ORDER BY u.KitGroup, u.Priority";

                DataTable dt = GetData(strcon, query, new Dictionary<string, object> { { "@NICNumber", nic } });

                if (dt.Rows.Count > 0)
                {
                    string stockQuery = @"
                        SELECT DISTINCT 
                            ItemCode, 
                            ItemName, 
                            Quantity,
                            Price
                        FROM Stock
                        WHERE Quantity > 0
                        ORDER BY ItemName";
                    DataTable stockDt = GetData(strcon, stockQuery);

                    string mappingQuery = @"
                        SELECT SizeID, ItemCode 
                        FROM UniformSizeStockMapping
                        ORDER BY SizeID";
                    DataTable mappingDt = new DataTable();
                    try
                    {
                        mappingDt = GetData(strcon, mappingQuery);
                    }
                    catch (SqlException sqlEx)
                    {
                        System.Diagnostics.Debug.WriteLine("UniformSizeStockMapping not available: " + sqlEx.Message);
                        mappingDt = new DataTable();
                    }

                    Dictionary<int, string> sizeToItemCodeMap = new Dictionary<int, string>();
                    foreach (DataRow mapRow in mappingDt.Rows)
                    {
                        int sizeId = Convert.ToInt32(mapRow["SizeID"]);
                        string itemCode = mapRow["ItemCode"]?.ToString() ?? "";
                        if (!string.IsNullOrEmpty(itemCode))
                        {
                            sizeToItemCodeMap[sizeId] = itemCode;
                        }
                    }

                    Dictionary<string, DataRow> stockDict = new Dictionary<string, DataRow>();
                    foreach (DataRow stockRow in stockDt.Rows)
                    {
                        string itemCode = stockRow["ItemCode"]?.ToString() ?? "";
                        if (!string.IsNullOrEmpty(itemCode))
                        {
                            stockDict[itemCode] = stockRow;
                        }
                    }

                    DataTable displayDt = new DataTable();
                    displayDt.Columns.Add("ID", typeof(long));
                    displayDt.Columns.Add("ItemCode", typeof(string));
                    displayDt.Columns.Add("ItemName", typeof(string));
                    displayDt.Columns.Add("KitGroup", typeof(string));
                    displayDt.Columns.Add("KitSize", typeof(string));
                    displayDt.Columns.Add("Gender", typeof(string));
                    displayDt.Columns.Add("AssignedQuantity", typeof(int));
                    displayDt.Columns.Add("StockQuantity", typeof(int));
                    displayDt.Columns.Add("Date_Assigned", typeof(DateTime));
                    displayDt.Columns.Add("Remarks", typeof(string));
                    displayDt.Columns.Add("SizeID", typeof(int));

                    foreach (DataRow row in dt.Rows)
                    {
                        int sizeId = Convert.ToInt32(row["SizeID"]);
                        string kitGroup = row["KitGroup"]?.ToString() ?? "";
                        string kitSize = row["KitSize"]?.ToString() ?? "";
                        string gender = row["Gender"]?.ToString() ?? "";

                        string itemCode = "";
                        string itemName = "";
                        int stockQty = 0;

                        if (sizeToItemCodeMap.ContainsKey(sizeId))
                        {
                            itemCode = sizeToItemCodeMap[sizeId];
                            if (stockDict.ContainsKey(itemCode))
                            {
                                DataRow stockRow = stockDict[itemCode];
                                itemName = stockRow["ItemName"]?.ToString() ?? "";
                                stockQty = Convert.ToInt32(stockRow["Quantity"]);
                            }
                        }

                        if (string.IsNullOrEmpty(itemCode))
                        {
                            string searchPattern = kitGroup + " " + kitSize;

                            foreach (DataRow stockRow in stockDt.Rows)
                            {
                                string stockItemName = stockRow["ItemName"]?.ToString() ?? "";
                                string stockItemCode = stockRow["ItemCode"]?.ToString() ?? "";

                                if (stockItemName.Equals(searchPattern, StringComparison.OrdinalIgnoreCase) ||
                                    (stockItemName.Contains(kitGroup) && stockItemName.Contains(kitSize)) ||
                                    stockItemCode.Contains(kitSize))
                                {
                                    itemCode = stockItemCode;
                                    itemName = stockItemName;
                                    stockQty = Convert.ToInt32(stockRow["Quantity"]);
                                    break;
                                }
                            }
                        }

                        if (string.IsNullOrEmpty(itemCode))
                        {
                            itemCode = kitGroup + "-" + kitSize;
                            itemName = kitGroup + " (" + kitSize + ")";
                        }

                        DataRow newRow = displayDt.NewRow();
                        newRow["ID"] = row["ID"];
                        newRow["SizeID"] = sizeId;
                        newRow["AssignedQuantity"] = row["AssignedQuantity"];
                        newRow["Date_Assigned"] = row["Date_Assigned"] != DBNull.Value ? Convert.ToDateTime(row["Date_Assigned"]) : DateTime.Now;
                        newRow["Remarks"] = row["Remarks"]?.ToString() ?? "";
                        newRow["ItemCode"] = itemCode;
                        newRow["ItemName"] = itemName;
                        newRow["KitGroup"] = kitGroup;
                        newRow["KitSize"] = kitSize;
                        newRow["Gender"] = gender;
                        newRow["StockQuantity"] = stockQty;

                        displayDt.Rows.Add(newRow);
                    }

                    rptKitItems.DataSource = displayDt;
                    rptKitItems.DataBind();
                    kitCount.InnerText = displayDt.Rows.Count + " Items";
                    lblNoKitItems.Visible = false;
                }
                else
                {
                    rptKitItems.DataSource = null;
                    rptKitItems.DataBind();
                    kitCount.InnerText = "0 Items";
                    lblNoKitItems.Visible = true;
                    lblMessage.Text = "No uniform items found in your personal kit. Please contact HRMS.";
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error loading personal kit: " + ex.Message);
                lblMessage.Text = "Error loading kit: " + ex.Message;
            }
        }

        #region Divisional Officer Selection Methods

        protected void txtOfficerSearch_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtOfficerSearch.Text.Trim()))
            {
                SearchOfficers();
            }
        }

        protected void btnSearchOfficer_Click(object sender, EventArgs e)
        {
            SearchOfficers();
        }

        private void SearchOfficers()
        {
            try
            {
                string searchTerm = txtOfficerSearch.Text.Trim();
                if (string.IsNullOrEmpty(searchTerm))
                {
                    gvOfficerSearch.Visible = false;
                    lblOfficerInfo.Text = "Please enter search criteria.";
                    return;
                }

                string cleanedSearch = searchTerm.Trim();

                string query = @"
                    SELECT 
                        OFFICIAL_NO_Navy, 
                        NATIONAL_ID, 
                        CASE 
                            WHEN SLCG_ID_TYPE IS NOT NULL AND OCGN_SLCG_number IS NOT NULL 
                            THEN RTRIM(SLCG_ID_TYPE) + RTRIM(OCGN_SLCG_number) 
                            ELSE '' 
                        END AS SLCG_ID,
                        FULL_NAME, 
                        RANK_RATE, 
                        BASE, 
                        Station,
                        SLCG_ID_TYPE,
                        OCGN_SLCG_number
                    FROM SLCG_Person
                    WHERE 
                        (OFFICIAL_NO_Navy LIKE @Search OR 
                         NATIONAL_ID LIKE @Search OR 
                         RTRIM(SLCG_ID_TYPE) + RTRIM(OCGN_SLCG_number) LIKE @Search OR
                         FULL_NAME LIKE @Search OR
                         SLCG_ID_TYPE LIKE @Search OR
                         OCGN_SLCG_number LIKE @Search)
                        AND NATIONAL_ID != @CurrentNIC
                    ORDER BY FULL_NAME";

                DataTable dt = GetData(strcon2, query, new Dictionary<string, object>
                {
                    { "@Search", "%" + cleanedSearch + "%" },
                    { "@CurrentNIC", Session["NIC_Number"].ToString() }
                });

                if (dt.Rows.Count == 0)
                {
                    string exactQuery = @"
                        SELECT 
                            OFFICIAL_NO_Navy, 
                            NATIONAL_ID, 
                            CASE 
                                WHEN SLCG_ID_TYPE IS NOT NULL AND OCGN_SLCG_number IS NOT NULL 
                                THEN RTRIM(SLCG_ID_TYPE) + RTRIM(OCGN_SLCG_number) 
                                ELSE '' 
                            END AS SLCG_ID,
                            FULL_NAME, 
                            RANK_RATE, 
                            BASE, 
                            Station,
                            SLCG_ID_TYPE,
                            OCGN_SLCG_number
                        FROM SLCG_Person
                        WHERE 
                            (OFFICIAL_NO_Navy = @Search OR 
                             NATIONAL_ID = @Search OR 
                             RTRIM(SLCG_ID_TYPE) + RTRIM(OCGN_SLCG_number) = @Search OR
                             SLCG_ID_TYPE = @Search OR
                             OCGN_SLCG_number = @Search)
                            AND NATIONAL_ID != @CurrentNIC
                        ORDER BY FULL_NAME";

                    dt = GetData(strcon2, exactQuery, new Dictionary<string, object>
                    {
                        { "@Search", cleanedSearch },
                        { "@CurrentNIC", Session["NIC_Number"].ToString() }
                    });
                }

                if (dt.Rows.Count > 0)
                {
                    gvOfficerSearch.DataSource = dt;
                    gvOfficerSearch.DataBind();
                    gvOfficerSearch.Visible = true;
                    lblOfficerInfo.Text = "Found " + dt.Rows.Count + " matching personnel. Click 'Select' to choose an officer.";
                }
                else
                {
                    gvOfficerSearch.Visible = false;
                    lblOfficerInfo.Text = "No matching personnel found for: '" + cleanedSearch + "'. Try a different search term.";
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Search error: " + ex.Message;
                System.Diagnostics.Debug.WriteLine("Search error: " + ex.Message);
            }
        }

        protected void btnClearSearch_Click(object sender, EventArgs e)
        {
            txtOfficerSearch.Text = "";
            gvOfficerSearch.Visible = false;
            lblOfficerInfo.Text = "";
            ClearSelectedOfficer();
        }

        protected void gvOfficerSearch_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "SelectOfficer")
            {
                try
                {
                    int index = Convert.ToInt32(e.CommandArgument);
                    GridViewRow row = gvOfficerSearch.Rows[index];

                    string officialNo = row.Cells[0].Text.Trim();
                    string nic = row.Cells[1].Text.Trim();
                    string fullName = row.Cells[3].Text.Trim();
                    string rank = row.Cells[4].Text.Trim();
                    string baseLoc = row.Cells[5].Text.Trim();

                    SelectOfficer(nic, fullName, rank, officialNo);

                    gvOfficerSearch.Visible = false;
                    lblOfficerInfo.Text = "";
                    txtOfficerSearch.Text = "";
                }
                catch (Exception ex)
                {
                    lblMessage.Text = "Error selecting officer: " + ex.Message;
                }
            }
        }

        private void SelectOfficer(string nic, string name, string rank, string officialNo)
        {
            hfSelectedOfficerNIC.Value = nic;
            hfSelectedOfficerName.Value = name;
            hfSelectedOfficerRank.Value = rank;
            hfSelectedOfficerOfficialNo.Value = officialNo;

            Session["SelectedOfficerNIC"] = nic;
            Session["SelectedOfficerName"] = name;
            Session["SelectedOfficerRank"] = rank;
            Session["SelectedOfficerOfficialNo"] = officialNo;

            lblSelectedOfficerName.Text = name;
            lblSelectedOfficerRank.Text = rank;
            lblSelectedOfficerNIC.Text = nic;
            divSelectedOfficer.Visible = true;

            lblOfficerInfo.Text = "";
        }

        private void LoadSelectedOfficerFromSession()
        {
            if (Session["SelectedOfficerNIC"] != null && !string.IsNullOrEmpty(Session["SelectedOfficerNIC"].ToString()))
            {
                string nic = Session["SelectedOfficerNIC"].ToString();
                string name = Session["SelectedOfficerName"]?.ToString() ?? "";
                string rank = Session["SelectedOfficerRank"]?.ToString() ?? "";
                string officialNo = Session["SelectedOfficerOfficialNo"]?.ToString() ?? "";

                hfSelectedOfficerNIC.Value = nic;
                hfSelectedOfficerName.Value = name;
                hfSelectedOfficerRank.Value = rank;
                hfSelectedOfficerOfficialNo.Value = officialNo;

                lblSelectedOfficerName.Text = name;
                lblSelectedOfficerRank.Text = rank;
                lblSelectedOfficerNIC.Text = nic;
                divSelectedOfficer.Visible = true;
            }
        }

        private void ClearSelectedOfficer()
        {
            hfSelectedOfficerNIC.Value = "";
            hfSelectedOfficerName.Value = "";
            hfSelectedOfficerRank.Value = "";
            hfSelectedOfficerOfficialNo.Value = "";
            divSelectedOfficer.Visible = false;

            Session["SelectedOfficerNIC"] = null;
            Session["SelectedOfficerName"] = null;
            Session["SelectedOfficerRank"] = null;
            Session["SelectedOfficerOfficialNo"] = null;
        }

        protected void lnkChangeOfficer_Click(object sender, EventArgs e)
        {
            ClearSelectedOfficer();
            txtOfficerSearch.Focus();
            lblOfficerInfo.Text = "Search for a different Divisional Officer.";
        }

        #endregion

        #region Request Item Management

        protected void btnAddSelected_Click(object sender, EventArgs e)
        {
            if (!PermissionManager.CanPerformActionsForCurrentUser(Request.RawUrl))
            {
                lblMessage.Text = "Access Denied: You do not have permission to perform this action.";
                return;
            }

            try
            {
                DataTable dt = GetRequestItemsTable();
                bool itemsAdded = false;

                foreach (RepeaterItem item in rptKitItems.Items)
                {
                    if (item.ItemType == ListItemType.Item || item.ItemType == ListItemType.AlternatingItem)
                    {
                        HiddenField hfCode = (HiddenField)item.FindControl("hfItemCode");
                        HiddenField hfName = (HiddenField)item.FindControl("hfItemName");
                        HiddenField hfSizeId = (HiddenField)item.FindControl("hfSizeID");

                        if (hfCode != null && hfName != null)
                        {
                            string itemCode = hfCode.Value;
                            string itemName = hfName.Value;
                            string sizeIdStr = hfSizeId?.Value ?? "";

                            bool exists = false;
                            foreach (DataRow row in dt.Rows)
                            {
                                if (row["ItemCode"].ToString() == itemCode)
                                {
                                    exists = true;
                                    break;
                                }
                            }

                            if (!exists)
                            {
                                DataRow newRow = dt.NewRow();

                                int sizeIdVal;
                                if (int.TryParse(sizeIdStr, out sizeIdVal))
                                    newRow["SizeID"] = sizeIdVal;
                                else
                                    newRow["SizeID"] = DBNull.Value;

                                newRow["ItemCode"] = itemCode;
                                newRow["ItemName"] = itemName;
                                newRow["RequestedQuantity"] = 1;
                                dt.Rows.Add(newRow);
                                itemsAdded = true;
                            }
                        }
                    }
                }

                if (itemsAdded)
                {
                    ViewState["RequestItems"] = dt;
                    BindRequestGrid();
                    lblSuccess.Text = "Items added to request list. You can adjust quantities (max 2 per item).";
                    lblMessage.Text = "";
                    ClientScript.RegisterStartupScript(this.GetType(), "UpdateCount", "updateSelectedCount();", true);
                }
                else
                {
                    lblMessage.Text = "No new items to add (all items already in request list).";
                    lblSuccess.Text = "";
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error adding items: " + ex.Message;
            }
        }

        protected void btnClearAll_Click(object sender, EventArgs e)
        {
            ViewState["RequestItems"] = null;
            BindRequestGrid();
            lblSuccess.Text = "All items cleared.";
            lblMessage.Text = "";
            ClientScript.RegisterStartupScript(this.GetType(), "UpdateCount", "updateSelectedCount();", true);
        }

        protected void txtQuantity_TextChanged(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = GetRequestItemsTable();
                TextBox txtQty = (TextBox)sender;
                GridViewRow row = (GridViewRow)txtQty.NamingContainer;
                string itemCode = row.Cells[0].Text;
                int newQty = Convert.ToInt32(txtQty.Text);

                if (newQty < 1) newQty = 1;
                if (newQty > 2) newQty = 2;
                txtQty.Text = newQty.ToString();

                foreach (DataRow dr in dt.Rows)
                {
                    if (dr["ItemCode"].ToString() == itemCode)
                    {
                        dr["RequestedQuantity"] = newQty;
                        break;
                    }
                }

                ViewState["RequestItems"] = dt;
                BindRequestGrid();
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error updating quantity: " + ex.Message;
            }
        }

        protected void gvRequestItems_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "RemoveItem")
            {
                try
                {
                    string itemCode = e.CommandArgument.ToString();
                    DataTable dt = GetRequestItemsTable();

                    DataRow[] rowsToDelete = dt.Select("ItemCode = '" + itemCode.Replace("'", "''") + "'");
                    foreach (DataRow row in rowsToDelete)
                    {
                        dt.Rows.Remove(row);
                    }

                    ViewState["RequestItems"] = dt;
                    BindRequestGrid();
                    lblSuccess.Text = "Item removed from request.";
                    lblMessage.Text = "";
                    ClientScript.RegisterStartupScript(this.GetType(), "UpdateCount", "updateSelectedCount();", true);
                }
                catch (Exception ex)
                {
                    lblMessage.Text = "Error removing item: " + ex.Message;
                }
            }
        }

        #endregion

        protected void btnCreateRequest_Click(object sender, EventArgs e)
        {
            if (!PermissionManager.CanPerformActionsForCurrentUser(Request.RawUrl))
            {
                lblMessage.Text = "Access Denied: You do not have permission to perform this action.";
                return;
            }

            try
            {
                DataTable dt = GetRequestItemsTable();
                if (dt.Rows.Count == 0)
                {
                    lblMessage.Text = "Please add at least one item to the request.";
                    return;
                }

                // Validate quantities
                foreach (DataRow row in dt.Rows)
                {
                    int qty = Convert.ToInt32(row["RequestedQuantity"]);
                    if (qty < 1 || qty > 2)
                    {
                        lblMessage.Text = "Quantity must be between 1 and 2 for all items.";
                        return;
                    }
                }

                string slcgType = Session["SLCG_ID_TYPE"]?.ToString() ?? "";
                string officerNIC = "";
                string officerName = "";

                if (!SLCGPersonnelHelper.IsOfficer(slcgType))
                {
                    officerNIC = hfSelectedOfficerNIC.Value;
                    officerName = hfSelectedOfficerName.Value;

                    if (string.IsNullOrEmpty(officerNIC))
                    {
                        lblMessage.Text = "Please search and select a Divisional Officer.";
                        return;
                    }
                }

                string requestID = GenerateRequestID();

                string nic = Session["NIC_Number"].ToString();
                string fullName = Session["FULL_NAME"]?.ToString() ?? Session["Name_with_Initials"]?.ToString() ?? "";
                string rank = Session["RANK_RATE"]?.ToString() ?? "";
                string baseLoc = Session["BASE"]?.ToString() ?? "";
                string station = Session["Station"]?.ToString() ?? "";
                string slcgIdType = Session["SLCG_ID_TYPE"]?.ToString() ?? "";
                string ocgnNumber = Session["OCGN_SLCG_number"]?.ToString() ?? "";
                string officialNo = Session["OFFICIAL_NO_Navy"]?.ToString() ?? "";

                string requestStatus = "Pending";

                using (SqlConnection conn = new SqlConnection(strcon))
                {
                    conn.Open();
                    SqlTransaction transaction = conn.BeginTransaction();

                    try
                    {
                        // ------------------------------------------------------
                        // 1) Insert Uniform Request (header)
                        // ------------------------------------------------------
                        string insertQuery = @"
                            INSERT INTO Uniform_Request (
                                RequestID, NICNumber, OfficialNo, FullName, RankRate, [Base], Station,
                                SLCGIDType, OCGN_SLCG_Number, DivisionalOfficerNIC, DivisionalOfficerName,
                                RequestDate, RequestStatus, CreatedBy, CreatedDate
                            ) VALUES (
                                @RequestID, @NICNumber, @OfficialNo, @FullName, @RankRate, @Base, @Station,
                                @SLCGIDType, @OCGN_SLCG_Number, @DivisionalOfficerNIC, @DivisionalOfficerName,
                                @RequestDate, @RequestStatus, @CreatedBy, @CreatedDate
                            )";

                        using (SqlCommand cmd = new SqlCommand(insertQuery, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@RequestID", requestID);
                            cmd.Parameters.AddWithValue("@NICNumber", nic);
                            cmd.Parameters.AddWithValue("@OfficialNo", string.IsNullOrEmpty(officialNo) ? DBNull.Value : (object)officialNo);
                            cmd.Parameters.AddWithValue("@FullName", string.IsNullOrEmpty(fullName) ? DBNull.Value : (object)fullName);
                            cmd.Parameters.AddWithValue("@RankRate", string.IsNullOrEmpty(rank) ? DBNull.Value : (object)rank);
                            cmd.Parameters.AddWithValue("@Base", string.IsNullOrEmpty(baseLoc) ? DBNull.Value : (object)baseLoc);
                            cmd.Parameters.AddWithValue("@Station", string.IsNullOrEmpty(station) ? DBNull.Value : (object)station);
                            cmd.Parameters.AddWithValue("@SLCGIDType", string.IsNullOrEmpty(slcgIdType) ? DBNull.Value : (object)slcgIdType);
                            cmd.Parameters.AddWithValue("@OCGN_SLCG_Number", string.IsNullOrEmpty(ocgnNumber) ? DBNull.Value : (object)ocgnNumber);
                            cmd.Parameters.AddWithValue("@DivisionalOfficerNIC", string.IsNullOrEmpty(officerNIC) ? DBNull.Value : (object)officerNIC);
                            cmd.Parameters.AddWithValue("@DivisionalOfficerName", string.IsNullOrEmpty(officerName) ? DBNull.Value : (object)officerName);
                            cmd.Parameters.AddWithValue("@RequestDate", DateTime.Now);
                            cmd.Parameters.AddWithValue("@RequestStatus", requestStatus);
                            cmd.Parameters.AddWithValue("@CreatedBy", nic);
                            cmd.Parameters.AddWithValue("@CreatedDate", DateTime.Now);
                            cmd.ExecuteNonQuery();
                        }

                        // ------------------------------------------------------
                        // 2) Insert Request Items
                        //    IMPORTANT: ItemCode is a COMPUTED column in
                        //    Uniform_Request_Items — we must insert SizeID,
                        //    not ItemCode. The trigger trg_UniformRequestItems_
                        //    ResolveSizeID will derive ItemCode from SizeID.
                        // ------------------------------------------------------
                        foreach (DataRow row in dt.Rows)
                        {
                            // Resolve SizeID (the real insertable column)
                            object sizeIdParam = DBNull.Value;
                            if (dt.Columns.Contains("SizeID") && row["SizeID"] != DBNull.Value)
                            {
                                int tmp;
                                if (int.TryParse(row["SizeID"].ToString(), out tmp))
                                    sizeIdParam = tmp;
                            }
                            else
                            {
                                // Legacy fallback: ItemCode may already hold a numeric SizeID
                                int tmp2;
                                if (int.TryParse(row["ItemCode"].ToString(), out tmp2))
                                    sizeIdParam = tmp2;
                            }

                            string itemQuery = @"
                                INSERT INTO Uniform_Request_Items (
                                    RequestID, SizeID, ItemName, RequestedQuantity,
                                    Status, CreatedBy, CreatedDate
                                ) VALUES (
                                    @RequestID, @SizeID, @ItemName, @RequestedQuantity,
                                    @Status, @CreatedBy, @CreatedDate
                                )";

                            using (SqlCommand cmd = new SqlCommand(itemQuery, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@RequestID", requestID);
                                cmd.Parameters.AddWithValue("@SizeID", sizeIdParam);
                                cmd.Parameters.AddWithValue("@ItemName", row["ItemName"].ToString());
                                cmd.Parameters.AddWithValue("@RequestedQuantity", Convert.ToInt32(row["RequestedQuantity"]));
                                cmd.Parameters.AddWithValue("@Status", "Requested");
                                cmd.Parameters.AddWithValue("@CreatedBy", nic);
                                cmd.Parameters.AddWithValue("@CreatedDate", DateTime.Now);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        // ------------------------------------------------------
                        // 3) Create INBOX notification
                        // ------------------------------------------------------
                        string targetOfficer = "";
                        string msgType = "";

                        if (SLCGPersonnelHelper.IsOfficer(slcgType))
                        {
                            targetOfficer = "KIT_OIC";
                            msgType = "KIT_Approval";
                        }
                        else
                        {
                            targetOfficer = officerNIC;
                            msgType = "DO_Recommendation";
                        }

                        if (!string.IsNullOrEmpty(targetOfficer) && targetOfficer != "KIT_OIC")
                        {
                            string inboxQuery = @"
                                INSERT INTO INBOX (
                                    MSG_RefID, 
                                    MSG_Type, 
                                    Certified_officer_ID, 
                                    MSG_Status, 
                                    FormID
                                ) VALUES (
                                    @MSG_RefID, 
                                    @MSG_Type, 
                                    @Certified_officer_ID, 
                                    @MSG_Status, 
                                    @FormID
                                )";

                            using (SqlCommand cmd = new SqlCommand(inboxQuery, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@MSG_RefID", requestID);
                                cmd.Parameters.AddWithValue("@MSG_Type", msgType);
                                cmd.Parameters.AddWithValue("@Certified_officer_ID", targetOfficer);
                                cmd.Parameters.AddWithValue("@MSG_Status", "Pending");
                                cmd.Parameters.AddWithValue("@FormID", 0);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        // ------------------------------------------------------
                        // 4) Audit log (NO IPAddress column in schema)
                        // ------------------------------------------------------
                        string auditQuery = @"
                            INSERT INTO AuditLog (
                                ActionType, TableName, RecordID, NewValue,
                                PerformedBy, PerformedDate
                            ) VALUES (
                                @ActionType, @TableName, @RecordID, @NewValue,
                                @PerformedBy, @PerformedDate
                            )";

                        using (SqlCommand cmd = new SqlCommand(auditQuery, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@ActionType", "INSERT");
                            cmd.Parameters.AddWithValue("@TableName", "Uniform_Request");
                            cmd.Parameters.AddWithValue("@RecordID", requestID);
                            cmd.Parameters.AddWithValue("@NewValue", "Request " + requestID + " created with " + dt.Rows.Count + " items");
                            cmd.Parameters.AddWithValue("@PerformedBy", Session["NIC_Number"].ToString());
                            cmd.Parameters.AddWithValue("@PerformedDate", DateTime.Now);
                            cmd.ExecuteNonQuery();
                        }

                        transaction.Commit();

                        ViewState["RequestItems"] = null;
                        BindRequestGrid();
                        lblSuccess.Text = "Request " + requestID + " created successfully!";
                        lblMessage.Text = "";

                        ClearSelectedOfficer();

                        ClientScript.RegisterStartupScript(this.GetType(), "Success",
                            "alert('Request " + requestID + " created successfully!\\nYou will receive notifications in your Inbox.');", true);
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        lblMessage.Text = "Error creating request: " + ex.Message;
                        System.Diagnostics.Debug.WriteLine("Error creating request: " + ex.Message);
                    }
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error: " + ex.Message;
                System.Diagnostics.Debug.WriteLine("Error: " + ex.Message);
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("Home.aspx");
        }

        #region Helper Methods

        private string GenerateRequestID()
        {
            string prefix = "KIT";
            string dateTime = DateTime.Now.ToString("yyyyMMddHHmmssfff");
            return prefix + dateTime;
        }

        private DataTable GetRequestItemsTable()
        {
            if (ViewState["RequestItems"] != null)
            {
                DataTable existing = (DataTable)ViewState["RequestItems"];

                // Self-heal: ensure SizeID column exists (for old ViewState)
                if (!existing.Columns.Contains("SizeID"))
                {
                    existing.Columns.Add("SizeID", typeof(int));
                    foreach (DataRow r in existing.Rows)
                        r["SizeID"] = DBNull.Value;
                }
                return existing;
            }

            DataTable dt = new DataTable();
            dt.Columns.Add("SizeID", typeof(int));          // real DB column
            dt.Columns.Add("ItemCode", typeof(string));     // display only
            dt.Columns.Add("ItemName", typeof(string));
            dt.Columns.Add("RequestedQuantity", typeof(int));
            return dt;
        }

        private void BindRequestGrid()
        {
            DataTable dt = GetRequestItemsTable();
            gvRequestItems.DataSource = dt;
            gvRequestItems.DataBind();
        }

        private void LoadRequestItemsFromViewState()
        {
            BindRequestGrid();
        }

        private DataTable GetData(string connectionString, string query, Dictionary<string, object> parameters = null)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    if (parameters != null)
                    {
                        foreach (var param in parameters)
                        {
                            cmd.Parameters.AddWithValue(param.Key, param.Value ?? DBNull.Value);
                        }
                    }
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }
            return dt;
        }

        #endregion
    }
}