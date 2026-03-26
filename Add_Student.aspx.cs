using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;

namespace eduportalwebapp
{
    public partial class Add_Student : System.Web.UI.Page
    {
        string connString = ConfigurationManager.ConnectionStrings["EduPortal"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["admim-Session"] == null || Session["admim-Session"].ToString() != "G[YL8hG];[m{gWg-DC#]2#n1I(,IOm")
            {
                Response.Redirect("/");
            }
            if (!IsPostBack)
            {

                SqlConnection conn = new SqlConnection(connString);
                string query = "sp_course_fetchall";
                SqlCommand cmd = new SqlCommand(query, conn);
                DataTable dt = new DataTable();
                conn.Open();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dt);
                ddl_course.DataSource = dt;
                ddl_course.DataBind();
                conn.Close();
            }
        }

        protected void btn_add_click(object sender, EventArgs e)
        {
            string Name = txt_name.Text;
            string Course = ddl_course.Text;
            string DateofBirth = dob.Text;
            string Gender;
            if(rdo_male.Checked)
            {
                Gender = "Male";
            }
            else
            {
                Gender = "Female";
            }
            string Email = txt_email.Text;
            string Phone = txt_phonenum.Text;
            string Address = txt_address.Text;


            SqlConnection conn = new SqlConnection(connString);
            string query = "sp_student_insert @Name, @Course,@DateofBirth,@Gender,@Email,@PhoneNumber,@Address";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Name", Name);
            cmd.Parameters.AddWithValue("@Course", Course);
            cmd.Parameters.AddWithValue("@DateofBirth", DateofBirth);
            cmd.Parameters.AddWithValue("@Gender", Gender);
            cmd.Parameters.AddWithValue("@Email", Email);
            cmd.Parameters.AddWithValue("@PhoneNumber", Phone);
            cmd.Parameters.AddWithValue("@Address", Address);
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
           


            Response.Write("<script>alert ('Student Details Added Successfully'); </script>");


            txt_name.Text = "";
            ddl_course.SelectedIndex= 0 ;
            dob.Text = "" ;
            rdo_male.Checked = true;
            rdo_female.Checked = false;
            txt_email.Text ="";
            txt_phonenum.Text ="";
            txt_address.Text ="";
        }
    }
}