<%@ Page Language="C#" AutoEventWireup="true" CodeFile="lookup.aspx.cs" Inherits="FrontOffice.UserControl.UserControl_lookup" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml" style="background-color:White;">
<head runat="server">
    <meta http-equiv="X-UA-Compatible" content="IE=edge">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <%-- <meta content="http://schemas.microsoft.com/intellisense/ie5" name="vs_targetSchema">--%>
    <!-- The above 3 meta tags *must* come first in the head; any other head content must come *after* these tags -->
    <meta name="description" content="">
    <meta name="author" content="">
    <link rel="icon" href="../favicon.ico">
    <title>AMI AutoAgent ERP</title>
    <link rel="stylesheet" href="<%= Page.ResolveUrl("~/css/style.css") %>" type="text/css" />
    <link rel="stylesheet" href="<%= Page.ResolveUrl("~/css/custum.css") %>" type="text/css" />
    <link rel="stylesheet" href="<%= Page.ResolveUrl("~/css/datepicker.css") %>" type="text/css" />
    <link rel="stylesheet" href="<%= Page.ResolveUrl("~/style/form.css") %>" type="text/css" />

    <script type="text/javascript" src="<%= Page.ResolveUrl("~/JScript/LookUp.js")%>"></script>

</head>
<body onresize="ResizeLookUp()" style="width: 100%;" onload="ResizeLookUp()">
    <form id="form" runat="server">
   <div class="main_content" style="background-color:White;">
    <div class="content_box content_box_new" style="margin-left:-5px;margin-top:20px;height:100%;">
            <div class="col-md-12">
                <div class="content_tab">
                    <div class="form-horizontal">
                        <div class="col-lg-4 col-md-8">
                            <div class="form-group">
                                <asp:Label ID="lblFindBy" runat="server" CssClass="col-sm-4 col-xs-12 control-label"></asp:Label>
                                <div class="col-sm-5 col-xs-7">
                                    <asp:TextBox ID="txtGoTo" runat="server" CssClass="form-control"></asp:TextBox>
                                </div>
                                <div class="col-sm-3 col-xs-5">
                                    <asp:Button ID="btnFind" runat="server" Text="Find" CssClass="btn btn-find" OnClick="btnFind_Click"
                                        CausesValidation="False"></asp:Button>
                                </div>
                            </div>
                        </div>
                        <div class="clearfix">
                        </div>
                    </div>
                    <div class="clearfix">
                    </div>
                </div>
                <div id="staticheader">
                </div>
                <!--Inbound Field-->
                <div class="table-responsive fixed-header" runat="server">
                    <asp:DataGrid ID="dgLookUp" runat="server" Width="100%" CssClass="table" DataSource="<%# dataView %>"
                        AllowSorting="True">
                        <FooterStyle CssClass="foot"></FooterStyle>
                        <SelectedItemStyle CssClass="selected" BackColor="#fbf8e9"></SelectedItemStyle>
                        <AlternatingItemStyle CssClass="alter"></AlternatingItemStyle>
                        <ItemStyle CssClass="item"></ItemStyle>
                        <HeaderStyle CssClass="head"></HeaderStyle>
                    </asp:DataGrid>
                </div>
                <!--Inbound Field-->
                <div class="clearfix">
                </div>
                <div style="text-align:center;">
                <asp:Label ID="lblMessage" runat="server" style="font-size:14px;font-weight:bold;color:Black;">No data available!!!</asp:Label>
                </div>
            </div>
            <!-- /#page-content-wrapper -->
            <div class="clearfix">
            </div>
        </div>
        <!-- /#wrapper -->
    </div>
    <!-- Bootstrap core JavaScript
         ================================================== -->
    <!-- Placed at the end of the document so the pages load faster -->
    <!-- Just for debugging purposes. Don't actually copy these 2 lines! -->
    <!--[if lt IE 9]><script src="../js/ie8-responsive-file-warning.js"></script><![endif]-->
    <!-- HTML5 shim and Respond.js for IE8 support of HTML5 elements and media queries -->
    <!--[if lt IE 9]>
      <script src="../https://oss.maxcdn.com/html5shiv/3.7.2/html5shiv.min.js"></script>
      <script src="../https://oss.maxcdn.com/respond/1.4.2/respond.min.js"></script>
      <![endif]-->

    <script type="text/javascript">        window.jQuery || document.write('<script src="<%= Page.ResolveUrl("~/js/jquery.min.js")%>"><\/script>')</script>

    <script type="text/javascript" src="<%= Page.ResolveUrl("~/js/bootstrap.min.js")%>"></script>

    <script type="text/javascript" src="<%= Page.ResolveUrl("~/js/menu.js")%>"></script>

    <!-- bootstrap datepicker -->

    <script type="text/javascript" src="<%= Page.ResolveUrl("~/js/bootstrap-datepicker.js")%>"></script>

    <script type="text/javascript" src="<%= Page.ResolveUrl("~/js/bootstrap-timepicker.js")%>"></script>

    <!-- IE10 viewport hack for Surface/desktop Windows 8 bug -->
    <%--<script type="text/javascript" src="<%= Page.ResolveUrl("~/js/comman.js")%>"></script>--%>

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


        $(window).load(function() {
            BindGridHead('dgLookUp', 'staticheader', 'nonsearch');
        });

        $(window).resize(function() {
            BindGridHead('dgLookUp', 'staticheader', 'nonsearch');
        });

        function BindGridHead(gridId, headId, searchNonSearch) {
            var rows = $('#' + gridId + ' tr').length;
            if (rows > 1) {
                /*Code to copy the gridview header with style*/
                var gridHeader = $('#' + gridId).clone(true);
                /*Code to remove first row which is header row*/
                $(gridHeader).find("tr:gt(0)").remove();
                if (searchNonSearch == "nonsearch") {
                    $('#' + gridId + ' tr th, #' + gridId + ' tr td').each(function(i) {
                        // Here Set width of each th/td from Datagrid/GridView to new table th/td
                        $("th:nth-child(" + (i + 1) + "), td:nth-child(" + (i + 1) + ")", gridHeader).css('width', ($(this).outerWidth()).toString() + "px");
                    });
                }
                else {
                    $('.fixed-header #' + gridId + ' tr:visible td').each(function(i) {
                        // Here Set width of each th/td from Datagrid/GridView to new table th/td
                        $("th:nth-child(" + (i + 1) + ")", gridHeader).css('width', ($(this).outerWidth()).toString() + "px");
                    });
                }

                $("#" + headId).html(gridHeader);
                $('#' + headId).css('position', 'absolute');
                $('#' + headId).css('z-index', '9');
                $('.fixed-header').css("max-height", "420px");
            }
        };
         
    </script>

    </form>
</body>
</html>
