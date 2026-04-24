<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true"
    CodeBehind="WatchList.aspx.cs" Inherits="SAWManager.WatchList" %>

<%@ Register Src="uc/DateNSummary.ascx" TagName="DateNSummary" TagPrefix="uc1" %>
<%@ Register Src="uc/ScripInfo.ascx" TagName="ScripInfo" TagPrefix="uc2" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <table width="100%" border=0>
        <tr>            
            <td  colspan="2">
                <asp:Label ID="lblMessage" runat="server" Text=""></asp:Label>
            </td>         
        </tr>
        <tr>             
            <td colspan="2">&nbsp;</td>         
        </tr>
        <tr>
            <td>
                <asp:LinkButton CssClass="PageSubMenuLink" ID="LinkButton4" runat="server" PostBackUrl="~/Portfolio.aspx">Portfolio</asp:LinkButton>
            </td>    
            <td>&nbsp;</td>         
        </tr>
        <tr>
            <td colspan="2"  valign="top">                
                <br />
                <asp:GridView ID="gvWatchlist" runat="server" AutoGenerateColumns="False" 
                     BorderWidth="1px" CellPadding="2" DataKeyNames="Code"
                    GridLines="None" OnRowDataBound="gvWatchlist_RowDataBound" 
                     Width="95%">
                    <RowStyle BackColor="LightGoldenrodYellow" ForeColor="Black" BorderColor="Tan" />
                    <Columns>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <table cellpadding="4" cellspacing="0" width="100%" border=0>
                                    <tr>
                                        <td colspan="2" align="center" style="font-weight:bold; border-bottom:solid 1px #DEDEDE;">
                                            <asp:Label ID="lblScrip" runat="server" Text='<%# Eval("Code") %>'></asp:Label>
                                            [<asp:Label ID="Label3" runat="server" Text='<%# Eval("MktPrice") %>'></asp:Label>]
                                        </td>
                                        <td  style="border-bottom:solid 1px #DEDEDE; width:20%;">
                                            <asp:Label ID="Label4" Font-Size="10px" ForeColor="Gray" runat="server" Text="(offset)"></asp:Label>
                                        </td>
                                        <td style="border-bottom:solid 1px #DEDEDE;">
                                            <asp:Label ID="Label5" Font-Size="10px" ForeColor="Gray" runat="server" Text="(Alert action)"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr >
                                        <td style="width:20%; text-align:right; border-bottom:solid 1px #DEDEDE;">
                                            <asp:Label ID="Label1" runat="server" Text="Buy Alert:"></asp:Label> 
                                        </td>
                                        <td align="left" style="border-bottom:solid 1px #DEDEDE;">
                                            <asp:Label ID="lblBA" runat="server" Text='<%# Eval("BuyAlert") %>'></asp:Label>
                                        </td>
                                        <td style="border-bottom:solid 1px #DEDEDE;">
                                            <asp:Label ID="lblBOS" runat="server" Text='<%# Eval("BuyOffset") %>'></asp:Label>
                                        </td>
                                        <td style="width:30%; border-bottom:solid 1px #DEDEDE;">
                                            <asp:Label ID="lblBMsg" runat="server" Text=""></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="text-align:right;">
                                            <asp:Label ID="Label2" runat="server" Text=" Sell Alert:"></asp:Label> 
                                        </td>
                                        <td align="left" >
                                            <asp:Label ID="lblSA" runat="server" Text='<%# Eval("SellAlert") %>'></asp:Label>
                                        </td>
                                        <td >
                                            <asp:Label ID="lblSOS" runat="server" Text='<%# Eval("SellOffset") %>'></asp:Label>
                                        </td>
                                        <td>
                                            <asp:Label ID="lblSMsg" runat="server" Text=""></asp:Label>
                                        </td>
                                    </tr>
                                </table>
                            </ItemTemplate>
                        </asp:TemplateField>                                                      
                        <asp:TemplateField HeaderText="" >
                            <HeaderTemplate>
                                <asp:Button ID="btnDelete" runat="server" OnClick="btnDelete_Click" Text="Delete" />
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:CheckBox ID="chkDelete" runat="server" />
                            </ItemTemplate>
                            <ItemStyle Width="5%" HorizontalAlign="Center" />
                            <HeaderStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                    </Columns>
                    <EmptyDataRowStyle BorderColor="Gray" />
                    <EmptyDataTemplate >
                        <br />
                        Currently you do not have any scrips in your watchlist.<br /><br />
                        To add new scrips, enter scrip name in search box to get Scrip Info.<br /><br />
                    </EmptyDataTemplate>
                    <FooterStyle BackColor="Tan" />
                    <PagerStyle BackColor="PaleGoldenrod" ForeColor="DarkSlateBlue" 
                        HorizontalAlign="Center" />
                    <SelectedRowStyle BackColor="DarkSlateBlue" ForeColor="GhostWhite" />
                    <HeaderStyle BackColor="Tan" Font-Bold="True" HorizontalAlign="Left" />
                    <AlternatingRowStyle BackColor="PaleGoldenrod" />
                </asp:GridView>
                <br />
                </td>                
        </tr>
    </table>
</asp:Content>
<asp:Content ID="Content2" runat="server" ContentPlaceHolderID="ContentPlaceHolder2">

    <uc2:ScripInfo ID="ScripInfo1" runat="server" ScripInfoType="WatchList" />

</asp:Content>
