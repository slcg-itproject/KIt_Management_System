using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;

namespace CG_Dashboard
{
    public partial class IA_Dashboard : Page
    {
        private string ConnectionString { get { return ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString; } }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Convert.ToString(Session["NIC_Number"])))
            {
                Response.Redirect("~/UserLogin.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            if (!AccessControlService.HasAccess(Request.RawUrl))
            {
                Response.Redirect("~/AccessDenied.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            if (!IsPostBack)
            {
                litCurrentYearLabel.Text = DateTime.Today.Year + " Uploads";
                lnkUpload.Visible = AccessControlService.HasActions("/IA_DocumentUpload.aspx");
                LoadDashboardMetrics();
            }
        }

        protected void QuickSearch_Click(object sender, EventArgs e)
        {
            string kw = (txtQuickSearch.Text ?? "").Trim();
            if (!string.IsNullOrEmpty(kw))
            {
                Response.Redirect("~/IA_DocumentList.aspx?kw=" + HttpUtility.UrlEncode(kw));
            }
            else
            {
                Response.Redirect("~/IA_DocumentList.aspx");
            }
        }

        private class PermittedCatInfo
        {
            public int CategoryID { get; set; }
            public string CategoryName { get; set; }
            public string VisibilityType { get; set; }
            public string PageUrl { get; set; }
            public string Description { get; set; }
            public int DocCount { get; set; }
            public object LatestDate { get; set; }
        }

        private void LoadDashboardMetrics()
        {
            bool isAdmin = AccessControlService.IsAdministratorForCurrentUser();
            var permittedCats = new List<PermittedCatInfo>();

            using (var conn = new SqlConnection(ConnectionString))
            {
                conn.Open();

                // 1. Load active categories and filter by permission
                using (var cmd = new SqlCommand(@"SELECT CategoryID, CategoryName, VisibilityType, PageUrl, Description 
                                                  FROM dbo.IA_DocumentCategories 
                                                  WHERE IsActive = 1 
                                                  ORDER BY DisplayOrder, CategoryName", conn))
                using (var rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        var cat = new PermittedCatInfo
                        {
                            CategoryID = Convert.ToInt32(rdr["CategoryID"]),
                            CategoryName = Convert.ToString(rdr["CategoryName"]),
                            VisibilityType = Convert.ToString(rdr["VisibilityType"]),
                            PageUrl = rdr["PageUrl"] != DBNull.Value ? Convert.ToString(rdr["PageUrl"]) : null,
                            Description = rdr["Description"] != DBNull.Value ? Convert.ToString(rdr["Description"]) : ""
                        };

                        if (cat.VisibilityType == "PUBLIC" || isAdmin)
                        {
                            permittedCats.Add(cat);
                        }
                        else if (!string.IsNullOrEmpty(cat.PageUrl) && AccessControlService.HasAccess(cat.PageUrl))
                        {
                            permittedCats.Add(cat);
                        }
                    }
                }

                if (permittedCats.Count == 0)
                {
                    litTotalDocs.Text = "0";
                    litCurrentYearDocs.Text = "0";
                    litPublicDocs.Text = "0";
                    litRestrictedDocs.Text = "0";
                    gvCategories.DataSource = null;
                    gvCategories.DataBind();
                    pnlNoRecent.Visible = true;
                    return;
                }

                string permittedIds = string.Join(",", permittedCats.Select(c => c.CategoryID));

                // 2. Query aggregate counts for permitted categories
                string statsSql = @"
                    SELECT 
                        COUNT(1) AS TotalCount,
                        ISNULL(SUM(CASE WHEN d.DocumentYear = YEAR(GETDATE()) THEN 1 ELSE 0 END), 0) AS CurrentYearCount,
                        ISNULL(SUM(CASE WHEN c.VisibilityType = 'PUBLIC' THEN 1 ELSE 0 END), 0) AS PublicCount,
                        ISNULL(SUM(CASE WHEN c.VisibilityType = 'RESTRICTED' THEN 1 ELSE 0 END), 0) AS RestrictedCount
                    FROM dbo.IA_Documents d
                    INNER JOIN dbo.IA_DocumentCategories c ON d.CategoryID = c.CategoryID
                    WHERE d.IsActive = 1 AND d.CategoryID IN (" + permittedIds + ")";

                using (var cmdStats = new SqlCommand(statsSql, conn))
                using (var rdrStats = cmdStats.ExecuteReader())
                {
                    if (rdrStats.Read())
                    {
                        litTotalDocs.Text = Convert.ToInt32(rdrStats["TotalCount"]).ToString("N0");
                        litCurrentYearDocs.Text = Convert.ToInt32(rdrStats["CurrentYearCount"]).ToString("N0");
                        litPublicDocs.Text = Convert.ToInt32(rdrStats["PublicCount"]).ToString("N0");
                        litRestrictedDocs.Text = Convert.ToInt32(rdrStats["RestrictedCount"]).ToString("N0");
                    }
                }

                // 3. Category Breakdown counts
                string catBreakdownSql = @"
                    SELECT d.CategoryID, COUNT(1) AS DocCount, MAX(d.DocumentDate) AS LatestDate
                    FROM dbo.IA_Documents d
                    WHERE d.IsActive = 1 AND d.CategoryID IN (" + permittedIds + @")
                    GROUP BY d.CategoryID";

                var countDict = new Dictionary<int, Tuple<int, object>>();
                using (var cmdCat = new SqlCommand(catBreakdownSql, conn))
                using (var rdrCat = cmdCat.ExecuteReader())
                {
                    while (rdrCat.Read())
                    {
                        int cid = Convert.ToInt32(rdrCat["CategoryID"]);
                        int cnt = Convert.ToInt32(rdrCat["DocCount"]);
                        object ldate = rdrCat["LatestDate"];
                        countDict[cid] = Tuple.Create(cnt, ldate);
                    }
                }

                foreach (var cat in permittedCats)
                {
                    if (countDict.TryGetValue(cat.CategoryID, out var val))
                    {
                        cat.DocCount = val.Item1;
                        cat.LatestDate = val.Item2;
                    }
                }

                litAuthorizedCatCount.Text = permittedCats.Count.ToString();
                gvCategories.DataSource = permittedCats;
                gvCategories.DataBind();

                // 4. Recently uploaded documents
                string recentSql = @"
                    SELECT TOP 8 d.DocumentID, d.DocumentTitle, d.DocumentReferenceNo, d.UploadedDate, d.FileExtension, c.CategoryName
                    FROM dbo.IA_Documents d
                    INNER JOIN dbo.IA_DocumentCategories c ON d.CategoryID = c.CategoryID
                    WHERE d.IsActive = 1 AND d.CategoryID IN (" + permittedIds + @")
                    ORDER BY d.UploadedDate DESC, d.DocumentID DESC";

                using (var cmdRecent = new SqlCommand(recentSql, conn))
                {
                    var dtRecent = new DataTable();
                    using (var da = new SqlDataAdapter(cmdRecent)) da.Fill(dtRecent);

                    if (dtRecent.Rows.Count > 0)
                    {
                        rptRecentDocs.DataSource = dtRecent;
                        rptRecentDocs.DataBind();
                        pnlNoRecent.Visible = false;
                    }
                    else
                    {
                        rptRecentDocs.DataSource = null;
                        rptRecentDocs.DataBind();
                        pnlNoRecent.Visible = true;
                    }
                }
            }
        }
    }
}

