<%@ Page Language="C#" AutoEventWireup="true" CodeFile="frmmapfilemaintxml.aspx.cs"
    MaintainScrollPositionOnPostback="true" Inherits="FrontOffice.Edi.frmmapfilemaintxml" %>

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
        function OnClickElem() {
            var row = GetEventRow();
            var tsVal = document.getElementById("tsrowHdn");
            var tbVal = document.getElementById("tbrowHdn");

            if (row.id.split("_")[1].length > 1) {
                UnselectRows();
                tbVal.value = row.id;
            }
            else {
                BuildPosition(row);
                if (tsVal != null && tsVal.value != "") {
                    var prow = document.all[tsVal.value];
                    if (prow != null)
                        SetCellsBgColor(prow, "");
                }
                tsVal.value = row.id;
            }

            SetCellsBgColor(row, "select");
            if (tbVal.value != null && tbVal.value != "" && tsVal.value != null && tsVal.value != "") {
                document.getElementById("tblSelect").style.visibility = "Visible";

                var seg = tsVal.value.split("_")[2];
                var lqlf = document.getElementById("lblQlf");
                var tqlf = document.getElementById("txtQlf");
                if (seg == "N2" || seg == "N3" || seg == "N4" || seg == "PER" || ((seg == "QTY" || seg == "DTM") && ("<% = IntchgHdrType %>" == "UNB"))) {
                    lqlf.style.visibility = "Visible";
                    tqlf.style.visibility = "Visible";
                }
                else {
                    lqlf.style.visibility = "hidden";
                    tqlf.style.visibility = "hidden";
                }
            }
        }
        function BuildPosition(row) {
            var pos = document.getElementById("ddlPosition");
            var subpos = document.getElementById("ddlSubPos");
            var val = document.getElementById("txtValue");
            var btn = document.getElementById("Add");
            var splitrow = row.id.split("_");

            InitAll(splitrow[2]);
            ClearAll();

            var rowSeg = splitrow[0] + "_" + splitrow[1] + "_" + splitrow[2];
            var rowPos = splitrow[splitrow.length - 1];
            var type = GetRowType(row);

            var table = document.all["tblEdit"];
            for (var i = 0; i < table.rows.length; i++) {
                var trow = table.rows[i];
                if (trow.id != null && trow.id != "") {
                    var s = trow.id.split("_");
                    if (s.length == 4)
                        BuildPositionOpt(pos, rowSeg, rowPos, type, s[0] + "_" + s[1] + "_" + s[2], s[3], GetRowType(trow));
                }
            }
            if (pos.options.length == 0) {
                DisableControl(pos);
                if (type != "ID") {
                    DisableControl(val);
                    btn.removeAttribute("disabled");
                }
                else
                    btn.setAttribute("disabled", "disabled");
            }
            DisableControl(subpos);
        }
        function InitAll(seg) {
            document.getElementById("Add").removeAttribute("disabled");
            EnableControl(document.getElementById("ddlPosition"));
            EnableControl(document.getElementById("ddlSubPos"));
            EnableControl(document.getElementById("txtValue"));

            if ("<% = IntchgHdrType %>" != "UNB") {
                document.getElementById("lblSubPos").style.visibility = "hidden";
                document.getElementById("ddlSubPos").style.visibility = "hidden";
            }

            if (seg == "N2" || seg == "N3" || seg == "N4" || seg == "PER")
                document.getElementById("lblQlf").innerText = "Primary N1 Qlf";
            else if (seg == "QTY" && "<% = IntchgHdrType %>" == "UNB")
                document.getElementById("lblQlf").innerText = "Primary SCC Qlf";
            else if (seg == "DTM" && "<% = IntchgHdrType %>" == "UNB")
                document.getElementById("lblQlf").innerText = "Primary QTY Qlf";
            else
                document.getElementById("lblQlf").innerText = "";
        }
        //*********************************************************************************
        function ClearAll() {
            document.getElementById("txtValue").value = "";
            ClearDropDown("ddlPosition");
            ClearDropDown("ddlSubPos");
            document.getElementById("txtQlf").value = "";
        }
        function ClearDropDown(ddlName) {
            var ddl = document.getElementById(ddlName);
            if (ddl != null) {
                while (0 < ddl.options.length)
                    ddl.options[0] = null;
            }
        }
        //*********************************************************************************
        function DisableControl(cntrl) {
            cntrl.setAttribute("disabled", "disabled");
            cntrl.style.backgroundColor = "#C6D7EC";
        }
        function EnableControl(cntrl) {
            cntrl.removeAttribute("disabled");
            cntrl.style.backgroundColor = "white";
        }
        function UnselectRows() {
            table = document.getElementById("tblTables");
            for (var i = 0; i < table.rows.length; i++) {
                var row = table.rows[i];
                if (row.id != null)
                    SetCellsBgColor(row, "");
            }
        }
        function SetCellsBgColor(row, clr) {
            for (var c = 0; c < row.cells.length; c++)
                row.cells[c].className = clr;
        }
        function OnChangePos() {
            var subpos = document.getElementById("ddlSubPos");
            ClearDropDown("ddlSubPos");
            DisableControl(subpos);
            var btn = document.getElementById("Add");
            btn.setAttribute("disabled", "disabled");

            if ("<%= IntchgHdrType %>" == "UNB") {
                var pos = document.getElementById("ddlPosition");
                if (pos.value != "") {
                    var row = SelectedTableRow("tsrowHdn");
                    var rowId = row.id;
                    var splitId = rowId.split("_");
                    var type = GetRowType(row);

                    var rowRefId = "";
                    for (var i = 0; i < 4; i++) {
                        if (i == 0)
                            rowRefId += splitId[i];
                        else if (i == 3)
                            rowRefId = rowRefId + "_" + pos.value;
                        else
                            rowRefId = rowRefId + "_" + splitId[i];
                    }
                    var splitRefId = rowRefId.split("_");
                    var rowRef = document.getElementById(rowRefId);

                    if (rowRef != null) {
                        var typeRef = GetRowType(rowRef);
                        if (typeRef != "ID") {
                            var table = document.all["tblEdit"];
                            for (var i = 0; i < table.rows.length; i++) {
                                var trow = table.rows[i];
                                if (trow.id == null || trow.id == "") {
                                    var irow = GetRow(trow);
                                    if (irow != null && irow.id != null && irow.id != "" && irow.id.split("_")[1].length == 1) {
                                        var s = irow.id.split("_");
                                        BuildPositionOpt(subpos, rowRefId, "-1", typeRef, s[0] + "_" + s[1] + "_" + s[2] + "_" + s[3], s[4], GetRowType(irow));
                                    }
                                }
                            }
                            EnableControl(subpos);
                        }
                    }
                }
            }
            OnChange();
        }
        function OnChange() {
            var pos = document.getElementById("ddlPosition");
            var subpos = document.getElementById("ddlSubPos");
            var val = document.getElementById("txtValue");
            var btn = document.getElementById("Add");
            var posVal = pos.value;
            var subposVal = subpos.value;
            var valVal = RemoveSpaces(val.value);

            var posFlag = false;
            var subposFlag = false;
            var valFlag = false;

            if (posVal != "" || pos.disabled == true)
                posFlag = true;
            if (subposVal != "" || subpos.disabled == true)
                subposFlag = true;
            if (valVal != "" || val.disabled == true)
                valFlag = true;

            if ((posFlag == true && subposFlag == true && valFlag == true) || (posFlag == false && valFlag == false))
                btn.removeAttribute("disabled");
            else
                btn.setAttribute("disabled", "disabled");

        }
        function RemoveSpaces(str) {
            var retStr = "";
            if (str != null) {
                var strSplit = str.split(" ");
                for (var i = 0; i < strSplit.length; i++) {
                    if (strSplit[i] != "")
                        retStr += strSplit[i];
                }
            }
            return retStr;
        }
        function FormatString(txt) {
            txt.value = RemoveSpaces(txt.value.toUpperCase());
        }
        function DeleteRow(btn) {
            var row = btn.parentElement.parentElement;
            var table = btn.parentElement.parentElement.parentElement;
            for (var i = 0; i < table.rows.length; i++) {
                if (row == table.rows[i]) {
                    var colName = row.cells[1].children[0].value;

                    table.deleteRow(i);

                    var tedit = document.getElementById("tblEdit");
                    if (!CheckIfExist(tedit, colName)) {
                        var trow = FindTableRow(colName)
                        CheckTableRow(trow, false);
                    }
                    return;
                }
            }
        }
        function CheckIfExist(table, colName) {
            for (var r = 0; r < table.rows.length; r++) {
                var row = table.rows[r];
                for (var c = 0; c < row.cells.length; c++) {
                    var cell = row.cells[c];
                    for (var k = 0; k < cell.children.length; k++) {
                        var crl = cell.children[k];
                        if (crl.tagName == "table" || crl.tagName == "TABLE") {
                            if (CheckIfExist(crl, colName))
                                return true;
                        }
                        else {
                            if (crl.id != null) {
                                var cSplit = crl.id.split("_");
                                if (cSplit[0] == "tsrow" && cSplit.length > 2 && cSplit[cSplit.length - 1] == "0" && crl.value == colName)
                                    return true;
                            }
                        }
                    }
                }
            }
            return false;
        }
        function FindTableRow(colName) {
            table = document.getElementById("tblTables");
            for (var r = 0; r < table.rows.length; r++) {
                var row = table.rows[r];
                var cell = row.cells[1];
                if (cell.innerHTML == colName)
                    return row;
            }
            return null;
        }
        //*************************************************************
        function SelectedTableRow(rowHdn) {
            var rowId = document.getElementById(rowHdn).value;
            var row = document.getElementById(rowId);
            return row;
        }
        function GetRowType(row) {
            return row.cells[2].innerHTML;
        }
        //*************************************************************
        function CheckTableRow(row, flag) {
            if (row != null) {
                if (flag == true)
                    row.cells[0].innerHTML = "<img src='/FrontOffice/images/mapcheck.gif' />";
                else
                    row.cells[0].innerHTML = "&nbsp;";
            }
        }
        function AddRow() {
            var sr = document.getElementById("tsrowHdn").value;
            var splitSr = sr.split("_");
            var splitTr = document.getElementById("tbrowHdn").value.split("_");

            var row = SelectedTableRow("tbrowHdn");
            CheckTableRow(row, true);

            var newId = splitSr[0] + "_" + splitSr[2] + "_" + splitSr[3];
            if (splitSr.length == 5)
                newId = newId + "_" + splitSr[4];

            var col = GetColumnName(splitTr);

            var prow = GetParentRow(document.getElementById(sr));

            var table = GetNextRowTable(prow);

            if (table != null)
                InsertRow(table, newId, col);
        }
        function GetColumnName(splitName) {
            var col = splitName[1];
            for (var i = 2; i < splitName.length; i++)
                col += "_" + splitName[i];
            return col;
        }
        function GetParentRow(row) {
            if (row.id.split("_").length == 5) {
                var cntr = row;

                while (cntr == null || cntr.tagName.toUpperCase() != "TABLE")
                    cntr = cntr.parentElement;

                while (cntr == null || cntr.tagName.toUpperCase() != "TR")
                    cntr = cntr.parentElement;

                return cntr;
            }
            else
                return row;
        }
        function GetNextRowTable(crow) {
            var table = document.all["tblEdit"];
            var flag = "N";
            for (var r = 0; r < table.rows.length; r++) {
                var row = table.rows[r];
                if (crow == row)
                    flag = "Y";
                else if (flag == "Y")
                    return row.cells[1].children[0];
            }
            return null;
        }
        function InsertRow(table, newId, col) {
            var numrows = table.rows.length;
            var newIndex = 0;
            if (numrows > 0) {
                var splitRowId = table.rows[numrows - 1].cells[1].children[0].id.split("_");
                newIndex = ++splitRowId[splitRowId.length - 2];
            }

            var newRow = table.insertRow(numrows);
            var newRowId = newId + "_" + newIndex;

            var val = document.getElementById("txtValue").value;
            var pos = document.getElementById("ddlPosition").value;
            var subPos = document.getElementById("ddlSubPos").value;
            var qlf = document.getElementById("txtQlf").value;
            var stl = "' style=width:100%;BORDER-TOP-STYLE:none;BORDER-RIGHT-STYLE:none;BORDER-LEFT-STYLE:none;BORDER-BOTTOM-STYLE:none;background-color:#E4E6F3;font-family:Arial;font-size:9pt readOnly/>";

            (newRow.insertCell()).innerHTML = "<img src='/FrontOffice/images/mapdelete.gif' class=buttons onclick=DeleteRow(this) />";
            (newRow.insertCell()).innerHTML = "<input name='" + newRowId + "_0' id='" + newRowId + "_0' type=text value='" + col + stl;
            (newRow.insertCell()).innerHTML = "<input name='" + newRowId + "_1' id='" + newRowId + "_1' type=text value='" + val + stl;
            (newRow.insertCell()).innerHTML = "<input name='" + newRowId + "_2' id='" + newRowId + "_2' type=text value='" + pos + stl;
            (newRow.insertCell()).innerHTML = "<input name='" + newRowId + "_3' id='" + newRowId + "_3' type=text value='" + subPos + stl;
            (newRow.insertCell()).innerHTML = "<input name='" + newRowId + "_4' id='" + newRowId + "_4' type=text value='" + qlf + stl;
        }
        //------------------------------------------------------------------
        var saveClassName;
        function OnMouseOver() {
            var cntr = GetEventRow();
            saveClassName = cntr.className;
            cntr.className = "over";
        }
        function OnMouseOut() {
            var cntr = GetEventRow();
            cntr.className = saveClassName;
            saveClassName = "";
        }
        function GetEventRow() {
            var cntr = event.srcElement;
            while (cntr == null || cntr.tagName.toUpperCase() != "TR")
                cntr = cntr.parentElement;
            return cntr;
        }
        function GetRow(row) {
            return row.cells[1].children[0].rows[0];
        }
        function GetRowId(row) {
            var childId = row.cells[1].children[0].id.split("_");
            var rowId = childId[0] + childId[1] + childId[2] + childId[3];
            if (childId.length > 5)
                rowId = rowId + childId[4];
            return rowId;
        }
        //---------------------------------------------------------------------
        function BuildPositionOpt(ddl, seg1, pos1, type1, seg2, pos2, type2) {
            if (seg1 == seg2 && type1 != "ID") {
                if (ddl.id == "ddlPosition") {
                    if ("<%= IntchgHdrType %>" == "UNB" || ("<%= IntchgHdrType %>" != "UNB" && pos1 != pos2 && type2 == "ID"))
                        AddOpt(ddl, pos2);

                }
                if (ddl.id == "ddlSubPos") {
                    if (type2 == "ID")
                        AddOpt(ddl, pos2);

                }
            }
        }
        function AddOpt(ddl, val) {
            if (ddl.options.length == 0) {
                newOption = new Option("", "");
                ddl.options[ddl.options.length] = newOption;
            }
            newOption = new Option(val, val);
            ddl.options[ddl.options.length] = newOption;

        }
        //------------------------------------------------------------------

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

