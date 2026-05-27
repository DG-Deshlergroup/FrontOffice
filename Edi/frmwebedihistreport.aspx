<%@ Page Language="C#" AutoEventWireup="true" CodeFile="frmwebedihistreport.aspx.cs"
    Inherits="FrontOffice.Edi.frmwebedihistreport" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml" style="background-color: White;">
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
</head>
<body>
    <form id="form1" runat="server" class="form-horizontal">
    <%-- <nav class="navbar navbar-inverse navbar-fixed-top" role="navigation">
         <div class="navbar-header">
            <a href="home" class="logo"><img src="<%= Page.ResolveUrl("~/images/logo.png") %>" alt=""></a>
            
         </div>
      </nav>--%>
    <!-- Page Content -->
    <div id="page-content-wrapper">
        <div class="page_heading page_heading_new" style="margin-left: 0px; width: 99%; padding: 0px;">
            <h1>
                <asp:Label ID="lblRptHdr" runat="server" EnableViewState="False">EDI 
                                    HISTORY </asp:Label>
            </h1>
        </div>
    </div>
    <div class="main_content" style="background-color: White;">
        <div class="content_box atw-p0 content_box_report" style="margin-left: -5px; margin-top: 25px;
            height: 100%;">
            <div>                
                <div id="Table2" runat="server" class="col-md-12">
                    <div class="col-sm-12">
                        <asp:ImageButton ID="btnProcess" runat="server" EnableViewState="False" ImageUrl="../images/process.png"
                            OnClick="btnProcess_Click"></asp:ImageButton>
                        <asp:LinkButton ID="LinkButtonBack" runat="server" CssClass="btn btn-print pull-right"
                            CausesValidation="False" OnClick="LinkButtonBack_Click">Back</asp:LinkButton>
                        <asp:LinkButton ID="LinkButtonPrintView" runat="server" CssClass="btn btn-print pull-right mrgn_right10"
                            OnClick="LinkButtonPrintView_Click">Print View</asp:LinkButton>
                    </div>
                    <asp:Panel ID="PanelPrint" runat="server" EnableViewState="False" Height="1px" Visible="false">
                        <a class="btn btn-print" id="lnkBack" onmouseover="javascript:this.style.textDecorationUnderline=true"
                            style="cursor: hand;" onclick="javascript:history.back()" onmouseout="javascript:this.style.textDecorationUnderline=false">
                            Back</a> <a class="btn btn-print" id="lnkPrint" onmouseover="javascript:this.style.textDecorationUnderline=true"
                                style="cursor: hand;" onclick="javascript:print()" onmouseout="javascript:this.style.textDecorationUnderline=false">
                                Print</a>
                    </asp:Panel>
                    <div class="clearfix">
                    </div>
                </div>
                <div class="clearfix">
                </div>
                <hr>
                <div id="Table4" runat="server">
                    <div class="col-sm-12">
                        <div class="col-sm-4">
                            <div class="form-group">
                                <asp:Label ID="lblTpId" runat="server" EnableViewState="False" CssClass="col-lg-5 control-label">Trading Partner<span class="asterisk">*</span></asp:Label>
                                <div class="col-lg-7">
                                    <asp:DropDownList ID="TpId" runat="server" AutoPostBack="True" CssClass="dropdown"
                                        OnSelectedIndexChanged="TpId_SelectedIndexChanged">
                                    </asp:DropDownList>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Trading partner is required"
                                        ControlToValidate="TpId" InitialValue="-Select One-"></asp:RequiredFieldValidator>
                                </div>
                            </div>
                        </div>
                        <div class="col-sm-4">
                            <div class="form-group">
                                <asp:Label ID="lblFromDate" runat="server" CssClass="col-lg-5 control-label" EnableViewState="False">From Date(MMDDYY)<span class="asterisk">*</span></asp:Label>
                                <div class="col-lg-7">
                                    <asp:TextBox ID="txtFromDate" runat="server" AutoPostBack="True" CssClass="form-control date-picker"
                                        MaxLength="10" OnTextChanged="txtFromDate_TextChanged" onkeypress="return false;"
                                        autocomplete="off"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="txtFromDate"
                                        ErrorMessage="From date is required"></asp:RequiredFieldValidator>
                                </div>
                            </div>
                        </div>
                        <div class="col-sm-4">
                            <div class="form-group">
                                <asp:Label ID="lblToDate" runat="server" EnableViewState="False" CssClass="col-lg-5 control-label">To Date(MMDDYY)<span class="asterisk">*</span></asp:Label>
                                <div class="col-lg-7">
                                    <asp:TextBox ID="txtToDate" runat="server" AutoPostBack="True" CssClass="form-control date-picker"
                                        onkeypress="return false;" MaxLength="10" OnTextChanged="txtToDate_TextChanged"
                                        onclick="return false;" autocomplete="off"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="txtToDate"
                                        ErrorMessage="To date is required"></asp:RequiredFieldValidator>
                                    <asp:CompareValidator ID="cvdFromDate" runat="server" ControlToValidate="txtFromDate"
                                        ControlToCompare="txtToDate" ErrorMessage="Date is not valid" Operator="LessThanEqual"
                                        Type="Date"></asp:CompareValidator>
                                </div>
                            </div>
                        </div>
                        <div class="clearfix">
                        </div>
                    </div>
                    <div class="col-sm-4">
                        <div class="form-group">
                            <asp:Label ID="lblTpIdPrint" runat="server" CssClass="control-label" EnableViewState="False"
                                Visible="False"></asp:Label>
                        </div>
                    </div>
                    <div class="col-sm-4">
                        <div class="form-group">
                            <asp:Label ID="lblTransSetPrint" runat="server" CssClass="control-label" EnableViewState="False"
                                Visible="False"></asp:Label>
                        </div>
                    </div>
                    <div class="clearfix">
                    </div>
                </div>
                <hr>
                <div class="col-sm-12">
                    <div class="col-sm-4">
                        <div class="form-group">
                            <asp:DropDownList ID="TransSet" runat="server" CssClass="dropdown">
                            </asp:DropDownList>
                        </div>
                    </div>
                    <div class="col-sm-4">
                        <div class="form-group">
                            <asp:Button ID="btnDisplay" runat="server" CssClass="btn btn-print" EnableViewState="False"
                                OnClick="btnDisplay_Click" Text="Display" />
                        </div>
                    </div>
                </div>
                <div class="clearfix">
                    <hr />
                </div>
                <div class="col-sm-12">
                    <div class="btn-block">
                        <asp:ImageButton ID="btnTopPrev" runat="server" CssClass="btn btn-btn" OnClick="btnPrevious_Click"
                            title="Prev" CausesValidation="false" ImageUrl="../images/previous.png" data-toggle="tooltip"
                            data-placement="top" Visible="false"></asp:ImageButton>
                        <asp:ImageButton ID="btnTopNext" runat="server" CssClass="btn btn-btn" OnClick="btnNext_Click"
                            title="Next" CausesValidation="false" ImageUrl="../images/next.png" data-toggle="tooltip"
                            data-placement="top" Visible="false"></asp:ImageButton>
                    </div>
                    <div class="clearfix">
                    </div>
                    <asp:GridView ID="GridView1" runat="server" AutoGenerateSelectButton="True" CellPadding="0"
                        CssClass="footable table" Font-Size="X-Small" OnSelectedIndexChanged="GridView1_SelectedIndexChanged">
                        <AlternatingRowStyle CssClass="alter" />
                    </asp:GridView>
                    <div class="clearfix">
                    </div>
                    <div class="btn-block">
                        <asp:ImageButton ID="btnPrevious" runat="server" CssClass="btn btn-btn pad-lft-25"
                            OnClick="btnPrevious_Click" title="Prev" CausesValidation="false" ImageUrl="../images/previous.png"
                            data-toggle="tooltip" data-placement="top" Visible="false"></asp:ImageButton>
                        <asp:ImageButton ID="btnNext" runat="server" CssClass="btn btn-btn" OnClick="btnNext_Click"
                            title="Next" CausesValidation="false" ImageUrl="../images/next.png" data-toggle="tooltip"
                            data-placement="top" Visible="false"></asp:ImageButton>
                    </div>
                </div>
                <div class="clearfix">
                </div>
                <div class="col-sm-12">
                    <asp:Panel ID="Panel1" runat="server" Width="100%" BorderWidth="0px" BorderStyle="None"
                        EnableViewState="False">
                    </asp:Panel>
                </div>
            </div>
        </div>
        <%--      <footer>© 2016 . All rights reserved. </footer>--%>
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

        // datepicker
        $('#txtFromDate').datepicker({
            autoclose: true
        });

        $('#txtToDate').datepicker({
            autoclose: true
        });

        $('.timepicker-default').timepicker();

        $(document).ready(function() {

            //new resonsive table

            var $span = $("#GridView1");
            if ($('#GridView1 tr').length > 0) {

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
