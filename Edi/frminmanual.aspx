<%@ Page Language="C#" AutoEventWireup="true" MaintainScrollPositionOnPostback="true"
    CodeFile="frminmanual.aspx.cs" Inherits="FrontOffice.Edi.frminmanual" %>
<%@ Register Src="~/Edi/CommonModal.ascx" TagName="modal" TagPrefix="uc" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml" style="background-color: White;">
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
    <link rel="stylesheet" href="<%= Page.ResolveUrl("~/css/datepicker.css") %>" type="text/css" />
    <link rel="stylesheet" href="<%= Page.ResolveUrl("~/css/datatable/dataTables.bootstrap.min.css") %>"
        type="text/css" />
    <link rel="stylesheet" href="<%= Page.ResolveUrl("~/css/datatable/responsive.bootstrap.min.css") %>"
        type="text/css" />
    <link rel="stylesheet" href="<%= Page.ResolveUrl("~/style/form.css") %>" type="text/css" />
    <link rel="stylesheet" href="<%= Page.ResolveUrl("~/css/bootstrap-tagsinput.css") %>"
        type="text/css" />

    <script type="text/javascript" src="<%= Page.ResolveUrl("~/js/toastr.js")%>"></script>

    <link rel="stylesheet" href="<%= Page.ResolveUrl("~/css/toastr.css") %>" type="text/css" />
    <style type="text/css">
        .table thead
        {
            display: none;
        }
        .fixed-header
        {
            min-height: 450px;
            max-height: 500px;
        }
    </style>
    

