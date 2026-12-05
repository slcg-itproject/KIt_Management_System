using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CG_Dashboard
{
    public partial class Uniform_Issue : System.Web.UI.Page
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
                LoadAuthorizationPersonnel();
                pnlDetails.Visible = false;
                pnlNoSelection.Visible = true;
            }
        }

        // ============================================================
        // LEFT: Load request list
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
                        ISNULL(SUM(CASE WHEN ISNULL(s.TotalStock,0)+ISNULL(rs.ReusableStock,0) >= 
                                          ISNULL(NULLIF(i.DO_RecommendedQuantity,0), i.RequestedQuantity)
                                     THEN 1 ELSE 0 END), 0) AS ItemsInStock,
                        ISNULL(SUM(CASE WHEN ISNULL(s.TotalStock,0)+ISNULL(rs.ReusableStock,0) < 
                                          ISNULL(NULLIF(i.DO_RecommendedQuantity,0), i.RequestedQuantity)
                                     THEN 1 ELSE 0 END), 0) AS ItemsShort,
                        COUNT(i.RequestItemID) AS TotalItems
                    FROM Uniform_Request r
                    INNER JOIN Uniform_Request_Items i ON r.RequestID = i.RequestID
                    LEFT JOIN (
                        SELECT ItemCode, SUM(Quantity) AS TotalStock
                        FROM Stock
                        GROUP BY ItemCode
                    ) s ON i.ItemCode = s.ItemCode
                    LEFT JOIN (SELECT SizeID,SUM(AvailableQuantity) AS ReusableStock
                               FROM dbo.Uniform_Reusable_Stock GROUP BY SizeID) rs ON rs.SizeID=i.SizeID
                    WHERE r.RequestStatus IN ('Pending','DO_Recommended')
                    GROUP BY r.RequestID, r.NICNumber, r.FullName, r.RankRate, r.RequestDate, r.RequestStatus
                    ORDER BY r.RequestDate DESC";

                DataTable dt = GetData(query);

                dt.Columns.Add("AvailabilityCode", typeof(string));
                dt.Columns.Add("AvailabilitySummary", typeof(string));

                foreach (DataRow row in dt.Rows)
                {
                    int total = Convert.ToInt32(row["TotalItems"]);
                    int inStock = Convert.ToInt32(row["ItemsInStock"]);

                    if (inStock == total)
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
            }
        }

        private void LoadRequestDetails(string requestID)
        {
            try
            {
                string headerQ = @"
                    SELECT RequestID, NICNumber, FullName, RankRate, [Base], Station,
                           DivisionalOfficerName, RequestDate, RequestStatus
                    FROM Uniform_Request
                    WHERE RequestID = @RequestID";
                DataTable dtHeader = GetData(headerQ, new Dictionary<string, object> { { "@RequestID", requestID } });

                if (dtHeader.Rows.Count == 0)
                {
                    ShowMessage("Request not found.", "danger");
                    return;
                }

                DataRow r = dtHeader.Rows[0];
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
                        ISNULL(i.Status, '') AS ItemStatus,
                        ISNULL(s.TotalStock, 0) AS AvailableStock,
                        ISNULL(rs.ReusableStock, 0) AS ReusableStock
                    FROM Uniform_Request_Items i
                    LEFT JOIN (
                        SELECT ItemCode, SUM(Quantity) AS TotalStock
                        FROM Stock
                        GROUP BY ItemCode
                    ) s ON i.ItemCode = s.ItemCode
                    LEFT JOIN (
                        SELECT SizeID,SUM(AvailableQuantity) AS ReusableStock
                        FROM dbo.Uniform_Reusable_Stock GROUP BY SizeID
                    ) rs ON rs.SizeID=i.SizeID
                    WHERE i.RequestID = @RequestID
                    ORDER BY i.ItemName";

                DataTable dtItems = GetData(itemsQ, new Dictionary<string, object> { { "@RequestID", requestID } });

                dtItems.Columns.Add("SuggestedIssueQty", typeof(int));
                dtItems.Columns.Add("SuggestedReusedQty", typeof(int));
                foreach (DataRow row in dtItems.Rows)
                {
                    int doRec = Convert.ToInt32(row["DO_RecommendedQuantity"]);
                    int stock = Convert.ToInt32(row["AvailableStock"]);
                    int reused = Convert.ToInt32(row["ReusableStock"]);
                    int kitApproved = Convert.ToInt32(row["KIT_ApprovedQuantity"]);

                    int suggested = kitApproved > 0 ? kitApproved : Math.Min(doRec, stock + reused);
                    row["SuggestedIssueQty"] = suggested;
                    row["SuggestedReusedQty"] = Math.Max(0, suggested - stock);
                }

                gvItems.DataSource = dtItems;
                gvItems.DataBind();

                pnlDetails.Visible = true;
                pnlNoSelection.Visible = false;
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading details: " + ex.Message, "danger");
                System.Diagnostics.Debug.WriteLine(ex.Message);
            }
        }

        protected void gvItems_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                DataRowView drv = (DataRowView)e.Row.DataItem;
                int doRec = Convert.ToInt32(drv["DO_RecommendedQuantity"]);
                int stock = Convert.ToInt32(drv["AvailableStock"]);
                int reused = Convert.ToInt32(drv["ReusableStock"]);
                int kitApproved = Convert.ToInt32(drv["KIT_ApprovedQuantity"]);
                string itemStatus = drv["ItemStatus"]?.ToString() ?? "";

                Label lblItemStatus = (Label)e.Row.FindControl("lblItemStatus");
                TextBox txtIssueQty = (TextBox)e.Row.FindControl("txtIssueQty");
                TextBox txtReusedQty = (TextBox)e.Row.FindControl("txtReusedQty");

                bool locked =
                    itemStatus == "Wait for Kit Officer Approval" ||
                    itemStatus == "KIT_Approved" ||
                    itemStatus == "Issued" ||
                    itemStatus == "KIT_Rejected" ||
                    itemStatus == "DO_Rejected" ||
                    itemStatus == "Rejected";

                if (locked)
                {
                    e.Row.CssClass = "item-locked";
                    if (txtIssueQty != null)
                    {
                        txtIssueQty.Enabled = false;
                        txtIssueQty.Attributes["readonly"] = "readonly";
                        txtIssueQty.Text = kitApproved.ToString();
                    }
                    if (txtReusedQty != null) txtReusedQty.Enabled = false;

                    string noteText;
                    if (itemStatus == "Wait for Kit Officer Approval")
                        noteText = "<span class='text-warning fw-bold'><i class='fas fa-lock'></i> Locked — awaiting KIT approval</span>";
                    else if (itemStatus == "KIT_Approved" || itemStatus == "Issued")
                        noteText = "<span class='text-success fw-bold'><i class='fas fa-check'></i> Approved — locked</span>";
                    else
                        noteText = "<span class='text-danger fw-bold'><i class='fas fa-times'></i> Rejected — locked</span>";

                    if (lblItemStatus != null) lblItemStatus.Text = noteText;
                    return;
                }

                if (stock + reused == 0)
                {
                    e.Row.CssClass = "item-short";
                    if (lblItemStatus != null)
                        lblItemStatus.Text = "<span class='text-danger fw-bold'>Out of stock</span>";
                    if (txtIssueQty != null) txtIssueQty.Enabled = false;
                    if (txtReusedQty != null) txtReusedQty.Enabled = false;
                }
                else if (stock + reused < doRec)
                {
                    e.Row.CssClass = "item-short";
                    if (lblItemStatus != null)
                        lblItemStatus.Text = "<span class='text-warning fw-bold'>Only " + (stock + reused) + " available</span>";
                }
                else
                {
                    e.Row.CssClass = "item-ok";
                    if (lblItemStatus != null)
                        lblItemStatus.Text = "<span class='text-success'>Available</span>";
                }
            }
        }

        // ============================================================
        // STEP 1: Validate + open modal
        // ============================================================
        protected void btnIssue_Click(object sender, EventArgs e)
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

                if (rblAuthPersonnel.Items.Count == 0)
                    LoadAuthorizationPersonnel();

                List<string> errors = new List<string>();
                List<IssueItem> issueItems = new List<IssueItem>();

                foreach (GridViewRow row in gvItems.Rows)
                {
                    HiddenField hfSizeID = (HiddenField)row.FindControl("hfSizeID");
                    Label lblItemCode = (Label)row.FindControl("lblItemCode");
                    TextBox txtQty = (TextBox)row.FindControl("txtIssueQty");
                    TextBox txtReused = (TextBox)row.FindControl("txtReusedQty");

                    if (txtQty != null && !txtQty.Enabled) continue;

                    int sizeId = 0;
                    int.TryParse(hfSizeID?.Value, out sizeId);

                    string itemCode = lblItemCode?.Text ?? "";
                    string itemName = row.Cells[1].Text;
                    int doRec = int.Parse(row.Cells[3].Text);
                    int stock = int.Parse(row.Cells[4].Text);
                    int reusedStock = int.Parse(row.Cells[5].Text);

                    int issueQty = 0;
                    int.TryParse(txtQty?.Text, out issueQty);
                    int reusedQty;
                    if (txtReused == null || !int.TryParse(txtReused.Text, out reusedQty))
                    { errors.Add(itemName + ": invalid reused quantity."); continue; }

                    if (sizeId == 0) { errors.Add(itemName + ": missing SizeID."); continue; }
                    if (issueQty < 0) { errors.Add(itemName + ": cannot be negative."); continue; }
                    if (reusedQty < 0 || reusedQty > reusedStock || reusedQty > issueQty)
                    { errors.Add(itemName + ": reused quantity exceeds available reused stock or total quantity."); continue; }
                    if (issueQty - reusedQty > stock) { errors.Add(itemName + ": new quantity exceeds new stock."); continue; }
                    if (issueQty > doRec) { errors.Add(itemName + ": qty " + issueQty + " > DO rec " + doRec + "."); continue; }

                    if (issueQty > 0)
                    {
                        issueItems.Add(new IssueItem
                        {
                            SizeID = sizeId,
                            ItemCode = itemCode,
                            ItemName = itemName,
                            IssuedQty = issueQty
                            ,ReusedQty = reusedQty
                        });
                    }
                }

                if (errors.Count > 0)
                {
                    ShowMessage("Please fix: <br/>" + string.Join("<br/>", errors), "danger");
                    return;
                }

                if (issueItems.Count == 0)
                {
                    ShowMessage("Please enter issue quantities for at least one item.", "warning");
                    return;
                }

                Session["PendingIssue_RequestID"] = requestID;
                Session["PendingIssue_Items"] = issueItems;
                Session["PendingIssue_Remarks"] = txtRemarks.Text.Trim();

                ClientScript.RegisterStartupScript(this.GetType(), "showAuthModal",
                    "setTimeout(function(){ $('#selectAuthModal').modal('show'); }, 200);", true);
            }
            catch (Exception ex)
            {
                ShowMessage("Error: " + ex.Message, "danger");
                System.Diagnostics.Debug.WriteLine(ex.Message);
            }
        }

        // ============================================================
        // STEP 2: Confirm Issue — record, NO STOCK DEDUCTION
        // ============================================================
        protected void btnConfirmIssue_Click(object sender, EventArgs e)
        {
            if (!AccessControlService.HasActions(Request.RawUrl)) { Response.Redirect("~/AccessDenied.aspx"); return; }
            try
            {
                string selectedAuthNIC = rblAuthPersonnel.SelectedValue;
                if (string.IsNullOrEmpty(selectedAuthNIC))
                {
                    ShowMessage("Please select a Kit Officer.", "warning");
                    return;
                }

                string rawAuthName = rblAuthPersonnel.SelectedItem != null
                    ? rblAuthPersonnel.SelectedItem.Text
                    : selectedAuthNIC;

                string selectedAuthName = Truncate(rawAuthName, 200);
                string authNIC = Truncate(selectedAuthNIC, 50);

                string requestID = Session["PendingIssue_RequestID"]?.ToString();
                List<IssueItem> issueItems = Session["PendingIssue_Items"] as List<IssueItem>;
                string remarks = Session["PendingIssue_Remarks"]?.ToString() ?? "";

                if (string.IsNullOrEmpty(requestID) || issueItems == null || issueItems.Count == 0)
                {
                    ShowMessage("No pending issue found. Please select items again.", "warning");
                    return;
                }

                string currentUserNIC = Truncate(Session["NIC_Number"]?.ToString() ?? "", 50);
                string currentUserName = Truncate(Session["Name_with_Initials"]?.ToString() ?? currentUserNIC, 200);

                string issueRef = "ISS" + DateTime.Now.ToString("yyyyMMddHHmmssfff");

                using (SqlConnection conn = new SqlConnection(strcon))
                {
                    conn.Open();
                    SqlTransaction tx = conn.BeginTransaction();

                    try
                    {
                        using (var guard = new SqlCommand(@"SELECT RequestStatus FROM dbo.Uniform_Request WITH (UPDLOCK,HOLDLOCK)
WHERE RequestID=@id", conn, tx))
                        {
                            guard.Parameters.AddWithValue("@id", requestID);
                            var status = Convert.ToString(guard.ExecuteScalar());
                            if (status != "Pending" && status != "DO_Recommended")
                                throw new InvalidOperationException("This request has already moved to the next stage.");
                        }
                        // 1. Insert Uniform_Issue header
                        string hdrQ = @"
                            INSERT INTO Uniform_Issue (
                                IssueReferenceID, RequestID, NICNumber, OfficialNo, FullName, RankRate,
                                [Base], Station, IssueDate, IssuedBy_NIC, IssuedByName,
                                IssueStatus, CreatedBy, CreatedDate
                            )
                            SELECT 
                                @IssueRef, @RequestID, NICNumber, OfficialNo, FullName, RankRate,
                                [Base], Station, GETDATE(), @IssuedBy, @IssuedByName,
                                'Wait_for_KIT_Approval', @IssuedBy, GETDATE()
                            FROM Uniform_Request WHERE RequestID = @RequestID";

                        using (SqlCommand cmd = new SqlCommand(hdrQ, conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@IssueRef", issueRef);
                            cmd.Parameters.AddWithValue("@RequestID", requestID);
                            cmd.Parameters.AddWithValue("@IssuedBy", currentUserNIC);
                            cmd.Parameters.AddWithValue("@IssuedByName", currentUserName);
                            cmd.ExecuteNonQuery();
                        }

                        // 2. Insert issue items (NO STOCK DEDUCTION)
                        foreach (var item in issueItems)
                        {
                            using (var source = new SqlCommand(@"INSERT dbo.Uniform_Stock_Source_Issue_Details
(RequestID,IssueReferenceID,SizeID,NewQuantity,ReusableQuantity,SelectedBy)
VALUES (@request,@issue,@size,@new,@reused,@nic)", conn, tx))
                            {
                                source.Parameters.AddWithValue("@request", requestID);
                                source.Parameters.AddWithValue("@issue", issueRef);
                                source.Parameters.AddWithValue("@size", item.SizeID);
                                source.Parameters.AddWithValue("@new", item.IssuedQty - item.ReusedQty);
                                source.Parameters.AddWithValue("@reused", item.ReusedQty);
                                source.Parameters.AddWithValue("@nic", currentUserNIC);
                                source.ExecuteNonQuery();
                            }
                            decimal unitPrice = 0;
                            string priceQ = @"SELECT TOP 1 Price FROM Stock WHERE ItemCode=@Code ORDER BY StockID DESC";
                            using (SqlCommand cmd = new SqlCommand(priceQ, conn, tx))
                            {
                                cmd.Parameters.AddWithValue("@Code", item.ItemCode);
                                object val = cmd.ExecuteScalar();
                                if (val != null && val != DBNull.Value) unitPrice = Convert.ToDecimal(val);
                            }

                            string itemQ = @"
                                INSERT INTO Uniform_Issue_Items (
                                    IssueReferenceID, SizeID, ItemName, IssuedQuantity,
                                    UnitPrice, TotalPrice, Remarks, CreatedBy, CreatedDate
                                ) VALUES (
                                    @IssueRef, @SizeID, @ItemName, @IssuedQty,
                                    @UnitPrice, @TotalPrice, @Remarks, @CreatedBy, GETDATE()
                                )";
                            using (SqlCommand cmd = new SqlCommand(itemQ, conn, tx))
                            {
                                cmd.Parameters.AddWithValue("@IssueRef", issueRef);
                                cmd.Parameters.AddWithValue("@SizeID", item.SizeID);
                                cmd.Parameters.AddWithValue("@ItemName", Truncate(item.ItemName, 200));
                                cmd.Parameters.AddWithValue("@IssuedQty", item.IssuedQty);
                                cmd.Parameters.AddWithValue("@UnitPrice", unitPrice);
                                cmd.Parameters.AddWithValue("@TotalPrice", unitPrice * item.IssuedQty);
                                cmd.Parameters.AddWithValue("@Remarks",
                                    string.IsNullOrEmpty(remarks) ? (object)DBNull.Value : (object)Truncate(remarks, 500));
                                cmd.Parameters.AddWithValue("@CreatedBy", currentUserNIC);
                                cmd.ExecuteNonQuery();
                            }

                            // 2c. Save KIT_ApprovedQuantity — NO STOCK DEDUCTION
                            string updItemQ = @"
                                UPDATE Uniform_Request_Items 
                                SET KIT_ApprovedQuantity = @Qty,
                                    FinalIssuedQuantity = @Qty,
                                    Status = 'Wait for Kit Officer Approval',
                                    ModifiedBy = @User,
                                    ModifiedDate = GETDATE()
                                WHERE RequestID = @RequestID 
                                  AND SizeID = @SizeID
                                  AND ISNULL(Status,'') NOT IN 
                                      ('KIT_Approved','Issued','KIT_Rejected','DO_Rejected','Rejected')";
                            using (SqlCommand cmd = new SqlCommand(updItemQ, conn, tx))
                            {
                                cmd.Parameters.AddWithValue("@Qty", item.IssuedQty);
                                cmd.Parameters.AddWithValue("@RequestID", requestID);
                                cmd.Parameters.AddWithValue("@SizeID", item.SizeID);
                                cmd.Parameters.AddWithValue("@User", currentUserNIC);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        // 3. Update Uniform_Request with KITOIC + SubjectClerk
                        string updReqQ = @"
                            UPDATE Uniform_Request 
                            SET RequestStatus = 'Wait for Kit Officer Approval',
                                KITOIC_NIC = @KITOIC_NIC,
                                KITOIC_Name = @KITOIC_Name,
                                SubjectClerk_NIC = @SubjectClerk_NIC,
                                SubjectClerk_Name = @SubjectClerk_Name,
                                ModifiedBy = @ModifiedBy,
                                ModifiedDate = GETDATE()
                            WHERE RequestID = @RequestID";

                        using (SqlCommand cmd = new SqlCommand(updReqQ, conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@KITOIC_NIC", authNIC);
                            cmd.Parameters.AddWithValue("@KITOIC_Name", selectedAuthName);
                            cmd.Parameters.AddWithValue("@SubjectClerk_NIC", currentUserNIC);
                            cmd.Parameters.AddWithValue("@SubjectClerk_Name", currentUserName);
                            cmd.Parameters.AddWithValue("@ModifiedBy", currentUserNIC);
                            cmd.Parameters.AddWithValue("@RequestID", requestID);
                            cmd.ExecuteNonQuery();
                        }

                        // 4. Mark INBOX processed (case-insensitive)
                        string updInboxQ = @"
                            UPDATE INBOX SET MSG_Status = 'Processed'
                            WHERE MSG_RefID = @RequestID AND LOWER(MSG_Status) = 'pending'";
                        using (SqlCommand cmd = new SqlCommand(updInboxQ, conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@RequestID", requestID);
                            cmd.ExecuteNonQuery();
                        }

                        // 5. Issue_Confirmation — informational only, inserted already Processed
                        //    so it never shows up as a pending action
                        string notifQ = @"
                            INSERT INTO INBOX (MSG_RefID, MSG_Type, Certified_officer_ID, MSG_Status)
                            VALUES (@Ref, 'Issue_Confirmation', @Officer, 'Processed')";
                        using (SqlCommand cmd = new SqlCommand(notifQ, conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@Ref", issueRef);
                            cmd.Parameters.AddWithValue("@Officer", Truncate(lblNIC.Text, 50));
                            cmd.ExecuteNonQuery();
                        }

                        // 6. Notify Kit Officer — this stays pending
                        string notifKITQ = @"
                            INSERT INTO INBOX (MSG_RefID, MSG_Type, Certified_officer_ID, MSG_Status)
                            VALUES (@Ref, 'KIT_Approval', @KITOIC, 'pending')";
                        using (SqlCommand cmd = new SqlCommand(notifKITQ, conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@Ref", requestID);
                            cmd.Parameters.AddWithValue("@KITOIC", authNIC);
                            cmd.ExecuteNonQuery();
                        }

                        // 7. Audit log
                        string auditQ = @"
                            INSERT INTO AuditLog (ActionType, TableName, RecordID, NewValue, PerformedBy, PerformedDate)
                            VALUES ('ISSUE_PENDING','Uniform_Issue',@Ref,@NewVal,@User,GETDATE())";
                        using (SqlCommand cmd = new SqlCommand(auditQ, conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@Ref", issueRef);
                            cmd.Parameters.AddWithValue("@NewVal",
                                Truncate("Request " + requestID + " submitted for Kit Officer approval by " + currentUserName +
                                         ". Stock not yet deducted. Items: " + issueItems.Count, 4000));
                            cmd.Parameters.AddWithValue("@User", currentUserNIC);
                            cmd.ExecuteNonQuery();
                        }

                        tx.Commit();

                        Session["PendingIssue_RequestID"] = null;
                        Session["PendingIssue_Items"] = null;
                        Session["PendingIssue_Remarks"] = null;

                        ClientScript.RegisterStartupScript(this.GetType(), "successHide",
                            "$('#selectAuthModal').modal('hide'); " +
                            "showSuccessMessage('Request " + requestID + " submitted. Awaiting Kit Officer approval. Ref: " + issueRef + "');", true);

                        ViewState["SelectedRequestID"] = null;
                        LoadRequestList();
                        pnlDetails.Visible = false;
                        pnlNoSelection.Visible = true;
                    }
                    catch (Exception ex)
                    {
                        tx.Rollback();
                        ShowMessage("Error issuing items: " + ex.Message, "danger");
                        System.Diagnostics.Debug.WriteLine(ex.Message);
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error: " + ex.Message, "danger");
                System.Diagnostics.Debug.WriteLine(ex.Message);
            }
        }

        // ============================================================
        // Reject request
        // ============================================================
        protected void btnReject_Click(object sender, EventArgs e)
        {
            try
            {
                string requestID = lblRequestID.Text;
                string currentUserNIC = Truncate(Session["NIC_Number"]?.ToString() ?? "", 50);
                string remarks = txtRemarks.Text.Trim();

                if (string.IsNullOrEmpty(requestID)) { ShowMessage("Please select a request.", "warning"); return; }
                if (string.IsNullOrEmpty(remarks)) { ShowMessage("Please provide a reason for rejection in remarks.", "warning"); return; }

                using (SqlConnection conn = new SqlConnection(strcon))
                {
                    conn.Open();
                    SqlTransaction tx = conn.BeginTransaction();
                    try
                    {
                        string q1 = @"UPDATE Uniform_Request 
                                      SET RequestStatus='Rejected', RejectionReason=@R,
                                          ModifiedDate=GETDATE(), ModifiedBy=@U
                                      WHERE RequestID=@ID";
                        using (SqlCommand cmd = new SqlCommand(q1, conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@ID", requestID);
                            cmd.Parameters.AddWithValue("@R", Truncate(remarks, 500));
                            cmd.Parameters.AddWithValue("@U", currentUserNIC);
                            cmd.ExecuteNonQuery();
                        }

                        string q2 = @"UPDATE Uniform_Request_Items SET Status='Rejected',
                                          ModifiedDate=GETDATE(), ModifiedBy=@U 
                                      WHERE RequestID=@ID 
                                        AND ISNULL(Status,'') NOT IN ('KIT_Approved','Issued')";
                        using (SqlCommand cmd = new SqlCommand(q2, conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@ID", requestID);
                            cmd.Parameters.AddWithValue("@U", currentUserNIC);
                            cmd.ExecuteNonQuery();
                        }

                        string q3 = @"UPDATE INBOX SET MSG_Status='Processed'
                                      WHERE MSG_RefID=@ID AND LOWER(MSG_Status)='pending'";
                        using (SqlCommand cmd = new SqlCommand(q3, conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@ID", requestID);
                            cmd.ExecuteNonQuery();
                        }

                        tx.Commit();

                        ShowMessage("Request " + requestID + " rejected.", "warning");

                        ViewState["SelectedRequestID"] = null;
                        LoadRequestList();
                        pnlDetails.Visible = false;
                        pnlNoSelection.Visible = true;
                    }
                    catch (Exception ex)
                    {
                        tx.Rollback();
                        ShowMessage("Error rejecting: " + ex.Message, "danger");
                        System.Diagnostics.Debug.WriteLine(ex.Message);
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error: " + ex.Message, "danger");
            }
        }

        // ============================================================
        // Kit Officer list
        // ============================================================
        private void LoadAuthorizationPersonnel()
        {
            try
            {
                string query = @"SELECT AuthID, NationalID, FullName, RankRate 
                                 FROM AuthorizationPersonnel 
                                 WHERE Status = 'Active' 
                                 ORDER BY FullName";
                DataTable dt = GetData(query);

                if (dt.Rows.Count > 0)
                {
                    dt.Columns.Add("DisplayName", typeof(string));
                    foreach (DataRow row in dt.Rows)
                    {
                        string rank = row["RankRate"]?.ToString() ?? "";
                        string name = row["FullName"].ToString();
                        string display = name + (string.IsNullOrEmpty(rank) ? "" : " (" + rank + ")");
                        row["DisplayName"] = Truncate(display, 200);
                    }

                    rblAuthPersonnel.DataSource = dt;
                    rblAuthPersonnel.DataTextField = "DisplayName";
                    rblAuthPersonnel.DataValueField = "NationalID";
                    rblAuthPersonnel.DataBind();

                    if (rblAuthPersonnel.Items.Count > 0)
                        rblAuthPersonnel.Items[0].Selected = true;

                    divNoAuthPersonnel.Visible = false;
                }
                else
                {
                    divNoAuthPersonnel.Visible = true;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error loading auth personnel: " + ex.Message);
                divNoAuthPersonnel.Visible = true;
            }
        }

        // ============================================================
        // Helpers
        // ============================================================
        [Serializable]
        private class IssueItem
        {
            public int SizeID { get; set; }
            public string ItemCode { get; set; }
            public string ItemName { get; set; }
            public int IssuedQty { get; set; }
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
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    da.Fill(dt);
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
