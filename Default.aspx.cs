using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace eduportalwebapp
{
    public partial class _Default : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Btn_login(object sender, EventArgs e)
        {
            string email = txt_email.Text;
            string password = txt_pwd.Text;
            if (email.Equals("shan@gmail.com") && password.Equals("123"))
            {

                Session["admim-Session"] = "G[YL8hG];[m{gWg-DC#]2#n1I(,IOm";
                Response.Write("<script>alert ('login successfull');location.replace('/List_Student'); </script>");

            }
            else
            {
                Response.Write("<script>alert ('login failed'); </script>");
            }
        }
    }
}