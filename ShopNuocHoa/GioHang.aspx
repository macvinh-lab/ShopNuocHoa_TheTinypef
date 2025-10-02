<%@ Page Title="GIỏ Hàng" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="GioHang.aspx.cs" Inherits="ShopNuocHoa.Contact" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <link rel="stylesheet" href="css/css.css" />
    <main aria-labelledby="title">
        <h2 id="title" style="text-align:center"><%: Title %></h2>
        <div>
            <asp:GridView ID="GridViewCart" runat="server" AutoGenerateColumns="False" DataKeyNames="IDGioHang" OnRowDeleting="GridViewCart_RowDeleting">
    <Columns>
        <asp:BoundField DataField="TenSanPham" HeaderText="Sản phẩm" />
        <asp:TemplateField HeaderText="Đơn Giá">
    <ItemTemplate>
        <p class="product-price">
            <%# Eval("GiaBan", "{0:n0}") %> VND
        </p>
    </ItemTemplate>
</asp:TemplateField>
        <asp:TemplateField HeaderText="Số lượng">
            <ItemTemplate>
                <asp:TextBox ID="TxtQuantity" runat="server" Text='<%# Eval("SoLuong") %>' Width="50px" />
                <asp:Button ID="UpdateButton" runat="server" Text="Cập nhật" CommandArgument='<%# Eval("IDGioHang") %>' OnClick="UpdateButton_Click" />
            </ItemTemplate>
        </asp:TemplateField>
       <asp:TemplateField HeaderText="Thành tiền">
    <ItemTemplate>
        <p class="product-price">
            <%# Eval("ThanhTien", "{0:n0}") %> VND
        </p>
    </ItemTemplate>
</asp:TemplateField>
        <asp:CommandField ShowDeleteButton="True" DeleteText="Xóa" />
    </Columns>
</asp:GridView>
        </div>
    <div>
        <h3>Thông tin giao hàng</h3>
<asp:TextBox ID="TxtHoTen" runat="server" Placeholder="Họ và tên"></asp:TextBox>
<asp:TextBox ID="TxtSoDienThoai" runat="server" Placeholder="Số điện thoại"></asp:TextBox>
<asp:TextBox ID="TxtDiaChi" runat="server" Placeholder="Địa chỉ"></asp:TextBox>

<h4>Chọn phương thức thanh toán:</h4>
<asp:RadioButtonList ID="PaymentMethodList" runat="server" OnSelectedIndexChanged="PaymentMethodList_SelectedIndexChanged">
    <asp:ListItem Text="Thanh toán khi nhận hàng" Value="COD"></asp:ListItem>
    <asp:ListItem Text="Thanh toán trước (QR Code)" Value="Online"></asp:ListItem>
</asp:RadioButtonList>

<div id="QRCodeSection" runat="server" visible="false">
    <p>Quét mã QR để thanh toán:</p>
    <img src="Image/QRcode.jpg" alt="QR Code" style="height: 275px; width: 300px"/>
    <asp:FileUpload ID="ProofOfPayment" runat="server" Visible="false" />
</div>

<asp:Button ID="BtnCheckout" runat="server" Text="Thanh toán" OnClick="BtnCheckout_Click" />

    </div>
    </main>
</asp:Content>
