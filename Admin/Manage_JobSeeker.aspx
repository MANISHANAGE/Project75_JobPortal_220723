<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="Manage_JobSeeker.aspx.cs" Inherits="Project75_JobPortal_220723.Admin.Manage_JobSeeker" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <center>
<table style="font-size:large">
     <tr>
        <td>
            <asp:Gridview ID="GvJobSeeker" runat="server" AutoGenerateColumns="False" OnRowCommand="GvJobSeeker_RowCommand" CellPadding="4" ForeColor="#333333" GridLines="Both">

                    <AlternatingRowStyle BackColor="LightPink" />
                    <Columns>
                        <asp:TemplateField HeaderText="Jobseeker Id">
                            <ItemTemplate>
                                <%#Eval("js_Id")%>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Jobseeker Name">
                            <ItemTemplate>
                                <%#Eval("js_Name")%>
                            </ItemTemplate>
                        </asp:TemplateField>
                        
                        <asp:TemplateField HeaderText=" Gender">
                            <ItemTemplate>
                                <%#Eval("gender_name")%>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="DOB">
                            <ItemTemplate>
                                <%#Eval("js_DOB")%>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText=" Profile">
                            <ItemTemplate>
                                <%#Eval("jpr_name")%>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Profile skills">
                            <ItemTemplate>
                                <%#Eval("js_skills")%>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Jobseeker Qualification">
                            <ItemTemplate>
                                <%#Eval("qualification_name")%>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Address">
                            <ItemTemplate>
                                <%#Eval("city_name")%>, <%#Eval("state_name")%>, <%#Eval("country_name")%>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText=" Image">
                            <ItemTemplate>
                                <asp:Image ID="imgjs" runat="server" Width="100px" Height="100px" ImageUrl='<%#Eval("js_Image","~/JobSeeker/JobSeekerIMAGES/{0}") %>' />
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText=" Resume">
                            <ItemTemplate>
                                <asp:LinkButton ID="btnresume" runat="server" Text='<%#Eval("js_Resume")%>' CommandName="R" CommandArgument='<%#Eval("js_Resume")%>'></asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText=" Email_id">
                            <ItemTemplate>
                                <%#Eval("js_Email_id")%>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Inserted Date">
                            <ItemTemplate>
                                <%#Eval("Inserted_Date")%>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <%--<asp:TemplateField HeaderText="JobSeeker status">
                            <ItemTemplate>
                                
                            </ItemTemplate>
                        </asp:TemplateField>--%>
                         
                        <asp:TemplateField>
                            <ItemTemplate>
                     <asp:Button ID="btnblock" runat="server" Text='<%#Eval("Status").ToString()=="0"?"Active":"InActive"%>'  Font-Size="Large" ForeColor="White" BackColor="Purple" 
                         BorderColor="Lavender" CommandName ="A" CommandArgument='<%#Eval("js_Id")%>'></asp:Button>
                            </ItemTemplate>
                     </asp:TemplateField>
                        
                        
                     <%--<asp:TemplateField>
                            <ItemTemplate>
                     <asp:Button ID="btnedit" runat="server" Text="Edit" Font-Size="Large" ForeColor="white" 
                         BackColor="Brown" BorderColor="Lavender" CommandName="B" CommandArgument='<%#Eval("id")%>'></asp:Button>
                            </ItemTemplate>
                     </asp:TemplateField>--%>
           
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
                    <SortedDescendingHeaderStyle BackColor="#15524A" />
            </td>
        </tr>

</table>
</center>

</asp:Content>
