using Employee_Mangment_System;
using System;
using System.Data;
using System.Data.SqlClient;

namespace Employee_Mangment_System
{
    public partial class Attendance : System.Web.UI.Page
    {
        String connectionString = "Server=(localdb)\\MSSQLLocalDB;Database=EMS;Integrated Security=True";
       
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadEmployees();
                LoadAttendance();
                txtDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
            }
        }

        void LoadEmployees()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT EmpID, Name FROM Employeee", con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                ddlEmployee.DataSource = dt;
                ddlEmployee.DataTextField = "Name";
                ddlEmployee.DataValueField = "EmpID";
                ddlEmployee.DataBind();
                ddlEmployee.Items.Insert(0, new System.Web.UI.WebControls.ListItem("--Select Employee--", "0"));
            }
        }

        void LoadAttendance()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string sql = @"SELECT a.AttID, e.Name, a.AttDate, a.Status
                               FROM Attendances a
                               JOIN Employeee e ON a.EmpID = e.EmpID
                               ORDER BY a.AttDate DESC";
                SqlDataAdapter da = new SqlDataAdapter(sql, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                gvAttendance.DataSource = dt;
                gvAttendance.DataBind();
            }
        }

        protected void btnMark_Click(object sender, EventArgs e)
        {
            int empId = 0;
            int.TryParse(ddlEmployee.SelectedValue, out empId);
            if (empId == 0) { lblMsg.Text = "Select employee"; return; }

            DateTime date;
            if (!DateTime.TryParse(txtDate.Text, out date)) { lblMsg.Text = "Enter valid date"; return; }

            string status = ddlStatus.SelectedValue;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                // prevent duplicate entry for same date & employee
                SqlCommand check = new SqlCommand("SELECT COUNT(*) FROM Attendances WHERE EmpID=@emp AND AttDate=@dt", con);
                check.Parameters.AddWithValue("@emp", empId);
                check.Parameters.AddWithValue("@dt", date.Date);
                con.Open();
                int exists = Convert.ToInt32(check.ExecuteScalar());
                if (exists > 0)
                {
                    lblMsg.Text = "Attendance for this employee on this date already exists.";
                    con.Close();
                    return;
                }

                SqlCommand cmd = new SqlCommand("INSERT INTO Attendances (EmpID, AttDate, Status) VALUES (@emp,@dt,@st)", con);
                cmd.Parameters.AddWithValue("@emp", empId);
                cmd.Parameters.AddWithValue("@dt", date.Date);
                cmd.Parameters.AddWithValue("@st", status);
                cmd.ExecuteNonQuery();
                con.Close();
            }

            lblMsg.Text = "Attendance saved.";
            LoadAttendance();
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Response.Redirect("Dashboard.aspx");
        }
    }
}
