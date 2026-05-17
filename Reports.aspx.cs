using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Employee_Mangment_System
{
    public partial class Reports : System.Web.UI.Page
    {
        String connectionString = "Server=(localdb)\\MSSQLLocalDB;Database=EMS;Integrated Security=True";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadEmployeeReport();
                LoadAttendanceReport(DateTime.Now.Date);
                LoadSalaryReport();
                txtRptDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
            }
        }

        void LoadEmployeeReport()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string sql = @"SELECT e.EmpID, e.Name, e.Email, d.DepartmentName
                               FROM Employees e
                               LEFT JOIN Departments d ON e.DepartmentID = d.DepartmentID";
                SqlDataAdapter da = new SqlDataAdapter(sql, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                gvEmpReport.DataSource = dt;
                gvEmpReport.DataBind();
            }
        }

        void LoadAttendanceReport(DateTime date)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string sql = @"SELECT a.AttID, e.Name, a.AttDate, a.Status
                               FROM Attendance a
                               JOIN Employees e ON a.EmpID = e.EmpID
                               WHERE a.AttDate = @dt";
                SqlDataAdapter da = new SqlDataAdapter(sql, con);
                da.SelectCommand.Parameters.AddWithValue("@dt", date.Date);
                DataTable dt = new DataTable();
                da.Fill(dt);
                gvAttendanceReport.DataSource = dt;
                gvAttendanceReport.DataBind();
            }
        }

        void LoadSalaryReport()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string sql = @"SELECT s.SalaryID, e.Name, s.BasicSalary, s.Allowance, s.Deduction, s.NetSalary
                               FROM Salary s
                               JOIN Employees e ON s.EmpID = e.EmpID
                               ORDER BY s.SalaryID DESC";
                SqlDataAdapter da = new SqlDataAdapter(sql, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                gvSalaryReport.DataSource = dt;
                gvSalaryReport.DataBind();
            }
        }

        protected void btnLoadAttendance_Click(object sender, EventArgs e)
        {
            DateTime date;
            if (DateTime.TryParse(txtRptDate.Text, out date))
            {
                LoadAttendanceReport(date);
            }
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Response.Redirect("Dashboard.aspx");
        }
    }
}