<%@ Page Title="Đăng Nhập" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="ShopNuocHoa.Login" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <link rel="stylesheet" href="css/css.css" />
<main aria-labelledby="title">
   <h2 id="title" style="text-align:center"><%: Title %></h2>
    <table style="width: 100%;">
        <tr>
            <td style="width: 322px">&nbsp;</td>
            <td style="width: 201px">TÊN ĐĂNG NHẬP:</td>
            <td>
                <asp:TextBox ID="TxtUserName" runat="server" Width="260px"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td style="width: 322px;">&nbsp;</td>
            <td style="width: 201px;">MẬT KHẨU:</td>
            <td>
                <asp:TextBox ID="TxtPass" runat="server" Width="259px" TextMode="Password"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td style="width: 322px">&nbsp;</td>
            <td style="width: 201px">&nbsp;</td>
            <td>
                <asp:Button ID="BtLogin" runat="server" Text="ĐĂNG NHẬP" OnClick="BtLogin_Click" />
                <asp:Button ID="BtForget" runat="server" Text="QUÊN MẬT KHẨU" OnClick="BtForget_Click" />
            </td>
        </tr>
        <tr>
            <td style="width: 322px">&nbsp;</td>
            <td style="width: 201px">&nbsp;</td>
            <td>
               Bạn chưa có tài khoản? <a  runat="server" href="~/DangKy" width="150px">Đăng ký ngay</a> </td>
        </tr>
    </table>

</main>
</asp:Content>
