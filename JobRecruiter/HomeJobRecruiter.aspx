<%@ Page Title="" Language="C#" MasterPageFile="~/JobRecruiter/JobRecruiter.Master" AutoEventWireup="true" CodeBehind="HomeJobRecruiter.aspx.cs" Inherits="Project75_JobPortal_220723.JobRecruiter.HomeJobRecruiter" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <center>
<table style="font-size:large">
     <tr>
        <td> Company Name: </td>
        <td><asp:Label ID="lblcompanyname" runat="server"></asp:Label> </td>
    </tr>

    <tr>
        <td> Company URL: </td>
        <td><asp:Label ID="lblcompanyurl" runat="server" ></asp:Label> </td>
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
    
    <%--<asp:Gridview ID="GvJobRecruiter" runat="server" AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333" GridLines="Both">

                    <AlternatingRowStyle BackColor="LightPink" />
                    <Columns>
                        <asp:TemplateField HeaderText="JobRecruiter_id">
                            <ItemTemplate>
                                <%#Eval("jr_Id")%>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="JobRecruiter_Name">
                            <ItemTemplate>
                                <%#Eval("jr_Name")%>
                            </ItemTemplate>
                        </asp:TemplateField>
                        
                        <asp:TemplateField HeaderText="JobRecruiter_URL">
                            <ItemTemplate>
                                <%#Eval("jr_URL")%>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="JobRecruiter_Email_id">
                            <ItemTemplate>
                                <%#Eval("jr_Email_id")%>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="JobRecruiter_Password">
                            <ItemTemplate>
                                <%#Eval("jr_Password")%>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Inserted_Date">
                            <ItemTemplate>
                                <%#Eval("Inserted_Date")%>
                            </ItemTemplate>
                        </asp:TemplateField>
                         
                        <%--<asp:TemplateField>
                            <ItemTemplate>
                     <asp:Button ID="btndelete" runat="server" Text="Delete" Font-Size="Large" ForeColor="White" BackColor="Purple" BorderColor="Lavender" CommandName ="A" CommandArgument='<%#Eval("id")%>'></asp:Button>
                            </ItemTemplate>
                     </asp:TemplateField>
                        <asp:TemplateField>
                            <ItemTemplate>
                     <asp:Button ID="btnedit" runat="server" Text="Edit" Font-Size="Large" ForeColor="white" BackColor="Brown" BorderColor="Lavender" CommandName="B" CommandArgument='<%#Eval("id")%>'></asp:Button>
                            </ItemTemplate>
                     </asp:TemplateField>
           
                    </Columns>
      </asp:Gridview>

                  <EditRowStyle BackColor="#7C6F57" />
                    <FooterStyle BackColor="#1C5E55" Font-Bold="True" ForeColor="White" />
                    <HeaderStyle BackColor="#1C5E55" Font-Bold="True" ForeColor="White" />
                    <PagerStyle BackColor="#666666" ForeColor="White" HorizontalAlign="Center" />
                    <RowStyle BackColor="LavenderBlush" />
                    <SelectedRowStyle BackColor="#C5BBAF" Font-Bold="True" ForeColor="#333333" />
                    <SortedAscendingCellStyle BackColor="#F8FAFA" />
                    <SortedAscendingHeaderStyle BackColor="#246B61" />
                    <SortedDescendingCellStyle BackColor="#D4DFE1" />
                    <SortedDescendingHeaderStyle BackColor="#15524A" />--%>
                  
         

</table>
</center>

</asp:Content>
