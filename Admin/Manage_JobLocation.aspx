<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="Manage_JobLocation.aspx.cs" Inherits="Project75_JobPortal_220723.Admin.Manage_JobLocation" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<center>
<table  style="background-color:lightskyblue;color:black;font-size:large;" width="500px">
            <tr>
                <td>Job Location:</td>
                <td><asp:TextBox ID="txtlocation" runat="server" width="200px"></asp:TextBox></td>
            </tr>

            <tr>
                <td></td>
                <td>
                    <asp:Button ID="btnsave" runat="server" Text="Save" Onclick="btnsave_Click1" 
                     forecolor="Black" Font-Size="Large" BackColor="deeppink"/>
                </td>
            </tr>

      <tr>
        <td></td>
        <td>
            <asp:Gridview ID="Gvjoblocation" runat="server" AutoGenerateColumns="False" CellPadding="1"  BackColor="White" BorderColor="#336666" BorderStyle="Double" BorderWidth="3px">
                
                    <Columns>
                        <asp:TemplateField HeaderText="JobLocation Id">
                            <ItemTemplate>
                                <%#Eval("jl_id")%>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="JobLocation Name">
                            <ItemTemplate>
                                <%#Eval("jl_name")%>
                            </ItemTemplate>
                        </asp:TemplateField>
                   </Columns>
          </asp:Gridview>
      </td>
   </tr>
 </table>
</center>

</asp:Content>
