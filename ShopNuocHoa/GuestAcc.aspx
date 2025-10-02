<%@ Page Title="TÀI KHOẢN CÁ NHÂN" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="GuestAcc.aspx.cs" Inherits="ShopNuocHoa.GuestAcc" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
     <link rel="stylesheet" href="css/AdStyle.css" />
 <main>
      <h2 id="title" style="text-align:center"><%: Title %></h2>
      <hr />
      <div style="height: 25px">

 </div>
 <div class="myrow">
 <div class="left">
     <label style="border-radius: 2px; border:solid; height: 100%; width: 70%; padding: 10px 20px">
         <asp:Button ID="Infor" runat="server" Text="THÔNG TIN CÁ NHÂN" style="width: 90%" CssClass="buttonAD" />
         <asp:Button ID="History" runat="server" Text="LỊCH SỬ MUA HÀNG" style="width: 90%" CssClass="buttonAD"/>
         <asp:Button ID="Help" runat="server" Text="HƯỚNG DẪN SỬ DỤNG" style="width: 90%" CssClass="buttonAD"/>
         <asp:Button ID="Logout" runat="server" Text="ĐĂNG XUẤT" style="width: 90%" CssClass="buttonAD" OnClick="Logout_Click"/>
     </label>
 </div>
     </main>
</div>
</asp:Content>
