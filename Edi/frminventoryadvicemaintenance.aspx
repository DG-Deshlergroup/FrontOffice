<%@ Page Language="C#" AutoEventWireup="true" CodeFile="frminventoryadvicemaintenance.aspx.cs"
    Inherits="Edi_frminventoryadvicemaintenance" %>

<%@ Register TagPrefix="ami" Namespace="AMI.Parts" Assembly="AMI.Parts" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml" style="background-color:White;">
<head id="Head1" runat="server">
    <meta http-equiv="X-UA-Compatible" content="IE=edge">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <!-- The above 3 meta tags *must* come first in the head; any other head content must come *after* these tags -->
    <meta name="description" content="">
    <meta name="author" content="">
    <link rel="icon" href="../favicon.ico">
    <title>AMI AutoAgent ERP</title>
    <link rel="stylesheet" href="<%= Page.ResolveUrl("~/css/style.css") %>" type="text/css" />
    <link rel="stylesheet" href="<%= Page.ResolveUrl("~/css/custum.css") %>" type="text/css" />
    <link rel="stylesheet" href="<%= Page.ResolveUrl("~/css/datepicker.css") %>" type="text/css" />

    <script type="text/javascript" src="<%= Page.ResolveUrl("~/JScript/OrigDateTextBox.js")%>"></script>

    <script language="javascript" type="text/javascript">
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
    <form id="form1" runat="server" class="form-horizontal">
    <%--<nav class="navbar navbar-inverse navbar-fixed-top" role="navigation">
         <div class="navbar-header">
            <a href="home" class="logo"><img src="<%= Page.ResolveUrl("~/images/logo.png") %>" alt="" /></a>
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
                        <li><a href="tplist"><i aria-hidden="true" class="fa fa-caret-right"></i>Trading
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
                        <li><a href="frmasnmaintenance.aspx">ASN</a></li>
                        <li class="active"><a href="frminventoryadvicemaintenance.aspx">Inventory Advice</a></li>
                        <li><a href="frmshipto.aspx">Ship TO</a></li>
                        <li><a href="frmasnserial.aspx">Serial</a></li>
                        <li><a href="frmmfgsourcemaint.aspx">T.P.Sources</a></li>
                        <li><a href="frmheatmaster.aspx">Heat Master</a></li>
                    </ul>
                    <div id="tblMain" runat="server" class="tab-content erp_tab_content">
                        <div role="tabpanel" class="tab-pane fade in active" id="transsets">
                            <div class="col-md-12">
                                <asp:ImageButton ID="btnSave" runat="server" ImageUrl="../images/Save.png" OnClick="btnSave_Click">
                                </asp:ImageButton>
                                <asp:ImageButton ID="btnClear" runat="server" CausesValidation="False" ImageUrl="../images/Clear.png"
                                    OnClick="btnClear_Click"></asp:ImageButton>
                                <asp:ImageButton ID="btnDelete" runat="server" CausesValidation="False" ImageUrl="../images/Delete.png"
                                    OnClick="btnDelete_Click"></asp:ImageButton>
                                <a class="btn btn-print print_rgt_btn" id="lnkPrint" href="../FormReport.aspx?Ia">Print</a>
                                <button id="btnToTop" title="Go to top" class="btn-top">
                                    <i class="fa fa-chevron-up"></i>
                                </button>
                            </div>
                            <div class="clearfix">
                            </div>
                            <hr class="hrmrg" />
                            <div class="col-sm-12">
                                <div class="form-group">
                                    <label class="col-sm-2 col-xs-12 control-label" for="server">
                                        Inv Advice Num<span class="asterisk">*</span></label>
                                    <div class="col-sm-2 col-xs-7">
                                        <asp:TextBox ID="InvAdviceNo" runat="server" CssClass="form-control" MaxLength="8"
                                            AutoPostBack="True" OnTextChanged="InvAdviceNo_TextChanged"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfvInvAdviceNo" runat="server" Display="Dynamic"
                                            ControlToValidate="InvAdviceNo" ErrorMessage="Inventory Advice No is required"></asp:RequiredFieldValidator>
                                    </div>
                                    <div class="col-sm-2 col-xs-3 amidivpadd0">
                                        <ami:Lookup ID="lkpInvAdviceNo" CssClass="search_icon_content" runat="server" ImageUrl="../images/search.png"
                                            LkTopOffset="88px" LookUpPostBack="True" LkWidth="600px" ControlId="InvAdviceNo"
                                            LkSql="select * from EDI60100" LkHeight="400px"></ami:Lookup>
                                    </div>
                                </div>
                            </div>
                            <div class="clearfix">
                            </div>
                            <div class="col-sm-12">
                                <div class="form-group">
                                    <label class="col-sm-2 control-label" for="server">
                                        Purpose Code</label>
                                    <div class="col-sm-8 content_list_radio">
                                        <asp:RadioButtonList ID="PurposeCd" runat="server" CssClass="radio_btn_erp" RepeatDirection="Horizontal">
                                            <asp:ListItem Value="00" Selected="True">Original</asp:ListItem>
                                            <asp:ListItem Value="01">Cancellation</asp:ListItem>
                                            <asp:ListItem Value="05">Replace</asp:ListItem>
                                        </asp:RadioButtonList>
                                    </div>
                                </div>
                            </div>
                            <div class="clearfix">
                            </div>
                            <div class="col-sm-12">
                                <div class="form-group">
                                    <label class="col-sm-2 control-label" for="server">
                                        Function Code
                                    </label>
                                    <div class="col-sm-8 content_list_radio">
                                        <asp:RadioButtonList ID="FunctionCd" runat="server" CssClass="radio_btn_erp" RepeatDirection="Horizontal"
                                            OnSelectedIndexChanged="FunctionCd_SelectedIndexChanged" AutoPostBack="True">
                                            <asp:ListItem Value="CC" Selected="True">Cycle Count Response</asp:ListItem>
                                            <asp:ListItem Value="IA">Inventory Adjustment</asp:ListItem>
                                            <asp:ListItem Value="RA">Receiving Adjustment</asp:ListItem>
                                        </asp:RadioButtonList>
                                    </div>
                                </div>
                            </div>
                            <div class="clearfix">
                            </div>
                            <div class="col-sm-6">
                                <div class="form-group">
                                    <label class="col-sm-4 control-label" for="server">
                                        Plant<span class="asterisk">*</span></label>
                                    <div class="col-sm-4">
                                        <asp:DropDownList ID="PlantId" runat="server" AutoPostBack="True" OnSelectedIndexChanged="PlantId_SelectedIndexChanged"
                                            CssClass="dropdown">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfvShipTo" runat="server" Display="Dynamic"
                                            ControlToValidate="PlantId" ErrorMessage="Ship To is required" InitialValue="-Select One-"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                            </div>
                            <div class="col-sm-6">
                                <div class="form-group">
                                    <label class="col-sm-2 control-label" for="server">
                                        Supplier</label>
                                    <div class="col-sm-5">
                                        <asp:TextBox ID="Supplier" runat="server" CssClass="form-control" MaxLength="15"
                                            ReadOnly="True"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="clearfix">
                            </div>
                            <div class="col-sm-12">
                                <div class="form-group">
                                    <label class="col-sm-2 control-label" for="server">
                                        &nbsp;</label>
                                </div>
                            </div>
                            <div class="clearfix">
                            </div>
                            <div class="btn-new-block">
                                <asp:ImageButton ID="btnTopPrev" runat="server" CssClass="btn btn-btn" OnClick="btnPrevious_Click"
                                    title="Prev" CausesValidation="false" ImageUrl="../images/previous.png" data-toggle="tooltip"
                                    data-placement="top" Visible="false"></asp:ImageButton>
                                <asp:ImageButton ID="btnTopNext" runat="server" CssClass="btn btn-btn" OnClick="btnNext_Click"
                                    title="Next" CausesValidation="false" ImageUrl="../images/next.png" data-toggle="tooltip"
                                    data-placement="top" Visible="false"></asp:ImageButton>
                            </div>
                            <div class="col-lg-12">
                                <asp:DataGrid ID="dgDetail" runat="server" CssClass="footable table" Width="100%"
                                    AutoGenerateColumns="False" CellPadding="1" OnItemDataBound="dgDetail_ItemDataBound"
                                    OnItemCreated="dgDetail_ItemCreated1">
                                    <SelectedItemStyle CssClass="select"></SelectedItemStyle>
                                    <AlternatingItemStyle CssClass="alter"></AlternatingItemStyle>
                                    <ItemStyle CssClass="item"></ItemStyle>
                                    <HeaderStyle CssClass="head"></HeaderStyle>
                                    <FooterStyle CssClass="foot"></FooterStyle>
                                    <Columns>
                                        <asp:TemplateColumn>
                                            <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                            <ItemTemplate>
                                                <asp:CheckBox runat="server" ID="CheckDelete" EnableViewState="true"></asp:CheckBox>
                                            </ItemTemplate>
                                            <HeaderStyle Width="5px" />
                                        </asp:TemplateColumn>
                                        <asp:TemplateColumn HeaderText="Line Num">
                                            <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="LineNum" CssClass="textbox" Text='<%# DataBinder.Eval(Container.DataItem, "Line_Num").ToString().Trim() %>'>
                                                </asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle Width="5px" />
                                        </asp:TemplateColumn>
                                        <asp:TemplateColumn HeaderText="Part Num">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="PartNumber" runat="server" DataSource='<%# PartNumberArray %>'
                                                    Width="125px">
                                                </asp:DropDownList>
                                                <input id="hdnPartNumber" type="hidden" runat="server" value='<%# DataBinder.Eval(Container.DataItem, "Part_Number").ToString().Trim() %>'>
                                            </ItemTemplate>
                                        </asp:TemplateColumn>
                                        <asp:TemplateColumn HeaderText="Eng Change">
                                            <ItemTemplate>
                                                <asp:TextBox runat="server" ID="EngChange" CssClass="textbox" MaxLength="8" Text='<%# DataBinder.Eval(Container.DataItem, "Eng_Change").ToString().Trim() %>'>
                                                </asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateColumn>
                                        <asp:TemplateColumn HeaderText="Project No">
                                            <ItemTemplate>
                                                <asp:TextBox runat="server" ID="ProjectNo" CssClass="textbox" MaxLength="6" Text='<%# DataBinder.Eval(Container.DataItem, "Project_No").ToString().Trim() %>'>
                                                </asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateColumn>
                                        <asp:TemplateColumn HeaderText="DSPS ASN Num">
                                            <ItemTemplate>
                                                <asp:TextBox runat="server" ID="DSPSASNNumber" CssClass="textbox" MaxLength="8" Text='<%# DataBinder.Eval(Container.DataItem, "DSPS_ASN_Number").ToString().Trim() %>'>
                                                </asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateColumn>
                                        <asp:TemplateColumn HeaderText="DSPS Supplier No">
                                            <ItemTemplate>
                                                <asp:TextBox runat="server" ID="DSPSSupplierNo" CssClass="textbox" MaxLength="8"
                                                    Text='<%# DataBinder.Eval(Container.DataItem, "DSPS_Supplier_No").ToString().Trim() %>'>
                                                </asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateColumn>
                                        <asp:TemplateColumn HeaderText="DSPS Po No">
                                            <ItemTemplate>
                                                <asp:TextBox runat="server" ID="DSPSPoNo" CssClass="textbox" MaxLength="10" Text='<%# DataBinder.Eval(Container.DataItem, "DSPS_Po_No").ToString().Trim() %>'>
                                                </asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateColumn>
                                        <asp:TemplateColumn HeaderText="DSPS Ship Sched No">
                                            <ItemTemplate>
                                                <asp:TextBox runat="server" ID="DSPSShipSchedNo" CssClass="textbox" MaxLength="10"
                                                    Text='<%# DataBinder.Eval(Container.DataItem, "DSPS_Ship_Sched_No").ToString().Trim() %>'>
                                                </asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateColumn>
                                        <asp:TemplateColumn HeaderText="Orig Doc Id No">
                                            <ItemTemplate>
                                                <asp:TextBox runat="server" ID="OrigDocIdNo" CssClass="textbox" MaxLength="8" Text='<%# DataBinder.Eval(Container.DataItem, "Orig_Doc_Id_No").ToString().Trim() %>'>
                                                </asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateColumn>
                                        <asp:TemplateColumn HeaderText="Contract No">
                                            <ItemTemplate>
                                                <asp:TextBox runat="server" ID="ContractNo" CssClass="textbox" MaxLength="12" Text='<%# DataBinder.Eval(Container.DataItem, "Contract_No").ToString().Trim() %>'>
                                                </asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateColumn>
                                        <asp:TemplateColumn HeaderText="Cycle Count Date">
                                            <ItemTemplate>
                                                <asp:TextBox runat="server" ID="CycleCountDate" CssClass="textbox" MaxLength="10"
                                                    Text='<%# DataBinder.Eval(Container.DataItem, "Cycle_Count_Date", "{0:d}").ToString().Trim() %>'></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateColumn>
                                        <asp:TemplateColumn HeaderText="Cycle Count Time">
                                            <ItemTemplate>
                                                <table cellpadding="0" cellspacing="0">
                                                    <tr>
                                                        <td>
                                                            &nbsp;<asp:DropDownList ID="CycleCountTimeHour" runat="server">
                                                            </asp:DropDownList>
                                                            <input id="hdnCycleCountTimeHour" type="hidden" runat="server" value='<%# DataBinder.Eval(Container.DataItem, "Cycle_Count_Date", "{0:hh}").ToString().Trim() %>'>
                                                        </td>
                                                        <td>
                                                            <div style="text-align: center; width: 5px; font-weight: bold">
                                                                :
                                                            </div>
                                                        </td>
                                                        <td>
                                                            <asp:DropDownList ID="CycleCountTimeMin" runat="server">
                                                            </asp:DropDownList>
                                                            <input id="hdnCycleCountTimeMin" type="hidden" runat="server" value='<%# DataBinder.Eval(Container.DataItem, "Cycle_Count_Date", "{0:mm}").ToString().Trim() %>'>
                                                        </td>
                                                        <td>
                                                            <asp:DropDownList ID="CycleCountTimeAMPM" runat="server">
                                                                <asp:ListItem>AM</asp:ListItem>
                                                                <asp:ListItem>PM</asp:ListItem>
                                                            </asp:DropDownList>
                                                            <input id="hdnCycleCountTimeAMPM" type="hidden" runat="server" value='<%# DataBinder.Eval(Container.DataItem, "Cycle_Count_Date", "{0:tt}").ToString().Trim() %>'>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </ItemTemplate>
                                        </asp:TemplateColumn>
                                        <asp:TemplateColumn HeaderText="Last Shipment Rcvd">
                                            <ItemTemplate>
                                                <asp:TextBox runat="server" ID="LastShipmentRcvd" CssClass="textbox" MaxLength="10"
                                                    Text='<%# DataBinder.Eval(Container.DataItem, "Last_Shipment_Rcvd", "{0:d}").ToString().Trim() %>'>
                                                </asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateColumn>
                                        <asp:TemplateColumn HeaderText="Last Shipment Rcvd Time">
                                            <ItemTemplate>
                                                <table cellpadding="0" cellspacing="0">
                                                    <tr>
                                                        <td>
                                                            &nbsp;<asp:DropDownList ID="LastShipmentRcvdTimeHour" runat="server">
                                                            </asp:DropDownList>
                                                            <input id="hdnLastShipmentRcvdTimeHour" type="hidden" runat="server" value='<%# DataBinder.Eval(Container.DataItem, "Last_Shipment_Rcvd", "{0:hh}").ToString().Trim() %>'>
                                                        </td>
                                                        <td>
                                                            <div style="text-align: center; width: 5px; font-weight: bold">
                                                                :
                                                            </div>
                                                        </td>
                                                        <td>
                                                            <asp:DropDownList ID="LastShipmentRcvdTimeMin" runat="server">
                                                            </asp:DropDownList>
                                                            <input id="hdnLastShipmentRcvdTimeMin" type="hidden" runat="server" value='<%# DataBinder.Eval(Container.DataItem, "Last_Shipment_Rcvd", "{0:mm}").ToString().Trim() %>'>
                                                        </td>
                                                        <td>
                                                            <asp:DropDownList ID="LastShipmentRcvdTimeAMPM" runat="server">
                                                                <asp:ListItem>AM</asp:ListItem>
                                                                <asp:ListItem>PM</asp:ListItem>
                                                            </asp:DropDownList>
                                                            <input id="hdnLastShipmentRcvdTimeAMPM" type="hidden" runat="server" value='<%# DataBinder.Eval(Container.DataItem, "Last_Shipment_Rcvd", "{0:tt}").ToString().Trim() %>'>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </ItemTemplate>
                                        </asp:TemplateColumn>
                                        <asp:TemplateColumn HeaderText="Qty Reason">
                                            <ItemTemplate>
                                                <table cellspacing="0" cellpadding="0" border="0">
                                                    <tr>
                                                        <td>
                                                            <asp:TextBox runat="server" ID="QtyReason" CssClass="textbox" Width="18px" MaxLength="2"
                                                                Text='<%# DataBinder.Eval(Container.DataItem, "Qty_Reason").ToString().Trim() %>'>
                                                            </asp:TextBox>
                                                        </td>
                                                        <td>
                                                            <ami:Lookup ID="lkpQtyReason" runat="server" ImageUrl="../images/lookup.gif" ControlId="QtyReason"
                                                                LkSql="SELECT Elem_Code, Elem_Code_Desc FROM EDI00150 WHERE ((Elem_Id = '673') AND (Elem_Code = '03' OR Elem_Code = '04' OR Elem_Code = '05' OR Elem_Code = '06' OR Elem_Code = '17' OR Elem_Code = '21' OR Elem_Code = '23' OR Elem_Code = '77'))"
                                                                LkWidth="278px" LkHeight="300px" LkLeft="300px" LkTop="250px"></ami:Lookup>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </ItemTemplate>
                                            <ItemStyle Font-Bold="False" Font-Italic="False" Font-Overline="False" Font-Strikeout="False"
                                                Font-Underline="False" HorizontalAlign="Right" />
                                        </asp:TemplateColumn>
                                        <asp:TemplateColumn HeaderText="Quantity">
                                            <ItemTemplate>
                                                <asp:TextBox runat="server" ID="Quantity" CssClass="textbox" MaxLength="9" Text='<%# DataBinder.Eval(Container.DataItem, "Quantity").ToString().Trim() %>'>
                                                </asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateColumn>
                                        <asp:TemplateColumn HeaderText="Uom">
                                            <ItemTemplate>
                                                <asp:TextBox runat="server" ID="Uom" CssClass="textbox" MaxLength="4" Text='<%# DataBinder.Eval(Container.DataItem, "Uom").ToString().Trim() %>'>
                                                </asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateColumn>
                                        <asp:TemplateColumn HeaderText="Parent Part No">
                                            <ItemTemplate>
                                                <asp:TextBox runat="server" ID="ParentPartNo" CssClass="textbox" MaxLength="30" Text='<%# DataBinder.Eval(Container.DataItem, "Parent_Part_No").ToString().Trim() %>'>
                                                </asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateColumn>
                                        <asp:TemplateColumn HeaderText="Last Shipment Sent">
                                            <ItemTemplate>
                                                <asp:TextBox runat="server" ID="LastShipmentSent" CssClass="textbox" MaxLength="10"
                                                    Text='<%# DataBinder.Eval(Container.DataItem, "Last_Shipment_Sent", "{0:d}").ToString().Trim() %>'>
                                                </asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateColumn>
                                        <asp:TemplateColumn HeaderText="Last Shipment Sent Time">
                                            <ItemTemplate>
                                                <table cellpadding="0" cellspacing="0">
                                                    <tr>
                                                        <td>
                                                            &nbsp;<asp:DropDownList ID="LastShipmentSentTimeHour" runat="server">
                                                            </asp:DropDownList>
                                                            <input id="hdnLastShipmentSentTimeHour" type="hidden" runat="server" value='<%# DataBinder.Eval(Container.DataItem, "Last_Shipment_Sent", "{0:hh}").ToString().Trim() %>'>
                                                        </td>
                                                        <td>
                                                            <div style="text-align: center; width: 5px; font-weight: bold">
                                                                :
                                                            </div>
                                                        </td>
                                                        <td>
                                                            <asp:DropDownList ID="LastShipmentSentTimeMin" runat="server">
                                                            </asp:DropDownList>
                                                            <input id="hdnLastShipmentSentTimeMin" type="hidden" runat="server" value='<%# DataBinder.Eval(Container.DataItem, "Last_Shipment_Sent", "{0:mm}").ToString().Trim() %>'>
                                                        </td>
                                                        <td>
                                                            <asp:DropDownList ID="LastShipmentSentTimeAMPM" runat="server">
                                                                <asp:ListItem>AM</asp:ListItem>
                                                                <asp:ListItem>PM</asp:ListItem>
                                                            </asp:DropDownList>
                                                            <input id="hdnLastShipmentSentTimeAMPM" type="hidden" runat="server" value='<%# DataBinder.Eval(Container.DataItem, "Last_Shipment_Sent", "{0:tt}").ToString().Trim() %>'>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </ItemTemplate>
                                        </asp:TemplateColumn>
                                        <asp:TemplateColumn HeaderText="Parent Plant Id">
                                            <ItemTemplate>
                                                <asp:TextBox runat="server" ID="ParentPlantId" CssClass="textbox" MaxLength="10"
                                                    Text='<%# DataBinder.Eval(Container.DataItem, "Parent_Plant_Id").ToString().Trim() %>'>
                                                </asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateColumn>
                                    </Columns>
                                </asp:DataGrid>
                            </div>
                            <div class="clearfix">
                            </div>
                            <div class="btn-new-block">
                                <asp:ImageButton ID="btnBottomPrevious" runat="server" CssClass="btn btn-btn" OnClick="btnPrevious_Click"
                                    title="Prev" CausesValidation="false" ImageUrl="../images/previous.png" data-toggle="tooltip"
                                    data-placement="top" Visible="false"></asp:ImageButton>
                                <asp:ImageButton ID="btnBottomNext" runat="server" CssClass="btn btn-btn" OnClick="btnNext_Click"
                                    title="Next" CausesValidation="false" ImageUrl="../images/next.png" data-toggle="tooltip"
                                    data-placement="top" Visible="false"></asp:ImageButton>
                            </div>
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

    <%-- <script src="../js/datatable/responsive.bootstrap.min.js"></script>

    <script src="../js/datatable/jquery.dataTables.min.js"></script>

    <script src="../js/datatable/dataTables.bootstrap.min.js"></script>

    <script src="../js/datatable/dataTables.responsive.min.js"></script>--%>
    <link rel="stylesheet" href="<%= Page.ResolveUrl("~/css/Footable/footable.min.css") %>"
        type="text/css" />

    <script type="text/javascript" src="<%= Page.ResolveUrl("~/js/Footable/footable.min.js")%>"></script>

    <!-- IE10 viewport hack for Surface/desktop Windows 8 bug -->

    <script type="text/javascript" src="<%= Page.ResolveUrl("~/js/comman.js")%>"></script>

    <script type="text/javascript">
        $(function() {
            $(".gw-nav > li > a.trigger").on("click", function(e) {
                var current = $(this).next();
                current.toggle();
                e.stopPropagation();
            });
        });

        // datepicker
        $('#datepicker').datepicker({
            autoclose: true
        });

        $('.timepicker-default').timepicker();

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

            //new resonsive table

            var $span = $("#dgDetail");
            if ($('#dgDetail tr').length > 0) {
                $('#dgDetail td table')

                if ($span.has("tbody")) $span.find("tbody").children().unwrap();
                $span.find("tr:first").wrap("<thead />");
                //$span.find("tr").not(":first").wrapAll("<tbody />");

                $span.find("tr.item").wrapAll("<tbody />");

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
