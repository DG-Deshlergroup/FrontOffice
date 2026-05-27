<%@ Page Language="C#" AutoEventWireup="true" CodeFile="FormReport.aspx.cs" Inherits="FrontOffice.FormReport" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml" style="background-color:White;">
<head runat="server">
    <meta http-equiv="X-UA-Compatible" content="IE=edge" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <!-- The above 3 meta tags *must* come first in the head; any other head content must come *after* these tags -->
    <meta name="description" content="" />
    <meta name="author" content="" />
    <link rel="icon" href="favicon.ico" />
    <title>AMI AutoAgent ERP</title>
    <link rel="stylesheet" href="<%= Page.ResolveUrl("css/style.css") %>" type="text/css" />
    <link rel="stylesheet" href="<%= Page.ResolveUrl("css/custum.css") %>" type="text/css" />
    <link rel="stylesheet" href="<%= Page.ResolveUrl("style/form.css") %>" type="text/css" />
    <link rel="stylesheet" href="<%= Page.ResolveUrl("css/datepicker.css") %>" type="text/css" />
    
    <script language="javascript" type="text/javascript">

        //TODO: Swap the position of the items present in the Selected column list
        function MoveColUpDown(listID, direction) {
            var listbox = document.getElementById(listID);
            var selIndex = listbox.selectedIndex;
            var selHdn = document.getElementById("SelColHdn");

            if (-1 == selIndex) {
                alert("Please select an item to move from ListBox");
                return false;
            }

            var increment = -1;
            if (direction == 'up')
                increment = -1;
            else
                increment = 1;

            if ((selIndex + increment) < 0 ||
		(selIndex + increment) > (listbox.options.length - 1)) {
                return false;
            }

            var selValue = listbox.options[selIndex].value;
            var selText = listbox.options[selIndex].text;

            //TODO: Do swapping among selected item position and original item position
            listbox.options[selIndex].value = listbox.options[selIndex + increment].value
            listbox.options[selIndex].text = listbox.options[selIndex + increment].text

            listbox.options[selIndex + increment].value = selValue;
            listbox.options[selIndex + increment].text = selText;

            listbox.selectedIndex = selIndex + increment;

            //TODO: Store the list item in the hiddenfield
            SaveSelection(listbox, selHdn);
            return false;
        }

        function MoveCol(btn) {
            var avail = document.getElementById("AvailCol");
            var availHdn = document.getElementById("AvailColHdn");
            var sel = document.getElementById("SelCol");
            var selHdn = document.getElementById("SelColHdn");

            if (btn.id == "selAll") {
                //ClearList(sel);
                for (var i = 0; i < avail.options.length; i++)
                    i = AddOption(avail, sel, i);
            }
            if (btn.id == "selOne") {
                if (avail.selectedIndex >= 0) {
                    for (var i = 0; i < avail.options.length; i++) {
                        if (avail.options[i].selected)
                            i = AddOption(avail, sel, i);
                    }
                }
            }
            if (btn.id == "availOne") {
                if (sel.selectedIndex >= 0) {
                    for (var i = 0; i < sel.options.length; i++) {
                        if (sel.options[i].selected)
                            i = AddOptionIndex(sel, avail, i);
                    }
                }
            }
            if (btn.id == "availAll") {
                for (var i = 0; i < sel.options.length; i++)
                    i = AddOptionIndex(sel, avail, i);
            }

            SaveSelection(avail, availHdn);
            SaveSelection(sel, selHdn);
        }
        function AddOption(fromSel, toSel, i) {
            toSel.options.add(new Option(fromSel.options[i].text, fromSel.options[i].value));
            fromSel.options.remove(i);
            return (i - 1);
        }
        function AddOptionIndex(fromSel, toSel, i) {
            var index = GetIndex(fromSel.options[i], toSel)
            toSel.options.add(new Option(fromSel.options[i].text, fromSel.options[i].value), index);
            fromSel.options.remove(i);
            return (i - 1);
        }
        /*function ClearList(list)
        {
        while(list.options.length > 0)
        list.options.remove(0);
        }*/
        function GetIndex(opt, toSel) {
            for (var i = 0; i < toSel.options.length; i++) {
                if (parseInt(opt.value) < parseInt(toSel.options[i].value))
                    return i;
            }
            return toSel.options.length;
        }
        function SaveSelection(list, hdn) {
            hdn.value = "";
            for (var i = 0; i < list.options.length; i++) {
                hdn.value += list.options[i].value;
                if (list.options.length != (i + 1))
                    hdn.value += ",";
            }
        }
    </script>

