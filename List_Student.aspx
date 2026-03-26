<%@ Page Language="C#" Title="List Student" AutoEventWireup="true"MasterPageFile="~/Site.Master" CodeBehind="List_Student.aspx.cs" Inherits="eduportalwebapp.List_Student" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container">
        <asp:GridView ID="table_student" runat="server" CssClass="table table-bordered  table-hover" AutoGenerateColumns="False" OnRowCommand="table_student_row_click" >
           <Columns>

               <asp:BoundField DataField="id" HeaderText="ID" />
               <asp:BoundField DataField="Name" HeaderText="Name" />
               <asp:BoundField DataField="Course" HeaderText="Course" /> 
               <asp:TemplateField HeaderText="DateofBirth">
                   <ItemTemplate>
                       <%#Convert.ToDateTime(Eval("DateofBirth")).ToString("dd/MM/yyyy") %>
                   </ItemTemplate>
               </asp:TemplateField>
               <asp:BoundField DataField="Gender" HeaderText="Gender" />
               <asp:BoundField DataField="Email" HeaderText="Email" />
               <asp:BoundField DataField="PhoneNumber" HeaderText="Phone Number" />
               <asp:BoundField DataField="Address" HeaderText="Address" />
              <asp:ButtonField  ButtonType="Button" Text="EDIT" HeaderText="Edit"  CommandName="Edit" ControlStyle-CssClass="btn btn-primary" />
              <asp:ButtonField  ButtonType="Button"  Text="DELETE"  HeaderText="Delete" CommandName="Delete1" ControlStyle-CssClass="btn btn-danger" />
           </Columns> 
        
        </asp:GridView>
</div>
    </asp:Content>