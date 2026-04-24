<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="Help.aspx.cs" Inherits="SAWManager.Help" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
Below section gives brief description of various sections of the site.<br />
<br />
<b>Tasks</b><br /><br />
<ul>
    <li>Task Page</li><br />List of current task. Current setting generates Task page with upcoming
    active tasks in next 10 days. 
    <li>Task Manager</li><br />Lists all task for user to edit, delete, set status(active\inactive)
    and option to add NEW task
    <li>Calendar</li><br />Calendar links mark the tasks sceduled in the selected month.<br /> Click the
    <i>Day</i> link to open callout listing tasks of selected day.
    
</ul>
<b>Contacts</b><br /><br />
<ul>
    <li>Contacts</li><br />Lists all contacts. User can select contact for edit or delete.  
</ul>
<b>Shares</b><br /><br />
<ul>
    <li>Portfolio</li><br />You can manage your shares portfolio by adding the NSE scrips
    to your porfolio with quantity and buy price and get percentage profit or loss information.
    <li>Watchlist</li><br />Watchlist lets you set buy or sell alerts on shares that you are
    watching so that you don't miss on profit making opportunities of equity market.
    <br /><br />
    Search for any NSE scrip to get scrip info and to add it to your portfolio or watchlist.
</ul>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
</asp:Content>
