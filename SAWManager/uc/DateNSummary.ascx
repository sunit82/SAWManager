<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="DateNSummary.ascx.cs" Inherits="SAWManager.uc.DateNSummary" %>

<asp:LoginView ID="LoginView1" runat="server">
    <LoggedInTemplate>
        <asp:LoginName ID="LoginName1" runat="server" 
            FormatString="You are logged in as : &lt;b&gt;{0}&lt;/b&gt;" />
        <br />
        <br />
        <center>
        <asp:LinkButton ID="lbLogOut" runat="server" onclick="lbLogOut_Click" 
                Font-Bold="True">LogOut</asp:LinkButton>
        </center>
    </LoggedInTemplate>
    <AnonymousTemplate>
        <asp:Login ID="Login1" runat="server"   
            BorderPadding="4" BorderStyle="Solid" BorderWidth="1px" Font-Names="Verdana" 
            Font-Size="10" ForeColor="#333333" TextLayout="TextOnTop" 
            onloggedin="Login1_LoggedIn">
            <TextBoxStyle Font-Size="15" />
            <LoginButtonStyle BackColor="White" BorderColor="#CC9966" BorderStyle="Solid" 
                BorderWidth="1px" Font-Names="Verdana" Font-Size="0.8em" ForeColor="#990000" />
            <LayoutTemplate>
                <table border="0" cellpadding="4" cellspacing="0" 
                    style="border-collapse:collapse;">
                    <tr>
                        <td>
                            <table border="0" cellpadding="0">
                                <tr>
                                    <td align="center" 
                                        style="color:White;background-color:#990000;font-size:0.9em;font-weight:bold;">
                                        Log In</td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="UserNameLabel" runat="server" AssociatedControlID="UserName">User Name:</asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:TextBox ID="UserName" runat="server" Font-Size="10" Width="120px"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="UserNameRequired" runat="server" 
                                            ControlToValidate="UserName" ErrorMessage="User Name is required." 
                                            ToolTip="User Name is required." ValidationGroup="ctl00$ctl00$Login1">*</asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="PasswordLabel" runat="server" AssociatedControlID="Password">Password:</asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:TextBox ID="Password" runat="server" Font-Size="10" TextMode="Password" 
                                            Width="120px"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="PasswordRequired" runat="server" 
                                            ControlToValidate="Password" ErrorMessage="Password is required." 
                                            ToolTip="Password is required." ValidationGroup="ctl00$ctl00$Login1">*</asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:CheckBox ID="RememberMe" runat="server" Text="Remember me next time." />
                                    </td>
                                </tr>
                                <tr>
                                    <td align="center" style="color:Red;">
                                        <asp:Literal ID="FailureText" runat="server" EnableViewState="False"></asp:Literal>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="right">
                                        <asp:Button ID="LoginButton" runat="server" BackColor="White" 
                                            BorderColor="#CC9966" BorderStyle="Solid" BorderWidth="1px" CommandName="Login" 
                                            Font-Names="Verdana" Font-Size="0.8em" ForeColor="#990000" Text="Log In" 
                                            ValidationGroup="ctl00$ctl00$Login1" />
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
                <center>
                <asp:LinkButton ID="lbNewUser" PostBackUrl="~/Register.aspx" Text="New User? <br>Register Now" runat="server"></asp:LinkButton>
                </center>
            </LayoutTemplate>
            <InstructionTextStyle Font-Italic="True" ForeColor="Black" />
            <TitleTextStyle BackColor="#990000" Font-Bold="True" Font-Size="0.9em" 
                ForeColor="White" />
        </asp:Login>
    </AnonymousTemplate>

</asp:LoginView>
<table width="100%" class="meta" border="0">
    <tr>
        <td align="center" class="date"><br /><br /><br />
            <a href='<%= this.ResolveUrl("~/Default.aspx") %>'>
            <asp:Label CssClass="d" ID="date" runat="server" Text="28"></asp:Label> 
            <asp:Label   ID="month" runat="server" Text="October"></asp:Label>
            </a>
        </td>
    </tr>
    <tr>
        <td class="comments" align="center"><br /><br />
            <asp:LinkButton runat="server" ID="commentsLink" >
            <asp:Label CssClass="c" ID="dataNumber" runat="server" Text="15"></asp:Label> 
            <asp:Label ID="dataDesc" runat="server" Text="Comments"></asp:Label>
            </asp:LinkButton>
        </td>
    </tr>
</table>