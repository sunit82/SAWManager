<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="TaskControl.aspx.cs" Inherits="SAWManager.TaskControl" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <table width="100%">
            <tr>
                <td style="width:20%;">           
    <asp:LinkButton ID="LinkButton2" runat="server" PostBackUrl="~/EditAlert.aspx">Add Alerts</asp:LinkButton>
                    <br />
                    <br />
                    <asp:LinkButton ID="LinkButton3" runat="server" PostBackUrl="~/TaskPage.aspx">Alert List</asp:LinkButton>
                    <br />
                    <br />
                    <asp:LinkButton ID="LinkButton4" runat="server" PostBackUrl="~/Portfolio.aspx">SAWManager</asp:LinkButton>
                    <br />
                    <br />
                    <asp:LinkButton ID="LinkButton5" runat="server" PostBackUrl="~/WatchList.aspx">SAWWatchlist</asp:LinkButton>
                </td>
                <td style="width:60%;">   
                           
                    <asp:Label ID="Label1" runat="server"></asp:Label>
                    <br />
                           
                    <asp:GridView ID="gvAlerts" DataKeyNames="AlertID" runat="server" AutoGenerateColumns="False">
                        <Columns>
                            <asp:BoundField HeaderText="Name" DataField="Name" ItemStyle-Width="50%" >
<ItemStyle Width="50%"></ItemStyle>
                            </asp:BoundField>
                            <asp:BoundField HeaderText="Status" DataField="Status" ItemStyle-Width="10%" >
<ItemStyle Width="10%"></ItemStyle>
                            </asp:BoundField>
                            <asp:TemplateField HeaderText="Edit">
                                <HeaderTemplate>
                                    <asp:Button ID="btnEdit" runat="server" Text="Edit" onclick="btnEdit_Click" />
                                </HeaderTemplate>
                                <ItemStyle HorizontalAlign="Center"  Width="5%"/> 
                                <ItemTemplate>
                                    <asp:RadioButton ID="rdbEdit" GroupName="edit" runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Delete">  
                                 <HeaderTemplate>
                                    <asp:Button ID="btnDelete" runat="server" Text="Delete" 
                                         onclick="btnDelete_Click" />
                                </HeaderTemplate>    
                                <ItemStyle HorizontalAlign="Center" Width="5%" />                      
                                <ItemTemplate >
                                    <asp:CheckBox ID="chkDelete" runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                           
                </td>
                <td style="width:20%;">           
                </td>
            </tr>
        </table>
    </div>
    <br />
    </form>
</body>
</html>
