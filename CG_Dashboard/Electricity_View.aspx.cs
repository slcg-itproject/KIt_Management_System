using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CG_Dashboard
{
    public partial class Electricity_View : System.Web.UI.Page
    {

        string MSG_RefID, Certified_officer_ID;
        public string getMSG_RefID
        {
            get
            {
                return MSG_RefID;
            }
        }
        public string getCertified_officer_ID
        {
            get
            {
                return Certified_officer_ID;
            }
        }
        string PCGDASHBOARD = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
        string PCGHRMS = ConfigurationManager.ConnectionStrings["CGHRMS"].ConnectionString;
        string strcon = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
        string strcon2 = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Convert.ToString(Session["MSG_RefID"])) ||
                string.IsNullOrWhiteSpace(Convert.ToString(Session["Certified_officer_ID"] ?? Session["Certified_Officer_ID"])))
            { Response.Redirect("~/Inbox.aspx"); return; }
            if (Session["Certified_officer_ID"] == null)
                Session["Certified_officer_ID"] = Session["Certified_Officer_ID"];
            if (IsPostBack) return;
            string MSG_RefID, Certified_officer_ID;
            MSG_RefID = Session["MSG_RefID"].ToString();
            Certified_officer_ID = Session["Certified_officer_ID"].ToString();

            if (Session["MSG_RefID"].Equals("ELB-SLCGFOR24122412"))
            {
                Response.Write("<script>alert(' Welcome ......' ) </script>");

            }


            try
            {

                

                SqlConnection con = new SqlConnection(strcon);
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();

                }
                SqlCommand cmd = new SqlCommand("SELECT Invoice_Number,Account_Number,Certified_Officer,Remarks FROM Electricity_Forward WHERE MSG_RefID=@reference AND Certified_Officer_ID=@officer", con);
                cmd.Parameters.AddWithValue("@reference", MSG_RefID);
                cmd.Parameters.AddWithValue("@officer", Certified_officer_ID);
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.HasRows)
                {
                    while (dr.Read())
                    {

                        
                        Label2.Text = dr.GetValue(0).ToString();
                        Label7.Text = dr.GetValue(1).ToString();
                        TextBox1.Text = dr.GetValue(3).ToString();
                        Label4.Text = dr.GetValue(2).ToString();
                    }

                    SqlConnection con1 = new SqlConnection(strcon2);
                    if (con1.State == ConnectionState.Open)
                    {
                        con1.Close();
                    }
                    con1.Open();
                    SqlCommand cmd1 = con1.CreateCommand();
                    cmd1.CommandType = CommandType.Text;
                    cmd1.CommandText = "SELECT Invoice_Number,Invoice FROM SLCG_Electricity_Masterbill WHERE Invoice_Number=@invoice";
                    cmd1.Parameters.AddWithValue("@invoice", Label2.Text);
                    cmd1.ExecuteNonQuery();
                    DataTable dt1 = new DataTable();
                    SqlDataAdapter da1 = new SqlDataAdapter(cmd1);
                    da1.Fill(dt1);
                    GridView2.DataSource = dt1;
                    GridView2.DataBind();
                    con1.Close();

                }
                else
                {
                    Response.Write("<script>alert('Invalid credentials or Please Contact SLCG IT Department for Account Activation');</script>");
                }

            }
            catch (Exception ex)
            {

            }

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            if (!AccessControlService.HasActions(Request.RawUrl)) { Response.Redirect("~/AccessDenied.aspx"); return; }
            string msgRefId = Session["MSG_RefID"].ToString();
            string certifiedOfficerId = Session["Certified_officer_ID"].ToString();

            string constr = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;

            using (SqlConnection con = new SqlConnection(constr))
            {
                con.Open();
                SqlTransaction tran = con.BeginTransaction();

                try
                {
                    // Update INBOX
                    SqlCommand cmdInbox = new SqlCommand(
                        @"UPDATE INBOX
              SET MSG_Status = 'Authorized'
              WHERE MSG_RefID = @MSG_RefID
                AND Certified_officer_ID = @Certified_officer_ID",
                        con, tran);

                    cmdInbox.Parameters.AddWithValue("@MSG_RefID", msgRefId);
                    cmdInbox.Parameters.AddWithValue("@Certified_officer_ID", certifiedOfficerId);
                    cmdInbox.ExecuteNonQuery();

                    // Update Electricity_Forward
                    DateTime currentDateTime = DateTime.Now;

                    SqlCommand cmdElectricity = new SqlCommand(
                        @"UPDATE Electricity_Forward
      SET Bill_Status = @BillStatus,
          Authorise_Date = @AuthoriseDate
      WHERE MSG_RefID = @MSG_RefID
        AND Certified_Officer_ID = @Certified_officer_ID",
                        con, tran);

                    cmdElectricity.Parameters.AddWithValue("@BillStatus", "Authorized");
                    cmdElectricity.Parameters.AddWithValue("@AuthoriseDate", currentDateTime);
                    cmdElectricity.Parameters.AddWithValue("@MSG_RefID", msgRefId);
                    cmdElectricity.Parameters.AddWithValue("@Certified_officer_ID", certifiedOfficerId);
                    cmdElectricity.ExecuteNonQuery();
                    tran.Commit();
                }
                catch
                {
                    tran.Rollback();
                    throw;
                }
                ScriptManager.RegisterStartupScript(
    this,
    this.GetType(),
    "authSuccess",
    @"alert('Invoice Authorized Successfully');
      if (window.opener && !window.opener.closed) {
          window.opener.location.href = 'Inbox.aspx';
      }
      window.close();",
    true
);


            }

        }

        protected void DownloadFile(object sender, EventArgs e)
        {
            string invoiceNumber = (sender as LinkButton).CommandArgument;

            byte[] bytes = null;
            string documentName = "";

            string query = @"SELECT Invoice, Document_Name 
                     FROM SLCG_Electricity_Masterbill 
                     WHERE Invoice_Number = @Invoice_Number";

            string constr = ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;

            using (SqlConnection con = new SqlConnection(constr))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@Invoice_Number", invoiceNumber);

                con.Open();
                using (SqlDataReader sdr = cmd.ExecuteReader())
                {
                    if (sdr.Read())
                    {
                        bytes = (byte[])sdr["Invoice"];
                        documentName = sdr["Document_Name"].ToString();
                    }
                }
            }

            if (bytes != null)
            {
                Response.Clear();
                Response.Buffer = true;
                Response.Cache.SetCacheability(HttpCacheability.NoCache);
                Response.ContentType = "application/octet-stream";
                Response.AddHeader("Content-Disposition", "attachment; filename=" + documentName);
                Response.BinaryWrite(bytes);
                Response.Flush();
                Response.End();
            }
        }

    }
}
