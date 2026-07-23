<%@ Page Title="Login" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="MealoraFastFoods.Login" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container d-flex justify-content-center align-items-center" style="min-height: 70vh;">
        <div class="card p-4" style="width: 100%; max-width: 400px;">
            <h3 class="text-center mb-4">Login</h3>
            <asp:Label ID="ErrorLabel" runat="server" CssClass="text-danger text-center d-block mb-3" Visible="false" />
            <div class="mb-3"><label>Username</label><asp:TextBox ID="UsernameBox" runat="server" CssClass="form-control" /></div>
            <div class="mb-3"><label>Password</label><asp:TextBox ID="PasswordBox" runat="server" TextMode="Password" CssClass="form-control" /></div>
            <asp:Button ID="LoginBtn" runat="server" Text="Login" CssClass="btn-gold btn w-100" OnClick="LoginBtn_Click" />
            <div class="mt-3 text-center"><a href="Register.aspx">Create an account</a></div>
        </div>
    </div>
</asp:Content>