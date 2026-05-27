var HotLookUp;
function ShowLookUp(loff, toff)
{
	var eSrc   = event.srcElement;
	var lookup = findLookUp(eSrc);
	HotLookUp  = lookup.id;
	var btnId  = lookup.id.substring(5,lookup.id.length);
	var btn    = document.getElementById(btnId);
	//var ol = findPosX(btn) + 0;
	//var ot = findPosY(btn) + 20;
	//var ol = btn.offsetTop+0;
	//var ot = btn.offsetLeft+19;
	if (eSrc != null && eSrc.id != "")
	{
		var ol = findX() - 3 - parseInt(loff);
		var ot = findY() + 16 - parseInt(toff);
		lookup.style.top  = ot;
	    lookup.style.left = ol;
	}
	lookup.style.display = "block";
}
function HideLookUp()
{
	HotLookUp  = "";
	var eSrc   = event.srcElement;
	var lookup = findLookUp(eSrc)
	setTimeout("doHideLookUp('" + lookup.id + "');",500);
}
function doHideLookUp(lookupId)
{
	if (HotLookUp == lookupId)
		return;
	eval(lookupId).style.display = 'none';
}
function findLookUp(eSrc)
{
	var lookup = null;
	if (eSrc == null || eSrc.id == "")
	{
		lookup = eSrc.parentElement;
		while(lookup == null || lookup.id == "" || lookup.id.length < 5 || lookup.id.substring(0,5) != "Popup")
			lookup = lookup.parentElement;
	}	
	else
		lookup = eval("Popup" + eSrc.id);
	return lookup;
}
function LookUp(lookUpId, line, sql, cntId, lookupPostBack, height, width, top, left, appPath)
{
	if(cntId == null || cntId == "")
	{
		window.alert("ControlId property doesn't exist");
		return;
	}
	var cnt = document.getElementById(cntId);
	
	// Use modal dialog for IE and window open for everything else      - Mark 1/15/15
	var ua = window.navigator.userAgent;
	if ((ua.indexOf('MSIE ') > -1) || (ua.indexOf('Trident/') > -1)) {
	    var v = window.showModalDialog(appPath + "/UserControl/WebLookUp.aspx?lookUpSql=" + sql + "&lookUpWidth=" + width, "", "dialogHeight:" + height + ";dialogWidth:" + width + ";dialogTop:" + top + ";dialogLeft:" + left + ";edge:Raised;center:Yes;status:no;resizable:yes;unadorned:yes;help:no;scroll:no;");
	}
	else {
	    var v = window.open(appPath + "/UserControl/WebLookUp.aspx?lookUpSql=" + sql + "&lookUpWidth=" + width, "", "height=" + height + ",width=" + width + ",top=" + top + ",left=" + left + "centerscreen=yes,resizable=yes,menubar=no");
	}
	
	if (v != null)
	{
	    var lookUpHdn = document.getElementById("_" + lookUpId + "ROW");
		lookUpHdn.value = line + "|" + v;
		var vSplit = v.split("|");
		cnt.value = vSplit[0];
		if(lookupPostBack == "True")
			__doPostBack("'" + cntId + "'","");
	}
}
function findPosX(obj)
{
	var curleft = 0;
	if (obj.offsetParent)
	{
		while (obj.offsetParent)
		{
			curleft += obj.offsetLeft
			obj = obj.offsetParent;
		}
	}
	else if (obj.x)
		curleft += obj.x;
	return curleft;
}
function findPosY(obj)
{
	var curtop = 0;
	if (obj.offsetParent)
	{
		while (obj.offsetParent)
		{
			curtop += obj.offsetTop
			obj = obj.offsetParent;
		}
	}
	else if (obj.y)
		curtop += obj.y;
	return curtop;
}
function findX()
{
	return event.clientX - event.offsetX;
}
function findY()
{
	return event.clientY - event.offsetY;
}