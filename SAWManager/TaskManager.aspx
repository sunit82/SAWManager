<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true"
    CodeBehind="TaskManager.aspx.cs" Inherits="SAWManager.TaskManager" %>
<%@ PreviousPageType  VirtualPath="~/TaskPage.aspx"  %>    

<%@ Register src="uc/Calendar.ascx" tagname="Calendar" tagprefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <table width="95%" border=0>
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
                <div style="float:right">
                    <asp:LinkButton CssClass="PageSubMenuLink" ID="lbClearSearch" Visible="false" runat="server" onclick="lbClearSearch_Click" 
                        >Clear Search</asp:LinkButton>
                </div>  
                <asp:LinkButton CssClass="PageSubMenuLink" ID="LinkButton3" runat="server" PostBackUrl="~/TaskPage.aspx">Current Tasks</asp:LinkButton>
                <asp:LinkButton CssClass="PageSubMenuLink" ID="LinkButton2" runat="server" PostBackUrl="~/TaskEditor.aspx">Add Tasks</asp:LinkButton>                
            </td>
        </tr>
        <tr>
            <td >
                <asp:Label ID="Label1" runat="server"></asp:Label>
                <br />
                <asp:GridView ID="gvTasks" DataKeyNames="TaskID" runat="server" 
                AutoGenerateColumns="False" Width="100%">
                    <Columns>
                        <asp:BoundField HeaderText="Name" DataField="Name" ItemStyle-Width="50%">
                            <ItemStyle Width="50%"></ItemStyle>
                        </asp:BoundField>
                        <asp:BoundField HeaderText="Status" DataField="Status" ItemStyle-Width="10%">
                            <ItemStyle Width="10%"></ItemStyle>
                        </asp:BoundField>
                        <asp:TemplateField HeaderText="Edit">
                            <HeaderTemplate>
                                <asp:ImageButton ID="btnEdit" runat="server" ToolTip="EDIT" ImageUrl="~/images/Edit.JPG" OnClick="btnEdit_Click"/>                                
                            </HeaderTemplate>
                            <ItemStyle HorizontalAlign="Center" Width="5%" />
                            <ItemTemplate>
                                <input type="radio" value='<%# Eval("TaskID") %>'  id="rdbEdit" name="editTask"  />
                                
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Delete">
                            <HeaderTemplate>
                                <asp:ImageButton ID="btnDelete" ToolTip="DELETE" ImageUrl="~/images/Delete-icon.JPG" runat="server" OnClick="btnDelete_Click"/>                                
                            </HeaderTemplate>
                            <ItemStyle HorizontalAlign="Center" Width="5%" />
                            <ItemTemplate>
                                <asp:CheckBox ID="chkDelete" runat="server" />
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                    <EmptyDataTemplate>
                        <br />
                        Currently you do not  have any Tasks.<br /><br />
                        To add new tasks, click on "Add Tasks" link above.<br /><br />
                    </EmptyDataTemplate>
                </asp:GridView>
            </td>            
        </tr>
    </table>
</asp:Content>
<asp:Content ID="Content2" runat="server" ContentPlaceHolderID="ContentPlaceHolder2">

    <uc1:Calendar ID="Calendar1" runat="server" />

</asp:Content>
