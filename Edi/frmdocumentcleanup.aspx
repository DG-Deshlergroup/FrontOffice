<%@ Page Language="C#" AutoEventWireup="true" CodeFile="frmdocumentcleanup.aspx.cs"
    Inherits="FrontOffice.Edi.frmdocumentcleanup" %>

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
                        <li><a href="transset"><i aria-hidden="true" class="fa fa-caret-right"></i>Dictionary
                            Maintenance</a> </li>
                        <li><a href="asn"><i aria-hidden="true" class="fa fa-caret-right"></i>ASN Maintenance</a>
                        </li>
                        <li class="active"><a href="purgeedi"><i aria-hidden="true" class="fa fa-caret-right"></i>Document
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
                        <li class="active"><a href="frmdocumentcleanup.aspx">Purge EDI</a></li>
                        <li><a href="frmedireport.aspx">Reports</a></li>
                        <li><a href="frmreports.aspx">Custom Reports</a></li>
                        <li><a href="frminquiries.aspx">Inquiries</a></li>
                        <li><a href="frmwebedihistreport.aspx">History Reports</a></li>
                    </ul>
                    <div class="tab-content erp_tab_content">
                        <div role="tabpanel" class="tab-pane fade in active" id="transsets">
                            <div class="col-md-12">
                                <asp:ImageButton ID="btnProcess" runat="server" ImageUrl="../images/Process.png">
                                </asp:ImageButton>
                                <asp:ImageButton ID="btnClear" runat="server" ImageUrl="../images/Clear.png"></asp:ImageButton>
                                <asp:ImageButton ID="btnBack" runat="server" ImageUrl="../images/btnBackLink.png">
                                </asp:ImageButton>
                            </div>
                            <div class="clearfix">
                            </div>
                            <hr />
                            <div class="col-sm-6">
                                <div class="form-group">
                                    <asp:Label ID="lblPurge" runat="server" CssClass="col-lg-4 control-label">Purge Documents:</asp:Label>
                                    <div class="col-lg-8">
                                        <asp:RadioButtonList ID="rdlDirection" runat="server" AutoPostBack="True" OnSelectedIndexChanged="rdlDirection_SelectedIndexChanged">
                                            <asp:ListItem Value="InOut">Inbound &amp; Outbound</asp:ListItem>
                                            <asp:ListItem Value="In">Inbound Only</asp:ListItem>
                                            <asp:ListItem Value="Out">Outbound Only</asp:ListItem>
                                            <asp:ListItem Value="Ship">Shippers</asp:ListItem>
                                            <asp:ListItem Value="Inv">Invoices</asp:ListItem>
                                        </asp:RadioButtonList>
                                    </div>
                                </div>
                            </div>
                            <div class="col-sm-6">
                                <div class="form-group">
                                    <asp:Label ID="lblTpId" runat="server" CssClass="col-lg-4 control-label">Trading Partner:</asp:Label>
                                    <div class="col-lg-5">
                                        <asp:DropDownList ID="TpId" runat="server" CssClass="dropdown" AutoPostBack="True">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                                <div class="form-group">
                                    <asp:Label ID="lblToShipper" runat="server" Visible="False" CssClass="col-lg-4 control-label">To Shipper:</asp:Label>
                                    <div class="col-lg-8">
                                        <asp:DropDownList ID="ToShipper" runat="server" CssClass="dropdown" AutoPostBack="True"
                                            Visible="False">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                            <div class="clearfix">
                            </div>
                            <div class="col-sm-6">
                                <div class="form-group">
                                    <asp:Label ID="lblDate" runat="server" CssClass="col-lg-4 control-label">Purge Upto: (Not-Inclusive)</asp:Label>
                                    <div class="col-lg-5">
                                        <div class="input-group date">
                                            <div runat="server" id="iconCalender" class="input-group-addon">
                                                <i class="fa fa-calendar"></i>
                                            </div>
                                            <asp:TextBox ID="PurgeDt" onkeypress="return false;" runat="server" CssClass="form-control pull-right"
                                                MaxLength="10" placeholder="mm/dd/yyyy"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="clearfix">
                            </div>
                            <div class="col-sm-12">
                                <div class="form-group">
                                    <label class="col-lg-2 control-label" for="server">
                                        &nbsp;</label>
                                </div>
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
                                   <img class="show-hide show-password" src="<%= Page.ResolveUrl("~/images/show.png") %>" title="show password"/>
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

        <!-- bootstrap datepicker -->

        <script type="text/javascript" src="<%= Page.ResolveUrl("~/js/bootstrap-datepicker.js")%>"></script>

        <script type="text/javascript" src="<%= Page.ResolveUrl("~/js/bootstrap-timepicker.js")%>"></script>

        <%-- <script src="../js/datatable/responsive.bootstrap.min.js"></script>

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
            $('#PurgeDt').datepicker({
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

        </script>
    </form>
</body>
</html>
