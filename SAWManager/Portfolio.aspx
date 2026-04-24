<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true"
    CodeBehind="Portfolio.aspx.cs" Inherits="SAWManager.Portfolio" %>

<%@ Register src="uc/ScripInfo.ascx" tagname="ScripInfo" tagprefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <input id="Hidden1" runat="server" type="hidden" />   
    <table width="100%">
        <tr>
            <td>
                <asp:Label ID="lblMessage" runat="server" Text=""></asp:Label>
            </td>
        </tr>    
        <tr>
            <td>
                &nbsp;
            </td>
        </tr>    
        <tr>
            <td>
                <asp:LinkButton CssClass="PageSubMenuLink" ID="LinkButton5" runat="server" PostBackUrl="~/WatchList.aspx">Watchlist</asp:LinkButton>
            </td>
        </tr>    
        <tr>
            <td width="60%" valign="top">
                <br />
                <asp:GridView ID="gvPortfolio" runat="server" AutoGenerateColumns="False" 
                     BorderWidth="1px" CellPadding="2"
                    GridLines="None" OnRowDataBound="portfolio_RowDataBound" 
                    Width="95%">
                    <RowStyle BackColor="LightGoldenrodYellow" ForeColor="Black" BorderColor="Tan"/>
                    <Columns>
                        <asp:BoundField DataField="Code" HeaderText="Scrip" />
                        <asp:BoundField DataField="Qty" HeaderText="Qty" />
                        <asp:BoundField DataField="Price" DataFormatString="{0:f}" HeaderText="Buy Price"
                            HtmlEncode="False" HtmlEncodeFormatString="False" />
                        <asp:BoundField DataField="MktPrice" DataFormatString="{0:f}" HeaderText="Mkt Price"
                            HtmlEncode="False" HtmlEncodeFormatString="False" />
                        <asp:BoundField DataField="Gain" DataFormatString="{0:f}" HeaderText="Gain" HtmlEncode="False"
                            HtmlEncodeFormatString="False" />
                        <asp:TemplateField HeaderText="">
                            <HeaderTemplate>
                                <asp:Button ID="Button3" runat="server" OnClick="Button3_Click" Text="Delete" />
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:CheckBox ID="chkDelete" runat="server" />
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                            <HeaderStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                    </Columns>
                    <EmptyDataRowStyle BorderColor="Gray" />
                    <EmptyDataTemplate >
                        <br />
                        Currently you do not have any scrips in your portfolio.<br /><br />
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
                <asp:Label ID="Label8" runat="server"></asp:Label>
                <br />
            </td>
        </tr>
    </table>
</asp:Content>

<asp:Content ID="Content2" runat="server" ContentPlaceHolderID="ContentPlaceHolder2">

    <uc1:ScripInfo ID="ScripInfo1" runat="server" ScripInfoType="PortFolio" />

</asp:Content>