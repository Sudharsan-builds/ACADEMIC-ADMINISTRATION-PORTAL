<%@ Page Language="C#" Title="Edit Student" AutoEventWireup="true" MasterPageFile="~/Site.Master" CodeBehind="Edit_Student.aspx.cs" Inherits="eduportalwebapp.Edit_Student" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <div class="container">
        <div class="row mb-3">
            <div class="col">
                <asp:Label runat="server" Text="Name"></asp:Label>
                   <asp:TextBox ID="txt_name" runat="server" CssClass="form-control"></asp:TextBox>
                <asp:RequiredFieldValidator  runat="server" ErrorMessage="Name isRequired" CssClass="text-danger" ControlToValidate="txt_name"></asp:RequiredFieldValidator>
            </div>
            <div class="col">
             <asp:Label runat="server" Text="Course"></asp:Label>
                <asp:DropDownList ID="ddl_course" runat="server" CssClass="form-select" DataTextField="course" DataValueField="course" ></asp:DropDownList>    

            </div>

      <div class="row mb-3">
            <div class="col">
                 <asp:Label runat="server" Text="Date of Birth" ></asp:Label>
                 <asp:TextBox ID="dob" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
                <asp:RequiredFieldValidator  runat="server" ErrorMessage="Date of Birth isRequired" CssClass="text-danger" ControlToValidate="dob"></asp:RequiredFieldValidator>
            </div>
            <div class="col">

                 <asp:Label runat="server" Text="Gender"></asp:Label>
                <asp:RadioButton ID="rdo_male" runat="server" Text="Male" GroupName="Gender" />
                <asp:RadioButton ID="rdo_female" runat="server" Text="Female" GroupName="Gender" />
            </div>

       </div>
       <div class="row mb-3">
            <div class="col">
                 <asp:Label runat="server" Text="Email"></asp:Label>
                   <asp:TextBox ID="txt_email" runat="server" TextMode="Email" CssClass="form-control"></asp:TextBox>
                <asp:RequiredFieldValidator  runat="server" ErrorMessage="Email isRequired" CssClass="text-danger" ControlToValidate="txt_email"></asp:RequiredFieldValidator>
            </div>
            <div class="col">
                 <asp:Label runat="server" Text="Phone Number"></asp:Label>
                   <asp:TextBox ID="txt_phonenum" runat="server" TextMode="Number" CssClass="form-control"></asp:TextBox>
                <asp:RequiredFieldValidator  runat="server" ErrorMessage="Phone Number isRequired" CssClass="text-danger" ControlToValidate="txt_phonenum"></asp:RequiredFieldValidator>

            </div>

       </div>
            <div class="row mb-3">
            <div class="col">
                 <asp:Label runat="server" Text="Address"></asp:Label>
                   <asp:TextBox ID="txt_address" runat="server" TextMode="MultiLine" CssClass="form-control"></asp:TextBox>
                <asp:RequiredFieldValidator  runat="server" ErrorMessage="Address isRequired" CssClass="text-danger" ControlToValidate="txt_name"></asp:RequiredFieldValidator>
            </div>
                <div class="col">

                    </div>
                </div>
            <div class="row mb-3">
            <div class="col">
                 <asp:Button ID="btn_save" runat="server" CssClass="btn btn-success" Text="SAVE" OnClick="btn_save_click"   />
                </div>
                <div class="col">
                
    </div>
   
    
   </div>
    </div>

    </div>


    </asp:Content>