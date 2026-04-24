<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="Search.ascx.cs" Inherits="SAWManager.uc.Search" %>

<asp:Panel ID="Panel1" CssClass="searchPanel" DefaultButton="btnSearch" runat="server">
    <table>
        <tr>
            <td>
                <asp:TextBox  ID="txtSearch" CssClass="searchText" runat="server" Width="159px"></asp:TextBox>
            
            </td>
            <td>
                <asp:Button ID="btnSearch" ValidationGroup="ucSearch" CssClass="searchButton" runat="server" 
                    onclick="btnSearch_Click" />
                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ValidationGroup="ucSearch"
                    ControlToValidate="txtSearch"></asp:RequiredFieldValidator>
            </td>
        </tr>
    </table>
    
</asp:Panel>
