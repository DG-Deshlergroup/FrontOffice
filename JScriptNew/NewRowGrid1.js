			// arguments: text field name that calls event, name of grid that hold this field 
			function OnFocusGrid(currentName)
			{
				var splitCurrentName = currentName.split("$"); //":"); vs 2005
				var dg               = document.getElementById(splitCurrentName[0]);
							
				var prevrow      = false, currentrow = false, currentrowempty = false;
				var currentIndex = -1;
				var prevItem     = null;
							
				for (var i = dg.rows.length - 1; i >= 0; i--)
				{
					var empty  = true;
					for (var j = 0; j < dg.rows[i].cells.length; j++)
					{
						var ctrl = dg.rows[i].cells[j].children[0];
						if(ctrl != null)
						{
							if(ctrl.tagName == "INPUT")
							{
								if(!IsEmpty(ctrl.value))
									empty = false;
							}
							if (ctrl.name == currentName)
							{
								currentIndex = j;
								currentrow   = true;
							}
							if(prevrow && currentIndex == j)
								prevItem = ctrl;						
						}
					}
					if(prevrow && prevItem != null)
					{
						if (empty && currentrowempty)
							prevItem.focus();
						return;
					}	
					if(currentrow)
					{
						currentrowempty = empty;
						currentrow      = false;
						prevrow         = true;
					}
				}
			}
			function IsEmpty(val)
			{
				if (val != null)
				{
					var s = val.split(" ");
					for (var j = 0; j < s.length; j++)
					{
						if (s[j] != "" || s[j] != 0)
							return false;
					}
				}
				return true; 
			}
			// arguments: text field name that calls event, name of grid that hold this field, minimum number of rows inside datagrid 			
			// function use hidden field InsertRows to pass back current field number
			function OnBlurGrid(currentName, minrows)
			{
				var splitCurrentName = currentName.split("$"); //":");
				var dg               = document.getElementById(splitCurrentName[0]);
							
				var currentrow   = false, currentrowempty = false;
				var currentIndex = -1;
				var countemptyrow = 0, countcell = 0, totalrows = 0;
											
				for (var i = 0;  i < dg.rows.length; i++)
				{
					var empty  = true;
					var header = true;
					for (var j = 0; j < dg.rows[i].cells.length; j++)
					{
						var ctrl = dg.rows[i].cells[j].children[0];
						if(ctrl != null)
						{
							header = false;
							countcell++;
							if(ctrl.tagName == "INPUT")
							{
								if(!IsEmpty(ctrl.value))
									empty = false;
							}
							
							if (ctrl.name == currentName)
							{
								currentIndex = countcell;
								currentrow   = true;
							}
						}
					}
					
					if(!header)
					{
						totalrows++;
						if(empty)
							countemptyrow++;
						if(currentrow)
						{
							currentrowempty = empty;
							currentrow = false;
						}
					}
				}

				if (countemptyrow == 0)
				{
					document.all.InsertRows.value = currentIndex;
					document.forms[0].submit();
				} else {
					if (countemptyrow > 1 && totalrows > minrows)
					{
						if (!currentrowempty)
						{
							document.all.InsertRows.value = currentIndex;
							document.forms[0].submit();		
						}
					}
				}
			}	

