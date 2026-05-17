//using System;
//using System.Data;
//using System.Data.SqlClient;
//using System.Web.UI.WebControls;

//namespace EMS
//{
//    public partial class Employee : System.Web.UI.Page
//    {
//        String connectionString = "Server=(localdb)\\MSSQLLocalDB;Database=EMS;Integrated Security=True";

//        protected void Page_Load(object sender, EventArgs e)
//        {
//            if (!IsPostBack)
//            {
//                LoadDepartments();
//                LoadEmployees();
//            }
//        }

//        void LoadDepartments()
//        {
//            using (SqlConnection con = new SqlConnection(connectionString))
//            {
//                SqlDataAdapter da = new SqlDataAdapter("SELECT DepartmentID, DepartmentName FROM Departments", con);
//                DataTable dt = new DataTable();
//                da.Fill(dt);

//                ddlDept.DataSource = dt;
//                ddlDept.DataTextField = "DepartmentName";
//                ddlDept.DataValueField = "DepartmentID";
//                ddlDept.DataBind();

//                ddlDept.Items.Insert(0, new ListItem("--Select Dept--", "0"));
//            }
//        }

//        void LoadEmployees()
//        {
//            using (SqlConnection con = new SqlConnection(connectionString))
//            {
//                string sql = @"SELECT e.EmpID, e.Name, e.Email, e.Gender, e.Phone, d.DepartmentName
//                               FROM Employees e
//                               LEFT JOIN Departments d ON e.DepartmentID = d.DepartmentID";
//                SqlDataAdapter da = new SqlDataAdapter(sql, con);
//                DataTable dt = new DataTable();
//                da.Fill(dt);
//                gvEmployees.DataSource = dt;
//                gvEmployees.DataBind();
//            }
//        }

//        protected void btnAdd_Click(object sender, EventArgs e)
//        {
//            string name = txtName.Text.Trim();
//            string email = txtEmail.Text.Trim();
//            string gender = ddlGender.SelectedValue;
//            string phone = txtPhone.Text.Trim();
//            int deptId = 0;
//            int.TryParse(ddlDept.SelectedValue, out deptId);

//            if (string.IsNullOrEmpty(name) || deptId == 0)
//            {
//                lblMsg.Text = "Name and Department are required.";
//                return;
//            }

//            using (SqlConnection con = new SqlConnection(connectionString))
//            {
//                SqlCommand cmd = new SqlCommand("INSERT INTO Employees (Name, Email, Gender, Phone, DepartmentID) VALUES (@n,@e,@g,@p,@d)", con);
//                cmd.Parameters.AddWithValue("@n", name);
//                cmd.Parameters.AddWithValue("@e", email);
//                cmd.Parameters.AddWithValue("@g", gender);
//                cmd.Parameters.AddWithValue("@p", phone);
//                cmd.Parameters.AddWithValue("@d", deptId);
//                con.Open();
//                cmd.ExecuteNonQuery();
//                con.Close();
//            }

//            txtName.Text = txtEmail.Text = txtPhone.Text = "";
//            ddlGender.SelectedIndex = 0;
//            ddlDept.SelectedIndex = 0;
//            lblMsg.Text = "Employee added.";
//            LoadEmployees();
//        }

//        protected void gvEmployees_RowDeleting(object sender, GridViewDeleteEventArgs e)
//        {
//            int id = Convert.ToInt32(gvEmployees.DataKeys[e.RowIndex].Value);
//            using (SqlConnection con = new SqlConnection(connectionString))
//            {
//                SqlCommand cmd = new SqlCommand("DELETE FROM Employees WHERE EmpID=@id", con);
//                cmd.Parameters.AddWithValue("@id", id);
//                con.Open();
//                cmd.ExecuteNonQuery();
//                con.Close();
//            }
//            LoadEmployees();
//        }


//        protected void btnBack_Click(object sender, EventArgs e)
//        {
//            Response.Redirect("Dashboard.aspx");
//        }
//    }
//}
using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

