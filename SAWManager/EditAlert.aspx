<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="EditAlert.aspx.cs" Inherits="SAWManager.EditAlert" %>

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
                <asp:Label ID="Label6" runat="server" Text="Label"></asp:Label>
            </td>
            <td style="width:60%;">         
                <asp:Label ID="lblMessage" runat="server"></asp:Label>
                <br />
                <table width="100%">
                    <tr>
                        <td style="width:30%;" align="right">
                            <asp:Label ID="Label1" runat="server" Text="Name:"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtName" runat="server" MaxLength="50" Width="185px"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td align="right">
                            <asp:Label ID="Label2" runat="server" Text="Occurs:"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtOccurs" runat="server" MaxLength="10"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td align="right">
                            <asp:Label ID="Label3" runat="server" Text="Repeats:"></asp:Label>
                        </td>
                        <td>
                            <asp:DropDownList ID="ddlRepeats" runat="server" Width="130px">
                                <asp:ListItem Value="1">Once</asp:ListItem>
                                <asp:ListItem Value="2">Monthly</asp:ListItem>
                                <asp:ListItem Value="3">Yearly</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr>
                        <td align="right">
                            <asp:Label ID="Label4" runat="server" Text="Description:"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtDesc" runat="server" MaxLength="255" TextMode="MultiLine"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td align="right">
                            <asp:Label ID="Label5" runat="server" Text="Active:"></asp:Label>
                        </td>
                        <td>
                            <asp:CheckBox ID="chkIsActive" runat="server" Checked="True" />
                        </td>
                    </tr>
                    <tr>
                        <td align="right">
                            <input id="hdnAlertID" type="hidden" value="0" runat="server"  />
                        </td>
                        <td>
                            <asp:Button ID="btnSave" runat="server" onclick="btnSave_Click" Text="Save" 
                                Width="52px" />
                        </td>
                    </tr>
                </table>
            </td>
            <td style="width:20%;">           
            </td>
        </tr>
    </table>
        
    </div>  
     <br />
                <asp:LinkButton ID="LinkButton1" runat="server" 
                    PostBackUrl="~/TaskManager.aspx">List Alerts</asp:LinkButton>
    </form>
</body>
</html>
