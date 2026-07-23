<%@ Page Title="Manage Menu" Language="C#" MasterPageFile="~/Site.Master" 
    AutoEventWireup="true" CodeBehind="ManageMenu.aspx.cs" 
    Inherits="MealoraFastFoods.Admin.ManageMenu" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
<div style="margin-top: 80px;">
  <div class="container">
    <h2>Manage Menu</h2>
    <a href="AddEditMenuItem.aspx" class="btn btn-primary mb-3">Add New Item</a>

    <asp:GridView ID="MenuGridView" runat="server" AutoGenerateColumns="False" 
        CssClass="table table-bordered" OnRowCommand="MenuGridView_RowCommand">
        <Columns>
            <asp:BoundField DataField="ItemID" HeaderText="ID" />
            <asp:BoundField DataField="ItemName" HeaderText="Name" />
            <asp:BoundField DataField="CategoryName" HeaderText="Category" />
            <asp:BoundField DataField="Price" HeaderText="Price" DataFormatString="{0:C2}" />
            <asp:CheckBoxField DataField="IsAvailable" HeaderText="Available" />
            <asp:TemplateField HeaderText="Actions">
                <ItemTemplate>
                    <asp:Button ID="EditBtn" runat="server" Text="Edit" 
                        CommandName="EditItem" 
                        CommandArgument='<%# Eval("ItemID") %>' 
                        CssClass="btn btn-sm btn-warning" />
                    <asp:Button ID="DeleteBtn" runat="server" Text="Delete" 
                        CommandName="DeleteItem" 
                        CommandArgument='<%# Eval("ItemID") %>' 
                        CssClass="btn btn-sm btn-danger"
                        OnClientClick="return confirm('Delete this item?');" />
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>
  </div>
</div>
</asp:Content>