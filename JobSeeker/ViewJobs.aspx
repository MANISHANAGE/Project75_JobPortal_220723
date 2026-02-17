<%@ Page Title="" Language="C#" MasterPageFile="~/JobSeeker/JobSeeker.Master" AutoEventWireup="true" CodeBehind="ViewJobs.aspx.cs" Inherits="Project75_JobPortal_220723.JobSeeker.ViewJobs" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<center>
<table style="font-size:large">

    <tr>
          <td> Job Location:
              <asp:DropDownList ID="ddljoblocation" runat="server" width="200px"></asp:DropDownList> 
              <asp:Button ID="btnsearch" runat="server" Text=Search onclick="btnsearch_Click" Font-Size="Large"
                          ForeColor="White" BackColor="Purple" BorderColor="Lavender" > </asp:Button>
          </td>
    </tr>

     <tr>
        <td>
            <asp:Gridview ID="GvJobs" runat="server" AutoGenerateColumns="False" CellPadding="4" GridLines="Horizontal" 
                BackColor="White" BorderColor="#336666" BorderStyle="Double" BorderWidth="3px">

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

                         <%--<asp:TemplateField HeaderText="JobSeeker status">
                            <ItemTemplate>
                               
                            </ItemTemplate>
                        </asp:TemplateField>--%>
                         
                   <%--     <asp:TemplateField>
                            <ItemTemplate>
                     <asp:Button ID="btnstatus" runat="server" Text='<%#Eval("Status").ToString()=="0"?"Active":"InActive"%>'   Font-Size="Large" ForeColor="White" BackColor="Purple" 
                         BorderColor="Lavender" CommandName ="A" CommandArgument='<%#Eval("jr_Id")%>'></asp:Button>
                            </ItemTemplate>
                     </asp:TemplateField>--%>
                        
                     <%--<asp:TemplateField>
                            <ItemTemplate>
                     <asp:Button ID="btnedit" runat="server" Text="Edit" Font-Size="Large" ForeColor="white" 
                         BackColor="Brown" BorderColor="Lavender" CommandName="B" CommandArgument='<%#Eval("id")%>'></asp:Button>
                            </ItemTemplate>
                     </asp:TemplateField>--%>
           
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
