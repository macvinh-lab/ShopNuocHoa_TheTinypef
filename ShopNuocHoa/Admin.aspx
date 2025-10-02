<%@ Page Title="ADMIN" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Admin.aspx.cs" Inherits="ShopNuocHoa.Admin" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <link rel="stylesheet" href="css/AdStyle.css" />
    <main>
         <h2 id="title" style="text-align:center"> QUẢN TRỊ ADMIN </h2>
        <hr />
        <div style="height: 25px">

        </div>
        <div class="myrow">
        <div class="left">
            <label style="border-radius: 2px; border:solid; height: 100%; width: 70%; padding: 10px 20px">
                <asp:Button ID="BtAddSP" runat="server" Text=" THÊM SẢN PHẨM" style="width: 90%" CssClass="buttonAD" OnClick="BtAddSP_Click"/>
                <asp:Button ID="BtFlDH" runat="server" Text="THEO DÕI ĐƠN HÀNG" style="width: 90%" CssClass="buttonAD" OnClick="BtFlDH_Click"/>
                <asp:Button ID="Button1" runat="server" Text="DOANH THU" style="width: 90%" CssClass="buttonAD"/>
                 <asp:Button ID="Logout" runat="server" Text="ĐĂNG XUẤT" style="width: 90%" CssClass="buttonAD" OnClick="Logout_Click"/>
            </label>
        </div>
            <div class="right">
       <div id="AddSP" runat="server" visible="false">
    <h3 style="text-align:center;">Thêm Sản Phẩm</h3>
    <table style="width: 100%;">
        <tr>
            <td style="width: 235px;">Danh Mục:</td>
            <td>
                <asp:DropDownList ID="DropdownDanhMuc" runat="server" AppendDataBoundItems="True">
                    <asp:ListItem Text="CHỌN HÃNG" Value="" />
                </asp:DropDownList>
            </td>
            <td>
                &nbsp;</td>
        </tr>
        <tr>
            <td>Tên Sản Phẩm:</td>
            <td>
                <asp:TextBox ID="TxtTenSanPham" runat="server"></asp:TextBox>
            </td>
            <td>
                &nbsp;</td>
        </tr>
        <tr>
            <td>Đơn Vị Tính:</td>
            <td>
                <asp:TextBox ID="TxtDvt" runat="server"></asp:TextBox>
            </td>
            <td>
                &nbsp;</td>
        </tr>
        <tr>
            <td>Giá Bán:</td>
            <td>
                <asp:TextBox ID="TxtGiaBan" runat="server"></asp:TextBox>
            </td>
            <td>
                &nbsp;</td>
        </tr>
        <tr>
            <td>Hình Ảnh Sản Phẩm:</td>
            <td>
                <asp:FileUpload ID="FileUploadHinhAnh" runat="server" />
            </td>
            <td>
                &nbsp;</td>
        </tr>
        <tr>
            <td></td>
            <td>
                <asp:Button ID="BtnThemSP" runat="server" Text="Thêm Sản Phẩm" CssClass="buttonAD" OnClick="BtnThemSP_Click" />
            </td>
            <td>
                <asp:Button ID="Button2" runat="server" Text="DANH SÁCH SẢN PHẨM" CssClass="buttonAD" OnClick="Button2_Click" />
            </td>
        </tr>
    </table>
           <div id="ViewSP" runat="server" visible="false">
               <h3 style="text-align: center;">Danh Sách Sản Phẩm</h3>
               <asp:GridView ID="GridViewProducts" runat="server" AutoGenerateColumns="False" DataKeyNames="IDSP" OnRowDeleting="GridViewProducts_RowDeleting">
        <Columns>
           
            <asp:BoundField DataField="IDSP" HeaderText="Mã Sản Phẩm" />
            <asp:BoundField DataField="TenSanPham" HeaderText="Tên Sản Phẩm" />
            <asp:BoundField DataField="Dvt" HeaderText="Đơn Vị Tính" />
            <asp:BoundField DataField="GiaBan" HeaderText="Giá Bán (VND)" DataFormatString="{0:n0}" />
            <asp:CommandField ShowDeleteButton="True" DeleteText="Xóa" />
        </Columns>
    </asp:GridView>
           </div>
</div>

           <div id="FlDH" runat="server" visible="false" >
               <h3 style="text-align: center">DANH SÁCH ĐƠN HÀNG</h3>
    <asp:GridView ID="GridViewOrders" runat="server" AutoGenerateColumns="False" DataKeyNames="IDHD" OnRowCommand="GridViewOrders_RowCommand">
        <Columns>
            <asp:BoundField DataField="IDHD" HeaderText="Mã Đơn Hàng" />
            <asp:BoundField DataField="HoTen" HeaderText="Họ Tên" />
            <asp:BoundField DataField="SoDienThoai" HeaderText="Số Điện Thoại" />
            <asp:BoundField DataField="DiaChi" HeaderText="Địa Chỉ" />
            <asp:BoundField DataField="NgayDatHang" HeaderText="Ngày Đặt Hàng" DataFormatString="{0:dd/MM/yyyy}" />
            <asp:BoundField DataField="ThanhTien" HeaderText="Tổng Tiền" DataFormatString="{0:n0} VND" />
            <asp:BoundField DataField="TrangThai" HeaderText="Trạng Thái" />
            <asp:ButtonField ButtonType="Button" CommandName="Confirm" Text="Xác Nhận" />
        </Columns>
    </asp:GridView>
</div>

           
            </div>
        </div>
    </main>

</asp:Content>
