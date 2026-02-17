<%@ Page Title="" Language="C#" MasterPageFile="~/JobRecruiter/JobRecruiter.Master" AutoEventWireup="true" CodeBehind="ChangePassword_JobRecruiter.aspx.cs" Inherits="Project75_JobPortal_220723.JobRecruiter.ChangePassword_JobRecruiter" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <center>
    <table>    
        <tr>
                <td>Current password:</td>
                <td><asp:TextBox ID="txtcurrentpassword" runat="server" width="200px"></asp:TextBox></td>
        </tr>
      
        <tr>
                <td>New Password:</td>
                <td><asp:TextBox ID="txtnewpassword" runat="server" width="200px"></asp:TextBox></td>
        </tr>
      
        <tr>
                <td>Confirm New password</td>
                <td><asp:TextBox ID="txtcnfnewpasswprd" runat="server" width="200px"></asp:TextBox></td>
        </tr>

        <tr>
               <td></td>
               <td><asp:Button ID="btncp" runat="server" Text="Change Password" Onclick="btncp_Click" width="205px" 
                   forecolor="Black" Font-Size="Large" BackColor="deeppink"/></td>
        </tr>
       
        <tr>
                <td></td>
                <td><asp:Label ID="lblmsg" runat="server" ForeColor="Red" Font-Bold="true"></asp:Label></td>
       </tr>
        
    </table>
   </center>

</asp:Content>
