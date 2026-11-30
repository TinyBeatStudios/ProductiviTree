 <%@ Page Title="Register" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="UI_Layer.Register" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <section class="auth-page">
        <div class="auth-card">
            <h1 class="auth-header">Create Your Account!</h1>

            <asp:Label ID="MessageLabel" runat="server" CssClass="form-message" />

            <div class="auth-form">
                <div class="auth-form-row">
                    <asp:Label runat="server" AssociatedControlID="username" Text="Username:"></asp:Label>
                    <asp:TextBox ID="username" runat="server"></asp:TextBox>
                </div>

                <div class="auth-form-row">
                    <asp:Label runat="server" AssociatedControlID="email" Text="Email:"></asp:Label>
                    <asp:TextBox ID="email" runat="server" TextMode="Email"></asp:TextBox>
                </div>

                <div class="auth-form-row">
                    <asp:Label runat="server" AssociatedControlID="password" Text="Password:"></asp:Label>
                    <asp:TextBox ID="password" runat="server" TextMode="Password"></asp:TextBox>
                </div>

                <div class="auth-form-row">
                    <asp:Label runat="server" AssociatedControlID="confirm_password" Text="Confirm Password:"></asp:Label>
                    <asp:TextBox ID="confirm_password" runat="server" TextMode="Password"></asp:TextBox>
                </div>

                <div class="auth-form-row">
                    <p></p>
                    <asp:Button ID="registerButton" runat="server" Text="Register" OnClick="registerButton_Click"/>
                </div>
            </div>

            <p class="auth-footer">Already have an account? <a runat="server" href="~/Login.aspx">Login here!</a>.</p>
        </div>
    </section>

</asp:Content>