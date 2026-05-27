<%@ Page Language="C#" AutoEventWireup="true" CodeFile="frmasnmaintenance.aspx.cs"
    Inherits="FrontOffice.Edi.frmasnmaintenance" MaintainScrollPositionOnPostback="true" culture="auto" meta:resourcekey="PageResource1" uiculture="auto" %>

<%@ Register TagPrefix="ami" Namespace="AMI.Parts" Assembly="AMI.Parts" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<script runat="server">

    protected void btnSave_Click1(object sender, ImageClickEventArgs e)
    {

    }
</script>

<html xmlns="http://www.w3.org/1999/xhtml" style="background-color:White;">
<head id="Head1" runat="server">
    <meta http-equiv="X-UA-Compatible" content="IE=edge" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <!-- The above 3 meta tags *must* come first in the head; any other head content must come *after* these tags -->
    <meta name="description" content="" />
    <meta name="author" content="" />
    <link rel="icon" href="../favicon.ico" />
    <title>AMI AutoAgent ERP</title>
    <link rel="stylesheet" href="<%= Page.ResolveUrl("~/css/style.css") %>" type="text/css" />
    <link rel="stylesheet" href="<%= Page.ResolveUrl("~/css/custum.css") %>" type="text/css" />
    <link rel="stylesheet" href="<%= Page.ResolveUrl("~/css/datepicker.css") %>" type="text/css" />

    <script type="text/javascript" src="<%= Page.ResolveUrl("~/JScript/OrigDateTextBox.js")%>"></script>

    <script language="javascript" type="text/javascript">

        function PremChange() {
            premTrans = document.all["PremiumTrans"];
            code = document.all["AetcCode"];
            num = document.all["AetcNum"];

            if (premTrans.checked) {
                code.disabled = false;
                code.style.backgroundColor = "white";
                num.disabled = false;
                num.style.backgroundColor = "white";
            }
            else {
                code.disabled = true;
                code.style.backgroundColor = "#eee";
                num.disabled = true;
                num.style.backgroundColor = "#eee";
            }
        }

        function EngChange(eng) {
            var row = eng.parentElement.parentElement.parentElement.parentElement.parentElement.parentElement;
            var part = row.cells[2].children[0];
            var partSplit = part.value.split("|");
            var partEng = (partSplit.length > 1) ? partSplit[1] : "";
            var engVal = removeSpaces(eng.value);
            if (engVal.length > 0 && partEng != engVal) {
                window.alert("Engineering Change Mismatch Occurred!");
            }
        }

        function OnChangeValidate(ctrl, vals, msg) {
            var ctrlVal = removeSpaces(ctrl.value);
            var valsSplit = vals.split("|");
            if (ctrlVal.length > 0) {

                for (var i = 0; i < valsSplit.length; i++) {
                    if (ctrlVal == valsSplit[i])
                        return;
                }
                window.alert(msg);
            }
        }

        function SetActiveMenu(id) {
            $.ajax({
                type: "POST",
                url: "WebDefault.aspx/setActiveMenu",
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
<body onload="PremChange()">
    <form id="form1" runat="server" class="form-horizontal">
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
                        <li><a href="tradingpartners"><i aria-hidden="true" class="fa fa-caret-right"></i>Trading
                            Partner</a> </li>
                        <li><a href="inbound"><i aria-hidden="true" class="fa fa-caret-right"></i>Processing</a>
                        </li>
                        <li><a href="transset"><i aria-hidden="true" class="fa fa-caret-right"></i>Dictionary
                            Maintenance</a> </li>
                        <li class="active"><a href="asn"><i aria-hidden="true" class="fa fa-caret-right"></i>
                            ASN Maintenance</a> </li>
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
                        <li class="active"><a href="frmasnmaintenance.aspx">ASN</a></li>
                        <li><a href="frminventoryadvicemaintenance.aspx">Inventory Advice</a></li>
                        <li><a href="frmshipto.aspx">Ship TO</a></li>
                        <li><a href="frmasnserial.aspx">Serial</a></li>
                        <li><a href="frmmfgsourcemaint.aspx">T.P.Sources</a></li>
                        <li><a href="frmheatmaster.aspx">Heat Master</a></li>
                    </ul>
                    <div runat="server" id="tblMain" class="tab-content erp_tab_content">
                        <div role="tabpanel" class="tab-pane fade in active" id="transsets">
                            <div class="col-md-12 atw-cta">
                                <asp:Label ID="LabelCount" runat="server" CssClass="control-label" BorderStyle="None"
                                    EnableViewState="False" Visible="False" 
                                    meta:resourcekey="LabelCountResource1"></asp:Label>&nbsp;
                                <asp:Button CssClass="btn btn-print" ID="btnImport" OnClick="btnImport_Click" runat="server"
                                    CausesValidation="False" Text="Import" EnableViewState="False" Visible="False"
                                    Enabled="False" meta:resourcekey="btnImportResource1"></asp:Button>
                                <asp:ImageButton ID="btnSave" runat="server" ImageUrl="../images/save.png" 
                                    onclick="btnSave_Click" meta:resourcekey="btnSaveResource1"></asp:ImageButton>
                                <asp:ImageButton ID="btnClear" runat="server" CausesValidation="False" 
                                    ImageUrl="../images/clear.png" meta:resourcekey="btnClearResource1">
                                </asp:ImageButton>
                                <asp:ImageButton ID="btnDelete" runat="server" CausesValidation="False" 
                                    ImageUrl="../images/delete.png" meta:resourcekey="btnDeleteResource1">
                                </asp:ImageButton>
                                <a class="btn btn-print print_rgt_btn" id="lnkPrint" href="../FormReport.aspx?As">Print</a>
                                <button id="btnToTop" title="Go to top" class="btn-top">
                                    <i class="fa fa-chevron-up"></i>
                                </button>
                            </div>
                            <div class="clearfix">
                            </div>
                            <hr class="hrmrg" />
                            <div class="col-sm-4">
                                <div class="form-group">
                                    <label class="col-xs-12 control-label" for="server">
                                        Shipper Num<span class="asterisk">*</span></label>
                                    <div class="col-xs-7">
                                        <asp:TextBox ID="ShipperNum" runat="server" CssClass="form-control" MaxLength="9"
                                            AutoPostBack="True" OnTextChanged="ShipperNum_TextChanged" 
                                            meta:resourcekey="ShipperNumResource1"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfvShipperNum" runat="server" 
                                            Display="Dynamic" ControlToValidate="ShipperNum"
                                            ErrorMessage="Shipper Num is required" 
                                            meta:resourcekey="rfvShipperNumResource1"></asp:RequiredFieldValidator><asp:CompareValidator
                                                ID="cvShipperNum" runat="server" Display="Dynamic" ControlToValidate="ShipperNum"
                                                ErrorMessage="Shipper Num must be number" Operator="DataTypeCheck" 
                                            Type="Integer" meta:resourcekey="cvShipperNumResource1"></asp:CompareValidator>
                                    </div>
                                    <div class="col-xs-3 amidivpadd0">
                                        <ami:Lookup ID="lkpShipperNum" CssClass="search_icon_content" runat="server" ImageUrl="../images/search.png"
                                            LkTopOffset="88px" LookUpPostBack="True" LkWidth="550px" ControlId="ShipperNum"
                                            LkSql="Current: select * from OSI50000;History: SELECT Shipper_Num, Actual_Ship_Date, Invoice_Num, Ship_Date, Supplier, Bol_Num, Cust_Code, Cust_Name, Cust_Addr1, Cust_Addr2, Cust_City "
                                            LkHeight="400px"></ami:Lookup>
                                        
                                    </div>
                                </div>
                            </div>
                            <div class="col-sm-4">
                                <div class="form-group">
                                    <label class="col-sm-12 control-label" for="server">
                                        BOL Num<span class="asterisk">*</span></label>
                                    <div class="col-sm-7">
                                        <asp:TextBox ID="BolNum" runat="server" CssClass="form-control" MaxLength="9" 
                                            meta:resourcekey="BolNumResource1"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfvBolNum" runat="server" Display="Dynamic" ControlToValidate="BolNum"
                                                ErrorMessage="BOL Num is required" 
                                            meta:resourcekey="rfvBolNumResource1"></asp:RequiredFieldValidator>
                                                <asp:CompareValidator ID="cvBolNum" runat="server" Display="Dynamic" ControlToValidate="BolNum"
                                            ErrorMessage="Bol Num must be number" Operator="DataTypeCheck" 
                                            Type="Integer" meta:resourcekey="cvBolNumResource1"></asp:CompareValidator>
                                    </div>
                                </div>
                            </div>
                            <div class="col-sm-4">
                                <div class="form-group">
                                    <label class="col-xs-12 control-label" for="server">
                                        Date/Time<span class="asterisk">*</span></label>
                                    <div class="col-xs-7">
                                        <div class="input-group date">
                                            <div class="input-group-addon">
                                                <i class="fa fa-calendar"></i>
                                            </div>
                                            <asp:TextBox ID="ShipDate" runat="server" placeholder="MM/DD/YYYY" CssClass="form-control date-picker"
                                                onkeypress="return false;" MaxLength="10" 
                                                meta:resourcekey="ShipDateResource1"></asp:TextBox>
                                        </div>
                                        <asp:RequiredFieldValidator ID="rfvShipDate" runat="server" ControlToValidate="ShipDate"
                                                ErrorMessage="Date is required" Display="Dynamic" 
                                            meta:resourcekey="rfvShipDateResource1"></asp:RequiredFieldValidator>
                                                <asp:CompareValidator ID="cvShipDate"
                                                    runat="server" Display="Dynamic" ControlToValidate="ShipDate" ErrorMessage="Date is not valid"
                                                    Operator="DataTypeCheck" Type="Date" 
                                            meta:resourcekey="cvShipDateResource1"></asp:CompareValidator>
                                    </div>
                                    <div class="col-xs-4">
                                        <div class="input-append bootstrap-timepicker-component">
                                            <asp:TextBox ID="ShipTime" runat="server" placeholder="HH:MM" CssClass="form-control"
                                                MaxLength="5" Wrap="False" meta:resourcekey="ShipTimeResource1"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="Requiredfieldvalidator1"
                                                    runat="server" ControlToValidate="ShipTime" 
                                                ErrorMessage="Time is required" Display="Dynamic" 
                                                meta:resourcekey="Requiredfieldvalidator1Resource1"></asp:RequiredFieldValidator>
                                            <span class="add-on"></span>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="clearfix">
                            </div>
                            <div class="col-sm-4">
                                <div class="form-group">
                                    <label class="col-xs-12 control-label" for="server">
                                        Mfg Source<span class="asterisk">*</span></label>
                                    <div class="col-xs-7">
                                        <asp:TextBox ID="MfgSource" runat="server" CssClass="form-control" MaxLength="15"
                                            ReadOnly="True" meta:resourcekey="MfgSourceResource1"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfvMfgSource" runat="server" 
                                            Display="Dynamic" ControlToValidate="MfgSource"
                                            ErrorMessage="Manufacturing Source is required" 
                                            meta:resourcekey="rfvMfgSourceResource1"></asp:RequiredFieldValidator>
                                    </div>
                                    <div class="col-xs-3 amidivpadd0" style="cursor: pointer;">
                                        <ami:Lookup ID="lkpMfgSource" CssClass="search_icon_content" runat="server" ImageUrl="../images/search.png"
                                            LkWidth="300px" ControlId="MfgSource" LkSql="SELECT Mfg_Source, Tp_Id FROM EDI00100 UNION SELECT Mfg_Source, Tp_Id FROM EDI80005">
                                        </ami:Lookup>
                                    </div>
                                </div>
                            </div>
                            <div class="col-sm-4">
                                <div class="form-group">
                                    <label class="col-sm-12 control-label" for="server">
                                        Ship To<span class="asterisk">*</span></label>
                                    <div class="col-sm-7">
                                        <asp:DropDownList ID="ShipTo" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ShipTo_SelectedIndexChanged"
                                            CssClass="dropdown" meta:resourcekey="ShipToResource1">
                                        </asp:DropDownList>
                                        <asp:TextBox ID="txtShipTo" runat="server" CssClass="form-control" Visible="False"
                                            MaxLength="15" meta:resourcekey="txtShipToResource1"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfvShipTo" runat="server"
                                                Display="Dynamic" ControlToValidate="ShipTo" ErrorMessage="Ship To is required"
                                                InitialValue="-Select One-" meta:resourcekey="rfvShipToResource1"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                            </div>
                            <div class="col-sm-4">
                                <div class="form-group">
                                    <label class="col-sm-12 control-label" for="server">
                                        Supplier</label>
                                    <div class="col-sm-7">
                                        <asp:TextBox ID="Supplier" runat="server" CssClass="form-control" MaxLength="15"
                                            ReadOnly="True" meta:resourcekey="SupplierResource1"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="clearfix">
                            </div>
                            <div class="col-sm-4">
                                <div class="form-group">
                                    <label class="col-xs-12 control-label" for="server">
                                        Ship Mode<span class="asterisk">*</span></label>
                                    <div class="col-xs-7">
                                        <asp:TextBox ID="AsnMode" runat="server" CssClass="form-control" MaxLength="3" 
                                            ReadOnly="True" meta:resourcekey="AsnModeResource1"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfvAsnMode" runat="server" Display="Dynamic" ControlToValidate="AsnMode"
                                            ErrorMessage="Ship Mode is required" 
                                            meta:resourcekey="rfvAsnModeResource1"></asp:RequiredFieldValidator>
                                    </div>
                                    <div class="col-xs-3 amidivpadd0">
                                        <ami:Lookup CssClass="search_icon_content" ID="lkpAsnMode" runat="server" ImageUrl="../images/search.png"
                                            LkWidth="300px" ControlId="AsnMode" LkSql="select * from EDI40065"></ami:Lookup>
                                    </div>
                                </div>
                            </div>
                            <div class="col-sm-4">
                                <div class="form-group">
                                    <label class="col-xs-12 control-label" for="server">
                                        Scac Code<span class="asterisk">*</span></label>
                                    <div class="col-xs-7">
                                        <asp:TextBox ID="AsnPickup" runat="server" CssClass="form-control" MaxLength="12"
                                            ReadOnly="True" meta:resourcekey="AsnPickupResource1"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfvAsnPickup" runat="server" 
                                            Display="Dynamic" ControlToValidate="AsnPickup"
                                            ErrorMessage="Scac Code is required" 
                                            meta:resourcekey="rfvAsnPickupResource1"></asp:RequiredFieldValidator>
                                    </div>
                                    <div class="col-xs-3 amidivpadd0">
                                        <ami:Lookup CssClass="search_icon_content" ID="lkpAsnPickup" runat="server" ImageUrl="../images/search.png"
                                            ControlId="AsnPickup" LkSql="select * from EDI40070"></ami:Lookup>
                                    </div>
                                </div>
                            </div>
                            
                            <div class="col-sm-4">
                                <div class="form-group">
                                    <label class="col-xs-12 control-label" for="server">
                                        Payment Method</label>
                                    <div class="col-xs-7">
                                        <asp:TextBox ID="PaymentMethod" runat="server" CssClass="form-control" 
                                            MaxLength="10" meta:resourcekey="PaymentMethodResource1"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="clearfix">
                            </div>
                            <div class="col-sm-4">
                                <div class="atw-form-group">
                                    <label class="control-label atw-checkbox" for="server">
                                        Premium Transport</label>
                                    <div class="checkbox_alignasn">
                                        <asp:CheckBox ID="PremiumTrans" runat="server" BorderStyle="None" 
                                            meta:resourcekey="PremiumTransResource1"></asp:CheckBox>
                                    </div>
                                </div>
                            </div>
                            <div class="col-sm-4">
                                <div class="atw-form-group">
                                    
                                   
                                        <asp:TextBox ID="AetcNum" runat="server" CssClass="form-control" 
                                            placeholder="&nbsp;" Enabled="False"
                                            MaxLength="10" meta:resourcekey="AetcNumResource1"></asp:TextBox>
                                            <label class="control-label" for="server">
                                        Aetc Num</label>
                                    
                                </div>
                            </div>
                            <div class="col-sm-4">
                                <div class="atw-form-group">
                                   
                                    
                                        <asp:TextBox ID="AetcCode" runat="server" CssClass="form-control" 
                                            placeholder="&nbsp;" Enabled="False"
                                            MaxLength="10" meta:resourcekey="AetcCodeResource1"></asp:TextBox>
                                             <label class="control-label" for="server">
                                        Aetc Code</label>
                                    
                                </div>
                            </div>
                            <div class="clearfix">
                            </div>
                            <div class="col-sm-3">
                                <div class="atw-form-group">                                    
                                   
                                        <asp:TextBox ID="AirbillTrackingNum" runat="server" CssClass="form-control" 
                                            placeholder="&nbsp;" MaxLength="30" 
                                            meta:resourcekey="AirbillTrackingNumResource1"></asp:TextBox>
                                        <label class="col-xs-12 control-label" for="server">
                                        Airbill Num</label>
                                    
                                </div>
                            </div>
                            <div class="col-sm-3">
                                <div class="atw-form-group">
                                    
                                    
                                        <asp:TextBox ID="PoolPoint" runat="server" CssClass="form-control" 
                                            placeholder="&nbsp;" MaxLength="15" meta:resourcekey="PoolPointResource1"></asp:TextBox>
                                    <label class="col-xs-12 control-label" for="server">
                                        Pool Point</label>
                                </div>
                            </div>
                           
                            <div class="col-sm-3">
                                <div class="atw-form-group">
                                    
                                  
                                        <asp:TextBox ID="TotalGrossWeight" runat="server" CssClass="form-control" 
                                            placeholder="&nbsp;" MaxLength="9" meta:resourcekey="TotalGrossWeightResource1"></asp:TextBox>
                                        <label class="col-xs-12 control-label" for="server">
                                        Total Gross Weight<span class="asterisk">*</span></label>
                                        <asp:RequiredFieldValidator ID="rfvTotalGrossWeight"
                                                runat="server" Display="Dynamic" ControlToValidate="TotalGrossWeight" 
                                            ErrorMessage="Total Gross Weight is required" 
                                            meta:resourcekey="rfvTotalGrossWeightResource1"></asp:RequiredFieldValidator>
                                        <asp:CompareValidator ID="cvTotalGrossWeight" runat="server" Display="Dynamic" ControlToValidate="TotalGrossWeight"
                                            ErrorMessage="Total Gross Weight must be number" Operator="DataTypeCheck" 
                                            Type="Integer" meta:resourcekey="cvTotalGrossWeightResource1"></asp:CompareValidator>
                                    
                                </div>
                            </div>
                            <div class="col-sm-3">
                                <div class="atw-form-group">
                                   
                                    
                                        <asp:TextBox ID="ContainerWeight" runat="server" CssClass="form-control" 
                                            placeholder="&nbsp;" MaxLength="9" meta:resourcekey="ContainerWeightResource1"></asp:TextBox>
                                         <label class="col-xs-12 control-label" for="server">
                                        Container Weight<span class="asterisk">*</span></label>
                                        <asp:CompareValidator
                                            ID="cvContainerWeight" runat="server" Display="Dynamic" ControlToValidate="ContainerWeight"
                                            ErrorMessage="Container Weight  must be number" Operator="DataTypeCheck" 
                                            Type="Integer" meta:resourcekey="cvContainerWeightResource1"></asp:CompareValidator><asp:RequiredFieldValidator ID="rfvContainerWeight"
                                                runat="server" Display="Dynamic" ControlToValidate="ContainerWeight" 
                                            ErrorMessage="Container Weight is required" 
                                            meta:resourcekey="rfvContainerWeightResource1"></asp:RequiredFieldValidator>
                                    
                                </div>
                            </div>
                            <div class="clearfix">
                            </div>
                            <div class="col-sm-12">
                                <asp:DataGrid ID="dgDetail" runat="server" CssClass="footable table" Width="100%"
                                    AutoGenerateColumns="False" CellPadding="1" AllowPaging="True" 
                                    PageSize="50" meta:resourcekey="dgDetailResource1">
                                    <SelectedItemStyle CssClass="select"></SelectedItemStyle>
                                    <AlternatingItemStyle CssClass="alter"></AlternatingItemStyle>
                                    <ItemStyle CssClass="item"></ItemStyle>
                                    <HeaderStyle CssClass="head"></HeaderStyle>
                                    <FooterStyle CssClass="foot"></FooterStyle>
                                    <Columns>
                                        <asp:TemplateColumn HeaderText="select">
                                            <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                            <ItemTemplate>
                                                <asp:CheckBox runat="server" ID="CheckDelete" 
                                                    meta:resourcekey="CheckDeleteResource1"></asp:CheckBox></ItemTemplate>
                                        </asp:TemplateColumn>
                                        <asp:TemplateColumn HeaderText="Line Num">
                                            <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="LineNum" CssClass="control-label" 
                                                    Text='<%# DataBinder.Eval(Container.DataItem, "Line_Num").ToString().Trim() %>' 
                                                    meta:resourcekey="LineNumResource1"></asp:Label></ItemTemplate>
                                        </asp:TemplateColumn>
                                        <asp:TemplateColumn HeaderText="Part Num">
                                            <ItemTemplate>
                                                <asp:DropDownList CssClass="dropdown" ID="PartNumber" AutoPostBack="True" OnSelectedIndexChanged="PartNumber_SelectedIndexChanged"
                                                    runat="server" DataTextField="Part_Number" DataValueField="Part_Eng" DataSource='<%# PartNumberTable %>'
                                                    Width="160px" meta:resourcekey="PartNumberResource1">
                                                </asp:DropDownList>
                                                <asp:TextBox ID="txtPartNumber" runat="server" CssClass="form-control" MaxLength="30"
                                                    Visible="False" 
                                                    Text='<%# DataBinder.Eval(Container.DataItem, "Part_Number").ToString().Trim() %>' 
                                                    meta:resourcekey="txtPartNumberResource1"></asp:TextBox>
                                                <input id="hdnPartNumber" type="hidden" runat="server" value='<%# DataBinder.Eval(Container.DataItem, "Part_Number").ToString().Trim() %>' /></ItemTemplate>
                                        </asp:TemplateColumn>
                                        <asp:TemplateColumn HeaderText="PO Num">
                                            <ItemTemplate>
                                                <table cellspacing="0" cellpadding="0" border="0">
                                                    <tr>
                                                        <td>
                                                            <asp:TextBox runat="server" ID="PoNo" CssClass="form-control" MaxLength="20" 
                                                                Text='<%# DataBinder.Eval(Container.DataItem, "Po_No").ToString().Trim() %>' 
                                                                meta:resourcekey="PoNoResource1"></asp:TextBox>
                                                        </td>
                                                        <td style="width: 20px;">
                                                            <ami:Lookup CssClass="search_icon_content" ID="lkpPoNo" runat="server" ImageUrl="../images/search.png"
                                                                ControlId="PoNo" LkSql="SELECT Order_No, Ship_Date FROM EDI40055" LkWidth="278px"
                                                                LkHeight="300px" LkLeft="300px" LkTop="250px" 
                                                                meta:resourcekey="lkpPoNoResource1"></ami:Lookup>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </ItemTemplate>
                                        </asp:TemplateColumn>
                                        <asp:TemplateColumn HeaderText="Prim Conts">
                                            <ItemTemplate>
                                                <asp:TextBox runat="server" ID="NumPrimContainers" CssClass="form-control" MaxLength="9"
                                                    
                                                    Text='<%# DataBinder.Eval(Container.DataItem, "Num_Prim_Containers").ToString().Trim() %>' 
                                                    meta:resourcekey="NumPrimContainersResource1"></asp:TextBox></ItemTemplate>
                                        </asp:TemplateColumn>
                                        <asp:TemplateColumn HeaderText="Prim Cont Code">
                                            <ItemTemplate>
                                                <table cellspacing="0" cellpadding="0" border="0">
                                                    <tr>
                                                        <td>
                                                            <asp:TextBox runat="server" ID="PrimContainerCode" CssClass="form-control" MaxLength="10"
                                                                
                                                                Text='<%# DataBinder.Eval(Container.DataItem, "Prim_Container_Code").ToString().Trim() %>' 
                                                                meta:resourcekey="PrimContainerCodeResource1"></asp:TextBox>
                                                        </td>
                                                        <td>
                                                            <ami:Lookup CssClass="search_icon_content" ID="lkpPrimContainerCode" runat="server"
                                                                ImageUrl="../images/search.png" ControlId="SecContainerCode" LkSql="select * from EDI40060"
                                                                LkWidth="278px" LkHeight="300px" LkLeft="300px" LkTop="250px" 
                                                                meta:resourcekey="lkpPrimContainerCodeResource1"></ami:Lookup>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </ItemTemplate>
                                        </asp:TemplateColumn>
                                        <asp:TemplateColumn HeaderText="Sec Conts">
                                            <ItemTemplate>
                                                <asp:TextBox runat="server" ID="NumSecContainers" CssClass="form-control" MaxLength="9"
                                                    
                                                    Text='<%# DataBinder.Eval(Container.DataItem, "Num_Sec_Containers").ToString().Trim() %>' 
                                                    meta:resourcekey="NumSecContainersResource1"></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateColumn>
                                        <asp:TemplateColumn HeaderText="Sec Cont Code">
                                            <ItemTemplate>
                                                <table cellspacing="0" cellpadding="0" border="0">
                                                    <tr>
                                                        <td>
                                                            <asp:TextBox runat="server" ID="SecContainerCode" CssClass="form-control" MaxLength="10"
                                                                
                                                                Text='<%# DataBinder.Eval(Container.DataItem, "Sec_Container_Code").ToString().Trim() %>' 
                                                                meta:resourcekey="SecContainerCodeResource1"></asp:TextBox>
                                                        </td>
                                                        <td>
                                                            <ami:Lookup CssClass="search_icon_content" ID="lkpSecContainerCode" runat="server"
                                                                ImageUrl="../images/search.png" ControlId="SecContainerCode" LkSql="select * from EDI40060"
                                                                LkWidth="278px" LkHeight="300px" LkLeft="300px" LkTop="250px" 
                                                                meta:resourcekey="lkpSecContainerCodeResource1"></ami:Lookup>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </ItemTemplate>
                                        </asp:TemplateColumn>
                                        <asp:TemplateColumn HeaderText="Qty Shipped">
                                            <ItemTemplate>
                                                <table cellspacing="0" cellpadding="0" border="0">
                                                    <tr>
                                                        <td>
                                                            <asp:TextBox runat="server" ID="QtyShipped" CssClass="form-control" Text='<%# DataBinder.Eval(Container.DataItem, "Qty_Shipped").ToString().Trim() %>'
                                                                MaxLength="18" meta:resourcekey="QtyShippedResource1"></asp:TextBox>
                                                        </td>
                                                        <td>
                                                            <ami:Lookup CssClass="search_icon_content" ID="lkpQtyShipped" runat="server" ImageUrl="../images/search.png"
                                                                ControlId="QtyShipped" LkSql="SELECT Ship_Quantity, Ship_Date FROM EDI40055"
                                                                LkWidth="278px" LkHeight="300px" LkLeft="300px" LkTop="250px" 
                                                                meta:resourcekey="lkpQtyShippedResource1"></ami:Lookup>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </ItemTemplate>
                                        </asp:TemplateColumn>
                                        <asp:TemplateColumn HeaderText="Cum Shipped">
                                            <ItemTemplate>
                                                <asp:TextBox runat="server" ID="CumShipped" CssClass="form-control" MaxLength="9"
                                                    
                                                    Text='<%# DataBinder.Eval(Container.DataItem, "Cum_Shipped").ToString().Trim() %>' 
                                                    meta:resourcekey="CumShippedResource1"></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateColumn>
                                        <asp:TemplateColumn HeaderText="Eng Changes">
                                            <ItemTemplate>
                                                <table cellspacing="0" cellpadding="0" border="0">
                                                    <tr>
                                                        <td>
                                                            <asp:TextBox runat="server" ID="EngChange" CssClass="form-control" MaxLength="10"
                                                                
                                                                Text='<%# DataBinder.Eval(Container.DataItem, "Eng_Change").ToString().Trim() %>' 
                                                                meta:resourcekey="EngChangeResource1"></asp:TextBox>
                                                        </td>
                                                        <td>
                                                            <ami:Lookup CssClass="search_icon_content" ID="lkpEngChange" runat="server" ImageUrl="../images/search.png"
                                                                ControlId="EngChange" LkSql="SELECT Eng_Change FROM EDI40050" LkWidth="278px"
                                                                LkHeight="300px" LkLeft="300px" LkTop="250px" 
                                                                meta:resourcekey="lkpEngChangeResource1"></ami:Lookup>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </ItemTemplate>
                                        </asp:TemplateColumn>
                                        <asp:TemplateColumn HeaderText="Unit Price">
                                            <ItemTemplate>
                                                <asp:TextBox runat="server" ID="UnitPrice" CssClass="form-control" MaxLength="9"
                                                    
                                                    Text='<%# DataBinder.Eval(Container.DataItem, "Unit_Price").ToString().Trim() %>' 
                                                    meta:resourcekey="UnitPriceResource1"></asp:TextBox></ItemTemplate>
                                        </asp:TemplateColumn>
                                        <asp:TemplateColumn HeaderText="Uom">
                                            <ItemTemplate>
                                                <asp:TextBox runat="server" ID="Uom" CssClass="form-control" MaxLength="4" 
                                                    Text='<%# DataBinder.Eval(Container.DataItem, "Uom").ToString().Trim() %>' 
                                                    meta:resourcekey="UomResource1"></asp:TextBox></ItemTemplate>
                                        </asp:TemplateColumn>
                                        
                                        <asp:TemplateColumn HeaderText="Manifest No">
                                            <ItemTemplate>
                                                <asp:TextBox runat="server" ID="ManifestNo" CssClass="form-control" 
                                                    MaxLength="20" 
                                                    Text='<%# DataBinder.Eval(Container.DataItem, "Deviation_Num").ToString().Trim() %>' 
                                                    meta:resourcekey="ManifestNoResource1"></asp:TextBox></ItemTemplate>
                                        </asp:TemplateColumn>
                                    </Columns>
                                </asp:DataGrid>
                            </div>
                            <div class="clearfix">
                            </div>
                            <div class="clearfix">
                            </div>
                            <%--<div class="col-sm-12">
                                <asp:ValidationSummary CssClass="control-label" ID="ValidationSummary1" runat="server"
                                    ShowSummary="False" ShowMessageBox="True"></asp:ValidationSummary>
                            </div>--%>
                            <input type="hidden" id="array_store" name="ArrayStore" value="" runat="server" />
                        </div>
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

    <script type="text/javascript">        window.jQuery || document.write('<script src="<%= Page.ResolveUrl("~/js/jquery.min.js")%>"><\/script>')</script>

    <script type="text/javascript" src="<%= Page.ResolveUrl("~/js/bootstrap.min.js")%>"></script>

    <script type="text/javascript" src="<%= Page.ResolveUrl("~/js/menu.js")%>"></script>

    <!-- bootstrap datepicker -->

    <script type="text/javascript" src="<%= Page.ResolveUrl("~/js/bootstrap-datepicker.js")%>"></script>

    <script type="text/javascript" src="<%= Page.ResolveUrl("~/js/bootstrap-timepicker.js")%>"></script>

    <!-- IE10 viewport hack for Surface/desktop Windows 8 bug -->

    <script type="text/javascript" src="<%= Page.ResolveUrl("~/js/comman.js")%>"></script>

    <link rel="stylesheet" href="<%= Page.ResolveUrl("~/css/Footable/footable.min.css") %>"
        type="text/css" />

    <script type="text/javascript" src="<%= Page.ResolveUrl("~/js/Footable/footable.min.js")%>"></script>

    <script type="text/javascript">

        $(function() {
            $(".gw-nav > li > a.trigger").on("click", function(e) {
                var current = $(this).next();
                current.toggle();
                e.stopPropagation();
            });
        });

        // datepicker
        $('#ShipDate').datepicker({
            autoclose: true
        });

        // $('#ShipTime').timepicker();

        function setVal(val) {
            var hidden = document.getElementById('array_store');
            hidden.value = val;

        }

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

            // var value = document.getElementById(id).value;
            // var a = EDI.getId()
            var sessionValue = '<%= Session["MainMenu"]%>';
            // alert(sessionValue);
            //'<%Session["MainMenu"] = "document.getElementById(ele).value"; %>';

            $('#lkpShipperNum').attr('onclick', "ShowLookUp('197px','88px',this)");
            $('#lkpShipperNum').attr('onmouseout', "HideLookUp(this)");


            $('#PopuplkpShipperNum').attr('onclick', "ShowLookUp('197px','88px',this)");
            $('#PopuplkpShipperNum').attr('onmouseout', "HideLookUp(this)");


            //new resonsive table

            var $span = $("#dgDetail");
            if ($('#dgDetail tr').length > 0) {


                if ($span.has("tbody")) $span.find("tbody").children().unwrap();
                $span.find("tr:first").wrap("<thead />");
                //$span.find("tr").not(":first").wrapAll("<tbody />");

                $span.find("tr.item,.alter ").wrapAll("<tbody />");

                var s = $span.find('thead').html();
                $span.find('thead').html(s.split('td').join('th'));
                var i = 0;
                $span.find('thead th').each(function() {

                    if (i == 0 || i == 1 || i == 12) {
                        if (i == 0)
                        { $(this).attr("data-class", "expand"); }
                    }
                    else { $(this).attr("data-hide", "phone"); }

                    $(this).attr("scope", "col");
                    i++;
                });

                $span.footable();
                $span.find('tr:last td').removeClass("expand");
            }
        });
    </script>

    </form>
</body>
</html>
