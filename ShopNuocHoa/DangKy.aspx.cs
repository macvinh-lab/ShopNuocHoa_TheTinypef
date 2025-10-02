using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ShopNuocHoa
{
    public partial class DangKyaspx : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void BtDangKy_Click(object sender, EventArgs e)
        {
            string MaTaiKhoan = Guid.NewGuid().ToString();
            String TenTaiKhoan = TxtUserNameDK.Text;
            String MatKhau = TxtPassDK.Text;
            String confirmPass = TxtConfirm.Text;
            String Email = TxtEmail.Text;
            if (string.IsNullOrEmpty(TenTaiKhoan) || string.IsNullOrEmpty(MatKhau) || string.IsNullOrEmpty(confirmPass) || string.IsNullOrEmpty(Email))
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Vui lòng nhập đầy đủ thông tin')", true);
                return;
            }
            if (MatKhau != confirmPass)
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Mật khẩu không khớp')", true);
                return;
            }
            bool isSaveSuccess = SaveToDataBase(MaTaiKhoan, TenTaiKhoan, MatKhau, Email);
            if (isSaveSuccess)
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Đăng ký thành công')", true);
                Response.Redirect("Login.aspx");
            }
            else
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Đăng ký không thành công')", true);
            }
        }
        private bool SaveToDataBase(string MaTaiKhoan, string TenTaiKhoan, string MatKhau, string Email)
        {
            string connectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\\Data.mdf;Integrated Security=True";
            string query = "INSERT INTO TaiKhoan (MaTaiKhoan, TenTaiKhoan, MatKhau, Email) VALUES (@MaTaiKhoan, @TenTaiKhoan, @MatKhau, @Email)";
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@MaTaiKhoan", MaTaiKhoan);
                    command.Parameters.AddWithValue("@TenTaiKhoan", TenTaiKhoan);
                    command.Parameters.AddWithValue("@MatKhau", MatKhau);
                    command.Parameters.AddWithValue("@Email", Email);
                    try
                    {
                        connection.Open();
                        int rowsAffected = command.ExecuteNonQuery(); 
                        return rowsAffected > 0; 
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Lỗi: " + ex.Message);
                        return false;
                    }
                }
            }
        }
    }
}

