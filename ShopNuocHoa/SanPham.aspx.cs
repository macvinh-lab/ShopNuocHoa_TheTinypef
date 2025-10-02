using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Reflection.Emit;
using System.Data;

namespace ShopNuocHoa
{
    public partial class SanPham : Page
    {
      
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                
                string query = "SELECT IDSP, TenSanPham, GiaBan, HinhAnh FROM SanPham";
                DataTable products = GetData(query); 
                ProductRepeater.DataSource = products;
                ProductRepeater.DataBind();
            }
        }

        protected void BuyButton_Click(object sender, EventArgs e)
        {
            if (Session["username"] == null)
            {
                Response.Redirect("Login.aspx?returnUrl=SanPham.aspx");
            }
            else
            {
                string customerId = Session["username"].ToString();
                string productId = (sender as Button).CommandArgument;
                string query = "IF EXISTS (SELECT 1 FROM GioHang WHERE TenTaiKhoan = @TenTaiKhoan AND IDSP = @IDSP) " +
                               "UPDATE GioHang SET SoLuong = SoLuong + 1 WHERE TenTaiKhoan = @TenTaiKhoan AND IDSP = @IDSP " +
                               "ELSE INSERT INTO GioHang (TenTaiKhoan, IDSP, SoLuong) VALUES (@TenTaiKhoan, @IDSP, 1)";
                using (SqlConnection conn = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\\Data.mdf;Integrated Security=True"))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@TenTaiKhoan", customerId);
                    cmd.Parameters.AddWithValue("@IDSP", productId);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
                Response.Redirect("GioHang.aspx");
            }
        }
        private DataTable GetData(string query)
        {
            string connectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\\Data.mdf;Integrated Security=True";
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        return dt;
                    }
                }
            }
        }
    }
}