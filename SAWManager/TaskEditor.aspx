<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true"
    CodeBehind="TaskEditor.aspx.cs" Inherits="SAWManager.TaskEditor" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="act" %>
 
<%@ Register src="uc/Calendar.ascx" tagname="Calendar" tagprefix="uc1" %>


<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <script src="http://waingankars.sawinfotech.com/js/sawScripts.js"
    type="text/javascript" ></script>
    <script type="text/javascript" >
        function fnValidateNewEvent(src, arg) {
            var txtName = document.getElementById('ctl00_ContentPlaceHolder1_txtOccurs').value;
            if (isDate(txtName))
                arg.IsValid = true;
            else
                arg.IsValid = false;

        }
    </script>
    <table width="100%" border=0>
        <tr>
            <td ><asp:Label ID="lblMessage" runat="server"></asp:Label>
             </td>
        </tr>
        <tr>
            <td >&nbsp;
             </td>
        </tr>
        <tr>
            <td >                
                <asp:LinkButton CssClass="PageSubMenuLink" ID="LinkButton3" runat="server" PostBackUrl="~/TaskPage.aspx">Current Tasks</asp:LinkButton>
                <asp:LinkButton CssClass="PageSubMenuLink" ID="LinkButton2" runat="server" PostBackUrl="~/TaskManager.aspx">Manage Tasks</asp:LinkButton>                
            </td>
        </tr>
        <tr>
            <td>
                <asp:Label ID="Label6" runat="server" Text=""></asp:Label>
            </td>
        </tr>
        <tr>             
            <td >
                
                <br />
                <table width="100%">
                    <tr>
                        <td style="width: 30%;" align="right">
                            <asp:Label ID="Label1" runat="server" Text="Name:"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtName" runat="server" MaxLength="50" Width="185px"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" 
                                ControlToValidate="txtName" ErrorMessage="*" ValidationGroup="newTask"></asp:RequiredFieldValidator>
                        </td>
                    </tr>
                    <tr>
                        <td align="right">
                            <asp:Label ID="Label2" runat="server" Text="Occurs On:"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtOccurs" runat="server" MaxLength="10"></asp:TextBox>
                            <act:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1" runat="server" 
                                TargetControlID="txtOccurs" WatermarkText="MM/DD/YYYY" WatermarkCssClass="WaterMark">
                            </act:TextBoxWatermarkExtender>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" 
                                ControlToValidate="txtOccurs" ErrorMessage="*" ValidationGroup="newTask" 
                                Display="Dynamic"></asp:RequiredFieldValidator>
                            <asp:CustomValidator ID="CustomValidator1" runat="server" 
                            ControlToValidate="txtOccurs" ClientValidationFunction="fnValidateNewEvent"
                            ErrorMessage="*" ValidationGroup="newTask" Display="Dynamic"></asp:CustomValidator>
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
                            <input id="hdnTaskID" type="hidden" value="0" runat="server" />
                        </td>
                        <td>
                            <asp:Button ID="btnSave" runat="server" OnClick="btnSave_Click" Text="Save" 
                                Width="52px" ValidationGroup="newTask" />
                        </td>
                    </tr>
                </table>
            </td>             
        </tr>
    </table>   
</asp:Content>

<asp:Content ID="Content2" runat="server" ContentPlaceHolderID="ContentPlaceHolder2">

    <uc1:Calendar ID="Calendar1" runat="server" />

</asp:Content>
