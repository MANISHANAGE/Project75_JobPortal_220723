using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;

namespace Project75_JobPortal_220723.Admin
{
    public partial class Manage_JobLocation : System.Web.UI.Page
    {
    SqlConnection con = new SqlConnection("Data Source=LAPTOP-8E1LD448\\SQLEXPRESS; initial catalog=DB_JOBPORTAL_2026; integrated security=true");

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindJobLocation();
            }
        }
        public void BindJobLocation()
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("MNGJobLocation_proc", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@action", "SELECT_JobLocation");
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            con.Close();
            Gvjoblocation.DataSource = dt;
            Gvjoblocation.DataBind();
        }
        public void Clear()
        {
            txtlocation.Text = "";
            btnsave.Text = "Save";
        }

        protected void btnsave_Click1(object sender, EventArgs e)
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("MNGJobLocation_proc", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@action", "INSERT_JobLocation");
            cmd.Parameters.AddWithValue("@jl_name", txtlocation.Text);
            cmd.ExecuteNonQuery();
            con.Close();
            BindJobLocation();
            Clear();
        }
    }
}