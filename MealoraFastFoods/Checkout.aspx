<%@ Page Title="Checkout" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Checkout.aspx.cs" Inherits="MealoraFastFoods.Checkout" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container my-5">
        <div class="row">
            <div class="col-md-7">
                <div class="card mb-4">
                    <div class="card-header bg-white"><h4>Shipping Information</h4></div>
                    <div class="card-body">
                        <div class="mb-3"><label>Full Name</label><asp:TextBox ID="FullNameBox" runat="server" CssClass="form-control" /></div>
                        <div class="mb-3"><label>Phone Number</label><asp:TextBox ID="PhoneBox" runat="server" CssClass="form-control" /></div>
                        <div class="mb-3"><label>Delivery Address</label><asp:TextBox ID="AddressBox" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" /></div>
                        <div class="mb-3"><label>Special Instructions</label><asp:TextBox ID="InstructionsBox" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2" /></div>
                    </div>
                </div>
                <div class="card">
                    <div class="card-header bg-white"><h4>Payment Method</h4></div>
                    <div class="card-body">
                        <asp:DropDownList ID="PaymentMethodList" runat="server" CssClass="form-select">
                            <asp:ListItem>Cash on Delivery</asp:ListItem>
                            <asp:ListItem>Mobile Money (MTN, Airtel)</asp:ListItem>
                            <asp:ListItem>Credit Card</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                </div>
            </div>
            <div class="col-md-5">
                <div class="card">
                    <div class="card-header bg-white"><h4>Your Order</h4></div>
                    <div class="card-body">
                        <asp:Repeater ID="OrderItemsRepeater" runat="server">
                            <ItemTemplate>
                                <div class="d-flex justify-content-between mb-2">
                                    <span><%# Eval("Quantity") %> x <%# Eval("ItemName") %></span>
                                    <span>UGX <%# Eval("Subtotal", "{0:N0}") %></span>
                                </div>
                            </ItemTemplate>
                        </asp:Repeater>
                        <hr />
                        <div class="d-flex justify-content-between">
                            <strong>Total</strong>
                            <strong class="total-price">UGX <asp:Label ID="TotalLabel" runat="server" Text="0" /></strong>
                        </div>
                        <asp:Button ID="PlaceOrderBtn" runat="server" Text="Place Order" CssClass="btn-gold btn w-100 mt-3" OnClick="PlaceOrderBtn_Click" />
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>