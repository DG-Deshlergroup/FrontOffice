<%@ Page Language="C#" AutoEventWireup="true" CodeFile="frmedireport.aspx.cs" Inherits="Edi_frmedireport" %>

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
    <link rel="stylesheet" href="<%= Page.ResolveUrl("~/style/form.css") %>" type="text/css" />

    <!-- SAM 8/31/2025 Added below line to determine printer orientation. Called from aspx.cs page (InjectPrintCssForTrans(string trans)). -->
    <asp:PlaceHolder ID="HeadCssInjection" runat="server"></asp:PlaceHolder>

    <script type="text/javascript">
        function genReport(str) {
            if (detectIE()) {
                params = 'width=' + screen.width;
                params += ', height=' + screen.height;
                params += ', top=0, left=0'
                params += ', fullscreen=yes';

                v1 = window.open("../UserControl/generatereport.aspx?" + str, "", params);
                v1.focus();
                $("#hdfIsGenerateRptBtnHit").val("1");
            }
            else {
                params = 'width=' + screen.width;
                params += ', height=' + screen.height;
                params += ', top=0, left=0'
                params += ', fullscreen=yes';
                v1 = window.open("../UserControl/generatereport.aspx?" + str, "", params);
                v1.focus();
                $("#hdfIsGenerateRptBtnHit").val("1");
            }
        }

        // Use modal dialog for IE and window open for everything else
        function detectIE() {
            var ua = window.navigator.userAgent;
            var old_ie = ua.indexOf('MSIE ');
            var new_ie = ua.indexOf('Trident/');

            if ((old_ie > -1) || (new_ie > -1)) {
                return true;
            }
            else {
                return false;
            }
        }
    
    </script>

</head>
<body>
    <form id="form1" runat="server">
    <asp:HiddenField ID="hdfIsGenerateRptBtnHit" runat="server" Value="0" />
    <%--<nav class="navbar navbar-inverse navbar-fixed-top" role="navigation">
         <div class="navbar-header">
            <a href="home" class="logo"><img src="<%= Page.ResolveUrl("~/images/logo.png") %>" alt=""></a>
            
         </div>
      </nav>--%>
    <!-- Page Content -->
    <div id="page-content-wrapper">
        <div class="page_heading page_heading_new" style="margin-left: 0px; width: 99%; padding: 0px;">
            <h1>
                <asp:Label ID="lblRptHdr" runat="server" EnableViewState="False">EDI REPORT</asp:Label>
            </h1>
        </div>
    </div>
    <div class="main_content padd15" style="background-color: White;">
        <div class="content_box content_box_report atw-p0" style="margin-left: -5px; margin-top: 25px;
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
                        <asp:LinkButton ID="lnkbtnExportToExcel" runat="server" CssClass="btn btn-print pull-right mrgn_right10"
                            OnClick="lnkbtnExportToExcel_Click">Export To Excel</asp:LinkButton>
                        <asp:LinkButton ID="lnkBtnGenReport" runat="server" CssClass="btn btn-print pull-right mrgn_right10"
                            OnClick="lnkBtnGenReport_Click">Generate Report</asp:LinkButton>
                        <button id="btnToTop" title="Go to top" class="btn-top">
                            <i class="fa fa-chevron-up"></i>
                        </button>
                        <div class="clearfix">
                        </div>
                    </div>
                    
                    <asp:Panel ID="PanelPrint" runat="server" EnableViewState="False" Height="1px" Visible="false">
                        <div style="float: right">
                            <a class="btn btn-print" id="lnkBack" onmouseover="javascript:this.style.textDecorationUnderline=true"
                                style="cursor: hand;" onclick="historyBack();" onmouseout="javascript:this.style.textDecorationUnderline=false">
                                Back</a>&nbsp;&nbsp; <a class="btn btn-print" id="lnkPrint" onmouseover="javascript:this.style.textDecorationUnderline=true"
                                    style="cursor: hand;" onclick="javascript:print()" onmouseout="javascript:this.style.textDecorationUnderline=false">
                                    Print</a>
                        </div>
                    </asp:Panel>
                    
                    <div class="clearfix">
                    </div>
                </div>
                <div class="clearfix">
                </div>
                <hr />
                <div id="Table1" runat="server">
                    <div class="col-sm-12">
                        <div class="col-sm-4">
                            <div class="form-group">
                                <asp:Label ID="lblTpId" runat="server" EnableViewState="False" CssClass="col-lg-5 control-label">Trading Partner<span class="asterisk">*</span></asp:Label>
                                <div class="col-lg-7">
                                    <asp:DropDownList ID="TpId" runat="server" AutoPostBack="True" CssClass="dropdown"
                                        OnSelectedIndexChanged="TpId_SelectedIndexChanged">
                                    </asp:DropDownList>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Tp Id is required"
                                        ControlToValidate="TpId" InitialValue="-Select One-"></asp:RequiredFieldValidator>
                                    <asp:Label ID="lblTpIdPrint" runat="server" CssClass="control-label" EnableViewState="False"
                                        Visible="False"></asp:Label>
                                </div>
                            </div>
                        </div>
                        <div class="col-sm-4">
                            <div class="form-group">
                                <asp:Label ID="lblTransSet" runat="server" CssClass="col-lg-5 control-label" EnableViewState="False">Transaction Set<span class="asterisk">*</span></asp:Label>
                                <div class="col-lg-7">
                                    <asp:DropDownList ID="TransSet" runat="server" CssClass="dropdown">
                                    </asp:DropDownList>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Trans set Id is required"
                                        ControlToValidate="TransSet" InitialValue="-Select One-"></asp:RequiredFieldValidator>
                                    <asp:Label ID="lblTransSetPrint" runat="server" CssClass="control-label" EnableViewState="False"
                                        Visible="False"></asp:Label>
                                </div>
                            </div>
                        </div>
                        <div class="clearfix">
                        </div>
                    </div>
                    <div class="clearfix">
                    </div>
                    <div class="col-sm-12">
                    </div>
                </div>
                <div class="col-sm-12 padd0">
                    <asp:Panel ID="Panel1" runat="server" Width="100%" BorderWidth="0px" BorderStyle="None"
                        EnableViewState="False">
                    </asp:Panel>
                </div>
                <%-- <footer>© 2016 . All rights reserved. </footer>--%>
                <!-- /#page-content-wrapper -->
            </div>
        </div>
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

    <script type="text/javascript" src="<%= Page.ResolveUrl("~/js/comman.js")%>"></script>

    <script type="text/javascript">
        $(document).ready(function() {
            if ($('table').hasClass('table')) {
                $('table').removeClass('table');
                $('table').addClass('table-new-report');
            }
        })

        $(function() {
            $(".gw-nav > li > a.trigger").on("click", function(e) {
                var current = $(this).next();
                current.toggle();
                e.stopPropagation();
            });
        });

        function historyBack() {
            if ($("#hdfIsGenerateRptBtnHit").val() == "1") {
                $("#hdfIsGenerateRptBtnHit").val("0");
                window.history.go(-2);
            }
            else
                window.history.back();
        }
         
    </script>

    </form>
</body>
</html>
