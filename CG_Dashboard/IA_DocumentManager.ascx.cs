using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CG_Dashboard
{
    public partial class IA_DocumentManager : UserControl
    {
        public string CategoryCode { get; set; }
        public bool AllowCategorySelection { get; set; }
        public bool DirectUploadMode { get; set; }

        private string ConnectionString { get { return ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString; } }
        private string Actor { get { return Convert.ToString(Session["NIC_Number"]) ?? "UNKNOWN"; } }
        public bool CanEdit { get { return AccessControlService.HasActions(Page.Request.RawUrl); } }

        private int CurrentCategoryID
        {
            get { return (int?)ViewState["IACurrentCatID"] ?? 0; }
            set { ViewState["IACurrentCatID"] = value; }
        }

        private int PageIndex
        {
            get { return (int?)ViewState["IAPageIndex"] ?? 0; }
            set { ViewState["IAPageIndex"] = Math.Max(0, value); }
        }

        private const int PageSize = 20;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Convert.ToString(Session["NIC_Number"])))
            {
                Response.Redirect("~/UserLogin.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            if (!IsPostBack)
            {
                InitializeCategoryAndPermissions();
                txtEntryYear.Text = DateTime.Today.Year.ToString();
                txtEntryDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
                PopulateCategoryDropdowns();
                BindGrid();
            }
        }

        private void InitializeCategoryAndPermissions()
        {
            if (!string.IsNullOrWhiteSpace(CategoryCode))
            {
                using (var conn = new SqlConnection(ConnectionString))
                using (var cmd = new SqlCommand("SELECT CategoryID, CategoryName, VisibilityType, PageUrl, Description FROM dbo.IA_DocumentCategories WHERE CategoryCode=@code AND IsActive=1", conn))
                {
                    cmd.Parameters.AddWithValue("@code", CategoryCode);
                    conn.Open();
                    using (var rdr = cmd.ExecuteReader())
                    {
                        if (rdr.Read())
                        {
                            CurrentCategoryID = Convert.ToInt32(rdr["CategoryID"]);
                            string catName = Convert.ToString(rdr["CategoryName"]);
                            string visType = Convert.ToString(rdr["VisibilityType"]);
                            string pageUrl = Convert.ToString(rdr["PageUrl"]);
                            string desc = Convert.ToString(rdr["Description"]);

                            litHeading.Text = catName;
                            litSubheading.Text = (visType == "RESTRICTED" ? "Restricted Document Archive" : "Public Internal Audit Archive") + (string.IsNullOrEmpty(desc) ? "" : " — " + desc);

                            if (visType == "RESTRICTED" && !AccessControlService.HasAccess(Page.Request.RawUrl))
                            {
                                Response.Redirect("~/AccessDenied.aspx", false);
                                Context.ApplicationInstance.CompleteRequest();
                                return;
                            }
                        }
                    }
                }
            }
            else
            {
                litHeading.Text = AllowCategorySelection ? "Internal Audit Document List" : "Internal Audit Documents";
                litSubheading.Text = "Sri Lanka Coast Guard — Document Management";
            }

            pnlEntry.Visible = CanEdit && (DirectUploadMode || !string.IsNullOrWhiteSpace(CategoryCode) || AllowCategorySelection);
            if (DirectUploadMode)
            {
                litEntryHeading.Text = "Upload Internal Audit Document";
            }
            pnlCategoryPicker.Visible = string.IsNullOrWhiteSpace(CategoryCode) || AllowCategorySelection;
            pnlFilterCategory.Visible = AllowCategorySelection || string.IsNullOrWhiteSpace(CategoryCode);
        }

        private void PopulateCategoryDropdowns()
        {
            var permittedCategories = GetPermittedCategories();

            if (pnlCategoryPicker.Visible)
            {
                ddlEntryCategory.Items.Clear();
                ddlEntryCategory.Items.Add(new ListItem("-- Select Category --", ""));
                foreach (var cat in permittedCategories)
                {
                    ddlEntryCategory.Items.Add(new ListItem(cat.Name + " (" + cat.Visibility + ")", cat.ID.ToString()));
                }
                if (CurrentCategoryID > 0 && ddlEntryCategory.Items.FindByValue(CurrentCategoryID.ToString()) != null)
                {
                    ddlEntryCategory.SelectedValue = CurrentCategoryID.ToString();
                    LoadSubcategories(CurrentCategoryID);
                }
            }

            if (pnlFilterCategory.Visible)
            {
                ddlFilterCategory.Items.Clear();
                ddlFilterCategory.Items.Add(new ListItem("-- All Permitted Categories --", ""));
                foreach (var cat in permittedCategories)
                {
                    ddlFilterCategory.Items.Add(new ListItem(cat.Name, cat.ID.ToString()));
                }
            }
        }

        private class PermittedCategory
        {
            public int ID { get; set; }
            public string Code { get; set; }
            public string Name { get; set; }
            public string Visibility { get; set; }
            public string PageUrl { get; set; }
        }

        private List<PermittedCategory> GetPermittedCategories()
        {
            var list = new List<PermittedCategory>();
            bool isAdmin = AccessControlService.IsAdministratorForCurrentUser();

            using (var conn = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand(@"SELECT CategoryID, CategoryCode, CategoryName, VisibilityType, PageUrl 
                                              FROM dbo.IA_DocumentCategories 
                                              WHERE IsActive=1 
                                              ORDER BY DisplayOrder, CategoryName", conn))
            {
                conn.Open();
                using (var rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        var cat = new PermittedCategory
                        {
                            ID = Convert.ToInt32(rdr["CategoryID"]),
                            Code = Convert.ToString(rdr["CategoryCode"]),
                            Name = Convert.ToString(rdr["CategoryName"]),
                            Visibility = Convert.ToString(rdr["VisibilityType"]),
                            PageUrl = rdr["PageUrl"] != DBNull.Value ? Convert.ToString(rdr["PageUrl"]) : null
                        };

                        if (cat.Visibility == "PUBLIC" || isAdmin)
                        {
                            list.Add(cat);
                        }
                        else if (!string.IsNullOrEmpty(cat.PageUrl) && AccessControlService.HasAccess(cat.PageUrl))
                        {
                            list.Add(cat);
                        }
                    }
                }
            }
            return list;
        }

        protected void EntryCategory_Changed(object sender, EventArgs e)
        {
            int selectedId;
            if (int.TryParse(ddlEntryCategory.SelectedValue, out selectedId) && selectedId > 0)
            {
                LoadSubcategories(selectedId);
            }
            else
            {
                pnlSubCategoryPicker.Visible = false;
                ddlEntrySubCategory.Items.Clear();
            }
        }

        private void LoadSubcategories(int parentId)
        {
            ddlEntrySubCategory.Items.Clear();
            using (var conn = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand("SELECT CategoryID, CategoryName FROM dbo.IA_DocumentCategories WHERE ParentCategoryID=@parentId AND IsActive=1 ORDER BY DisplayOrder", conn))
            {
                cmd.Parameters.AddWithValue("@parentId", parentId);
                conn.Open();
                using (var rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        ddlEntrySubCategory.Items.Add(new ListItem(Convert.ToString(rdr["CategoryName"]), Convert.ToString(rdr["CategoryID"])));
                    }
                }
            }

            pnlSubCategoryPicker.Visible = ddlEntrySubCategory.Items.Count > 0;
            if (pnlSubCategoryPicker.Visible)
            {
                ddlEntrySubCategory.Items.Insert(0, new ListItem("-- Select Subcategory (Optional) --", ""));
            }
        }

        private bool BuildFilterQuery(out string whereClause, out Action<SqlCommand> addParams)
        {
            var conditions = new List<string> { "d.IsActive = 1" };
            var paramDict = new Dictionary<string, object>();

            var permittedCats = GetPermittedCategories();
            if (permittedCats.Count == 0)
            {
                whereClause = " WHERE 1 = 0";
                addParams = cmd => { };
                return true;
            }

            if (CurrentCategoryID > 0 && !AllowCategorySelection)
            {
                conditions.Add("(d.CategoryID = @catId OR c.ParentCategoryID = @catId)");
                paramDict["@catId"] = CurrentCategoryID;
            }
            else if (AllowCategorySelection && !string.IsNullOrEmpty(ddlFilterCategory.SelectedValue))
            {
                int filterCatId = int.Parse(ddlFilterCategory.SelectedValue);
                conditions.Add("(d.CategoryID = @catId OR c.ParentCategoryID = @catId)");
                paramDict["@catId"] = filterCatId;
            }
            else
            {
                string permittedIds = string.Join(",", permittedCats.Select(c => c.ID));
                conditions.Add("d.CategoryID IN (" + permittedIds + ")");
            }

            if (!string.IsNullOrWhiteSpace(txtKeyword.Text))
            {
                conditions.Add("(d.DocumentTitle LIKE @kw OR d.DocumentReferenceNo LIKE @kw OR d.DocumentDescription LIKE @kw OR d.UploadedFileName LIKE @kw)");
                paramDict["@kw"] = "%" + txtKeyword.Text.Trim() + "%";
            }

            if (!string.IsNullOrWhiteSpace(txtFilterReference.Text))
            {
                conditions.Add("d.DocumentReferenceNo LIKE @ref");
                paramDict["@ref"] = "%" + txtFilterReference.Text.Trim() + "%";
            }

            int year;
            if (!string.IsNullOrWhiteSpace(txtFilterYear.Text) && int.TryParse(txtFilterYear.Text.Trim(), out year))
            {
                conditions.Add("d.DocumentYear = @year");
                paramDict["@year"] = year;
            }

            if (!string.IsNullOrWhiteSpace(ddlFilterFileType.SelectedValue))
            {
                string ft = ddlFilterFileType.SelectedValue;
                if (ft == "PDF") conditions.Add("d.FileExtension = '.pdf'");
                else if (ft == "WORD") conditions.Add("d.FileExtension IN ('.doc', '.docx')");
                else if (ft == "EXCEL") conditions.Add("d.FileExtension IN ('.xls', '.xlsx', '.csv')");
                else if (ft == "OTHER") conditions.Add("d.FileExtension NOT IN ('.pdf', '.doc', '.docx', '.xls', '.xlsx')");
            }

            DateTime d1;
            if (DateTime.TryParse(txtDocDateFrom.Text, out d1))
            {
                conditions.Add("d.DocumentDate >= @docFrom");
                paramDict["@docFrom"] = d1.Date;
            }
            DateTime d2;
            if (DateTime.TryParse(txtDocDateTo.Text, out d2))
            {
                conditions.Add("d.DocumentDate <= @docTo");
                paramDict["@docTo"] = d2.Date;
            }
            DateTime u1;
            if (DateTime.TryParse(txtUploadDateFrom.Text, out u1))
            {
                conditions.Add("d.UploadedDate >= @upFrom");
                paramDict["@upFrom"] = u1.Date;
            }
            DateTime u2;
            if (DateTime.TryParse(txtUploadDateTo.Text, out u2))
            {
                conditions.Add("d.UploadedDate < DATEADD(day, 1, @upTo)");
                paramDict["@upTo"] = u2.Date;
            }

            whereClause = " WHERE " + string.Join(" AND ", conditions);
            addParams = cmd =>
            {
                foreach (var kvp in paramDict)
                {
                    cmd.Parameters.AddWithValue(kvp.Key, kvp.Value);
                }
            };
            return true;
        }

        private void BindGrid()
        {
            string where;
            Action<SqlCommand> addParams;
            if (!BuildFilterQuery(out where, out addParams)) return;

            using (var conn = new SqlConnection(ConnectionString))
            {
                conn.Open();

                string countSql = "SELECT COUNT(1) FROM dbo.IA_Documents d INNER JOIN dbo.IA_DocumentCategories c ON d.CategoryID = c.CategoryID" + where;
                using (var cmdCount = new SqlCommand(countSql, conn))
                {
                    addParams(cmdCount);
                    int total = Convert.ToInt32(cmdCount.ExecuteScalar());

                    if (PageIndex * PageSize >= total && PageIndex > 0)
                        PageIndex = Math.Max(0, (total - 1) / PageSize);

                    lblCount.Text = total + " document(s) found";
                    btnPrevious.Enabled = PageIndex > 0;
                    btnNext.Enabled = (PageIndex + 1) * PageSize < total;
                    lblPage.Text = "Page " + (PageIndex + 1) + " of " + Math.Max(1, (total + PageSize - 1) / PageSize);
                }

                string selectSql = @"
                    SELECT * FROM (
                        SELECT d.DocumentID, d.DocumentTitle, d.DocumentReferenceNo, d.DocumentDescription,
                               d.DocumentYear, d.DocumentDate, d.UploadedFileName, d.FileExtension, d.FileSize,
                               d.UploadedDate, d.UploadedBy, c.CategoryName, c.VisibilityType,
                               ROW_NUMBER() OVER (ORDER BY d.DocumentDate DESC, d.DocumentID DESC) AS RowNum
                        FROM dbo.IA_Documents d
                        INNER JOIN dbo.IA_DocumentCategories c ON d.CategoryID = c.CategoryID
                        " + where + @"
                    ) AS Paged
                    WHERE RowNum BETWEEN @offset AND @limit
                    ORDER BY RowNum";

                using (var cmdData = new SqlCommand(selectSql, conn))
                {
                    addParams(cmdData);
                    cmdData.Parameters.AddWithValue("@offset", PageIndex * PageSize + 1);
                    cmdData.Parameters.AddWithValue("@limit", (PageIndex + 1) * PageSize);

                    var dt = new DataTable();
                    using (var da = new SqlDataAdapter(cmdData)) da.Fill(dt);
                    gvDocuments.DataSource = dt;
                    gvDocuments.DataBind();
                }
            }
        }

        protected void Search_Click(object sender, EventArgs e)
        {
            PageIndex = 0;
            BindGrid();
        }

        protected void Reset_Click(object sender, EventArgs e)
        {
            txtKeyword.Text = "";
            txtFilterReference.Text = "";
            txtFilterYear.Text = "";
            ddlFilterFileType.SelectedIndex = 0;
            txtDocDateFrom.Text = "";
            txtDocDateTo.Text = "";
            txtUploadDateFrom.Text = "";
            txtUploadDateTo.Text = "";
            if (pnlFilterCategory.Visible) ddlFilterCategory.SelectedIndex = 0;

            PageIndex = 0;
            BindGrid();
        }

        protected void Refresh_Click(object sender, EventArgs e)
        {
            BindGrid();
        }

        protected void Previous_Click(object sender, EventArgs e)
        {
            if (PageIndex > 0) PageIndex--;
            BindGrid();
        }

        protected void Next_Click(object sender, EventArgs e)
        {
            PageIndex++;
            BindGrid();
        }

        protected void RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType != DataControlRowType.DataRow) return;
            var editBtn = e.Row.FindControl("lnkEdit") as LinkButton;
            var delBtn = e.Row.FindControl("lnkDelete") as LinkButton;
            if (editBtn != null) editBtn.Visible = CanEdit;
            if (delBtn != null) delBtn.Visible = CanEdit;
        }

        protected void RowCommand(object sender, GridViewCommandEventArgs e)
        {
            long docId;
            if (!long.TryParse(Convert.ToString(e.CommandArgument), out docId) || docId <= 0) return;

            if (e.CommandName == "EditRecord")
            {
                if (!CanEdit) { Response.Redirect("~/AccessDenied.aspx"); return; }
                LoadForEdit(docId);
            }
            else if (e.CommandName == "DeleteRecord")
            {
                if (!CanEdit) { Response.Redirect("~/AccessDenied.aspx"); return; }
                DeleteDocument(docId);
            }
        }

        private void LoadForEdit(long docId)
        {
            using (var conn = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand("SELECT d.*, c.CategoryCode FROM dbo.IA_Documents d INNER JOIN dbo.IA_DocumentCategories c ON d.CategoryID=c.CategoryID WHERE d.DocumentID=@id AND d.IsActive=1", conn))
            {
                cmd.Parameters.AddWithValue("@id", docId);
                conn.Open();
                using (var rdr = cmd.ExecuteReader())
                {
                    if (rdr.Read())
                    {
                        hfEditId.Value = docId.ToString();
                        txtEntryTitle.Text = Convert.ToString(rdr["DocumentTitle"]);
                        txtEntryReference.Text = rdr["DocumentReferenceNo"] != DBNull.Value ? Convert.ToString(rdr["DocumentReferenceNo"]) : "";
                        txtEntryYear.Text = Convert.ToString(rdr["DocumentYear"]);
                        txtEntryDate.Text = Convert.ToDateTime(rdr["DocumentDate"]).ToString("yyyy-MM-dd");
                        txtEntryDescription.Text = rdr["DocumentDescription"] != DBNull.Value ? Convert.ToString(rdr["DocumentDescription"]) : "";

                        int catId = Convert.ToInt32(rdr["CategoryID"]);
                        if (ddlEntryCategory.Items.FindByValue(catId.ToString()) != null)
                        {
                            ddlEntryCategory.SelectedValue = catId.ToString();
                        }

                        litEntryHeading.Text = "Edit Document Record #" + docId + " (" + Convert.ToString(rdr["UploadedFileName"]) + ")";
                        litFileRequirement.Text = "(optional replacement)";
                        pnlEntry.Visible = true;
                        ShowMessage("Editing record #" + docId + ". You may update details or attach a replacement file.", true);
                    }
                }
            }
        }

        private void DeleteDocument(long docId)
        {
            try
            {
                using (var conn = new SqlConnection(ConnectionString))
                {
                    conn.Open();
                    using (var cmd = new SqlCommand("UPDATE dbo.IA_Documents SET IsActive=0, LastUpdatedDate=SYSUTCDATETIME(), LastUpdatedBy=@actor WHERE DocumentID=@id AND IsActive=1", conn))
                    {
                        cmd.Parameters.AddWithValue("@id", docId);
                        cmd.Parameters.AddWithValue("@actor", Actor);
                        int affected = cmd.ExecuteNonQuery();

                        if (affected > 0)
                        {
                            LogAudit(conn, docId, "DELETE", "Soft deleted document record");
                            ShowMessage("Document record deleted successfully.", true);
                        }
                        else
                        {
                            ShowMessage("Document not found or already deleted.", false);
                        }
                    }
                }
                BindGrid();
            }
            catch (Exception ex)
            {
                ShowMessage("Failed to delete document: " + ex.Message, false);
            }
        }

        protected void Cancel_Click(object sender, EventArgs e)
        {
            ClearEntry();
        }

        private void ClearEntry()
        {
            hfEditId.Value = "";
            txtEntryTitle.Text = "";
            txtEntryReference.Text = "";
            txtEntryDescription.Text = "";
            txtEntryYear.Text = DateTime.Today.Year.ToString();
            txtEntryDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
            litEntryHeading.Text = "Upload Internal Audit Document";
            litFileRequirement.Text = "*";
            if (!DirectUploadMode && string.IsNullOrWhiteSpace(CategoryCode) && !AllowCategorySelection)
            {
                pnlEntry.Visible = false;
            }
        }

        protected void Save_Click(object sender, EventArgs e)
        {
            if (!CanEdit) { Response.Redirect("~/AccessDenied.aspx"); return; }

            int targetCatId = CurrentCategoryID;
            if (pnlSubCategoryPicker.Visible && !string.IsNullOrEmpty(ddlEntrySubCategory.SelectedValue))
            {
                targetCatId = int.Parse(ddlEntrySubCategory.SelectedValue);
            }
            else if (pnlCategoryPicker.Visible && !string.IsNullOrEmpty(ddlEntryCategory.SelectedValue))
            {
                targetCatId = int.Parse(ddlEntryCategory.SelectedValue);
            }

            if (targetCatId <= 0)
            {
                ShowMessage("Please select a document category.", false);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtEntryTitle.Text))
            {
                ShowMessage("Document Title is required.", false);
                return;
            }

            int docYear;
            if (!int.TryParse(txtEntryYear.Text.Trim(), out docYear) || docYear < 1990 || docYear > 2100)
            {
                ShowMessage("Please enter a valid document year.", false);
                return;
            }

            DateTime docDate;
            if (!DateTime.TryParse(txtEntryDate.Text.Trim(), out docDate))
            {
                ShowMessage("Please enter a valid document date.", false);
                return;
            }

            long editId;
            bool isEditing = long.TryParse(hfEditId.Value, out editId) && editId > 0;
            bool hasFile = fuDocument.HasFile && fuDocument.PostedFile.ContentLength > 0;

            if (!isEditing && !hasFile)
            {
                ShowMessage("Please choose a file to upload.", false);
                return;
            }

            string originalFileName = "";
            string storedFileName = "";
            string virtualPath = "";
            string extension = "";
            long fileSize = 0;

            if (hasFile)
            {
                var file = fuDocument.PostedFile;
                originalFileName = Path.GetFileName(file.FileName);
                extension = Path.GetExtension(originalFileName).ToLowerInvariant();

                string[] allowedExts = { ".pdf", ".doc", ".docx", ".xls", ".xlsx", ".ppt", ".pptx", ".jpg", ".jpeg", ".png", ".txt" };
                if (!allowedExts.Contains(extension))
                {
                    ShowMessage("Invalid file type. Allowed formats: PDF, Word, Excel, PowerPoint, Text, and Images.", false);
                    return;
                }

                if (file.ContentLength > 25 * 1024 * 1024)
                {
                    ShowMessage("File size exceeds 25 MB limit.", false);
                    return;
                }

                fileSize = file.ContentLength;
                storedFileName = Guid.NewGuid().ToString("N") + extension;

                string catSubfolder = "General";
                using (var conn = new SqlConnection(ConnectionString))
                using (var cmd = new SqlCommand("SELECT CategoryCode FROM dbo.IA_DocumentCategories WHERE CategoryID=@cid", conn))
                {
                    cmd.Parameters.AddWithValue("@cid", targetCatId);
                    conn.Open();
                    object codeObj = cmd.ExecuteScalar();
                    if (codeObj != null) catSubfolder = codeObj.ToString();
                }

                string folderVirtual = "~/UploadedDocuments/InternalAudit/" + docYear + "/" + catSubfolder;
                string folderPhysical = Server.MapPath(folderVirtual);
                if (!Directory.Exists(folderPhysical)) Directory.CreateDirectory(folderPhysical);

                virtualPath = folderVirtual + "/" + storedFileName;
                string filePhysical = Path.Combine(folderPhysical, storedFileName);
                file.SaveAs(filePhysical);
            }

            try
            {
                using (var conn = new SqlConnection(ConnectionString))
                {
                    conn.Open();

                    if (isEditing)
                    {
                        string updateSql = @"
                            UPDATE dbo.IA_Documents SET 
                                CategoryID = @catId,
                                DocumentTitle = @title,
                                DocumentReferenceNo = @refNo,
                                DocumentDescription = @desc,
                                DocumentYear = @year,
                                DocumentDate = @docDate,
                                LastUpdatedDate = SYSUTCDATETIME(),
                                LastUpdatedBy = @actor" +
                                (hasFile ? @",
                                UploadedFileName = @origName,
                                StoredFileName = @storedName,
                                FilePath = @fpath,
                                FileExtension = @ext,
                                FileSize = @fsize" : "") + @"
                            WHERE DocumentID = @id AND IsActive = 1";

                        using (var cmd = new SqlCommand(updateSql, conn))
                        {
                            cmd.Parameters.AddWithValue("@id", editId);
                            cmd.Parameters.AddWithValue("@catId", targetCatId);
                            cmd.Parameters.AddWithValue("@title", txtEntryTitle.Text.Trim());
                            cmd.Parameters.AddWithValue("@refNo", (object)txtEntryReference.Text.Trim() ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@desc", (object)txtEntryDescription.Text.Trim() ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@year", docYear);
                            cmd.Parameters.AddWithValue("@docDate", docDate.Date);
                            cmd.Parameters.AddWithValue("@actor", Actor);

                            if (hasFile)
                            {
                                cmd.Parameters.AddWithValue("@origName", originalFileName);
                                cmd.Parameters.AddWithValue("@storedName", storedFileName);
                                cmd.Parameters.AddWithValue("@fpath", virtualPath);
                                cmd.Parameters.AddWithValue("@ext", extension);
                                cmd.Parameters.AddWithValue("@fsize", fileSize);
                            }

                            cmd.ExecuteNonQuery();
                            LogAudit(conn, editId, "UPDATE", "Document metadata or file updated");
                            ShowMessage("Document record updated successfully.", true);
                        }
                    }
                    else
                    {
                        string insertSql = @"
                            INSERT INTO dbo.IA_Documents (
                                CategoryID, DocumentTitle, DocumentReferenceNo, DocumentDescription,
                                DocumentYear, DocumentDate, UploadedFileName, StoredFileName,
                                FilePath, FileExtension, FileSize, UploadedBy, IsActive
                            ) VALUES (
                                @catId, @title, @refNo, @desc,
                                @year, @docDate, @origName, @storedName,
                                @fpath, @ext, @fsize, @actor, 1
                            );
                            SELECT SCOPE_IDENTITY();";

                        using (var cmd = new SqlCommand(insertSql, conn))
                        {
                            cmd.Parameters.AddWithValue("@catId", targetCatId);
                            cmd.Parameters.AddWithValue("@title", txtEntryTitle.Text.Trim());
                            cmd.Parameters.AddWithValue("@refNo", (object)txtEntryReference.Text.Trim() ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@desc", (object)txtEntryDescription.Text.Trim() ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@year", docYear);
                            cmd.Parameters.AddWithValue("@docDate", docDate.Date);
                            cmd.Parameters.AddWithValue("@origName", originalFileName);
                            cmd.Parameters.AddWithValue("@storedName", storedFileName);
                            cmd.Parameters.AddWithValue("@fpath", virtualPath);
                            cmd.Parameters.AddWithValue("@ext", extension);
                            cmd.Parameters.AddWithValue("@fsize", fileSize);
                            cmd.Parameters.AddWithValue("@actor", Actor);

                            long newId = Convert.ToInt64(cmd.ExecuteScalar());
                            LogAudit(conn, newId, "UPLOAD", "New document uploaded: " + originalFileName);
                            ShowMessage("Document uploaded and saved successfully.", true);
                        }
                    }
                }

                ClearEntry();
                BindGrid();
            }
            catch (Exception ex)
            {
                ShowMessage("Failed to save document: " + ex.Message, false);
            }
        }

        private void LogAudit(SqlConnection conn, long docId, string action, string remarks)
        {
            try
            {
                using (var cmd = new SqlCommand(@"INSERT INTO dbo.IA_DocumentAuditLog (DocumentID, ActionType, ActionBy, ActionDate, Remarks)
                                                  VALUES (@docId, @action, @actor, SYSUTCDATETIME(), @remarks)", conn))
                {
                    cmd.Parameters.AddWithValue("@docId", docId);
                    cmd.Parameters.AddWithValue("@action", action);
                    cmd.Parameters.AddWithValue("@actor", Actor);
                    cmd.Parameters.AddWithValue("@remarks", (object)remarks ?? DBNull.Value);
                    cmd.ExecuteNonQuery();
                }
            }
            catch { }
        }

        protected void ExportCsv_Click(object sender, EventArgs e)
        {
            string where;
            Action<SqlCommand> addParams;
            if (!BuildFilterQuery(out where, out addParams)) return;

            var sb = new StringBuilder();
            sb.AppendLine("Document ID,Title,Reference No,Category,Visibility,Year,Document Date,Uploaded Date,Uploaded By,Original Filename,Extension,Size (Bytes)");

            using (var conn = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand(@"SELECT d.DocumentID, d.DocumentTitle, d.DocumentReferenceNo, c.CategoryName, c.VisibilityType,
                                                     d.DocumentYear, d.DocumentDate, d.UploadedDate, d.UploadedBy, d.UploadedFileName, d.FileExtension, d.FileSize
                                              FROM dbo.IA_Documents d
                                              INNER JOIN dbo.IA_DocumentCategories c ON d.CategoryID = c.CategoryID" + where + " ORDER BY d.DocumentDate DESC", conn))
            {
                conn.Open();
                addParams(cmd);
                using (var rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        sb.AppendLine(string.Format("\"{0}\",\"{1}\",\"{2}\",\"{3}\",\"{4}\",\"{5}\",\"{6:yyyy-MM-dd}\",\"{7:yyyy-MM-dd HH:mm}\",\"{8}\",\"{9}\",\"{10}\",\"{11}\"",
                            rdr["DocumentID"],
                            EscapeCsv(rdr["DocumentTitle"]),
                            EscapeCsv(rdr["DocumentReferenceNo"]),
                            EscapeCsv(rdr["CategoryName"]),
                            rdr["VisibilityType"],
                            rdr["DocumentYear"],
                            rdr["DocumentDate"],
                            rdr["UploadedDate"],
                            EscapeCsv(rdr["UploadedBy"]),
                            EscapeCsv(rdr["UploadedFileName"]),
                            rdr["FileExtension"],
                            rdr["FileSize"]));
                    }
                }
            }

            Response.Clear();
            Response.ContentType = "text/csv";
            Response.AddHeader("Content-Disposition", "attachment; filename=\"InternalAudit_Documents_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".csv\"");
            Response.Write(sb.ToString());
            Response.End();
        }

        private static string EscapeCsv(object val)
        {
            if (val == null || val == DBNull.Value) return "";
            string s = val.ToString().Replace("\"", "\"\"");
            if (s.StartsWith("=") || s.StartsWith("+") || s.StartsWith("-") || s.StartsWith("@")) s = "'" + s;
            return s;
        }

        public string DownloadUrl(object docId)
        {
            return ResolveUrl("~/IA_DownloadHandler.ashx?docId=" + docId + "&mode=download");
        }

        public string ViewUrl(object docId)
        {
            return ResolveUrl("~/IA_DownloadHandler.ashx?docId=" + docId + "&mode=view");
        }

        public static string FormatFileSize(object bytesObj)
        {
            if (bytesObj == null || bytesObj == DBNull.Value) return "0 B";
            long bytes = Convert.ToInt64(bytesObj);
            if (bytes >= 1024 * 1024) return (bytes / (1024.0 * 1024.0)).ToString("0.0") + " MB";
            if (bytes >= 1024) return (bytes / 1024.0).ToString("0") + " KB";
            return bytes + " B";
        }

        private void ShowMessage(string msg, bool success)
        {
            lblMessage.Text = msg;
            lblMessage.CssClass = success ? "alert alert-success d-block mb-3" : "alert alert-danger d-block mb-3";
        }
    }
}

