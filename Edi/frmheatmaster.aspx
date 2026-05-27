<%@ Page Language="C#" AutoEventWireup="true" CodeFile="frmheatmaster.aspx.cs" Inherits="Edi_frmheatmaster" %>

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
    <meta content="http://schemas.microsoft.com/intellisense/ie5" name="vs_targetSchema" />
    <link rel="stylesheet" href="<%= Page.ResolveUrl("~/style/form.css") %>" type="text/css" />
    <link rel="stylesheet" href="<%= Page.ResolveUrl("~/css/bootstrap-datetimepicker.min.css") %>"
        type="text/css" />

    <script type="text/javascript" src="<%= Page.ResolveUrl("~/JScript/NewRowGrid1.js")%>"></script>
<style type="text/css">
    .form-control
    {
        height:33px;
    }
</style>
</head>
<body>
    <form id="form1" runat="server">
    <asp:HiddenField ID="hdfUpdateCustHeatNum" runat="server" Value="" />
    <asp:HiddenField ID="hdnIsSearch" runat="server" Value="0" />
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
                        <li><a href="tplist"><i aria-hidden="true" class="fa fa-caret-right"></i>Trading Partner</a>
                        </li>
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
                        <li><a href="frmshipto.aspx">Ship TO</a></li>
                        <li><a href="frmasnserial.aspx">Serial</a></li>
                        <li><a href="frmmfgsourcemaint.aspx">T.P.Sources</a></li>
                        <li class="active"><a href="frmheatmaster.aspx">Heat Master</a></li>
                    </ul>                    
                    <!-- Application File Content -->
                    <div class="tab-content erp_tab_content">
                    <div class="col-sm-4">
                                <asp:ImageButton ID="btnSave" AlternateText="Save" runat="server" ImageUrl="~/images/save.png">
                            </asp:ImageButton>
                            <asp:ImageButton ID="btnClear" runat="server" CausesValidation="false" ImageUrl="~/images/clear.png">
                            </asp:ImageButton>
                            <button id="btnToTop" title="Go to top" class="btn-top">
                                <i class="fa fa-chevron-up"></i>
                            </button>                            
                            </div>
                            <div class="col-sm-4">
                            <asp:DropDownList ID="ddlAssignUnAssignHeatCode" runat="server" CssClass="dropdown ddl-filter"
                                AutoPostBack="true" OnSelectedIndexChanged="ddlAssignUnAssignHeatCode_SelectedIndexChanged">
                                <asp:ListItem Value="ALL" Text="All" Selected="True"></asp:ListItem>
                                <asp:ListItem Value="A" Text="Assigned Cust Heat Number"></asp:ListItem>
                                <asp:ListItem Value="U" Text="UnAssigned Cust Heat Number"></asp:ListItem>
                            </asp:DropDownList>
                            </div>
                        <div class="col-sm-4">
                                <div class="col-sm-9">
                                   <asp:TextBox ID="txtsearch" runat="server" CssClass="form-control search-input-heat" placeholder="enter heat number"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvSearch" runat="server" ControlToValidate="txtSearch"
                                        Display="Dynamic" ValidationGroup="searchvalidate" ErrorMessage="Heat number is required"></asp:RequiredFieldValidator>
                                </div>
                                <asp:Button ID="btnSearch" runat="server" CssClass="btn ok_btn btn_search" OnClick="btnSearch_Click" Text="Search" ValidationGroup="searchvalidate"/>
                            </div>
                        <div class="clearfix">
                        </div>
                        <hr class="hrmrg" />
                        <!--Inbound Field-->
                        <div class="btn-new-block">
                            <div class="row">
                            <div class="col-sm-6">
                            <asp:ImageButton ID="btnTopPrev" runat="server" CssClass="btn btn-btn" title="Prev"
                                CausesValidation="false" ImageUrl="../images/previous.png" data-toggle="tooltip"
                                data-placement="top" Visible="false" OnClick="btnPrevious_Click"></asp:ImageButton>
                            <asp:ImageButton ID="btnTopNext" runat="server" CssClass="btn btn-btn" title="Next"
                                CausesValidation="false" ImageUrl="../images/next.png" data-toggle="tooltip"
                                data-placement="top" Visible="false" OnClick="btnNext_Click"></asp:ImageButton>
                            </div>
                            <div class="col-sm-5">
                            <asp:Label ID="lblTopPageCount" runat="server" style="float:right"></asp:Label>
                            </div>
                            </div>
                        </div>
                        <div class="clearfix">
                        </div>
                        <div class="col-sm-12">
                            <div id="staticheader">
                            </div>
                        </div>
                        <div class="col-sm-12 table-responsive fixed-header">
                            <asp:DataGrid ID="dgHeatMaster" TabIndex="-1" runat="server" CssClass="table footable-loaded tbl-heat"
                                AutoGenerateColumns="False" AllowSorting="true" OnItemDataBound="dgHeatMaster_ItemDataBound">
                                <SelectedItemStyle CssClass="select"></SelectedItemStyle>
                                <AlternatingItemStyle CssClass="alter"></AlternatingItemStyle>
                                <ItemStyle CssClass="item"></ItemStyle>
                                <HeaderStyle CssClass="head"></HeaderStyle>
                                <FooterStyle CssClass="foot"></FooterStyle>
                                <Columns>
                                    <asp:TemplateColumn SortExpression="Cust_Heat_Num" HeaderText="Customer Heat Number">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCustHeatNum" CssClass="form-control" Text='<%# DataBinder.Eval(Container,"DataItem.Cust_Heat_Num")%>'
                                                runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateColumn>
                                    <asp:TemplateColumn SortExpression="Mill_Heat_Num" HeaderText="Mill Heat Number">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtMillHeatNum" runat="server" Text='<%# DataBinder.Eval(Container,"DataItem.Mill_Heat_Num")%>'
                                                CssClass="form-control txtmill" MaxLength="15" placeholder="null">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateColumn>
                                    <asp:TemplateColumn SortExpression="Mill_Heat_Date" HeaderText="Mill Heat Date">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtMillHeatDate" runat="server" Text='<%# DataBinder.Eval(Container,"DataItem.Mill_Heat_Date")%>'
                                                CssClass="form-control txt-date" placeholder="null" onkeypress="return false;">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateColumn>
                                </Columns>
                            </asp:DataGrid>
                        </div>
                        <div class="clearfix">
                        </div>
                        <div class="btn-new-block">
                            <div class="row">
                            <div class="col-sm-6">
                            <asp:ImageButton ID="btnBottomPrevious" runat="server" CssClass="btn btn-btn" title="Prev"
                                CausesValidation="false" ImageUrl="../images/previous.png" data-toggle="tooltip"
                                data-placement="top" Visible="false" OnClick="btnPrevious_Click"></asp:ImageButton>
                            <asp:ImageButton ID="btnBottomNext" runat="server" CssClass="btn btn-btn" title="Next"
                                CausesValidation="false" ImageUrl="../images/next.png" data-toggle="tooltip"
                                data-placement="top" Visible="false" OnClick="btnNext_Click"></asp:ImageButton>
                            </div>
                            <div class="col-sm-5">
                            <asp:Label ID="lblBottomPageCount" style="float:right;" runat="server"></asp:Label>
                            </div>
                            </div>
                        </div>
                        <div class="no-record-msg">
                            <asp:Label ID="lblNoRecordMsg" runat="server"></asp:Label>
                        </div>
                        <!--Inbound Field-->
                    </div>
                    <!-- Application File Content -->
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

    <script type="text/javascript" src="<%= Page.ResolveUrl("~/js/jquery.min.js")%>"></script>

    <script type="text/javascript">        window.jQuery || document.write('<script src="<%= Page.ResolveUrl("~/js/jquery.min.js")%>"><\/script>')</script>

    <script type="text/javascript" src="<%= Page.ResolveUrl("~/js/bootstrap.min.js")%>"></script>

    <script type="text/javascript" src="<%= Page.ResolveUrl("~/js/menu.js")%>"></script>

    <script type="text/javascript" src="<%= Page.ResolveUrl("~/js/bootstrap-datetimepicker-moment.js")%>"></script>

    <script type="text/javascript" src="<%= Page.ResolveUrl("~/js/bootstrap-datetimepicker.min.js")%>"></script>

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

        $(function() {
            $('.txt-date').datetimepicker({ useCurrent: false }).on('dp.change', function(e) {
                $('.txt-date').datetimepicker('hide');
            });
        });

        $(".txt-date").blur(function() {
            var custHeatNum = $(this).closest("tr").find("td:first span").text();
            var millHeatNum = $(this).closest("tr").find("td .txtmill").val();
            var millHeatDate = $(this).val();
            if (millHeatNum != "") {
                var SetVal = custHeatNum + "-" + millHeatNum.trim() + "-" + millHeatDate.trim();
                AssignToHiddenField(SetVal);
            }
        })

        $(".txtmill").blur(function() {
            var custHeatNum = $(this).closest("tr").find("td:first span").text();
            var millHeatDate = $(this).closest("tr").find("td:last .txt-date").val();
            var millHeatNum = $(this).val();
            if (millHeatDate != "") {
                var SetVal = custHeatNum + "-" + millHeatNum.trim() + "-" + millHeatDate.trim();
                AssignToHiddenField(SetVal);
            }
        })

        function AssignToHiddenField(setVal) {
            if ($("#hdfUpdateCustHeatNum").val() == "")
                $("#hdfUpdateCustHeatNum").val(setVal);
            else {
                setVal = $("#hdfUpdateCustHeatNum").val() + "," + setVal;
                $("#hdfUpdateCustHeatNum").val(setVal);
            }
        }

        $(window).load(function() {
            BindGridHead('dgHeatMaster', 'staticheader', 'nonsearch');
        });

        $(window).resize(function() {
            BindGridHead('dgHeatMaster', 'staticheader', 'search');
        });
    </script>

    </form>
</body>
</html>
