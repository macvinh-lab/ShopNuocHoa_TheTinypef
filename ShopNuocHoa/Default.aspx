<%@ Page Title="Trang Chủ" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="ShopNuocHoa._Default" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <link rel="stylesheet" href="css/Style.css" />
    <main>
        <section class="row" aria-labelledby="aspnetTitle">
            <h1 id="aspnetTitle" style="text-align:center">THE TINYPEF</h1>
        </section>
       <div style="height:25px">

       </div>
    <div class="slider">
    <div class="slides">
        <div class="slide">
            <img src="Image/banner1.jpg" >
        </div>
        <div class="slide">
            <img src="Image/banner2.jpg" >
        </div>
        <div class="slide">
            <img src="Image/banner3.jpg" >
        </div>
    </div>
</div>
    <div class="categories">
        <h2>EVENT</h2>
        <div class="category-row">
            <div class="category-card"> 
                <img src="Image/event_3004.jpg" alt="Danh mục 1" class="category-img">
                <h3>CHÀO MỪNG 30/4 - 1/5 </h3>
            </div>
            <div class="category-card">
                <img src="Image/EventSummer.jpg" alt="Danh mục 2" class="category-img">
                <h3>SIÊU HOT MÙA HÈ</h3>
            </div>
            <div class="category-card">
                <img src="Image/NewPro.jpg" alt="Danh mục 3" class="category-img">
                <h3>SẢN PHẨM MỚI</h3>
            </div>
        </div>
    </div>
       
    </main>
</div>
</asp:Content>
