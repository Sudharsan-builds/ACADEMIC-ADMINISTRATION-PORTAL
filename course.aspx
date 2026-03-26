<%@ Page Title="Course Page" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="course.aspx.cs" Inherits="eduportalwebapp.course" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    
    <div class="row">
        <div class="col">
            <asp:Label ID="Label1" runat="server" Text="Course"></asp:Label>
            <asp:Label ID="lbl_id" runat="server" Text="" Visible="false"></asp:Label>

         <asp:TextBox ID="txt_course" runat="server"  CssClass="form-control"  ></asp:TextBox>
        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Course Required" ControlToValidate="txt_course" CssClass="text-danger"></asp:RequiredFieldValidator>
        <br /><br />
        <asp:Button ID="btn_add" runat="server"  CssClass="btn btn-success me-3" Text="ADD" OnClick="btn_add_click" />
            <asp:Button ID="btn_save" runat="server"  CssClass="btn btn-primary" Text="SAVE" Visible="false" OnClick="btn_save_click" />

        </div>

        <div class="col">
            <asp:GridView ID="table_course" runat="server" CssClass="table table-bordered  table-hover" AutoGenerateColumns="False" OnRowCommand="row_click" >
        <Columns>
            <asp:BoundField DataField="id" HeaderText="ID" />
            <asp:BoundField DataField="Course" HeaderText="Course" />
    <asp:ButtonField  ButtonType="Button"  Text="EDIT" HeaderText="Edit"  CommandName="Edit_Click" ControlStyle-CssClass="btn btn-primary" />
                    
    <asp:ButtonField  ButtonType="Button"  Text="DELETE"  HeaderText="Delete" CommandName="Delete_Click"
         ControlStyle-CssClass="btn btn-danger" />

</Columns>



            </asp:GridView>
            

        </div>


    </div>

</asp:Content>
