<%@ Page Title="My Orders" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="MyOrders.aspx.cs" Inherits="MealoraFastFoods.MyOrders" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container my-5">
        <div class="card">
            <div class="card-header bg-white"><h4>My Orders</h4></div>
            <div class="card-body">
                <asp:GridView ID="OrdersGridView" runat="server" AutoGenerateColumns="False" CssClass="table table-hover" OnRowCommand="OrdersGridView_RowCommand">
                    <Columns>
                        <asp:BoundField DataField="OrderID" HeaderText="Order #" />
                        <asp:BoundField DataField="OrderDate" HeaderText="Date" DataFormatString="{0:dd/MM/yyyy hh:mm tt}" />
                        <asp:TemplateField HeaderText="Total">
                            <ItemTemplate>UGX <%# Eval("TotalAmount", "{0:N0}") %></ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="OrderStatus" HeaderText="Status" />
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:Button ID="DetailsBtn" runat="server" Text="Details" CommandName="ViewDetails" CommandArgument='<%# Eval("OrderID") %>' CssClass="btn btn-sm btn-gold" />
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </div>
</asp:Content>