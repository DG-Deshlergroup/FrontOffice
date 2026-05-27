<%@ Page Language="C#" AutoEventWireup="true" CodeFile="frmspecialfields.aspx.cs"
    MaintainScrollPositionOnPostback="true" Inherits="FrontOffice.Edi.frmspecialfields" %>

<%@ Register TagPrefix="mbdb" Namespace="MetaBuilders.WebControls" Assembly="MetaBuilders.WebControls.DefaultButtons" %>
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
    <form id="frmContactInfo" runat="server" class="form-horizontal">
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
                        <li><a href="frmmapfilemaintout.aspx">Outbound Map</a></li>
                        <li><a href="frmcontactinfo.aspx">Contact Info</a></li>
                        <li class="active"><a href="frmspecialfields.aspx">Special Fields</a></li>
                    </ul>
                    <div class="tab-content erp_tab_content">
                        <!--Special Fields-->
                        <div id="special_fields">
                            <div class="col-sm-12">
                                <asp:ImageButton ID="btnEdit" AlternateText="Edit" runat="server" ImageUrl="~/images/edit.png">
                                </asp:ImageButton>
                                <asp:ImageButton ID="btnSave" Visible="False" AlternateText="Save" runat="server"
                                    ImageUrl="~/images/save.png"></asp:ImageButton>
                                <asp:ImageButton ID="btnClear" runat="server" CausesValidation="false" ImageUrl="~/images/clear.png">
                                </asp:ImageButton>
                                <asp:ImageButton ID="btnDelete" runat="server" CausesValidation="false" ImageUrl="~/images/delete.png">
                                </asp:ImageButton>
                                <button id="btnToTop" title="Go to top" class="btn-top">
                                    <i class="fa fa-chevron-up"></i>
                                </button>
                            </div>
                            <div class="clearfix">
                            </div>
                            <hr class="hrmrg" />
                            <!--Special Form Content-->
                            <%--<div class="col-sm-12 content_left_new">
                                <div class="form-horizontal">
                                    <label for="server" class="col-sm-2 control-label">
                                        Trading Partner</label>
                                    <div class="col-sm-2">
                                        <asp:DropDownList ID="TpId" runat="server" CssClass="dropdown" AutoPostBack="True"
                                            DataSource="<%# TradingPartnersList %>" OnSelectedIndexChanged="TpId_SelectedIndexChanged">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfvTradingPartner" runat="server" CssClass="m_sign"
                                            InitialValue="-Select One-" ErrorMessage="- Trading Partner is required" ControlToValidate="TpId">*</asp:RequiredFieldValidator>
                                    </div>
                                </div>
                            </div>--%>
                            <div class="col-sm-6">
                                <div class="form-group">
                                    <label class="col-lg-4 control-label" for="server">
                                        Trading Partner<span class="asterisk">*</span></label>
                                    <div class="col-lg-4">
                                        <asp:DropDownList ID="TpId" runat="server" CssClass="dropdown" AutoPostBack="True"
                                            DataSource="<%# TradingPartnersList %>" OnSelectedIndexChanged="TpId_SelectedIndexChanged">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfvTradingPartner" runat="server" InitialValue="-Select One-" ErrorMessage="Trading Partner is required" ControlToValidate="TpId" Display="Dynamic"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                            </div>
                            <div class="clearfix">
                            </div>
                            <hr class="hrmrg"></hr>
                            <div>
                                <div class="form-horizontal form-group trading_p_section">
                                    <div class="col-lg-12" id="dvtblHdr">
                                        <asp:Table ID="tblHdr" class="table border_none" rules="none" runat="server">
                                        </asp:Table>
                                    </div>
                                </div>
                            </div>
                            <div class="clearfix">
                            </div>
                            <div class="clearfix">
                            </div>
                            <div class="clearfix">
                            </div>
                            <div class="col-lg-4 col-sm-5">
                                <asp:CustomValidator ID="CustomValidator1" runat="server" Display="Dynamic"
                                    ClientValidationFunction="NameValidator"></asp:CustomValidator>
                            </div>
                        </div>
                        <!--Special form Edit-->
                    </div>
                    <!--Special Fields-->
                </div>
            </div>
        </div>
        <%--<asp:validationsummary id="ValidationSummary1" runat="server" HeaderText="The following errors were found:"
				ShowSummary="False" DisplayMode="List" ShowMessageBox="True"></asp:validationsummary>--%>
        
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

    <script type="text/javascript">        window.jQuery || document.write('<script src="<%= Page.ResolveUrl("~/js/jquery.min.js")%>"><\/script>')
        $(document).ready(function() {

            //            var s = $('#dvtblHdr').html();

            //            s = s.split('table').join('div');
            //            s = s.split('tbody').join('div');
            //            s = s.split('tr').join("div class='col-sm-12'");
            //            s = s.split('td').join('div');
            //            $('#dvtblHdr').html(s);


            var s = $('#dvtblHdr').html();

            s = s.split('table').join('div');
            s = s.split('tbody').join('div');
            s = s.split('tr').join("div class='col-sm-12 form-group'");
            s = s.split('td').join('div');
            $('#dvtblHdr').html(s);
        });
    </script>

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
