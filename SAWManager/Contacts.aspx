<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true"
    CodeBehind="Contacts.aspx.cs" Inherits="SAWManager.Contacts" %>

<%@ Register Src="uc/PageContacts.ascx" TagName="PageContacts" TagPrefix="uc1" %>

<%@ Register src="uc/Calendar.ascx" tagname="Calendar" tagprefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <table width="98%">
        <tr>
            <td>
                <asp:Label ID="lblMessage" runat="server"></asp:Label>
            </td>
        </tr>
        <tr>
            <td>
                &nbsp;
            </td>
        </tr>
        <tr>
            <td>
                <div id="PContacts" style="float: right;">
                    <uc1:PageContacts ID="PageContacts1" runat="server" />
                </div>
                <asp:LinkButton CssClass="PageSubMenuLink" ID="LinkButton1" PostBackUrl="~/EditContacts.aspx" runat="server">Add Contacts</asp:LinkButton>
            </td>
        </tr>
        <tr>
            <td align="center">
                &nbsp;
            </td>
        </tr>
        <tr>
            <td>
                <asp:GridView ID="gvContacts" DataKeyNames="ContactID" runat="server" AutoGenerateColumns="False"
                    Width="100%">
                    <Columns>
                        <asp:BoundField HeaderText="Name" DataField="Name"></asp:BoundField>
                        <asp:BoundField HeaderText="Email" DataField="Email"></asp:BoundField>
                        <asp:TemplateField HeaderText="Edit">
                            <HeaderTemplate>
                                <asp:ImageButton ID="btnEdit" runat="server" ToolTip="EDIT" ImageUrl="~/images/Edit.JPG"
                                    OnClick="btnEdit_Click" />
                            </HeaderTemplate>
                            <ItemStyle HorizontalAlign="Center" Width="8%" />
                            <ItemTemplate>
                                <input type="radio" value='<%# Eval("ContactID") %>' id="rdbEdit" name="editContact" />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Delete">
                            <HeaderTemplate>
                                <asp:ImageButton ID="btnDelete" ToolTip="DELETE" ImageUrl="~/images/Delete-icon.JPG"
                                    runat="server" OnClick="btnDelete_Click" />
                            </HeaderTemplate>
                            <ItemStyle HorizontalAlign="Center" Width="8%" />
                            <ItemTemplate>
                                <asp:CheckBox ID="chkDelete" runat="server" />
                            </ItemTemplate>
                        </asp:TemplateField>
                        
                    </Columns>
                    <EmptyDataTemplate>
                        <br />
                        Currently you do not  have any contacts.<br /><br />
                        To add new contacts, click on "Add Contacts" link above.<br /><br />
                    </EmptyDataTemplate>
                </asp:GridView>
            </td>
        </tr>
    </table>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="server" >
    <uc1:Calendar CalendarType="Contacts" ID="Calendar1" runat="server" />
</asp:Content>
