//using System;
//using System.Collections.Generic;
//using System.Data.SqlClient;
//using System.Linq;
//using System.Runtime.CompilerServices;
//using System.Web;
//using System.Web.UI;
//using System.Web.UI.WebControls;

//namespace Employee_Mangment_System
//{
//    public partial class login : System.Web.UI.Page
//    {
//        protected void Page_Load(object sender, EventArgs e)
//        {
//            this.UnobtrusiveValidationMode = UnobtrusiveValidationMode.None;
//        }
//        protected void Button1_Click(object sender, EventArgs e)
//        {
//            string Username = TextBox1.Text;
//            string password = TextBox2.Text;

//            string constr = "Server=(localdb)\\MSSQLLocalDB;Database=EMS;Integrated Security=True";
//            SqlConnection conn = new SqlConnection(constr);
//            string query = "Insert into login values('" + Username + "','" + password + "')";
//            SqlCommand cmd = new SqlCommand(query, conn);
//            conn.Open();
//            cmd.ExecuteNonQuery();
//            conn.Close();
//            //TextBox1.Text = Username;
//            //TextBox2.Text = password;
//            Response.Redirect("Dashboard.aspx?");
//        }
//    }
//}

using System;
using System.Web.UI;

namespace Employee_Mangment_System
{
    public partial class login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            this.UnobtrusiveValidationMode = UnobtrusiveValidationMode.None;
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string Username = TextBox1.Text.Trim();
            string password = TextBox2.Text.Trim();

            // --- FIXED ADMIN LOGIN ---
            if (Username == "admin" && password == "12345")
            {
                Response.Redirect("Dashboard.aspx");
            }
            else
            {
                lblError.Text = "Invalid username or password";
            }
        }
    }
}
