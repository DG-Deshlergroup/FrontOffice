<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ContactUs.aspx.cs" Inherits="FrontOffice.ContactUs" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml" style="background-color:White;">
<head runat="server">
    <meta http-equiv="X-UA-Compatible" content="IE=edge" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <!-- The above 3 meta tags *must* come first in the head; any other head content must come *after* these tags -->
    <meta name="description" content="" />
    <meta name="author" content="" />
    <link rel="icon" href="favicon.ico" />
    <title>AMI AutoAgent ERP</title>
    <link rel="stylesheet" href="<%= Page.ResolveUrl("~/css/style.css") %>" type="text/css" />
    <link rel="stylesheet" href="<%= Page.ResolveUrl("~/css/custum.css") %>" type="text/css" />
</head>
<body>
    <form id="form1" runat="server" class="form-horizontal">
   <%-- <nav class="navbar navbar-inverse navbar-fixed-top" role="navigation">
         <div class="navbar-header">
            <a href="home" class="logo"><img src="images/logo.png" alt=""></a>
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
                    <img src="<%= Page.ResolveUrl("~/images/home.png") %>" alt="Home"></i>Dashboard</span>
                </a></li>
                <li id="EDI" onclick="SetActiveMenu(this.id)" class="init-arrow-down" runat="server">
                    <a runat="server" id="lnkEDI" href="javascript:void(0)"><span class="gw-menu-text"><i>
                        <img src="<%= Page.ResolveUrl("~/images/edi.png") %>" alt="EDI"></i>EDI</span>
                    </a>
                    <ul class="gw-submenu" runat="server" id="ulEDI">
                        <li class="active"><a href="parameters"><i aria-hidden="true" class="fa fa-caret-right">
                        </i>EDI System Setup</a> </li>
                        <li><a href="tplist"><i aria-hidden="true" class="fa fa-caret-right"></i>Trading
                            Partner</a> </li>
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
                        <img src="<%= Page.ResolveUrl("~/images/vendor.png") %>" alt="Vendor Release"></i>Vendor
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
            <div class="content_box content_box_new" style="margin-left:-5px;margin-top:20px;height:100%;">
                <div class="col-sm-12">
                    <span class="ct_txt">If you have general questions or comments, please use the form
                        below</span>
                </div>
                <div class="clearfix">
                </div>
                <div class="col-sm-6">
                    <div class="form-group">
                        <label class="col-lg-4 control-label" for="server">
                            Subject</label>
                        <div class="col-lg-8">
                            <asp:DropDownList ID="Subject" runat="server" CssClass="dropdown">
                                <asp:ListItem Value="General Question" Selected="True">General Question</asp:ListItem>
                                <asp:ListItem Value="Comments">Comments</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>
                </div>
                <div class="clearfix">
                </div>
                <div class="col-sm-6">
                    <div class="form-group">
                        <label class="col-lg-4 control-label" for="server">
                            Company Name<span class="asterisk">*</span></label>
                        <div class="col-lg-8">
                            <asp:TextBox ID="Company_Name" runat="server" CssClass="form-control"></asp:TextBox><asp:RequiredFieldValidator
                                ID="RequiredFieldValidator1" runat="server" ControlToValidate="Company_Name" ErrorMessage="Company Name is Required"></asp:RequiredFieldValidator>
                        </div>
                    </div>
                </div>
                <div class="col-sm-6">
                    <div class="form-group">
                        <label class="col-lg-4 control-label" for="server">
                            Contact Name<span class="asterisk">*</span></label>
                        <div class="col-lg-8">
                            <asp:TextBox ID="Contact_Name" runat="server" CssClass="form-control"></asp:TextBox><asp:RequiredFieldValidator
                                ID="RequiredFieldValidator2" runat="server" ControlToValidate="Contact_Name"
                                ErrorMessage="Contact is Required"></asp:RequiredFieldValidator>
                        </div>
                    </div>
                </div>
                <div class="clearfix">
                </div>
                <div class="col-sm-6">
                    <div class="form-group">
                        <label class="col-lg-4 control-label" for="server">
                            E-mail Address<span class="asterisk">*</span></label>
                        <div class="col-lg-8">
                            <asp:TextBox ID="eMail_Address" runat="server" CssClass="form-control"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="eMail_Address"
                                ErrorMessage="E-Mail Address is Required" Display="Dynamic"></asp:RequiredFieldValidator>
                            <asp:RegularExpressionValidator ID="RegularExpressionValidator1"
                                runat="server" ControlToValidate="eMail_Address" ErrorMessage="E-Mail Address isn't Valid"
                                ValidationExpression="\w+([-+.]\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" Display="Dynamic"></asp:RegularExpressionValidator>
                        </div>
                    </div>
                </div>
                <div class="col-sm-6">
                    <div class="form-group">
                        <label class="col-lg-4 control-label" for="server">
                            Telephone<span class="asterisk">*</span></label>
                        <div class="col-lg-8">
                            <asp:TextBox ID="Telephone" runat="server" CssClass="form-control"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server"
                                ControlToValidate="Telephone" ErrorMessage="Telephone is Required"></asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="revTelephone"
                                                runat="server" ControlToValidate="Telephone" ErrorMessage="Phone is not valid "
                                                ValidationExpression="\d{10}" Display="Dynamic"></asp:RegularExpressionValidator>
                        </div>
                    </div>
                </div>
                <div class="clearfix">
                </div>
                <div class="col-sm-6">
                    <div class="form-group">
                        <label class="col-lg-4 control-label" for="server">
                            Type additional comments below<span class="asterisk">*</span>
                        </label>
                        <div class="col-lg-8">
                            <asp:TextBox ID="Comments" runat="server" CssClass="form-control" Rows="8" TextMode="MultiLine"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server"
                                ControlToValidate="Comments" ErrorMessage="Additional Comments is Required"></asp:RequiredFieldValidator>
                        </div>
                    </div>
                </div>
                <div class="clearfix">
                </div>
                <div class="col-sm-6">
                    <div class="form-group">
                        <label class="col-lg-4 control-label t_label" for="server">
                            &nbsp;
                        </label>
                        <div class="col-lg-8">
                            <asp:ImageButton ID="btnSend" runat="server" ImageUrl="images/Send.png"></asp:ImageButton>
                            <asp:ImageButton ID="btnClear" runat="server" ImageUrl="images/Clear.png" CausesValidation="False">
                            </asp:ImageButton>
                            <button id="btnToTop" title="Go to top" class="btn-top">
                                <i class="fa fa-chevron-up"></i>
                            </button>
                        </div>
                    </div>
                </div>
                <div class="clearfix">
                </div>
                <div class="col-sm-6">
                    <asp:Label ID="Status" runat="server" CssClass="control-label" EnableViewState="False"
                        Visible="False"></asp:Label>
                </div>
                <div class="clearfix">
                </div>
                <%--<div class="col-sm-6">
                    <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="True"
                        ShowSummary="False"></asp:ValidationSummary>
                </div>--%>
            </div>
        </div>
       <%-- <footer>© 2016 . All rights reserved. </footer>--%>
        <!-- /#page-content-wrapper -->
    </div>
    <!-- /#wrapper -->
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

    <script type="text/javascript" src="<%= Page.ResolveUrl("js/jquery-2.2.3.min.js")%>"></script>

    <script type="text/javascript">        window.jQuery || document.write('<script src="<%= Page.ResolveUrl("js/jquery.min.js")%>"><\/script>')</script>

    <script type="text/javascript" src="<%= Page.ResolveUrl("js/bootstrap.min.js")%>"></script>

    <script type="text/javascript" src="<%= Page.ResolveUrl("js/menu.js")%>"></script>

    <!-- IE10 viewport hack for Surface/desktop Windows 8 bug -->

    <script type="text/javascript" src="<%= Page.ResolveUrl("js/comman.js")%>"></script>

    <script type="text/javascript">
        $(function() {
            $(".gw-nav > li > a.trigger").on("click", function(e) {
                var current = $(this).next();
                current.toggle();
                e.stopPropagation();
            });
        });
    </script>

    </form>
</body>
</html>
