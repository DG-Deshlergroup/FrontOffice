<%@ Page Language="C#" AutoEventWireup="true" CodeFile="frmreports.aspx.cs" Inherits="Edi_frmreports" %>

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

    <script type="text/javascript" language="javascript">
        function PrintEdiReports() {
            if (detectIE()) {
                v1 = window.showModalDialog("webedireport.aspx", "", "dialogHeight:650px;dialogWidth:950px;dialogTop:50px;dialogLeft:25px;edge:Raised;center:Yes;status:no;resizable:yes;help:no;scroll:no;");
            }
            else {
                v1 = window.open("webedireport.aspx", "", "height=600, width=800, top=100, left=50, resizable=yes, menubar=no");
            }
        }
        function PrintMplReport() {
            if (detectIE()) {
                v1 = window.showModalDialog("frmhondawebmpl.aspx", "", "dialogHeight:600px;dialogWidth:800px;dialogTop:100px;dialogLeft:50px;edge:Raised;center:Yes;status:no;resizable:yes;help:no;scroll:no;");
            }
            else {
                v1 = window.open("frmhondawebmpl.aspx", "", "height=600, width=800, top=100, left=50, resizable=yes, menubar=no");
            }
        }
        function Print856Report() {
            if (detectIE()) {
                v1 = window.showModalDialog("frameinbound856report.aspx?I", "", "dialogHeight:600px;dialogWidth:800px;dialogTop:100px;dialogLeft:50px;edge:Raised;center:Yes;status:no;resizable:yes;help:no;scroll:no;");
            }
            else {
                v1 = window.open("frameinbound856report.aspx?I", "", "height=600, width=800, top=100, left=50, resizable=yes, menubar=no");
            }
        }
        function Print856SteelReport() {
            if (detectIE()) {
                v1 = window.showModalDialog("frameinbound856report.aspx?S", "", "dialogHeight:600px;dialogWidth:800px;dialogTop:100px;dialogLeft:50px;edge:Raised;center:Yes;status:no;resizable:yes;help:no;scroll:no;");
            }
            else {
                v1 = window.open("frameinbound856report.aspx?S", "", "height=600, width=800, top=100, left=50, resizable=yes, menubar=no");
            }
        }
        function PrintReleaseDifference() {
            if (detectIE()) {
                v1 = window.showModalDialog("framereleasedifference.aspx", "", "dialogHeight:600px;dialogWidth:800px;dialogTop:100px;dialogLeft:50px;edge:Raised;center:Yes;status:no;resizable:yes;help:no;scroll:no;");
            }
            else {
                v1 = window.open("framereleasedifference.aspx", "", "height=600, width=800, top=100, left=50, resizable=yes, menubar=no");
            }
        }
        function Print810Report() {
            if (detectIE()) {
                v1 = window.showModalDialog("frminvoice810webreport.aspx", "", "dialogHeight:600px;dialogWidth:800px;dialogTop:100px;dialogLeft:50px;edge:Raised;center:Yes;status:no;resizable:yes;help:no;scroll:no;");
            }
            else {
                v1 = window.open("frminvoice810webreport.aspx", "", "height=600, width=800, top=100, left=50, resizable=yes, menubar=no");
            }
        }

        function PrintHmmaDcrRept() {
            if (detectIE()) {
                v1 = window.showModalDialog("frmhmmadcr.aspx", "", "dialogHeight:600px;dialogWidth:800px;dialogTop:100px;dialogLeft:50px;edge:Raised;center:Yes;status:no;resizable:yes;help:no;scroll:no;");
            }
            else {
                v1 = window.open("frmhmmadcr.aspx", "", "height=600, width=800, top=100, left=50, resizable=yes, menubar=no");
            }
        }
        
        function detectIE() {
            var ua = window.navigator.userAgent; // Only IE can use modal - mark 1/15/15
            if ((ua.indexOf('MSIE ') > -1) || (ua.indexOf('Trident/') > -1))
                return true;
            else
                return false;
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
<body>
    <form id="form1" runat="server" class="form-horizontal">
   <%-- <nav class="navbar navbar-inverse navbar-fixed-top" role="navigation">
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
                        <li><a href="asn"><i aria-hidden="true" class="fa fa-caret-right"></i>ASN Maintenance</a>
                        </li>
                        <li class="active"><a href="purgeedi"><i aria-hidden="true" class="fa fa-caret-right">
                        </i>Document Manager</a> </li>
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
                         <li><a href="frmdocumentcleanup.aspx">Purge EDI</a></li>
                        <li><a href="frmedireport.aspx">Reports</a></li>
                        <li class="active"><a href="frmreports.aspx">Custom Reports</a></li>
                        <li><a href="frminquiries.aspx">Inquiries</a></li>
                        <li><a href="frmwebedihistreport.aspx">History Reports</a></li>
                    </ul>
                    <div class="tab-content erp_tab_content">
                        <div role="tabpanel" class="tab-pane fade in active" id="transsets">
                            <div class="col-md-6">
                                <table class="table">
                                    <thead>
                                        <tr>
                                            <th>
                                                Custom Reports
                                            </th>
                                        </tr>
                                    </thead>
                                    <tbody>
                                        <tr>
                                            <td>
                                                <span style="cursor: pointer; cursor: hand;" onmouseover="javascript:this.style.color='#E62018'"
                                                    onclick="Print810Report()" onmouseout="javascript:this.style.color='midnightblue'">
                                                    OUTBOUND 810</span>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <span style="cursor: pointer; cursor: hand;" onmouseover="javascript:this.style.color='#E62018'"
                                                    onclick="PrintMplReport()" onmouseout="javascript:this.style.color='midnightblue'">
                                                    HONDA MPL</span>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <span style="cursor: pointer; cursor: hand;" onmouseover="javascript:this.style.color='#E62018'"
                                                    onclick="Print856Report()" onmouseout="javascript:this.style.color='midnightblue'">
                                                    INBOUND 856</span>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <span style="cursor: pointer; cursor: hand;" onmouseover="javascript:this.style.color='#E62018'"
                                                    onclick="Print856SteelReport()" onmouseout="javascript:this.style.color='midnightblue'">
                                                    STEEL RECEIVING</span>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <span style="cursor: pointer; cursor: hand;" onmouseover="javascript:this.style.color='#E62018'"
                                                    onclick="PrintReleaseDifference()" onmouseout="javascript:this.style.color='midnightblue'">
                                                    RELEASE DIFFERENCE</span>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <span style="cursor: pointer; cursor: hand;" onmouseover="javascript:this.style.color='#E62018'"
                                                    onclick="PrintHmmaDcrRept()" onmouseout="javascript:this.style.color='midnightblue'">
                                                    HMMA DCR</span>
                                            </td>
                                        </tr>
                                    </tbody>
                                </table>
                            </div>
                            <div class="clearfix">
                            </div>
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

        });
         
    </script>

    </form>
</body>
</html>
