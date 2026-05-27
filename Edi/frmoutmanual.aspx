<%@ Page Language="C#" AutoEventWireup="true" CodeFile="frmoutmanual.aspx.cs" Inherits="FrontOffice.Edi.frmoutmanual" %>
<%@ Register Src="~/Edi/CommonModal.ascx" TagName="modal" TagPrefix="uc" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml" style="background-color: White;">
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
    <link rel="stylesheet" href="<%= Page.ResolveUrl("~/css/datepicker.css") %>" type="text/css" />
    <link rel="stylesheet" href="<%= Page.ResolveUrl("~/css/datatable/dataTables.bootstrap.min.css") %>"
        type="text/css" />
    <link rel="stylesheet" href="<%= Page.ResolveUrl("~/css/datatable/responsive.bootstrap.min.css") %>"
        type="text/css" />
    <link rel="stylesheet" href="<%= Page.ResolveUrl("~/style/form.css") %>" type="text/css" />
    
    <style type="text/css">
        thead
        {
            display:none;
        }
        .fixed-header
        {
           min-height:450px;
           max-height:550px; 
        }
    </style>

    <script type="text/javascript" language="javascript">
        window.onmessage = function(event) {
            // Check if the received message is 'tabClosed'
            if (event.data === 'tabClosed') {
                // Refresh the parent page when the child tab is closed
                //location.reload();
            }
        };

        function SetValue() {
            $.ajax({
                type: "POST",
                url: "../Edi/frmoutmanual.aspx/SetValues",
                data: '',
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(response) { },
                failure: function(response) {
                }
            });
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

        //Added Dynamic html checkbox  on document ready and used hidden field value to check/uncheck
        function addDynamicCheckBox() {
            var dataGridObjectId;
            if ($("#dgShipper").is(":visible")) {
                dataGridObjectId = "dgShipper";
            }
            else if ($("#dgIA").is(":visible")) {
                dataGridObjectId = "dgIA";
            }
            var tableTdControl = $("#" + dataGridObjectId + " " + "tr:first-child th:first-child,.static_tbl tr:first-child th:first-child");
            var $this = $(tableTdControl);
            if ($("#hdnIsCheckedAll").val() == "0")
                $($this).html('<input type="checkbox" class="chk-select-all" title="Click to select all" data-placement="right">&nbsp;&nbsp;Select');
            else
                $($this).html('<input type="checkbox" class="chk-select-all" title="Click to Check/Uncheck all" checked>&nbsp;&nbsp;Select')

            $("#" + dataGridObjectId + " " + "tr:first-child th:first-child .chk-select-all").tooltip();
            PageChange();
        }
    </script>

</head>
<body>
    <form id="Form1" method="post" runat="server">
    <uc:modal ID="ucModal" runat="server" />
    <asp:HiddenField ID="hdfIsDelete" runat="server" Value="0" />
    <asp:HiddenField ID="hdnIsCheckedAll" runat="server" Value="0" />
    <asp:HiddenField ID="hdnTrasValue" runat="server" Value="-1" />
    <asp:HiddenField ID="hdnSelectionValue" runat="server" Value="-1" />
    <asp:HiddenField ID="hdnRefresh" runat="server" Value="0" />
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
                        <li><a href="tplist"><i aria-hidden="true" class="fa fa-caret-right"></i>Trading
                            Partner</a> </li>
                        <li class="active"><a href="inbound"><i aria-hidden="true" class="fa fa-caret-right">
                        </i>Processing</a> </li>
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
            <div class="page_heading page_heading_new" style="margin-left: 0px; width: 99%; padding: 0px;">
                <h1 id="headerTitle" runat="server">
                </h1>
            </div>
        </div>
        <div class="main_content" style="background-color: White;">
            <div class="content_box atw-p0 content_box_new" style="margin-left: -5px; margin-top: 20px;
                height: 100%;">
                <div>
                    <!-- Nav tabs -->
                    <ul class="nav nav-tabs erp_tabs" role="tablist">
                        <li><a href="frminmanual.aspx">Inbound</a></li>
                        <li class="active"><a href="frmoutmanual.aspx">Outbound</a></li>
                        <li><a href="frmoutbound810.aspx">Outbound 810</a></li>
                        <li><a href="frmSearchEDI.aspx">search</a></li>
                    </ul>
                    <div class="tab-content erp_tab_content" id="pnltblBtn" runat="server" visible="false">
                        <!--outbound-->
                        <div id="outbound">
                            <div class="col-sm-5">
                                <asp:ImageButton ID="btnProcess" runat="server" ImageUrl="../images/process.png"
                                    OnClick="btnProcess_Click" OnClientClick="ShowLoader();"></asp:ImageButton>
                                <asp:ImageButton ID="btnClear" runat="server" CausesValidation="False" ImageUrl="../images/clear.png"
                                    OnClick="btnClear_Click"></asp:ImageButton>
                                <asp:ImageButton ID="btnDelete" runat="server" ImageUrl="../images/delete.png" OnClick="btnDelete_Click">
                                </asp:ImageButton>
                                <button id="btnClearAll" type="button" onserverclick="btnClearAll_Click" runat="server"
                                    style="display: none;">
                                </button>
                                <button id="btnToTop" title="Go to top" class="btn-top">
                                    <i class="fa fa-chevron-up"></i>
                                </button>
                            </div>
                            <div class="col-sm-7 search-part">
                            <div class"row">
                                <div class="col-sm-4">
                                    <asp:DropDownList ID="ddlSearchField" CssClass="dropdown" runat="server">
                                    <asp:ListItem Value="-1" Selected="True">--Select Search Field --</asp:ListItem>
                                    <asp:ListItem Value="Ship_To">Ship To</asp:ListItem>
                                    <asp:ListItem Value="Tp_Id">Trading Partner</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <div class="col-sm-5">
                                    <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" placeholder="enter search field value"
                                        autocomplete="off"></asp:TextBox>
                                    <%--<asp:RequiredFieldValidator ID="rfvSearch" runat="server" ControlToValidate="txtSearch"
                                        Display="Dynamic" ValidationGroup="searchvalidate" ErrorMessage="Search field value is required"></asp:RequiredFieldValidator>--%>
                                </div>
                                <div class="col-sm-3">
                                <asp:Button ID="btnSearch" runat="server" CssClass="btn btn-print pull-right" Text="Search"
                                    OnClick="btnSearch_click" OnClientClick=" return searchValidation();"></asp:Button> <%--ValidationGroup="searchvalidate"--%>
                                   <asp:Button ID="btnClearSearch" runat="server" CssClass="btn btn-print pull-right" Text="Clear Search"
                                    OnClick="btnClearSearch_click" OnClientClick="ShowLoader();"></asp:Button> 
                            </div>
                                
                            </div>
                            </div>
                            <div class="clearfix">
                            </div>
                            <hr class="hrmrg" />
                            <div class="col-sm-7 transite_content">
                                <asp:RadioButtonList ID="rblTrans" runat="server" AutoPostBack="True" CssClass="labels radio_btn_erp outbound_table_left"
                                    RepeatDirection="Horizontal" OnSelectedIndexChanged="rblTrans_SelectedIndexChanged">
                                    <asp:ListItem>846</asp:ListItem>
                                    <asp:ListItem>856</asp:ListItem>
                                </asp:RadioButtonList>
                                <asp:RadioButtonList ID="rblSelection" runat="server" CssClass="labels radio_btn_erp outbound_table_left"
                                    AutoPostBack="True" RepeatDirection="Horizontal" OnSelectedIndexChanged="rblSelection_SelectedIndexChanged">
                                    <asp:ListItem Value="New">New</asp:ListItem>
                                    <asp:ListItem Value="History">History</asp:ListItem>
                                </asp:RadioButtonList>
                                <div class="sid_search_content_c" id="PanelGoTo" runat="server">
                                    <asp:Label ID="lblGoTo" runat="server" CssClass="control-label-Search" Text="SID Search:"></asp:Label>
                                    <asp:TextBox ID="txtGoTo" runat="server" CssClass="small_txtbox"></asp:TextBox>&nbsp;
                                    <asp:Button ID="btnGoTo" CssClass="btn ok_btn btn-print" runat="server" Text="Go"
                                        OnClick="btnGoTo_Click" />
                                    &nbsp;<asp:Button ID="btnReset" CssClass="btn btn-print" runat="server" OnClick="btnReset_Click"
                                        Text="Reset" />
                                </div>
                            </div>
                            <div class="col-sm-5 transit_files">
                                <asp:Button ID="btnExport" runat="server" Text="Export" CssClass="btn btn-print btn_export"
                                    OnClick="btnExport_Click" OnClientClick="ShowLoader();"></asp:Button>
                                <asp:Label ID="LabelCount" runat="server" BorderStyle="None"></asp:Label>
                                <asp:Button ID="btnTransmit" runat="server" Text="Transmit" CssClass="btn btn-print btn_transmit"
                                    OnClick="btnTransmit_Click" CausesValidation="False"></asp:Button>
                                <asp:Button ID="btnCancelTransmit" runat="server" Text="Cancel Transmit Files" CssClass="btn btn-print" Style="margin-top:5px;"
                                    CausesValidation="False"></asp:Button>
                            </div>
                            <div class="clearfix">
                            </div>
                            <hr class="hrmrg" />
                            <div class="col-lg-12" runat="server" id="PanelGrid">
                                <div class="btn-new-block">
                                    <div class="row" style="display:none">
                                        <div class="col-sm-6">
                                            <asp:ImageButton ID="btnTopPrev" runat="server" CssClass="btn btn-btn padd15" OnClick="btnPrevious_Click"
                                                title="Prev" CausesValidation="false" ImageUrl="../images/previous.png" data-toggle="tooltip"
                                                data-placement="top" Visible="false"></asp:ImageButton>
                                            <asp:ImageButton ID="btnTopNext" runat="server" CssClass="btn btn-btn padd15" OnClick="btnNext_Click"
                                                title="Next" CausesValidation="false" ImageUrl="../images/next.png" data-toggle="tooltip"
                                                data-placement="top" Visible="false"></asp:ImageButton>
                                        </div>
                                        <div class="col-sm-5">
                                           <asp:Label ID="lblTopRowCount" style="float:right;padding-top:25px;" runat="server"></asp:Label>
                                        </div>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-8">                                       
                                    </div>
                                    <div class="col-sm-2">
                                       <asp:Label ID="lblTotalRecords" style="float:right;padding-top:25px;" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-2">
                                       <asp:Label ID="lblPageCount" style="float:right;padding-top:25px;" runat="server"></asp:Label>
                                    </div>
                                </div>
                                <%--<div id="staticheader">
                                </div>--%>
                                <div class="table-responsive fixed-header">
                                    <%--  <asp:Panel ID="Panel856" runat="server" >--%>
                                    <asp:DataGrid ID="dgShipper" runat="server" CssClass="footable table table-striped table-bordered dt-responsive nowrap"
                                        AllowSorting="True" AutoGenerateColumns="False" AllowPaging="true" PageSize="10" OnPageIndexChanged="dgShipper_PageIndexChanged">
                                        <PagerStyle Mode="NumericPages" HorizontalAlign="Right" Position="TopAndBottom"/>
                                        <SelectedItemStyle CssClass="select"></SelectedItemStyle>
                                        <AlternatingItemStyle CssClass="alter"></AlternatingItemStyle>
                                        <ItemStyle CssClass="item"></ItemStyle>
                                        <HeaderStyle CssClass="head"></HeaderStyle>
                                        <FooterStyle CssClass="foot"></FooterStyle>
                                        <Columns>
                                            <asp:TemplateColumn HeaderText="Select">
                                                <ItemTemplate>
                                                    <asp:CheckBox ID="chbSelect" CssClass="checkbox_alignasn" runat="server" Enabled='<%# (DataBinder.Eval(Container.DataItem, "Ready_To_Send").ToString().Trim() == "true")?true:false %>'
                                                        Checked='<%# DataBinder.Eval(Container.DataItem, "Selection")%>'></asp:CheckBox>
                                                </ItemTemplate>
                                            </asp:TemplateColumn>
                                            <asp:TemplateColumn HeaderText="Ready">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="ReadyToSend" CommandArgument='<%# DataBinder.Eval(Container.DataItem, "Shipper_Num") %>'
                                                        runat="server" Text='<%# (DataBinder.Eval(Container.DataItem, "Ready_To_Send").ToString().Trim() == "true")?"Yes":"No" %>'
                                                        CausesValidation='False'>
                                                    </asp:LinkButton>
                                                </ItemTemplate>
                                            </asp:TemplateColumn>
                                            <asp:HyperLinkColumn DataNavigateUrlField="Shipper_Num" DataNavigateUrlFormatString="frmasnmaintenance.aspx?{0}"
                                                DataTextField="Shipper_Num" SortExpression="Shipper_Num" HeaderText="Shipper Num">
                                            </asp:HyperLinkColumn>
                                            <asp:HyperLinkColumn DataTextField="Ship_Date" HeaderText="Ship Date" SortExpression="Ship_Date">
                                                <%--<ItemStyle Wrap="false" />--%>
                                            </asp:HyperLinkColumn>
                                            <asp:BoundColumn DataField="Cust_Code" HeaderText="Cust Code" SortExpression="Cust_Code"></asp:BoundColumn>
                                            <asp:HyperLinkColumn DataTextField="Ship_To" HeaderText="Ship To" SortExpression="Ship_To">
                                            </asp:HyperLinkColumn>
                                            <asp:HyperLinkColumn DataNavigateUrlField="Tp_Id" DataNavigateUrlFormatString="frmtradingpartners.aspx?Tp={0}"
                                                DataTextField="Tp_Id" SortExpression="Tp_Id" HeaderText="Trading Partner"></asp:HyperLinkColumn>
                                            <asp:HyperLinkColumn DataNavigateUrlField="File_Id" DataNavigateUrlFormatString="frminmanualviewfile.aspx?FileId={0}&amp;FileType=out"
                                                DataTextField="File_Name" HeaderText="File Name"></asp:HyperLinkColumn>
                                            <asp:HyperLinkColumn DataNavigateUrlField="File_Id" DataNavigateUrlFormatString="frminmanualviewfile.aspx?FileId={0}&amp;FileType=out"
                                                DataTextField="File_Size" HeaderText="File Size"></asp:HyperLinkColumn>
                                            <%--<asp:BoundColumn DataField="Create_Date" HeaderText="Create Date" DataFormatString="{0:g}">
                                            <ItemStyle Wrap="False"></ItemStyle>
                                        </asp:BoundColumn>--%>
                                            <asp:HyperLinkColumn DataTextField="Create_Date" HeaderText="Create Date" SortExpression="Create_Date">
                                            </asp:HyperLinkColumn>
                                        </Columns>
                                        <%--<PagerStyle HorizontalAlign="Right" Mode="NumericPages"></PagerStyle>--%>
                                    </asp:DataGrid>
                                    <%--	</asp:Panel>--%>
                                    <%--<asp:Panel ID="Panel846" runat="server" >--%>
                                    <asp:DataGrid ID="dgIA" runat="server" CssClass="footable table table-striped table-bordered dt-responsive nowrap"
                                        AllowSorting="True" AutoGenerateColumns="False" AllowPaging="true" PageSize="10" OnPageIndexChanged="dgIA_PageIndexChanged">
                                        <PagerStyle Mode="NumericPages" Position="TopAndBottom" NextPageText="Next" PrevPageText="Prev" HorizontalAlign="Right" PageButtonCount="20" />
                                        <SelectedItemStyle CssClass="select"></SelectedItemStyle>
                                        <AlternatingItemStyle CssClass="alter"></AlternatingItemStyle>
                                        <ItemStyle CssClass="item"></ItemStyle>
                                        <HeaderStyle CssClass="head"></HeaderStyle>
                                        <FooterStyle CssClass="foot"></FooterStyle>
                                        <Columns>
                                            <asp:TemplateColumn HeaderText="Select">
                                                <ItemTemplate>
                                                    <asp:CheckBox ID="chbSelect" runat="server" Enabled='<%# (DataBinder.Eval(Container.DataItem, "Ready_To_Send").ToString().Trim() == "true")?true:false %>'
                                                        Checked='<%# DataBinder.Eval(Container.DataItem, "Selection")%>'></asp:CheckBox>
                                                </ItemTemplate>
                                            </asp:TemplateColumn>
                                            <asp:TemplateColumn HeaderText="Ready">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="ReadyToSend" CommandArgument='<%# DataBinder.Eval(Container.DataItem, "Shipper_Num") %>'
                                                        runat="server" Text='<%# (DataBinder.Eval(Container.DataItem, "Ready_To_Send").ToString().Trim() == "true")?"Yes":"No" %>'
                                                        CausesValidation='False'>
                                                    </asp:LinkButton>
                                                </ItemTemplate>
                                            </asp:TemplateColumn>
                                            <asp:HyperLinkColumn DataNavigateUrlField="Shipper_Num" DataNavigateUrlFormatString="frmasnmaintenance.aspx?{0}"
                                                DataTextField="Shipper_Num" SortExpression="Shipper_Num" HeaderText="Shipper Num">
                                            </asp:HyperLinkColumn>
                                            <asp:HyperLinkColumn DataTextField="Ship_Date" HeaderText="Ship Date" SortExpression="Ship_Date">
                                                <%-- <ItemStyle Wrap="false" />--%>
                                            </asp:HyperLinkColumn>
                                            <asp:BoundColumn DataField="Cust_Code" HeaderText="Cust Code" SortExpression="Cust_Code"></asp:BoundColumn>
                                            <asp:HyperLinkColumn DataTextField="Ship_To" HeaderText="Ship To" SortExpression="Ship_To">
                                            </asp:HyperLinkColumn>
                                            <asp:HyperLinkColumn DataNavigateUrlField="Tp_Id" DataNavigateUrlFormatString="frmtradingpartners.aspx?Tp={0}"
                                                DataTextField="Tp_Id" SortExpression="Tp_Id" HeaderText="Trading Partner"></asp:HyperLinkColumn>
                                            <asp:HyperLinkColumn DataNavigateUrlField="File_Id" DataNavigateUrlFormatString="frminmanualviewfile.aspx?FileId={0}&amp;FileType=out"
                                                DataTextField="File_Name" HeaderText="File Name"></asp:HyperLinkColumn>
                                            <asp:HyperLinkColumn DataNavigateUrlField="File_Id" DataNavigateUrlFormatString="frminmanualviewfile.aspx?FileId={0}&amp;FileType=out"
                                                DataTextField="File_Size" HeaderText="File Size"></asp:HyperLinkColumn>
                                            <%--<asp:BoundColumn DataField="Create_Date" HeaderText="Create Date" DataFormatString="{0:g}">
                                            <ItemStyle Wrap="False"></ItemStyle>
                                        </asp:BoundColumn>--%>
                                            <asp:HyperLinkColumn DataTextField="Create_Date" HeaderText="Create Date" SortExpression="Create_Date">
                                            </asp:HyperLinkColumn>
                                        </Columns>
                                        <%--<PagerStyle HorizontalAlign="Right" Mode="NumericPages"></PagerStyle>--%>
                                    </asp:DataGrid>
                                </div>
                                <!-- New Window Content -->
                                <!-- New Window Content -->
                            </div>
                            <!--outbound-->
                            <div class="btn-new-block">
                                <div class="row" style="display:none">
                                <div class="col-sm-6">
                                <asp:ImageButton ID="btnPrevious" runat="server" CssClass="btn btn-btn" OnClick="btnPrevious_Click"
                                    title="Prev" CausesValidation="false" ImageUrl="../images/previous.png" data-toggle="tooltip"
                                    data-placement="top" Visible="false"></asp:ImageButton>
                                <asp:ImageButton ID="btnNext" runat="server" CssClass="btn btn-btn" OnClick="btnNext_Click"
                                    title="Next" CausesValidation="false" ImageUrl="../images/next.png" data-toggle="tooltip"
                                    data-placement="top" Visible="false"></asp:ImageButton>
                                </div>
                                <div class="col-sm-5">
                                    <asp:Label ID="lblBottomRowCount" style="float:right" runat="server"></asp:Label>
                                </div>
                                </div>
                            </div>
                            <div class="clearfix">
                            </div>
                             <div style="text-align: center;">
                                <asp:Label ID="lblMessage" runat="server" Visible="false" Style="font-size: 14px;
                                    font-weight: bold; color: Black;">No record found!!!</asp:Label>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <%--        <footer>© 2016 . All rights reserved. </footer>--%>
        <!-- /#page-content-wrapper -->
    </div>
     <div class="loaderpopup" data-backdrop="static" data-keyboard="false">
        <div class="center-display">
            <img src="../images/processing-wait.gif" alt="loader" />
        </div>
    </div>
    <!-- Modal to enter the password(for security purpose)-->
    <div class="modal fade" id="mysecurityCheckModal" aria-hidden="true" data-backdrop="static"
        data-keyboard="false">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-header">
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span></button>
                    <h4 class="modal-title">
                        EDI- Outbound Processing
                    </h4>
                </div>
                <div class="modal-body">
                    <div class="row">
                        <div class="col-sm-3" style="padding: 8px;">
                            Enter Password</div>
                        <div class="col-sm-5">
                            <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control pwd-enter" TextMode="Password"
                                placeholder="Enter Password"></asp:TextBox>
                            <img class="show-hide show-password" src="<%= Page.ResolveUrl("~/images/show.png") %>"
                                title="show password" />
                        </div>
                        <div class="col-sm-4">
                            <asp:Button ID="btnPassword" runat="server" CausesValidation="False" CssClass="btn btn-primary btn-viewOk"
                                OnClientClick="return ValidatePwd();" OnClick="btnPassword_Click" Text="Ok" />
                            <button type="button" class="btn btn-secondary" data-dismiss="modal">
                                Cancel</button>
                        </div>
                    </div>
                </div>
                <div class="modal-footer">
                    <p class="errormsg" style="color: Red;">
                    </p>
                </div>
            </div>
        </div>
    </div>    
    <!-- /#wrapper -->
    <div class="modal fade" id="CancelEdiTransmit" aria-hidden="true" data-backdrop="static"
        data-keyboard="false">
        <div class="modal-dialog">
            <div class="modal-content" style="width:450px;">
                <div class="modal-header">
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span></button>
                    <h4 class="modal-title">
                       Cancel Transmit Files
                    </h4>
                </div>
                <div class="modal-body">
                    <div class="row">                       
                        <div class="col-sm-12">
                            <div class="form-group">
                                    <label for="server" class="control-label r_label">
                                        Trading Partner<span class="asterisk">*</span></label>
                                    <div>
                                        <asp:DropDownList ID="ddlTp" runat="server" CssClass="dropdown" AutoPostBack="false"
                                            OnSelectedIndexChanged="ddlTp_SelectedIndexChanged" Visible="false">
                                        </asp:DropDownList>
                                        <div style="width:100%;height:125px; overflow:auto;">
                                            <asp:CheckBoxList ID="checkboxList" runat="server" AutoPostBack="false" Height="120px" Width="100%" RepeatColumns="2">
                                            </asp:CheckBoxList>
                                       </div>
                                    <label id="lblError" for="server" class="control-label r_label" style="display: none;
                                        color: Red;margin-top:10px;">
                                        Trading partner is required</label>                                                                              
                                    </div>
                                </div>
                             <asp:HiddenField ID="hdnTp" runat="server" Value="" />
                        </div>                        
                    </div>
                    <div class=row>
                    <div class="col-sm-6">
                             <asp:Button ID="btnRemove" runat="server" CausesValidation="False" CssClass="btn btn-primary btn-viewOk" Text="Remove Files" />
                            <asp:Button ID="btnRemoveFiles" runat="server" CausesValidation="False" CssClass="btn btn-primary btn-viewOk"
                                OnClick="btnRemove_Click" Text="Remove Files" style="display:none;"/>
                            <button type="button" class="btn btn-secondary" data-dismiss="modal">
                                Cancel</button>
                        </div>
                    </div>
                </div>
                <div class="modal-footer">
                    <%--<p class="errormsg" style="color: Red;">
                    </p>--%>
                </div>
            </div>
        </div>
    </div>   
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

    <!-- bootstrap datepicker -->

    <script type="text/javascript" src="<%= Page.ResolveUrl("~/js/bootstrap-datepicker.js")%>"></script>

    <script type="text/javascript" src="<%= Page.ResolveUrl("~/js/bootstrap-timepicker.js")%>"></script>

    <link rel="stylesheet" href="<%= Page.ResolveUrl("~/css/Footable/footable.min.css") %>"
        type="text/css" />

    <script type="text/javascript" src="<%= Page.ResolveUrl("~/js/Footable/footable.min.js")%>"></script>

    <!-- IE10 viewport hack for Surface/desktop Windows 8 bug -->

    <script type="text/javascript" src="<%= Page.ResolveUrl("~/js/comman.js")%>"></script>

    <script type="text/javascript">
        var v1 = null;
        var gridControl = "";

        $(function() {
            $(".gw-nav > li > a.trigger").on("click", function(e) {
                var current = $(this).next();
                current.toggle();
                e.stopPropagation();
            });
        });

        $(window).load(function() {
            addDynamicCheckBox();
        })

        $(document).on("keypress", "#txtSearch", function(e) {
            if ($(this).val() !== "") {
                if (e.keyCode == 13) {  // detect the enter key
                    e.preventDefault();

                    $('#btnSearch')[0].click(); // fire a btnSearch click
                }
            }
        })

        $(document).ready(function() {

            $("#ddlTp").on("change", function() {
                if ($(this).val() != "") {
                    $("#lblError").hide();
                }
                var str = $(this).val().split("(");
                var tpName = $.trim(str[0]);
                $("#hdnTp").val(tpName);
            });

            $('#checkboxList input[type="checkbox"]').change(function() {
                var checkedLength = $('#checkboxList input[type="checkbox"]:checked').length;
                if (checkedLength > 0) {
                    $("#lblError").hide();
                }
            });
            
            if ($("#dgShipper").is(":visible"))
                gridControl = "dgShipper";
            else
                gridControl = "dgIA";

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
            var $span = $('#' + gridControl);
            var h = $span.find('tr:first').html();
            $span.find('tr:first').remove();
            $span.find('thead').html("<tr>" + h + "</tr>");
            var s = $span.find('thead').html();
            if (s != undefined) {
                $span.find('thead').html(s.split('td').join('th'));
                var i = 0;
                $span.find('thead th').each(function() {

                    if (i == 2 || i == 0 || i == 1) {
                        if (i == 0)
                        { $(this).attr("data-class", "expand"); }
                    }
                    else { $(this).attr("data-hide", "phone"); }

                    $(this).attr("scope", "col");
                    i++;
                });
            }

            $span.footable();

            $span.find('tr:last td').removeClass("expand");



        });

        jQuery('#mywindow').click(function() {
            var win = window.open('', '', "width=800, height=600, scrollbars=yes");
            win.document.write('<html><head><link rel="stylesheet" type="text/css" href="<%= Page.ResolveUrl("~/css/style.css") %>"><link rel="stylesheet" type="text/css" href="<%= Page.ResolveUrl("~/css/custum.css") %>"><link rel="stylesheet" type="text/css" href="<%= Page.ResolveUrl("~/css/datepicker.css") %>">');
            win.document.write('<script src="<%= Page.ResolveUrl("~/js/jquery-2.2.3.min.js")%>"><\/script>');
            win.document.write('<script src="<%= Page.ResolveUrl("~/js/bootstrap.min.js")%>"><\/script>');
            win.document.write('<script src="<%= Page.ResolveUrl("~/js/bootstrap-timepicker.js")%>"><\/script>');
            win.document.write('<script src="<%= Page.ResolveUrl("~/js/comman.js")%>"><\/script></head><body>');
            win.document.write($("#windowcontent").html());
            win.document.write('</body></html>');
        });

        //Ready To send click on grid column click
        function ReadyToSendClick(sn) {
            var ua = window.navigator.userAgent; // Only IE can use modal - mark 1/15/15
            if ((ua.indexOf('MSIE ') > -1) || (ua.indexOf('Trident/') > -1)) {
                v1 = window.showModalDialog("../UserControl/ReadyToSend.aspx?Sn=" + sn + "&trans=856", "", "dialogHeight:700px;dialogWidth:1100px;dialogTop:150px;dialogLeft:100px;edge:Raised;center:Yes;status:no;resizable:yes;help:no;scroll:no;");
                return false;    //This is called to avoid the parent page refresh on calling the function
            }
            else {
                v1 = window.open("../UserControl/ReadyToSend.aspx?Sn=" + sn + "&trans=856", "", "height=700, width=1100 top=150, left=100, centerscreen=yes, resizable=yes, menubar=no");
                v1.focus();
                return false;
            }
        }

        //Transmit button click present on the right of the page
        function EdiTransmit() {
            SetValue();
            var ua = window.navigator.userAgent; // Only IE can use modal - mark 1/15/15
            if ((ua.indexOf('MSIE ') > -1) || (ua.indexOf('Trident/') > -1)) {
                v1 = window.showModalDialog("../UserControl/webeditransmit.aspx", "", "dialogHeight:400px;dialogWidth:500px;dialogTop:215px;dialogLeft:320px;edge:Raised;center:Yes;status:no;resizable:yes;help:no;scroll:no;");
                return false;
            }
            else {
                v1 = window.open("../UserControl/webeditransmit.aspx", "", "height=400, width=500, top=215, left=320, resizable=yes, menubar=no");
                return false;
            }
        }

        function CancelEdiTransmit() {
            $("#ddlTp").val("");
            $("#hdnTp").val("");
            $("#lblError").hide();
            $('#checkboxList input:checked').each(function() {
                $(this).prop("checked", false);
            });
            $("#CancelEdiTransmit").modal("show", { backdrop: 'static', keyboard: false });
            return false;
        }
        $("#btnRemove").on("click", function(e) {
            e.preventDefault();
            ValidateCancelTransmit();
        });
        
        function ValidateCancelTransmit() {

            // Initialize an empty array to store the selected values
            var selectedValues = [];

            // Use the :checked selector to target checked checkboxes inside the #checkboxList div
            $('#checkboxList input:checked').each(function() {
                // Add the value of each checked checkbox to the selectedValues array
                var labelText = $(this).next('label').text().trim();
                var str = labelText.split("(");
                var tpName = $.trim(str[0]);
                selectedValues.push(tpName);
            });

            //            if ($("#ddlTp").val() == "") {
            //                $("#lblError").show();
            //                return false;
            //            }
            if (selectedValues.length == 0) {
                $("#lblError").show();
                return false;
            }
            else {
                $("#lblError").hide();
                var tpName = "";
                for (var i = 0; i < selectedValues.length; i++) {
                    if (tpName == "") {
                        tpName = selectedValues[i] + ",";
                    }
                    else {
                        tpName += selectedValues[i] + ",";
                    }
                }
                if (tpName.endsWith(',')) {
                    tpName = tpName.slice(0, -1); // Remove the last character

                }
                $("#hdnTp").val(tpName);
                confirmModal("Cancel Transmit Files", "Are you sure you want to cancel transmit files?"); 
            }
        }

        function HideCancelTransmit(message) {
            if (message == 'Something went wrong!') {
                //HideLoader();
                showSuccessModal(message, false);
            }
            else {
                //HideLoader();
                $("#CancelEdiTransmit").modal("hide");
                showSuccessModal(message, true);
            }

        }
        // To refresh the page when the child window closes.
        var timer = setInterval(checkChildWindowIsClosed, 500);

        function checkChildWindowIsClosed() {
            if (v1 != null) {
                if (v1.closed) {
                    $("#<%=btnClearAll.ClientID %>")[0].click();
                    clearInterval(timer);
                }
            }
        }

        //TODO: To check/uncheck all checkboxes based on header checkbox check/uncheck
//        $(document).on("click", ".chk-select-all", function() {
//            var toCheck = false;
//            var ischecked = $(this).is(':checked');
//            if (ischecked) {
//                toCheck = true;
//                $("#hdnIsCheckedAll").val('1');
//            }
//            else
//                $("#hdnIsCheckedAll").val('0');

//            $('#' + gridControl + ' input[type="checkbox"]:visible').each(function() {
//                $(this).prop("checked", toCheck);
//            })

//        });
        $(document).on("click", ".fixed-header #dgIA tr.item", function() {
            CheckUncheck();
        });
        $(document).on("click", ".fixed-header #dgShipper tr.item", function() {
            CheckUncheck();
        });
        $(document).on("click", ".fixed-header #dgIA tr.alter", function() {
            CheckUncheck();
        });
        $(document).on("click", ".fixed-header #dgShipper tr.alter", function() {
            CheckUncheck();
        });
        $(document).on("click", ".fixed-header #dgIA tr[align='right'] td a", function() {
            ShowLoader();
        });
        $(document).on("click", ".fixed-header #dgShipper tr[align='right'] td a", function() {
            ShowLoader();
        });
        function CheckUncheck() {
            var rowCheckboxesCount = 0;
            var rowCheckboxesCheckedCount = 0;
            if ($("#dgShipper").is(":visible")) {
                rowCheckboxesCount = $("#<%=dgShipper.ClientID%> input[id*='chbSelect']:checkbox").length;
                //count total number of row checkboxes which are checked
                rowCheckboxesCheckedCount = $("#<%=dgShipper.ClientID%> input[id*='chbSelect']:checkbox:checked").length;

                if (rowCheckboxesCount == rowCheckboxesCheckedCount) {
                    $(".fixed-header #dgShipper tr.head").find('.chk-select-all').prop('checked', true);
                }
                else {
                    $(".fixed-header #dgShipper tr.head").find('.chk-select-all').prop('checked', false);
                }
            }
            else {
                rowCheckboxesCount = $("#<%=dgIA.ClientID%> input[id*='chbSelect']:checkbox").length;
                //count total number of row checkboxes which are checked
                rowCheckboxesCheckedCount = $("#<%=dgIA.ClientID%> input[id*='chbSelect']:checkbox:checked").length;
                if (rowCheckboxesCount == rowCheckboxesCheckedCount) {
                    $(".fixed-header #dgIA tr.head").find('.chk-select-all').prop('checked', true);
                }
                else {
                    $(".fixed-header #dgIA tr.head").find('.chk-select-all').prop('checked', false);
                }
            }
        }
//        $("#txtSearch").on("keyup", function() {
//            var value = $(this).val().toLowerCase();
//            $(".fixed-header #" + gridControl + " tr.item").filter(function() {
//                $(this).toggle($(this).text().toLowerCase().indexOf(value) > -1)
//            });
//            $(".fixed-header #" + gridControl + " tr.alter").filter(function() {
//                $(this).toggle($(this).text().toLowerCase().indexOf(value) > -1)
//            });

////            if ($(".fixed-header #" + gridControl + " thead tr.head").is(":hidden")) {
////                $('.fixed-header').css("margin-top", "45px");
////            }
////            else {
////                $('.fixed-header').css("margin-top", "0px");
////            }

//            //TODO: This is added since while searching from search textbox,
//            // column width was condensing(width decreasing)
//            //So externally defined width for all columns
//            
////            $(".fixed-header #" + gridControl + " tr td").each(function() {
////                $(this).css("width", "7%");
////            })

//            BindGridHead(gridControl, 'staticheader', 'search');
//        });

        $(window).load(function() {
            BindGridHead(gridControl, 'staticheader', 'nonsearch');
        });

        $(window).resize(function() {
            BindGridHead(gridControl, 'staticheader', 'search');
        });

        //TODO: To check/uncheck all checkboxes based on header checkbox check/uncheck
        $(document).on("click", ".chk-select-all", function() {
            var toCheck = false;
            var ischecked = $(this).is(':checked');
            if (ischecked) {
                toCheck = true;
                $("#hdnIsCheckedAll").val('1');
            }
            else
                $("#hdnIsCheckedAll").val('0');

            $('.fixed-header #' + gridControl + ' tr').each(function() {
                $(this).find('input[type="checkbox"]').prop("checked", toCheck);
            })
        });
        $(".show-password, .hide-password").click(function() {

            var titleMessage = "";
            var showImage = '<%= Page.ResolveUrl("~/images/show.png") %>';
            var hideImage = '<%= Page.ResolveUrl("~/images/hide.png") %>';
            if ($(this).hasClass("show-password")) {
                $(this).removeClass("show-password");
                $(this).addClass("hide-password");
                $(this).attr("src", hideImage);
                $('#<%= txtPassword.ClientID %>').attr("type", "text");
                titleMessage = "hide password";
            }
            else {
                $(this).removeClass("hide-password");
                $(this).addClass("show-password");
                $(this).attr("src", showImage);
                $('#<%= txtPassword.ClientID %>').attr("type", "password");
                titleMessage = "show password";
            }

            $(this).attr("data-original-title", titleMessage).tooltip();
        });
        $("input:radio[name='rblSelection']").click(function() {
            radioButtonSelection();
        });
        $("input:radio[name='rblTrans']").click(function() {
            radioButtonSelection();
        });
        function radioButtonSelection() {
            var rblSelectionButtons = $("#Form1 input:radio[name='rblSelection']");
            var selectedIndex = rblSelectionButtons.index(rblSelectionButtons.filter(':checked'));
            var rblTransButtons = $("#Form1 input:radio[name='rblTrans']");
            var transSelectedIndex = rblTransButtons.index(rblTransButtons.filter(':checked'));
            var hdnTranValue = parseInt($("#hdnTrasValue").val());
            var hdnSelectionValue = parseInt($("#hdnSelectionValue").val());
            if (selectedIndex > -1 && transSelectedIndex > -1 && (hdnTranValue != transSelectedIndex || hdnSelectionValue != selectedIndex)) {
                ShowLoader();
                
            }
            //alert("Selection -" + selectedIndex + " Trans -" + transSelectedIndex);
            $(".fixed-header #dgIA tr.head").find('.chk-select-all').prop('checked', false);
        }
        function searchValidation() {
            if ($.trim($('#ddlSearchField').val()) != "-1" && $.trim($('#txtSearch').val()) != "") {
                ShowLoader();
            }
            else {
                if ($.trim($('#ddlSearchField').val()) == "-1" && $.trim($('#txtSearch').val()) == "") {
                    alert('Please select search field and enter the field value');
                    return false;
                }
                else if ($.trim($('#ddlSearchField').val()) == "-1") {
                    alert('Please select search field');
                    return false;
                }
                else if ($.trim($('#txtSearch').val()) == "") {
                    alert('Please enter search field value.');
                    return false;
                }
            }
        }
        function PageChange() {
            if ($('.chk-select-all').is(':checked')) {
                CheckUncheck();
            }
            else {
                $('.fixed-header #dgShipper tr:visible').each(function() {
                    $(this).find('input[type="checkbox"]').prop("checked", false);
                });
            }
        }
        function confirmModal(title, message) {
            $("#ConfirmAlertModalHeaderLabel").text(title)
            $("#ConfirmAlertModalLabel").text(message)
            $('#ConfirmAlertModal').modal('show');
            modalConfirm(function(confirm) {
                if (confirm) {
                    $("#btnRemoveFiles").click();
                }
            });
        }
        var modalConfirm = function(callback) {
            $("#btnYesConfitm").on("click", function() {
                callback(true);
                $("#ConfirmAlertModal").modal('hide');
            });
            $("#btnNotConfitm").on("click", function() {
                callback(false);
                $("#ConfirmAlertModal").modal('hide');
            });
        };
    </script>

    </form>
</body>
</html>
