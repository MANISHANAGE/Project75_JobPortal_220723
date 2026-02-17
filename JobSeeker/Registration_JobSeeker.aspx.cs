using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using static System.Net.Mime.MediaTypeNames;

namespace Project75_JobPortal_220723.JobSeeker
{
    public partial class Registration_JobSeeker : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection("Data Source=LAPTOP-8E1LD448\\SQLEXPRESS; initial catalog=DB_JOBPORTAL; integrated security=true");
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindGender();
                BindProfile();
                BindQualification();
                BindCountry(); //This is to bind country
                ddlstate.Items.Insert(0, new ListItem("--Select state--", "0"));
                ddlcity.Items.Insert(0, new ListItem("--Select city--", "0"));
                ddlstate.Enabled = false;
                ddlcity.Enabled = false;
                tr_skills.Visible = false;
            }

            if (Request.QueryString["ppp"] != null && Request.QueryString["ppp"].ToString() != "")
            {
                if (!IsPostBack)
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("JobSeeker_proc", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@action", "Edit_js");
                    cmd.Parameters.AddWithValue("@js_Id", Request.QueryString["ppp"]);
                    SqlDataAdapter sda = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    sda.Fill(dt);
                    con.Close();
                    txtname.Text = dt.Rows[0]["js_Name"].ToString();
                    rblgender.SelectedValue = dt.Rows[0]["js_Gender"].ToString();
                    txtdob.Text = dt.Rows[0]["js_DOB"].ToString();
                    ddljobprofile.SelectedValue = dt.Rows[0]["js_Profile"].ToString();
                    tr_skills.Visible = true;
                    BindSkills();

                    string[] arr = dt.Rows[0]["js_skills"].ToString().Split(',');
                    for (int i = 0; i < cblskills.Items.Count; i++)
                    {
                        for (int j = 0; j < arr.Length; j++)
                        {
                            if (cblskills.Items[i].Text == arr[j])
                            {
                                cblskills.Items[i].Selected = true;
                            }
                        }
                    }
                    //=dt.Rows[0]["js_skills"].ToString();

                    ddlqualification.SelectedValue = dt.Rows[0]["js_Qualification"].ToString();
                    ddlcountry.SelectedValue = dt.Rows[0]["js_Country"].ToString();
                    BindState(); //This is to bind state.
                    ddlstate.SelectedValue = dt.Rows[0]["js_State"].ToString();
                    BindCity();//This is to bind city.
                    ddlcity.SelectedValue = dt.Rows[0]["js_City"].ToString();

                    ViewState["img"] = dt.Rows[0]["js_Image"].ToString();
                    ViewState["rsm"] = dt.Rows[0]["js_Resume"].ToString();

                    txtemail.Text = dt.Rows[0]["js_Email_id"].ToString();
                    txtpass.Text = dt.Rows[0]["js_Password"].ToString();
                    btnregister.Text = "Update";
                   
                }
            }
        }
        
        public void BindGender()
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("JobSeeker_proc", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@action", "Gender_JS");
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            con.Close();
            rblgender.DataValueField = "gender_id";
            rblgender.DataTextField = "gender_name";
            rblgender.DataSource = dt;
            rblgender.DataBind();
        }
        public void BindProfile()
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("JobSeeker_proc", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@action", "JobProfile");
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
        public void BindQualification()
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("JobSeeker_proc", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@action", "Qualification");
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            con.Close();
            ddlqualification.DataValueField = "qualification_id";
            ddlqualification.DataTextField = "qualification_name";
            ddlqualification.DataSource = dt;
            ddlqualification.DataBind();
            ddlqualification.Items.Insert(0, new ListItem("--Select--", "0"));
        }

        public void BindCountry()
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("JobSeeker_proc", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@action", "Country");
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            con.Close();
            ddlcountry.DataValueField = "country_id";
            ddlcountry.DataTextField = "country_name";
            ddlcountry.DataSource = dt;
            ddlcountry.DataBind();
            ddlcountry.Items.Insert(0, new ListItem("--Select country--", "0"));
        }
        public void BindState()
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("JobSeeker_proc", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@action", "State");
            cmd.Parameters.AddWithValue("@country_id", ddlcountry.SelectedValue);
            //To get state according country
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            con.Close();
            ddlstate.Enabled = true; //If not true, State will not be bound.
            ddlstate.DataValueField = "state_id";
            ddlstate.DataTextField = "state_name";
            ddlstate.DataSource = dt;
            ddlstate.DataBind();
            ddlstate.Items.Insert(0, new ListItem("--Select state--", "0"));
        }
        public void BindCity()
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("JobSeeker_proc", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@action", "City");
            cmd.Parameters.AddWithValue("@state_id", ddlstate.SelectedValue);
            //To get city according state
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            con.Close();
            ddlcity.Enabled = true; //If not true, city will not be bound.
            ddlcity.DataValueField = "city_id";
            ddlcity.DataTextField = "city_name";
            ddlcity.DataSource = dt;
            ddlcity.DataBind();
            ddlcity.Items.Insert(0, new ListItem("--Select city--", "0"));
        }
        public void BindSkills()
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("MNGJobProfileSkills_proc", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@action", "SELECT_Skills_JS");
            cmd.Parameters.AddWithValue("@jpr_id", ddljobprofile.SelectedValue);
            //To get city according state
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            con.Close();
            tr_skills.Visible = true;
            cblskills.DataValueField = "skills_id";
            cblskills.DataTextField = "skills_name";
            cblskills.DataSource = dt;
            cblskills.DataBind();
        }

        public void Clear()
        {
            txtname.Text = "";
            rblgender.ClearSelection();
            txtdob.Text = "";
            ddljobprofile.SelectedValue="0";
            cblskills.ClearSelection();
            ddlqualification.SelectedValue = "0";
            ddlcountry.SelectedValue = "0";
            ddlstate.SelectedValue = "0";
            ddlcity.SelectedValue = "0";
            //fuimg.Controls.Clear();
            //resume.Controls.Clear();
            txtemail.Text = "";
            txtpass.Text = "";
            btnregister.Text = "Register";
        }

        protected void btnregister_Click(object sender, EventArgs e)
        {
            

            if (btnregister.Text == "Register")
            {
                string kk = "";
                for (int i = 0; i < cblskills.Items.Count; i++)
                {
                    if (cblskills.Items[i].Selected == true)
                    {
                        kk += cblskills.Items[i].Text + ",";
                    }
                }
                kk = kk.TrimEnd(',');

                string ImageName = DateTime.Now.Ticks.ToString() + Path.GetFileName(fuimg.PostedFile.FileName);
                fuimg.SaveAs(Server.MapPath("JobSeekerIMAGES" + "\\" + ImageName));

                string ResumeName = DateTime.Now.Ticks.ToString() + Path.GetFileName(resume.PostedFile.FileName);
                resume.SaveAs(Server.MapPath("JobSeekerRESUME" + "\\" + ResumeName));

                //string FN = DateTime.Now.Ticks.ToString() + Path.GetFileName(fuimg.PostedFile.FileName);
                //fuimg.SaveAs(Server.MapPath("EMP_PICS" + "\\" + FN));

                con.Open();
                SqlCommand cmd = new SqlCommand("JobSeeker_proc", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@action", "Insert_JS");
                cmd.Parameters.AddWithValue("@js_Name", txtname.Text);
                cmd.Parameters.AddWithValue("@js_Gender", rblgender.SelectedValue);
                cmd.Parameters.AddWithValue("@js_DOB", txtdob.Text);
                cmd.Parameters.AddWithValue("@js_Profile", ddljobprofile.SelectedValue);
                //cmd.Parameters.AddWithValue("@js_skills", cblskills.SelectedValue);
                cmd.Parameters.AddWithValue("@js_skills", kk);
                cmd.Parameters.AddWithValue("@js_Qualification", ddlqualification.SelectedValue);
                cmd.Parameters.AddWithValue("@js_Country", ddlcountry.SelectedValue);
                cmd.Parameters.AddWithValue("@js_State", ddlstate.SelectedValue);
                cmd.Parameters.AddWithValue("@js_City", ddlcity.SelectedValue);
                cmd.Parameters.AddWithValue("@js_Image", ImageName);
                cmd.Parameters.AddWithValue("@js_Resume", ResumeName);
                cmd.Parameters.AddWithValue("@js_Email_id", txtemail.Text);
                cmd.Parameters.AddWithValue("@js_Password", txtpass.Text);
                cmd.ExecuteNonQuery();
                con.Close();
                Clear();
            }
            else if (btnregister.Text == "Update")
            {
                string kk = "";
                for (int i = 0; i < cblskills.Items.Count; i++)
                {
                    if (cblskills.Items[i].Selected == true)
                    {
                        kk += cblskills.Items[i].Text + ",";
                    }
                }
                kk = kk.TrimEnd(',');

                string ImageName = Path.GetFileName(fuimg.PostedFile.FileName);
                if (ImageName != "")
                {
                    ImageName = DateTime.Now.Ticks.ToString() + ImageName;
                    fuimg.SaveAs(Server.MapPath("JobSeekerIMAGES" + "\\" + ImageName));
                    File.Delete(Server.MapPath("JobSeekerIMAGES" + "\\" + ViewState["img"]));
                }

                string ResumeName = Path.GetFileName(resume.PostedFile.FileName);
                if (ResumeName != "")
                {
                    ResumeName = DateTime.Now.Ticks.ToString() + ResumeName;
                    resume.SaveAs(Server.MapPath("JobSeekerRESUME" + "\\" + ResumeName));
                    File.Delete(Server.MapPath("JobSeekerRESUME" + "\\" + ViewState["rsm"]));
                }

                 //string FN = DateTime.Now.Ticks.ToString() + Path.GetFileName(fuimg.PostedFile.FileName);
                 //fuimg.SaveAs(Server.MapPath("EMP_PICS" + "\\" + FN));

               con.Open();
                SqlCommand cmd = new SqlCommand("JobSeeker_proc", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@action", "Update_JS");
                cmd.Parameters.AddWithValue("@js_Id", Request.QueryString["ppp"]);
                cmd.Parameters.AddWithValue("@js_Name", txtname.Text);
                cmd.Parameters.AddWithValue("@js_Gender", rblgender.SelectedValue);
                cmd.Parameters.AddWithValue("@js_DOB", txtdob.Text);
                cmd.Parameters.AddWithValue("@js_Profile", ddljobprofile.SelectedValue);
                //cmd.Parameters.AddWithValue("@js_skills", cblskills.SelectedValue);
                cmd.Parameters.AddWithValue("@js_skills", kk);
                cmd.Parameters.AddWithValue("@js_Qualification", ddlqualification.SelectedValue);
                cmd.Parameters.AddWithValue("@js_Country", ddlcountry.SelectedValue);
                cmd.Parameters.AddWithValue("@js_State", ddlstate.SelectedValue);
                cmd.Parameters.AddWithValue("@js_City", ddlcity.SelectedValue);
                cmd.Parameters.AddWithValue("@js_Image", ImageName == "" ?  ViewState["img"]: ImageName);
                cmd.Parameters.AddWithValue("@js_Resume", ResumeName == "" ? ViewState["rsm"]: ResumeName);
                cmd.Parameters.AddWithValue("@js_Email_id", txtemail.Text);
                cmd.Parameters.AddWithValue("@js_Password", txtpass.Text);
                cmd.ExecuteNonQuery();
                con.Close();
                Clear();
            }
        }


        protected void ddlcountry_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindState();
            //ddlcity.Items.Insert(0, new ListItem("--Select city--", "0"));
            //ddlcity.Enabled = false;
        }
        protected void ddlstate_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindCity();
        }
        protected void ddlprofile_SelectedIndexChanged(object sender, EventArgs e)
        {
          BindSkills();
        }
        
    }
}