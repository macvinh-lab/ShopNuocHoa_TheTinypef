<%@ Page Title="Quên Mật Khẩu" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="FgPass.aspx.cs" Inherits="ShopNuocHoa.FgPass" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <link rel="stylesheet" href="css/css.css" />
    <main aria-labelledby="title">
        <h2 id="title" style="text-align:center"><%: Title %></h2>
            <table style="width: 100%;">
        <tr>
            <td style="width: 296px; height: 49px;"></td>
            <td style="width: 201px; height: 49px;">TÊN ĐĂNG NHẬP:</td>
            <td style="height: 49px">
                <asp:TextBox ID="TxtUserName" runat="server" Width="260px"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td style="width: 296px;">&nbsp;</td>
            <td style="width: 201px;">EMAIL:</td>
            <td>
                <asp:TextBox ID="TxtEmail" runat="server" Width="259px" TextMode="Email"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td style="width: 296px">&nbsp;</td>
            <td style="width: 201px">&nbsp;</td>
            <td>
                <asp:Button ID="BtLogin" runat="server" Text="GOT IT" />
            </td>
        </tr>
        <tr>
            <td style="width: 296px">&nbsp;</td>
            <td style="width: 201px">&nbsp;</td>
            <td>
               <a  runat="server" href="~/Login" width="150px">Đăng Nhập</a> </td>
        </tr>
    </table>
    </main>
</asp:Content>
