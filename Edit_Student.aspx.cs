using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace eduportalwebapp
{
    public partial class Edit_Student : System.Web.UI.Page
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
                string id = Request.Params.Get("id");
                if (id == null)
                {
                    Response.Redirect("Edit_Student?id=" + id);
                }
                dropdown();
                SqlConnection conn = new SqlConnection(connString);
                string query = "sp_student_fetch_one @id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id);
                DataTable dt = new DataTable();
                conn.Open();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dt);
                conn.Close();

                if (dt.Rows.Count == 0)
                {
                    Response.Redirect("/Student/List_Student");
                }
                txt_name.Text = dt.Rows[0][1].ToString();
                ddl_course.SelectedValue = dt.Rows[0][2].ToString();
               dob.Text = Convert.ToDateTime (dt.Rows[0][3]).ToString("yyyy/MM/dd");
                if (dt.Rows[0][4].ToString() == "Male")
                {
                    rdo_male.Checked = true;
                    rdo_female.Checked = false;
                }
                else
                {
                    rdo_female.Checked= true;
                    rdo_male.Checked = false;
                }
                txt_email.Text = dt.Rows[0][5].ToString();
                txt_phonenum.Text = dt.Rows[0][6].ToString();
                txt_address.Text = dt.Rows[0][7].ToString();

            }
        }

        private void dropdown()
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
        protected void btn_save_click(object sender, EventArgs e)
        {
            string Gender;
            if(rdo_male.Checked) 
            {
                Gender = "Male";
            }
            else
            {
                Gender = "Female";
            }
            SqlConnection conn = new SqlConnection(connString);
            string query = "sp_student_update @id,@Name, @Course,@DateofBirth,@Gender,@Email,@PhoneNumber,@Address";
            SqlCommand cmd = new SqlCommand(query, conn);
            string id = Request.Params.Get("id");
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@Name", txt_name.Text);
            cmd.Parameters.AddWithValue("@Course", ddl_course.Text);
            cmd.Parameters.AddWithValue("@DateofBirth", dob.Text);
            cmd.Parameters.AddWithValue("@Gender" ,Gender);
            cmd.Parameters.AddWithValue("@Email", txt_email.Text);
            cmd.Parameters.AddWithValue("@PhoneNumber", txt_phonenum.Text);
            cmd.Parameters.AddWithValue("@Address", txt_address.Text);
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();

            Response.Write("<script>alert ('Student Details Saved');location.replace('/List_Student'); </script>");
        }
    }
}