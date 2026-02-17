using Project75_JobPortal_220723.JobSeeker;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Project75_JobPortal_220723.JobRecruiter
{
    public partial class HomeJobRecruiter : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection("Data Source=LAPTOP-8E1LD448\\SQLEXPRESS; initial catalog=DB_JOBPORTAL_2026; integrated security=true");
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindJobRecruiter();                               //Show();
            }
        }
        public void BindJobRecruiter()
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("JobRecruiter_proc", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@action", "SELECT_JR");
            cmd.Parameters.AddWithValue("@jr_Id", Session["JRID"]);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            con.Close();
            lblcompanyname.Text = dt.Rows[0]["jr_Name"].ToString();
            lblcompanyurl.Text = dt.Rows[0]["jr_URL"].ToString();
            lblemail.Text = dt.Rows[0]["jr_Email_id"].ToString();
            lblpassword.Text = dt.Rows[0]["jr_Password"].ToString();
            lbladmindate.Text = dt.Rows[0]["Inserted_Date"].ToString();
            //GvJobRecruiter.DataSource = dt;
            //GvJobRecruiter.DataBind();
        }
    }
}