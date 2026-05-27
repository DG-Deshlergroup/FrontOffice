<%@ Control Language="c#" Inherits="FrontOffice.UserControls.Banner" CodeFile="Banner.ascx.cs" %>
<script language="javascript">
<!--
    function ShowHideTOC()
    {
       var nav = document.getElementById("nav");
        if(nav != null)
        {
            var val = (nav.style.display != 'none')?'none':'';
           SetTOC(val);
          createCookie('menuTOC', val, 7);
        }     
    }

    function OnLoadBanner()
	{
		var val = readCookie('menuTOC');
		if(val == null) val = '';
		SetTOC(val);	
	}

    function SetTOC(val)
    {
        nav.style.display = val;
        
        var left = "197px";
        var width = "740px";
        if(val == 'none')
        {
            left = "5px";
            width = "932px";
        }
        
        var tbl = document.getElementById("tblMain");
        var tab = document.getElementById("tab");
        if(tbl != null)
        {
           tbl.style.left = left;
           tbl.style.width = width;
        }
        if(tab != null) tab.style.left = left;
    }
function keyDown()
{
	if (window.event.keyCode == 13)
	{
		var tag = event.srcElement.tagName.toUpperCase();
		if(tag == "TEXTAREA")
			return;
	
		window.event.keyCode = 9;
		//return false;
		
		if(tag == "INPUT")
		{
			var out1 = event.srcElement.outerHTML.toUpperCase();
			var t1 = out1.indexOf("TYPE");
			if(t1 >= 0)
			{
				var t2 = out1.indexOf(" ",t1);
				if(t2 > t1)
				{
					var sub1 = out1.substring(t1, t2); 
					if(sub1.indexOf("SUBMIT") >= 0 || sub1.indexOf("IMAGE") >= 0)
						window.event.keyCode = 13;
				}
			}
		}
	}
}
document.onkeydown = keyDown; 
//-->
</script>
<TABLE id="tblNabBut" style="LEFT: 195px; WIDTH: 744px; POSITION: absolute; TOP: 0px" height="23"
	cellSpacing="0" cellPadding="0" width="100%" border="0">
	<TR>
		<TD align="center" height="100%"><asp:hyperlink id="lnkHome" runat="server" Height="18px" Font-Bold="True" Font-Size="9pt" Font-Names="Arial"
				Width="75" ForeColor="White" NavigateUrl="/FrontOffice/WebDefault.aspx">Home</asp:hyperlink></TD>
		<TD height="100%">&nbsp;</TD>
		<TD align="center" height="100%"><DIV style="DISPLAY: inline; FONT-WEIGHT: bold; FONT-SIZE: 9pt; WIDTH: 75px; CURSOR: hand; COLOR: white; FONT-FAMILY: Arial; HEIGHT: 18px; TEXT-DECORATION: underline"
				onmouseover="javascript:this.style.color='#E62018'" onmouseout="javascript:this.style.color='white'" onclick="javascript:history.back()">Back</DIV>
		</TD>
		<TD height="100%">&nbsp;</TD>
		<TD align="center" height="100%"><asp:hyperlink id="lnkContact" runat="server" Height="18px" Font-Bold="True" Font-Size="9pt" Font-Names="Arial"
				Width="75" ForeColor="White" NavigateUrl="/FrontOffice/ContactUs.aspx" Target="_parent">Contact Us</asp:hyperlink></TD>
		<TD align="center" height="100%"></TD>
		<TD align="center" height="100%"><DIV style="DISPLAY: inline; FONT-WEIGHT: bold; FONT-SIZE: 9pt; WIDTH: 75px; CURSOR: hand; COLOR: white; FONT-FAMILY: Arial; HEIGHT: 18px; TEXT-DECORATION: underline"
				onmouseover="javascript:this.style.color='#E62018'" onmouseout="javascript:this.style.color='white'" onclick="javascript:ShowHideTOC()">
                TOC</div></TD>
	</TR>
</TABLE>
<TABLE id="Table1" style="LEFT: 196px; WIDTH: 742px; POSITION: absolute; TOP: 29px; HEIGHT: 18px"
	cellSpacing="0" cellPadding="0" width="742" border="0">
	<TR>
		<TD align="center">
			<asp:label id="lblHeader" runat="server" Font-Size="16pt" Font-Names="Arial" Width="100%"
				BackColor="#5080A8" ForeColor="White" BorderWidth="1px" BorderStyle="Outset" BorderColor="#5080A8"></asp:label></TD>
	</TR>
</TABLE>
<IMG alt="" src="/FrontOffice/images/autoAgent.gif" style="LEFT: 16px; POSITION: absolute; TOP: 8px"
	height="41">
