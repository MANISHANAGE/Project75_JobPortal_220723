using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;

namespace Project75_JobPortal_220723.JobRecruiter
{
    public partial class JobPost_JobRecruiter : System.Web.UI.Page
    {
     SqlConnection con = new SqlConnection("Data Source=LAPTOP-8E1LD448\\SQLEXPRESS; initial catalog=DB_JOBPORTAL_2026; integrated security=true");
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindJobProfile();                              //Show();
                BindJobLocation();
            }
        }

        public void BindJobProfile()
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("JobPost_proc", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@action", "SELECT_JobPost");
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
        public void BindJobLocation()
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("JobPost_proc", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@action", "SELECT_JobLocation");
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            con.Close();
            ddljoblocation.DataValueField = "jl_id";
            ddljoblocation.DataTextField = "jl_name";
            ddljoblocation.DataSource = dt;
            ddljoblocation.DataBind();
            ddljoblocation.Items.Insert(0, new ListItem("--Select--", "0"));
        }
        public void Clear()
        {
            ddljobprofile.SelectedValue="0";
            ddljoblocation.SelectedValue = "0";
            txtminexp.Text = "";
            txtmaxexp.Text = "";
            txtminsal.Text = "";
            txtmaxsal.Text = "";
            txtnoofvacancy.Text = "";
            txtcomments.Text = "";
            btnjobpost.Text = "Create Job";
        }

        protected void btnjobpost_Click(object sender, EventArgs e)
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("JobPost_proc", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@action", "INSERT_JobPost");
            cmd.Parameters.AddWithValue("@jr_Id", Session["JRID"]);
            cmd.Parameters.AddWithValue("@jpr_id", ddljobprofile.SelectedValue);
            cmd.Parameters.AddWithValue("@jp_Location", ddljoblocation.SelectedValue);
            cmd.Parameters.AddWithValue("@MinExp", txtminexp.Text);
            cmd.Parameters.AddWithValue("@MaxExp", txtmaxexp.Text);
            cmd.Parameters.AddWithValue("@MinSalary", txtminsal.Text);
            cmd.Parameters.AddWithValue("@MaxSalary", txtmaxsal.Text);
            cmd.Parameters.AddWithValue("@NoofVacancy", txtnoofvacancy.Text);
            cmd.Parameters.AddWithValue("@Comments", txtcomments.Text);
            cmd.ExecuteNonQuery();
            con.Close();
            Clear();
        }
    }
}