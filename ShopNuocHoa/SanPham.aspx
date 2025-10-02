<%@ Page Title="Sản Phẩm" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="SanPham.aspx.cs" Inherits="ShopNuocHoa.SanPham" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
<link rel="stylesheet" href="css/css.css" />
<main aria-labelledby="title">
<h2 id="title" style="text-align:center; height: 60px"><%: Title %></h2>
<div style="height 90px">

            

    </div>
    <hr/>
    <div class="row">
    <asp:Repeater ID="ProductRepeater" runat="server" >
    <ItemTemplate>
            <div class="product-card">
            <img src='<%# string.IsNullOrEmpty(Eval("HinhAnh").ToString()) ? ResolveUrl("~/Image/default.png") : ResolveUrl("~/Image/") + Eval("HinhAnh") %>' alt='<%# Eval("TenSanPham") %>' class="product-image">
            <div class="product-info">
            <h3 class="product-title"><%# Eval("TenSanPham") %></h3>
            <p class="product-price"><%# Eval("GiaBan", "{0:n0}") %> VND</p>
            <asp:Button ID="BuyButton" runat="server" Text="Mua ngay" Class="buy-button" CommandArgument='<%# Eval("IDSP") %>' OnClick="BuyButton_Click" />
    </div>
    </div>
   
</ItemTemplate>
</asp:Repeater>
</div>
</main>
</asp:Content>
