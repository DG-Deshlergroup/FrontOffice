<%@ Page Language="C#" AutoEventWireup="true" CodeFile="frmmfgsourcemaint.aspx.cs"
    Inherits="FrontOffice.Edi.frmmfgsourcemaint" MaintainScrollPositionOnPostback="true" %>

<%@ Register TagPrefix="ami" Namespace="AMI.Parts" Assembly="AMI.Parts" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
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
            <div class="content_box  atw-p0 content_box_new" style="margin-left:-5px;margin-top:20px;height:100%;">
                <div>
                    <!-- Nav tabs -->
                    <ul class="nav nav-tabs erp_tabs" role="tablist">
                       <li><a href="frmasnmaintenance.aspx">ASN</a></li>
                        <li><a href="frminventoryadvicemaintenance.aspx">Inventory Advice</a></li>
                        <li><a href="frmshipto.aspx">Ship TO</a></li>
                        <li><a href="frmasnserial.aspx">Serial</a></li>
                        <li class="active"><a href="frmmfgsourcemaint.aspx">T.P.Sources</a></li>
                        <li><a href="frmheatmaster.aspx">Heat Master</a></li>
                    </ul>
                    <div class="tab-content erp_tab_content">
                        <div role="tabpanel" class="tab-pane fade in active" id="transsets">
                            <div class="col-md-12">
                                <asp:ImageButton ID="btnSave" runat="server" ImageUrl="../images/Save.png" OnClick="btnSave_Click">
                                </asp:ImageButton>
                                <asp:ImageButton ID="btnClear" runat="server" CausesValidation="false" ImageUrl="../images/Clear.png"
                                    OnClick="btnClear_Click"></asp:ImageButton>
                                <asp:ImageButton ID="btnDelete" runat="server" CausesValidation="false" ImageUrl="../images/Delete.png"
                                    OnClick="btnDelete_Click"></asp:ImageButton>
                                <a class="btn btn-print print_rgt_btn" id="lnkPrint" href="../FormReport.aspx?Ec">Print</a>
                                <button id="btnToTop" title="Go to top" class="btn-top">
                                    <i class="fa fa-chevron-up"></i>
                                </button>
                            </div>
                            <div class="clearfix">
                            </div>
                            <hr class="hrmrg" />
                            <div class="col-sm-4">
                                <div class="form-group">
                                    <label class="col-lg-5 col-xs-12 control-label" for="server">
                                        ASN Supplier<span class="asterisk">*</span></label>
                                    <div class="col-lg-5 col-xs-10">
                                        <asp:TextBox ID="txtAsnSupl" runat="server" CssClass="form-control" AutoPostBack="True"
                                            OnTextChanged="txtAsnSupl_TextChanged" CausesValidation="True"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfvAsnSupl" runat="server" Display="Dynamic" ControlToValidate="txtAsnSupl"
                                            ErrorMessage="ASN Supplier Code is required"></asp:RequiredFieldValidator>
                                    </div>
                                    <div class="col-lg-2 col-xs-2 amidivpadd0">
                                        <ami:Lookup ID="lkpAsnSupplier" runat="server" CssClass="search_icon_content" ImageUrl="../images/search.png"
                                            LkWidth="300px" ControlId="txtAsnSupl" LkSql="SELECT Asn_Supplier, Mfg_Source FROM EDI80005"
                                            LookUpPostBack="True"></ami:Lookup>
                                    </div>
                                </div>
                            </div>
                            <div class="col-sm-4">
                                <div class="form-group">
                                    <label class="col-lg-5 control-label" for="server">
                                        Mfg Source</label>
                                    <div class="col-lg-7 col-sm-12">
                                        <asp:TextBox ID="txtMfgSrc" runat="server" CssClass="form-control" MaxLength="18"
                                            AutoPostBack="True" OnTextChanged="txtMfgSrc_TextChanged"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="clearfix">
                            </div>
                            <div class="col-sm-4">
                                <div class="form-group">
                                    <label class="col-lg-5 control-label" for="server">
                                        Division Cd/Duns</label>
                                    <div class="col-lg-7 col-sm-12">
                                        <asp:TextBox ID="txtDivCd" runat="server" CssClass="form-control" MaxLength="14"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="col-sm-4">
                                <div class="form-group">
                                    <label class="col-lg-5 control-label" for="server">
                                        Comm Code(GM)</label>
                                    <div class="col-lg-7 col-sm-12">
                                        <asp:TextBox ID="txtCommCd" runat="server" CssClass="form-control" MaxLength="18"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="col-sm-4">
                                <div class="form-group">
                                    <label class="col-lg-3 control-label" for="server">
                                        Tp ID</label>
                                    <div class="col-lg-6 col-sm-12">
                                        <asp:DropDownList ID="ddlTpId" runat="server" CssClass="dropdown">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                            <div class="clearfix">
                            </div>
                            <div class="clearfix">
                            </div>
                            <input type="hidden" id="array_store" name="ArrayStore" value="" runat="server" />
                        </div>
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

    <%--<script src="../js/datatable/responsive.bootstrap.min.js"></script>

    <script src="../js/datatable/jquery.dataTables.min.js"></script>

    <script src="../js/datatable/dataTables.bootstrap.min.js"></script>

    <script src="../js/datatable/dataTables.responsive.min.js"></script>--%>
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

        });
              
    </script>

    </form>
</body>
</html>
