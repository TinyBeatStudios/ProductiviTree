<%@ Page Title="Login" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="UI_Layer.Login" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <section class="auth-page">
        <div class="auth-card">
            <h1 class="auth-header">Welcome to ProductiviTree!</h1>

            <asp:Label ID="MessageLabel" runat="server" CssClass="form-message" />

            <div class="auth-form">
                <div class="auth-form-row">
                    <asp:Label runat="server" AssociatedControlID="username" Text="Username:" />
                    <asp:TextBox ID="username" runat="server" />
                </div>

                <div class="auth-form-row">
                    <asp:Label runat="server" AssociatedControlID="password" Text="Password:" />
                    <asp:TextBox ID="password" runat="server" TextMode="Password" />
                </div>

                <div class="auth-form-row">
                    <p></p>
                    <asp:Button ID="loginButton" runat="server" Text="Login" OnClick="loginButton_Click" />
                </div>
            </div>

            <p class="auth-footer">Don't have an account? <a runat="server" href="~/Register.aspx">Register here</a>.</p>
        </div>
    </section>

</asp:Content>
