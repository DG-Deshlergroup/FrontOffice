<%@ Page Language="C#" AutoEventWireup="true" CodeFile="frmsetupedicomm.aspx.cs"
    Inherits="FrontOffice.Edi.frmsetupedicomm" %>

<%@ Register TagPrefix="ami" Namespace="AMI.Parts" Assembly="AMI.Parts" %>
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
    <form id="form1" runat="server" class="">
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
                        <li><a href="tradingpartners"><i aria-hidden="true" class="fa fa-caret-right"></i>Trading
                            Partner</a> </li>
                        <li><a href="inbound"><i aria-hidden="true" class="fa fa-caret-right"></i>Processing</a>
                        </li>
                        <li><a href="transset"><i aria-hidden="true" class="fa fa-caret-right"></i>Dictionary
                            Maintenance</a> </li>
                        <li><a href="asn"><i aria-hidden="true" class="fa fa-caret-right"></i>ASN Maintenance</a>
                        </li>
                        <li><a href="purgeedi"><i aria-hidden="true" class="fa fa-caret-right"></i>Document
                            Manager</a> </li>
                        <li class="active"><a href="setupcomm"><i aria-hidden="true" class="fa fa-caret-right">
                        </i>Communications</a> </li>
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
                        <li class="active"><a href="frmsetupedicomm.aspx?<%= ddlTp.SelectedValue.Trim() %>">Setup</a></li>
                        <li><a href="frmautomate.aspx?<%= ddlTp.SelectedValue.Trim() %>">Automate</a></li>
                    </ul>
                    <div class="tab-content erp_tab_content aw-lineblock">
                        <div role="tabpanel" class="tab-pane fade in active" id="transsets">
                            <div class="col-md-12">
                                <asp:ImageButton ID="btnSave" runat="server" ImageUrl="../images/Save.png"></asp:ImageButton>
                                <asp:ImageButton ID="btnClear" runat="server" CausesValidation="false" ImageUrl="../images/Clear.png">
                                </asp:ImageButton>
                                <asp:ImageButton ID="btnDelete" runat="server" CausesValidation="false" ImageUrl="../images/Delete.png">
                                </asp:ImageButton>
                                <a class="btn btn-print print_rgt_btn" id="lnkPrint" href="../FormReport.aspx?Ec">Print</a>
                            </div>
                            <div class="clearfix">
                            </div>
                            <hr>
                            <div class="col-sm-4">
                                <div class="form-group">
                                    <label for="server" class="control-label r_label">
                                        Trading Partner<span class="asterisk">*</span></label>
                                    <div>
                                        <asp:DropDownList ID="ddlTp" runat="server" CssClass="dropdown" AutoPostBack="True"
                                            OnSelectedIndexChanged="ddlTp_SelectedIndexChanged">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfvTp" runat="server" InitialValue="-Select One-"
                                            Enabled="true" ControlToValidate="ddlTp" ErrorMessage="Trading partner is required"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                            </div>
                            <div class="clearfix">
                            </div>
                            <div class="col-md-4">
                                <div class="atw-form-group atw-mr-0">
                                        <asp:TextBox ID="txtUserName" runat="server" CssClass="form-control" placeholder="&nbsp;" MaxLength="20"></asp:TextBox>
                                        <label for="db" class="control-label r_label">
                                        User Name<span class="asterisk">*</span></label>
                                        <asp:RequiredFieldValidator ID="rfvUserName" runat="server" InitialValue="" Enabled="true"
                                            ControlToValidate="txtUserName" ErrorMessage="User name is required"></asp:RequiredFieldValidator>                                     
                                </div>
                            </div>
                            <div class="col-md-4">
                                <div class="atw-form-group atw-mr-0">                                  
                                    <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" placeholder="&nbsp;" MaxLength="18"></asp:TextBox>
                                    <label for="db" class="control-label r_label">
                                        Password<span class="asterisk">*</span></label>
                                    <asp:RequiredFieldValidator ID="rfvPassword" runat="server" InitialValue="" Enabled="true" ControlToValidate="txtPassword" ErrorMessage="Password is required"></asp:RequiredFieldValidator>
                                    
                                </div>
                            </div>
                            <div class="col-md-4">
                                <div class="atw-form-group atw-mr-0">                                 
                                    <asp:TextBox ID="txtAccount" runat="server" CssClass="form-control" placeholder="&nbsp;" MaxLength="14"></asp:TextBox>
                                     <label for="db" class="control-label r_label">
                                        Account</label>
                                </div>
                            </div>
                            <div class="clearfix">
                            </div>
                            <div class="col-md-4">
                                <div class="atw-form-group atw-mr-0">
                                        <asp:TextBox ID="txtServerAddr" runat="server" CssClass="form-control" placeholder="&nbsp;" MaxLength="25"></asp:TextBox>
                                        <label for="db" class="control-label r_label">
                                        Server Address<span class="asterisk">*</span></label>
                                        <asp:RequiredFieldValidator ID="rfvServerAddr" runat="server" InitialValue="" Enabled="true"
                                            ControlToValidate="txtServerAddr" ErrorMessage="Server address is required"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                            <div class="col-md-4">
                                <div class="atw-form-group atw-mr-0">
                                        <asp:TextBox ID="txtPort" runat="server" CssClass="form-control" placeholder="&nbsp;" MaxLength="5"></asp:TextBox><asp:RequiredFieldValidator
                                            ID="rfvPort" runat="server" InitialValue="" Enabled="true" ControlToValidate="txtPort" ErrorMessage="Port is required"></asp:RequiredFieldValidator>
                                    <label for="db" class="control-label r_label">
                                        Port#<span class="asterisk">*</span></label>
                                </div>
                            </div>
                            <div class="clearfix">
                            </div>
                            <div class="col-sm-4">
                                <div class="form-group atw-mr-0">
                                    <asp:Label ID="lblConnType" runat="server" CssClass="control-label r_label">Connection Type<span class="asterisk">*</span></asp:Label>
                                    
                                        <asp:DropDownList ID="ddlConnType" runat="server" CssClass="dropdown" AutoPostBack="True"
                                            OnSelectedIndexChanged="ddlConnType_SelectedIndexChanged">
                                            <asp:ListItem Value="-Select One-" Selected="True">-Select One-</asp:ListItem>
                                            <asp:ListItem Value="ANX">ANX</asp:ListItem>
                                            <asp:ListItem Value="DIAL-UP">DIAL-UP</asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfvConnType" runat="server" InitialValue="-Select One-"
                                            Enabled="true" ControlToValidate="ddlConnType" ErrorMessage="Connection type is required"></asp:RequiredFieldValidator>
                                    
                                </div>
                            </div>
                             <div class="col-sm-4">
                                <div class="form-group atw-mr-0">
                                    <asp:Label ID="lblNetworkType" runat="server" CssClass="control-label r_label">Network Type<span class="asterisk">*</span></asp:Label>
                                    <div>
                                        <asp:DropDownList ID="ddlNetworkType" runat="server" CssClass="dropdown" AutoPostBack="True"
                                            OnSelectedIndexChanged="ddlNetworkType_SelectedIndexChanged">
                                            <asp:ListItem Value="-Select One-" Selected="True">-Select One-</asp:ListItem>
                                            <asp:ListItem Value="FORD">FORD</asp:ListItem>
                                            <asp:ListItem Value="CHRY">CHRY</asp:ListItem>
                                            <asp:ListItem Value="COVISINT">COVISINT</asp:ListItem>
                                            <asp:ListItem Value="GXS">GXS</asp:ListItem>
                                            <asp:ListItem Value="EDS ELITE">EDS ELITE</asp:ListItem>
                                            <asp:ListItem Value="HSTHUB">HSTHUB</asp:ListItem>
                                            <asp:ListItem>STERLING</asp:ListItem>
                                            <asp:ListItem>FTP</asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfvNetworkType" runat="server" InitialValue="-Select One-"
                                            Enabled="true" ControlToValidate="ddlNetworkType" ErrorMessage="Network type is required"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                            </div>
                            <div class="col-sm-4">
                                <div class="atw-manual-group atw-mr-0">
                                    <label for="server" class="control-label">
                                        Manual Comm.Cmnd</label>
                                    <div class="atw-check">
                                        <asp:CheckBox ID="cbManualCommCmnd" runat="server" AutoPostBack="True" OnCheckedChanged="cbManualCommCmnd_CheckedChanged">
                                        </asp:CheckBox>
                                    </div>
                                </div>
                            </div>
                            <div class="clearfix">
                            </div>
                            <div class="col-sm-4">
                                <div class="atw-form-group atw-mr-0">                                 
                                    
                                        <asp:TextBox ID="txtPhoneNo" runat="server" CssClass="form-control" placeholder="&nbsp;" MaxLength="14"
                                            Visible="False">
                                        </asp:TextBox>
                                        <asp:Label ID="lblPhoneNo" runat="server" CssClass="control-label r_label"
                                        Visible="False">Phone Number<span class="asterisk">*</span></asp:Label>
                                        <asp:RequiredFieldValidator ID="rfvPhoneNo" runat="server" Display="Dynamic"
                                            Enabled="False" ControlToValidate="txtPhoneNo" ErrorMessage="Phone Number is required"></asp:RequiredFieldValidator>
                                        <asp:RegularExpressionValidator ID="revPhoneNo" CssClass="m_sign" runat="server"
                                            Display="Dynamic" Enabled="False" ControlToValidate="txtPhoneNo" ValidationExpression="((\(\d{3}\) ?)|(\d{3}-))?\d{3}-\d{4}" ErrorMessage="Phone number is not valid"></asp:RegularExpressionValidator>
                                    
                                </div>
                            </div>
                           
                            <div class="col-sm-4">
                                <div class="atw-form-group atw-mr-0">
                                    
                                    
                                        <asp:TextBox ID="txtDivisionCode" runat="server" CssClass="form-control" placeholder="&nbsp;" MaxLength="14"
                                            Visible="False"></asp:TextBox>
                                            <asp:Label ID="lblDivisionCode" runat="server" CssClass="control-label r_label"
                                        Visible="False">Division Code<span class="asterisk">*</span></asp:Label>
                                        <asp:RequiredFieldValidator ID="rfvDivisionCode" runat="server"
                                                Enabled="False" ControlToValidate="txtDivisionCode" ErrorMessage="Division code is required"></asp:RequiredFieldValidator>
                                    
                                </div>
                            </div>
                            <div class="clearfix">
                            </div>
                            
                            
                            <!--EDI send receive table-->
                            <div id="tblManual" visible="false" runat="server">
                                <div class="col-sm-6">
                                    <table class="table">
                                        <thead>
                                            <tr>
                                                <th>
                                                    Receive
                                                    <asp:RequiredFieldValidator ID="rfvManualReceive" runat="server" Enabled="False" ControlToValidate="txtManualReceive" ErrorMessage="Required"></asp:RequiredFieldValidator>
                                                </th>
                                            </tr>
                                        </thead>
                                        <tbody>
                                            <tr>
                                                <td>
                                                    <asp:TextBox ID="txtManualReceive" runat="server" Width="100%" CssClass="form-control"
                                                        Visible="False" TextMode="MultiLine" Rows="8" Height="120px"></asp:TextBox>
                                                </td>
                                            </tr>
                                        </tbody>
                                    </table>
                                </div>
                                <div class="col-sm-6">
                                    <table class="table">
                                        <thead>
                                            <tr>
                                                <th>
                                                    Send
                                                    <asp:RequiredFieldValidator ID="rfvManualSend" runat="server" Enabled="False"
                                                        ControlToValidate="txtManualSend" ErrorMessage="Required"></asp:RequiredFieldValidator>
                                                </th>
                                            </tr>
                                        </thead>
                                        <tbody>
                                            <tr>
                                                <td>
                                                    <asp:TextBox ID="txtManualSend" runat="server" Width="100%" CssClass="form-control"
                                                        Visible="False" TextMode="MultiLine" Rows="8" Height="120px"></asp:TextBox>
                                                </td>
                                            </tr>
                                        </tbody>
                                    </table>
                                </div>
                                <div class="clearfix">
                                </div>
                            </div>
                            <!--EDI send receive table-->
                        </div>
                    </div>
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
                        EDI- Communications Save
                    </h4>
                </div>
                <div class="modal-body">
                    <div class="row">
                        <div class="col-sm-3" style="padding: 8px;">
                            Enter Password</div>
                        <div class="col-sm-5">
                            <asp:TextBox ID="ViewPassword" runat="server" CssClass="form-control pwd-enter" TextMode="Password"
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