</head>
<body style="background-color: White;">
    <form id="Form1" method="post" runat="server">
    <uc:modal ID="ucModal" runat="server" />
    <asp:HiddenField ID="hdfIsDelete" runat="server" Value="0" />
    <asp:HiddenField ID="hdfIspostBack" runat="server" Value="No" />
    <asp:HiddenField ID="hdnIsCheckedAll" runat="server" Value="0" />
    <asp:HiddenField ID="hdnTransSetList" runat="server" Value="0" />
    <asp:HiddenField ID="hdnTradingPartner" runat="server" Value="0" />
    <asp:HiddenField ID="hdnIsProcessClicked" runat="server" Value="0" />
    <asp:HiddenField ID="hdnGetFileId" runat="server" Value="0" />
    <asp:HiddenField ID="hdnIsRefresh" runat="server" Value="0" />    
    <div id="wrapper">       
        <div id="page-content-wrapper">
            <div class="page_heading page_heading_new" style="margin-left: 0px; width: 99%; padding: 0px;">
                <h1 id="headerTitle" runat="server">
                </h1>
            </div>
        </div>
        <div class="main_content" style="background-color: White;">
            <div class="content_box atw-p0 content_box_new" style="margin-left: -5px; margin-top: 20px;
                height: 100%;">
                <div>
                    <!-- Nav tabs -->
                    <ul class="nav nav-tabs erp_tabs" role="tablist">
                        <li class="active"><a href="frminmanual.aspx">Inbound</a></li>
                        <li><a href="frmoutmanual.aspx">Outbound</a></li>
                        <li><a href="frmoutbound810.aspx">Outbound 810</a></li>
                        <li><a href="frmSearchEDI.aspx">search</a></li>
                    </ul>
                    <div class="clearfix">
                    </div>
                    <div class="tab-content erp_tab_content" id="pnltblBtn" runat="server" visible="false">
                        <div id="inbound">
                            <div class="col-sm-8">
                                <asp:Button ID="btnProcesss" runat="server" CssClass="btn-process" OnClick="btnProcess_Click"
                                    UseSubmitBehavior="false"  OnClientClick="ShowLoader();"/>
                                <asp:ImageButton ID="btnClear" runat="server" CausesValidation="False" ImageUrl="../images/clear.png"
                                    OnClick="btnClear_Click"></asp:ImageButton>
                                <asp:ImageButton ID="btnDelete" runat="server" ImageUrl="../images/delete.png" OnClick="btnDelete_Click">
                                </asp:ImageButton>
                                <button id="btnToTop" title="Go to top" class="btn-top" type="button">
                                    <i class="fa fa-chevron-up"></i>
                                </button>
                            </div>
                            <div class="col-sm-4 search-part">
                                <div class="col-sm-9">
                                    <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" placeholder="enter trading partner"
                                        autocomplete="off"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvSearch" runat="server" ControlToValidate="txtSearch"
                                        Display="Dynamic" ValidationGroup="searchvalidate" ErrorMessage="Trading partner is required"></asp:RequiredFieldValidator>
                                </div>
                                <asp:Button ID="btnSearch" runat="server" CssClass="btn btn-print pull-right" Text="Search"
                                    ValidationGroup="searchvalidate" OnClick="btnSearch_click"></asp:Button>
                            </div>
                            <div class="clearfix">
                            </div>
                            <hr class="hrmrg" />
                            <div class="col-sm-3 radio_align">
                                <asp:RadioButtonList ID="rblSelection" runat="server" CssClass="labels radio_btn_erp"
                                    RepeatDirection="Horizontal" AutoPostBack="True" OnSelectedIndexChanged="rblSelection_SelectedIndexChanged">
                                    <asp:ListItem Value="No">Received Files</asp:ListItem>
                                    <asp:ListItem Value="Yes">History Files</asp:ListItem>
                                </asp:RadioButtonList>
                                <asp:RequiredFieldValidator ID="Requiredfieldvalidator1" runat="server" ControlToValidate="rblSelection"
                                    ErrorMessage="Select your file" Display="Dynamic"></asp:RequiredFieldValidator>
                            </div>
                            <div class="col-sm-4">
                                <div class="row">
                                    <div class="col-sm-5">
                                        <asp:TextBox ID="txtSearchByDate" runat="server" Visible="false" CssClass="form-control"
                                            placeholder="search date" autocomplete="off"></asp:TextBox>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Button ID="btnSeachByDate" runat="server" Visible="false" CssClass="btn btn-primary"
                                            Text="Search" OnClick="btnSearchByDate_click"></asp:Button>
                                    </div>
                                    <div class="col-sm-4">
                                        <asp:ImageButton ID="ImageButton1" Visible="false" runat="server" CausesValidation="False"
                                            ImageUrl="../images/clear.png" OnClick="ImageButton1_Click" />
                                    </div>
                                </div>
                            </div>
                            <div class="col-sm-5">
                                <asp:Button ID="btnReceive" runat="server" CssClass="btn btn-print pull-left receive_btn"
                                    CausesValidation="False" Text="Receive" OnClick="btnReceive_Click"></asp:Button>
                                <asp:Label ID="LabelCount" runat="server" CssClass="count_label"></asp:Label>
                                <asp:Button ID="btnImport" runat="server" CssClass="btn btn-print pull-right receive_btn"
                                    CausesValidation="False" Text="Import" OnClick="btnImport_Click"></asp:Button>
                                <div class="clearfix">
                                </div>
                            </div>
                            <div class="clearfix">
                            </div>
                            <hr class="hrmrg" />
                            <div class="col-sm-12" id="PanelGrid" runat="server">
                                <div class="btn-new-block">
                                    <div class="row" style="display: none;">
                                        <div class="col-sm-6">
                                            <asp:ImageButton ID="btnTopPrev" runat="server" CssClass="btn btn-btn padd15" OnClick="btnPrevious_Click"
                                                title="Prev" CausesValidation="false" ImageUrl="../images/previous.png" data-toggle="tooltip"
                                                data-placement="top" Visible="false"></asp:ImageButton>
                                            <asp:ImageButton ID="btnTopNext" runat="server" CssClass="btn btn-btn padd15" OnClick="btnNext_Click"
                                                title="Next" CausesValidation="false" ImageUrl="../images/next.png" data-toggle="tooltip"
                                                data-placement="top" Visible="false"></asp:ImageButton>
                                        </div>
                                        <div class="col-sm-5">
                                            <asp:Label ID="lblTopRowCount" Style="float: right; padding-top: 25px;" runat="server"></asp:Label>
                                        </div>
                                    </div>
                                    <div class="row">
                                    <div class="col-sm-8">                                       
                                    </div>
                                    <div class="col-sm-2">
                                       <asp:Label ID="lblTotalRecords" style="float:right;padding-top:25px;" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-2">
                                       <asp:Label ID="lblPageCount" style="float:right;padding-top:25px;" runat="server"></asp:Label>
                                    </div>
                                </div>
                                </div>
                                <%--<div id="staticheader">
                                </div>--%>
                                <div class="table-responsive fixed-header">
                                    <asp:DataGrid ID="dgFiles" runat="server" CssClass="table footable" Width="100%"
                                        AutoGenerateColumns="False" CellPadding="3" BorderColor="Desktop" AllowPaging="true"
                                        AllowSorting="True" OnSortCommand="dgFiles_SortCommand" PageSize="7" OnPageIndexChanged="dgFiles_PageIndexChanged">
                                        <PagerStyle Mode="NumericPages" HorizontalAlign="Right" Position="TopAndBottom" />
                                        <SelectedItemStyle CssClass="select"></SelectedItemStyle>
                                        <AlternatingItemStyle CssClass="alter"></AlternatingItemStyle>
                                        <ItemStyle CssClass="item"></ItemStyle>
                                        <HeaderStyle CssClass="head"></HeaderStyle>
                                        <FooterStyle CssClass="foot"></FooterStyle>
                                        <Columns>
                                            <asp:TemplateColumn HeaderText="Select">
                                                <HeaderStyle Width="10%"></HeaderStyle>
                                                <ItemTemplate>
                                                    <asp:CheckBox ID="chbSelect" CssClass="chkSelect" runat="server"></asp:CheckBox>
                                                </ItemTemplate>
                                            </asp:TemplateColumn>
                                            <asp:HyperLinkColumn DataNavigateUrlField="Tp_Id" DataNavigateUrlFormatString="frmtradingpartners.aspx?Tp={0}"
                                                DataTextField="Tp_Id" HeaderText="Trading Partner" SortExpression="Tp_Id">
                                                <HeaderStyle Width="25%"></HeaderStyle>
                                            </asp:HyperLinkColumn>
                                            <asp:TemplateColumn HeaderText="File Size">
                                                <HeaderStyle Width="20%" />
                                                <ItemTemplate>
                                                    <asp:HyperLink ID="FileSize" runat="server" CssClass="lnk-filesize" NavigateUrl='<%# DataBinder.Eval(Container, "DataItem.File_Id", "frminmanualviewfile.aspx?FileId={0}&Page=in") %>'
                                                        Text='<%# DataBinder.Eval(Container, "DataItem.File_Size") %>' data-value='<%# DataBinder.Eval(Container, "DataItem.File_Id") %>'></asp:HyperLink>&nbsp;&nbsp;<asp:LinkButton
                                                            ID="lnkbtnProcessReport" runat="server" OnCommand="lnkbtnProcessReport_Click"
                                                            OnClientClick="ShowLoader();" CommandArgument='<%# DataBinder.Eval(Container, "DataItem.File_Id") %>'
                                                            CommandName='<%# DataBinder.Eval(Container, "DataItem.Tp_Id") %>' ToolTip="Process & Generate Report"
                                                            data-toggle="tooltip"><i class="fa fa-file" aria-hidden="true"></i></asp:LinkButton>&nbsp;&nbsp;<asp:LinkButton
                                                                ID="FileDownload" Style="border-right: 1px solid; border-top: 1px solid; border-left: 1px solid;
                                                                border-bottom: 1px solid; font-family: 'Wingdings'; font-size: 8pt; width: 12px"
                                                                Text="â" ToolTip="Download" OnCommand="FileDownload_Click" CommandArgument='<%# DataBinder.Eval(Container, "DataItem.File_Id") %>'
                                                                runat="server" data-toggle="tooltip"></asp:LinkButton>
                                                </ItemTemplate>
                                            </asp:TemplateColumn>
                                            <asp:HyperLinkColumn DataTextField="Rec_Date" HeaderText="Received Date" SortExpression="Rec_Date">
                                            </asp:HyperLinkColumn>
                                            <asp:HyperLinkColumn DataNavigateUrlField="File_Id" DataNavigateUrlFormatString="frminmanualviewfile.aspx?FileId={0}&amp;FileType=log"
                                                DataTextField="Log_Errors" HeaderText="Errors" DataTextFormatString="{0}">
                                                <HeaderStyle Width="10%"></HeaderStyle>
                                            </asp:HyperLinkColumn>
                                        </Columns>
                                    </asp:DataGrid>
                                </div>
                                <div class="clearfix">
                                </div>
                                <div class="btn-new-block">
                                    <div class="row" style="display: none;">
                                        <div class="col-sm-6">
                                            <asp:ImageButton ID="btnBottomPrevious" runat="server" CssClass="btn btn-btn" OnClick="btnPrevious_Click"
                                                title="Prev" CausesValidation="false" ImageUrl="../images/previous.png" data-toggle="tooltip"
                                                data-placement="top" Visible="false"></asp:ImageButton>
                                            <asp:ImageButton ID="btnBottomNext" runat="server" CssClass="btn btn-btn" OnClick="btnNext_Click"
                                                title="Next" CausesValidation="false" ImageUrl="../images/next.png" data-toggle="tooltip"
                                                data-placement="top" Visible="false"></asp:ImageButton>
                                        </div>
                                        <div class="col-sm-5">
                                            <asp:Label ID="lblBottomRowCount" Style="float: right" runat="server"></asp:Label>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="clearfix">
                            </div>
                            <div style="text-align: center;">
                                <asp:Label ID="lblMessage" runat="server" Visible="false" Style="font-size: 14px;
                                    font-weight: bold; color: Black;">No record found!!!</asp:Label>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <%--<footer>© 2016 . All rights reserved. </footer>--%>
        <!-- /#page-content-wrapper -->
    </div>
    <!-- Modal to enter the password(for security purpose)-->
    <div class="modal fade" id="mysecurityCheckModal" aria-hidden="true" data-backdrop="static"
        data-keyboard="false">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-header">
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span></button>
                    <h4 class="modal-title">
                        EDI- Inbound Processing
                    </h4>
                </div>
                <div class="modal-body">
                    <div class="row">
                        <div class="col-sm-3" style="padding: 8px;">
                            Enter Password</div>
                        <div class="col-sm-5">
                            <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control pwd-enter" TextMode="Password"
                                placeholder="Enter Password"></asp:TextBox>
                            <img class="show-hide show-password" src="<%= Page.ResolveUrl("~/images/show.png") %>"
                                title="show password" />
                        </div>
                        <div class="col-sm-4">
                            <asp:Button ID="btnPassword" runat="server" CausesValidation="False" CssClass="btn btn-primary btn-viewOk"
                                OnClick="btnPassword_Click" Text="Ok" OnClientClick="return isPostBack();" />
                            <button type="button" class="btn btn-secondary" data-dismiss="modal">
                                Cancel</button>
                        </div>
                    </div>
                </div>
                <div class="modal-footer">
                    <p class="errormsg" style="color: Red;">
                    </p>
                </div>
            </div>
        </div>
    </div>
    <!-- Modal to display the list of Transaction sets-->
    <div class="modal fade" id="modalTransSetList" aria-hidden="true" data-backdrop="static"
        data-keyboard="false">
        <div class="modal-dialog modal-sm">
            <div class="modal-content">
                <div class="modal-header">
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span></button>
                    <h4 class="modal-title">
                        Transaction Set List for Report Generation
                    </h4>
                </div>
                <div class="modal-body">
                    <asp:TextBox ID="txtTransSetList" runat="server" data-role="tagsinput"></asp:TextBox>
                </div>
                <div class="modal-footer">
                    <button type='button' class='btn btn-primary' onclick="PrintReport();">
                        Continue</button>
                    <button type='button' class='btn btn-primary' onclick="ResetModal();">
                        Reset</button>
                    <button type="button" class="btn btn-secondary" data-dismiss="modal">
                        Cancel</button>
                </div>
            </div>
        </div>
    </div>
    <!-- Modal for confirmation whether to update OSI tables or just generate reports-->
    <div class="modal fade" id="confirmModalPopup" aria-hidden="true" data-backdrop="static"
        data-keyboard="false">
        <div class="modal-dialog modal-sm">
            <div class="modal-content">
                <div class="modal-header">
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true" onclick="ClosePopup()">&times;</span></button>
                    <h4 class="modal-title">
                        Confirmation for EDI data Override & Reports
                    </h4>
                </div>
                <div class="modal-body">
                    <asp:CheckBoxList ID="chkbl" runat="server" CssClass="chkbl-popup">
                        <%--<asp:ListItem Value="O">Override EDI Data</asp:ListItem>
                        <asp:ListItem Value="R" Selected="True" Enabled="false">Report Only</asp:ListItem>--%>
                    </asp:CheckBoxList>
                </div>
                <div class="modal-footer">
                    <asp:Button ID="btnContinue" runat="server" CssClass="btn btn-primary" Text="Continue"
                        OnClientClick="return HideConfirmModalPopup()" OnClick="btnContinue_Click" />
                </div>
            </div>
        </div>
    </div>
    <div class="loaderpopup" data-backdrop="static" data-keyboard="false">
        <div class="center-display">
            <img src="../images/processing-wait.gif" alt="loader" />
        </div>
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

    <script type="text/javascript" src="<%= Page.ResolveUrl("~/js/bootstrap.min.js")%>"></script>

    <script type="text/javascript" src="<%= Page.ResolveUrl("~/js/menu.js")%>"></script>

    <!-- bootstrap datepicker -->

    <script type="text/javascript" src="<%= Page.ResolveUrl("~/js/bootstrap-datepicker.js")%>"></script>

    <script type="text/javascript" src="<%= Page.ResolveUrl("~/js/bootstrap-timepicker.js")%>"></script>

    <%--<script src="../js/datatable/responsive.bootstrap.min.js"></script>
      <script src="../js/datatable/jquery.dataTables.min.js"></script>
      <script src="../js/datatable/dataTables.bootstrap.min.js"></script>
      <script src="../js/datatable/dataTables.responsive.min.js"></script>  --%>
    <link rel="stylesheet" href="<%= Page.ResolveUrl("~/css/Footable/footable.min.css") %>"
        type="text/css" />

    <script type="text/javascript" src="<%= Page.ResolveUrl("~/js/Footable/footable.min.js")%>"></script>

    <!-- IE10 viewport hack for Surface/desktop Windows 8 bug -->

    <script type="text/javascript" src="<%= Page.ResolveUrl("~/js/bootstrap-tagsinput.js")%>"></script>

    <script type="text/javascript" src="<%= Page.ResolveUrl("~/js/comman.js")%>"></script>   

