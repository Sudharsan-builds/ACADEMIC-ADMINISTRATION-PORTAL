using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.EnterpriseServices;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace eduportalwebapp
{
    public partial class course : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["admim-Session"] == null || Session["admim-Session"].ToString() != "G[YL8hG];[m{gWg-DC#]2#n1I(,IOm")
            {
                Response.Redirect("/");
            }
            if (!IsPostBack)
            {
                db_course();
            }
          
        }
        private void db_course()
        {
            SqlConnection conn = new SqlConnection(connString);
            string query = "sp_course_fetchall";
            SqlCommand cmd = new SqlCommand(query, conn);
            DataTable dt = new DataTable();
            conn.Open();
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            sda.Fill(dt);
            table_course.DataSource = dt;
            table_course.DataBind();
            conn.Close();
        }
        string connString = ConfigurationManager.ConnectionStrings["EduPortal"].ConnectionString;
        protected void btn_add_click(object sender, EventArgs e)
        {
            
                SqlConnection conn = new SqlConnection(connString);
                string query = "sp_course_insert @course";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@course", txt_course.Text);
                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
                txt_course.Text = "";
                db_course();
                Response.Write("<script>alert ('Course Added'); </script>");


        }

        protected void row_click(object sender, GridViewCommandEventArgs e)
        {
            string btn_name = e.CommandName;
            if (btn_name == "Edit_Click")
            {
                int Rowindex = Convert.ToInt32(e.CommandArgument);
                GridViewRow row = table_course.Rows[Rowindex];
                string id = row.Cells[0].Text;
                string course = row.Cells[1].Text;
           
                lbl_id.Text = id;
                txt_course.Text = course;
                btn_add.Visible = false;
                btn_save.Visible = true;
                Response.Write(id + course);

            }
            if (btn_name == "Delete_Click")
            {
                int Rowindex = Convert.ToInt32(e.CommandArgument);
                GridViewRow row = table_course.Rows[Rowindex];
                string id = row.Cells[0].Text;
   
                SqlConnection conn = new SqlConnection(connString);
                string query = "sp_course_delete @id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
                db_course();
                Response.Write("<script>alert ('Course Deleted'); </script>");

            }
        }

        

        protected void btn_save_click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(lbl_id.Text);
            string course= txt_course.Text;
            SqlConnection conn = new SqlConnection(connString);
            string query = "sp_course_update @id,@course";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@course", course);
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
            lbl_id.Text = "";
            txt_course.Text = "";
            btn_add.Visible = true;
            btn_save.Visible = false;
            db_course();
            Response.Write("<script>alert ('Course Saved'); </script>");
        }
    }
}