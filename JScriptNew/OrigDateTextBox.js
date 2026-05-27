
	function onBlurDate(ctrl, setCurrentDate)
	{
		ctrl.style.color="black";
		ctrl.value = removeSpaces(ctrl.value);
		
		if (ctrl.value != "")
		{
			var d = convertToDate(ctrl.value);
			if (d != "NaN")
				ctrl.value = d;
			else
			{
				ctrl.focus();
				ctrl.style.color="red";
			}
		}
		else
		{
			if (setCurrentDate)
				ctrl.value = convertToDateShort(new Date());
		}
	}
	
	function removeSpaces(theValue)
	{
		if (theValue == null)
			return "";
		var p = theValue.split(" ");
		for (var j = 0; j < p.length; j++)
		{
			if (p[j] != "" || p[j] != 0)
				return p[j];
		}
		return "";
	}
	
	function addDays(myDate,days)
	{
		return new Date(myDate.getTime() + days*24*60*60*1000);
	}
	
	function convertToDate(inputDate)
	{
		var s = removeSpaces(inputDate);
		inputDate = s;
		if ((s != "" || s != 0) && s.length >= 6)
		{
			var subs = s.split("/");
			if (subs.length == 1)
			{
				if (s.length == 6)
					inputDate = s.substring(0,2) + "/" + s.substring(2,4) + "/" + "20" + s.substring(4);
 				if (s.length == 8)
					inputDate = s.substring(0,2) + "/" + s.substring(2,4) + "/" +  s.substring(4);
 			}
 			if (subs.length == 3)
			{
				if (subs[2].length == 2)
					inputDate = subs[0] + "/" + subs[1] + "/" + "20" + subs[2];
 			}
 		}	
 		var newDate = convertToDateShort(new Date(inputDate));
 		var subNewDate = newDate.split("/");
 	
 		for (var i = 0; i < subNewDate.length; i++)
		{
			if (subNewDate[i] == "NaN")
			{
				return "NaN";
			}
		}
		return newDate;	
	}
	
	function convertToDateShort(myDate)
	{
		var m = "", d = "", y = "";
		m = (myDate.getMonth() + 1).toString();
		d = myDate.getDate().toString();
		y = myDate.getFullYear().toString();
		
		if (m.length < 2)
			m = "0" + m;
	
		if (d.length < 2)
			d = "0" + d;
		
		return (m + "/" + d + "/" + y);
	}



