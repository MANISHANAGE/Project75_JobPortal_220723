<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="ManageJobPost.aspx.cs" Inherits="Project75_JobPortal_220723.Admin.ManageJobPost" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<center>
<table style="font-size:large">
     <tr>
        <td>
            <asp:Gridview ID="GvJobs" runat="server" OnRowCommand="GvJobs_RowCommand" AutoGenerateColumns="False" CellPadding="4" GridLines="Horizontal" BackColor="White" BorderColor="#336666" BorderStyle="Double" BorderWidth="3px">
                <AlternatingRowStyle BackColor="#ccccff" ForeColor="Black" />
                    <Columns>

                        <asp:TemplateField HeaderText="Job_id">
                            <ItemTemplate>
                                <%#Eval("jp_id")%>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="JobRecruiter_Name">
                            <ItemTemplate>
                                <%#Eval("jr_name")%>
                            </ItemTemplate>
                        </asp:TemplateField>
                        
                        <asp:TemplateField HeaderText="Job Profile">
                            <ItemTemplate>
                                <%#Eval("jpr_name")%>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Job Location">
                            <ItemTemplate>
                                <%#Eval("jl_name")%>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Required Exp">
                            <ItemTemplate>
                                <%#Eval("MinExp")%> year - <%#Eval("MaxExp")%>year
                            </ItemTemplate>
                        </asp:TemplateField>

                         <asp:TemplateField HeaderText="Offered Salary">
                            <ItemTemplate>
                                Rs. <%#Eval("MinSalary")%> - Rs. <%#Eval("MaxSalary")%>
                            </ItemTemplate>
                        </asp:TemplateField>
 
                        <asp:TemplateField HeaderText="No. of Vacancy">
                            <ItemTemplate>
                                <%#Eval("Noofvacancy")%>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Comments">
                            <ItemTemplate>
                                <%#Eval("Comments")%>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="JobPost Date">
                            <ItemTemplate>
                                <%#Eval("Inserted_Date")%>
                            </ItemTemplate>
                        </asp:TemplateField>

     <asp:TemplateField>
                     <ItemTemplate>
                      <asp:Button ID="btnstatus" runat="server" Text='<%#Eval("Status").ToString()=="0"?"Active":"InActive"%>' Font-Size="Large" ForeColor="White" BackColor="Purple" 
                      BorderColor="Lavender" CommandName ="A" CommandArgument='<%#Eval("jp_Id")%>'></asp:Button>
                      </ItemTemplate>
                     </asp:TemplateField>
           
                    </Columns>

                    <FooterStyle BackColor="White" ForeColor="#333333" />
                    <HeaderStyle BackColor="#336666" Font-Bold="True" ForeColor="White" />
                    <PagerStyle BackColor="#336666" ForeColor="White" HorizontalAlign="Center" />
                    <RowStyle BackColor="White" ForeColor="#333333" />
                    <%--<RowStyle BackColor="LavenderBlush" />--%>
                    <SelectedRowStyle BackColor="#339966" Font-Bold="True" ForeColor="White" />
                    <SortedAscendingCellStyle BackColor="#F7F7F7" />
                    <SortedAscendingHeaderStyle BackColor="#487575" />
                    <SortedDescendingCellStyle BackColor="#E5E5E5" />
                    <SortedDescendingHeaderStyle BackColor="#275353" />
      </asp:Gridview>

        </td>
    </tr>

</table>

</asp:Content>
