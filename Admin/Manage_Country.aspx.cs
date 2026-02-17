using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Project75_JobPortal_220723.Admin
{
    public partial class Manage_Country : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection("Data Source=LAPTOP-8E1LD448\\SQLEXPRESS; initial catalog=DB_JOBPORTAL_2026; integrated security=true");

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindCountry();
            }
        }
        public void BindCountry()
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("MNGCountry_proc", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@action", "SELECT_Country");
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            con.Close();
            Gvcountry.DataSource = dt;
            Gvcountry.DataBind();
        }
        public void Clear()
        {
            txtcountry.Text = "";
            btnsave.Text = "Save";
        }
        protected void btnsave_Click1(object sender, EventArgs e)
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("MNGCountry_proc", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@action", "INSERT_Country");
            cmd.Parameters.AddWithValue("@country_name", txtcountry.Text);
            cmd.ExecuteNonQuery();
            con.Close();
            BindCountry();
            Clear();
        }
    }

}