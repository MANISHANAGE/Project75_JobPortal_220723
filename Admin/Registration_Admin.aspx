<%@ Page Title="" Language="C#" MasterPageFile="~/Default.Master" AutoEventWireup="true" CodeBehind="Registration_Admin.aspx.cs" Inherits="Project75_JobPortal_220723.Admin.Registration_Admin" %>
<%@ Register Src="~/Header.ascx" TagName="MyHeader" TagPrefix="aa" %>
<%@ Register Src="~/Footer.ascx" TagName="MyFooter" TagPrefix="aa" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<div>
        <center>
            <h1 style="color:mediumvioletred;background-color:lightskyblue;width:500px">Registration</h1>
            <table  style="background-color:lightskyblue;color:black;font-size:large;" width="500px">
            <tr>
                <td>Name:</td>
                <td><asp:TextBox ID="txtname" runat="server" width="200px"></asp:TextBox></td>
            </tr>
           
           <tr>
                <td>Gender:</td>
                <td>
                    <asp:RadioButtonList ID="rblgender" runat="server" Width="300px" RepeatColumns="3"></asp:RadioButtonList>
                </td>
            </tr>

            <tr>
                <td>Email_id:</td>
                <td><asp:TextBox ID="txtemail" runat="server" width="200px"></asp:TextBox></td>
            </tr>

            <tr>
                <td>Password:</td>
                <td><asp:TextBox ID="txtpass" runat="server" width="200px"></asp:TextBox></td>
            </tr>
            <tr>
                <td></td>
                <td><asp:Button ID="btnregister" runat="server" Text="Register" Onclick="btnregister_Click" forecolor="Black" Font-Size="Large" BackColor="deeppink"/></td>
            </tr>
            
         </table>
     </center>
 </div>

</asp:Content>
