<%@ Page Title="" Language="C#" MasterPageFile="~/JobRecruiter/JobRecruiter.Master" AutoEventWireup="true" CodeBehind="JobPost_JobRecruiter.aspx.cs" Inherits="Project75_JobPortal_220723.JobRecruiter.JobPost_JobRecruiter" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div>
        <center>
            <h1 style="color:mediumvioletred;background-color:lightskyblue;width:500px">Registration</h1>
            <table  style="background-color:lightskyblue;color:black;font-size:large;" width="500px">
            <tr>
                <td>Job Profile:</td>
                <td><asp:DropDownList ID="ddljobprofile" runat="server" width="200px"></asp:DropDownList></td>
            </tr>

            <tr>
                <td>Job Location:</td>
                <td><asp:DropDownList ID="ddljoblocation" runat="server" width="200px"></asp:DropDownList></td>
            </tr>
           
            <tr>
                <td>Minimum EXP:</td>
                <td><asp:TextBox ID="txtminexp" runat="server" width="200px"></asp:TextBox></td>
            </tr>

            <tr>
                <td>Maximum EXP:</td>
                <td><asp:TextBox ID="txtmaxexp" runat="server" width="200px"></asp:TextBox></td>
            </tr>

            <tr>
                <td>Minimum Salary:</td>
                <td><asp:TextBox ID="txtminsal" runat="server" width="200px"></asp:TextBox></td>
            </tr>

            <tr>
                <td>Maximum Salary:</td>
                <td><asp:TextBox ID="txtmaxsal" runat="server" width="200px"></asp:TextBox></td>
            </tr>

            <tr>
                <td>No. of Vacancy:</td>
                <td><asp:TextBox ID="txtnoofvacancy" runat="server" width="200px"></asp:TextBox></td>
            </tr>

            <tr>
                <td>Comments:</td>
                <td><asp:TextBox ID="txtcomments" runat="server" width="200px" Height="80px"></asp:TextBox></td>
            </tr>

            <tr>
                <td></td>
                <td><asp:Button ID="btnjobpost" runat="server" Text="Create Job" Onclick="btnjobpost_Click" forecolor="Black" Font-Size="Large" BackColor="#ff66cc"/></td>
            </tr>
            
          </table>
      </center>
    </div>

</asp:Content>
