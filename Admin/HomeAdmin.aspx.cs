using Project75_JobPortal_220723.JobRecruiter;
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
    public partial class HomeAdmin : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection("Data Source=LAPTOP-8E1LD448\\SQLEXPRESS; initial catalog=DB_JOBPORTAL_2026; integrated security=true");
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindAdmin();                               //Show();
            }
        }
        public void BindAdmin()
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("Admin_proc", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@action", "SELECT_ADMIN");
            cmd.Parameters.AddWithValue("@admin_Id", Session["ADMINID"]);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            con.Close();
            lblname.Text = dt.Rows[0]["admin_Name"].ToString();
            lblgender.Text = dt.Rows[0]["gender_name"].ToString();
            lblemail.Text = dt.Rows[0]["admin_Email_id"].ToString();
            lblpassword.Text = dt.Rows[0]["admin_Password"].ToString();
            lbladmindate.Text = dt.Rows[0]["Inserted_Date"].ToString();
            //GvAdmin.DataSource = dt;
            //GvAdmin.DataBind();
        }
    }
}