<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="TaskList.aspx.cs" Inherits="SAWManager.TaskList" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>    
        <br />
        List Current Alerts<br />
        <br />    
    </div>
    <table width="100%">
        <tr>
            <td style="width:20%;">           
                <asp:LinkButton ID="LinkButton1" runat="server" 
                    PostBackUrl="~/TaskManager.aspx">ListAll</asp:LinkButton>
            </td>
            <td style="width:60%;">           
                <asp:GridView ID="gvAlerts" runat="server" AutoGenerateColumns="False" 
                    DataKeyNames="AlertID" style="margin-right: 115px" Width="436px">
                    <Columns>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <table>
                                    <tr>
                                        <td rowspan="2">
                                            <img src="images\alarm.jpg"  alt="" />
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
                                        <td></td>
                                        <td>
                                            <asp:Label ID="Label5" runat="server" Text="Occurs:"></asp:Label>
                                            <asp:Label ID="Label6" runat="server" Text='<%# Eval("OccursOn") %>'></asp:Label>
                                        </td>
                                        <td>
                                            
                                        </td>
                                    </tr>
                                </table>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </td>
            <td style="width:20%;">           
            </td>
        </tr>
    </table>
    </form>
</body>
</html>
