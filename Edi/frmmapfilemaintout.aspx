<%@ Page Language="C#" AutoEventWireup="true" MaintainScrollPositionOnPostback="true"
    CodeFile="frmmapfilemaintout.aspx.cs" Inherits="FrontOffice.Edi.frmmapfilemaintout" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml" style="background-color:White;">
<head>
    <meta http-equiv="X-UA-Compatible" content="IE=edge" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <!-- The above 3 meta tags *must* come first in the head; any other head content must come *after* these tags -->
    <meta name="description" content="" />
    <meta name="author" content="" />
    <link rel="icon" href="favicon.ico" />
    <title>AMI AutoAgent ERP</title>
    <link rel="stylesheet" href="<%= Page.ResolveUrl("~/css/style.css") %>" type="text/css" />
    <link rel="stylesheet" href="<%= Page.ResolveUrl("~/css/custum.css") %>" type="text/css" />
    <link rel="stylesheet" href="<%= Page.ResolveUrl("~/style/form.css") %>" type="text/css" />

    <script language="javascript" type="text/javascript">
		//----------------------------------------------------------------------v
		function OnClickElem(event)
		{
			var row = GetEventRow();
			var mapVal  = document.getElementById("maprowHdn");
			var maptype = GetType(mapVal.value);
			var map     = TestValue(mapVal.value);
												
			if (row.id.split("_")[0] == "tsrow")
			{ 
				var tsmap   = TestCombValue(row.id, mapVal.value);
				if (tsmap && (maptype == "A" || maptype == "S")) 
					AddTs(row);
			}
			if (row.id.split("_")[0] == "maprow")
			{
				UnselectRows("tblMap");
				mapVal.value = row.id;
				SetCellsBgColor(row, "select");
			}
			if (row.id.split("_")[0] == "tbrow")
			{
				if (map && (maptype == "E" || maptype == "B")) 
					AddTb(mapVal.value, row);		
			}
		}
		function TestValue(val)
		{
			if (val != null && val != "")
				return true;
			else
				return false;
		}
		function TestCombValue(val1, val2)
		{
			if(TestValue(val1) && TestValue(val2))
			{
				var area1 = GetArea(val1);
				var area2 = GetArea(val2);
				if (area1 == area2 && area1 != "U")
					return true;
				else
					return false;
			}
		}
		function GetArea(val)//
		{
			var area = "U";
			var splitVal = val.split("_");
			
			if (splitVal[0] == "tsrow")
			{
				if (splitVal.length > 2)
					area = splitVal[1].substring(0,1);
			}
			if (splitVal[0] == "maprow")
			{
				if (splitVal.length == 2)
					area = splitVal[1];		
				if (splitVal.length > 3)
					area = splitVal[2].substring(0,1);
			}
			if (splitVal[0] == "tbrow")
			{
			}
			return area;
		}
		function GetType(val)
		{
			var type = "U";	    // unknown
			if (TestValue(val))
			{
				var splitVal = val.split("_");
				if (splitVal.length == 2)
					type = "A";		// area
				if (splitVal.length == 4)
					type = "S";		// segment
				if (splitVal.length == 5)
					type = "E";		// element	
				if (splitVal.length == 6)
					type = "B";     // subelement;
			}
			return type;
		}
		function UnselectRows(tableName)
		{
			table = document.getElementById(tableName);
			for(var i=0; i < table.rows.length; i++)
			{
				var row = table.rows[i];
				if (row.id != null)
					SetCellsBgColor(row, "");
		    }	
		}
		function SetCellsBgColor(row, clr)
		{
			for(var c = 0; c < row.cells.length; c++)
				row.cells[c].className = clr;
		}
		//------------------------------------------------------------------
		var saveClassName;
		function OnMouseOver(event)
		{
			var cntr = GetEventRow();
			saveClassName = cntr.className;
			cntr.className = "over";
		}
		function OnMouseOut(event)
		{
		
			var cntr = GetEventRow();
			cntr.className = saveClassName;
			saveClassName = "";
		}
		function GetEventRow()
		{  
		var cntr = event.srcElement;
            
            while (cntr == null || cntr.tagName.toUpperCase() != "TR")
                cntr = cntr.parentElement;
            return cntr;
			
			//Commented on 5th Aug 2019
			//Commented by Vishal as 'cntr.parentElement' was always getting null value and hence not deleting
//			var cntr = document.getElementById(s);
//			while(cntr == null || cntr.tagName != "TR")
//				cntr = cntr.parentElement;
//			return cntr;
		}
		//------------------------------------------------------------------
		function RemoveSpaces(str)
		{
			var retStr = "";
			if (str != null)
			{
				var strSplit = str.split(" ");
				for(var i=0; i < strSplit.length; i++)
				{
					if (strSplit[i] != "")
						retStr += strSplit[i];
				}
			}
			return retStr;	
		}
		//***************************************************************************************
		function MoveUp()
		{
			var row      = GetEventRow();
			var table    = GetTable(row.id.split("_")[0]);
			var prev_row = GetPrevSeg(table, row);
			MoveProcess(table, prev_row, row);
		}
		function MoveDown()
		{
			var row      = GetEventRow();
			var table    = GetTable(row.id.split("_")[0]);
			var next_row = GetNextSeg(table, row);
			MoveProcess(table, row, next_row);
		}
		function MoveProcess(table, fromRow, toRow)
		{
			if (fromRow != null && toRow != null)
			{
				var add_rows = CopyRows(table, fromRow);
				toRow = DeleteRowProcess(fromRow);
				AddRows(toRow, add_rows); 
			}
		}
		function GetPrevSeg(table, row)
		{
			var flag    = false; 
			for(var i = table.rows.length - 1; i >= 0; i--)
			{
				var t_row = table.rows[i];	
				if(t_row != null && t_row.id != null &&  t_row.id != "")
				{
					if (row == t_row)
						flag = true;
					else
					{
						if (flag)
						{
							if (t_row.id.split("_").length < row.id.split("_").length)
								return null;
							if(row.id.split("_").length == t_row.id.split("_").length)
								return t_row;
						}							
					}
				}				
			}
			return null;
		}
		function GetNextSeg(table, row)
		{
			var flag    = false; 
			for(var i = 0; i < table.rows.length; i++)
			{
				var t_row = table.rows[i];	
				if(t_row != null && t_row.id != null &&  t_row.id != "")
				{
					if (row == t_row)
						flag = true;
					else
					{
						if (flag)
						{
							if (t_row.id.split("_").length < row.id.split("_").length)
								return null;
							if(row.id.split("_").length == t_row.id.split("_").length)
								return t_row;
						}									
					}
				}				
			}
			return null;
		}
		function CopyRows(table, row)
		{
			var rows_array = new Array();
			var flag    = false; 
			var count   = 0;
			for(var i = 0; i < table.rows.length; i++)
			{
				var t_row = table.rows[i];	
				if(t_row != null && t_row.id != null &&  t_row.id != "")
				{
					if (row == t_row)
					{
						flag = true;
						rows_array[count]		= t_row;
						rows_array[count].value = "";
						count++;
					}
					else
					{
						if(flag)
						{
							if (t_row.id.split("_").length <= row.id.split("_").length)
								return rows_array;
							else
							{
								rows_array[count]		= t_row;
								rows_array[count].value = t_row.cells[1].children[0].value;
								count++;
							}	
						}						
					}
				}					
			}
			return rows_array;
		}
		function AddRows(row, add_rows) 
		{
			if (row == null)
				return;			
			var offset    = GetOffset(row.id);
			var tblIndex  = MoveRowsIdDown(row.id, add_rows.length, offset);
			var areaIndex = GetIndex(row.id) + offset;
			for(var i = 0; i < add_rows.length; i++)
			{
				var t_row = add_rows[i];
				var rowId = BuildMapId(t_row.id.split("_"), areaIndex);
				CreateMapRow(rowId, tblIndex, t_row.value); 
				if (rowId.split("_").length == 4)
				{
					document.getElementById("maprowHdn").value = rowId;
					SetCellsBgColor(document.getElementById(rowId), "select");	
				}
				tblIndex++;
				areaIndex++;
			}
		}
		function BuildMapId(srId, areaIndex)
		{
			var i = 1; 
			if(srId[0] == "maprow")
				i = 2;
			
			var rowId = "maprow_" + areaIndex;
			for(var j = i; j < srId.length; j++)
				rowId = rowId + "_" + srId[j];
			
			return rowId;
		}
		function CreateMapRow(rowId, index, val)
		{
			var table  = document.getElementById("tblMap");
			var newRow = table.insertRow(index);
			newRow.id  = rowId;
			//if (!("<%= IntchgHdrType %>" == "UNB" && rowId.split("_").length == 5))
			//{

			 $('#'+ rowId).bind("click", { key1: rowId, key2: "value2" },OnClickElem);
			 $('#'+ rowId).bind("mouseenter",  { key1: rowId, key2: "value2" },OnMouseOver);
			 $('#'+ rowId).bind("mouseleave",  { key1: rowId, key2: "value2" },OnMouseOut);
			
			 
			
//				newRow.attachEvent("onclick", OnClickElem);
//				newRow.attachEvent("onmouseover", OnMouseOver);
//				newRow.attachEvent("onmouseout", OnMouseOut);
				newRow.style.cursor = "hand";
			//}
				
			if (rowId.split("_").length == 2)
			{	
				newRow.className = "menu";
				newRow.setAttribute("align","Center");
				var cell = newRow.insertCell();
				cell.setAttribute("colSpan","3");	
				if(newRow.id.split("_")[1] == "H")
					cell.innerHTML = "Header";
				if(newRow.id.split("_")[1] == "D")
					cell.innerHTML = "Detail";
				if(newRow.id.split("_")[1] == "S")
					cell.innerHTML = "Summary";	
			}		
			if (rowId.split("_").length == 4)
			{ 
				newRow.className = "head";
				newRow.setAttribute("align","Center");
				var cell = newRow.insertCell();
				cell.setAttribute("colSpan","2");	
				cell.innerHTML = newRow.id.split("_")[3];
				(newRow.insertCell()).innerHTML = "<img src='/FrontOffice/images/mapdelete.gif' onclick=DeleteRow() /><img src='/FrontOffice/images/mapdown.gif'   onclick=MoveDown() /><img src='/FrontOffice/images/mapup.gif'   onclick=MoveUp() />";
			}
			if (rowId.split("_").length == 5)
			{
				newRow.className = "alter";
				(newRow.insertCell()).innerHTML = newRow.id.split("_")[4];
				(newRow.insertCell()).innerHTML = "<input name='" + newRow.id + "_0' id='" + newRow.id + "_0' type=text value='" + val + "' onchange=CheckSelectedColumns() class=form-control style=width:120px; />";
				(newRow.insertCell()).innerHTML = "<img src='/FrontOffice/images/mapdelete.gif'   onclick=DeleteRow() />";
			}
			if (rowId.split("_").length == 6)
			{
				newRow.className = "alter";
				var cell = newRow.insertCell();
				cell.innerHTML = newRow.id.split("_")[5];
				cell.align = "center";
				cell.style.width = 25;
				(newRow.insertCell()).innerHTML = "<input name='" + newRow.id + "_0' id='" + newRow.id + "_0' type=text value='" + val + "' onchange=CheckSelectedColumns() class=form-control style=width:120px; />";
				(newRow.insertCell()).innerHTML = "<img src='/FrontOffice/images/mapdelete.gif'   onclick=DeleteRow() />";
			
			}
			return newRow;
		}
		//****************************************************************************************************
		function DeleteRow()
		{
			DeleteRowProcess(GetEventRow());
			CheckSelectedColumns();
		}
		function DeleteRowProcess(row)
		{
			UnselectRows("tblMap");
			document.getElementById("maprowHdn").value = "";
			
			var offset  = GetOffset(row.id);
			var area    = GetArea(row.id);
			var table   = GetTable(row.id.split("_")[0]);
			var delFlag = false;
			var r_row   = null;
			for(var i = 0; i < table.rows.length; i++)
			{
				var t_row = table.rows[i];	
				if(t_row.id != null &&  t_row.id != "")
				{
					if (row == t_row)
					{
						delFlag = true;
						var o = offset;
						while(o > 0)
						{
							table.deleteRow(i);
							o--;
						}
						t_row = null;
						if (i < table.rows.length)
						   t_row = table.rows[i];
					}
					if(t_row != null && t_row.id != null &&  t_row.id != "" && delFlag)
					{
						if (area != GetArea(t_row.id))
							return r_row;
						if (offset > 0)
						{					
							var new_row      = SetNewId(table, table.rows[i], i, - offset);
							if (r_row == null)
							    r_row = new_row;		
						}
					}
				}
			}
			return r_row;
		}
		function AddTs(tsRow)
		{
			var splitTsRowId  = tsRow.id.split("_");
			var offset        = GetOffset(tsRow.id);
		
			var mapRowId      = document.getElementById("maprowHdn").value;
			//var splitMapRowId = mapRowId.split("_");
			var offsetMap     = GetOffset(mapRowId);

			var tblIndex      = MoveRowsIdDown(mapRowId, offset, offsetMap); 
			var areaIndex     = GetIndex(mapRowId) + offsetMap;
			var tTs           = document.getElementById("tblTs");
			for(var i = 0; i < tTs.rows.length; i++)
			{
				var rId = tTs.rows[i].id;
				if (rId != null && rId != "")
				{
					var srId = rId.split("_");
					if(srId.length >= 3 && splitTsRowId.length >= 3 && srId[0] == splitTsRowId[0] && srId[1] == splitTsRowId[1] && srId[2] == splitTsRowId[2])
					{
						var rowId = BuildMapId(srId, areaIndex);
						CreateMapRow(rowId, tblIndex, "");	
						tblIndex++;
						areaIndex++;
					}
				}
			}
		}
		function GetPrevMap()
		{
			var index = 0;
			<% if(arrMap != null) {
			   for (int i = 0; i < arrMap.Length; i++) {
			      string[] s = arrMap[i].Split(new char[]{'|'});%>
				  CreateMapRow("<%= s[0] %>", index, "<%= s[1] %>");
				  index++;
			<%	}
			  } %>
		}
		function Map()
		{
			var table = eval("tblMap");
			var o = "";
			for(var i = 0; i < table.rows.length; i++)
			{
				var r = table.rows[i];
				if (r != null)
				{
					o = o + r.id + "\n";
					if(r.cells[1] != null && r.cells[1].children[0] != null && r.cells[1].children[0].id != null)
						o = o + "--" + r.cells[1].children[0].id + "\n";
				}
			}
		}
		function AddTb(mapRowId, tbRow)
		{
			var splitTbRowId  = tbRow.id.split("_");
			var val = splitTbRowId[1];
			for(var i=2; i < splitTbRowId.length; i++)
				val += "_" + splitTbRowId[i];	
				
			var mapval = RemoveSpaces(document.getElementById(mapRowId + "_0").value);
			if (mapval != "" && mapval.substring(0,1) == "&")
			{
				if(mapval.length == 1)
					document.getElementById(mapRowId + "_0").value = "&" + val;
				else
					document.getElementById(mapRowId + "_0").value = document.getElementById(mapRowId + "_0").value + " " + val;
			}
			else
				document.getElementById(mapRowId + "_0").value = val;  
			CheckSelectedColumns();
		}
		function CheckSelectedColumns()
		{
			/*var maptable = GetTable("maprow");
			var tbtable  = GetTable("tbrow");
						
			for(var i = 0; i < tbtable.rows.length; i++)
			{
				var rt = tbtable.rows[i];
				var columnName = rt.cells[1].innerHTML;
				var flag = false;
				for(var j = 0; j < maptable.rows.length; j++)
				{
					var rm = maptable.rows[j];
					if (rm.id.split("_").length > 4 && rm.cells[1].children[0].value.indexOf(columnName) >= 0)
						flag = true;
				}
				if(flag)
					rt.cells[0].innerHTML = "<img src='/FrontOffice/images/mapcheck.gif' />";
				else
					rt.cells[0].innerHTML = "&nbsp;";
			}*/
		}
		function GetIndex(val)
		{
			var splitVal = val.split("_");
			var index = -1;
			if (splitVal.length > 3)
				index = parseInt(splitVal[1]);
			return index;
		}
		function GetOther(val)
		{
			var splitVal = val.split("_");
			var other = "None";
			for(var i=2; i < splitVal.length; i++)
			{
				if(i==2)
				{
					other = "";
					other = splitVal[i].substring(1,splitVal[i].length);
				}
				else
					other = other + "_" + splitVal[i];
			}
			return other;
		}
		function GetOffset(val)
		{
			var splitVal = val.split("_");
			var table    = GetTable(splitVal[0]);
			var offset   = 0;
			var segFlag  = false;
			if (splitVal.length >= 3)
			{
				for(var i = 0; i < table.rows.length; i++)
				{
					var rowId = table.rows[i].id;
					if (rowId != null && rowId != "")
					{
						var srId = rowId.split("_");
						if (rowId == val)
							segFlag = true;
						else if (segFlag && splitVal.length >= srId.length)
							return offset;
						
						if(srId.length >= 3 && srId[0] == splitVal[0] && srId[2] == splitVal[2] && segFlag)
						{
							if ((table.id == "tblTs" && srId[1] == splitVal[1]) || (table.id == "tblMap" && srId[3] == splitVal[3]))
								offset++;
						}
					}
				}
				return offset;
			}
			if (splitVal.length == 2 && table.id == "tblMap")
			{
				var area = GetArea(val);
				for(var i = 0; i < table.rows.length; i++)
				{
					var rowId = table.rows[i].id;
					if (rowId != null && rowId != "")
					{
						var srId    = rowId.split("_");
						var t_area  = GetArea(rowId);
						if(t_area == area)
							offset++;
					}
				}
			}
			if (offset == 0)
				offset = 1;
			return offset;
		}
		function GetTable(prefix)
		{
			if (prefix == "tsrow")
				return eval("tblTs");
			if (prefix == "maprow")
				return eval("tblMap");	
			if (prefix == "tbrow")
				return eval("tblTb");
			return null;
		}
		function MoveRowsIdDown(fromRowId, offset, offsetMap)//
		{
			var index      = GetIndex(fromRowId);
			var area       = GetArea(fromRowId);
			var table      = document.getElementById("tblMap");
			var tableIndex = 0;
			for(var i = table.rows.length - 1; i >= 0; i--)
			{
				var rowId = table.rows[i].id;
				if(fromRowId == rowId)
					tableIndex = i + offsetMap;
				if (rowId != null && rowId != "")
				{
					var t_index = GetIndex(rowId);
					var t_area  = GetArea(rowId);
					var t_other = GetOther(rowId);
					if ((t_area != "U") && (area == t_area) && (index != -1) && (t_index != -1) && (index + offsetMap <= t_index) && (t_other != "None"))
						SetNewId(table, table.rows[i], i, offset);
				}
			}
			return tableIndex;
		}
		function SetNewId(table, row, index, offset)
		{
			var t_index	  = GetIndex(row.id);
			var t_area	  = GetArea(row.id);
			var t_other   = GetOther(row.id);
			var new_index = parseInt(t_index) + offset;
			var new_id    = "maprow_" + new_index + "_" + t_area + t_other;
    		var val          = "";
			if (new_id.length > 4)
	    	    val          = row.cells[1].children[0].value;
			table.deleteRow(index);
			return CreateMapRow(new_id, index, val);
		}
		function SetActiveMenu(id) {
            $.ajax({
                type: "POST",
                url: "../WebDefault.aspx/setActiveMenu",
                data: '{id: "' + id + '" }',
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(response) { },
                failure: function(response) {
                }
            });
            }
    </script>

