<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="Calendar.ascx.cs" Inherits="SAWManager.uc.Calendar" %>

<script language="javascript" type="text/javascript">
    function findPos(obj) {
        var curleft = curtop = 0;
        if (obj.offsetParent) {
            do {
                curleft += obj.offsetLeft;
                curtop += obj.offsetTop;
            } while (obj = obj.offsetParent);
        }
        curtop += 15;
        return [curleft, curtop];
    }

    function setLyr(obj, lyr, strDate, usrName) {
        var coors = findPos(obj);
        var x = document.getElementById(lyr);
        coors[1] = coors[1] - 30;
        coors[0] = coors[0] - 250;
        x.style.top = coors[1] + 'px';        
        x.style.left = coors[0]  + 'px';         
        SAWManager.SAWManagerService.GetCalendarDateTasks(strDate, usrName, OnComplete, OnError, OnTimeOut);
    }
    function setLyrBDays(obj, lyr, names) 
    {
        var coors = findPos(obj);
        var x = document.getElementById(lyr);
        coors[1] = coors[1] - 30;
        coors[0] = coors[0] - 250;
        x.style.top = coors[1] + 'px';
        x.style.left = coors[0] + 'px'; 
        
        var arrNames = names.split(",");
        var part_num = 0;
        var tblString = "<table border=0 width='100%'>" + "<tr><td align='left'><b>B'days of Contacts</b></td><td align='right'><a href=# onclick='closeMyPopup();'>close</a><td><tr>";
        var tblRowString = "";
        while (part_num < arrNames.length) 
        {            
            tblRowString = tblRowString + "<tr><td>" + arrNames[part_num] + "</td><td></td></tr>";
            part_num= part_num + 1;
        }
        tblString = tblString + tblRowString + "</table>";
        document.getElementById('myPopupContent').innerHTML = tblString;
        document.getElementById('myPopup').style.visibility = "visible";
    
    }
    function OnComplete(arg) {
        var outputDiv = document.getElementById('myPopup');
        document.getElementById('myPopupContent').innerHTML = arg;
        //if (outputDiv.filters && outputDiv.filters.length > 0) //if filters[] collection is defined (only in IE)
        //    outputDiv.filters[0].apply()
        outputDiv.style.visibility = "visible";
        //if (outputDiv.filters && outputDiv.filters.length > 0)
        //    outputDiv.filters[0].play()
        //outputDiv.style.visibility = 'visible';
    }

    function OnTimeOut(arg) {
        alert("timeOut has occured");
    }

    function OnError(arg) {
        alert("error has occured: " + arg._message);
    }
    function closeMyPopup() {
        var outputDiv = document.getElementById('myPopup');
        //document.getElementById('myPopupContent').innerHTML = "";
        //if (outputDiv.filters && outputDiv.filters.length > 0) //if filters[] collection is defined (only in IE)
        //    outputDiv.filters[0].apply()
        outputDiv.style.visibility = "hidden"
        //if (outputDiv.filters && outputDiv.filters.length > 0)
        //    outputDiv.filters[0].play()
    }

</script>

<style type="text/css">
    #myPopup
    {
        -ms-filter: "progid:DXImageTransform.Microsoft.Fade(duration=2)";
        filter: progid:DXImageTransform.Microsoft.Fade(duration=2);
        visibility: hidden;
        
    }
</style>
<asp:ScriptManagerProxy ID="ScriptManagerProxy1" runat="server">
    <Services>
        <asp:ServiceReference Path="~/SAWManagerService.asmx" />
    </Services>
</asp:ScriptManagerProxy>
<div id="calendardiv">
    
    <table cellpadding="0" style="background-color: #FCDF67;" cellspacing="0">
        <tr>
            <td valign="bottom">
                <h2 class="widgettitle">
                    Calendar</h2>
            </td>
        </tr>
        <tr>
            <td valign="top" class="widgeFooter">
                <asp:Calendar ID="Calendar1" runat="server" BackColor="#FCDF67" BorderColor="#FCDF67"
                    BorderWidth="1px" DayNameFormat="FirstLetter" Font-Size="16px" ForeColor="#972F1C"
                    Height="200px" OnDayRender="Calendar1_DayRender" OnSelectionChanged="Calendar1_SelectionChanged"
                    OnVisibleMonthChanged="Calendar1_VisibleMonthChanged" Width="237px" Font-Names="Georgia">
                    <SelectedDayStyle BackColor="#CCCCFF" Font-Bold="True" />
                    <SelectorStyle BackColor="#FFCC66" />
                    <TodayDayStyle BackColor="#FFCC66" ForeColor="White" />
                    <OtherMonthDayStyle ForeColor="#FCDF67" />
                    <NextPrevStyle Font-Bold="true" />
                    <DayHeaderStyle BackColor="#FCDF67" Font-Bold="True" Height="1px" />
                    <TitleStyle BackColor="#FCDF67" />
                </asp:Calendar>
            </td>
        </tr>
    </table>
    
</div>
