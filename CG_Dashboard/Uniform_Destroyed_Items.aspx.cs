using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace CG_Dashboard
{
    public partial class Uniform_Destroyed_Items : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!AccessControlService.HasAccess(Request.RawUrl)) { Response.Redirect("~/AccessDenied.aspx"); return; }
            if (IsPostBack) return;
            using (var con = new SqlConnection(ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString))
            using (var cmd = new SqlCommand(@"SELECT h.HandoverReference,s.KitGroup,s.KitSize,d.DestroyedQuantity,
d.InspectionDate,d.InspectedBy,d.InspectionRemarks FROM dbo.Uniform_Destroyed_Items d
JOIN dbo.Uniform_Handover_Details hd ON hd.HandoverDetailID=d.HandoverDetailID
JOIN dbo.Uniform_Handover_Master h ON h.HandoverID=hd.HandoverID
JOIN dbo.UniformSizes s ON s.SizeID=d.SizeID ORDER BY d.InspectionDate DESC", con))
            using (var adapter = new SqlDataAdapter(cmd))
            {
                var table = new DataTable(); adapter.Fill(table);
                gvDestroyed.DataSource = table; gvDestroyed.DataBind();
            }
        }
    }
}
