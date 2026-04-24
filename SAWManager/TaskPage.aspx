<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true"
    CodeBehind="TaskPage.aspx.cs" Inherits="SAWManager.TaskPage" %>

<%@ Register src="uc/Calendar.ascx" tagname="Calendar" tagprefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
     
    <table width="95%">
        <tr>
            <td>
                <asp:LinkButton CssClass="PageSubMenuLink" ID="LinkButton1" runat="server" PostBackUrl="~/TaskManager.aspx">Manage Tasks</asp:LinkButton>            
                <asp:LinkButton CssClass="PageSubMenuLink" ID="LinkButton2" runat="server" PostBackUrl="~/TaskEditor.aspx">Add Tasks</asp:LinkButton>                
                
            </td>
        </tr>
        <tr>             
            <td >
                <br />
                <asp:GridView ID="gvTasks" runat="server" AutoGenerateColumns="False" DataKeyNames="TaskID"
                     Width="100%">
                    <Columns>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <table>
                                    <tr>
                                        <td rowspan="2">
                                            <img src="images\alarm.jpg" alt="" />
                                        </td>
                                        <td>
                                            <asp:Label ID="Label1" runat="server" Text="Name:"></asp:Label>
                                            <asp:Label ID="Label2" runat="server" Text='<%#Eval("Name")  %>'></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="Label3" runat="server" Text="Description:"></asp:Label>
                                            <asp:Label ID="Label4" runat="server" Text='<%#Eval("Description") %>'></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                        </td>
                                        <td>
                                            <asp:Label ID="Label5" runat="server" Text="Occurs:"></asp:Label>
                                            <asp:Label ID="Label6" runat="server" Text='<%# Eval("OcTx") %>'></asp:Label>
                                        </td>
                                        <td>
                                        </td>
                                    </tr>
                                </table>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                    <EmptyDataTemplate>
                        <br />
                        Currently you do not  have any Tasks.<br /><br />
                        To add new tasks, click on "Add Tasks" link above.<br /><br />
                    </EmptyDataTemplate>
                </asp:GridView>
            </td>            
        </tr>
    </table>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID=ContentPlaceHolder2 runat="server">

    <uc1:Calendar ID="Calendar1" runat="server" />

</asp:Content>