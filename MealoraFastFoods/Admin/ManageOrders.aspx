<%@ Page Title="Manage Orders" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ManageOrders.aspx.cs" Inherits="MealoraFastFoods.Admin.ManageOrders" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div style="margin-top: 80px;">
        <div class="container">
            <h2>Manage Orders</h2>
            <asp:GridView ID="OrdersGridView" runat="server" AutoGenerateColumns="False" CssClass="table table-bordered" OnRowCommand="OrdersGridView_RowCommand" OnRowDataBound="OrdersGridView_RowDataBound">
                <Columns>
                    <asp:BoundField DataField="OrderID" HeaderText="#" />
                    <asp:BoundField DataField="OrderDate" HeaderText="Date" DataFormatString="{0:MM/dd/yyyy hh:mm tt}" />
                    <asp:BoundField DataField="Customer" HeaderText="Customer" />
                    <asp:BoundField DataField="Total" HeaderText="Total" DataFormatString="{0:C2}" />
                    <asp:TemplateField HeaderText="Status">
                        <ItemTemplate>
                            <asp:DropDownList ID="StatusDropDown" runat="server" AutoPostBack="true" OnSelectedIndexChanged="StatusChanged">
                                <asp:ListItem>Pending</asp:ListItem><asp:ListItem>Confirmed</asp:ListItem><asp:ListItem>Preparing</asp:ListItem><asp:ListItem>Out for Delivery</asp:ListItem><asp:ListItem>Delivered</asp:ListItem><asp:ListItem>Cancelled</asp:ListItem>
                            </asp:DropDownList>
                            <asp:HiddenField ID="OrderIDHidden" runat="server" Value='<%# Eval("OrderID") %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField><ItemTemplate><asp:Button ID="DetailsBtn" runat="server" Text="Details" CommandName="ViewDetails" CommandArgument='<%# Eval("OrderID") %>' CssClass="btn btn-sm btn-info" /></ItemTemplate></asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </div>
</asp:Content>