<body>
    <form id="Form1" method="post" runat="server" class="form-horizontal">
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
                        <li ]><a href="parameters"><i aria-hidden="true" class="fa fa-caret-right">
                        </i>EDI System Setup</a> </li>
                        <li class="active"><a href="tplist"><i aria-hidden="true" class="fa fa-caret-right"></i>Trading
                            Partner</a> </li>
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
                <h1 id="headerTitle" runat="server"></h1>
            </div>
        </div>
        <div class="main_content" style="background-color:White;">
            <div class="content_box atw-p0 content_box_new" style="margin-left:-5px;margin-top:20px;height:100%;">
                <div>
                    <!-- Nav tabs -->
                    <ul class="nav nav-tabs erp_tabs" role="tablist">
                         <li><a href="frmTradingPartnerList.aspx">General</a></li>
                        <li class="active"><a href="frmmapfilemaintxml.aspx">Inbound Map</a></li>
                        <li><a href="frmmapfilemaintout.aspx">Outbound Map</a></li>
                        <li><a href="frmcontactinfo.aspx">Contact Info</a></li>
                        <li><a href="frmspecialfields.aspx">Special Fields</a></li>
                    </ul>
                    <div class="tab-content erp_tab_content">
                        <!--Inbound Map-->
                        <div id="inbound_map">
                            <div class="col-md-12">
                                <asp:ImageButton ID="btnSave" AlternateText="Save" runat="server" ImageUrl="~/images/save.png">
                                </asp:ImageButton>
                                <asp:ImageButton ID="btnClear" runat="server" CausesValidation="false" ImageUrl="~/images/clear.png">
                                </asp:ImageButton>
                                <asp:ImageButton ID="btnDelete" runat="server" CausesValidation="false" ImageUrl="~/images/delete.png">
                                </asp:ImageButton>
                                <asp:Button ID="btnCopyMap" runat="server" Text="Copy Map" CssClass="btn map_btn_small"
                                    OnClick="btnCopyMap_Click" CausesValidation="False" style="margin-top: -20px;"></asp:Button>
                                <a id="lnkPrint" class="btn btn-print print_rgt_btn" href="../FormReport.aspx?Im">Print</a>
  <button id="btnToTop" title="Go to top" class="btn-top"><i class="fa fa-chevron-up"></i></button>
                            </div>
                            <div class="clearfix">
                            </div>
                            <hr class="hrmrg"/>
                            <form class="form-horizontal">
                            <div class="col-sm-offset-2 col-sm-4">
                                <div class="form-group">
                                    <label class="col-lg-5 control-label" for="server">
                                        Trading Partner<span class="asterisk">*</span></label>
                                    <div class="col-lg-7">
                                        <asp:DropDownList ID="TpId" runat="server" CssClass="dropdown" AutoPostBack="True"
                                            OnSelectedIndexChanged="TpId_SelectedIndexChanged">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfvTradingPartner" runat="server"
                                            ControlToValidate="TpId" ErrorMessage="Trading Partner is required" InitialValue="-Select One-" Display="Dynamic"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                            </div>
                            <div class="col-sm-4">
                                <div class="form-group">
                                    <label class="col-lg-5 control-label" for="db">
                                        Version No<span class="asterisk">*</span></label>
                                    <div class="col-lg-7">
                                        <asp:DropDownList ID="VersionNo" runat="server" CssClass="dropdown" AutoPostBack="True"
                                            OnSelectedIndexChanged="VersionNo_SelectedIndexChanged">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfvVersionNo" runat="server" ControlToValidate="VersionNo"
                                            ErrorMessage="Version No is required" InitialValue="-Select One-" Display="Dynamic"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                            </div>
                            <div class="clearfix">
                            </div>
                            <div class="col-sm-offset-2 col-sm-4">
                                <div class="form-group">
                                    <label class="col-lg-5 control-label" for="server">
                                        Map Lookup</label>
                                    <div class="col-lg-7">
                                        <asp:DropDownList ID="MapLookup" runat="server" AutoPostBack="True" CssClass="dropdown"
                                            OnSelectedIndexChanged="MapLookup_SelectedIndexChanged">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                            <div class="col-sm-4">
                                <div class="form-group">
                                    <label class="col-lg-5 control-label" for="db">
                                        Trans Set Id<span class="asterisk">*</span></label>
                                    <div class="col-lg-7">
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
                            </form>
                            <div class="col-md-4 col-xs-12">
                                <asp:Table ID="tblEdit" runat="server" CssClass="table" EnableViewState="False">
                                </asp:Table>
                            </div>
                            <div class="col-md-4">
                                <input id="tsrowHdn" type="hidden" name="tsrowHdn" runat="server">
                                <input id="tbrowHdn" type="hidden" name="tbrowHdn" runat="server">
                                <table class="mapbuttonpanel" id="tblSelect" style="visibility: hidden;">
                                    <tr>
                                        <td align="center">
                                            &nbsp;
                                        </td>
                                        <td align="center">
                                        </td>
                                        <td align="center">
                                        </td>
                                        <td align="center">
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="center">
                                            <asp:Label ID="lblPosition" runat="server" CssClass="labels">Elem Pos</asp:Label>
                                        </td>
                                        <td align="center">
                                            <select class="textbox" id="ddlPosition" style="width: 50px" onchange="OnChangePos()">
                                                <option selected></option>
                                            </select>
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="Label6" runat="server" CssClass="labels">Qualf</asp:Label>
                                        </td>
                                        <td align="center">
                                            <input class="textbox" id="txtValue" onkeyup="OnChange()" style="width: 30px" type="text"
                                                onchange="FormatString(this)" size="20">
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="center">
                                            <div class="labels" id="lblSubPos" style="display: inline; width: 70px; height: 15px">
                                                Sub Pos</div>
                                        </td>
                                        <td align="center">
                                            <select class="textbox" id="ddlSubPos" style="width: 50px" onchange="OnChange()"
                                                name="Select2">
                                                <option selected></option>
                                            </select>
                                        </td>
                                        <td align="center">
                                        </td>
                                        <td align="center">
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="center" colspan="2">
                                            <div class="labels" id="lblQlf" style="display: inline; width: 100%; height: 15px">
                                            </div>
                                        </td>
                                        <td align="center">
                                            <input class="textbox" id="txtQlf" style="width: 40px" type="text" maxlength="4"
                                                onchange="FormatString(this)" size="20">
                                        </td>
                                        <td align="center">
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="height: 30px" align="center" colspan="4">
                                            <input class="btn btn-print" id="Add" onclick="AddRow()" type="button" size="20"
                                                value="Add">
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="center" colspan="2">
                                            &nbsp;
                                        </td>
                                        <td align="center">
                                        </td>
                                        <td align="center">
                                        </td>
                                    </tr>
                                </table>
                            </div>
                            <div class="col-md-4 pull-right col-xs-12">
                                <asp:Table ID="tblTables" runat="server" CssClass="table" EnableViewState="False">
                                </asp:Table>
                            </div>
                            <div class="clearfix">
                            </div>
                            <div class="clearfix">
                            </div>
                        </div>
                        <!--Inbound Map-->
                    </div>
                </div>
            </div>
        </div>
