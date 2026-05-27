<%@ Page Language="C#" AutoEventWireup="true" CodeFile="frmshipto.aspx.cs" Inherits="FrontOffice.Edi.frmshipto" %>

<%@ Register TagPrefix="ami" Namespace="AMI.Parts" Assembly="AMI.Parts" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml" style="background-color:White;">
<head>
    <meta http-equiv="X-UA-Compatible" content="IE=edge">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <!-- The above 3 meta tags *must* come first in the head; any other head content must come *after* these tags -->
    <meta name="description" content="">
    <meta name="author" content="">
    <link rel="icon" href="favicon.ico">
    <title>AMI AutoAgent ERP</title>
    <link rel="stylesheet" href="<%= Page.ResolveUrl("~/css/style.css") %>" type="text/css" />
    <link rel="stylesheet" href="<%= Page.ResolveUrl("~/css/custum.css") %>" type="text/css" />
    <link rel="stylesheet" href="<%= Page.ResolveUrl("~/css/datepicker.css") %>" type="text/css" />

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
    <form id="ShipToMaintenance" class="form-horizontal" method="post" runat="server">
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
                        <li class="active"><a href="asn"><i aria-hidden="true" class="fa fa-caret-right"></i>
                            ASN Maintenance</a> </li>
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
                       <li><a href="frmasnmaintenance.aspx">ASN</a></li>
                        <li><a href="frminventoryadvicemaintenance.aspx">Inventory Advice</a></li>
                        <li class="active"><a href="frmshipto.aspx">Ship TO</a></li>
                        <li><a href="frmasnserial.aspx">Serial</a></li>
                        <li><a href="frmmfgsourcemaint.aspx">T.P.Sources</a></li>
                        <li><a href="frmheatmaster.aspx">Heat Master</a></li>
                    </ul>
                    <div id="tblMain" runat="server" class="tab-content erp_tab_content">
                        <div role="tabpanel" class="tab-pane fade in active" id="transsets">
                            <div class="col-md-12">
                                <asp:ImageButton ID="btnSave" runat="server" ImageUrl="../images/save.png"></asp:ImageButton>
                                <asp:ImageButton ID="btnClear" runat="server" ImageUrl="../images/Clear.png" CausesValidation="False">
                                </asp:ImageButton>
                                <asp:ImageButton ID="btnDelete" runat="server" ImageUrl="../images/Delete.png" CausesValidation="False">
                                </asp:ImageButton>
                                <a class="btn btn-print print_rgt_btn" id="lnkPrint" href="../FormReport.aspx?St">Print</a>
                                <button id="btnToTop" title="Go to top" class="btn-top">
                                    <i class="fa fa-chevron-up"></i>
                                </button>
                            </div>
                            <div class="clearfix">
                            </div>
                            <hr class="hrmrg" />
                            <div class="col-sm-4">
                                <div class="form-group">
                                    <label class="col-sm-3 col-xs-12 control-label" for="server">
                                        Ship To<span class="asterisk">*</span></label>
                                    <div class="col-sm-5 col-xs-9">
                                        <asp:TextBox ID="Ship_To" runat="server" MaxLength="15" AutoPostBack="True" CssClass="form-control"
                                            OnTextChanged="Ship_To_TextChanged" TabIndex="1"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfvShipTo" runat="server" Display="Dynamic"
                                            ControlToValidate="Ship_To" ErrorMessage="Ship To is required"></asp:RequiredFieldValidator>
                                    </div>
                                    <div class="col-sm-2 col-xs-3 amidivpadd0">
                                        <ami:Lookup CssClass="search_icon_content" ID="lkpShipperNum" runat="server" ImageUrl="../images/search.png"
                                            LookUpPostBack="True" LkWidth="550px" ControlId="Ship_To" LkSql="select * from EDI40040"
                                            LkHeight="400px"></ami:Lookup>
                                    </div>
                                </div>
                            </div>
                            <div class="col-sm-4">
                                <div class="form-group">
                                    <label class="col-sm-4 col-xs-12 control-label" for="server">
                                        Supplier Code</label>
                                    <div class="col-sm-6 col-xs-9">
                                        <asp:TextBox ID="Supplier_Code" runat="server" MaxLength="15" CssClass="form-control"
                                            TabIndex="2"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="col-sm-4">
                                <div class="form-group">
                                    <label class="col-sm-4 col-xs-12 control-label" for="server">
                                        Int Consignee</label>
                                    <div class="col-sm-6 col-xs-9">
                                        <asp:TextBox ID="Int_Consignee" runat="server" MaxLength="15" CssClass="form-control"
                                            TabIndex="3"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="clearfix">
                            </div>
                            <div class="col-sm-12">
                                <div class="table-responsive">
                                    <asp:DataGrid ID="dgDetail" runat="server" Width="100%" CssClass="table footable"
                                        AutoGenerateColumns="False" CellPadding="1" AllowPaging="True" PageSize="50">
                                        <SelectedItemStyle CssClass="select"></SelectedItemStyle>
                                        <AlternatingItemStyle CssClass="alter"></AlternatingItemStyle>
                                        <ItemStyle CssClass="item"></ItemStyle>
                                        <HeaderStyle CssClass="head"></HeaderStyle>
                                        <FooterStyle CssClass="foot"></FooterStyle>
                                        <Columns>
                                            <asp:TemplateColumn>
                                                <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                                <ItemTemplate>
                                                    <asp:CheckBox runat="server" ID="CheckDelete" EnableViewState="true"></asp:CheckBox>
                                                </ItemTemplate>
                                            </asp:TemplateColumn>
                                            <asp:TemplateColumn HeaderText="Part Num">
                                                <ItemTemplate>
                                                    <asp:TextBox runat="server" ID="Part_Number" CssClass="form-control" MaxLength="30"
                                                        Text='<%# DataBinder.Eval(Container.DataItem, "Part_Number").ToString().Trim() %>'></asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateColumn>
                                            <asp:TemplateColumn HeaderText="Line No">
                                                <ItemTemplate>
                                                    <asp:TextBox runat="server" ID="Line_No" CssClass="form-control" MaxLength="10" Text='<%# DataBinder.Eval(Container.DataItem, "Line_No").ToString().Trim() %>'>
                                                    </asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateColumn>
                                            <asp:TemplateColumn HeaderText="PO No">
                                                <ItemTemplate>
                                                    <asp:TextBox runat="server" ID="Po_No" CssClass="form-control" MaxLength="20" Text='<%# DataBinder.Eval(Container.DataItem, "Po_No").ToString().Trim() %>'>
                                                    </asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateColumn>
                                            <asp:TemplateColumn HeaderText="Eng Change">
                                                <ItemTemplate>
                                                    <asp:TextBox runat="server" ID="Eng_Change" CssClass="form-control" MaxLength="10"
                                                        Text='<%# DataBinder.Eval(Container.DataItem, "Eng_Change").ToString().Trim() %>'>
                                                    </asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateColumn>
                                            <asp:TemplateColumn HeaderText="Uom">
                                                <ItemTemplate>
                                                    <asp:TextBox runat="server" ID="Uom" CssClass="form-control" MaxLength="6" Text='<%# DataBinder.Eval(Container.DataItem, "Uom").ToString().Trim() %>'>
                                                    </asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateColumn>
                                            <asp:TemplateColumn HeaderText="Dock Code">
                                                <ItemTemplate>
                                                    <asp:TextBox runat="server" ID="Dock_Code" CssClass="form-control" MaxLength="10"
                                                        Text='<%# DataBinder.Eval(Container.DataItem, "Dock_Code").ToString().Trim() %>'>
                                                    </asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateColumn>
                                            <asp:TemplateColumn HeaderText="Line Feed">
                                                <ItemTemplate>
                                                    <asp:TextBox runat="server" ID="Line_Feed" CssClass="form-control" MaxLength="10"
                                                        Text='<%# DataBinder.Eval(Container.DataItem, "Line_Feed").ToString().Trim() %>'>
                                                    </asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateColumn>
                                            <asp:TemplateColumn HeaderText="Reserve Line">
                                                <ItemTemplate>
                                                    <asp:TextBox runat="server" ID="Reserve_Line" CssClass="form-control" MaxLength="10"
                                                        Text='<%# DataBinder.Eval(Container.DataItem, "Reserve_Line").ToString().Trim() %>'>
                                                    </asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateColumn>
                                            <asp:TemplateColumn HeaderText="Plant Code">
                                                <ItemTemplate>
                                                    <asp:TextBox runat="server" ID="Plant_Code" CssClass="form-control" MaxLength="10"
                                                        Text='<%# DataBinder.Eval(Container.DataItem, "Plant_Code").ToString().Trim() %>'>
                                                    </asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateColumn>
                                            <asp:TemplateColumn HeaderText="Delivery Order No">
                                                <ItemTemplate>
                                                    <asp:TextBox runat="server" ID="Delivery_Order_No" CssClass="form-control" MaxLength="10"
                                                        Text='<%# DataBinder.Eval(Container.DataItem, "Delivery_Order_No").ToString().Trim() %>'>
                                                    </asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateColumn>
                                            <asp:TemplateColumn HeaderText="Storage Loc">
                                                <ItemTemplate>
                                                    <asp:TextBox runat="server" ID="Storage_Location" CssClass="form-control" MaxLength="10"
                                                        Text='<%# DataBinder.Eval(Container.DataItem, "Storage_Location").ToString().Trim() %>'>
                                                    </asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateColumn>
                                            <asp:TemplateColumn HeaderText="Line Supply Loc">
                                                <ItemTemplate>
                                                    <asp:TextBox runat="server" ID="Line_Supply_Location" CssClass="form-control" MaxLength="10"
                                                        Text='<%# DataBinder.Eval(Container.DataItem, "Line_Supply_Location").ToString().Trim() %>'>
                                                    </asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateColumn>
                                            <asp:TemplateColumn HeaderText="Retur Cntr">
                                                <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                                <ItemTemplate>
                                                    <asp:CheckBox runat="server" ID="Returnable_Cntr" EnableViewState="true" Checked='<%# (DataBinder.Eval(Container.DataItem, "Returnable_Cntr").ToString() == "Y")?true:false %>'>
                                                    </asp:CheckBox>
                                                </ItemTemplate>
                                            </asp:TemplateColumn>
                                        </Columns>
                                    </asp:DataGrid>
                                </div>
                                <hr class="hrmrg" />
                            </div>
                            <div class="clearfix">
                            </div>
                            <%--<div class="col-lg-12">
                                <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="True"
                                    ShowSummary="False"></asp:ValidationSummary>
                            </div>--%>
                        </div>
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

    <!-- bootstrap datepicker -->

    <script type="text/javascript" src="<%= Page.ResolveUrl("~/js/bootstrap-datepicker.js")%>"></script>

    <script type="text/javascript" src="<%= Page.ResolveUrl("~/js/bootstrap-timepicker.js")%>"></script>

    <link rel="stylesheet" href="<%= Page.ResolveUrl("~/css/Footable/footable.min.css") %>"
        type="text/css" />

    <script type="text/javascript" src="<%= Page.ResolveUrl("~/js/Footable/footable.min.js")%>"></script>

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

            //new resonsive table

            var $span = $("#dgDetail");
            if ($('#dgDetail tr').length > 0) {

                if ($span.has("tbody")) $span.find("tbody").children().unwrap();
                $span.find("tr:first").wrap("<thead />");
                $span.find("tr").not(":first").wrapAll("<tbody />");

                //$span.find("tr.item").wrapAll("<tbody />");

                var s = $span.find('thead').html();
                $span.find('thead').html(s.split('td').join('th'));
                var i = 0;
                $span.find('thead th').each(function() {

                    if (i == 0 || i == 1 || i == 2) {
                        if (i == 0)
                        { $(this).attr("data-class", "expand"); }
                    }
                    else { $(this).attr("data-hide", "phone"); }

                    $(this).attr("scope", "col");
                    i++;
                });

                $span.footable();
                $span.find('tr:last td').removeClass("expand");
            }
        }); 
    </script>

    </form>
</body>
</html>
