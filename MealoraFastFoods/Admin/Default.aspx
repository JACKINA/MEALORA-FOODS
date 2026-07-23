<%@ Page Title="Admin Dashboard" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="MealoraFastFoods.Admin.Default" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div style="margin-top: 80px;">
        <div class="container">
            <h2>Admin Dashboard</h2>
            <div class="row mb-4">
                <div class="col-md-3">
                    <div class="card text-white bg-primary mb-3">
                        <div class="card-body">
                            <h5 class="card-title">Total Orders</h5>
                            <asp:Label ID="TotalOrdersLabel" runat="server" CssClass="display-4" Text="0"></asp:Label>
                        </div>
                    </div>
                </div>
                <div class="col-md-3">
                    <div class="card text-white bg-warning mb-3">
                        <div class="card-body">
                            <h5 class="card-title">Pending Orders</h5>
                            <asp:Label ID="PendingOrdersLabel" runat="server" CssClass="display-4" Text="0"></asp:Label>
                        </div>
                    </div>
                </div>
                <div class="col-md-3">
                    <div class="card text-white bg-success mb-3">
                        <div class="card-body">
                            <h5 class="card-title">Total Revenue</h5>
                            <asp:Label ID="RevenueLabel" runat="server" CssClass="display-4" Text="$0"></asp:Label>
                        </div>
                    </div>
                </div>
                <div class="col-md-3">
                    <div class="card text-white bg-info mb-3">
                        <div class="card-body">
                            <h5 class="card-title">Menu Items</h5>
                            <asp:Label ID="MenuItemsLabel" runat="server" CssClass="display-4" Text="0"></asp:Label>
                        </div>
                    </div>
                </div>
            </div>
            <h3>Recent Orders</h3>
            <asp:GridView ID="RecentOrdersGridView" runat="server" AutoGenerateColumns="False" CssClass="table table-striped" OnRowCommand="RecentOrdersGridView_RowCommand">
                <Columns>
                    <asp:BoundField DataField="OrderID" HeaderText="#" />
                    <asp:BoundField DataField="OrderDate" HeaderText="Date" DataFormatString="{0:MM/dd/yyyy}" />
                    <asp:BoundField DataField="TotalAmount" HeaderText="Total" DataFormatString="{0:C2}" />
                    <asp:BoundField DataField="OrderStatus" HeaderText="Status" />
                    <asp:TemplateField>
                        <ItemTemplate>
                            <asp:Button ID="ManageBtn" runat="server" Text="Manage" CommandName="ManageOrder" CommandArgument='<%# Eval("OrderID") %>' CssClass="btn btn-sm btn-secondary" />
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </div>
</asp:Content>