<%--        <footer>© 2016 . All rights reserved. </footer>--%>
        <!-- /#page-content-wrapper -->
    </div>
    <!-- /#wrapper -->
        <!-- Bootstrap core JavaScript
         ================================================== -->
        <!-- Placed at the end of the document so the pages load faster -->
        <!-- Just for debugging purposes. Don't actually copy these 2 lines! -->
        <!--[if lt IE 9]><script src="../js/ie8-responsive-file-warning.js"></script><![endif]-->
        
		<script type="text/javascript" src="<%= Page.ResolveUrl("~/js/ie-emulation-modes-warning.js")%>"></script>

        <!-- HTML5 shim and Respond.js for IE8 support of HTML5 elements and media queries -->
        <!--[if lt IE 9]>
      <script src="../https://oss.maxcdn.com/html5shiv/3.7.2/html5shiv.min.js"></script>
      <script src="../https://oss.maxcdn.com/respond/1.4.2/respond.min.js"></script>
      <![endif]-->

		<script type="text/javascript" src="<%= Page.ResolveUrl("~/js/jquery-2.2.3.min.js")%>"></script>

        <script type="text/javascript">            window.jQuery || document.write('<script src="<%= Page.ResolveUrl("~/js/jquery.min.js")%>"><\/script>')</script>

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
