<%@ Control Language="c#" Inherits="FrontOffice.UserControls.Menu" CodeFile="Menu.ascx.cs" %>
<script language="javascript">
<!--
	function ShowHideMenu(cntrl, menuName)
	{
		while(cntrl.parentElement.tagName != "TABLE")
			cntrl = cntrl.parentElement;
		tbl = cntrl.parentElement;
		
		for(i = 1; i < tbl.rows.length; i++)
		{
			var row = tbl.rows[i];
			if(row.style.display != 'none')
			{
				row.style.display = 'none';
				createCookie(menuName, 'none', 7);
			}
			else
			{
				row.style.display = '';
				createCookie(menuName, '', 7);
			}
		}
	}
	
	function OnLoadMenu(tblId, menuName)
	{
		tbl = document.getElementById("menu_" + tblId);
		if(tbl != null)
		{
			var val = readCookie(menuName);
			if(val == null) val = '';
			for(i = 1; i < tbl.rows.length; i++)
				tbl.rows[i].style.display = val;
		}
		
	}
	
	function createCookie(menuName, val, days)
	{
		if (days)
		{
			var date = new Date();
			date.setTime(date.getTime()+(days*24*60*60*1000));
			var expires = "; expires="+date.toGMTString();
		}
		else var expires = "";
		document.cookie = menuName+"="+val+expires+"; path=/";
	}


	function readCookie(menuName)
	{
		var name = menuName + "=";
		var ca = document.cookie.split(';');
		for(var i=0; i<ca.length; i++)
		{
			var c = ca[i];
			while (c.charAt(0)==' ') 
				c = c.substring(1,c.length);
			if (c.indexOf(name) == 0)
			 return c.substring(name.length,c.length);
		}
		return null;
	}
	
//-->
</script>
<TABLE id="tblNav" cellSpacing="0" cellPadding="0" width="182" border="0" style="LEFT: 5px; POSITION: absolute; TOP: 60px" tabIndex="-1">
	<TR>
		<TD style="HEIGHT: 30px">
			<asp:imagebutton id="btnBack" runat="server" ImageUrl="../images/btnBackLight.gif" BorderStyle="Solid" BorderWidth="1px" BorderColor="#93A4B9" CausesValidation="False" tabIndex="-1"></asp:imagebutton></TD>
	</TR>
	<TR>
		<TD><asp:Table CssClass="gw-submenu" id="MenuControl" runat="server" Width="180px" CellPadding="0" CellSpacing="0"></asp:Table></TD>
	</TR>
</TABLE>
