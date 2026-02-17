<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="Manage_Gender.aspx.cs" Inherits="Project75_JobPortal_220723.Admin.Manage_Gender" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<center>
<table  style="background-color:lightskyblue;color:black;font-size:large;" width="500px">
            <tr>
                <td>Gender:</td>
                <td>
                    <asp:TextBox ID="txtgender" runat="server" Width="300px" RepeatColumns="3"></asp:TextBox>
                </td>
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
            <asp:Gridview ID="Gvgender" runat="server" AutoGenerateColumns="False" CellPadding="1"  BackColor="White" 
                BorderColor="#336666" BorderStyle="Double" BorderWidth="3px">
                
                    <Columns>
                        <asp:TemplateField HeaderText="Gender Id">
                            <ItemTemplate>
                                <%#Eval("gender_id")%>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Gender Name">
                            <ItemTemplate>
                                <%#Eval("gender_name")%>
                            </ItemTemplate>
                        </asp:TemplateField>
                   </Columns>
          </asp:Gridview>
      </td>
   </tr>
 </table>
</center>

</asp:Content>