</head>
<body id="bdyContents">
    <form id="form1" runat="server" class="form-horizontal">
    <%--<nav class="navbar navbar-inverse navbar-fixed-top" role="navigation">
         <div class="navbar-header">
            <a href="home" class="logo"><img src="images/logo.png" alt=""></a>
            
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
        <div class="content_box content_box_new" style="margin-left:-5px;margin-top:20px;height:100%;">
            <div class="col-md-12" id="PanelHdr" runat="server">
                <div class="report_checkbox">
                    <asp:CheckBox ID="CheckBoxOmit" runat="server" AutoPostBack="True" Text="Omit Duplicate Rows"
                        OnCheckedChanged="CheckBoxOmit_CheckedChanged"></asp:CheckBox>
                </div>
                <div style="float: right;">
                    <asp:LinkButton ID="LinkButtonBack" runat="server" CssClass="btn btn-print" OnClick="LinkButtonBack_Click">Back</asp:LinkButton>&nbsp;&nbsp;&nbsp;
                    <asp:LinkButton ID="LinkButtonCust" runat="server" CssClass="btn btn-print" OnClick="LinkButtonCust_Click">Customize</asp:LinkButton>&nbsp;&nbsp;&nbsp;
                    <asp:LinkButton ID="LinkButtonPrintView" runat="server" CssClass="btn btn-print"
                        OnClick="LinkButtonPrintView_Click">Print View</asp:LinkButton>
                </div>
                <div class="clearfix">
                </div>
            </div>
            <asp:Panel ID="PanelPrint" class="col-md-12" runat="server" Visible="false">
                <div style="float: right">
                    <a class="btn btn-print" id="lnkBack" onmouseover="javascript:this.style.textDecorationUnderline=true"
                        style="cursor: hand;" onclick="javascript:history.back()" onmouseout="javascript:this.style.textDecorationUnderline=false">
                        Back</a> <a class="btn btn-print " id="lnkPrint" onmouseover="javascript:this.style.textDecorationUnderline=true"
                            style="cursor: hand;display:inline-block;" onclick="windowPrint('bdyContents')" onmouseout="javascript:this.style.textDecorationUnderline=false">
                            Print</a>
                </div>
            </asp:Panel>
            <div class="clearfix">
            </div>
            <asp:Panel CssClass="col-md-6" ID="PanelCust" runat="server" Visible="False">
                <div class="col-sm-5">
                    <label class="control-label">
                        Available Columns</label>
                </div>
                <div class="col-sm-2">
                </div>
                <div class="col-sm-5">
                    <label class="control-label">
                        Selected Columns</label>
                </div>
                <div class="clearfix">
                </div>
                <div class="col-sm-5">
                    <asp:ListBox ID="AvailCol" runat="server" CssClass="form-control" SelectionMode="Multiple"
                        Rows="10"></asp:ListBox>
                    <input id="AvailColHdn" type="hidden" runat="server">
                </div>
                <div class="col-sm-2">
                    <div class="col-sm-12">
                        <input class="btn btn-print" style="margin-top: 5px;" id="btnUp" onclick="return MoveColUpDown('SelCol','up')"
                            type="button" value="&#x2c4;"></div>
                    <div class="col-sm-12">
                        <input class="btn btn-print" style="margin-top: 5px;" id="btnDown" onclick="return MoveColUpDown('SelCol','down')"
                            type="button" value="&#x2c5;"></div>
                    <div class="col-sm-12">
                        <input class="btn btn-print" style="margin-top: 5px;" id="selAll" onclick="MoveCol(this)"
                            type="button" value=">>"></div>
                    <div class="col-sm-12">
                        <input class="btn btn-print" id="selOne" style="margin-top: 5px;" onclick="MoveCol(this)"
                            type="button" value=" > ">
                    </div>
                    <div class="col-sm-12">
                        <input class="btn btn-print" id="availOne" style="margin-top: 5px;" onclick="MoveCol(this)"
                            type="button" value=" < "></div>
                    <div class="col-sm-12">
                        <input class="btn btn-print" id="availAll" style="margin-top: 5px;" onclick="MoveCol(this)"
                            type="button" value="<<"></div>
                </div>
                <div class="col-sm-5">
                    <asp:ListBox ID="SelCol" runat="server" CssClass="form-control" SelectionMode="Multiple"
                        Rows="10"></asp:ListBox>
                    <input id="SelColHdn" type="hidden" runat="server">
                </div>
                <div class="clearfix">
                </div>
                <div class="col-sm-12" align="center">
                    <asp:Button ID="ButtonSave" runat="server" Style="margin-top: 5px;" Text="Save" CssClass="btn btn-print"
                        OnClick="ButtonSave_Click"></asp:Button>
                    <asp:Button ID="ButtonCancel" runat="server" Style="margin-top: 5px;" Text="Cancel"
                        CssClass="btn btn-print" OnClick="ButtonCancel_Click"></asp:Button>
                </div>
                <div class="clearfix">
                </div>
            </asp:Panel>
            <div class="clearfix">
            </div>
            <hr />
            <div class="clearfix">
            </div>
            <div class="col-sm-12 table-content">
                <asp:Table ID="TableSel" runat="server" CellPadding="2" CellSpacing="2">
                </asp:Table>
            </div>
            <div class="clearfix">
            </div>
            <div class="col-sm-12">
                <asp:DataGrid ID="ResultGrid" runat="server" CssClass="footable table" CellPadding="3"
                    DataSource="<%# ResultView %>" BorderColor="Desktop" AllowSorting="True">
                    <SelectedItemStyle CssClass="select"></SelectedItemStyle>
                    <AlternatingItemStyle CssClass="alter"></AlternatingItemStyle>
                    <ItemStyle CssClass="item"></ItemStyle>
                    <HeaderStyle CssClass="head"></HeaderStyle>
                    <FooterStyle CssClass="foot"></FooterStyle>
                </asp:DataGrid>
            </div>
