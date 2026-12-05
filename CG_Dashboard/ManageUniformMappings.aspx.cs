using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CG_Dashboard
{
    public partial class ManageUniformMappings : System.Web.UI.Page
    {
        string strcon = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadDropDowns();
                LoadMappings();
            }
        }

        private void LoadDropDowns()
        {
            // Load Uniform Sizes
            string sizeQuery = @"
                SELECT SizeID, KitGroup + ' - ' + KitSize + ' (' + Gender + ')' AS DisplayText
                FROM UniformSizes
                WHERE IsActive = 1
                ORDER BY KitGroup, Priority";

            DataTable sizeDt = GetData(sizeQuery);
            ddlSize.DataSource = sizeDt;
            ddlSize.DataTextField = "DisplayText";
            ddlSize.DataValueField = "SizeID";
            ddlSize.DataBind();
            ddlSize.Items.Insert(0, new ListItem("-- Select Size --", "0"));

            // Load Stock Items
            string stockQuery = @"
                SELECT DISTINCT ItemCode, ItemName + ' (' + ItemCode + ')' AS ItemName
                FROM Stock
                WHERE Quantity > 0
                ORDER BY ItemName";

            DataTable stockDt = GetData(stockQuery);
            ddlStock.DataSource = stockDt;
            ddlStock.DataTextField = "ItemName";
            ddlStock.DataValueField = "ItemCode";
            ddlStock.DataBind();
            ddlStock.Items.Insert(0, new ListItem("-- Select Stock Item --", ""));
        }

        private void LoadMappings()
        {
            string query = @"
                SELECT 
                    m.MappingID,
                    m.SizeID,
                    m.ItemCode,
                    u.KitGroup,
                    u.KitSize,
                    s.ItemName
                FROM UniformSizeStockMapping m
                INNER JOIN UniformSizes u ON m.SizeID = u.SizeID
                OUTER APPLY (SELECT TOP 1 ItemName FROM Stock s WHERE s.ItemCode = m.ItemCode ORDER BY s.StockID DESC) s
                ORDER BY u.KitGroup, u.Priority";

            DataTable dt = GetData(query);
            gvMappings.DataSource = dt;
            gvMappings.DataBind();
        }

        protected void btnAddMapping_Click(object sender, EventArgs e)
        {
            if (!AccessControlService.HasActions(Request.RawUrl)) { Response.Redirect("~/AccessDenied.aspx"); return; }
            try
            {
                int sizeId = Convert.ToInt32(ddlSize.SelectedValue);
                string itemCode = ddlStock.SelectedValue;

                if (sizeId == 0 || string.IsNullOrEmpty(itemCode))
                {
                    lblError.Text = "Please select both a Size and a Stock Item.";
                    lblMessage.Text = "";
                    return;
                }

                // Check if mapping already exists
                string checkQuery = "SELECT COUNT(*) FROM UniformSizeStockMapping WHERE SizeID = @SizeID";
                int count = Convert.ToInt32(ExecuteScalar(checkQuery, new Dictionary<string, object> { { "@SizeID", sizeId } }));

                if (count > 0)
                {
                    lblError.Text = "A mapping for this size already exists. Please delete the existing one first.";
                    lblMessage.Text = "";
                    return;
                }

                string insertQuery = @"
                    INSERT INTO UniformSizeStockMapping (SizeID, ItemCode, CreatedBy)
                    VALUES (@SizeID, @ItemCode, @CreatedBy)";

                Dictionary<string, object> parameters = new Dictionary<string, object>();
                parameters.Add("@SizeID", sizeId);
                parameters.Add("@ItemCode", itemCode);
                parameters.Add("@CreatedBy", Session["NIC_Number"]?.ToString() ?? "System");

                int result = ExecuteNonQuery(insertQuery, parameters);

                if (result > 0)
                {
                    lblMessage.Text = "Mapping added successfully!";
                    lblError.Text = "";
                    LoadMappings();
                    LoadDropDowns();
                }
            }
            catch (Exception ex)
            {
                lblError.Text = "Error adding mapping: " + ex.Message;
                lblMessage.Text = "";
            }
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadMappings();
            LoadDropDowns();
            lblMessage.Text = "";
            lblError.Text = "";
        }

        protected void gvMappings_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "DeleteMapping")
            {
                if (!AccessControlService.HasActions(Request.RawUrl)) { Response.Redirect("~/AccessDenied.aspx"); return; }
                try
                {
                    int mappingId = Convert.ToInt32(e.CommandArgument);
                    string deleteQuery = "DELETE FROM UniformSizeStockMapping WHERE MappingID = @MappingID";

                    int result = ExecuteNonQuery(deleteQuery, new Dictionary<string, object> { { "@MappingID", mappingId } });

                    if (result > 0)
                    {
                        lblMessage.Text = "Mapping deleted successfully!";
                        lblError.Text = "";
                        LoadMappings();
                        LoadDropDowns();
                    }
                }
                catch (Exception ex)
                {
                    lblError.Text = "Error deleting mapping: " + ex.Message;
                    lblMessage.Text = "";
                }
            }
        }

        private DataTable GetData(string query)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(strcon))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }
            return dt;
        }

        private int ExecuteNonQuery(string query, Dictionary<string, object> parameters)
        {
            using (SqlConnection conn = new SqlConnection(strcon))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    foreach (var param in parameters)
                    {
                        cmd.Parameters.AddWithValue(param.Key, param.Value ?? DBNull.Value);
                    }
                    conn.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        private object ExecuteScalar(string query, Dictionary<string, object> parameters)
        {
            using (SqlConnection conn = new SqlConnection(strcon))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    foreach (var param in parameters)
                    {
                        cmd.Parameters.AddWithValue(param.Key, param.Value ?? DBNull.Value);
                    }
                    conn.Open();
                    return cmd.ExecuteScalar();
                }
            }
        }
    }
}
