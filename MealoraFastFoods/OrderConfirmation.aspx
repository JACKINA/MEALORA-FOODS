<%@ Page Title="Order Confirmation" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="OrderConfirmation.aspx.cs" Inherits="MealoraFastFoods.OrderConfirmation" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container text-center my-5">
        <div class="card p-5">
            <div class="empty-cart-icon">✅</div>
            <h2 class="text-success">Thank You!</h2>
            <p>Your order #<asp:Label ID="OrderIDLabel" runat="server" Font-Bold="true" /> has been placed successfully.</p>
            <a href="MyOrders.aspx" class="btn-gold btn mt-3">View My Orders</a>
            <a href="Menu.aspx" class="btn-outline-secondary btn mt-2">Continue Shopping</a>
        </div>
    </div>
</asp:Content>