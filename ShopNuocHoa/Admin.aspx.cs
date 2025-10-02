using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;

namespace ShopNuocHoa
{
	public partial class Admin : System.Web.UI.Page
	{
		protected void Page_Load(object sender, EventArgs e)
		{
            if (Session["username"] == null || Session["role"] == null)
            {
                Response.Redirect("Login.aspx");
            }
            if (Session["role"].ToString() != "admin")
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Bạn không có quyền truy cập!')", true);
                Response.Redirect("Default.aspx");
            }
            if (!IsPostBack)
            {
                LoadOrders();
            }
            if (!IsPostBack)
            {
                LoadDanhMuc();
            }
            if (!IsPostBack)
            {
                LoadProducts();
            }
        }

        protected void BtAddSP_Click(object sender, EventArgs e)
        {
            FlDH.Visible = false;
            AddSP.Visible = true;
        }

        protected void BtFlDH_Click(object sender, EventArgs e)
        {
            AddSP.Visible = false;
            FlDH.Visible = true;
        }
        private void LoadProducts()
        {
            string query = "SELECT IDSP, TenSanPham, Dvt, GiaBan, HinhAnh FROM SanPham";
            using (SqlConnection conn = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\\Data.mdf;Integrated Security=True"))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                GridViewProducts.DataSource = dt;
                GridViewProducts.DataBind();
            }
        }
        protected void GridViewProducts_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int idSP = Convert.ToInt32(GridViewProducts.DataKeys[e.RowIndex].Value);

            using (SqlConnection conn = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\\Data.mdf;Integrated Security=True"))
            {
                conn.Open();
                string deleteFromCartQuery = "DELETE FROM GioHang WHERE IDSP = @IDSP";
                using (SqlCommand cmd = new SqlCommand(deleteFromCartQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@IDSP", idSP);
                    cmd.ExecuteNonQuery();
                }
                string deleteFromChiTietQuery = "DELETE FROM ChiTietDonHang WHERE IDSP = @IDSP";
                using (SqlCommand cmd = new SqlCommand(deleteFromChiTietQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@IDSP", idSP);
                    cmd.ExecuteNonQuery();
                }
                string deleteSanPhamQuery = "DELETE FROM SanPham WHERE IDSP = @IDSP";
                using (SqlCommand cmd = new SqlCommand(deleteSanPhamQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@IDSP", idSP);
                    cmd.ExecuteNonQuery();
                }
            }
            LoadProducts();
            Response.Write("<script>alert('Sản phẩm đã được xóa thành công!');</script>");
        }



        private void LoadDanhMuc()
        {
            string query = "SELECT MaDanhMuc, TenDanhMuc FROM DanhMuc";
            using (SqlConnection conn = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\\Data.mdf;Integrated Security=True"))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                DropdownDanhMuc.DataSource = reader;
                DropdownDanhMuc.DataTextField = "TenDanhMuc";
                DropdownDanhMuc.DataValueField = "MaDanhMuc";
                DropdownDanhMuc.DataBind();
            }
            DropdownDanhMuc.Items.Insert(0, new ListItem("Chọn Danh Mục", ""));
        }
        protected void BtnThemSP_Click(object sender, EventArgs e)
        { 
            string maDanhMuc = DropdownDanhMuc.SelectedValue; 
            string tenSanPham = TxtTenSanPham.Text.Trim();
            string donViTinh = TxtDvt.Text.Trim();          
            decimal giaBan;
            bool isGiaBanValid = decimal.TryParse(TxtGiaBan.Text.Trim(), out giaBan); 
            string hinhAnh = "";

            if (string.IsNullOrEmpty(maDanhMuc) || string.IsNullOrEmpty(tenSanPham) || string.IsNullOrEmpty(donViTinh) || !isGiaBanValid)
            {
                Response.Write("<script>alert('Vui lòng nhập đầy đủ thông tin!');</script>");
                return;
            }
            if (FileUploadHinhAnh.HasFile)
            {
                string fileName = Path.GetFileName(FileUploadHinhAnh.FileName);
                hinhAnh =  fileName;
                FileUploadHinhAnh.SaveAs(Server.MapPath(hinhAnh));
            }

            string query = "INSERT INTO SanPham (MaDanhMuc, TenSanPham, Dvt, GiaBan, HinhAnh) VALUES (@MaDanhMuc, @TenSanPham, @Dvt, @GiaBan, @HinhAnh)";
            using (SqlConnection conn = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\\Data.mdf;Integrated Security=True"))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@MaDanhMuc", maDanhMuc);
                cmd.Parameters.AddWithValue("@TenSanPham", tenSanPham);
                cmd.Parameters.AddWithValue("@Dvt", donViTinh);
                cmd.Parameters.AddWithValue("@GiaBan", giaBan);
                cmd.Parameters.AddWithValue("@HinhAnh", hinhAnh);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            Response.Write("<script>alert('Thêm sản phẩm thành công!');</script>");
            DropdownDanhMuc.SelectedIndex = 0;
            TxtTenSanPham.Text = "";
            TxtDvt.Text = "";
            TxtGiaBan.Text = "";
            
        }
        private void LoadOrders()
        {
            string query = "SELECT IDHD, HoTen, SoDienThoai, DiaChi, NgayDatHang, ThanhTien, TrangThai FROM DonHang";
            using (SqlConnection conn = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\\Data.mdf;Integrated Security=True"))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                GridViewOrders.DataSource = dt;
                GridViewOrders.DataBind();
            }
        }
        protected void GridViewOrders_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Confirm")
            {
                int rowIndex = Convert.ToInt32(e.CommandArgument);
                int IDHD = Convert.ToInt32(GridViewOrders.DataKeys[rowIndex].Value);

                string query = "UPDATE DonHang SET TrangThai = 'ĐÃ XÁC NHẬN' WHERE IDHD = @IDHD";
                using (SqlConnection conn = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\\Data.mdf;Integrated Security=True"))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@IDHD", IDHD);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
                LoadOrders();

                Response.Write("<script>alert('Đơn hàng đã được xác nhận!');</script>");
            }
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            ViewSP.Visible = true;
        }

        protected void Logout_Click(object sender, EventArgs e)
        {
            Session.Abandon();
            Response.Redirect("Login.aspx");
        }
    }
}