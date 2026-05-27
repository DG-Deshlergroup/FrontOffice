<%@ Page Language="C#" AutoEventWireup="true" CodeFile="vendedioutprocess.aspx.cs"
    Inherits="FrontOffice.VendorRelease.VendorRelease_vendedioutprocess" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml" style="background-color:White;">
<head runat="server">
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
    <link rel="stylesheet" href="<%= Page.ResolveUrl("~/css/datatable/dataTables.bootstrap.min.css") %>"
        type="text/css" />
    <link rel="stylesheet" href="<%= Page.ResolveUrl("~/css/datatable/responsive.bootstrap.min.css") %>"
        type="text/css" />

    <script language="javascript" type="text/javascript">

        function EdiTransmit() {
            var ua = window.navigator.userAgent; // Only IE can use modal - mark 1/15/15
            if ((ua.indexOf('MSIE ') > -1) || (ua.indexOf('Trident/') > -1)) {
                var v2 = window.showModalDialog("../UserControl/webeditransmit.aspx", "", "dialogHeight:400px;dialogWidth:500px;dialogTop:215px;dialogLeft:320px;edge:Raised;center:Yes;status:no;resizable:yes;help:no;scroll:no;");
                return false;
            }
            else {
                var v2 = window.open("../UserControl/webeditransmit.aspx", "", "height=400, width=500, top=215, left=320, resizable=yes, menubar=no");
                return false;
            }
        }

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

        //Added Dynamic html checkbox  on document ready and used hidden field value to check/uncheck
        function addDynamicCheckBox() {
            var tableTdControl = $("#dgVendor tr:first-child th:first-child,.static_tbl tr:first-child th:first-child");
            var $this = $(tableTdControl);
            if ($("#hdnIsCheckedAll").val() == "0")
                $($this).html('<input type="checkbox" class="chk-select-all" data-placement="right">&nbsp;&nbsp;Select');
            else
                $($this).html('<input type="checkbox" class="chk-select-all" checked >&nbsp;&nbsp;Select')

            $("#dgVendor tr:first-child th:first-child .chk-select-all").tooltip();
        }
    </script>

