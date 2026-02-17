using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Project75_JobPortal_220723.JobSeeker
{
    public partial class ChangePassword_JobSeeker : System.Web.UI.Page
    {
    SqlConnection con = new SqlConnection("Data Source=LAPTOP-8E1LD448\\SQLEXPRESS; initial catalog=DB_JOBPORTAL_2026; integrated security=true");

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btncp_Click(object sender, EventArgs e)
        {
            if (txtnewpassword.Text == txtcnfnewpasswprd.Text)
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("JobSeeker_proc", con);

                //SqlCommand cmd = new SqlCommand(" update table UserInformation
                //set password = '"+txtnewpassword.Text+"' where id='" + Session["IDD"] +"' and password='"+txtcurrentpassword.Text+"'", con);

                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@action", "ChangePassword");
                cmd.Parameters.AddWithValue("@js_Id", Session["JSID"]);
                cmd.Parameters.AddWithValue("@js_CurrentPassword", txtcurrentpassword.Text);
                cmd.Parameters.AddWithValue("@js_NewPassword", txtnewpassword.Text);
                int i = cmd.ExecuteNonQuery();
                con.Close();
                if (i == 0)
                {
                    lblmsg.Text = "your current password is not matched !! ";
                    // new & cnf pass matched, current pass is wrong, then only.
                }
                else
                {
                    lblmsg.Text = "your password has been changed succesfully !! ";
                    //current, new and cnf all correct then only. 
                }
            }
            else
            {
                lblmsg.Text = "your password has not been changed !! ";
                //new pass and cnf pass not matched
            }

        }
    }
}