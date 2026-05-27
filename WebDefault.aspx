<%@ Page Language="C#" AutoEventWireup="true" CodeFile="WebDefault.aspx.cs" Inherits="WebDefault" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <meta http-equiv="X-UA-Compatible" content="IE=edge" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <!-- The above 3 meta tags *must* come first in the head; any other head content must come *after* these tags -->
    <meta name="description" content="" />
    <meta name="author" content="" />
    <link rel="icon" href="<%= Page.ResolveUrl("~/favicon.ico") %>" />
    <title>AMI AutoAgent ERP</title>
    <link rel="stylesheet" href="<%= Page.ResolveUrl("~/css/style.css") %>" type="text/css" />
    <link rel="stylesheet" href="<%= Page.ResolveUrl("~/css/custum.css") %>" type="text/css" />
</head>
<body>
    <form id="form1" runat="server" class="form-horizontal">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
    <nav class="navbar navbar-inverse navbar-fixed-top" role="navigation">
         <div class="navbar-header">
            <a onclick="setIframeUrl('Home','');" class="logo"><img src="<%= Page.ResolveUrl("~/images/logo.png") %>" alt=""></a>
            <a class="navbar-brand navbar-toggle" href="#menu-toggle" id="menu-toggle">
            <span class="icon-bar"></span>
            <span class="icon-bar"></span>
            <span class="icon-bar"></span>
            </a>
            <a onclick="setIframeUrl('contactus');" class="button_contact"><i aria-hidden="true" class="fa fa-envelope"></i>Contact Us</a>
         </div>
      </nav>
      <div id="wrapper">
    <!-- Sidebar -->
    
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
            <ContentTemplate>
        <div id="sidebar-wrapper">
            <ul class="gw-nav gw-nav-list">
                <li class="Home init-un-active"><a onclick="setIframeUrl('Home','');"><span class="gw-menu-text"><i>
                    <img src="<%= Page.ResolveUrl("~/images/home.png") %>" alt="Home" /></i>Dashboard</span>
                </a></li>
                <li id="EDI" onclick="SetActiveMenu(this.id)" class="init-arrow-down" runat="server">
                    <a runat="server" id="lnkEDI" href="javascript:void(0)"><span class="gw-menu-text"><i>
                        <img src="<%= Page.ResolveUrl("~/images/edi.png") %>" alt="EDI" /></i>EDI</span>
                    </a>
                    <ul class="gw-submenu" runat="server" id="ulEDI">
                        <li class="parameters"><a onclick="setIframeUrl('parameters','EDI');"><i aria-hidden="true" class="fa fa-caret-right">
                        </i>EDI System Setup</a> </li>
                        <li class="tplist"><a onclick="setIframeUrl('tplist','EDI');"><i aria-hidden="true" class="fa fa-caret-right"></i>Trading
                            Partner</a> </li>
                        <li class="inbound"><a onclick="setIframeUrl('inbound','EDI');"><i aria-hidden="true" class="fa fa-caret-right"></i>Processing</a>
                        </li>
                        <li class="transset"><a onclick="setIframeUrl('transset','EDI');" ><i aria-hidden="true" class="fa fa-caret-right"></i>Dictionary
                            Maintenance</a> </li>
                        <li class="asn"><a onclick="setIframeUrl('asn','EDI');" ><i aria-hidden="true" class="fa fa-caret-right"></i>ASN Maintenance</a>
                        </li>
                        <li class="purgeedi"><a onclick="setIframeUrl('purgeedi','EDI');"><i aria-hidden="true" class="fa fa-caret-right"></i>Document
                            Manager</a> </li>
                        <li class="setupcomm"><a onclick="setIframeUrl('setupcomm','EDI');"><i aria-hidden="true" class="fa fa-caret-right"></i>Communications</a>
                        </li>
                    </ul>
                </li>
                <li id="VR" onclick="SetActiveMenu(this.id)" class="init-arrow-down" runat="server">
                    <a id="lnkEDIVR" runat="server" href="javascript:void(0)"><span class="gw-menu-text">
                        <i>
                            <img src="<%= Page.ResolveUrl("~/images/vendor.png") %>" alt="Vendor Release" /></i>Vendor
                        Release</span></a>
                    <ul id="ulEDIVR" class="gw-submenu" runat="server">
                        <li class="vendoroutbound"><a onclick="setIframeUrl('vendoroutbound','VR');"><i aria-hidden="true" class="fa fa-caret-right"></i>Vendor
                            EDI Process</a> </li>
                    </ul>
                </li>                
                <li class="errorlog"><a onclick="setIframeUrl('errorlog','');"><i aria-hidden="true" class="fa fa-exclamation-triangle fa-error-log">
                </i>Error Log&nbsp;<asp:Label ID="lblErrorCount" runat="server"></asp:Label></a></li>
            </ul>
        </div>
        </ContentTemplate>
        </asp:UpdatePanel>
        <!-- /#sidebar-wrapper -->
        <!-- Page Content -->
        <%--<div id="page-content-wrapper">
            <div class="page_heading page_heading_new">
                <h1 id="headerTitle" runat="server">
                </h1>
            </div>
        </div> --%>     
        <div id="main" class="main_content">
        <div class="content_box content_box_new" style="margin-top:55px;">
        <iframe src="" id="iframe" name="HPLink" marginwidth="0" marginheight="0" frameborder="No" noresize scrolling="auto" height="850px" width="100%" runat="server" target="_top"></iframe>       
        </div>        
        </div>
        <footer>© 2016 . All rights reserved. Version 09.07.22 </footer>
    </div>
    
    <!-- Bootstrap core JavaScript
         ================================================== -->
    <!-- Placed at the end of the document so the pages load faster -->
    <!-- Just for debugging purposes. Don't actually copy these 2 lines! -->
    <!--[if lt IE 9]><script src="js/ie8-responsive-file-warning.js"></script><![endif]-->

    <script type="text/javascript" src="<%= Page.ResolveUrl("js/ie-emulation-modes-warning.js")%>"></script>

    <!-- HTML5 shim and Respond.js for IE8 support of HTML5 elements and media queries -->
    <!--[if lt IE 9]>
      <script src="https://oss.maxcdn.com/html5shiv/3.7.2/html5shiv.min.js"></script>
      <script src="https://oss.maxcdn.com/respond/1.4.2/respond.min.js"></script>
      <![endif]-->

    <script type="text/javascript">        window.jQuery || document.write('<script src="<%= Page.ResolveUrl("js/jquery.min.js")%>"><\/script>')</script>

    <script type="text/javascript" src="<%= Page.ResolveUrl("js/bootstrap.min.js")%>"></script>

    <script type="text/javascript" src="<%= Page.ResolveUrl("js/menu.js")%>"></script>

    <!-- IE10 viewport hack for Surface/desktop Windows 8 bug -->

    <script type="text/javascript" src="<%= Page.ResolveUrl("js/comman.js")%>"></script>
    <script type="text/javascript">
        $(document).ready(function() {
            displayErrorCount();
            var returnURl = '<%= Session["ReturnUrl"]%>';
            if (returnURl != undefined && returnURl != "") {
                $("#iframe").removeAttr("src").attr("src", returnURl);
            }
            setTimeout(function() {
                var id = '<%= Session["ActiveMenuId"]%>';
                if (id != undefined && id != "") {
                    var ActiveMenu = '<%= Session["MainMenu"]%>';
                    var ActiveSubMenu = '<%= Session["ActiveSubMenu"]%>';
                    if (id == "EDI") {
                        $('#' + id).removeClass('arrow-down');
                        $('#' + id).addClass('arrow-up active');
                        $('#' + id).find('.gw-submenu').show();
                        $("#VR").find(".gw-submenu").hide();
                        $('#ul' + id).find("li").removeClass("active");
                        $('#ul' + id).find("li." + ActiveSubMenu).addClass("active");
                    }
                    else if (id == "VR") {
                        $('#' + id).removeClass('arrow-down');
                        $('#' + id).addClass('arrow-up active');
                        $('#' + id).find('.gw-submenu').show();
                        $("#EDI").find(".gw-submenu").hide();
                        $('#ulEDI' + id).find("li").removeClass("active");
                        $('#ulEDI' + id).find("li." + ActiveSubMenu).addClass("active");
                    }
                    else {
                        $('#EDI').removeClass('arrow-up active');
                        $('#EDI').addClass('arrow-down');
                        $('#VR').removeClass('arrow-up active');
                        $('#VR').addClass('arrow-down');
                        $("#EDI").find(".gw-submenu").hide();
                        $("#VR").find(".gw-submenu").hide();
                        if (ActiveSubMenu != "Home")
                            $('li.' + ActiveSubMenu).removeClass("active").addClass("active");
                    }
                }
            }, 1000);
        });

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
        function setIframeUrl(Key, menuid) {
            $.when(GetPageURL(Key, false)).done(function(data) {
                var pageUrl = data.d;
                $("#iframe").removeAttr("src").attr("src", pageUrl);
                setTimeout(function() {
                    var id = menuid;
                    var ActiveMenu = '<%= Session["MainMenu"]%>';
                    var ActiveSubMenu = '<%= Session["ActiveSubMenu"]%>';
                    if (id == "EDI") {
                        $('#' + id).removeClass('arrow-down');
                        $('#' + id).addClass('arrow-up active');
                        $('#' + id).find('.gw-submenu').show();
                        $("#VR").find(".gw-submenu").hide();
                        ('#ul' + id).find("li").removeClass("active");
                        $('#ul' + id).find("li." + ActiveSubMenu).addClass("active");
                    }
                    else if (id == "VR") {
                        $('#' + id).removeClass('arrow-down');
                        $('#' + id).addClass('arrow-up active');
                        $('#' + id).find('.gw-submenu').show();
                        $("#EDI").find(".gw-submenu").hide();
                        $('#ulEDI' + id).find("li").removeClass("active");
                        $('#ulEDI' + id).find("li." + ActiveSubMenu).addClass("active");
                    }
                    else {
                        $('#EDI').removeClass('arrow-up active');
                        $('#EDI').addClass('arrow-down');
                        $('#VR').removeClass('arrow-up active');
                        $('#VR').addClass('arrow-down');
                        $("#EDI").find(".gw-submenu").hide();
                        $("#VR").find(".gw-submenu").hide();
                        $('li.' + ActiveSubMenu).removeClass("active").addClass("active");
                    }
                }, 1000);
            });

        }             
    </script>
    
    </form>
</body>
</html>
