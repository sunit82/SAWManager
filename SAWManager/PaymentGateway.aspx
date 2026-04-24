<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true"
    CodeBehind="PaymentGateway.aspx.cs" Inherits="SAWManager.PaymentGateway" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <p>
    You are directed to payment gateway as either you are a new user or your yearly subscription has expired.<br />
    <b>Pay Now</b> to resume SAWManager services.<br /><br />
    Please check user info below and for any queries contact site administrator @
    <a href="ContactUs.aspx">Contact Us</a>    
    </p>    
    UserID:<asp:Label ID="lblUserID" runat="server" Text=""></asp:Label><br />
    Last PaymentDate:<asp:Label ID="lblLastPaymentDate" runat="server" Text=""></asp:Label>
    <br /><br /><br />
    <center>
    <asp:ImageButton ID="ibPayNow" runat="server" ImageUrl="https://www.paypal.com/en_US/i/btn/btn_paynowCC_LG.gif"
        OnClick="ibPayNow_Click" />
    </center>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
</asp:Content>
