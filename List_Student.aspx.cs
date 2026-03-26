using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace eduportalwebapp
{
    public partial class List_Student : System.Web.UI.Page
    {
        string connString = ConfigurationManager.ConnectionStrings["EduPortal"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["admim-Session"] == null || Session["admim-Session"].ToString()  != "G[YL8hG];[m{gWg-DC#]2#n1I(,IOm")
            {
                Response.Redirect("/");
            }
            if(!IsPostBack)
            {
                db_student();
            }
        }
        private void db_student()
        {
            SqlConnection conn = new SqlConnection(connString);
            string query = "sp_student_fetchall";
            SqlCommand cmd = new SqlCommand(query, conn);
            DataTable dt = new DataTable();
            conn.Open();
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            sda.Fill(dt);
            table_student.DataSource = dt;
            table_student.DataBind();
            conn.Close();

        }

        protected void table_student_row_click(object sender, GridViewCommandEventArgs e)
        {
            if(e.CommandName== "Edit")
            {
                int rowindex = Convert.ToInt32(e.CommandArgument);
                GridViewRow row = table_student.Rows[rowindex];
                string id = row.Cells[0].Text;
                Response.Redirect("Edit_Student?id=" + id);
            }
            if(e.CommandName == "Delete1")
            {
                int rowindex = Convert.ToInt32(e.CommandArgument);
                GridViewRow row = table_student.Rows[rowindex];
                string id = row.Cells[0].Text;
                SqlConnection conn = new SqlConnection(connString);
                string query = "sp_student_delete @id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id );
                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
                db_student();
                Response.Write("<script>alert ('Details Deleted'); </script>");

            }
        }
    }
}