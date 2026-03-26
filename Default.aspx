<%@ Page Title="Login Page" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="eduportalwebapp._Default" %>

 <asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <div style="display:flex;align-items:center; height:100vh;">

    <div class="container col-5 p-5 shadow-lg rounded rounded-3">

        <h3>Login Form</h3>

        <asp:Label ID="email" runat="server"  Text="Email"></asp:Label>

        <asp:TextBox ID="txt_email" runat="server" type="email" CssClass="form-control"  ></asp:TextBox>
        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Email is Required" ControlToValidate="txt_email" CssClass="text-danger"></asp:RequiredFieldValidator>
        <br />
        <asp:Label ID="password" runat="server" Text="Password"></asp:Label>

        <asp:TextBox ID="txt_pwd" runat="server" type="password" CssClass="form-control"  ></asp:TextBox>
        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Password Required" ControlToValidate="txt_pwd" CssClass="text-danger"></asp:RequiredFieldValidator>
        <br /><br />
        <asp:Button ID="btn_login" runat="server"  CssClass="btn btn-primary" Text="Login" OnClick="Btn_login"/>

    </div>
</div>
    <script>
        document.getElementById("nav").hidden = true;

    </script>

</asp:Content>