<%--            <footer>© 2016 . All rights reserved. </footer>--%>
            <!-- /#page-content-wrapper -->
        </div>
        <!-- /#wrapper -->
        <!-- Bootstrap core JavaScript
         ================================================== -->
        <!-- Placed at the end of the document so the pages load faster -->
        <!-- Just for debugging purposes. Don't actually copy these 2 lines! -->
        <!--[if lt IE 9]><script src="js/ie8-responsive-file-warning.js"></script><![endif]-->

        <script type="text/javascript" src="<%= Page.ResolveUrl("js/ie-emulation-modes-warning.js")%>"></script>

        <!-- HTML5 shim and Respond.js for IE8 support of HTML5 elements and media queries -->
        <!--[if lt IE 9]>
      <script src="https://oss.maxcdn.com/html5shiv/3.7.2/html5shiv.min.js"></script>
      <script src="https://oss.maxcdn.com/respond/1.4.2/respond.min.js"></script>
      <![endif]-->

        <script type="text/javascript" src="<%= Page.ResolveUrl("js/jquery-2.2.3.min.js")%>"></script>

        <script type="text/javascript">            window.jQuery || document.write('<script src="<%= Page.ResolveUrl("js/jquery.min.js")%>"><\/script>')</script>

        <script type="text/javascript" src="<%= Page.ResolveUrl("js/bootstrap.min.js")%>"></script>

        <script type="text/javascript" src="<%= Page.ResolveUrl("js/menu.js")%>"></script>

        <!-- bootstrap datepicker -->

        <script type="text/javascript" src="<%= Page.ResolveUrl("js/bootstrap-datepicker.js")%>"></script>

        <script type="text/javascript" src="<%= Page.ResolveUrl("js/bootstrap-timepicker.js")%>"></script>

        <%--<script src="js/datatable/responsive.bootstrap.min.js"></script>

        <script src="js/datatable/jquery.dataTables.min.js"></script>

        <script src="js/datatable/dataTables.bootstrap.min.js"></script>

        <script src="js/datatable/dataTables.responsive.min.js"></script>--%>
        <!-- IE10 viewport hack for Surface/desktop Windows 8 bug -->
        <link rel="stylesheet" href="<%= Page.ResolveUrl("css/Footable/footable.min.css") %>"
            type="text/css" />

        <script type="text/javascript" src="<%= Page.ResolveUrl("js/Footable/footable.min.js")%>"></script>

        <script type="text/javascript" src="<%= Page.ResolveUrl("js/comman.js")%>"></script>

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

//                var $span = $("#ResultGrid");
//                if ($('#ResultGrid tr').length > 0) {


//                    if ($span.has("tbody")) $span.find("tbody").children().unwrap();
//                    $span.find("tr:first").wrap("<thead />");
//                    $span.find("tr").not(":first").wrapAll("<tbody />");

//                    //$span.find("tr.item,.alter ").wrapAll("<tbody />");

//                    var s = $span.find('thead').html();
//                    $span.find('thead').html(s.split('td').join('th'));
//                    var i = 0;
//                    $span.find('thead th').each(function() {

//                        if (i == 0 || i == 1 || i == 12) {
//                            if (i == 0)
//                            { $(this).attr("data-class", "expand"); }
//                        }
//                        else { $(this).attr("data-hide", "phone"); }

//                        $(this).attr("scope", "col");
//                        i++;
//                    });

//                    $span.footable();
//                    $span.find('tr:last td').removeClass("expand");
//                }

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