<script type="text/javascript" language="javascript">
    
    $(window).load(function() {
        PageChange();
    });

    function ShowMessage(message, type) {
        if (type == "True")
            toastr.success(message);
        else
            toastr.warning(message);
    }

    function EdiReceive() {
        var ua = window.navigator.userAgent; // Only IE can use modal - mark 1/15/15
        if ((ua.indexOf('MSIE ') > -1) || (ua.indexOf('Trident/') > -1)) {
            var v = window.showModalDialog("../UserControl/WebEdiReceive.aspx", "", "dialogHeight:400px;dialogWidth:500px;dialogTop:215px;dialogLeft:320px;edge:Raised;center:Yes;status:no;resizable:yes;help:no;scroll:no;");
            return false;
        }
        else {
            var v = window.open("../UserControl/WebEdiReceive.aspx", "", "height=400, width=500, top=215, left=320, resizable=yes, menubar=no");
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
        var lnkControl = $("#dgFiles tr:first-child th:first-child,.static_tbl tr:first-child th:first-child");
        var $this = $(lnkControl);
        if ($("#hdnIsCheckedAll").val() == "0")
            $($this).html('<input type="checkbox" class="chk-select-all" title="Click to select all" data-placement="right">&nbsp;&nbsp;Select');
        else
            $($this).html('<input type="checkbox" class="chk-select-all" title="Click to Check/Uncheck all" checked >&nbsp;&nbsp;Select');

        $("#dgFiles tr:first-child th:first-child .chk-select-all").tooltip();

    }
    </script>
    
    <script type="text/javascript">
        // datepicker
        $('#txtSearchByDate').datepicker({
            autoclose: true
        });
        $(function() {
            $(".gw-nav > li > a.trigger").on("click", function(e) {
                var current = $(this).next();
                current.toggle();
                e.stopPropagation();
            });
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

            $('.fixed-header #dgFiles tr').each(function() {
                $(this).find('input[type="checkbox"]').prop("checked", toCheck);
            })
        });

        $(document).on("click", ".fixed-header #dgFiles tr.item", ".fixed-header #dgFiles tr.alter", function() {
            CheckUncheck();
        });
        $(document).on("click", ".fixed-header #dgFiles tr[align='right'] td a", function() {
            ShowLoader();
        });

        function CheckUncheck() {
            var rowCheckboxesCount = $("#<%=dgFiles.ClientID%> input[id*='chbSelect']:checkbox").length;
            //count total number of row checkboxes which are checked
            var rowCheckboxesCheckedCount = $("#<%=dgFiles.ClientID%> input[id*='chbSelect']:checkbox:checked").length;
            if (rowCheckboxesCount == rowCheckboxesCheckedCount) {
                $(".fixed-header #dgFiles tr.head").find('.chk-select-all').prop('checked', true);
            }
            else {
                $(".fixed-header #dgFiles tr.head").find('.chk-select-all').prop('checked', false);
            }
        }

        function PageChange() {
            if ($('.chk-select-all').is(':checked')) {
                CheckUncheck();
            }
            else {
                $('.fixed-header #dgFiles tr:visible').each(function() {
                    $(this).find('input[type="checkbox"]').prop("checked", false);
                });
            }
        }

        $(document).ready(function() {        
            $('.bootstrap-tagsinput').keypress(function(event) {
                event.preventDefault();
            });

            $('#txtSearch').keypress(function(e) {

                if ($(this).val() !== "") {
                    if (e.keyCode == 13) {  // detect the enter key
                        e.preventDefault();

                        $('#btnSearch')[0].click(); // fire a btnSearch click
                    }
                }
            });


            $(".lnk-filesize").closest("td").css("position", "relative");

            //keep Session Alive by calling the ajax call every 1 minute before session(20 minutes) expires. 
            window.setInterval(function() {
                SessionAlive();
            }, 1140000);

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
            var $span = $('#dgFiles');
            var h = $span.find('tr:first').html();
            $span.find('tr:first').remove();
            $span.find('thead').html("<tr>" + h + "</tr>");
            var s = $span.find('thead').html();
            if (s != undefined) {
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
            }

            $span.footable();
            $span.find('tr:last td').removeClass("expand");

            addDynamicCheckBox();
            $("#dgFiles td a").tooltip();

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

        //To remove the displayed error 
        $(".pwd-enter").keypress(function() {
            $("#mysecurityCheckModal").find(".modal-footer p").text("");
        });

        function isPostBack() {
            if ($('#<%=txtPassword.ClientID%>').val() == "") {
                $("#mysecurityCheckModal").find(".modal-footer p").text("Password field can't be blank!");
                return false;
            }
            else {
                if ($('#<%=hdfIsDelete.ClientID%>').val() != "1") {
                    $('#<%=hdfIspostBack.ClientID%>').val("Yes");
                    return true;
                }
            }
        }

        $('#rblSelection input:radio').click(function() {
            var isChecked = $(this).attr('checked');
            if (isChecked == "" || isChecked == undefined)
                ShowLoader();
        });

        //TODO: Display the list of Transaction set for Report Generation in the Bootstrap Popup
        function DisplayModal() {
            if ($("#hdnTransSetList").val() != "0")
                $("#txtTransSetList").val($("#hdnTransSetList").val());
            else
                $('#modalTransSetList .modal-body').html('<p style="text-align:center">No Transaction Set available</p>');

            $('#modalTransSetList').modal('show');
        }

        //TODO: Send the Trading Partner and list of Trasaction set for generating report.
        function PrintReport() {
            if ($("#hdnTransSetList").val() != "0") {
                $('#modalTransSetList').modal('hide');
                var queryString = $("#hdnTradingPartner").val() + ":" + $("#txtTransSetList").val();
                window.open('../UserControl/WebEdiReceive.aspx?' + queryString, '_blank');
            }
        }

        //TODO:Reset the list of Transaction set & Display it for Report Generation in the Bootstrap Popup
        function ResetModal() {
            if ($("#hdnTransSetList").val() != "0") {
                $("#txtTransSetList").tagsinput('removeAll');
                $('#txtTransSetList').tagsinput('refresh');
                $('#txtTransSetList').tagsinput('add', $("#hdnTransSetList").val());
                $('#modalTransSetList').modal('show');
            }
        }

        function SessionAlive() {
            $.ajax({
                type: "POST",
                url: "../WebDefault.aspx/SessionAlive",
                data: '',
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(response) { },
                failure: function(response) {
                }
            });
        }

        //TODO:Get the list of Transaction Set on hover of FileSize column of Datagrid
        $(".lnk-filesize").mouseenter(function() {
            var getFileId = $(this).attr("data-value");
            var getTitle = $(this).attr("data-original-title");
            if (getTitle == "" || getTitle == undefined) {
                $(this).append('<img class="loader-img" src="../images/loader.gif" />');
                $(this).closest("td").find("img").css("position", "absolute");
                $(this).closest("td").find("img").css("display", "block");
                $(this).closest("td").find("img").css("top", "-3px");
                $(this).closest("td").find("img").css("left", "15px");
                GetTransactioSetList(this, getFileId);
            }
            else
                return false;
        });

        function GetTransactioSetList($this, fileId) {
            $.ajax({
                type: "POST",
                url: "../WebDefault.aspx/GetTransactioSetList",
                data: '{fileId: "' + fileId + '" }',
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(response) {
                    if (response.d != null) {
                        $($this).attr('data-original-title', response.d).tooltip('show');
                        $(".loader-img").remove();
                    }
                },
                failure: function(response) {
                }
            });
        }

        function DisplayConfirmModalPopup(val) {
            if (val == "1")
                $("#hdnIsProcessClicked").val("1");
            else
                $("#hdnIsProcessClicked").val("0");

            $("#confirmModalPopup").modal("show");
        }

        function HideConfirmModalPopup() {
            $("#confirmModalPopup").modal("hide");
            ShowLoader(); //Consume the function from comman.js file 
            return true;
        }

        //TODO: If user clicks on close icon of popup then loader should hide
        function ClosePopup() {
            HideLoader();
        }

//        $("#txtSearch").on("keyup", function() {
//            var value = $(this).val().toLowerCase();
//            $(".fixed-header #dgFiles tr.item").filter(function() {
//                $(this).toggle($(this).text().toLowerCase().indexOf(value) > -1)
//            });
//            $(".fixed-header #dgFiles tr.alter").filter(function() {
//                $(this).toggle($(this).text().toLowerCase().indexOf(value) > -1)
//            });

//            //            if ($(".fixed-header #dgFiles thead tr.head").is(":hidden")) {
//            //                $('.fixed-header').css("margin-top", "45px");
//            //            }
//            //            else {
//            //                $('.fixed-header').css("margin-top", "0px");
//            //            }

//            BindGridHead('dgFiles', 'staticheader', 'search');
//        });

        $(window).load(function() {
            BindGridHead('dgFiles', 'staticheader', 'nonsearch');
        });

        $(window).resize(function() {
            BindGridHead('dgFiles', 'staticheader', 'search');
        });

        $(".show-password, .hide-password").click(function() {

            var titleMessage = "";
            var showImage = '<%= Page.ResolveUrl("~/images/show.png") %>';
            var hideImage = '<%= Page.ResolveUrl("~/images/hide.png") %>';
            if ($(this).hasClass("show-password")) {
                $(this).removeClass("show-password");
                $(this).addClass("hide-password");
                $(this).attr("src", hideImage);
                $('#<%= txtPassword.ClientID %>').attr("type", "text");
                titleMessage = "hide password";
            }
            else {
                $(this).removeClass("hide-password");
                $(this).addClass("show-password");
                $(this).attr("src", showImage);
                $('#<%= txtPassword.ClientID %>').attr("type", "password");
                titleMessage = "show password";
            }

            $(this).attr("data-original-title", titleMessage).tooltip();
        });
        function SetValues() {
            $("#hdnIsRefresh").val("2").trigger("click");
        }
    </script>

    </form>
</body>
</html>
