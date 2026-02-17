<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="Manage_Qualification.aspx.cs" Inherits="Project75_JobPortal_220723.Admin.Manage_Qualification" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<center>
    <table  style="background-color:lightskyblue;color:black;font-size:large;" width="500px">
            <tr>
                <td>Qualification:</td>
                <td><asp:TextBox ID="txtqualification" runat="server" width="200px"></asp:TextBox></td>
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
            <asp:Gridview ID="Gvqualification" runat="server" AutoGenerateColumns="False" CellPadding="1" BackColor="White" BorderColor="#336666" BorderStyle="Double" BorderWidth="3px">
                
                    <Columns>
                        <asp:TemplateField HeaderText="Qualification_Id">
                            <ItemTemplate>
                                <%#Eval("qualification_id")%>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Qualification_Name">
                            <ItemTemplate>
                                <%#Eval("qualification_name")%>
                            </ItemTemplate>
                        </asp:TemplateField>
                   </Columns>
          </asp:Gridview>
      </td>
   </tr>
 </table>
</center>

</asp:Content>
