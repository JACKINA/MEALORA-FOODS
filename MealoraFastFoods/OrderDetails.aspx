<%@ Page Title="Order Details" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="OrderDetails.aspx.cs" Inherits="MealoraFastFoods.OrderDetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
<div class="container my-5">
    <div class="card">
        <div class="card-header bg-white d-flex justify-content-between align-items-center">
            <h4>Order Details</h4>
            <a href="~/MyOrders.aspx" runat="server" class="btn btn-secondary btn-sm">Back to My Orders</a>
        </div>
        <div class="card-body">
            <div class="row mb-4">
                <div class="col-md-6">
                    <p><strong>Order #:</strong> <asp:Label ID="OrderIDLabel" runat="server" /></p>
                    <p><strong>Date:</strong> <asp:Label ID="OrderDateLabel" runat="server" /></p>
                    <p><strong>Status:</strong> <asp:Label ID="StatusLabel" runat="server" /></p>
                </div>
                <div class="col-md-6">
                    <p><strong>Payment:</strong> <asp:Label ID="PaymentLabel" runat="server" /></p>
                    <p><strong>Address:</strong> <asp:Label ID="AddressLabel" runat="server" /></p>
                    <p><strong>Instructions:</strong> <asp:Label ID="InstructionsLabel" runat="server" /></p>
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
</asp:Content>