namespace EMS
{
    public partial class Employee : System.Web.UI.Page
    {
        String connectionString = "Server=(localdb)\\MSSQLLocalDB;Database=EMS;Integrated Security=True";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadDepartments();
                LoadEmployees();

                // Role-based permissions: hide Add/Edit/Delete for Employees
                if (Session["Role"] != null && Session["Role"].ToString() == "Employeee")
                {
                    btnAdd.Visible = false;
                    gvEmployees.Columns[6].Visible = false; // Edit button
                    gvEmployees.Columns[7].Visible = false; // Delete button
                }
            }
        }

        void LoadDepartments()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT DepartmentID, DepartmentName FROM Departments", con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                ddlDept.DataSource = dt;
                ddlDept.DataTextField = "DepartmentName";
                ddlDept.DataValueField = "DepartmentID";
                ddlDept.DataBind();

                ddlDept.Items.Insert(0, new ListItem("--Select Dept--", "0"));
            }
        }

        void LoadEmployees()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string sql = @"SELECT e.EmpID, e.Name, e.Email, e.Gender, e.Phone, d.DepartmentName
                               FROM Employeee e
                               LEFT JOIN Departments d ON e.DepartmentID = d.DepartmentID";
                SqlDataAdapter da = new SqlDataAdapter(sql, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                gvEmployees.DataSource = dt;
                gvEmployees.DataBind();
            }
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string gender = ddlGender.SelectedValue;
            string phone = txtPhone.Text.Trim();
            int deptId = 0;
            int.TryParse(ddlDept.SelectedValue, out deptId);

            if (string.IsNullOrEmpty(name) || deptId == 0)
            {
                lblMsg.Text = "Name and Department are required.";
                return;
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO Employeee (Name, Email, Gender, Phone, DepartmentID) VALUES (@n,@e,@g,@p,@d)", con);
                cmd.Parameters.AddWithValue("@n", name);
                cmd.Parameters.AddWithValue("@e", email);
                cmd.Parameters.AddWithValue("@g", gender);
                cmd.Parameters.AddWithValue("@p", phone);
                cmd.Parameters.AddWithValue("@d", deptId);
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }

            txtName.Text = txtEmail.Text = txtPhone.Text = "";
            ddlGender.SelectedIndex = 0;
            ddlDept.SelectedIndex = 0;
            lblMsg.Text = "Employee added.";
            LoadEmployees();
        }

        protected void gvEmployees_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int id = Convert.ToInt32(gvEmployees.DataKeys[e.RowIndex].Value);
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM Employeee WHERE EmpID=@id", con);
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }
            LoadEmployees();
        }

        protected void gvEmployees_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gvEmployees.EditIndex = e.NewEditIndex;
            LoadEmployees();
        }

        protected void gvEmployees_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvEmployees.EditIndex = -1;
            LoadEmployees();
        }

        protected void gvEmployees_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            int empId = Convert.ToInt32(gvEmployees.DataKeys[e.RowIndex].Value);
            GridViewRow row = gvEmployees.Rows[e.RowIndex];

            string name = ((TextBox)row.Cells[1].Controls[0]).Text.Trim();
            string email = ((TextBox)row.Cells[2].Controls[0]).Text.Trim();
            string gender = ((TextBox)row.Cells[3].Controls[0]).Text.Trim();
            string phone = ((TextBox)row.Cells[4].Controls[0]).Text.Trim();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string sql = "UPDATE Employeee SET Name=@n, Email=@e, Gender=@g, Phone=@p WHERE EmpID=@id";
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@n", name);
                cmd.Parameters.AddWithValue("@e", email);
                cmd.Parameters.AddWithValue("@g", gender);
                cmd.Parameters.AddWithValue("@p", phone);
                cmd.Parameters.AddWithValue("@id", empId);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }

            gvEmployees.EditIndex = -1;
            LoadEmployees();
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Response.Redirect("Dashboard.aspx");
        }
    }
}
