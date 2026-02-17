<%@ Page Title="" Language="C#" MasterPageFile="~/JobSeeker/JobSeeker.Master" AutoEventWireup="true" CodeBehind="HomeJobSeeker.aspx.cs" Inherits="Project75_JobPortal_220723.JobSeeker.HomeJobSeeker" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<center>
<table style="font-size:large">
    
    <tr>
        <td> Name: </td>
        <td><asp:Label ID="lblname" runat="server"></asp:Label> </td>
    </tr>

    <tr>
        <td> Gender: </td>
        <td><asp:Label ID="lblgender" runat="server" ></asp:Label> </td>
    </tr>

    <tr>
        <td> Date of Birth: </td>
        <td><asp:Label ID="lbldob" runat="server" ></asp:Label> </td>
    </tr>

    <tr>
        <td> Profile: </td>
        <td><asp:Label ID="lblprofile" runat="server" ></asp:Label> </td>
    </tr>

    <tr>
        <td> Profile skills: </td>
        <td><asp:Label ID="lblprofileskills" runat="server" ></asp:Label> </td>
    </tr>

    <tr>
        <td>Qualification:</td>
        <td><asp:Label ID="lblqualification" runat="server"  ></asp:Label></td>
     </tr>

    <tr>
       <td>Address:</td>
       <td><asp:Label ID="lbladdress" runat="server"  ></asp:Label></td>
    </tr>

    <tr>
        <td>Image:</td>
        <td><asp:Image ID="imgjobseeker" runat="server" width="100px" Height="70px" ></asp:Image></td>
     </tr>

    <tr>
        <td>Resume:</td>
        <td><asp:LinkButton ID="btnresume" runat="server"  OnClick="btnresume_Click" ></asp:LinkButton></td>
     </tr>

     <tr>
        <td> Email id: </td>
        <td><asp:Label ID="lblemail" runat="server" ></asp:Label> </td>
     </tr>

     <tr>
        <td> Password: </td>
        <td><asp:Label ID="lblpassword" runat="server" ></asp:Label> </td>
     </tr>

    <tr>
        <td> Date: </td>
        <td><asp:Label ID="lbladmindate" runat="server" ></asp:Label> </td>
    </tr>
    
    <tr>
        <td> </td>
        <td> 
             <asp:Button ID="btnedit" runat="server" Text="Edit" OnClick="btnedit_Click" Font-Size="Large" ForeColor="white" BackColor="Brown" 
             BorderColor="Lavender" CommandName="B" CommandArgument='<%#Eval("js_Id")%>' />
        </td>
    </tr>
    

    <%--<asp:Button id="btnedit" runat="server" Text="Edit"  Font-Size="Large" ForeColor="white" BackColor="Brown" 
             BorderColor="Lavender" CommandName="B" CommandArgument='<%#Eval("id")%>' ></asp:Button>--%>

</table>
</center>
     <%--<tr>
       <td>Country:</td>
       <td><asp:Label ID="lblcountry" runat="server"  ></asp:Label></td>
     </tr>

     <tr>
       <td>State:</td>
       <td><asp:Label ID="lblstate" runat="server" ></asp:Label></td>
     </tr>

     <tr>
       <td>City:</td>
       <td><asp:Label ID="lblcity" runat="server" ></asp:Label></td>
     </tr>--%>

</asp:Content>
