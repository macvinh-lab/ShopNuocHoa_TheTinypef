using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ShopNuocHoa
{
public partial class Login : System.Web.UI.Page
{
	protected void Page_Load(object sender, EventArgs e)
	{

	}

    protected void BtForget_Click(object sender, EventArgs e)
    {
		Response.Redirect("FgPass.aspx");
    }

    protected void BtLogin_Click(object sender, EventArgs e)
    {
        string sql = "SELECT Matkhau, Role FROM TaiKhoan WHERE TenTaiKhoan = @TenTaiKhoan";
        SqlDataReader myDr = null;
        using (SqlConnection connection = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\\Data.mdf;Integrated Security=True"))
        {
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@TenTaiKhoan", TxtUserName.Text);

                connection.Open();
                myDr = command.ExecuteReader();

                if (myDr.HasRows)
                {
                    myDr.Read();
                    string pass = myDr["Matkhau"].ToString();
                    string role = myDr["Role"].ToString();
                    if (pass == TxtPass.Text)
                    {
                        Session["username"] = TxtUserName.Text;
                        Session["role"] = role;
                        if (role == "admin")
                        {
                                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('DANG NHAP THANH CONG TAI KHOAN QUAN TRI')", true);
                                Response.Redirect("Admin.aspx");
                        }
                        else
                        {
                                string returnUrl = Request.QueryString["returnUrl"];
                                if (!string.IsNullOrEmpty(returnUrl))
                                {
                                    Response.Redirect(returnUrl);
                                }
                                else
                                {
                                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('DANG NHAP THANH CONG')", true);
                                    Response.Redirect("Default.aspx");
                                }
                        }
                    }
                    else
                    {
                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('TAI KHOAN HOAC MAT KHAU KHONG CHINH XAC')", true);
                    }
                }
                else
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('TAI KHOAN HOAC MAT KHAU KHONG CHINH XAC')", true);
                }
            }
        }
    }

}
}