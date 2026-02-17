<%@ Page Title="" Language="C#" MasterPageFile="~/Default.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="Project75_JobPortal_220723.Login" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div>
        <center>
          <h1 style="color:mediumvioletred;background-color:lightskyblue;width:500px">Registration</h1>
          <table  style="background-color:lightskyblue;color:black;font-size:large;" width="500px">
            <tr>
                <td>User Type:</td>
                <td>
                    <asp:DropDownList ID="ddlusertype" runat="server" width="200px"></asp:DropDownList>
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
                <td><asp:Button ID="btnlogin" runat="server" Text="Login" Onclick="btnlogin_Click" forecolor="Black" Font-Size="Large" BackColor="deeppink"/></td>
            </tr>

            <tr>
                <td></td>
                <td><asp:Label ID="lblmsg" runat="server" ForeColor="Brown" Font-Bold="true"></asp:Label></td>
            </tr>

            
          </table>
       </center>
    </div>

</asp:Content>
