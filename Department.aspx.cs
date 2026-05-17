using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Employee_Mangment_System
{
    public partial class Department : System.Web.UI.Page
    {
        String connectionString = "Server=(localdb)\\MSSQLLocalDB;Database=EMS;Integrated Security=True";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                LoadDepartments();
        }

        void LoadDepartments()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT DepartmentID, DepartmentName FROM Departments";
                SqlDataAdapter da = new SqlDataAdapter(query, con);

                DataTable dt = new DataTable();
                da.Fill(dt);

                gvDepartments.DataSource = dt;
                gvDepartments.DataBind();
            }
        }

        
        protected void btnAddDept_Click(object sender, EventArgs e)
        {
            string name = txtDeptName.Text.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                lblMsg.Text = "Enter department name.";
                lblMsg.ForeColor = System.Drawing.Color.Red;
                return;
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO Departments(DepartmentName) VALUES(@name)", con);

                cmd.Parameters.AddWithValue("@name", name);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            txtDeptName.Text = "";
            lblMsg.Text = "Department added successfully!";
            lblMsg.ForeColor = System.Drawing.Color.Green;

            LoadDepartments();
        }

       
        protected void gvDepartments_RowDeleting(object sender, System.Web.UI.WebControls.GridViewDeleteEventArgs e)
        {
            int id = Convert.ToInt32(gvDepartments.DataKeys[e.RowIndex].Value);

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(
                    "DELETE FROM Departments WHERE DepartmentID = @id", con);

                cmd.Parameters.AddWithValue("@id", id);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            LoadDepartments();
        }

        
        protected void gvDepartments_RowEditing(object sender, System.Web.UI.WebControls.GridViewEditEventArgs e)
        {
            gvDepartments.EditIndex = e.NewEditIndex;
            LoadDepartments();
        }

       
        protected void gvDepartments_RowCancelingEdit(object sender, System.Web.UI.WebControls.GridViewCancelEditEventArgs e)
        {
            gvDepartments.EditIndex = -1;
            LoadDepartments();
        }

       
        protected void gvDepartments_RowUpdating(object sender, System.Web.UI.WebControls.GridViewUpdateEventArgs e)
        {
            int id = Convert.ToInt32(gvDepartments.DataKeys[e.RowIndex].Value);

            TextBox txtName = (TextBox)gvDepartments.Rows[e.RowIndex].Cells[1].Controls[0];
            string name = txtName.Text.Trim();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(
                    "UPDATE Departments SET DepartmentName=@name WHERE DepartmentID=@id", con);

                cmd.Parameters.AddWithValue("@name", name);
                cmd.Parameters.AddWithValue("@id", id);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            gvDepartments.EditIndex = -1;
            LoadDepartments();
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Response.Redirect("Dashboard.aspx");
        }
    }
}
