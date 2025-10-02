using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ShopNuocHoa
{
    public partial class SiteMaster : MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void BtToLogin_Click1(object sender, EventArgs e)
        {
            if(Session["username"] != null)
            {
                string role = Session["role"].ToString();
                if (role == "admin")
                {
                    Response.Redirect("Admin.aspx");
                }
                else
                {
                    Response.Redirect("GuestAcc.aspx");
                }
            }
            else
            {
                Response.Redirect("Login.aspx");
            }
            
        }

       
    }
}