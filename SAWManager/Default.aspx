<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="SAWManager.Default" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:MultiView  ID="MultiView1" runat="server" ActiveViewIndex="0" OnActiveViewChanged="MultiView1_ActiveViewChanged">
        <asp:View ID="View1" runat="server">
        <p>
            SAWManager is a Web-based personal manager to keep track of your
            Scheduled Tasks, Reminders, Calendar and Contacts. Also you can 
            manage shares Portfolios and Watchlist by getting real time quotes,
            setting alerts on Buy and Sell prices, percentage profit/loss of 
            Portfolio etc.
        </p>
        <p>
            Whether you are at home or at office, SAWManager provides you with 
            easy access to your schedules and contacts information. 
            And with <a href="http://mobile.sawinfotech.com/SAWManager">SAWManager mobile</a> you can access your information manager
            even when you are on road.
        </p>
        <p>
            SAWManager provides an intuitive, easy-to-use interface, featuring
            information integrity and complete portability, making your life 
            easier than ever before. So what are you waiting for.<b>Try it NOW!!!</b>
        </p>     
        <br /><br /><br /><br /><br />
        </asp:View>
        <asp:View ID="View2" runat="server">
            <asp:Repeater ID="rpTasksSummary" runat="server">
                
                <HeaderTemplate >                    
                     <table width="95%">
                        <tr>
                            <td style="color:White; background-color:#6B696B; font-weight:bold;" colspan="3">
                            &nbsp;Tasks Summary
                            </td>
                        </tr>                                             
                </HeaderTemplate>
                <ItemTemplate>
                    <tr>
                        <td><%# Eval("Name") %></td>
                        <td>
                            <asp:LinkButton ID="LinkButton1" PostBackUrl="~/TaskPage.aspx" runat="server" Text='<%# Eval("TasksCount") %>'>
                            </asp:LinkButton>
                             
                        </td>
                        <td width="70%"></td>
                    </tr>
                </ItemTemplate>
                <FooterTemplate>
                    </table>
                </FooterTemplate>
            </asp:Repeater>
            <br /><br />            
            <table width="95%">
                <tr>
                    <td style="color:White; background-color:#6B696B; font-weight:bold;">
                    &nbsp;Contacts Summary &nbsp;(B'days This Month: 
                        <asp:LinkButton ID="lbThisMonthBdayCount" PostBackUrl="~/Contacts.aspx" 
                        runat="server" ForeColor="White"></asp:LinkButton>)
                    </td>
                </tr> 
            </table> 
            <asp:Repeater ID="rpContactsSummary" runat="server">
                
                <HeaderTemplate >                    
                     <table width="95%">
                        <tr>
                            <td style="color:White; background-color:#6B696B; font-weight:bold;" colspan="3">
                            &nbsp;Upcoming Contacts B'days
                            </td>
                        </tr>                                             
                </HeaderTemplate>
                <ItemTemplate>
                    <tr>
                        <td width="40%"><%# Eval("Name") %></td>
                        <td>
                            <%# Eval("DOBx") %>
                             
                        </td>
                        <td width="40%"></td>
                    </tr>
                </ItemTemplate>
                <FooterTemplate>
                    </table>
                </FooterTemplate>
            </asp:Repeater> 
            <br />
            <div style="color:White; background-color:#6B696B; font-weight:bold; width:95%">
                Portfolio Summary
            </div> 
            <div>                 
              
                <script language="JavaScript" type="text/javascript">
                <!--
                    // Version check for the Flash Player that has the ability to start Player Product Install (6.0r65)
                    var hasProductInstall = DetectFlashVer(6, 0, 65);
                    
                    // Version check based upon the values defined in globals
                    var hasRequestedVersion = DetectFlashVer(requiredMajorVersion, requiredMinorVersion, requiredRevision);
                    
                    if (hasProductInstall && !hasRequestedVersion) {
                        // DO NOT MODIFY THE FOLLOWING FOUR LINES
                        // Location visited after installation is complete if installation is required
                        var MMPlayerType = (isIE == true) ? "ActiveX" : "PlugIn";
                        var MMredirectURL = window.location;
                        document.title = document.title.slice(0, 47) + " - Flash Player Installation";
                        var MMdoctitle = document.title;

                        AC_FL_RunContent(
		                    "src", "playerProductInstall",
		                    "FlashVars", "MMredirectURL=" + MMredirectURL + '&MMplayerType=' + MMPlayerType + '&MMdoctitle=' + MMdoctitle + "",
		                    "width", "100%",
		                    "height", "100%",
		                    "align", "middle",
		                    "id", "SAWMFlex",
		                    "quality", "high",
		                    "bgcolor", "#869ca7",
		                    "name", "SAWMFlex",
		                    "allowScriptAccess", "sameDomain",
		                    "type", "application/x-shockwave-flash",
		                    "pluginspage", "http://www.adobe.com/go/getflashplayer"
	                    );
                    } else if (hasRequestedVersion) {
                        /*
                        // if we've detected an acceptable version
                        // embed the Flash Content SWF when all tests are passed
                        AC_FL_RunContent(
			                "src", "SAWMFlex",
			                "width", "100%",
			                "height", "100%",
			                "align", "middle",
			                "id", "SAWMFlex",
			                "quality", "high",
			                "bgcolor", "#869ca7",
			                "name", "SAWMFlex",
			                "allowScriptAccess", "sameDomain",
			                "type", "application/x-shockwave-flash",
			                "pluginspage", "http://www.adobe.com/go/getflashplayer"
	                );
	                */
                    } else {  // flash is too old or we can't detect the plugin
                        var alternateContent = 'Alternate HTML content should be placed here. '
  	                    + 'This content requires the Adobe Flash Player. '
   	                    + '<a href=http://www.adobe.com/go/getflash/>Get Flash</a>';
                                            document.write(alternateContent);  // insert non-flash content
                    }
                    
                    //-->
                </script> 
                <table border="0" width="95%">
                    <tr>
                        <td>
                            <object classid="clsid:D27CDB6E-AE6D-11cf-96B8-444553540000"
			                    id="SAWMFlex" width="100%" height="250"
			                    codebase="http://fpdownload.macromedia.com/get/flashplayer/current/swflash.cab">
			                    <param name="movie" value="SAWMFlex.swf" />
			                    <param name="quality" value="high" />
			                    <param name="bgcolor" value="#869ca7" />
			                    <param name="allowScriptAccess" value="sameDomain" />
			                    <param name="flashvars" value="variable1=<%= User.Identity.Name %>&variable2=b" />
			                    

			                    <embed src="SAWMFlex.swf" quality="high" bgcolor="#869ca7"
				                    width="100%" height="250" name="SAWMFlex" align="middle"
				                    play="true"
				                    loop="false"				                    
				                    allowscriptaccess="sameDomain"
				                    type="application/x-shockwave-flash"
				                    pluginspage="http://www.adobe.com/go/getflashplayer">
			                    </embed>
	                    </object>
                        </td>
                    </tr>
                </table>                
            </div>  
        </asp:View>
    </asp:MultiView>
</asp:Content>
