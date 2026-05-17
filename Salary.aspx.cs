using System;
using System.Data;
using System.Data.SqlClient;

namespace Employee_Mangment_System
{
    public partial class Salary : System.Web.UI.Page
    {
        String connectionString = "Server=(localdb)\\MSSQLLocalDB;Database=EMS;Integrated Security=True";


        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadEmployees();
                LoadSalaries();
            }
        }

        void LoadEmployees()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT EmpID, Name FROM Employeee", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                ddlEmpSalary.DataSource = dt;
                ddlEmpSalary.DataTextField = "Name";
                ddlEmpSalary.DataValueField = "EmpID";
                ddlEmpSalary.DataBind();
                ddlEmpSalary.Items.Insert(0, new System.Web.UI.WebControls.ListItem("--Select Employee--", "0"));
            }
        }

        void LoadSalaries()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string sql = @"SELECT s.SalaryID, e.Name, s.BasicSalary, s.Allowance, s.Deduction, s.NetSalary
                               FROM Salarys s
                               JOIN Employeee e ON s.EmpID = e.EmpID
                               ORDER BY s.SalaryID DESC";
                SqlDataAdapter da = new SqlDataAdapter(sql, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                gvSalary.DataSource = dt;
                gvSalary.DataBind();
            }
        }

        protected void btnSaveSalary_Click(object sender, EventArgs e)
        {
            int empId = 0;
            int.TryParse(ddlEmpSalary.SelectedValue, out empId);
            if (empId == 0) { lblMsg.Text = "Select employee"; return; }

            decimal basic = 0, allowance = 0, deduction = 0;
            decimal.TryParse(txtBasic.Text.Trim(), out basic);
            decimal.TryParse(txtAllowance.Text.Trim(), out allowance);
            decimal.TryParse(txtDeduction.Text.Trim(), out deduction);

            decimal net = basic + allowance - deduction;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO Salarys (EmpID, BasicSalary, Allowance, Deduction, NetSalary) VALUES (@emp,@basic,@allow,@ded,@net)", con);
                cmd.Parameters.AddWithValue("@emp", empId);
                cmd.Parameters.AddWithValue("@basic", basic);
                cmd.Parameters.AddWithValue("@allow", allowance);
                cmd.Parameters.AddWithValue("@ded", deduction);
                cmd.Parameters.AddWithValue("@net", net);
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }

            txtBasic.Text = txtAllowance.Text = txtDeduction.Text = "";
            ddlEmpSalary.SelectedIndex = 0;
            lblMsg.Text = "Salary record saved.";
            LoadSalaries();
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Response.Redirect("Dashboard.aspx");
        }
    }
}
