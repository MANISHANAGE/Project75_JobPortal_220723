using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Project75_JobPortal_220723.Admin
{
    public partial class Registration_Admin : System.Web.UI.Page
    {
     SqlConnection con = new SqlConnection("Data Source=LAPTOP-8E1LD448\\SQLEXPRESS; initial catalog=DB_JOBPORTAL_2026; integrated security=true");

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ShowGender();
            }
        }
        public void ShowGender()
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("Admin_proc", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@action", "Gender_ADMIN");
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            con.Close();
            rblgender.DataValueField = "gender_id";
            rblgender.DataTextField = "gender_name";
            rblgender.DataSource = dt;
            rblgender.DataBind();
        }

        public void Clear()
        {
            txtname.Text = "";
            rblgender.ClearSelection();
            txtemail.Text = "";
            txtpass.Text = "";
            btnregister.Text = "Register";
        }

        protected void btnregister_Click(object sender, EventArgs e)
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("Admin_proc", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@action", "Insert_ADMIN");
            cmd.Parameters.AddWithValue("@admin_Name", txtname.Text);
            cmd.Parameters.AddWithValue("@admin_Gender", rblgender.SelectedValue);
            cmd.Parameters.AddWithValue("@admin_Email_id", txtemail.Text);
            cmd.Parameters.AddWithValue("@admin_Password", txtpass.Text);
            cmd.ExecuteNonQuery();
            con.Close();
            Clear();
        }
    }
}