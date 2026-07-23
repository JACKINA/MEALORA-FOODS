<%@ Page Title="Order Details" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="OrderDetails.aspx.cs" Inherits="MealoraFastFoods.Admin.OrderDetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
<div style="margin-top: 80px;">
<div class="container">
    <div class="card">
        <div class="card-header bg-white d-flex justify-content-between align-items-center">
            <h4>Order Details (Admin)</h4>
            <a href="~/Admin/ManageOrders.aspx" runat="server" class="btn btn-secondary btn-sm">Back to Orders</a>
        </div>
        <div class="card-body">
            <div class="row mb-4">
                <div class="col-md-6">
                    <p><strong>Order #:</strong> <asp:Label ID="OrderIDLabel" runat="server" /></p>
                    <p><strong>Date:</strong> <asp:Label ID="OrderDateLabel" runat="server" /></p>
                    <p><strong>Customer:</strong> <asp:Label ID="CustomerLabel" runat="server" /></p>
                </div>
                <div class="col-md-6">
                    <p><strong>Status:</strong> <asp:Label ID="StatusLabel" runat="server" /></p>
                    <p><strong>Payment:</strong> <asp:Label ID="PaymentLabel" runat="server" /></p>
                    <p><strong>Address:</strong> <asp:Label ID="AddressLabel" runat="server" /></p>
                </div>
            </div>

            <h5>Items Ordered</h5>
            <asp:GridView ID="OrderItemsGridView" runat="server" AutoGenerateColumns="False" 
                CssClass="table table-bordered">
                <Columns>
                    <asp:BoundField DataField="ItemName" HeaderText="Item" />
                    <asp:BoundField DataField="Quantity" HeaderText="Qty" />
                    <asp:BoundField DataField="UnitPrice" HeaderText="Unit Price" DataFormatString="{0:C2}" />
                    <asp:BoundField DataField="Subtotal" HeaderText="Subtotal" DataFormatString="{0:C2}" />
                </Columns>
            </asp:GridView>

            <div class="text-end mt-3">
                <h5>Total: <span class="total-price">
                    <asp:Label ID="TotalLabel" runat="server" />
                </span></h5>
            </div>
        </div>
    </div>
</div>
</div>
</asp:Content>