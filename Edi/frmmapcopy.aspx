<%@ Page Language="C#" AutoEventWireup="true" MaintainScrollPositionOnPostback="true"
    CodeFile="frmmapcopy.aspx.cs" Inherits="FrontOffice.Edi.frmmapcopy" %>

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

    <script type="text/javascript" language="javascript">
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
                        <li><a href="parameters"><i aria-hidden="true" class="fa fa-caret-right">
                        </i>EDI System Setup</a> </li>
                        <li><a href="tplist"><i aria-hidden="true" class="fa fa-caret-right"></i>Trading
                            Partner</a> </li>
                        <li class="active"><a href="inbound"><i aria-hidden="true" class="fa fa-caret-right"></i>Processing</a>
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
                    <div class="tab-content erp_tab_content">
                        <!--Inbound Map-->
                        <div id="inbound_map">
                            <!--From-->
                            <div>
                                <div class="col-sm-12 from_to">
                                    <label>
                                        From</label>
                                </div>
                                <div class="form-horizontal">
                                    <div class="col-sm-6">
                                        <div class="form-group">
                                            <label class="col-lg-4 control-label" for="server">
                                                Trading Partner</label>
                                            <div class="col-lg-8">
                                                <asp:DropDownList ID="TpId" runat="server" AutoPostBack="True" CssClass="dropdown"
                                                    OnSelectedIndexChanged="TpId_SelectedIndexChanged">
                                                </asp:DropDownList>
                                                <asp:RequiredFieldValidator ID="rfvTradingPartner" CssClass="m_sign" runat="server"
                                                    InitialValue="-Select One-" ErrorMessage="- Trading Partner is required" ControlToValidate="TpId">*</asp:RequiredFieldValidator>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="col-sm-6">
                                        <div class="form-group">
                                            <label class="col-lg-4 control-label" for="db">
                                                Trans Set ID</label>
                                            <div class="col-lg-8">
                                                <asp:DropDownList ID="TransSetId" runat="server" CssClass="dropdown">
                                                </asp:DropDownList>
                                                <asp:RequiredFieldValidator ID="rfvTransSetId" runat="server" InitialValue="-Select One-"
                                                    ErrorMessage="- Trans Set Id is required" ControlToValidate="TransSetId" CssClass="m_sign">*</asp:RequiredFieldValidator>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="clearfix">
                                    </div>
                                    <div class="col-sm-6">
                                        <div class="form-group">
                                            <label class="col-lg-4 control-label" for="server">
                                                Version No</label>
                                            <div class="col-lg-8">
                                                <asp:DropDownList ID="VersionNo" runat="server" CssClass="dropdown" AutoPostBack="True"
                                                    OnSelectedIndexChanged="VersionNo_SelectedIndexChanged">
                                                </asp:DropDownList>
                                                <asp:RequiredFieldValidator ID="rfvVersionNo" runat="server" InitialValue="-Select One-"
                                                    ErrorMessage="- Version No is required" ControlToValidate="VersionNo" CssClass="m_sign">*</asp:RequiredFieldValidator>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="clearfix">
                                    </div>
                                </div>
                            </div>
                            <!--To-->
                            <!--From-->
                            <div>
                                <div class="col-sm-12 from_to">
                                    <label>
                                        To</label>
                                </div>
                                <form class="form-horizontal">
                                <div class="col-sm-6">
                                    <div class="form-group">
                                        <label class="col-lg-4 control-label" for="server">
                                            Trading Partner</label>
                                        <div class="col-lg-8">
                                            <asp:DropDownList ID="ToTpId" CssClass="dropdown" runat="server" AutoPostBack="True"
                                                OnSelectedIndexChanged="ToTpId_SelectedIndexChanged">
                                            </asp:DropDownList>
                                            <asp:RequiredFieldValidator CssClass="m_sign" ID="rfvToTradingPartner" runat="server"
                                                InitialValue="-Select One-" ErrorMessage="- Trading Partner is required" ControlToValidate="ToTpId">*</asp:RequiredFieldValidator>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-sm-6">
                                    <div class="form-group">
                                        <label class="col-lg-4 control-label" for="db">
                                            Trans Set ID</label>
                                        <div class="col-lg-8">
                                            <asp:DropDownList ID="ToTransSetId" runat="server" CssClass="dropdown">
                                            </asp:DropDownList>
                                            <asp:RequiredFieldValidator ID="rfvToTransSetId" runat="server" InitialValue="-Select One-"
                                                ErrorMessage="- Trans Set Id is required" ControlToValidate="ToTransSetId" CssClass="m_sign">*</asp:RequiredFieldValidator>
                                        </div>
                                    </div>
                                </div>
                                <div class="clearfix">
                                </div>
                                <div class="col-sm-6">
                                    <div class="form-group">
                                        <label class="col-lg-4 control-label" for="server">
                                            Version No</label>
                                        <div class="col-lg-8">
                                            <asp:DropDownList ID="ToVersionNo" runat="server" CssClass="dropdown" AutoPostBack="True"
                                                OnSelectedIndexChanged="ToVersionNo_SelectedIndexChanged">
                                            </asp:DropDownList>
                                            <asp:RequiredFieldValidator ID="rfvToVersionNo" runat="server" InitialValue="-Select One-"
                                                ErrorMessage="- Version No is required" CssClass="m_sign" ControlToValidate="ToVersionNo">*</asp:RequiredFieldValidator>
                                        </div>
                                    </div>
                                </div>
                                <div class="clearfix">
                                </div>
                                </form>
                            </div>
                            <!--To-->
                            <div class="col-md-12">
                                <div class="btn_align">
                                    <asp:ImageButton ID="btnSave" runat="server" ImageUrl="../images/Process.png"></asp:ImageButton>
                                    <asp:ImageButton ID="btnClear" runat="server" CausesValidation="False" ImageUrl="../images/Clear.png">
                                    </asp:ImageButton>
                                    <asp:ImageButton ID="btnDone" runat="server" CausesValidation="False" ImageUrl="../images/done.png">
                                    </asp:ImageButton>
                                </div>
                            </div>
                            <div class="clearfix">
                            </div>
                            <div class="col-md-12">
                                <asp:CustomValidator CssClass="col-lg-4 control-label" ID="CustomValidator1" runat="server"
                                    ControlToValidate="TransSetId" ErrorMessage="Can't copy map from X12 to EDIFACT or vice-versa"
                                    ClientValidationFunction="TransSetValidation"></asp:CustomValidator></div>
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
