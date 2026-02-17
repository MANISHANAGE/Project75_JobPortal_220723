using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Project75_JobPortal_220723.JobSeeker
{
    public partial class HomeJobSeeker : System.Web.UI.Page
    {
     SqlConnection con = new SqlConnection("Data Source=LAPTOP-8E1LD448\\SQLEXPRESS; initial catalog=DB_JOBPORTAL_2026; integrated security=true");

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {   
                BindJobSeeker();                               //Show();
            }
        }
        public void BindJobSeeker()
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("JobSeeker_proc", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@action", "SELECT_JS"); 
            cmd.Parameters.AddWithValue("@js_Id", Session["JSID"]);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            con.Close();
            lblname.Text= dt.Rows[0]["js_Name"].ToString();
            lblgender.Text = dt.Rows[0]["gender_name"].ToString();
            lbldob.Text = dt.Rows[0]["js_DOB"].ToString();
            lblprofile.Text = dt.Rows[0]["jpr_name"].ToString();
            lblprofileskills.Text = dt.Rows[0]["js_skills"].ToString();
            lblqualification.Text = dt.Rows[0]["qualification_name"].ToString();
            lbladdress.Text = dt.Rows[0]["city_name"].ToString() +","+ dt.Rows[0]["state_name"].ToString() + "," + dt.Rows[0]["country_name"].ToString();
            //lblcountry.Text = dt.Rows[0]["country_name"].ToString();
            //lblstate.Text = dt.Rows[0]["state_name"].ToString();
            //lblcity.Text = dt.Rows[0]["city_name"].ToString();

            imgjobseeker.ImageUrl = "../JobSeeker\\JobSeekerIMAGES\\"+dt.Rows[0]["js_Image"].ToString();
            btnresume.Text= dt.Rows[0]["js_Resume"].ToString();

            lblemail.Text = dt.Rows[0]["js_Email_id"].ToString();
            lblpassword.Text = dt.Rows[0]["js_Password"].ToString();
            lbladmindate.Text = dt.Rows[0]["Inserted_Date"].ToString();
            //GvJobSeeker.DataSource = dt;
            //GvJobSeeker.DataBind();
        }
        protected void btnresume_Click(object sender, EventArgs e)
        {
            Response.Redirect("../JobSeeker\\JobSeekerRESUME\\" + btnresume.Text);
        }

        protected void btnedit_Click(object sender, EventArgs e)
        {
            Response.Redirect("Registration_JobSeeker.aspx?ppp=" + Session["JSID"]);
        }
    }
}