</head>
<body onload="GetPrevMap()">
    <form id="MapFileMaint" method="post" runat="server">
    <%--<nav class="navbar navbar-inverse navbar-fixed-top" role="navigation">
         <div class="navbar-header">
            <a href="home" class="logo"><img src="<%= Page.ResolveUrl("~/images/logo.png") %>" alt=""></a>
            <a class="navbar-brand navbar-toggle" href="#menu-toggle" id="menu-toggle">
            <span class="icon-bar"></span>
            <span class="icon-bar"></span>
            <span class="icon-bar"></span>
            </a>
            <a href="contactus" class="button_contact"><i aria-hidden="true" class="fa fa-envelope"></i>Contact Us</a>
         </div>
      </nav>--%>
    <div id="wrapper">
        <!-- Sidebar -->
        <%--<div id="sidebar-wrapper">
            <ul class="gw-nav gw-nav-list">
                <li class="init-un-active"><a href="home"><span class="gw-menu-text"><i>
                    <img src="<%= Page.ResolveUrl("~/images/home.png") %>" alt="Home" /></i>Dashboard</span>
                </a></li>
                <li id="EDI" onclick="SetActiveMenu(this.id)" class="init-arrow-down" runat="server">
                    <a runat="server" id="lnkEDI" href="javascript:void(0)"><span class="gw-menu-text"><i>
                        <img src="<%= Page.ResolveUrl("~/images/edi.png") %>" alt="EDI" /></i>EDI</span>
                    </a>
                    <ul class="gw-submenu" runat="server" id="ulEDI">
                        <li><a href="parameters"><i aria-hidden="true" class="fa fa-caret-right"></i>EDI System
                            Setup</a> </li>
                        <li class="active"><a href="tplist"><i aria-hidden="true" class="fa fa-caret-right">
                        </i>Trading Partner</a> </li>
                        <li><a href="inbound"><i aria-hidden="true" class="fa fa-caret-right"></i>Processing</a>
                        </li>
                        <li><a href="transset"><i aria-hidden="true" class="fa fa-caret-right"></i>Dictionary
                            Maintenance</a> </li>
                        <li><a href="asn"><i aria-hidden="true" class="fa fa-caret-right"></i>ASN Maintenance</a>
                        </li>
                        <li><a href="purgeedi"><i aria-hidden="true" class="fa fa-caret-right"></i>Document
                            Manager</a> </li>
                        <li><a href="setupcomm"><i aria-hidden="true" class="fa fa-caret-right"></i>Communications</a>
                        </li>
                    </ul>
                </li>
                <li id="VR" onclick="SetActiveMenu(this.id)" class="init-arrow-down"><a href="javascript:void(0)">
                    <span class="gw-menu-text"><i>
                        <img src="<%= Page.ResolveUrl("~/images/vendor.png") %>" alt="Vendor Release" /></i>Vendor
                        Release</span></a>
                    <ul class="gw-submenu">
                        <li><a href="vendoroutbound"><i aria-hidden="true" class="fa fa-caret-right"></i>Vendor
                            EDI Process</a> </li>
                    </ul>
                </li>
                <li><a href="errorlog"><i aria-hidden="true" class="fa fa-exclamation-triangle fa-error-log">
                </i>Error Log&nbsp;<asp:Label ID="lblErrorCount" runat="server"></asp:Label></a></li>
            </ul>
        </div>--%>
        <!-- /#sidebar-wrapper -->
        <!-- Page Content -->
        <div id="page-content-wrapper">
            <div class="page_heading page_heading_new" style="margin-left:0px;width:99%;padding:0px;">
                <h1 id="headerTitle" runat="server">
                </h1>
            </div>
        </div>
        <div class="main_content" style="background-color:White;">
            <div class="content_box atw-p0 content_box_new" style="margin-left:-5px;margin-top:20px;height:100%;">
                <div>
                    <!-- Nav tabs -->
                    <ul class="nav nav-tabs erp_tabs" role="tablist">
                        <li><a href="frmTradingPartnerList.aspx">General</a></li>
                        <li><a href="frmmapfilemaintxml.aspx">Inbound Map</a></li>
                        <li class="active"><a href="frmmapfilemaintout.aspx">Outbound Map</a></li>
                        <li><a href="frmcontactinfo.aspx">Contact Info</a></li>
                        <li><a href="frmspecialfields.aspx">Special Fields</a></li>
                    </ul>
                    <div class="tab-content erp_tab_content">
                        <!--Outbound Map-->
                        <div id="outbound_map">
                            <div class="col-md-12">
                                <asp:ImageButton ID="btnSave" AlternateText="Save" runat="server" ImageUrl="~/images/save.png">
                                </asp:ImageButton>
                                <asp:ImageButton ID="btnClear" runat="server" CausesValidation="false" ImageUrl="~/images/clear.png">
                                </asp:ImageButton>
                                <asp:ImageButton ID="btnDelete" runat="server" CausesValidation="false" ImageUrl="~/images/delete.png">
                                </asp:ImageButton>
                                <asp:Button ID="btnCopyMap" runat="server" Text="Copy Map" CssClass="btn map_btn_small"
                                    OnClick="btnCopyMap_Click" CausesValidation="False" Style="margin-top: -20px;">
                                </asp:Button>
                                <a id="lnkPrint" class="btn btn-print print_rgt_btn" href="../FormReport.aspx?Om">Print</a>
                                <button id="btnToTop" title="Go to top" class="btn-top">
                                    <i class="fa fa-chevron-up"></i>
                                </button>
                            </div>
                            <div class="clearfix">
                            </div>
                            <hr class="hrmrg" />
                            <form class="form-horizontal">
                            <div class="col-sm-4">
                                <div class="form-group">
                                    <label class="col-lg-4 control-label r_label" for="server">
                                        Trading Partner<span class="asterisk">*</span></label>
                                    <div class="col-lg-6">
                                        <asp:DropDownList ID="TpId" runat="server" CssClass="dropdown" AutoPostBack="True"
                                            OnSelectedIndexChanged="TpId_SelectedIndexChanged">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfvTradingPartner" runat="server" ControlToValidate="TpId" ErrorMessage="Trading Partner is required" InitialValue="-Select One-" Display="Dynamic"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                            </div>
                            <div class="col-sm-4">
                                <div class="form-group">
                                    <label class="col-lg-4 control-label r_label" for="server">
                                        Version No<span class="asterisk">*</span></label>
                                    <div class="col-lg-6">
                                        <asp:DropDownList ID="VersionNo" runat="server" CssClass="dropdown" AutoPostBack="True"
                                            OnSelectedIndexChanged="VersionNo_SelectedIndexChanged">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfvVersionNo" runat="server" ControlToValidate="VersionNo"
                                            ErrorMessage="Version No is required" InitialValue="-Select One-" Display="Dynamic"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                            </div>
                            <div class="col-sm-4">
                                <div class="form-group">
                                    <label class="col-lg-4 control-label r_label" for="server">
                                        Trans Set Id<span class="asterisk">*</span></label>
                                    <div class="col-lg-6">
                                        <asp:DropDownList ID="TransSetId" runat="server" CssClass="dropdown" AutoPostBack="True"
                                            OnSelectedIndexChanged="TransSetId_SelectedIndexChanged">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfvTransSetId" runat="server" ControlToValidate="TransSetId"
                                            ErrorMessage="Trans Set Id is required" InitialValue="-Select One-" Display="Dynamic"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                            </div>
                            <div class="clearfix">
                            </div>
                            <div class="col-sm-4">
                                <div class="form-group">
                                    <label class="col-lg-4 control-label r_label" for="server">
                                        Map Lookup</label>
                                    <div class="col-lg-6">
                                        <asp:DropDownList ID="MapLookup" runat="server" AutoPostBack="True" CssClass="dropdown"
                                            OnSelectedIndexChanged="MapLookup_SelectedIndexChanged">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                            <div class="col-sm-4">
                                <div class="form-group">
                                    <label class="col-lg-4 control-label r_label" for="server">
                                        Group Version Id</label>
                                    <div class="col-lg-6">
                                        <asp:TextBox ID="GroupVerId" runat="server" CssClass="form-control" MaxLength="12"></asp:TextBox></TD>
                                    </div>
                                </div>
                            </div>
                            <div class="col-sm-4">
                                <div class="form-group">
                                    <label class="col-lg-4 control-label r_label" for="server">
                                        Functional Id Code</label>
                                    <div class="col-lg-6">
                                        <asp:TextBox ID="FuncIdCode" runat="server" CssClass="form-control" MaxLength="2"
                                            ReadOnly="True"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            </form>
                            <div class="col-md-4 col-xs-12">
                                <asp:Table ID="tblTs" runat="server" CssClass="table" BorderStyle="Solid" EnableViewState="False">
                                </asp:Table>
                            </div>
                            <div class="col-md-4">
                                <input id="maprowHdn" type="hidden" name="maprowHdn" runat="server">
                                <asp:Table ID="tblMap" runat="server" CssClass="table" EnableViewState="False">
                                </asp:Table>
                            </div>
                            <div class="col-md-4 pull-right col-xs-12">
                                <asp:Table ID="tblTb" runat="server" CssClass="table" EnableViewState="False">
                                </asp:Table>
                            </div>
                            <div class="clearfix">
                            </div>
                            <div class="clearfix">
                            </div>
                        </div>
                        <!--Outbound Map-->
                    </div>
                </div>
            </div>
        </div>
        <%--<footer>© 2016 . All rights reserved. </footer>--%>
        <!-- /#page-content-wrapper -->
    </div>
    <!-- /#wrapper -->
    <!-- Bootstrap core JavaScript
         ================================================== -->
    <!-- Placed at the end of the document so the pages load faster -->
    <!-- Just for debugging purposes. Don't actually copy these 2 lines! -->
    <!--[if lt IE 9]><script src="js/ie8-responsive-file-warning.js"></script><![endif]-->

    <script type="text/javascript" src="<%= Page.ResolveUrl("~/js/ie-emulation-modes-warning.js")%>"></script>

    <!-- HTML5 shim and Respond.js for IE8 support of HTML5 elements and media queries -->
    <!--[if lt IE 9]>
      <script src="https://oss.maxcdn.com/html5shiv/3.7.2/html5shiv.min.js"></script>
      <script src="https://oss.maxcdn.com/respond/1.4.2/respond.min.js"></script>
      <![endif]-->

    <script type="text/javascript" src="<%= Page.ResolveUrl("~/js/jquery-2.2.3.min.js")%>"></script>

    <script type="text/javascript">        window.jQuery || document.write('<script src="<%= Page.ResolveUrl("~/js/jquery.min.js")%>"><\/script>')</script>

    <script type="text/javascript" src="<%= Page.ResolveUrl("~/js/bootstrap.min.js")%>"></script>

    <script type="text/javascript" src="<%= Page.ResolveUrl("~/js/menu.js")%>"></script>

    <!-- IE10 viewport hack for Surface/desktop Windows 8 bug -->

    <script type="text/javascript" src="<%= Page.ResolveUrl("~/js/comman.js")%>"></script>

    <script type="text/javascript">

        $(document).ready(function() {

            //set active menu
            setTimeout(function() {
                var id = '<%=Session["ActiveMenuId"] %>';
                //$('.gw-submenu').hide();
                var ActiveMenu = '<%= Session["MainMenu"]%>';
                $('#' + id).removeClass('arrow-down');
                $('#' + id).addClass('arrow-up active');
                $('#' + id).find('.gw-submenu').show();
                $("#VR").find(".gw-submenu").hide();
            }, 1000);

        });
    </script>

    </form>
</body>
</html>
