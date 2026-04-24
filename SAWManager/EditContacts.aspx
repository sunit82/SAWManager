<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="EditContacts.aspx.cs" Inherits="SAWManager.EditContacts" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="act" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<script src="http://waingankars.sawinfotech.com/js/sawScripts.js"
    type="text/javascript" ></script>
<script type="text/javascript" >
    function fnValidateNewEvent(src, arg) {
        var txtName = document.getElementById('ctl00_ContentPlaceHolder1_txtDOB').value;
        if (txtName.length <= 0)
            return true;
        if (isDate(txtName))
            arg.IsValid = true;
        else
            arg.IsValid = false;

    }
</script>
<table width="100%" border=0>
     <tr>
        <td  colspan="2">
            <asp:Label ID="lblMessage" runat="server" Text=""></asp:Label>
        </td>
    </tr>
    <tr>
        <td  colspan="2">
            &nbsp;
        </td>         
    </tr>
    <tr>
        <td>
            <asp:LinkButton CssClass="PageSubMenuLink" ID="LinkButton1" PostBackUrl="~/Contacts.aspx" runat="server">My Contacts</asp:LinkButton>
        </td>
        <td></td>
    </tr>
    <tr>
        <td  colspan="2">
            &nbsp;
        </td>         
    </tr>
    <tr>
        <td align="right">
            <asp:Label ID="Label1" runat="server" Text="Name:"></asp:Label>
        </td>
        <td>
        
            <asp:TextBox ID="txtName" runat="server" Width="250px"></asp:TextBox>
        
            <asp:RequiredFieldValidator ID="valReqName" runat="server" 
                ControlToValidate="txtName" ErrorMessage="*" ValidationGroup="saveContact"></asp:RequiredFieldValidator>
        
        </td>
    </tr>
    <tr>
        <td align="right">
            <asp:Label ID="Label3" runat="server" Text="Phone No:"></asp:Label>
        </td>
        <td>
            <asp:TextBox ID="txtPhone" runat="server" Width="150px"></asp:TextBox>
            <asp:RequiredFieldValidator ID="valReqPhone" runat="server" 
                ControlToValidate="txtPhone" ErrorMessage="*" ValidationGroup="saveContact"></asp:RequiredFieldValidator>
        </td>
    </tr>
    <tr>
        <td align="right">
            <asp:Label ID="Label2" runat="server" Text="Email:"></asp:Label>
        </td>
        <td>
            <asp:TextBox ID="txtEmail" runat="server" Width="250px"></asp:TextBox>
            
        </td>
    </tr>    
    <tr>
        <td align="right">
            <asp:Label ID="Label7" runat="server" Text="DOB:"></asp:Label>
        </td>
        <td>
            <asp:TextBox ID="txtDOB" runat="server" Width="150px"></asp:TextBox>
            <act:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1" runat="server" WatermarkText="MM/DD/YYYY"
                WatermarkCssClass="WaterMark" TargetControlID="txtDOB">
            </act:TextBoxWatermarkExtender>            
            <asp:CustomValidator ID="CustomValidator1" runat="server" 
                ControlToValidate="txtDOB" ClientValidationFunction="fnValidateNewEvent"
                ErrorMessage="*" ValidationGroup="saveContact" Display="Dynamic"></asp:CustomValidator>
        
        </td>
    </tr>
    <tr>
        <td align="right">
            <asp:Label ID="Label5" runat="server" Text="Address:"></asp:Label>
        </td>
        <td>
            <asp:TextBox ID="txtAddress" runat="server" Width="250px"></asp:TextBox>
        </td>
    </tr>
    <tr>
        <td align="right">
            <asp:Label ID="Label4" runat="server" Text="Notes:"></asp:Label>
        </td>
        <td>
            <asp:TextBox ID="txtNotes" runat="server" TextMode="MultiLine" Width="250px"></asp:TextBox>
        </td>
    </tr>
    <tr>
        <td></td>
        <td>
            <asp:Label ID="Label6" runat="server"></asp:Label>
        </td>
    </tr>
    <tr>
        <td></td>
        <td>
            <asp:Button ID="btnSaveContacts" runat="server" Text="Save Contact" 
                onclick="btnSaveContacts_Click" ValidationGroup="saveContact" />
            <input id="hdnContactID" runat = "server" type="hidden" />            
        </td>
    </tr>
</table>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
</asp:Content>
