<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="Manage_jobProfile_Skills.aspx.cs" Inherits="Project75_JobPortal_220723.Admin.Manage_jobProfile_Skills" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<center>
    <table  style="background-color:lightskyblue;color:black;font-size:large;" width="500px">
            <tr>
                <td>JobProfile:</td>
                <td><asp:DropDownList ID="ddljobprofile" runat="server"  width="200px"></asp:DropDownList></td>
            </tr>

            <tr>
                <td>Skills:</td>
                <td><asp:TextBox ID="txtskills" runat="server" width="200px"></asp:TextBox></td>
            </tr>

            <tr>
                <td></td>
                <td>
                    <asp:Button ID="btnsave" runat="server" Text="Save" Onclick="btnsave_Click"
                     forecolor="Black" Font-Size="Large" BackColor="deeppink"/>
                </td>
            </tr>

      <tr>
        <td></td>
        <td>
            <asp:Gridview ID="Gvjobprofileskills" runat="server" AutoGenerateColumns="False" CellPadding="1" BackColor="White" BorderColor="#336666" BorderStyle="Double" BorderWidth="3px">
                
                    <Columns>

                        <asp:TemplateField HeaderText="Skill Id">
                            <ItemTemplate>
                                <%#Eval("skills_id")%>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Job Profile Name">
                            <ItemTemplate>
                                <%#Eval("jpr_name")%>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="SKill Name">
                            <ItemTemplate>
                                <%#Eval("skills_name")%>
                            </ItemTemplate>
                        </asp:TemplateField>
                   </Columns>
          </asp:Gridview>
      </td>
   </tr>
 </table>
</center>

</asp:Content>
