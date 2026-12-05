using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

namespace CG_Dashboard
{
    public partial class CourseManagement : System.Web.UI.Page
    {
        string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["CGDash"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadCourses();
            }
        }

        private void LoadCourses()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "SELECT Course_ID, Course_NAME, Course_Type, Duration_From, Duration_To, Course_Location FROM Course_Register ORDER BY Duration_From DESC";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    gvCourses.DataSource = dt;
                    gvCourses.DataBind();

                    // Update total courses count
                    litTotalCourses.Text = dt.Rows.Count.ToString();
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading courses: " + ex.Message, "danger");
            }
        }

        private bool IsCourseNameExists(string courseName, int excludeCourseId = 0)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT COUNT(*) FROM Course_Register WHERE Course_NAME = @Name AND Course_ID != @ExcludeId";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Name", courseName.Trim());
                cmd.Parameters.AddWithValue("@ExcludeId", excludeCourseId);

                conn.Open();
                int count = Convert.ToInt32(cmd.ExecuteScalar());
                conn.Close();

                return count > 0;
            }
        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            // Server-side validation
            if (string.IsNullOrWhiteSpace(txtCourseName.Text))
            {
                ShowMessage("❌ Course name is required", "danger");
                return;
            }

            // Check for duplicate course name
            if (IsCourseNameExists(txtCourseName.Text.Trim()))
            {
                ShowMessage("⚠️ A course with the same name already exists! Please use a different course name.", "danger");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = @"INSERT INTO Course_Register (Course_NAME, Course_Type, Duration_From, Duration_To, Course_Location) 
                                     VALUES (@Name, @Type, @From, @To, @Location)";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Name", txtCourseName.Text.Trim());
                    cmd.Parameters.AddWithValue("@Type", ddlCourseType.SelectedValue);
                    cmd.Parameters.AddWithValue("@From", DateTime.Parse(txtStartDate.Text));
                    cmd.Parameters.AddWithValue("@To", DateTime.Parse(txtEndDate.Text));
                    cmd.Parameters.AddWithValue("@Location", txtLocation.Text.Trim());

                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();
                    conn.Close();

                    if (rows > 0)
                    {
                        ClearForm();
                        LoadCourses();
                        ShowMessage("✅ Course registered successfully!", "success");
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("❌ Error: " + ex.Message, "danger");
            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            if (hfCourseId.Value == "0")
            {
                ShowMessage("⚠️ Please select a course to update.", "warning");
                return;
            }

            // Server-side validation
            if (string.IsNullOrWhiteSpace(txtCourseName.Text))
            {
                ShowMessage("❌ Course name is required", "danger");
                return;
            }

            int courseId = Convert.ToInt32(hfCourseId.Value);

            // Check for duplicate course name (excluding current course)
            if (IsCourseNameExists(txtCourseName.Text.Trim(), courseId))
            {
                ShowMessage("⚠️ A course with the same name already exists! Please use a different course name.", "danger");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = @"UPDATE Course_Register 
                                     SET Course_NAME = @Name, Course_Type = @Type, Duration_From = @From, Duration_To = @To, Course_Location = @Location 
                                     WHERE Course_ID = @ID";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@ID", courseId);
                    cmd.Parameters.AddWithValue("@Name", txtCourseName.Text.Trim());
                    cmd.Parameters.AddWithValue("@Type", ddlCourseType.SelectedValue);
                    cmd.Parameters.AddWithValue("@From", DateTime.Parse(txtStartDate.Text));
                    cmd.Parameters.AddWithValue("@To", DateTime.Parse(txtEndDate.Text));
                    cmd.Parameters.AddWithValue("@Location", txtLocation.Text.Trim());

                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();
                    conn.Close();

                    if (rows > 0)
                    {
                        ClearForm();
                        LoadCourses();
                        ShowMessage("✅ Course updated successfully!", "success");
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("❌ Error: " + ex.Message, "danger");
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
            ShowMessage("🧹 Form has been cleared", "info");
        }

        private void ClearForm()
        {
            txtCourseName.Text = "";
            ddlCourseType.SelectedIndex = 0;
            txtStartDate.Text = "";
            txtEndDate.Text = "";
            txtLocation.Text = "";
            hfCourseId.Value = "0";
        }

        protected void gvCourses_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "EditCourse")
            {
                int courseId = Convert.ToInt32(e.CommandArgument);
                LoadCourseForEdit(courseId);
            }
            else if (e.CommandName == "DeleteCourse")
            {
                int courseId = Convert.ToInt32(e.CommandArgument);
                DeleteCourse(courseId);
            }
        }

        private void LoadCourseForEdit(int courseId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "SELECT Course_NAME, Course_Type, Duration_From, Duration_To, Course_Location FROM Course_Register WHERE Course_ID = @ID";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@ID", courseId);
                    conn.Open();
                    SqlDataReader dr = cmd.ExecuteReader();
                    if (dr.Read())
                    {
                        txtCourseName.Text = dr["Course_NAME"].ToString();
                        ddlCourseType.SelectedValue = dr["Course_Type"].ToString();
                        txtStartDate.Text = Convert.ToDateTime(dr["Duration_From"]).ToString("yyyy-MM-dd");
                        txtEndDate.Text = Convert.ToDateTime(dr["Duration_To"]).ToString("yyyy-MM-dd");
                        txtLocation.Text = dr["Course_Location"].ToString();
                        hfCourseId.Value = courseId.ToString();
                    }
                    dr.Close();
                    conn.Close();
                }
                ShowMessage("✏️ Edit mode: Update the details and click Update. Note: Course name must be unique.", "info");
            }
            catch (Exception ex)
            {
                ShowMessage("❌ Error loading course: " + ex.Message, "danger");
            }
        }

        private void DeleteCourse(int courseId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "DELETE FROM Course_Register WHERE Course_ID = @ID";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@ID", courseId);
                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();
                    conn.Close();

                    if (rows > 0)
                    {
                        LoadCourses();
                        ShowMessage("✅ Course deleted successfully!", "success");
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("❌ Error deleting course: " + ex.Message, "danger");
            }
        }

        protected void gvCourses_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                // Add badge styling for course type
                Label lblType = (Label)e.Row.FindControl("lblTypeBadge");
                if (lblType != null)
                {
                    string courseType = lblType.Text;
                    if (courseType == "Local")
                    {
                        lblType.CssClass = "badge-local";
                        lblType.Text = "🏠 Local";
                    }
                    else if (courseType == "Foreign")
                    {
                        lblType.CssClass = "badge-foreign";
                        lblType.Text = "🌍 Foreign";
                    }
                }
            }
        }

        private void ShowMessage(string message, string type)
        {
            lblMessage.Text = message;
            switch (type)
            {
                case "success":
                    lblMessage.ForeColor = System.Drawing.Color.Green;
                    break;
                case "warning":
                    lblMessage.ForeColor = System.Drawing.Color.Orange;
                    break;
                case "danger":
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                    break;
                default:
                    lblMessage.ForeColor = System.Drawing.Color.Blue;
                    break;
            }
        }
    }
}