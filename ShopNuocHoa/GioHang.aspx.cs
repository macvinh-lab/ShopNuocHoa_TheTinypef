using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ShopNuocHoa
{
    public partial class Contact : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                GioHang();
            }
        }
        private void GioHang()
        {

            string customerId = Session["username"] != null ? Session["username"].ToString() : null;
            if (string.IsNullOrEmpty(customerId))
            {

                Response.Redirect("Login.aspx");
            }
            string query = "SELECT GioHang.IDGioHang, SanPham.TenSanPham, SanPham.GiaBan, GioHang.SoLuong, (SanPham.GiaBan * GioHang.SoLuong) AS ThanhTien " +
                           "FROM GioHang JOIN SanPham ON GioHang.IDSP = SanPham.IDSP WHERE GioHang.TenTaiKhoan = @TenTaiKhoan";
            using (SqlConnection conn = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\\Data.mdf;Integrated Security=True"))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@TenTaiKhoan", customerId);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                GridViewCart.DataSource = dt;
                GridViewCart.DataBind();
            }
        }
        protected void GridViewCart_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int IDGioHang = Convert.ToInt32(GridViewCart.DataKeys[e.RowIndex].Value);
            string query = "DELETE FROM GioHang WHERE IDGioHang = @IDGioHang";
            using (SqlConnection conn = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\\Data.mdf;Integrated Security=True"))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@IDGioHang", IDGioHang);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            GioHang();
        }
        protected void UpdateButton_Click(object sender, EventArgs e)
        {
            Button updateButton = (Button)sender;
            GridViewRow row = (GridViewRow)updateButton.NamingContainer;
            int IDGioHang = Convert.ToInt32(updateButton.CommandArgument);
            int quantity = Convert.ToInt32(((TextBox)row.FindControl("TxtQuantity")).Text);

            string query = "UPDATE GioHang SET SoLuong = @SoLuong WHERE IDGioHang = @IDGioHang";
            using (SqlConnection conn = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\\Data.mdf;Integrated Security=True"))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@SoLuong", quantity);
                cmd.Parameters.AddWithValue("@IDGioHang", IDGioHang);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            GioHang();
        }
        protected void BtnCheckout_Click(object sender, EventArgs e)
        {
            string customerId = Session["username"].ToString(); 
            string hoTen = TxtHoTen.Text.Trim();
            string soDienThoai = TxtSoDienThoai.Text.Trim();
            string diaChi = TxtDiaChi.Text.Trim();
            string paymentMethod = PaymentMethodList.SelectedValue;
            decimal totalPrice = CalculateTotalPrice(); 

            if (string.IsNullOrEmpty(hoTen) || string.IsNullOrEmpty(soDienThoai) || string.IsNullOrEmpty(diaChi))
            {
                Response.Write("<script>alert('Vui lòng nhập đầy đủ thông tin!');</script>");
                return;
            }

            if (paymentMethod == "Online" && ProofOfPayment.HasFile == false)
            {
                Response.Write("<script>alert('Vui lòng tải lên bằng chứng thanh toán!');</script>");
                return;
            }
            string queryOrder = "INSERT INTO DonHang (HoTen, SoDienThoai, DiaChi, PTTT, ThanhTien, TrangThai) " +
                    "VALUES (@HoTen, @SoDienThoai, @DiaChi, @PTTT, @ThanhTien, @TrangThai); SELECT SCOPE_IDENTITY();";

            int IDHD;
            using (SqlConnection conn = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\\Data.mdf;Integrated Security=True"))
            using (SqlCommand cmd = new SqlCommand(queryOrder, conn))
            {
                cmd.Parameters.AddWithValue("@HoTen", hoTen);
                cmd.Parameters.AddWithValue("@SoDienThoai", soDienThoai);
                cmd.Parameters.AddWithValue("@DiaChi", diaChi);
                cmd.Parameters.AddWithValue("@PTTT", paymentMethod);
                cmd.Parameters.AddWithValue("@ThanhTien", totalPrice);
                cmd.Parameters.AddWithValue("@TrangThai", paymentMethod == "COD" ? "Đã đặt hàng" : "Đang chờ thanh toán");
                conn.Open();
                IDHD = Convert.ToInt32(cmd.ExecuteScalar());
            }

            SaveOrderDetails(IDHD);

            if (paymentMethod == "COD")
            {
                Response.Write("<script>alert('Đặt hàng thành công!');</script>");
            }
            else if (paymentMethod == "Online")
            {

                Response.Write("<script>alert('Đặt hàng đang chờ thanh toán, vui lòng hoàn tất!');</script>");
                if (ProofOfPayment.HasFile)
                {
                    string proofPath = Server.MapPath("~/Proofs/") + ProofOfPayment.FileName;
                    ProofOfPayment.SaveAs(proofPath);
                }
            }
        }

        private void SaveOrderDetails(int IDHD)
        {
            string queryDetails = "INSERT INTO ChiTietDonHang (IDHD, IDSP, SoLuong, GiaBan) " +
                                  "SELECT @IDHD, GioHang.IDSP, GioHang.SoLuong, SanPham.GiaBan " +
                                  "FROM GioHang JOIN SanPham ON GioHang.IDSP = SanPham.IDSP WHERE GioHang.TenTaiKhoan = @TenTaiKhoan";

            using (SqlConnection conn = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\\Data.mdf;Integrated Security=True"))
            using (SqlCommand cmd = new SqlCommand(queryDetails, conn))
            {
                cmd.Parameters.AddWithValue("@IDHD", IDHD);
                cmd.Parameters.AddWithValue("@TenTaiKhoan", Session["username"].ToString());
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
        private decimal CalculateTotalPrice()
        {
            decimal totalPrice = 0;
            string query = "SELECT SUM(GioHang.SoLuong * SanPham.GiaBan) AS TongTien FROM GioHang JOIN SanPham ON GioHang.IDSP = SanPham.IDSP WHERE GioHang.TenTaiKhoan = @TenTaiKhoan";

            using (SqlConnection conn = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\\Data.mdf;Integrated Security=True"))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@TenTaiKhoan", Session["username"].ToString());
                conn.Open();
                totalPrice = Convert.ToDecimal(cmd.ExecuteScalar());
            }
            return totalPrice;
        }

        protected void PaymentMethodList_SelectedIndexChanged(object sender, EventArgs e)
        {
            string paymentMethod = PaymentMethodList.SelectedValue;

            if (paymentMethod == "Online")
            {
                QRCodeSection.Visible = true;
                ProofOfPayment.Visible = true;
            }
            else
            {
                QRCodeSection.Visible = false;
                ProofOfPayment.Visible = false;
            }
        }
    }
}