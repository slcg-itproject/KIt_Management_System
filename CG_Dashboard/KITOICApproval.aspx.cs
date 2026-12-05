using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CG_Dashboard
{
    public partial class KITOICApproval : System.Web.UI.Page
    {
        string strcon = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["NIC_Number"] == null)
            {
                Response.Redirect("UserLogin.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadRequestList();
                pnlDetails.Visible = false;
                pnlNoSelection.Visible = true;
                pnlPrint.Visible = false;

                string requestID = Request.QueryString["RequestID"];
                if (string.IsNullOrEmpty(requestID))
                    requestID = Session["UniformRequestID"]?.ToString();

                if (!string.IsNullOrEmpty(requestID))
                {
                    ViewState["SelectedRequestID"] = requestID;
                    LoadRequestDetails(requestID);
                }
            }
        }

        // ============================================================
        // LEFT: Load requests
        // ============================================================
        private void LoadRequestList()
        {
            try
            {
                string query = @"
                    SELECT 
                        r.RequestID,
                        r.NICNumber,
                        r.FullName,
                        r.RankRate,
                        r.RequestDate,
                        r.RequestStatus,
                        ISNULL(SUM(CASE WHEN ISNULL(s.TotalStock,0)+ISNULL(rs.ReusableStock,0) >= ISNULL(i.KIT_ApprovedQuantity,0)
                                     THEN 1 ELSE 0 END), 0) AS ItemsInStock,
                        ISNULL(SUM(CASE WHEN ISNULL(s.TotalStock,0)+ISNULL(rs.ReusableStock,0) < ISNULL(i.KIT_ApprovedQuantity,0)
                                     THEN 1 ELSE 0 END), 0) AS ItemsShort,
                        COUNT(i.RequestItemID) AS TotalItems
                    FROM Uniform_Request r
                    INNER JOIN Uniform_Request_Items i ON r.RequestID = i.RequestID
                    LEFT JOIN (
                        SELECT ItemCode, SUM(Quantity) AS TotalStock
                        FROM Stock GROUP BY ItemCode
                    ) s ON i.ItemCode = s.ItemCode
                    LEFT JOIN (SELECT SizeID,SUM(AvailableQuantity) AS ReusableStock
                               FROM dbo.Uniform_Reusable_Stock GROUP BY SizeID) rs ON rs.SizeID=i.SizeID
                    WHERE r.RequestStatus IN ('Wait for Kit Officer Approval','KIT_Approved')
                    GROUP BY r.RequestID, r.NICNumber, r.FullName, r.RankRate, r.RequestDate, r.RequestStatus
                    ORDER BY r.RequestDate DESC";

                DataTable dt = GetData(query);
                dt.Columns.Add("AvailabilityCode", typeof(string));
                dt.Columns.Add("AvailabilitySummary", typeof(string));

                foreach (DataRow row in dt.Rows)
                {
                    string status = row["RequestStatus"].ToString();
                    int total = Convert.ToInt32(row["TotalItems"]);
                    int inStock = Convert.ToInt32(row["ItemsInStock"]);

                    if (status == "KIT_Approved")
                    {
                        row["AvailabilityCode"] = "PRINT";
                        row["AvailabilitySummary"] = "Awaiting print";
                    }
                    else if (inStock == total)
                    {
                        row["AvailabilityCode"] = "OK";
                        row["AvailabilitySummary"] = "All " + total + " in stock";
                    }
                    else if (inStock == 0)
                    {
                        row["AvailabilityCode"] = "NONE";
                        row["AvailabilitySummary"] = "0 / " + total + " in stock";
                    }
                    else
                    {
                        row["AvailabilityCode"] = "PARTIAL";
                        row["AvailabilitySummary"] = inStock + " / " + total + " in stock";
                    }
                }

                gvRequests.DataSource = dt;
                gvRequests.DataBind();
                reqCount.InnerText = dt.Rows.Count.ToString();
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading requests: " + ex.Message, "danger");
                System.Diagnostics.Debug.WriteLine(ex.Message);
            }
        }

        protected void gvRequests_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                DataRowView drv = (DataRowView)e.Row.DataItem;
                string code = drv["AvailabilityCode"]?.ToString() ?? "";
                string cssClass = GetRowCssClass(code);

                string selectedId = ViewState["SelectedRequestID"] as string;
                if (!string.IsNullOrEmpty(selectedId) &&
                    drv["RequestID"].ToString() == selectedId)
                {
                    cssClass += " selected-row";
                }

                e.Row.CssClass = cssClass;
            }
        }

        public string GetRowCssClass(string code)
        {
            switch (code)
            {
                case "OK": return "stock-ok";
                case "PARTIAL": return "stock-partial";
                case "NONE": return "stock-none";
                case "PRINT": return "print-pending";
                default: return "";
            }
        }

        // ============================================================
        // Select a request
        // ============================================================
        protected void gvRequests_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "SelectRequest")
            {
                int index = Convert.ToInt32(e.CommandArgument);
                string requestID = gvRequests.DataKeys[index].Value.ToString();
                ViewState["SelectedRequestID"] = requestID;
                LoadRequestDetails(requestID);
                pnlPrint.Visible = false;
            }
        }

        private void LoadRequestDetails(string requestID)
        {
            try
            {
                string headerQ = @"
                    SELECT RequestID, NICNumber, FullName, RankRate, [Base], Station,
                           DivisionalOfficerName, RequestDate, RequestStatus
                    FROM Uniform_Request WHERE RequestID = @RequestID";
                DataTable dtH = GetData(headerQ, new Dictionary<string, object> { { "@RequestID", requestID } });
                if (dtH.Rows.Count == 0) { ShowMessage("Request not found.", "danger"); return; }

                DataRow r = dtH.Rows[0];
                lblRequestID.Text = r["RequestID"].ToString();
                lblNIC.Text = r["NICNumber"].ToString();
                lblFullName.Text = r["FullName"].ToString();
                lblRank.Text = r["RankRate"].ToString();
                lblBase.Text = r["Base"].ToString();
                lblStation.Text = r["Station"].ToString();
                lblDO.Text = r["DivisionalOfficerName"].ToString();
                lblRequestDate.Text = Convert.ToDateTime(r["RequestDate"]).ToString("dd/MM/yyyy HH:mm");
                lblStatus.Text = r["RequestStatus"].ToString();
                lblStatus.CssClass = "status-badge badge-" + r["RequestStatus"].ToString().Replace(" ", "");

                string itemsQ = @"
                    SELECT 
                        i.SizeID,
                        i.ItemCode,
                        i.ItemName,
                        i.RequestedQuantity,
                        ISNULL(i.DO_RecommendedQuantity, i.RequestedQuantity) AS DO_RecommendedQuantity,
                        ISNULL(i.KIT_ApprovedQuantity, 0) AS KIT_ApprovedQuantity,
                        ISNULL(s.TotalStock, 0) AS AvailableStock,
                        ISNULL(rs.ReusableStock,0) AS ReusableStock,
                        ISNULL(src.ReusableQuantity,0) AS ProposedReusedQuantity,
                        ISNULL(src.NewQuantity,ISNULL(i.KIT_ApprovedQuantity,0)) AS ProposedNewQuantity,
                        i.Status AS ItemStatus
                    FROM Uniform_Request_Items i
                    LEFT JOIN (
                        SELECT ItemCode, SUM(Quantity) AS TotalStock
                        FROM Stock GROUP BY ItemCode
                    ) s ON i.ItemCode = s.ItemCode
                    LEFT JOIN (SELECT SizeID,SUM(AvailableQuantity) AS ReusableStock
                               FROM dbo.Uniform_Reusable_Stock GROUP BY SizeID) rs ON rs.SizeID=i.SizeID
                    LEFT JOIN dbo.Uniform_Stock_Source_Issue_Details src
                      ON src.RequestID=i.RequestID AND src.SizeID=i.SizeID
                    WHERE i.RequestID = @RequestID
                    ORDER BY i.ItemName";
                DataTable dtItems = GetData(itemsQ, new Dictionary<string, object> { { "@RequestID", requestID } });

                dtItems.Columns.Add("SuggestedApproveQty", typeof(int));
                dtItems.Columns.Add("SuggestedReusedQty", typeof(int));
                foreach (DataRow row in dtItems.Rows)
                {
                    int kitQty = Convert.ToInt32(row["KIT_ApprovedQuantity"]);
                    int stock = Convert.ToInt32(row["AvailableStock"]);
                    int proposedReused = Convert.ToInt32(row["ProposedReusedQuantity"]);
                    int availableReused = Convert.ToInt32(row["ReusableStock"]);
                    int proposedNew = Convert.ToInt32(row["ProposedNewQuantity"]);
                    int suggested = Math.Min(kitQty, Math.Min(stock, proposedNew) + Math.Min(availableReused, proposedReused));
                    row["SuggestedApproveQty"] = suggested;
                    row["SuggestedReusedQty"] = Math.Min(Math.Min(availableReused, proposedReused), suggested);
                }

                gvItems.DataSource = dtItems;
                gvItems.DataBind();

                pnlDetails.Visible = true;
                pnlNoSelection.Visible = false;
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading details: " + ex.Message, "danger");
            }
        }

        protected void gvItems_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                DataRowView drv = (DataRowView)e.Row.DataItem;
                int kitQty = Convert.ToInt32(drv["KIT_ApprovedQuantity"]);
                int stock = Convert.ToInt32(drv["AvailableStock"]);
                int reused = Convert.ToInt32(drv["ReusableStock"]);
                int proposedReused = Convert.ToInt32(drv["ProposedReusedQuantity"]);

                Label lblItemStatus = (Label)e.Row.FindControl("lblItemStatus");
                TextBox txtApproveQty = (TextBox)e.Row.FindControl("txtApproveQty");
                TextBox txtApproveReused = (TextBox)e.Row.FindControl("txtApproveReusedQty");

                if (stock + Math.Min(reused, proposedReused) == 0)
                {
                    e.Row.CssClass = "item-short";
                    lblItemStatus.Text = "<span class='text-danger fw-bold'>Out of stock</span>";
                    if (txtApproveQty != null) { txtApproveQty.Text = "0"; txtApproveQty.Enabled = false; }
                    if (txtApproveReused != null) txtApproveReused.Enabled = false;
                }
                else if (stock + Math.Min(reused, proposedReused) < kitQty)
                {
                    e.Row.CssClass = "item-short";
                    lblItemStatus.Text = "<span class='text-warning fw-bold'>Only " + (stock + Math.Min(reused, proposedReused)) + " available</span>";
                }
                else
                {
                    e.Row.CssClass = "item-ok";
                    lblItemStatus.Text = "<span class='text-success'>You may reduce qty (max " + kitQty + ")</span>";
                }
            }
        }

        // ============================================================
        // APPROVE & PRINT — stock deducted ONCE, only when status = Wait for KIT Approval
        // ============================================================
        protected void btnApprove_Click(object sender, EventArgs e)
        {
            if (!AccessControlService.HasActions(Request.RawUrl)) { Response.Redirect("~/AccessDenied.aspx"); return; }
            try
            {
                string requestID = lblRequestID.Text;
                if (string.IsNullOrEmpty(requestID))
                {
                    ShowMessage("Please select a request first.", "warning");
                    return;
                }

                // GUARD 1: pre-check status
                string currentStatus = "";
                using (SqlConnection con = new SqlConnection(strcon))
                using (SqlCommand cmd = new SqlCommand("SELECT RequestStatus FROM Uniform_Request WHERE RequestID=@ID", con))
                {
                    cmd.Parameters.AddWithValue("@ID", requestID);
                    con.Open();
                    currentStatus = cmd.ExecuteScalar()?.ToString() ?? "";
                }

                if (currentStatus != "Wait for Kit Officer Approval")
                {
                    ShowMessage("This request has already been approved (status: " + currentStatus + "). Stock will not be deducted again.", "warning");

                    if (currentStatus == "KIT_Approved" || currentStatus == "Issued")
                    {
                        string existingRef = "";
                        using (SqlConnection con = new SqlConnection(strcon))
                        using (SqlCommand cmd = new SqlCommand(
                            "SELECT TOP 1 IssueReferenceID FROM Uniform_Issue WHERE RequestID=@ID ORDER BY IssueDate DESC", con))
                        {
                            cmd.Parameters.AddWithValue("@ID", requestID);
                            con.Open();
                            existingRef = cmd.ExecuteScalar()?.ToString() ?? "";
                        }
                        if (!string.IsNullOrEmpty(existingRef))
                        {
                            Session["PrintIssueRef"] = existingRef;
                            Session["PrintRequestID"] = requestID;
                            LoadPrintArea(existingRef, requestID);
                            pnlPrint.Visible = true;
                            pnlDetails.Visible = false;
                        }
                    }
                    return;
                }

                string currentUserNIC = Truncate(Session["NIC_Number"]?.ToString() ?? "", 50);
                string currentUserName = Truncate(Session["Name_with_Initials"]?.ToString() ?? currentUserNIC, 200);
                string remarks = txtRemarks.Text.Trim();

                var approvedItems = new List<ApprovedItem>();
                var errors = new List<string>();

                foreach (GridViewRow row in gvItems.Rows)
                {
                    HiddenField hfSizeID = (HiddenField)row.FindControl("hfSizeID");
                    Label lblItemCode = (Label)row.FindControl("lblItemCode");
                    TextBox txtQty = (TextBox)row.FindControl("txtApproveQty");
                    TextBox txtReused = (TextBox)row.FindControl("txtApproveReusedQty");

                    int sizeId = 0;
                    int.TryParse(hfSizeID?.Value, out sizeId);
                    string itemCode = lblItemCode?.Text ?? "";
                    string itemName = row.Cells[1].Text;
                    int kitProposed = int.Parse(row.Cells[4].Text);
                    int stock = int.Parse(row.Cells[5].Text);
                    int reusedStock = int.Parse(row.Cells[6].Text);
                    int proposedReused = int.Parse(row.Cells[7].Text);

                    int approveQty = 0;
                    if (!int.TryParse(txtQty?.Text, out approveQty))
                    { errors.Add(itemName + ": invalid approved quantity"); continue; }
                    int reusedQty;
                    if (!int.TryParse(txtReused?.Text, out reusedQty))
                    { errors.Add(itemName + ": invalid reused quantity"); continue; }

                    if (sizeId == 0) { errors.Add(itemName + ": missing SizeID"); continue; }
                    if (approveQty < 0) { errors.Add(itemName + ": cannot be negative"); continue; }
                    if (approveQty > kitProposed)
                    {
                        errors.Add(itemName + ": approve qty (" + approveQty +
                                   ") exceeds clerk's proposed qty (" + kitProposed + ")");
                        continue;
                    }
                    if (reusedQty < 0 || reusedQty > proposedReused || reusedQty > reusedStock || reusedQty > approveQty)
                    {
                        errors.Add(itemName + ": invalid reused quantity or insufficient reusable stock");
                        continue;
                    }
                    if (approveQty - reusedQty > stock || approveQty - reusedQty > kitProposed - proposedReused)
                    {
                        errors.Add(itemName + ": new quantity exceeds available or proposed new stock");
                        continue;
                    }

                    if (approveQty > 0)
                    {
                        approvedItems.Add(new ApprovedItem
                        {
                            SizeID = sizeId,
                            ItemCode = itemCode,
                            ItemName = itemName,
                            ApprovedQty = approveQty
                            ,ReusedQty = reusedQty
                        });
                    }
                }

                if (errors.Count > 0)
                {
                    ShowMessage("Please fix:<br/>" + string.Join("<br/>", errors), "danger");
                    return;
                }

                if (approvedItems.Count == 0)
                {
                    ShowMessage("Please enter an approve qty for at least one item.", "warning");
                    return;
                }

                string issueRef;

                using (SqlConnection conn = new SqlConnection(strcon))
                {
                    conn.Open();
                    SqlTransaction tx = conn.BeginTransaction();

                    try
                    {
                        // GUARD 2: re-check inside transaction
                        string statusCheck = "";
                        using (SqlCommand cmd = new SqlCommand(
                            "SELECT RequestStatus FROM Uniform_Request WITH (UPDLOCK) WHERE RequestID=@ID", conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@ID", requestID);
                            statusCheck = cmd.ExecuteScalar()?.ToString() ?? "";
                        }
                        if (statusCheck != "Wait for Kit Officer Approval")
                        {
                            tx.Rollback();
                            ShowMessage("Request status changed to '" + statusCheck + "'. Stock not deducted.", "warning");
                            return;
                        }

                        string getIssueRef = @"SELECT TOP 1 IssueReferenceID FROM Uniform_Issue 
                                               WHERE RequestID = @RequestID 
                                               ORDER BY IssueDate DESC";
                        object existingRef;
                        using (SqlCommand cmd = new SqlCommand(getIssueRef, conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@RequestID", requestID);
                            existingRef = cmd.ExecuteScalar();
                        }

                        if (existingRef == null || existingRef == DBNull.Value)
                        {
                            issueRef = "ISS" + DateTime.Now.ToString("yyyyMMddHHmmssfff");
                            string insHdr = @"
                                INSERT INTO Uniform_Issue (
                                    IssueReferenceID, RequestID, NICNumber, OfficialNo, FullName, RankRate,
                                    [Base], Station, IssueDate, IssuedBy_NIC, IssuedByName,
                                    IssueStatus, CreatedBy, CreatedDate
                                )
                                SELECT 
                                    @IssueRef, @RequestID, NICNumber, OfficialNo, FullName, RankRate,
                                    [Base], Station, GETDATE(), @IssuedBy, @IssuedByName,
                                    'Approved', @IssuedBy, GETDATE()
                                FROM Uniform_Request WHERE RequestID = @RequestID";
                            using (SqlCommand cmd = new SqlCommand(insHdr, conn, tx))
                            {
                                cmd.Parameters.AddWithValue("@IssueRef", issueRef);
                                cmd.Parameters.AddWithValue("@RequestID", requestID);
                                cmd.Parameters.AddWithValue("@IssuedBy", currentUserNIC);
                                cmd.Parameters.AddWithValue("@IssuedByName", currentUserName);
                                cmd.ExecuteNonQuery();
                            }
                        }
                        else
                        {
                            issueRef = existingRef.ToString();
                        }

                        // Only place where stock is deducted
                        foreach (var item in approvedItems)
                        {
                            if (item.ApprovedQty - item.ReusedQty > 0)
                            using (SqlCommand sp = new SqlCommand("sp_DeductStockFIFO", conn, tx))
                            {
                                sp.CommandType = CommandType.StoredProcedure;
                                sp.Parameters.AddWithValue("@SizeID", item.SizeID);
                                sp.Parameters.AddWithValue("@Qty", item.ApprovedQty - item.ReusedQty);
                                sp.Parameters.AddWithValue("@PerformedBy", currentUserNIC);
                                sp.ExecuteNonQuery();
                            }

                            int remainingReused = item.ReusedQty;
                            if (remainingReused > 0)
                            {
                                var lots = new DataTable();
                                using (var lockLots = new SqlCommand(@"SELECT ReusableStockID,AvailableQuantity
FROM dbo.Uniform_Reusable_Stock WITH (UPDLOCK,HOLDLOCK)
WHERE SizeID=@size AND AvailableQuantity>0 ORDER BY ReceivedDate,ReusableStockID", conn, tx))
                                using (var adapter = new SqlDataAdapter(lockLots))
                                {
                                    lockLots.Parameters.AddWithValue("@size", item.SizeID);
                                    adapter.Fill(lots);
                                }
                                foreach (DataRow lot in lots.Rows)
                                {
                                    if (remainingReused == 0) break;
                                    int use = Math.Min(remainingReused, Convert.ToInt32(lot["AvailableQuantity"]));
                                    long stockId = Convert.ToInt64(lot["ReusableStockID"]);
                                    using (var deduct = new SqlCommand(@"UPDATE dbo.Uniform_Reusable_Stock
SET AvailableQuantity=AvailableQuantity-@q
WHERE ReusableStockID=@stock AND AvailableQuantity>=@q;
IF @@ROWCOUNT<>1 THROW 51000, 'Reusable stock changed', 1;
INSERT dbo.Uniform_Reusable_Stock_Transactions
(ReusableStockID,QuantityDelta,TransactionType,SourceReference,PerformedBy)
VALUES (@stock,-@q,'Issue',@source,@nic)", conn, tx))
                                    {
                                        deduct.Parameters.AddWithValue("@q", use);
                                        deduct.Parameters.AddWithValue("@stock", stockId);
                                        deduct.Parameters.AddWithValue("@source", issueRef + ":" + item.SizeID);
                                        deduct.Parameters.AddWithValue("@nic", currentUserNIC);
                                        deduct.ExecuteNonQuery();
                                    }
                                    remainingReused -= use;
                                }
                                if (remainingReused != 0) throw new InvalidOperationException("Reusable stock changed. Reload the request.");
                            }

                            using (var source = new SqlCommand(@"UPDATE dbo.Uniform_Stock_Source_Issue_Details
SET NewQuantity=@new,ReusableQuantity=@reused,Fulfilled=1,
IssueReferenceID=@issue,FulfilledBy=@nic,FulfilledDate=SYSUTCDATETIME()
WHERE RequestID=@request AND SizeID=@size AND Fulfilled=0", conn, tx))
                            {
                                source.Parameters.AddWithValue("@new", item.ApprovedQty - item.ReusedQty);
                                source.Parameters.AddWithValue("@reused", item.ReusedQty);
                                source.Parameters.AddWithValue("@issue", issueRef);
                                source.Parameters.AddWithValue("@nic", currentUserNIC);
                                source.Parameters.AddWithValue("@request", requestID);
                                source.Parameters.AddWithValue("@size", item.SizeID);
                                if (source.ExecuteNonQuery() == 0)
                                {
                                    source.CommandText = @"INSERT dbo.Uniform_Stock_Source_Issue_Details
(RequestID,IssueReferenceID,SizeID,NewQuantity,ReusableQuantity,Fulfilled,SelectedBy,FulfilledBy,FulfilledDate)
VALUES (@request,@issue,@size,@new,@reused,1,@nic,@nic,SYSUTCDATETIME())";
                                    source.ExecuteNonQuery();
                                }
                            }

                            string updItem = @"
                                UPDATE Uniform_Request_Items 
                                SET KIT_ApprovedQuantity = @Qty,
                                    FinalIssuedQuantity = @Qty,
                                    Status = 'KIT_Approved',
                                    ModifiedBy = @User,
                                    ModifiedDate = GETDATE()
                                WHERE RequestID = @RequestID AND SizeID = @SizeID";
                            using (SqlCommand cmd = new SqlCommand(updItem, conn, tx))
                            {
                                cmd.Parameters.AddWithValue("@Qty", item.ApprovedQty);
                                cmd.Parameters.AddWithValue("@RequestID", requestID);
                                cmd.Parameters.AddWithValue("@SizeID", item.SizeID);
                                cmd.Parameters.AddWithValue("@User", currentUserNIC);
                                cmd.ExecuteNonQuery();
                            }

                            string syncIssue = @"
                                UPDATE Uniform_Issue_Items 
                                SET IssuedQuantity = @Qty
                                WHERE IssueReferenceID = @IssueRef AND SizeID = @SizeID";
                            using (SqlCommand cmd = new SqlCommand(syncIssue, conn, tx))
                            {
                                cmd.Parameters.AddWithValue("@Qty", item.ApprovedQty);
                                cmd.Parameters.AddWithValue("@IssueRef", issueRef);
                                cmd.Parameters.AddWithValue("@SizeID", item.SizeID);
                                int updated = cmd.ExecuteNonQuery();

                                if (updated == 0)
                                {
                                    decimal unitPrice = 0;
                                    string priceQ = @"SELECT TOP 1 Price FROM Stock WHERE ItemCode=@Code ORDER BY StockID DESC";
                                    using (SqlCommand c2 = new SqlCommand(priceQ, conn, tx))
                                    {
                                        c2.Parameters.AddWithValue("@Code", item.ItemCode);
                                        object val = c2.ExecuteScalar();
                                        if (val != null && val != DBNull.Value) unitPrice = Convert.ToDecimal(val);
                                    }

                                    string insItem = @"
                                        INSERT INTO Uniform_Issue_Items (
                                            IssueReferenceID, SizeID, ItemName, IssuedQuantity,
                                            UnitPrice, TotalPrice, Remarks, CreatedBy, CreatedDate
                                        ) VALUES (
                                            @IssueRef, @SizeID, @ItemName, @Qty,
                                            @UnitPrice, @TotalPrice, @Remarks, @CreatedBy, GETDATE()
                                        )";
                                    using (SqlCommand c3 = new SqlCommand(insItem, conn, tx))
                                    {
                                        c3.Parameters.AddWithValue("@IssueRef", issueRef);
                                        c3.Parameters.AddWithValue("@SizeID", item.SizeID);
                                        c3.Parameters.AddWithValue("@ItemName", Truncate(item.ItemName, 200));
                                        c3.Parameters.AddWithValue("@Qty", item.ApprovedQty);
                                        c3.Parameters.AddWithValue("@UnitPrice", unitPrice);
                                        c3.Parameters.AddWithValue("@TotalPrice", unitPrice * item.ApprovedQty);
                                        c3.Parameters.AddWithValue("@Remarks", string.IsNullOrEmpty(remarks) ? (object)DBNull.Value : (object)Truncate(remarks, 500));
                                        c3.Parameters.AddWithValue("@CreatedBy", currentUserNIC);
                                        c3.ExecuteNonQuery();
                                    }
                                }
                            }
                        }

                        // Zero out unapproved items
                        string zeroUnapproved = @"
                            UPDATE Uniform_Request_Items 
                            SET KIT_ApprovedQuantity = 0,
                                FinalIssuedQuantity = 0,
                                Status = 'KIT_Approved',
                                ModifiedBy = @User,
                                ModifiedDate = GETDATE()
                            WHERE RequestID = @RequestID 
                              AND SizeID NOT IN (" +
                                string.Join(",", approvedItems.ConvertAll(i => i.SizeID.ToString())) + @")";
                        using (SqlCommand cmd = new SqlCommand(zeroUnapproved, conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@RequestID", requestID);
                            cmd.Parameters.AddWithValue("@User", currentUserNIC);
                            cmd.ExecuteNonQuery();
                        }

                        string updReq = @"
                            UPDATE Uniform_Request 
                            SET RequestStatus = 'KIT_Approved',
                                KITOIC_ApprovalDate = GETDATE(),
                                ModifiedBy = @User,
                                ModifiedDate = GETDATE()
                            WHERE RequestID = @RequestID";
                        using (SqlCommand cmd = new SqlCommand(updReq, conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@User", currentUserNIC);
                            cmd.Parameters.AddWithValue("@RequestID", requestID);
                            cmd.ExecuteNonQuery();
                        }

                        string updIssue = @"
                            UPDATE Uniform_Issue 
                            SET IssueStatus = 'Approved',
                                ConfirmedBy_NIC = @User,
                                ConfirmedByName = @UserName,
                                ConfirmedDate = GETDATE(),
                                ModifiedBy = @User,
                                ModifiedDate = GETDATE()
                            WHERE RequestID = @RequestID";
                        using (SqlCommand cmd = new SqlCommand(updIssue, conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@User", currentUserNIC);
                            cmd.Parameters.AddWithValue("@UserName", currentUserName);
                            cmd.Parameters.AddWithValue("@RequestID", requestID);
                            cmd.ExecuteNonQuery();
                        }

                        // Mark KIT_Approval pending inbox rows processed
                        string updInbox = @"
                            UPDATE INBOX SET MSG_Status = 'Processed'
                            WHERE MSG_RefID = @RequestID AND MSG_Type = 'KIT_Approval'";
                        using (SqlCommand cmd = new SqlCommand(updInbox, conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@RequestID", requestID);
                            cmd.ExecuteNonQuery();
                        }

                        string audit = @"
                            INSERT INTO AuditLog (ActionType, TableName, RecordID, NewValue, PerformedBy, PerformedDate)
                            VALUES ('KIT_APPROVE','Uniform_Request',@Ref,@Val,@User,GETDATE())";
                        using (SqlCommand cmd = new SqlCommand(audit, conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@Ref", requestID);
                            cmd.Parameters.AddWithValue("@Val",
                                Truncate("KIT Officer " + currentUserName + " approved " + approvedItems.Count +
                                         " item(s). Stock deducted once. Awaiting print confirmation.", 4000));
                            cmd.Parameters.AddWithValue("@User", currentUserNIC);
                            cmd.ExecuteNonQuery();
                        }

                        tx.Commit();

                        Session["PrintIssueRef"] = issueRef;
                        Session["PrintRequestID"] = requestID;
                        LoadPrintArea(issueRef, requestID);

                        pnlPrint.Visible = true;
                        pnlDetails.Visible = false;

                        ShowMessage("Request " + requestID + " approved. Stock deducted. Please print and confirm.", "success");

                        LoadRequestList();
                    }
                    catch (Exception ex)
                    {
                        tx.Rollback();
                        ShowMessage("Error approving: " + ex.Message, "danger");
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error: " + ex.Message, "danger");
            }
        }

        // ============================================================
        // PRINT AREA loader
        // ============================================================
        private void LoadPrintArea(string issueRef, string requestID)
        {
            try
            {
                string q = @"
                    SELECT 
                        ui.IssueReferenceID, ui.RequestID, ui.NICNumber, ui.FullName, ui.RankRate,
                        ui.[Base], ui.Station, ui.IssueDate, ui.ConfirmedDate, ui.IssuedByName,
                        ur.DivisionalOfficerName, ur.SubjectClerk_Name, ur.KITOIC_Name
                    FROM Uniform_Issue ui
                    INNER JOIN Uniform_Request ur ON ui.RequestID = ur.RequestID
                    WHERE ui.IssueReferenceID = @IssueRef";
                DataTable dt = GetData(q, new Dictionary<string, object> { { "@IssueRef", issueRef } });
                if (dt.Rows.Count == 0) return;

                DataRow r = dt.Rows[0];
                lblPrintIssueRef.Text = r["IssueReferenceID"].ToString();
                lblPrintRequestID.Text = r["RequestID"].ToString();
                lblPrintIssueDate.Text = Convert.ToDateTime(r["IssueDate"]).ToString("dd/MM/yyyy HH:mm");
                lblPrintApprovedDate.Text = r["ConfirmedDate"] != DBNull.Value
                    ? Convert.ToDateTime(r["ConfirmedDate"]).ToString("dd/MM/yyyy HH:mm")
                    : "-";
                lblPrintFullName.Text = r["FullName"].ToString();
                lblPrintNIC.Text = r["NICNumber"].ToString();
                lblPrintRank.Text = r["RankRate"].ToString();
                lblPrintBase.Text = r["Base"].ToString();
                lblPrintStation.Text = r["Station"].ToString();
                lblPrintDO.Text = r["DivisionalOfficerName"].ToString();
                lblPrintClerk.Text = r["SubjectClerk_Name"].ToString();
                lblPrintKIT.Text = r["KITOIC_Name"].ToString();

                string itemsQ = @"
                    SELECT ItemCode, ItemName, IssuedQuantity, UnitPrice, TotalPrice
                    FROM Uniform_Issue_Items
                    WHERE IssueReferenceID = @IssueRef AND IssuedQuantity > 0
                    ORDER BY ItemName";
                DataTable dtItems = GetData(itemsQ, new Dictionary<string, object> { { "@IssueRef", issueRef } });

                gvPrintItems.DataSource = dtItems;
                gvPrintItems.DataBind();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("LoadPrintArea: " + ex.Message);
            }
        }

        // ============================================================
        // PRINT CONFIRMED — NO STOCK DEDUCTION — closes all pending INBOX rows
        // ============================================================
        protected void btnConfirmPrinted_Click(object sender, EventArgs e)
        {
            try
            {
                string issueRef = Session["PrintIssueRef"]?.ToString();
                string requestID = Session["PrintRequestID"]?.ToString();

                if (string.IsNullOrEmpty(issueRef) || string.IsNullOrEmpty(requestID))
                {
                    ShowMessage("Print session expired. Please open the request again.", "warning");
                    return;
                }

                string currentUserNIC = Truncate(Session["NIC_Number"]?.ToString() ?? "", 50);

                using (SqlConnection conn = new SqlConnection(strcon))
                {
                    conn.Open();
                    SqlTransaction tx = conn.BeginTransaction();

                    try
                    {
                        // Update statuses — NO stock changes
                        string updReq = @"
                            UPDATE Uniform_Request 
                            SET RequestStatus = 'Issued',
                                ModifiedBy = @User,
                                ModifiedDate = GETDATE()
                            WHERE RequestID = @RequestID";
                        using (SqlCommand cmd = new SqlCommand(updReq, conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@User", currentUserNIC);
                            cmd.Parameters.AddWithValue("@RequestID", requestID);
                            cmd.ExecuteNonQuery();
                        }

                        string updItems = @"
                            UPDATE Uniform_Request_Items 
                            SET Status = 'Issued',
                                ModifiedBy = @User,
                                ModifiedDate = GETDATE()
                            WHERE RequestID = @RequestID AND Status = 'KIT_Approved'";
                        using (SqlCommand cmd = new SqlCommand(updItems, conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@User", currentUserNIC);
                            cmd.Parameters.AddWithValue("@RequestID", requestID);
                            cmd.ExecuteNonQuery();
                        }

                        string updIssue = @"
                            UPDATE Uniform_Issue 
                            SET IssueStatus = 'Issued',
                                ModifiedBy = @User,
                                ModifiedDate = GETDATE()
                            WHERE IssueReferenceID = @IssueRef";
                        using (SqlCommand cmd = new SqlCommand(updIssue, conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@User", currentUserNIC);
                            cmd.Parameters.AddWithValue("@IssueRef", issueRef);
                            cmd.ExecuteNonQuery();
                        }

                        // Mark ALL pending INBOX rows for this request AND this issue as processed
                        string updInbox = @"
                            UPDATE INBOX SET MSG_Status = 'Processed'
                            WHERE LOWER(MSG_Status) = 'pending'
                              AND (MSG_RefID = @RequestID OR MSG_RefID = @IssueRef)";
                        using (SqlCommand cmd = new SqlCommand(updInbox, conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@RequestID", requestID);
                            cmd.Parameters.AddWithValue("@IssueRef", issueRef);
                            cmd.ExecuteNonQuery();
                        }

                        // Informational notification — inserted already Processed so it never appears as pending
                        string notif = @"
                            INSERT INTO INBOX (MSG_RefID, MSG_Type, Certified_officer_ID, MSG_Status)
                            VALUES (@Ref, 'Issued', @Officer, 'Processed')";
                        string officerNic;
                        using (SqlCommand cmd = new SqlCommand("SELECT NICNumber FROM Uniform_Request WHERE RequestID=@ID", conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@ID", requestID);
                            officerNic = cmd.ExecuteScalar()?.ToString() ?? "";
                        }
                        using (SqlCommand cmd = new SqlCommand(notif, conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@Ref", requestID);
                            cmd.Parameters.AddWithValue("@Officer", officerNic);
                            cmd.ExecuteNonQuery();
                        }

                        string audit = @"
                            INSERT INTO AuditLog (ActionType, TableName, RecordID, NewValue, PerformedBy, PerformedDate)
                            VALUES ('PRINT_CONFIRMED','Uniform_Request',@Ref,@Val,@User,GETDATE())";
                        using (SqlCommand cmd = new SqlCommand(audit, conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@Ref", requestID);
                            cmd.Parameters.AddWithValue("@Val", "Print confirmed. Request marked as Issued. No stock change.");
                            cmd.Parameters.AddWithValue("@User", currentUserNIC);
                            cmd.ExecuteNonQuery();
                        }

                        tx.Commit();

                        Session["PrintIssueRef"] = null;
                        Session["PrintRequestID"] = null;

                        pnlPrint.Visible = false;
                        pnlDetails.Visible = false;
                        pnlNoSelection.Visible = true;

                        LoadRequestList();
                        ShowMessage("Print confirmed. Request " + requestID + " marked as Issued.", "success");
                    }
                    catch (Exception ex)
                    {
                        tx.Rollback();
                        ShowMessage("Error confirming print: " + ex.Message, "danger");
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error: " + ex.Message, "danger");
            }
        }

        // ============================================================
        // CANCEL PRINT
        // ============================================================
        protected void btnCancelPrint_Click(object sender, EventArgs e)
        {
            pnlPrint.Visible = false;

            string requestID = Session["PrintRequestID"]?.ToString();
            if (!string.IsNullOrEmpty(requestID))
            {
                ViewState["SelectedRequestID"] = requestID;
                LoadRequestDetails(requestID);
            }
        }

        // ============================================================
        // REJECT
        // ============================================================
        protected void btnReject_Click(object sender, EventArgs e)
        {
            try
            {
                string requestID = lblRequestID.Text;
                string remarks = txtRemarks.Text.Trim();
                if (string.IsNullOrEmpty(remarks)) { ShowMessage("Provide a reason in remarks.", "warning"); return; }

                string currentUserNIC = Session["NIC_Number"].ToString();

                using (SqlConnection conn = new SqlConnection(strcon))
                {
                    conn.Open();
                    SqlTransaction tx = conn.BeginTransaction();
                    try
                    {
                        string q1 = @"UPDATE Uniform_Request 
                                      SET RequestStatus='KIT_Rejected', RejectionReason=@R,
                                          ModifiedBy=@U, ModifiedDate=GETDATE()
                                      WHERE RequestID=@ID";
                        using (SqlCommand cmd = new SqlCommand(q1, conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@ID", requestID);
                            cmd.Parameters.AddWithValue("@R", Truncate(remarks, 500));
                            cmd.Parameters.AddWithValue("@U", currentUserNIC);
                            cmd.ExecuteNonQuery();
                        }

                        string q2 = @"UPDATE Uniform_Request_Items SET Status='KIT_Rejected',
                                          ModifiedBy=@U, ModifiedDate=GETDATE()
                                      WHERE RequestID=@ID AND Status='Wait for Kit Officer Approval'";
                        using (SqlCommand cmd = new SqlCommand(q2, conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@ID", requestID);
                            cmd.Parameters.AddWithValue("@U", currentUserNIC);
                            cmd.ExecuteNonQuery();
                        }

                        string q3 = @"UPDATE INBOX SET MSG_Status='Processed'
                                      WHERE MSG_RefID=@ID AND MSG_Type='KIT_Approval'";
                        using (SqlCommand cmd = new SqlCommand(q3, conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@ID", requestID);
                            cmd.ExecuteNonQuery();
                        }

                        tx.Commit();

                        ShowMessage("Request " + requestID + " rejected. Stock not deducted.", "warning");
                        pnlDetails.Visible = false;
                        pnlNoSelection.Visible = true;
                        LoadRequestList();
                    }
                    catch (Exception ex)
                    {
                        tx.Rollback();
                        ShowMessage("Error rejecting: " + ex.Message, "danger");
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error: " + ex.Message, "danger");
            }
        }

        // ============================================================
        // HELPERS
        // ============================================================
        [Serializable]
        private class ApprovedItem
        {
            public int SizeID { get; set; }
            public string ItemCode { get; set; }
            public string ItemName { get; set; }
            public int ApprovedQty { get; set; }
            public int ReusedQty { get; set; }
        }

        private DataTable GetData(string query, Dictionary<string, object> parameters = null)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(strcon))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                if (parameters != null)
                    foreach (var p in parameters)
                        cmd.Parameters.AddWithValue(p.Key, p.Value ?? DBNull.Value);
                using (SqlDataAdapter da = new SqlDataAdapter(cmd)) da.Fill(dt);
            }
            return dt;
        }

        private void ShowMessage(string msg, string type)
        {
            lblMessage.Text = msg;
            pnlMessage.CssClass = "alert alert-" + type + " alert-dismissible fade show";
            pnlMessage.Visible = true;
        }

        private string Truncate(string value, int maxLength)
        {
            if (string.IsNullOrEmpty(value)) return "";
            return value.Length <= maxLength ? value : value.Substring(0, maxLength);
        }
    }
}
