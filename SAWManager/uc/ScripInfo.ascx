<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ScripInfo.ascx.cs" Inherits="SAWManager.uc.ScripInfo" %>
<table width="276x"  style="background-color: #FCDF67;" cellspacing="0" cellpadding="0" border="0">
    <tr>
        <td>            
            <h2 class="widgettitle">Scrip Info</h2>            
        </td>
    </tr>
    <tr>
        <td>
            <asp:Panel ID="Panel1" runat="server" Visible="False">
                <table width="276x" style="background-color: #FCDF67;" cellspacing="0" cellpadding="0"
                    border="0">
                    <tr>
                        <td colspan="2">
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            <asp:Literal ID="ltScripInfo" runat="server"></asp:Literal>
                        </td>
                    </tr>
                    <tr>
                        <td align="right">
                            <asp:Label ID="lblPriceBuyAlert" runat="server" Text="Price:"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtPriceBuyAlert" runat="server"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="valReqPriceBuyAlert" ControlToValidate="txtPriceBuyAlert"
                                runat="server" ErrorMessage="*" ValidationGroup="valAdd" Display="Dynamic"></asp:RequiredFieldValidator>
                            <asp:RangeValidator ID="valRagPriceBuyAlert" runat="server" ControlToValidate="txtPriceBuyAlert"
                                ErrorMessage="*" Type="Double" ValidationGroup="valAdd" Display="Dynamic"></asp:RangeValidator>
                        </td>
                    </tr>
                    <tr>
                        <td align="right">
                            <asp:Label ID="lblQtySellAlert" runat="server" Text="Qty:"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtQtySellAlert" runat="server"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="valReqQtySellAlert" runat="server" ErrorMessage="*"
                                ControlToValidate="txtQtySellAlert" Display="Dynamic" ValidationGroup="valAdd"></asp:RequiredFieldValidator>
                            <asp:RangeValidator ID="valRagQtySellAlert" runat="server" ErrorMessage="*" ControlToValidate="txtQtySellAlert"
                                Display="Dynamic" Type="Double" ValidationGroup="valAdd"></asp:RangeValidator>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2" align="center">
                            <asp:Button ID="btnAdd" runat="server" OnClick="btnAdd_Click" Text="Add to Portfolio"
                                Width="103px" ValidationGroup="valAdd" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </td>
    </tr>
    <tr>
        <td class="widgeFooter">
            <asp:Label ID="lblMessage" runat="server" Text="Enter Scrip above to get info"></asp:Label>
        </td>
    </tr>
</table>
