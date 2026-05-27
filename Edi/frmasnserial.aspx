<%@ Page Language="C#" AutoEventWireup="true" CodeFile="frmasnserial.aspx.cs" Inherits="FrontOffice.Edi.frmasnserial" %>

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

    <script type="text/javascript" src="<%= Page.ResolveUrl("~/JScript/OrigDateTextBox.js")%>"></script>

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
                        <li><a href="transset"><i aria-hidden="true" class="fa fa-caret-right"></i>Dictionary
                            Maintenance</a> </li>
                        <li class="active"><a href="asn"><i aria-hidden="true" class="fa fa-caret-right"></i>ASN Maintenance</a>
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
            <div class="content_box  atw-p0 content_box_new" style="margin-left:-5px;margin-top:20px;height:100%;">
                <div>
                    <!-- Nav tabs -->
                    <ul class="nav nav-tabs erp_tabs" role="tablist">
                         <li><a href="frmasnmaintenance.aspx">ASN</a></li>
                        <li><a href="frminventoryadvicemaintenance.aspx">Inventory Advice</a></li>
                        <li><a href="frmshipto.aspx">Ship TO</a></li>
                        <li class="active"><a href="frmasnserial.aspx">Serial</a></li>
                        <li><a href="frmmfgsourcemaint.aspx">T.P.Sources</a></li>
                        <li><a href="frmheatmaster.aspx">Heat Master</a></li>
                    </ul>
                    <div class="tab-content erp_tab_content">
                        <div role="tabpanel" class="tab-pane fade in active" id="transsets">
                            <div class="col-md-12">
                                <asp:ImageButton ID="btnSave" runat="server" ImageUrl="../images/Save.png"></asp:ImageButton>
                                <asp:ImageButton ID="btnClear" runat="server" CausesValidation="False" ImageUrl="../images/Clear.png">
                                </asp:ImageButton>
                                <asp:ImageButton ID="btnDelete" runat="server" ImageUrl="../images/Delete.png"></asp:ImageButton>
                                <a class="btn btn-print print_rgt_btn" id="lnkPrint" href="../FormReport.aspx?Sr">Print</a>
                                <button id="btnToTop" title="Go to top" class="btn-top">
                                    <i class="fa fa-chevron-up"></i>
                                </button>
                            </div>
                            <div class="clearfix">
                            </div>
                            <hr class="hrmrg" />
                            <div class="col-sm-6">
                                <div class="form-group">
                                    <label class="col-lg-3 col-xs-12 control-label" for="server">
                                        Invoice Number<span class="asterisk">*</span></label>
                                    <div class="col-lg-4 col-xs-9">
                                        <asp:TextBox ID="Invoice_Num" runat="server" CssClass="form-control" AutoPostBack="True"
                                            MaxLength="17" OnTextChanged="Invoice_Num_TextChanged"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfvShipTo" runat="server" ErrorMessage="Invoice Number is required"
                                            ControlToValidate="Invoice_Num" Display="Dynamic"></asp:RequiredFieldValidator>
                                        <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" Display="Dynamic"
                                            ControlToValidate="Invoice_Num" ErrorMessage="Invoice Number must be a number"
                                            ValidationExpression="[0-9]*"></asp:RegularExpressionValidator>
                                    </div>
                                    <div class="col-lg-2 col-xs-3 amidivpadd0">
                                        <ami:Lookup ID="lkpInvoice_Num" CssClass="search_icon_content" runat="server" ImageUrl="../images/search.png"
                                            LkHeight="400px" LkSql="SELECT DISTINCT Invoice_Num, Part_Number FROM EDI20120"
                                            ControlId="Invoice_Num" LkWidth="550px" LookUpPostBack="True"></ami:Lookup>
                                    </div>
                                </div>
                            </div>
                            <div class="col-sm-6">
                                <div class="form-group">
                                    <label class="col-lg-3 control-label" for="server">
                                        Part Number<span class="asterisk">*</span></label>
                                    <div class="col-lg-5">
                                        <asp:TextBox ID="Part_Number" runat="server" CssClass="form-control" AutoPostBack="True"
                                            MaxLength="30" OnTextChanged="Part_Number_TextChanged"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="Requiredfieldvalidator1" runat="server" ErrorMessage="Part Number is required"
                                            ControlToValidate="Part_Number" Display="Dynamic"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                            </div>
                            <div class="clearfix">
                            </div>
                            <div class="col-lg-12">
                                <input id="InsertRows" type="hidden" value="0" name="InsertRows" runat="server" />
                                <asp:DataGrid ID="dgDetail" runat="server" CssClass="table" Width="100%" CellPadding="1"
                                    AutoGenerateColumns="False">
                                    <SelectedItemStyle CssClass="select"></SelectedItemStyle>
                                    <AlternatingItemStyle CssClass="alter"></AlternatingItemStyle>
                                    <ItemStyle CssClass="item"></ItemStyle>
                                    <HeaderStyle CssClass="head"></HeaderStyle>
                                    <FooterStyle CssClass="foot"></FooterStyle>
                                    <Columns>
                                        <asp:TemplateColumn HeaderText="Serial Number">
                                            <HeaderStyle Width="15%"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                            <ItemTemplate>
                                                <asp:TextBox ID="Serial_Num" runat="server" CssClass="form-control" Width="100%"
                                                    MaxLength="10" Text='<%# DataBinder.Eval(Container.DataItem, "Serial_Num").ToString().Trim() %>'>
                                                </asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateColumn>
                                        <asp:TemplateColumn HeaderText="Ship Quantity">
                                            <HeaderStyle Width="25%"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle"></ItemStyle>
                                            <ItemTemplate>
                                                <asp:TextBox ID="Ship_Quantity" runat="server" CssClass="form-control" Width="100%"
                                                    MaxLength="18" Text='<%# DataBinder.Eval(Container.DataItem, "Ship_Quantity").ToString().Trim() %>'>
                                                </asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateColumn>
                                    </Columns>
                                </asp:DataGrid>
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
                            <input type="hidden" id="array_store" name="ArrayStore" value="" runat="server" />
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <%--<footer>© 2016 . All rights reserved. </footer>--%>
        </div>
        <!-- /#page-content-wrapper -->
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

        <!-- IE10 viewport hack for Surface/desktop Windows 8 bug -->

        <script type="text/javascript" src="<%= Page.ResolveUrl("~/js/comman.js")%>"></script>

        <script type="text/javascript">
            function setVal(val) {
                var hidden = document.getElementById('array_store');
                hidden.value = val;

            }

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
