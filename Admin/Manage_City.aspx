<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="Manage_City.aspx.cs" Inherits="Project75_JobPortal_220723.Admin.Manage_City" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<center>
    <table  style="background-color:lightskyblue;color:black;font-size:large;" width="500px">
            <tr>
                <td>Country Name:</td>
                <td><asp:DropDownList ID="ddlcountry" runat="server"  OnSelectedIndexChanged="ddlcountry_SelectedIndexChanged" AutoPostBack="true" width="200px"></asp:DropDownList></td>
            </tr>

            <tr>
                <td>State Name:</td>
                <td><asp:DropDownList ID="ddlstate" runat="server" Width="200px"></asp:DropDownList></td>
            </tr>

            <tr>
                <td>City Name:</td>
                <td><asp:TextBox ID="txtcity" runat="server" width="200px"></asp:TextBox></td>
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
            <asp:Gridview ID="Gvcity" runat="server" AutoGenerateColumns="False" CellPadding="1" BackColor="White" BorderColor="#336666" BorderStyle="Double" BorderWidth="3px">
                
                    <Columns>

                        <asp:TemplateField HeaderText="City Id">
                            <ItemTemplate>
                                <%#Eval("city_id")%>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Country Name">
                            <ItemTemplate>
                                <%#Eval("country_name")%>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="State Name">
                            <ItemTemplate>
                                <%#Eval("state_name")%>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="City Name">
                            <ItemTemplate>
                                <%#Eval("city_name")%>
                            </ItemTemplate>
                        </asp:TemplateField>
                   </Columns>
          </asp:Gridview>
      </td>
   </tr>
 </table>
</center>

</asp:Content>
