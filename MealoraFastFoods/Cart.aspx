<%@ Page Title="Shopping Cart" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Cart.aspx.cs" Inherits="MealoraFastFoods.Cart" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container my-5">
        <div class="row">
            <div class="col-lg-7">
                <div class="card"><div class="card-header bg-white"><h4>Your Cart</h4></div>
                <div class="card-body">
                    <asp:GridView ID="CartGridView" runat="server" AutoGenerateColumns="False" CssClass="table table-borderless" OnRowCommand="CartGridView_RowCommand">
                        <Columns>
                            <asp:TemplateField HeaderText="Product">
                                <ItemTemplate>
                                    <h5><%# Eval("ItemName") %></h5>
                                    <p>class="text-muted" <%# Eval("ItemName") %> </p>
                                    <span class="fw-bold">UGX <%# Eval("Price", "{0:N0}") %></span>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Quantity" ItemStyle-Width="150"><ItemTemplate><asp:TextBox ID="QuantityBox" runat="server" Text='<%# Eval("Quantity") %>' Width="70" CssClass="form-control text-center" /><asp:HiddenField ID="ItemIDHidden" runat="server" Value='<%# Eval("ItemID") %>' /><asp:Button ID="UpdateBtn" runat="server" Text="Update" CommandName="UpdateItem" CssClass="btn btn-sm btn-gold mt-1" /></ItemTemplate></asp:TemplateField>
                            <asp:TemplateField HeaderText="Subtotal"><ItemTemplate><span class="total-price">UGX <%# Eval("Subtotal", "{0:N0}") %></span></ItemTemplate></asp:TemplateField>
                            <asp:TemplateField><ItemTemplate><asp:Button ID="RemoveBtn" runat="server" Text="Remove" CommandName="RemoveItem" CssClass="btn btn-sm btn-outline-danger" /></ItemTemplate></asp:TemplateField>
                        </Columns>
                        <EmptyDataTemplate><div class="text-center py-5"><div class="empty-cart-icon">🛒</div><p>Your cart is empty.</p><a href="Menu.aspx" class="btn-gold btn">Start Shopping</a></div></EmptyDataTemplate>
                    </asp:GridView>
                </div></div>
            </div>
            <div class="col-lg-5">
                <div class="card"><div class="card-header bg-white"><h4>Order Summary</h4></div>
                <div class="card-body">
                    <div class="d-flex justify-content-between mb-2"><span>Subtotal</span><span class="fw-bold total-price">UGX <asp:Label ID="SubtotalLabel" runat="server" Text="0"></asp:Label></span></div>
                    <div class="d-flex justify-content-between mb-2"><span>Delivery charge</span><span>UGX 5,000</span></div>
                    <div class="d-flex justify-content-between mb-3"><span>Tax (10%)</span><span class="total-price">UGX <asp:Label ID="TaxLabel" runat="server" Text="0"></asp:Label></span></div>
                    <hr /><div class="d-flex justify-content-between"><strong>Total</strong><strong class="total-price fs-4">UGX <asp:Label ID="TotalLabel" runat="server" Text="0"></asp:Label></strong></div>
                    <asp:Button ID="CheckoutBtn" runat="server" Text="Proceed to Checkout" CssClass="btn-gold btn w-100 mt-3" OnClick="CheckoutBtn_Click" />
                </div></div>
            </div>
        </div>
    </div>
</asp:Content>