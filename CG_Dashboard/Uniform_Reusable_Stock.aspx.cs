using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace CG_Dashboard
{
    public partial class Uniform_Reusable_Stock : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!AccessControlService.HasAccess(Request.RawUrl)) { Response.Redirect("~/AccessDenied.aspx"); return; }
            if (IsPostBack) return;
            using (var con = new SqlConnection(ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString))
            using (var cmd = new SqlCommand(@"SELECT s.KitGroup,s.KitSize,SUM(r.ReceivedQuantity) AS ReceivedQuantity,
SUM(r.AvailableQuantity) AS AvailableQuantity FROM dbo.Uniform_Reusable_Stock r
JOIN dbo.UniformSizes s ON s.SizeID=r.SizeID GROUP BY s.KitGroup,s.KitSize
ORDER BY s.KitGroup,s.KitSize", con))
            using (var adapter = new SqlDataAdapter(cmd))
            {
                var table = new DataTable(); adapter.Fill(table);
                gvStock.DataSource = table; gvStock.DataBind();
            }
            using (var con = new SqlConnection(ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString))
            using (var cmd = new SqlCommand(@"SELECT t.PerformedDate,s.KitGroup,s.KitSize,
t.TransactionType,t.QuantityDelta,t.SourceReference,t.PerformedBy
FROM dbo.Uniform_Reusable_Stock_Transactions t
JOIN dbo.Uniform_Reusable_Stock r ON r.ReusableStockID=t.ReusableStockID
JOIN dbo.UniformSizes s ON s.SizeID=r.SizeID
ORDER BY t.PerformedDate DESC,t.TransactionID DESC", con))
            using (var adapter = new SqlDataAdapter(cmd))
            {
                var table = new DataTable(); adapter.Fill(table);
                gvTransactions.DataSource = table; gvTransactions.DataBind();
            }
        }
    }
}
