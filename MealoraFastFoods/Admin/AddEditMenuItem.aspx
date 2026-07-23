<%@ Page Title="Add/Edit Menu Item" Language="C#" MasterPageFile="~/Site.Master" 
    AutoEventWireup="true" CodeBehind="AddEditMenuItem.aspx.cs" 
    Inherits="MealoraFastFoods.Admin.AddEditMenuItem" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
<div style="margin-top: 80px;">
  <div class="container">
    <div class="card p-4" style="max-width: 600px; margin: auto;">

        <h3><asp:Label ID="PageTitle" runat="server" Text="Add New Item" /></h3>
        <hr />

        <asp:HiddenField ID="ItemIDHidden" runat="server" Value="0" />

        <div class="mb-3">
            <label>Item Name</label>
            <asp:TextBox ID="ItemNameBox" runat="server" CssClass="form-control" />
        </div>

        <div class="mb-3">
            <label>Category</label>
            <asp:DropDownList ID="CategoryList" runat="server" CssClass="form-control"
                DataTextField="CategoryName" DataValueField="CategoryID">
            </asp:DropDownList>
        </div>

        <div class="mb-3">
            <label>Description</label>
            <asp:TextBox ID="DescriptionBox" runat="server" CssClass="form-control" 
                TextMode="MultiLine" Rows="3" />
        </div>

        <div class="mb-3">
            <label>Price (UGX)</label>
            <asp:TextBox ID="PriceBox" runat="server" CssClass="form-control" />
        </div>

        <div class="mb-3">
            <label>Image URL</label>
            <asp:TextBox ID="ImageUrlBox" runat="server" CssClass="form-control" />
        </div>

        <div class="form-check mb-3">
            <asp:CheckBox ID="AvailableCheck" runat="server" 
                CssClass="form-check-input" Checked="true" />
            <label class="form-check-label">Available</label>
        </div>

        <asp:Label ID="ErrorLabel" runat="server" CssClass="text-danger" Visible="false" />

        <div class="d-flex gap-2 mt-3">
            <asp:Button ID="SaveBtn" runat="server" Text="Save" 
                CssClass="btn btn-primary" OnClick="SaveBtn_Click" />
            <a href="ManageMenu.aspx" class="btn btn-secondary">Cancel</a>
        </div>

    </div>
  </div>
</div>
</asp:Content>