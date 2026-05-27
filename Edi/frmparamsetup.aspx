<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="frmparamsetup.aspx.cs"
    Inherits="FrontOffice.Edi.frmparamsetup" MaintainScrollPositionOnPostback="true" %>

<%@ Register Src="~/UserControl/EnterPassword.ascx" TagPrefix="EnterPwd" TagName="EnterPassword" %>
<%@ Register Src="~/UserControl/SetPasswords.ascx" TagPrefix="SetPwds" TagName="SetPasswords" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN" >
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
    <link rel="stylesheet" href="<%= Page.ResolveUrl("~/style/form.css") %>" type="text/css" />
    <link rel="stylesheet" href="<%= Page.ResolveUrl("~/css/toastr.css") %>" type="text/css" />

    <script type="text/javascript" src="<%= Page.ResolveUrl("~/js/jquery-2.2.3.min.js")%>"></script>

    <script type="text/javascript" language="javascript">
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

        function showMsg(message, type) {
            if (type == "True")
                toastr.success(message);
            else
                toastr.error(message);
        }
    </script>

</head>
<body>
    <form id="Form1" method="post" runat="server" class="form-horizontal">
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
                        <li class="active"><a href="parameters"><i aria-hidden="true" class="fa fa-caret-right">
                        </i>EDI System Setup</a> </li>
                        <li><a href="tplist"><i aria-hidden="true" class="fa fa-caret-right"></i>Trading Partner</a>
                        </li>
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
                    <ul class="nav nav-tabs erp_tabs">
                        <li class="active"><a href="frmparamsetup.aspx">Parameters</a></li>
                        <li><a href="frmedifieldmaint.aspx">Application File</a></li>
                        <li><a href="javascript:void(0);" onclick="return openModalPopup(1);">Set Passwords</a></li>
                    </ul>
                    <!-- Parameters Content -->
                    <div class="tab-content erp_tab_content">
                        <div role="tabpanel" class="tab-pane fade in active" id="parameters">
                            <div class="col-sm-12">
                                <div class="form-group">
                                    <div class="col-sm-12">
                                        <div>
                                            <asp:ImageButton ID="btnSave" runat="server" ImageUrl="../images/save.png"></asp:ImageButton>
                                            <asp:ImageButton ID="btnClear" runat="server" CausesValidation="False" ImageUrl="../images/clear.png">
                                            </asp:ImageButton>
                                            <button id="btnToTop" title="Go to top" class="btn-top">
                                                <i class="fa fa-chevron-up"></i>
                                            </button>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="clearfix">
                            </div>
                            <hr class="hrmrg" />
                            <%--   <form class="form-horizontal" runat="server">--%>
                            <div class="col-sm-6">
                                <div class="form-group">
                                    <label for="server" class="col-sm-offset-1 col-sm-4 control-label">
                                        Server<span class="asterisk">*</span></label>
                                    <div class="col-sm-6">
                                        <asp:TextBox ID="TextBoxServer" runat="server" CssClass="form-control" MaxLength="50"
                                            placeholder="Enter Server Details"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="TextBoxServer"
                                            ErrorMessage="Server is required" Display="Dynamic"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                            </div>
                            <div class="col-sm-6">
                                <div class="form-group">
                                    <label for="db" class="col-sm-4 control-label">
                                        Database<span class="asterisk">*</span></label>
                                    <div class="col-sm-6">
                                        <asp:TextBox ID="TextBoxDatabase" runat="server" CssClass="form-control" MaxLength="50"
                                            placeholder="Enter Database Details"></asp:TextBox><asp:RequiredFieldValidator ID="RequiredFieldValidator4"
                                                runat="server" ControlToValidate="TextBoxDatabase" ErrorMessage="Database is required"
                                                Display="Dynamic"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                            </div>
                            <div class="clearfix">
                            </div>
                            <div class="col-sm-6">
                                <div class="form-group">
                                    <label for="server" class="col-sm-offset-1 col-sm-4 control-label">
                                        Login<span class="asterisk">*</span></label>
                                    <div class="col-sm-6">
                                        <asp:TextBox ID="TextBoxLogin" runat="server" CssClass="form-control" MaxLength="50"
                                            placeholder="Enter login Details"></asp:TextBox><asp:RequiredFieldValidator ID="RequiredFieldValidator1"
                                                runat="server" ControlToValidate="TextBoxLogin" ErrorMessage="Login is required"
                                                Display="Dynamic"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                            </div>
                            <div class="col-sm-6">
                                <div class="form-group">
                                    <label for="db" class="col-sm-4 control-label">
                                        Password<span class="asterisk">*</span></label>
                                    <div class="col-sm-6">
                                        <asp:TextBox ID="TextBoxPassword" runat="server" CssClass="form-control" MaxLength="50"
                                            TextMode="Password" placeholder="Enter Password"></asp:TextBox><asp:RequiredFieldValidator
                                                ID="RequiredFieldValidator3" runat="server" ControlToValidate="TextBoxPassword"
                                                ErrorMessage="Password is required" Display="Dynamic"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                            </div>
                            <div class="clearfix">
                            </div>
                            <div class="col-sm-6">
                                <div class="form-group">
                                    <label for="db" class="col-sm-offset-1 col-sm-4 control-label">
                                        Confirm Password<span class="asterisk">*</span></label>
                                    <div class="col-sm-6">
                                        <asp:TextBox ID="TextBoxConfirmPassword" runat="server" CssClass="form-control" MaxLength="50"
                                            TextMode="Password" placeholder="Enter Confirm Password"></asp:TextBox><asp:RequiredFieldValidator
                                                ID="RequiredFieldValidator5" runat="server" ControlToValidate="TextBoxConfirmPassword"
                                                ErrorMessage="Confirm password is required" Display="Dynamic"></asp:RequiredFieldValidator>
                                        <asp:CompareValidator ID="CompareValidator1" runat="server" ControlToValidate="TextBoxConfirmPassword"
                                            ControlToCompare="TextBoxPassword" ErrorMessage="Passwords do not match"></asp:CompareValidator>
                                    </div>
                                </div>
                            </div>
                            <div class="col-sm-6">
                                <div class="form-group">
                                    <div class="col-sm-6">
                                        <asp:Button ID="ButtonTest" runat="server" Text="Test Connection" CssClass="btn btn-primary"
                                            OnClick="ButtonTest_Click"></asp:Button>
                                    </div>
                                </div>
                            </div>
                            <div class="clearfix">
                            </div>
                            <div class="col-sm-12">
                                <div class="form-group">
                                    <label for="db" class="col-sm-2 control-label">
                                    </label>
                                    <div class="col-sm-10">
                                        <label class="control control--checkbox">
                                            AutoAgent Integration
                                            <asp:CheckBox ID="Integrated" runat="server" AutoPostBack="True" OnCheckedChanged="Integrated_CheckedChanged" />
                                            <div class="control__indicator">
                                            </div>
                                        </label>
                                        <label class="control control--checkbox">
                                            GP SOP Integration
                                            <asp:CheckBox ID="GpIntegration" runat="server" OnCheckedChanged="GpIntegration_CheckedChanged"
                                                AutoPostBack="True" />
                                            <div class="control__indicator">
                                            </div>
                                        </label>
                                        <label class="control control--checkbox">
                                            ASN Entry Validation
                                            <asp:CheckBox ID="AsnValidation" runat="server" Checked="True"></asp:CheckBox>
                                            <div class="control__indicator">
                                            </div>
                                        </label>
                                    </div>
                                </div>
                            </div>
                            <div class="clearfix">
                            </div>
                            <div class="col-sm-6">
                                <div class="form-group">
                                    <label for="db" class="col-sm-offset-1 col-sm-4 control-label">
                                        Contact us Email<span class="asterisk">*</span></label>
                                    <div class="col-sm-6">
                                        <asp:TextBox ID="TextBoxContactUsEmail" runat="server" CssClass="form-control" placeholder="Enter Email Id"
                                            MaxLength="100"></asp:TextBox>
                                        <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="TextBoxContactUsEmail"
                                            placeholder="Enter Email Id" ValidationExpression="\w+([-+.]\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"
                                            Display="Dynamic">*</asp:RegularExpressionValidator>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ControlToValidate="TextBoxContactUsEmail"
                                            ErrorMessage="Email id is required" Display="Dynamic"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                            </div>
                            <div class="clearfix">
                            </div>
                            <div class="col-sm-6">
                                <div class="form-group">
                                    <label for="db" class="col-sm-offset-1 col-sm-4 control-label">
                                        EDI Communication</label>
                                    <div class="col-sm-6 radio_align">
                                        <asp:RadioButtonList ID="IntegratedComm" runat="server" CssClass="radio_btn_erp"
                                            AutoPostBack="True" RepeatDirection="Horizontal" CellPadding="0" CellSpacing="3"
                                            OnSelectedIndexChanged="IntegratedComm_SelectedIndexChanged">
                                            <asp:ListItem Value="Y" Selected="True">AutoAGENT</asp:ListItem>
                                            <asp:ListItem Value="N">3rd Party</asp:ListItem>
                                        </asp:RadioButtonList>
                                    </div>
                                </div>
                            </div>
                            <div class="clearfix">
                            </div>
                            <hr class="hrmrg" />
                            <div class="col-sm-12">
                                <h6 class="sub_heading sub_heading_new">
                                    EDI Notification</h6>
                            </div>
                            <div class="col-sm-6">
                                <div class="form-group">
                                    <asp:Label ID="lblReceiveEdiEmail" runat="server" CssClass="col-sm-offset-1 col-sm-4 control-label"> Email Address</asp:Label>
                                    <div class="col-sm-6">
                                        <asp:TextBox ID="ReceiveEdiEmail" runat="server" CssClass="form-control" MaxLength="100"
                                            placeholder="Enter Email Address"></asp:TextBox><asp:RegularExpressionValidator ID="revReceiveEdiEmail"
                                                runat="server" ControlToValidate="ReceiveEdiEmail" CssClass="m_sign" ValidationExpression="\w+([-+.]\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*">*</asp:RegularExpressionValidator>
                                    </div>
                                </div>
                            </div>
                            <div class="col-sm-6">
                                <div class="form-group">
                                    <asp:Label ID="lblOutgoingEmailDomain" CssClass="col-sm-4 control-label" runat="server"> Email Server</asp:Label>
                                    <div class="col-sm-6">
                                        <asp:TextBox ID="OutgoingEmailDomain" runat="server" CssClass="form-control" MaxLength="100"
                                            placeholder="Enter Email Server Address"></asp:TextBox>
                                        <asp:RegularExpressionValidator ID="revOutgoingEmailDomain" CssClass="m_sign" runat="server"
                                            ControlToValidate="OutgoingEmailDomain" ValidationExpression="\w+([-.]\w+)*\.\w+([-.]\w+)*">*</asp:RegularExpressionValidator>
                                    </div>
                                </div>
                            </div>
                            <div class="clearfix">
                            </div>
                            <%-- </form>--%>
                        </div>
                    </div>
                    <!-- Parameters content -->
                </div>
            </div>
        </div>
       <%-- <footer>© 2016 . All rights reserved. </footer>--%>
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
                        EDI- Parameter Setup
                    </h4>
                </div>
                <div class="modal-body">
                    <div class="row">
                        <div class="col-sm-12">
                            <div class="col-sm-3">
                                Enter Password<span class="asterisk">*</span></div>
                            <div class="col-sm-5" style="position: relative;">
                                <asp:TextBox ID="ViewPassword" runat="server" CssClass="form-control pwd-enter" TextMode="Password"
                                placeholder="Enter Password"></asp:TextBox>                             
                                <img class="show-hide show-password" src="<%= Page.ResolveUrl("~/images/show.png") %>"
                                    title="show password" />
                            </div>
                            <div class="col-sm-4">
                                <asp:Button ID="ViewOk" runat="server" CausesValidation="False" CssClass="btn btn-primary btn-viewOk"
                                OnClientClick="return ValidatePwd();" OnClick="ViewOk_Click" Text="Ok" />
                                <button type="button" class="btn btn-secondary" data-dismiss="modal">
                                Cancel</button>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="modal-footer">
                </div>
            </div>
        </div>
    </div>
    <!-- Modal to enter the credentials-->
    <div class="modal" id="mysecurityModal" data-backdrop="static" data-keyboard="false">
        <EnterPwd:EnterPassword runat="server" ID="EnterPassword" />
    </div>
    <%--This Modal is for updating/Inserting the passwords in the table SFD41000 --%>
    <div class="modal" id="mysetPwdModal" data-backdrop="static" data-keyboard="false">
        <SetPwds:SetPasswords runat="server" ID="SetPasswords" />
    </div>
    <!-- /#wrapper -->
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

    <script type="text/javascript">        window.jQuery || document.write('<script src="<%= Page.ResolveUrl("~/js/jquery.min.js")%>"><\/script>')</script>

    <script type="text/javascript" src="<%= Page.ResolveUrl("~/js/toastr.js")%>"></script>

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
        $(".show-password, .hide-password").click(function() {

            var titleMessage = "";
            var showImage = '<%= Page.ResolveUrl("~/images/show.png") %>';
            var hideImage = '<%= Page.ResolveUrl("~/images/hide.png") %>';
            if ($(this).hasClass("show-password")) {
                $(this).removeClass("show-password");
                $(this).addClass("hide-password");
                $(this).attr("src", hideImage);
                $('#<%= ViewPassword.ClientID %>').attr("type", "text");
                titleMessage = "hide password";
            }
            else {
                $(this).removeClass("hide-password");
                $(this).addClass("show-password");
                $(this).attr("src", showImage);
                $('#<%= ViewPassword.ClientID %>').attr("type", "password");
                titleMessage = "show password";
            }

            $(this).attr("data-original-title", titleMessage).tooltip();
        });
    </script>

    </form>
</body>
</html>
