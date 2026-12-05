using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CG_Dashboard
{
    public partial class Book_References : Page
    {
        private string ConnectionString { get { return ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString; } }
        private bool CanEdit { get { return AccessControlService.HasActions(Request.RawUrl); } }
        private int PageNumber { get { return (int?)ViewState["BookPage"] ?? 0; } set { ViewState["BookPage"] = value; } }
        private const int PageSize = 20;

        protected void Page_Load(object sender, EventArgs e)
        {
            pnlEntry.Visible = CanEdit;
            litEntryHeading.Text = string.IsNullOrEmpty(hfBookId.Value) ? "Add book reference" : "Edit book reference";
            if (!IsPostBack) BindBooks();
        }

        private static bool ParseDate(string value, out DateTime date)
        { return DateTime.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out date); }

        private bool BuildFilter(out string where, out Action<SqlCommand> parameters)
        {
            var sql = new StringBuilder(" WHERE IsActive=1");
            var values = new System.Collections.Generic.Dictionary<string, object>();
            AddText(sql, values, fltTitle.Text, "BookTitle", "@title");
            AddText(sql, values, fltAuthor.Text, "AuthorName", "@author");
            AddText(sql, values, fltPublisher.Text, "Publisher", "@publisher");
            AddText(sql, values, fltIsbn.Text, "ISBN", "@isbn");
            AddText(sql, values, fltCategory.Text, "SubjectCategory", "@category");
            if (!string.IsNullOrWhiteSpace(fltKeyword.Text))
            {
                sql.Append(" AND (BookTitle LIKE @keyword OR AuthorName LIKE @keyword OR Publisher LIKE @keyword OR ISBN LIKE @keyword OR SubjectCategory LIKE @keyword OR Description LIKE @keyword OR ShelfLocation LIKE @keyword)");
                values["@keyword"] = "%" + fltKeyword.Text.Trim() + "%";
            }
            if (!string.IsNullOrWhiteSpace(fltYear.Text))
            {
                int year;
                if (!int.TryParse(fltYear.Text, out year) || year < 1000 || year > DateTime.Today.Year + 1)
                { where = null; parameters = null; Show("Enter a valid publication year.", false); return false; }
                sql.Append(" AND PublicationYear=@year"); values["@year"] = year;
            }
            if (!string.IsNullOrEmpty(fltMonth.SelectedValue))
            { sql.Append(" AND MONTH(CreatedAt)=@month"); values["@month"] = int.Parse(fltMonth.SelectedValue); }
            if (!string.IsNullOrWhiteSpace(fltAddedYear.Text))
            {
                int addedYear;
                if (!int.TryParse(fltAddedYear.Text, out addedYear) || addedYear < 1900 || addedYear > 2100)
                { where = null; parameters = null; Show("Enter a valid added year.", false); return false; }
                sql.Append(" AND YEAR(CreatedAt)=@addedYear"); values["@addedYear"] = addedYear;
            }
            foreach (var pair in new[] { new { Text = fltDate.Text, Param = "@date", Op = "=" }, new { Text = fltFrom.Text, Param = "@from", Op = ">=" }, new { Text = fltTo.Text, Param = "@to", Op = "<" } })
            {
                if (string.IsNullOrWhiteSpace(pair.Text)) continue;
                DateTime parsed;
                if (!ParseDate(pair.Text, out parsed)) { where = null; parameters = null; Show("Enter valid dates.", false); return false; }
                if (pair.Param == "@date")
                { sql.Append(" AND CreatedAt>=@date AND CreatedAt<@dateEnd"); values["@date"] = parsed; values["@dateEnd"] = parsed.AddDays(1); }
                else
                { sql.Append(" AND CreatedAt").Append(pair.Op).Append(pair.Param); values[pair.Param] = pair.Param == "@to" ? parsed.AddDays(1) : parsed; }
            }
            DateTime from, to;
            if (ParseDate(fltFrom.Text, out from) && ParseDate(fltTo.Text, out to) && from > to)
            { where = null; parameters = null; Show("From date must be before To date.", false); return false; }
            where = sql.ToString();
            parameters = command => { foreach (var pair in values) command.Parameters.AddWithValue(pair.Key, pair.Value); };
            return true;
        }

        private static void AddText(StringBuilder sql, System.Collections.Generic.Dictionary<string, object> values, string input, string column, string parameter)
        { if (!string.IsNullOrWhiteSpace(input)) { sql.Append(" AND ").Append(column).Append(" LIKE ").Append(parameter); values[parameter] = "%" + input.Trim() + "%"; } }

        private void BindBooks()
        {
            string where; Action<SqlCommand> add;
            if (!BuildFilter(out where, out add)) return;
            using (var connection = new SqlConnection(ConnectionString))
            {
                connection.Open();
                using (var count = new SqlCommand("SELECT COUNT(1) FROM dbo.BookReferences" + where, connection))
                {
                    add(count); int total = Convert.ToInt32(count.ExecuteScalar());
                    if (PageNumber * PageSize >= total && PageNumber > 0) PageNumber = Math.Max(0, (total - 1) / PageSize);
                    lblCount.Text = total + " matching book(s)";
                    lblPage.Text = "Page " + (PageNumber + 1) + " of " + Math.Max(1, (total + PageSize - 1) / PageSize);
                    btnPrevious.Enabled = PageNumber > 0; btnNext.Enabled = (PageNumber + 1) * PageSize < total;
                }
                string sql = "SELECT BookID,BookTitle,AuthorName,Publisher,PublicationYear,ISBN,SubjectCategory,ShelfLocation FROM (SELECT BookID,BookTitle,AuthorName,Publisher,PublicationYear,ISBN,SubjectCategory,ShelfLocation,ROW_NUMBER() OVER (ORDER BY BookTitle,BookID) AS RowNo FROM dbo.BookReferences" + where + ") AS B WHERE RowNo BETWEEN @first AND @last ORDER BY RowNo";
                using (var command = new SqlCommand(sql, connection))
                {
                    add(command);
                    command.Parameters.Add("@first", SqlDbType.Int).Value = PageNumber * PageSize + 1;
                    command.Parameters.Add("@last", SqlDbType.Int).Value = (PageNumber + 1) * PageSize;
                    var table = new DataTable(); using (var adapter = new SqlDataAdapter(command)) adapter.Fill(table);
                    gvBooks.DataSource = table; gvBooks.DataBind();
                }
            }
        }

        protected void Search_Click(object sender, EventArgs e) { PageNumber = 0; BindBooks(); }
        protected void Refresh_Click(object sender, EventArgs e) { BindBooks(); }
        protected void Reset_Click(object sender, EventArgs e)
        {
            foreach (var input in new[] { fltKeyword, fltTitle, fltAuthor, fltPublisher, fltIsbn, fltCategory, fltYear, fltDate, fltFrom, fltTo, fltAddedYear }) input.Text = "";
            fltMonth.SelectedIndex = 0;
            PageNumber = 0; BindBooks();
        }
        protected void Previous_Click(object sender, EventArgs e) { if (PageNumber > 0) PageNumber--; BindBooks(); }
        protected void Next_Click(object sender, EventArgs e) { PageNumber++; BindBooks(); }
        protected void Books_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType != DataControlRowType.DataRow) return;
            var edit = e.Row.FindControl("lnkEdit") as LinkButton; var delete = e.Row.FindControl("lnkDelete") as LinkButton;
            if (edit != null) edit.Visible = CanEdit;
            if (delete != null) delete.Visible = CanEdit;
        }
        protected void Books_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int id;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out id) || id <= 0) return;
            if (e.CommandName == "ViewRecord") { LoadRecord(id, false); return; }
            if (!CanEdit) { Response.Redirect("~/AccessDenied.aspx"); return; }
            if (e.CommandName == "EditRecord") LoadRecord(id, true);
            if (e.CommandName == "DeleteRecord") Delete(id);
        }

        private void LoadRecord(int id, bool edit)
        {
            using (var connection = new SqlConnection(ConnectionString))
            using (var command = new SqlCommand("SELECT BookTitle,AuthorName,Publisher,Edition,PublicationYear,ISBN,SubjectCategory,Description,ShelfLocation FROM dbo.BookReferences WHERE BookID=@id AND IsActive=1", connection))
            {
                command.Parameters.Add("@id", SqlDbType.Int).Value = id;
                connection.Open();
                using (var row = command.ExecuteReader())
                {
                    if (!row.Read()) { Show("Book reference no longer exists.", false); return; }
                    if (edit)
                    {
                        hfBookId.Value = id.ToString();
                        txtTitle.Text = Convert.ToString(row[0]); txtAuthor.Text = Convert.ToString(row[1]);
                        txtPublisher.Text = Convert.ToString(row[2]); txtEdition.Text = Convert.ToString(row[3]);
                        txtPublicationYear.Text = Convert.ToString(row[4]); txtIsbn.Text = Convert.ToString(row[5]);
                        txtCategory.Text = Convert.ToString(row[6]); txtDescription.Text = Convert.ToString(row[7]); txtShelf.Text = Convert.ToString(row[8]);
                        litEntryHeading.Text = "Edit book reference";
                    }
                    else
                    {
                        string[] names = { "Title", "Author", "Publisher", "Edition", "Publication year", "ISBN / Reference", "Subject / Category", "Description", "Shelf / Location" };
                        var html = new StringBuilder();
                        for (int i = 0; i < names.Length; i++)
                            html.Append("<p><strong>").Append(names[i]).Append(":</strong> ").Append(Server.HtmlEncode(Convert.ToString(row[i]))).Append("</p>");
                        lblDetails.Text = html.ToString(); pnlDetails.Visible = true;
                    }
                }
            }
        }

        private void Delete(int id)
        {
            using (var connection = new SqlConnection(ConnectionString))
            using (var command = new SqlCommand("UPDATE dbo.BookReferences SET IsActive=0,UpdatedAt=SYSUTCDATETIME() WHERE BookID=@id AND IsActive=1", connection))
            {
                command.Parameters.Add("@id", SqlDbType.Int).Value = id;
                connection.Open(); Show(command.ExecuteNonQuery() == 1 ? "Book reference deleted." : "Book reference no longer exists.", true);
            }
            BindBooks(); pnlDetails.Visible = false;
        }

        protected void Cancel_Click(object sender, EventArgs e) { ClearEntry(); }
        private void ClearEntry()
        {
            hfBookId.Value = ""; litEntryHeading.Text = "Add book reference";
            foreach (var input in new[] { txtTitle, txtAuthor, txtPublisher, txtEdition, txtPublicationYear, txtIsbn, txtCategory, txtShelf, txtDescription }) input.Text = "";
        }
        protected void Save_Click(object sender, EventArgs e)
        {
            if (!CanEdit) { Response.Redirect("~/AccessDenied.aspx"); return; }
            string title = txtTitle.Text.Trim(), author = txtAuthor.Text.Trim(), isbn = txtIsbn.Text.Trim();
            if (title.Length == 0 || author.Length == 0 || title.Length > 250 || author.Length > 200 ||
                txtPublisher.Text.Length > 200 || txtEdition.Text.Length > 100 || isbn.Length > 50 ||
                txtCategory.Text.Length > 150 || txtShelf.Text.Length > 150 || txtDescription.Text.Length > 2000)
            { Show("Title and author are required. Check field lengths.", false); return; }
            short year = 0;
            if (!string.IsNullOrWhiteSpace(txtPublicationYear.Text) &&
                (!short.TryParse(txtPublicationYear.Text, out year) || year < 1000 || year > DateTime.Today.Year + 1))
            { Show("Enter a valid publication year.", false); return; }
            int id; bool editing = int.TryParse(hfBookId.Value, out id) && id > 0;
            try
            {
                using (var connection = new SqlConnection(ConnectionString))
                {
                    connection.Open();
                    using (var transaction = connection.BeginTransaction(IsolationLevel.Serializable))
                    {
                        string duplicateSql = "SELECT COUNT(1) FROM dbo.BookReferences WITH (UPDLOCK,HOLDLOCK) WHERE IsActive=1 AND BookID<>@id AND ((@isbn<>'' AND ISBN=@isbn) OR (BookTitle=@title AND AuthorName=@author AND ISNULL(PublicationYear,0)=@year))";
                        using (var duplicate = new SqlCommand(duplicateSql, connection, transaction))
                        {
                            duplicate.Parameters.Add("@id", SqlDbType.Int).Value = editing ? id : 0;
                            duplicate.Parameters.Add("@isbn", SqlDbType.NVarChar, 50).Value = isbn;
                            duplicate.Parameters.Add("@title", SqlDbType.NVarChar, 250).Value = title;
                            duplicate.Parameters.Add("@author", SqlDbType.NVarChar, 200).Value = author;
                            duplicate.Parameters.Add("@year", SqlDbType.SmallInt).Value = year;
                            if (Convert.ToInt32(duplicate.ExecuteScalar()) > 0) { Show("A matching book reference already exists.", false); return; }
                        }
                        string sql = editing
                            ? "UPDATE dbo.BookReferences SET BookTitle=@title,AuthorName=@author,Publisher=@publisher,Edition=@edition,PublicationYear=@year,ISBN=@isbn,SubjectCategory=@category,Description=@description,ShelfLocation=@shelf,UpdatedAt=SYSUTCDATETIME() WHERE BookID=@id AND IsActive=1"
                            : "INSERT INTO dbo.BookReferences (BookTitle,AuthorName,Publisher,Edition,PublicationYear,ISBN,SubjectCategory,Description,ShelfLocation,CreatedBy) VALUES (@title,@author,@publisher,@edition,@year,@isbn,@category,@description,@shelf,@by)";
                        using (var command = new SqlCommand(sql, connection, transaction))
                        {
                            command.Parameters.Add("@title", SqlDbType.NVarChar, 250).Value = title;
                            command.Parameters.Add("@author", SqlDbType.NVarChar, 200).Value = author;
                            command.Parameters.Add("@publisher", SqlDbType.NVarChar, 200).Value = txtPublisher.Text.Trim();
                            command.Parameters.Add("@edition", SqlDbType.NVarChar, 100).Value = txtEdition.Text.Trim();
                            command.Parameters.Add("@year", SqlDbType.SmallInt).Value = year == 0 ? (object)DBNull.Value : year;
                            command.Parameters.Add("@isbn", SqlDbType.NVarChar, 50).Value = isbn;
                            command.Parameters.Add("@category", SqlDbType.NVarChar, 150).Value = txtCategory.Text.Trim();
                            command.Parameters.Add("@description", SqlDbType.NVarChar, 2000).Value = txtDescription.Text.Trim();
                            command.Parameters.Add("@shelf", SqlDbType.NVarChar, 150).Value = txtShelf.Text.Trim();
                            if (editing) command.Parameters.Add("@id", SqlDbType.Int).Value = id;
                            else command.Parameters.Add("@by", SqlDbType.NVarChar, 50).Value = Convert.ToString(Session["NIC_Number"]);
                            if (command.ExecuteNonQuery() != 1) throw new InvalidOperationException("Book record was not saved.");
                        }
                        transaction.Commit();
                    }
                }
                ClearEntry(); BindBooks(); Show("Book reference saved successfully.", true);
            }
            catch (Exception error)
            { System.Diagnostics.Trace.TraceError("Book save failed: " + error); Show("Book reference could not be saved.", false); }
        }

        private void Show(string message, bool success)
        { lblMessage.Text = Server.HtmlEncode(message); lblMessage.CssClass = success ? "d-block mb-3 text-success fw-bold" : "d-block mb-3 text-danger fw-bold"; }
    }
}