</head>
<body>
    <form id="form1" runat="server" class="form-horizontal">
    <asp:HiddenField ID="hdnIsCheckedAll" runat="server" Value="0" />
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
                <li id="EDI" onclick="SetActiveMenu(this.id)" class="init-arrow-down"><a href="javascript:void(0)">
                    <span class="gw-menu-text"><i>
                        <img src="<%= Page.ResolveUrl("~/images/edi.png") %>" alt="EDI" /></i>EDI</span>
                </a>
                    <ul class="gw-submenu">
                        <li><a href="parameters"><i aria-hidden="true" class="fa fa-caret-right"></i>EDI System
                            Setup</a> </li>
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
                <li id="VR" onclick="SetActiveMenu(this.id)" class="init-arrow-down" runat="server">
                    <a id="lnkEDIVR" runat="server" href="javascript:void(0)"><span class="gw-menu-text">
                        <i>
                            <img src="<%= Page.ResolveUrl("~/images/vendor.png") %>" alt="Vendor Release" /></i>Vendor
                        Release</span></a>
                    <ul id="ulEDIVR" class="gw-submenu" runat="server">
                        <li class="active"><a href="vendoroutbound"><i aria-hidden="true" class="fa fa-caret-right">
                        </i>Vendor EDI Process</a> </li>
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
                        <li><a href="javascript:void(0)">Inbound</a></li>
                        <li class="active"><a href="javascript:void(0)">Outbound</a></li>
                    </ul>
                    <div class="tab-content erp_tab_content" id="tblMain" runat="server">
                        <!-- Outbound 810 -->
                        <div id="outbound810">
                                <div class="col-sm-8">
                                    <asp:ImageButton ID="btnProcess" runat="server" ImageUrl="../images/Process.png"
                                        OnClick="btnProcess_Click"></asp:ImageButton>
                                    <asp:ImageButton ID="btnClear" runat="server" CausesValidation="False" ImageUrl="../images/Clear.png"
                                        OnClick="btnClear_Click"></asp:ImageButton>
                                    <asp:ImageButton ID="btnDelete" runat="server" ImageUrl="../images/Delete.png" OnClick="btnDelete_Click">
                                    </asp:ImageButton>
                                    <button id="btnToTop" title="Go to top" class="btn-top">
                                        <i class="fa fa-chevron-up"></i>
                                    </button>
                                </div>
                                <div class="col-sm-4 search-part">
                                <div class="col-sm-9">
                                    <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" placeholder="enter Vendor ID"
                                        autocomplete="off"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvSearch" runat="server" ControlToValidate="txtSearch"
                                        Display="Dynamic" ValidationGroup="searchvalidate" ErrorMessage="Vendor ID is required"></asp:RequiredFieldValidator>
                                </div>
                                <asp:Button ID="btnSearch" runat="server" CssClass="btn btn-print pull-right" Text="Search"
                                    ValidationGroup="searchvalidate" OnClick="btnSearch_click"></asp:Button>
                            </div>
                                <div class="clearfix">
                                </div>
                                <hr class="hrmrg"/>
                                <div class="col-sm-4">
                                    <asp:RadioButtonList ID="rblSelection" runat="server" CssClass="labels radio_btn_erp"
                                        RepeatDirection="Horizontal" AutoPostBack="True" OnSelectedIndexChanged="rblSelection_SelectedIndexChanged">
                                        <asp:ListItem Value="New">New</asp:ListItem>
                                        <asp:ListItem Value="History">History</asp:ListItem>
                                    </asp:RadioButtonList>
                                </div>
                                <div class="col-sm-8 transit_files">
                                    <asp:Button ID="btnExport" runat="server" Text="Export" CssClass="btn btn-print btn_export"
                                        OnClick="btnExport_Click"></asp:Button>
                                    <asp:Label ID="LabelCount" runat="server" CssClass="label_txt"></asp:Label>
                                    <asp:Button ID="btnTransmit" runat="server" Text="Transmit" CssClass="btn btn-print btn_transmit"
                                        OnClick="btnTransmit_Click" CausesValidation="False"></asp:Button>
                                </div>
                                <div class="clearfix">
                                </div>
                                <hr class="hrmrg"/>
                            <div class="col-lg-12">
                                <%--<hr class="vendor_divider">--%>
                                <div class="btn-block">
                                    <asp:ImageButton ID="btnTopPrev" runat="server" CssClass="btn btn-btn" OnClick="btnPrevious_Click"
                                        title="Prev" CausesValidation="false" ImageUrl="../images/previous.png" data-toggle="tooltip"
                                        data-placement="top" Visible="false"></asp:ImageButton>
                                    <asp:ImageButton ID="btnTopNext" runat="server" CssClass="btn btn-btn" OnClick="btnNext_Click"
                                        title="Next" CausesValidation="false" ImageUrl="../images/next.png" data-toggle="tooltip"
                                        data-placement="top" Visible="false"></asp:ImageButton>
                                </div>
                                <div id="staticheader">
                                    </div>
                                    <div class="table-responsive fixed-header">
                                <asp:DataGrid ID="dgVendor" runat="server" CssClass="footable table grid-vendor" Width="100%"
                                    CellPadding="3" AutoGenerateColumns="False" AllowSorting="True" OnSortCommand="dgVendor_SortCommand">
                                    <SelectedItemStyle CssClass="select"></SelectedItemStyle>
                                    <AlternatingItemStyle CssClass="alter"></AlternatingItemStyle>
                                    <ItemStyle CssClass="item"></ItemStyle>
                                    <HeaderStyle CssClass="head"></HeaderStyle>
                                    <FooterStyle CssClass="foot"></FooterStyle>
                                    <Columns>
                                        <asp:TemplateColumn HeaderText="Select">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chbSelect" runat="server" Checked='<%# DataBinder.Eval(Container.DataItem, "Selection")%>'>
                                                </asp:CheckBox>
                                            </ItemTemplate>
                                        </asp:TemplateColumn>
                                        <asp:BoundColumn DataField="VENDORID" HeaderText="Vendor ID" SortExpression="VENDORID">
                                            <ItemStyle Wrap="False"></ItemStyle>
                                        </asp:BoundColumn>
                                        <asp:BoundColumn DataField="PONUMBER" HeaderText="Purchase Order"></asp:BoundColumn>
                                        <asp:BoundColumn DataField="RELEASENO" HeaderText="Release No"></asp:BoundColumn>
                                        <asp:BoundColumn DataField="ITEMNMBR" HeaderText="Item No"></asp:BoundColumn>
                                        <asp:BoundColumn DataField="RELDATE" HeaderText="Release Date" DataFormatString="{0:g}" SortExpression="RELDATE">
                                            <ItemStyle Wrap="False"></ItemStyle>
                                        </asp:BoundColumn>
                                        <asp:HyperLinkColumn DataNavigateUrlField="File_Id" DataNavigateUrlFormatString="~/Edi/frminmanualviewfile.aspx?FileId={0}&amp;FileType=out"
                                            DataTextField="File_Name" HeaderText="File Name"></asp:HyperLinkColumn>
                                        <asp:HyperLinkColumn DataNavigateUrlField="File_Id" DataNavigateUrlFormatString="~/Edi/frminmanualviewfile.aspx?FileId={0}&amp;FileType=out"
                                            DataTextField="File_Size" HeaderText="File Size"></asp:HyperLinkColumn>
                                    </Columns>
                                    <PagerStyle HorizontalAlign="Right" Mode="NumericPages"></PagerStyle>
                                </asp:DataGrid>
                                </div>
                                <div class="btn-block">
                                    <asp:ImageButton ID="btnBottomPrevious" runat="server" CssClass="btn btn-btn" OnClick="btnPrevious_Click"
                                        title="Prev" CausesValidation="false" ImageUrl="../images/previous.png" data-toggle="tooltip"
                                        data-placement="top" Visible="false"></asp:ImageButton>
                                    <asp:ImageButton ID="btnBottomNext" runat="server" CssClass="btn btn-btn" OnClick="btnNext_Click"
                                        title="Next" CausesValidation="false" ImageUrl="../images/next.png" data-toggle="tooltip"
                                        data-placement="top" Visible="false"></asp:ImageButton>
                                </div>
                            </div>
                            <!-- Outbound 810 -->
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

    <%-- <script src="../js/datatable/responsive.bootstrap.min.js"></script>

    <script src="../js/datatable/jquery.dataTables.min.js"></script>

    <script src="../js/datatable/dataTables.bootstrap.min.js"></script>

    <script src="../js/datatable/dataTables.responsive.min.js"></script>--%>
    <!-- IE10 viewport hack for Surface/desktop Windows 8 bug -->
    <link rel="stylesheet" type="text/css" href="<%= Page.ResolveUrl("~/css/Footable/footable.min.css")%>" />

    <script type="text/javascript" src="<%= Page.ResolveUrl("~/js/Footable/footable.min.js")%>"></script>

    <script type="text/javascript" src="<%= Page.ResolveUrl("~/js/comman.js")%>"></script>

    <script type="text/javascript">
        var gridControlId = "";

        $(window).load(function() {
            addDynamicCheckBox();
            BindGridHead('dgVendor', 'staticheader', 'nonsearch');
        });

        $(window).resize(function() {
        BindGridHead('dgVendor', 'staticheader', 'search');
        });
        
        $(function() {
            $(".gw-nav > li > a.trigger").on("click", function(e) {
                var current = $(this).next();
                current.toggle();
                e.stopPropagation();
            });
        });

        jQuery('#mywindow').click(function() {
            var win = window.open('', '', "width=800, height=600, scrollbars=yes");
            win.document.write('<html><head><link rel="stylesheet" type="text/css" href="<%= Page.ResolveUrl("~/css/style.css") %>"><link rel="stylesheet" type="text/css" href="<%= Page.ResolveUrl("~/css/custum.css") %>"><link rel="stylesheet" type="text/css" href="<%= Page.ResolveUrl("~/css/datepicker.css") %>">');
            win.document.write('<script src="<%= Page.ResolveUrl("~/js/jquery-2.2.3.min.js")%>"><\/script>');
            win.document.write('<script src="<%= Page.ResolveUrl("~/js/bootstrap.min.js")%>"><\/script>');
            win.document.write('<script src="<%= Page.ResolveUrl("~/js/bootstrap-timepicker.js")%>"><\/script>');
            win.document.write('<script src="<%= Page.ResolveUrl("~/js/comman.js")%>"><\/script></head><body>');
            win.document.write($("#windowcontent").html());
            win.document.write('</body></html>');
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
                $("#EDI").find(".gw-submenu").hide();

            }, 1000);

            //new resonsive table

            var $span = $("#dgVendor");
            if ($('#dgVendor tr').length > 0) {


                if ($span.has("tbody")) $span.find("tbody").children().unwrap();
                $span.find("tr:first").wrap("<thead />");
                $span.find("tr").not(":first").wrapAll("<tbody />");

                //$span.find("tr.item,.alter ").wrapAll("<tbody />");

                var s = $span.find('thead').html();
                $span.find('thead').html(s.split('td').join('th'));
                var i = 0;
                $span.find('thead th').each(function() {

                    if (i == 0 || i == 1 || i == 12) {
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

        //TODO: To check/uncheck all checkboxes based on header checkbox check/uncheck
        $(document).on("click", ".chk-select-all", function() {
            var toCheck = false;
            var ischecked = $(this).is(':checked');
            if (ischecked) {
                toCheck = true;
                $("#hdnIsCheckedAll").val('1');
            }
            else
                $("#hdnIsCheckedAll").val('0');

            $('.fixed-header #dgVendor tr:visible').each(function() {
                $(this).find('input[type="checkbox"]').prop("checked", toCheck);
            })
        });

        $('#txtSearch').keypress(function(e) {

            if ($(this).val() !== "") {
                if (e.keyCode == 13) {  // detect the enter key
                    e.preventDefault();

                    $('#btnSearch')[0].click(); // fire a btnSearch click
                }
            }
        });

        $("#txtSearch").on("keyup", function() {
            var value = $(this).val().toLowerCase();

            $(".fixed-header #dgVendor tr").filter(function() {
                $(this).toggle($(this).text().toLowerCase().indexOf(value) > -1)
            });

            if ($(".fixed-header #dgVendor thead tr").is(":hidden")) {
                $('.fixed-header').css("margin-top", "45px");
            }
            else {
                $('.fixed-header').css("margin-top", "0px");
            }

            //TODO: This is added since while searching from search textbox,
            // column width was condensing(width decreasing)
            //So externally defined width for all columns
            $(".fixed-header #dgVendor tr td").each(function() {
                $(this).css("width", "7%");
            })

            BindGridHead('dgVendor', 'staticheader', 'search');
        });
    </script>

    </form>
</body>
</html>
