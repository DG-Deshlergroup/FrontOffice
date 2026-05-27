	
	
	function onBlurDate(ctrl, setCurrentDate, minrows)
	{
		var ptr = "Ship_Date".toLowerCase();
		var str = ctrl.name.toLowerCase();
		
		for (var i = 0; i < str.length; i++)
		{
			if (ptr == str.substr(i, ptr.length))
			{
				OnBlurDatedg(ctrl.name, minrows);
			}
		}
		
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
		
		return m + "/" + d + "/" + y;
	}


		// arguments: text field name that calls event, name of grid that hold this field 
			function OnFocusDate(currentName)
			{
				var myinput = document.getElementsByTagName("input");
				var row = "", saverow = "";
				var countcell = 0, cellsperrow = 0, currentItem = 0;
				var empty = true, currentrowflag = false, currentrowempty = false;
				var lastrowempty = false;
				var splitCurrentName = currentName.split(":");
				
				for (var i = 0; i < myinput.length; i++)
				{
					var ctrl = myinput.item(i);
					var splitname = ctrl.name.split(":");
				
					if (splitname[0] == splitCurrentName[0])
					{
						countcell++;
						row = splitname[1].substring(4);
				
						if (row != saverow && saverow != "")
						{
							if (cellsperrow == 0)
								cellsperrow = countcell - 1;
				
							if(currentrowflag)
							{
								currentrowempty = empty;
								saverow = "";
								break;
							}
							lastrowempty = empty;
							empty = true;
						}
						if (ctrl.name == currentName)
						{
							currentItem = i;
							currentrowflag = true;
						}
						saverow = row;
				
						if (ctrl.value != null)
						{
							var s = ctrl.value.split(" ");
				
							for (var j = 0; j < s.length; j++)
							{
								if (s[j] != "" || s[j] != 0)
									empty = false;
							}
						}
						else
							empty = true; 
					}
				}
				
				if (saverow != "")
				{
					if (cellsperrow == 0)
							cellsperrow = countcell;
					if(currentrowflag)
						currentrowempty = empty;
				}
				
				if (lastrowempty && currentrowempty)
					myinput.item(currentItem - cellsperrow).focus
		}
			
			// arguments: text field name that calls event, name of grid that hold this field, minimum number of rows inside datagrid 			
			// function use hidden field InsertRows to pass back current field number
		
			function OnBlurDatedg(currentName, minrows)
			{	
				var myinput = document.getElementsByTagName("input");
				var countrow = 0, countcell = 0, totalrows = 0;
				var row = "", saverow = "", currentCell = "";
				var empty = true, currentrowflag = false, currentrowempty = false;
				var splitCurrentName = currentName.split(":");
			
				// OSI mods
				var prevDate = document.getElementById("RelDate").value;
			
				for (var i = 0; i < myinput.length; i++)
				{
					var ctrl = myinput.item(i);
					var splitname = ctrl.name.split(":");
			
					if (splitname[0] == splitCurrentName[0])
					{
						countcell++;
						row = splitname[1].substring(4);
			
						if (row != saverow && saverow != "")
						{
							totalrows++;
			
							if(currentrowflag)
							{
								if ((countcell - currentCell) > 1)  
									currentrowempty = empty;
								else
									currentrowempty = false;
								currentrowflag  = false;
							}
			
							if(empty)
								countrow++;
							empty = true;
						}
						saverow = row;
			
						if (ctrl.value != null)
						{
							var s = ctrl.value.split(" ");
			
							for (var j = 0; j < s.length; j++)
							{
								if (s[j] != "" || s[j] != 0)
									empty = false;
							}
						}
						else
							empty = true; 
							
						if (ctrl.name == currentName)
						{
							currentCell = countcell;
							currentrowflag = true;
							
							// mods OSI
							
							if (splitCurrentName[2] == "Ship_Date")
							{
								if (!empty)
								{
									ctrl.value = convertToDate(ctrl.value);
								}
								else // add 7 days to previous date
								{
									if (removeSpaces(prevDate) != "")
										ctrl.value = convertToDateShort(addDays(new Date(prevDate),7));
								}
							}
							else	
								return; 
						}
						
						if(splitname[2] == "Ship_Date")
							prevDate = ctrl.value;
						// End Of Mods Osi
					}
					
				}
				if (saverow != "")
				{
					totalrows++;
			
					if(currentrowflag)
						currentrowempty = false;
					
					if(empty)
					{
						countrow++;
					}
				}
				if (countrow == 0)
				{
					document.all.InsertRows.value = currentCell;
					document.forms[0].submit();
				} 
				else
				{
					if (countrow > 1 && totalrows > minrows)
					{
						if (!currentrowempty)
						{
							document.all.InsertRows.value = currentCell;
							document.forms[0].submit();		
						}
					}
				}
			}	
// ---------- Osi Mods ----------------------------------------------------------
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
