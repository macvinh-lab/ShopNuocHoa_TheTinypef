<%@ Page Title="Đăng Ký" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="DangKy.aspx.cs" Inherits="ShopNuocHoa.DangKyaspx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <link rel="stylesheet" href="css/css.css" />
 <main aria-labelledby="title">
    <h2 id="title" style="text-align:center"><%: Title %></h2>
  <table style="width: 100%;">
    <tr>
        <td style="width: 260px">&nbsp;</td>
        <td style="width: 232px">TÊN ĐĂNG NHẬP:</td>
        <td>
            <asp:TextBox ID="TxtUserNameDK" runat="server" Width="260px"></asp:TextBox>
        </td>
    </tr>
    <tr>
        <td style="width: 260px">&nbsp;</td>
        <td style="width: 232px">MẬT KHẨU:</td>
        <td>
            <asp:TextBox ID="TxtPassDK" runat="server" Width="259px" TextMode="Password"></asp:TextBox>
        </td>
    </tr>
    <tr>
        <td style="width: 260px">&nbsp;</td>
        <td style="width: 232px">NHẬP LẠI MẬT KHẨU:</td>
        <td>
            <asp:TextBox ID="TxtConfirm" runat="server" Width="260px" TextMode="Password"></asp:TextBox>
        </td>
    </tr>
    <tr>
        <td style="width: 260px">&nbsp;</td>
        <td style="width: 232px">EMAIL:</td>
        <td>
            <asp:TextBox ID="TxtEmail" runat="server" Width="260px" TextMode="Email"></asp:TextBox>
        </td>
    </tr>
    <tr>
        <td style="width: 260px">&nbsp;</td>
        <td style="width: 232px">&nbsp;</td>
        <td>
            <asp:Button ID="BtDangKy" runat="server" Text="ĐĂNG KÝ" OnClick="BtDangKy_Click" />
        </td>
    </tr>
    <tr>
        <td style="width: 260px">&nbsp;</td>
        <td style="width: 232px">&nbsp;</td>
        <td>
            Bạn đã có tài khoản? <a runat="server" href="~/Login">Đăng nhập ngay</a></td>
    </tr>
</table>
 </main>
</asp:Content>
