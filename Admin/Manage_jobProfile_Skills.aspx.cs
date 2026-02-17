using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;

namespace Project75_JobPortal_220723.Admin
{
    public partial class Manage_jobProfile_Skills : System.Web.UI.Page
    {
     SqlConnection con = new SqlConnection("Data Source=LAPTOP-8E1LD448\\SQLEXPRESS; initial catalog=DB_JOBPORTAL_2026; integrated security=true");
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindJobProfile();
                BindSkills();
            }
        }
        public void BindJobProfile()
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("MNGJobProfile_proc", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@action", "SELECT_JobProfile");
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            con.Close();
            ddljobprofile.DataValueField = "jpr_id";
            ddljobprofile.DataTextField = "jpr_name";
            ddljobprofile.DataSource = dt;
            ddljobprofile.DataBind();
            ddljobprofile.Items.Insert(0, new ListItem("--Select--", "0"));
        }
        public void BindSkills()
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("MNGJobProfileSkills_proc", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@action", "SELECT_JobProfileSkills");
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            con.Close();
            Gvjobprofileskills.DataSource = dt;
            Gvjobprofileskills.DataBind();
        }
        public void Clear()
        {
            ddljobprofile.SelectedValue = "0";
            txtskills.Text = "";
            btnsave.Text = "Save";
        }

        protected void btnsave_Click(object sender, EventArgs e)
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("MNGJobProfileSkills_proc", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@action", "INSERT_Skills");
            cmd.Parameters.AddWithValue("@jpr_id", ddljobprofile.SelectedValue);
            cmd.Parameters.AddWithValue("@skills_name", txtskills.Text);
            cmd.ExecuteNonQuery();
            con.Close();
            BindSkills();
            Clear();
        }
    }
}