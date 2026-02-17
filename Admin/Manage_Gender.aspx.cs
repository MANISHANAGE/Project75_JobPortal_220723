using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Project75_JobPortal_220723.Admin
{
    public partial class Manage_Gender : System.Web.UI.Page
    {
     SqlConnection con = new SqlConnection("Data Source=LAPTOP-8E1LD448\\SQLEXPRESS; initial catalog=DB_JOBPORTAL_2026; integrated security=true");
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindGender();
            }
        }

        public void BindGender()
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("MNGGender_proc", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@action", "SELECT_Gender");
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            con.Close();
            Gvgender.DataSource = dt;
            Gvgender.DataBind();
        }
        public void Clear()
        {
            txtgender.Text="";
            btnsave.Text = "Save";
        }

        protected void btnsave_Click(object sender, EventArgs e)
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("MNGGender_proc", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@action", "INSERT_Gender");
            cmd.Parameters.AddWithValue("@gender_name", txtgender.Text);
            cmd.ExecuteNonQuery();
            con.Close();
            BindGender();
            Clear();
        }
    }
}