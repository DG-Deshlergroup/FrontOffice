<%@ Page Language="C#" AutoEventWireup="true" CodeFile="frmTradingPartnerList.aspx.cs"
    Inherits="Edi_frmTradingPartnerList" %>
<%@ Register Src="~/Edi/CommonModal.ascx" TagName="modal" TagPrefix="uc" %>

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
    <link rel="stylesheet" href="<%= Page.ResolveUrl("~/style/form.css") %>" type="text/css" />
    <link rel="stylesheet" href="<%= Page.ResolveUrl("~/css/toastr.css") %>" type="text/css" />

    <script type="text/javascript" src="<%= Page.ResolveUrl("~/js/jquery-2.2.3.min.js")%>"></script>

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

        function showMsg(message, type) {
            if (type)
                toastr.success(message);
            else
                toastr.error(message);
        }
    </script>

</head>
<body>
    <form id="Form1" method="post" runat="server" class="form-horizontal">
    <uc:modal ID="ucModal" runat="server" />
    <%--<nav class="navbar navbar-inverse navbar-fixed-top" role="navigation">
         <div class="navbar-header">
            <a href="home" class="logo"><img src="<%= Page.ResolveUrl("~/images/logo.png") %>" alt="" /></a>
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
                        <li role="presentation" class="active"><a href="frmTradingPartnerList.aspx">General</a></li>
                        <li><a href="frmmapfilemaintxml.aspx">Inbound Map</a></li>
                        <li><a href="frmmapfilemaintout.aspx">Outbound Map</a></li>
                        <li><a href="frmcontactinfo.aspx">Contact Info</a></li>
                        <li><a href="frmspecialfields.aspx">Special Fields</a></li>
                    </ul>
                    <div class="tab-content erp_tab_content">
                        <!--General Info-->
                        <div role="tabpanel" class="tab-pane fade in active" id="tblMain" runat="server">
                            <div class="col-sm-12">
                                <div class="form-group">
                                    <div class="col-sm-6">
                                        <button id="btnCreateTrdPartnr" type="button" runat="server" class="btn btn-primary" onserverclick="btnCreateTrdPartnr_Click">
                                            Create Partner</button>
                                    </div>
                                    <div class="col-sm-offset-3 col-sm-3">
                                        <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control print_rgt_btn"
                                            placeholder="Enter search text" MaxLength="50"></asp:TextBox>
                                    </div>
                                </div>
                                <button id="btnToTop" title="Go to top" class="btn-top">
                                    <i class="fa fa-chevron-up"></i>
                                </button>
                            </div>
                            <div class="clearfix">
                            </div>
                            <hr class="hrmrg" />
                            <div class="col-sm-12">
                                <div id="staticheader">
                                </div>
                            </div>
                            <div class="col-sm-12 table-responsive fixed-header">
                                <asp:GridView ID="gvTradingPartner" runat="server" AutoGenerateColumns="false" DataKeyNames="Tp_Id"
                                    OnPageIndexChanging="gvTradingPartners_PageIndexChanging" OnRowDeleting="gvTradingPartners_RowDeleting"
                                    OnRowEditing="gvTradingPartners_RowEditing" CssClass="table footable-loaded grid-table"
                                    AllowSorting="true" OnSorting="gvTradingPartners_Sorting" OnRowDataBound="gvTradingPartners_RowDataBound"
                                    OnRowCreated="gvTradingPartners_RowCreated">
                                    <Columns>
                                        <asp:BoundField DataField="Tp_Id" HeaderText="Tp Id" SortExpression="Tp_Id" />
                                        <asp:TemplateField HeaderText="Tp Name" SortExpression="Tp_Name">
                                            <ItemTemplate>
                                                <asp:Label ID="lblTpName" runat="server" Text='<%# Eval("Tp_Name") %>' CssClass="control-label"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="Van_Netwrk_id" HeaderText="Van Network Id" SortExpression="Van_Netwrk_id" />
                                        <asp:BoundField DataField="Intchg_Hdr_Type" HeaderText="Intchg Hdr Type" SortExpression="Intchg_Hdr_Type" />
                                        <asp:TemplateField HeaderText="Action">
                                            <ItemTemplate>
                                                <asp:ImageButton ID="imgBtnEdit" runat="server" CommandName="Edit" CssClass="edit-link"
                                                    ImageUrl="~/images/editt.png" ToolTip="edit" />
                                                    <button type="button" id="deleteButton_<%# Eval("Tp_Name") %>" class="imgbtn delete-btn" onclick="confirmModal(this,'Confirmation','Are you sure you want to delete Trading Partner :<%# Eval("Tp_Name") %> ?');" title="Click to Delete"></button>                                                                                                 
                                                <asp:ImageButton runat="server" ID="imgBtnDelete" ImageUrl="~/images/deletee.png"
                                                    CommandName="Delete" CssClass="delete-link btnDelete" ToolTip="delete" style="display:none" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                            <div class="clearfix">
                            </div>
                            <div class="col-sm-12 no-record-msg">
                                <asp:Label ID="lblNoRecord" runat="server" Text="No record available" Visible="false"></asp:Label>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <%--<footer>© 2016 . All rights reserved. </footer>--%>
        <!-- /#page-content-wrapper -->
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

    <script type="text/javascript" src="<%= Page.ResolveUrl("~/js/jquery-2.2.3.min.js")%>"></script>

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

            //TODO: To perform grid search using jquery
            $('#txtSearch').keyup(function(e) {
                if (e.keyCode == 13 && $(this).val() == "") {
                    e.preventDefault();
                }
                else {
                    SearchGrid('txtSearch', 'gvTradingPartner');
                    
                    BindGridHead('gvTradingPartner', 'staticheader', 'search');
                }
            });
        });

        $(window).load(function() {
            BindGridHead('gvTradingPartner', 'staticheader', 'nonsearch');
        });

        $(window).resize(function() {
            BindGridHead('gvTradingPartner', 'staticheader', 'nonsearch');
        });
        function confirmModal(control,title, message) {
            $("#ConfirmAlertModalHeaderLabel").text(title)
            $("#ConfirmAlertModalLabel").text(message)
            $('#ConfirmAlertModal').modal('show');
            modalConfirm(function(confirm) {
            modalConfirm(function(confirm) {
                if (confirm) {
                    var ctrl = $(control).closest('tr').find('.btnDelete');
                    $(ctrl).click();
                }
            });
            });
        }
        var modalConfirm = function(callback) {
            $("#btnYesConfitm").on("click", function() {
                callback(true);
                $("#ConfirmAlertModal").modal('hide');
            });
            $("#btnNotConfitm").on("click", function() {
                callback(false);
                $("#ConfirmAlertModal").modal('hide');
            });
        };
    </script>

    </form>
</body>
</html>
