<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="Manage_Country.aspx.cs" Inherits="Project75_JobPortal_220723.Admin.Manage_Country" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<center>
    <table  style="background-color:lightskyblue;color:black;font-size:large;" width="500px">
            <tr>
                <td>Country:</td>
                <td><asp:TextBox ID="txtcountry" runat="server" width="200px"></asp:TextBox></td>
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
            <asp:Gridview ID="Gvcountry" runat="server" AutoGenerateColumns="False" CellPadding="1" BackColor="White" BorderColor="#336666" BorderStyle="Double" BorderWidth="3px">
                
                    <Columns>
                        <asp:TemplateField HeaderText="Country_Id">
                            <ItemTemplate>
                                <%#Eval("country_id")%>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Country_Name">
                            <ItemTemplate>
                                <%#Eval("country_name")%>
                            </ItemTemplate>
                        </asp:TemplateField>
                   </Columns>
          </asp:Gridview>
      </td>
   </tr>
 </table>
</center>

</asp:Content>
