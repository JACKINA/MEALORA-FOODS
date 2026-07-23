<%@ Page Title="Register" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="MealoraFastFoods.Register" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container d-flex justify-content-center align-items-center" style="min-height: 70vh;">
        <div class="card p-4" style="width: 100%; max-width: 500px;">
            <h3 class="text-center mb-4">Register</h3>
            <asp:Label ID="ErrorLabel" runat="server" CssClass="text-danger" Visible="false" />
            <div class="row">
                <div class="col-md-6 mb-3"><asp:TextBox ID="FirstNameBox" runat="server" placeholder="First Name" CssClass="form-control" /></div>
                <div class="col-md-6 mb-3"><asp:TextBox ID="LastNameBox" runat="server" placeholder="Last Name" CssClass="form-control" /></div>
            </div>
            <div class="mb-3"><asp:TextBox ID="UsernameBox" runat="server" placeholder="Username" CssClass="form-control" /></div>
            <div class="mb-3"><asp:TextBox ID="EmailBox" runat="server" placeholder="Email" TextMode="Email" CssClass="form-control" /></div>
            <div class="mb-3"><asp:TextBox ID="PhoneBox" runat="server" placeholder="Phone Number" CssClass="form-control" /></div>
            <div class="mb-3"><asp:TextBox ID="AddressBox" runat="server" placeholder="Address" TextMode="MultiLine" Rows="2" CssClass="form-control" /></div>
            <div class="mb-3"><asp:TextBox ID="PasswordBox" runat="server" placeholder="Password" TextMode="Password" CssClass="form-control" /></div>
            <div class="mb-3"><asp:TextBox ID="ConfirmPasswordBox" runat="server" placeholder="Confirm Password" TextMode="Password" CssClass="form-control" /></div>
            <asp:Button ID="RegisterBtn" runat="server" Text="Register" CssClass="btn-gold btn w-100" OnClick="RegisterBtn_Click" />
        </div>
    </div>
</asp:Content>