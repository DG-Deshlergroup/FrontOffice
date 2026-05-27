<%@ Page Language="c#" Inherits="FrontOffice.Edi.frminmanualviewfile" CodeFile="frminmanualviewfile.aspx.cs" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml" style="background-color:White;">
<head id="Head1" runat="server">
    <meta http-equiv="X-UA-Compatible" content="IE=edge" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <!-- The above 3 meta tags *must* come first in the head; any other head content must come *after* these tags -->
    <meta name="description" content="" />
    <meta name="author" content="" />
    <link rel="icon" href="favicon.ico"/>
    <title>EDI - Inbound File View</title>
    <link rel="stylesheet" href="<%= Page.ResolveUrl("~/css/style.css") %>" type="text/css" />
    <link rel="stylesheet" href="<%= Page.ResolveUrl("~/css/custum.css") %>" type="text/css" />
    <link rel="stylesheet" href="<%= Page.ResolveUrl("~/css/datepicker.css") %>" type="text/css" />
</head>
<body id="bdyContents">
    <form id="form1" runat="server" class="form-horizontal">
   <%-- <nav class="navbar navbar-inverse navbar-fixed-top" role="navigation">
         <div class="navbar-header">
            <a href="home" class="logo"><img src="<%= Page.ResolveUrl("~/images/logo.png") %>" alt="" /></a>
         </div>
      </nav>--%>
    <!-- Page Content -->
    <div id="page-content-wrapper">
        <div class="page_heading page_heading_new" style="margin-left:0px;width:99%;padding:0px;">
            <h1>
                <asp:Label ID="LabelReportName" runat="server"></asp:Label>
            </h1>
        </div>
    </div>
   <div class="main_content" style="background-color:White;">
        <div class="content_box atw-p0 content_box_new" style="margin-left:-5px;margin-top:20px;height:100%;">
            <asp:Panel ID="PanelPrint" class="col-md-12" runat="server">
                <div style="float: right"><%--onclick="javascript:history.back()"--%>
                    <a class="btn btn-print" runat="server" id="lnkBack" onmouseover="javascript:this.style.textDecorationUnderline=true"
                        style="cursor: hand;" href="javascript:history.back()"  onmouseout="javascript:this.style.textDecorationUnderline=false">
                        Back</a> <a class="btn btn-print" id="lnkPrint" onmouseover="javascript:this.style.textDecorationUnderline=true"
                            style="cursor: hand;" onclick="windowPrint('bdyContents')" onmouseout="javascript:this.style.textDecorationUnderline=false">
                            Print</a>
                </div>
            </asp:Panel>
            <div class="clearfix">
            </div>
            <div class="col-sm-12">
                <label class="control-label">
                    File Id:</label>
                <asp:Label ID="FileId" runat="server" CssClass="labels" EnableViewState="False"></asp:Label>
            </div>
            <div class="clearfix">
            </div>
            <div class="col-sm-12">
                <label class="control-label">
                    File Name:</label>
                <asp:Label ID="FileName" runat="server" CssClass="labels" EnableViewState="False"></asp:Label>
            </div>
            <div class="clearfix">
            </div>
            <hr />
            <div class="clearfix">
            </div>
            <div class="col-sm-12">
                <asp:Table ID="tbl" runat="server" CellPadding="2" CellSpacing="2">
                </asp:Table>
                <asp:PlaceHolder ID="PlaceHolder1" runat="server"></asp:PlaceHolder>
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

        <script type="text/javascript">            window.jQuery || document.write('<script src="<%= Page.ResolveUrl("~/js/jquery.min.js")%>"><\/script>')</script>

        <script type="text/javascript" src="<%= Page.ResolveUrl("~/js/bootstrap.min.js")%>"></script>

        <script type="text/javascript" src="<%= Page.ResolveUrl("~/js/menu.js")%>"></script>

        <!-- bootstrap datepicker -->

        <script type="text/javascript" src="<%= Page.ResolveUrl("~/js/bootstrap-datepicker.js")%>"></script>

        <script type="text/javascript" src="<%= Page.ResolveUrl("~/js/bootstrap-timepicker.js")%>"></script>

        <%--<script src="js/datatable/responsive.bootstrap.min.js"></script>

        <script src="js/datatable/jquery.dataTables.min.js"></script>

        <script src="js/datatable/dataTables.bootstrap.min.js"></script>

        <script src="js/datatable/dataTables.responsive.min.js"></script>--%>
        <!-- IE10 viewport hack for Surface/desktop Windows 8 bug -->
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

            $(document).ready(function() {

                $('#lkpShipperNum').attr('onclick', "ShowLookUp('197px','88px',this)");
                $('#lkpShipperNum').attr('onmouseout', "HideLookUp(this)");


                $('#PopuplkpShipperNum').attr('onclick', "ShowLookUp('197px','88px',this)");
                $('#PopuplkpShipperNum').attr('onmouseout', "HideLookUp(this)");


                //new resonsive table

                var $span = $("#ResultGrid");
                if ($('#ResultGrid tr').length > 0) {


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
            // datepicker
            $('#datepicker').datepicker({
                autoclose: true
            });

            $('.timepicker-default').timepicker();

            //To print the page on click on Print button
            function windowPrint(id) {

                //Displaying header to middle of print page and hiding the Print and Back button
                $(".page_heading").css("text-align", "center");
                $("#lnkPrint").css("display", "none");
                $("#lnkBack").css("display", "none");

                var data = document.getElementById(id).innerHTML;
                var popupWindow = window.open('', 'printpage',
          'left=100,top=100,width=800,height=700');
                popupWindow.document.write('<html>\n<head>\n');
                popupWindow.document.write("<link href='style/form.css' rel='stylesheet' type='text/css' />\n");
                popupWindow.document.write('<script>\n');
                popupWindow.document.write('function print_page(){\n');
                popupWindow.document.write('\nwindow.print();\n');
                popupWindow.document.write('\nwindow.close();\n');
                popupWindow.document.write('}\n');
                popupWindow.document.write('<\/script>\n');
                popupWindow.document.write('</head>\n');
                popupWindow.document.write('<body onload="print_page()">\n');
                popupWindow.document.write(data);
                popupWindow.document.write('</body>\n');
                popupWindow.document.write('</html>\n');
                popupWindow.document.close();

                //Displaying header to its original position(Left)and displaying the Print and Back button
                $(".page_heading").css("text-align", "left");
                $("#lnkPrint").css("display", "inline-block");
                $("#lnkBack").css("display", "inline-block");
            }
         
        </script>
    </form>
</body>
</html>
