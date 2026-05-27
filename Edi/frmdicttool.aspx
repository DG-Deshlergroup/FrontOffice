<%@ Page Language="C#" AutoEventWireup="true" MaintainScrollPositionOnPostback="true"
    CodeFile="frmdicttool.aspx.cs" Inherits="FrontOffice.Edi.frmdicttool" %>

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
    <link rel="stylesheet" href="<%= Page.ResolveUrl("~/css/datatable/dataTables.bootstrap.min.css") %>"
        type="text/css" />
    <link rel="stylesheet" href="<%= Page.ResolveUrl("~/css/datatable/responsive.bootstrap.min.css") %>"
        type="text/css" />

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
                        <li><a href="parameters"><i aria-hidden="true" class="fa fa-caret-right">
                        </i>EDI System Setup</a> </li>
                        <li><a href="tplist"><i aria-hidden="true" class="fa fa-caret-right"></i>Trading
                            Partner</a> </li>
                        <li><a href="inbound"><i aria-hidden="true" class="fa fa-caret-right"></i>Processing</a>
                        </li>
                        <li class="active"><a href="transset"><i aria-hidden="true" class="fa fa-caret-right"></i>Dictionary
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
                       <li role="presentation"><a href="frmdictmaint.aspx">Trans. Sets</a></li>
                        <li role="presentation"><a href="frmsegmaint.aspx">Segments</a></li>
                        <li role="presentation"><a href="frmelemmaint.aspx">Elements</a></li>
                        <li role="presentation"><a href="frmsubelemmaint.aspx">Sub Element</a></li>
                        <li role="presentation" class="active"><a href="frmdicttool.aspx">Tools</a></li>
                    </ul>
                    <div class="tab-content erp_tab_content">
                        <div role="tabpanel" class="tab-pane fade in active" id="transsets">
                            <div class="col-md-12">
                                <asp:ImageButton ID="btnSave" AlternateText="Save" runat="server" ImageUrl="~/images/process.png">
                                </asp:ImageButton>
                                <asp:ImageButton ID="btnClear" runat="server" CausesValidation="false" ImageUrl="~/images/clear.png">
                                </asp:ImageButton>
                                <button id="btnToTop" title="Go to top" class="btn-top">
                                    <i class="fa fa-chevron-up"></i>
                                </button>
                            </div>
                            <div class="clearfix">
                            </div>
                            <hr class="hrmrg" />
                            <div class="col-md-12">
                                <asp:RadioButtonList ID="rblAction" runat="server" CssClass="radio_listing" AutoPostBack="True"
                                    RepeatDirection="Horizontal" OnSelectedIndexChanged="rblAction_SelectedIndexChanged"
                                    RepeatLayout="Flow">
                                    <asp:ListItem Value="CV" class="radio-inline">Copy Version</asp:ListItem>
                                    <asp:ListItem Value="CT" class="radio-inline">Copy Transaction Set</asp:ListItem>
                                    <asp:ListItem Value="DV" class="radio-inline">Delete Version</asp:ListItem>
                                    <asp:ListItem Value="DT" class="radio-inline">Delete Transaction Set</asp:ListItem>
                                </asp:RadioButtonList>
                                <div class="clearfix">
                                </div>
                            </div>
                            <div class="clearfix">
                            </div>
                            <hr class="hrmrg" />
                            <div class="col-sm-offset-1 col-sm-5">
                                <div class="form-group">
                                    <asp:Label ID="lblVersionNo" runat="server" CssClass="col-sm-3 col-xs-12 control-label"
                                        ToolTip="Version Lookup" Visible="False">Version No<span class="asterisk">*</span></asp:Label>
                                    <div class="col-sm-5">
                                        <asp:DropDownList ID="VersionNo" runat="server" CssClass="dropdown" AutoPostBack="True"
                                            Visible="False" OnSelectedIndexChanged="VersionNo_SelectedIndexChanged">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfvVersionNo" runat="server" ControlToValidate="VersionNo"
                                            InitialValue="-Select One-" Enabled="true" ErrorMessage = "Version No is required" Display="Dynamic"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                            </div>
                            <div class="col-sm-6">
                                <div class="form-group">
                                    <asp:Label ID="lblToVersion" runat="server" CssClass="col-sm-3 col-xs-12 control-label"
                                        Visible="False">To Version No<span class="asterisk">*</span></asp:Label>
                                    <div class="col-sm-5">
                                        <asp:TextBox ID="NewVersionNo" runat="server" CssClass="form-control" MaxLength="12"
                                            Visible="False"></asp:TextBox><asp:RequiredFieldValidator ID="rfvToVersionNo" runat="server"
                                                ErrorMessage="To Version No is required" ControlToValidate="NewVersionNo" Enabled="false" Display="Dynamic"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                            </div>
                            <div class="clearfix">
                            </div>
                            <div class="col-sm-offset-1 col-sm-5">
                                <div class="form-group">
                                    <asp:Label ID="lblTransSetId" runat="server" CssClass="col-sm-3 col-xs-12 control-label"
                                        ToolTip="Trans Set Id Lookup" Visible="False">Trans Set Id<span class="asterisk">*</span></asp:Label>
                                    <div class="col-sm-5">
                                        <asp:DropDownList ID="TransSetId" runat="server" CssClass="dropdown" Visible="False">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfvTransSetId" runat="server" ErrorMessage="Trans Set Id is required" ControlToValidate="TransSetId"
                                            InitialValue="-Select One-" Enabled="true" Display="Dynamic"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                            </div>
                            <div class="col-sm-6">
                                <div class="form-group">
                                    <asp:Label ID="lblToTransSetId" runat="server" CssClass="col-sm-3 col-xs-12 control-label"
                                        Visible="False">To Trans Set Id<span class="asterisk">*</span></asp:Label>
                                    <div class="col-sm-5">
                                        <asp:TextBox ID="NewTransSetId" runat="server" CssClass="form-control" MaxLength="4"
                                            Visible="False"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfvToTransSetId" runat="server" ErrorMessage="To Trans Set Id is required"
                                            ControlToValidate="NewTransSetId" Enabled="false" Display="Dynamic"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                            </div>
                            <div class="clearfix">
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
  <%--      <footer>© 2016 . All rights reserved. </footer>--%>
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

    <script type="text/javascript" src="<%= Page.ResolveUrl("~/js/datatable/responsive.bootstrap.min.js")%>"></script>

    <script type="text/javascript" src="<%= Page.ResolveUrl("~/js/datatable/jquery.dataTables.min.js")%>"></script>

    <script type="text/javascript" src="<%= Page.ResolveUrl("~/js/datatable/dataTables.bootstrap.min.js")%>"></script>

    <script type="text/javascript" src="<%= Page.ResolveUrl("~/js/datatable/dataTables.responsive.min.js")%>"></script>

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
