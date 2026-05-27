<%@ Page Language="C#" AutoEventWireup="true" CodeFile="frmelemmaint.aspx.cs" MaintainScrollPositionOnPostback="true"
    Inherits="FrontOffice.Edi.frmelemmaint" %>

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
    <%--<link href="../css/datatable/dataTables.bootstrap.min.css" rel="stylesheet">
    <link href="../css/datatable/responsive.bootstrap.min.css" rel="stylesheet">--%>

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
                <h1 id="headerTitle" runat="server"></h1>
            </div>
        </div>
       <div class="main_content" style="background-color:White;">
            <div class="content_box atw-p0 content_box_new" style="margin-left:-5px;margin-top:20px;height:100%;">
                <div>
                    <!-- Nav tabs -->
                    <ul class="nav nav-tabs erp_tabs" role="tablist">
                         <li role="presentation"><a href="frmdictmaint.aspx">Trans. Sets</a></li>
                        <li role="presentation"><a href="frmsegmaint.aspx">Segments</a></li>
                        <li role="presentation" class="active"><a href="frmelemmaint.aspx">Elements</a></li>
                        <li role="presentation"><a href="frmsubelemmaint.aspx">Sub Element</a></li>
                        <li role="presentation"><a href="frmdicttool.aspx">Tools</a></li>
                    </ul>
                    <div class="tab-content erp_tab_content">
                        <div role="tabpanel" class="tab-pane fade in active" id="transsets">
                            <div class="col-md-12">
                                <asp:ImageButton ID="btnSave" AlternateText="Save" runat="server" ImageUrl="~/images/save.png">
                                </asp:ImageButton>
                                <asp:ImageButton ID="btnClear" runat="server" CausesValidation="false" ImageUrl="~/images/clear.png">
                                </asp:ImageButton>
                                <asp:ImageButton ID="btnDelete" runat="server" CausesValidation="false" ImageUrl="~/images/delete.png">
                                </asp:ImageButton>
                                <a class="btn btn-print print_rgt_btn" id="lnkPrint" href="../FormReport.aspx?El">Print</a>
  <button id="btnToTop" title="Go to top" class="btn-top"><i class="fa fa-chevron-up"></i></button>
                            </div>
                            <div class="clearfix">
                            </div>
                            <hr class="hrmrg"/>
                            <div class="col-sm-12 col-lg-6">
                                <div class="form-group">
                                    <label class="col-sm-3 col-xs-12 control-label" for="server">
                                        Element ID<span class="asterisk">*</span></label>
                                    <div class="col-sm-4 col-xs-9">
                                        <asp:TextBox ID="ElemId" runat="server" CssClass="form-control" MaxLength="4" AutoPostBack="True"
                                            OnTextChanged="ElemId_TextChanged" placeholder="Enter Element No"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Element is required"
                                            ControlToValidate="ElemId" Display="Dynamic"></asp:RequiredFieldValidator>
                                    </div>
                                    <div class="col-sm-1 col-xs-3 amidivpadd0">
                                        <ami:Lookup ID="Lookup1" CssClass="search_icon_content" runat="server" ImageUrl="../images/search.png"
                                            ControlId="ElemId" LkSql="select * from EDI00155" LookUpPostBack="True" LkWidth="550px">
                                        </ami:Lookup>
                                    </div>
                                </div>
                            </div>
                            <div class="col-sm-12 col-lg-6">
                                <div class="form-group">
                                    <label class="col-sm-3 col-xs-12 control-label" for="server">
                                        Element Name</label>
                                    <div class="col-sm-5">
                                        <asp:TextBox ID="ElemName" runat="server" CssClass="form-control" MaxLength="25"
                                            placeholder="Enter Element Name"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="clearfix">
                            </div>
                            <div class="col-sm-12 col-lg-6">
                                <div class="form-group">
                                    <label class="col-sm-3 col-xs-12 control-label" for="server">
                                        Element Type</label>
                                    <div class="col-sm-5">
                                        <asp:DropDownList ID="ElemType" runat="server" CssClass="dropdown" AutoPostBack="True"
                                            OnSelectedIndexChanged="ElemType_SelectedIndexChanged">
                                            <asp:ListItem Value="AN">AN</asp:ListItem>
                                            <asp:ListItem Value="DT">DT</asp:ListItem>
                                            <asp:ListItem Value="ID">ID</asp:ListItem>
                                            <asp:ListItem Value="N0">N0</asp:ListItem>
                                            <asp:ListItem Value="N1">N1</asp:ListItem>
                                            <asp:ListItem Value="N2">N2</asp:ListItem>
                                            <asp:ListItem Value="R">R</asp:ListItem>
                                            <asp:ListItem Value="TM">TM</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                            <div class="col-sm-12 col-lg-6">
                                <div class="form-group">
                                    <label class="col-sm-3 col-xs-12 control-label" for="server">
                                        Length</label>
                                    <div class="col-sm-3 col-xs-6">
                                        <asp:TextBox ID="ElemLenMin" runat="server" CssClass="form-control" MaxLength="4"
                                            placeholder="Minimum"></asp:TextBox>
                                    </div>
                                    <div class="col-sm-3 col-xs-6">
                                        <asp:TextBox ID="ElemLenMax" runat="server" CssClass="form-control" MaxLength="4"
                                            placeholder="Maximum"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="clearfix">
                        </div>
                        <!--Elements Table-->
                        <div class="col-md-12">
                            <input id="InsertRows" type="hidden" value="0" name="InsertRows" runat="server">
                            <div id="staticheader">
                                </div>
                            <div class="table-responsive fixed-header">
                            <asp:DataGrid ID="dgCode" TabIndex="-1" runat="server" CssClass="footable table table-striped table-bordered dt-responsive nowrap"
                                AutoGenerateColumns="False" CellPadding="3" HorizontalAlign="Left"
                                BorderColor="#3979A5" Width="100%" ShowFooter="true">
                                <SelectedItemStyle CssClass="select"></SelectedItemStyle>
                                <AlternatingItemStyle CssClass="alter"></AlternatingItemStyle>
                                <ItemStyle CssClass="item"></ItemStyle>
                                <HeaderStyle Font-Bold="true" BackColor="#eaeaec" CssClass="head"></HeaderStyle>
                                <FooterStyle CssClass="foot"></FooterStyle>
                                <Columns>
                                    <asp:TemplateColumn HeaderText="Elem Code">
                                        <ItemTemplate>
                                            <asp:TextBox ID="Elem_Code" CssClass="form-control" Text='<%# DataBinder.Eval(Container,"DataItem.Elem_Code")%>'
                                                runat="server" MaxLength="5">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateColumn>
                                    <asp:TemplateColumn HeaderText="Elem Code Desc">
                                        <ItemTemplate>
                                            <asp:TextBox runat="server" Text='<%# DataBinder.Eval(Container,"DataItem.Elem_Code_Desc")%>'
                                                ID="Elem_Code_Desc" CssClass="form-control" MaxLength="60">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                        <FooterStyle HorizontalAlign="Right" />
                                        <FooterTemplate>
                                        <asp:Button ID="ButtonAdd" runat="server" Text="Add New Row" CssClass="btn btn-primary" OnClick="ButtonAddRow_Click"/>
                                        </FooterTemplate>
                                    </asp:TemplateColumn>
                                </Columns>
                                <PagerStyle Visible="False" HorizontalAlign="Left" ForeColor="#000066" BackColor="White"
                                    Mode="NumericPages"></PagerStyle>
                            </asp:DataGrid>
                            </div>
                        </div>
                        <div class="clearfix">
                        </div>
                        <!--Elements Table-->
                    </div>
                </div>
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

    <%--<script src="../js/datatable/responsive.bootstrap.min.js"></script>

    <script src="../js/datatable/jquery.dataTables.min.js"></script>

    <script src="../js/datatable/dataTables.bootstrap.min.js"></script>

    <script src="../js/datatable/dataTables.responsive.min.js"></script>--%>
    <!-- IE10 viewport hack for Surface/desktop Windows 8 bug -->

    <script type="text/javascript" src="<%= Page.ResolveUrl("~/js/comman.js")%>"></script>

    <script type="text/javascript">
        var lastRow ="";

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

            var $span = $("#dgCode");
            if ($('#dgCode tr').length > 0) {

                if ($span.has("tbody")) $span.find("tbody").children().unwrap();
                $span.find("tr:first").wrap("<thead />");
                $span.find("tr").not(":first").wrapAll("<tbody />");
                var s = $span.find('thead').html();
                $span.find('thead').html(s.split('td').join('th'));
                var i = 0;
                $span.find('thead th').each(function() {

                    if (i == 0 || i == 1) {
                        if (i == 0)
                        { $(this).attr("data-class", "expand"); }
                    }
                    else { $(this).attr("data-hide", "phone"); }

                    $(this).attr("scope", "col");
                    i++;
                });

                $span.footable();
                //  $span.find('tr:last td').removeClass("expand");
            }
        });


        $(function() {
            $(".gw-nav > li > a.trigger").on("click", function(e) {
                var current = $(this).next();
                current.toggle();
                e.stopPropagation();
            });
        });

        $(window).load(function() {
            BindGridHead('dgCode', 'staticheader', 'nonsearch');
        });

        $(window).resize(function() {
        BindGridHead('dgCode', 'staticheader', 'nonsearch');
    });

    function ScrollToBottom() {
        $(".fixed-header").animate(
        { scrollTop: $('.fixed-header').prop("scrollHeight") 
        }, 1000);
    }
    </script>

    </form>
</body>
</html>
