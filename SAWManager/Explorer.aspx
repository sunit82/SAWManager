<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="Explorer.aspx.cs" Inherits="SAWManager.Explorer" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    
    <asp:GridView ID="gvContacts" runat="server" AutoGenerateColumns="False" 
        Width="97%" BackColor="White" BorderColor="#DEDFDE" BorderStyle="None" 
        BorderWidth="1px" CellPadding="4" ForeColor="Black" GridLines="Vertical">
        <RowStyle BackColor="#F7F7DE" />
        <Columns>
            <asp:TemplateField HeaderText="Contacts Search Results">
                <HeaderTemplate>                    
                     <table width="100%" cellpadding="0" cellspacing="0">
                        <tr>
                            <td colspan="3">Contacts Search Results</td>
                        </tr>
                        <tr>
                            <td align="left" width="40%">Name</td>
                            <td align="left" width="40%">Email</td>
                            <td align="left" width="20%">Phone</td>
                        </tr>
                    </table>
                </HeaderTemplate>
                <ItemTemplate>
                    <table width="100%" cellpadding="0" cellspacing="0">
                        <tr>
                            <td align="left" width="40%"><%# Eval("Name") %></td>
                            <td align="left" width="40%">
                                <asp:Label ID="Label1" ToolTip='<%# Eval("Email") %>' runat="server" Text='<%# Eval("EmailDot") %>'></asp:Label>
                            </td>
                            <td align="left" width="20%"><%# Eval("Phone") %></td>
                        </tr>
                    </table>
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
        <FooterStyle BackColor="#CCCC99" />
        <PagerStyle BackColor="#F7F7DE" ForeColor="Black" HorizontalAlign="Right" />
        <EmptyDataTemplate>
            <asp:Label ID="Label2" runat="server" 
                Text="No Contacts match the search query."></asp:Label><br><br>
        </EmptyDataTemplate>
        <SelectedRowStyle BackColor="#CE5D5A" Font-Bold="True" ForeColor="White" />
        <HeaderStyle BackColor="#6B696B" Font-Bold="True" ForeColor="White" 
            HorizontalAlign="Left" />
        <AlternatingRowStyle BackColor="White" />
    </asp:GridView>
    <br />
    <asp:GridView ID="gvTasks" runat="server" AutoGenerateColumns="False" 
        Width="97%" BackColor="White" BorderColor="#DEDFDE" BorderStyle="None" 
        BorderWidth="1px" CellPadding="4" ForeColor="Black" GridLines="Vertical">
        <RowStyle BackColor="#F7F7DE" />
        <Columns>
            <asp:TemplateField HeaderText="Tasks Search Results">
                <HeaderTemplate>                    
                     <table width="100%" cellpadding="0" cellspacing="0">
                        <tr>
                            <td colspan="3">Tasks Search Results</td>
                        </tr>
                        <tr>
                            <td align="left" width="40%">Name</td>
                            <td align="left" width="40%">Occurs On</td>
                            <td align="left" width="20%">Repeats</td>
                        </tr>
                    </table>
                </HeaderTemplate>
                <ItemTemplate>
                    <table width="100%">
                        <tr>
                            <td align="left" width="50%">
                                <asp:Label ID="Label1" ToolTip='<%# Eval("Name") %>' runat="server" Text='<%# Eval("NameDot") %>'></asp:Label>
                            </td>
                            <td align="left" width="30%"><%# Eval("OccursOn") %></td>
                            <td align="left" width="20%"><%# Eval("RepeatWhen") %></td>
                        </tr>
                    </table>
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
        <FooterStyle BackColor="#CCCC99" />
        <PagerStyle BackColor="#F7F7DE" ForeColor="Black" HorizontalAlign="Right" />
        <EmptyDataTemplate>
            <asp:Label ID="Label2" runat="server" 
                Text="No Tasks match the search query."></asp:Label><br><br>
        </EmptyDataTemplate>
        <SelectedRowStyle BackColor="#CE5D5A" Font-Bold="True" ForeColor="White" />
        <HeaderStyle BackColor="#6B696B" Font-Bold="True" ForeColor="White" 
            HorizontalAlign="Left" />
        <AlternatingRowStyle BackColor="White" />
    </asp:GridView>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
</asp:Content>
