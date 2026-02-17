<%@ Page Title="" Language="C#" MasterPageFile="~/Default.Master" AutoEventWireup="true" CodeBehind="Registration_JobSeeker.aspx.cs" Inherits="Project75_JobPortal_220723.JobSeeker.Registration_JobSeeker" %>
<%@ Register Src="~/Header.ascx" TagName="MyHeader" TagPrefix="aa" %>
<%@ Register Src="~/Footer.ascx" TagName="MyFooter" TagPrefix="aa" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit"  TagPrefix="ajax"%>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
   <asp:ScriptManager ID="mng" runat="server"></asp:ScriptManager>
    <div>
         
        <center>
            <h1 style="color:mediumvioletred;background-color:lightskyblue;width:750px">Registration</h1>
            <table  style="background-color:lightskyblue;color:black;font-size:large;" width="750px">
            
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
                <td>Date of Birth:</td>
                <td><asp:TextBox ID="txtdob" runat="server" width="200px"></asp:TextBox>
                    <ajax:CalendarExtender ID="caldob" runat="server" PopupButtonID="txtdob" 
                          PopupPosition="TopRight" TargetControlID="txtdob"/>
                </td>
            </tr>

            <tr>
                <td>Job Profile:</td>
                <td>
                    <asp:DropDownList ID="ddljobprofile" runat="server" OnSelectedIndexChanged="ddlprofile_SelectedIndexChanged" AutoPostBack="true"  Width="300px" ></asp:DropDownList>
                </td>
            </tr>

            <tr id="tr_skills" runat="server">
                <td>Job Profile Skills:</td>
                <td>
                    <asp:CheckBoxList ID="cblskills" runat="server" Width="600px" RepeatColumns="10" ></asp:CheckBoxList>
                </td>
            </tr>

            <tr>
                <td>Qualification:</td>
                <td>
                    <asp:DropDownList ID="ddlqualification" runat="server" Width="300px" ></asp:DropDownList>
               </td>
            </tr>

            <tr>
                <td>Country:</td>
                <td>
                    <asp:DropDownList ID="ddlcountry" runat="server" OnSelectedIndexChanged="ddlcountry_SelectedIndexChanged" AutoPostBack="true" Width="300px" ></asp:DropDownList>
               </td>
            </tr>

            <tr>
                <td>State:</td>
                <td>
                    <asp:DropDownList ID="ddlstate" runat="server"  OnSelectedIndexChanged="ddlstate_SelectedIndexChanged" AutoPostBack="true" Width="300px" ></asp:DropDownList>
               </td>
            </tr>

            <tr>
                <td>City:</td>
                <td>
                    <asp:DropDownList ID="ddlcity" runat="server" Width="300px" ></asp:DropDownList>
               </td>
            </tr>

            <tr>
                <td>Image:</td>
                <td><asp:FileUpload ID="fuimg" runat="server" ></asp:FileUpload></td>
            </tr>

            <tr>
                <td>Resume:</td>
                <td><asp:FileUpload ID="resume" runat="server" ></asp:FileUpload></td>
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
