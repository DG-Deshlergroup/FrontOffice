<%@ Page Language="C#" AutoEventWireup="true" CodeFile="frmautomate.aspx.cs" Inherits="FrontOffice.Edi.frmautomate"
    MaintainScrollPositionOnPostback="true" %>

<%@ Register TagPrefix="cc1" Namespace="AMI.Parts.ServerControls" Assembly="AMI.Parts.ServerControls" %>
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
    <link rel="stylesheet" href="<%= Page.ResolveUrl("~/css/datepicker.css") %>" type="text/css" />
    <style type="text/css">
        #cbDays input[type="checkbox"]
        {
            margin-right: 5px;
        }
    </style>

    <script type="text/javascript" language="javascript">

        var IsOver = false;
        function BtnShowCalendar() {
            IsOver = false;
            document.all("CalPanel").style.visibility = "visible";
            setTimeout("doHideCalendar();", 2000);
        }
        function ShowCalendar() {
            IsOver = true;
            document.all("CalPanel").style.visibility = "visible";
        }
        function HideCalendar() {
            IsOver = false;
            setTimeout("doHideCalendar();", 1000);
        }
        function doHideCalendar() {
            if (IsOver)
                return;
            document.all("CalPanel").style.visibility = "hidden";
        }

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
    <form id="form1" runat="server" class="">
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
                        <li><a href="asn"><i aria-hidden="true" class="fa fa-caret-right"></i>ASN Maintenance</a>
                        </li>
                        <li><a href="purgeedi"><i aria-hidden="true" class="fa fa-caret-right"></i>Document
                            Manager</a> </li>
                        <li class="active"><a href="setupcomm"><i aria-hidden="true" class="fa fa-caret-right">
                        </i>Communications</a> </li>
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
                         <li><a href="frmsetupedicomm.aspx?<%= ddlTpId.SelectedValue.Trim() %>">Setup</a></li>
                         <li class="active"><a href="frmautomate.aspx?<%= ddlTpId.SelectedValue.Trim() %>">Automate</a></li>
                    </ul>
                    <div class="tab-content erp_tab_content erp_tab_content_automate aw-lineblock">
                        <div role="tabpanel" class="tab-pane fade in active" id="transsets">
                            <div class="col-md-12">
                                <asp:ImageButton ID="btnStart" runat="server" ImageUrl="../images/Save.png"></asp:ImageButton>
                                <asp:ImageButton ID="btnClear" runat="server" CausesValidation="False" ImageUrl="../images/Clear.png">
                                </asp:ImageButton>
                                <asp:ImageButton ID="btnDelete" runat="server" CausesValidation="False" ImageUrl="../images/Delete.png">
                                </asp:ImageButton>
                                <asp:Button ID="btnSearch" runat="server" CssClass="btn ok_btn btn_search" OnClick="btnSearch_Click"
                                    OnClientClick="return validateSearchField();" Text="Search" CausesValidation="false" />
                                <button id="btnToTop" title="Go to top" class="btn-top">
                                    <i class="fa fa-chevron-up"></i>
                                </button>
                                <asp:TextBox ID="txtsearch" runat="server" CssClass="form-control search-input" placeholder="type to search"></asp:TextBox>
                            </div>
                            <div class="clearfix">
                            </div>
                            <hr />
                            <div class="col-sm-4">
                                <div class="form-group">
                                    <label for="server" class="control-label r_label">
                                        Trading Partner<span class="asterisk">*</span></label>
                                    <div class="">
                                        <asp:DropDownList ID="ddlTpId" runat="server" CssClass="dropdown" AutoPostBack="True">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" InitialValue="-Select One-" ControlToValidate="ddlTpId" ErrorMessage="Trading partner is required"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                            </div>
                            
                            <div class="col-sm-4">
                                <div class="form-group">
                                    <label for="db" class="control-label r_label">
                                        Run<span class="asterisk">*</span></label>
                                    <div class="">
                                        <asp:DropDownList ID="ddlExecute" runat="server" CssClass="dropdown" AutoPostBack="True"
                                            OnSelectedIndexChanged="ddlExecute_SelectedIndexChanged">
                                            <asp:ListItem Value="-Select One-" Selected="True">-Select One-</asp:ListItem>
                                            <asp:ListItem Value="Only Once">Only Once</asp:ListItem>
                                            <asp:ListItem Value="Hourly">Hourly</asp:ListItem>
                                            <asp:ListItem Value="Daily">Daily</asp:ListItem>
                                            <asp:ListItem Value="Weekly">Weekly</asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" InitialValue="-Select One-"
                                            ControlToValidate="ddlExecute" ErrorMessage="Required"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                            </div>
                            <div class="col-sm-4">
                                <div class="form-group">
                                    <asp:Label ID="lblAt" runat="server" text-align="right" CssClass="control-label r_label">At<span class="asterisk">*</span></asp:Label>
                                    <div class="">
                                        <asp:TextBox ID="txtTime" runat="server" placeholder="HH:MM TT" CssClass="form-control custom-timepicker"
                                            MaxLength="8"></asp:TextBox>&nbsp;
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="txtTime"
                                            ErrorMessage="Required" Display="Dynamic"></asp:RequiredFieldValidator><asp:RegularExpressionValidator
                                                ID="RegularExpressionValidator1" CssClass="m_sign" runat="server" ControlToValidate="txtTime"
                                                ErrorMessage="Time is not valid" Display="Dynamic" ValidationExpression="^(1[0-2]|0[1-9]):[0-5][0-9]\040(AM|am|PM|pm)$">
                                            </asp:RegularExpressionValidator>
                                    </div>
                                </div>
                            </div>
                            <div class="clearfix">
                            </div>
                            <div class="col-sm-6">
                                <div class="form-group">
                                    <asp:Label ID="lblOn" runat="server" CssClass="col-sm-5 col-lg-3 control-label r_label"
                                        Visible="False">On</asp:Label>
                                    <div class="col-sm-5 col-lg-6">
                                        <asp:CheckBoxList ID="cbDays" runat="server" Visible="False" Width="100%" RepeatDirection="Vertical">
                                            <asp:ListItem Value="Sun">Sun</asp:ListItem>
                                            <asp:ListItem Value="Mon">Mon</asp:ListItem>
                                            <asp:ListItem Value="Tue">Tue</asp:ListItem>
                                            <asp:ListItem Value="Wed">Wed</asp:ListItem>
                                            <asp:ListItem Value="Thu">Thu</asp:ListItem>
                                            <asp:ListItem Value="Fri">Fri</asp:ListItem>
                                            <asp:ListItem Value="Sat">Sat</asp:ListItem>
                                        </asp:CheckBoxList>
                                        <%-- <cc1:DateTextBox ID="txtDate" runat="server" CssClass="textbox" Width="113px" MaxLength="10"
                                            Visible="False"></cc1:DateTextBox>--%>
                                        <asp:TextBox ID="txtDate" runat="server" onkeypress="return false;" CssClass="form-control"
                                            MaxLength="10" Visible="False"></asp:TextBox>
                                        <asp:Label ID="lblFormat" runat="server" CssClass="control-label r_label" Visible="False"> ( MM/DD/YYYY )<span class="asterisk">*</span>
                                        </asp:Label>
                                        <asp:RequiredFieldValidator ID="rfvDate" runat="server" ControlToValidate="txtDate"
                                            ErrorMessage="Required" Enabled="False"></asp:RequiredFieldValidator>
                                        <asp:RegularExpressionValidator CssClass="m_sign" ID="revDate" runat="server" ControlToValidate="txtDate"
                                            ErrorMessage="DAte is not valid" Display="Dynamic" ValidationExpression="^((\d{2})|(\d))\/((\d{2})|(\d))\/((\d{4})|(\d{2}))$"
                                            Enabled="False"></asp:RegularExpressionValidator>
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
                                <asp:DataGrid ID="dgSchedTask" TabIndex="-1" runat="server" CssClass="table footable-loaded tbl-automate"
                                    AutoGenerateColumns="False" AllowSorting="true">
                                    <SelectedItemStyle CssClass="select"></SelectedItemStyle>
                                    <AlternatingItemStyle CssClass="alter"></AlternatingItemStyle>
                                    <ItemStyle CssClass="item"></ItemStyle>
                                    <HeaderStyle CssClass="head"></HeaderStyle>
                                    <FooterStyle CssClass="foot"></FooterStyle>
                                    <Columns>
                                        <asp:TemplateColumn HeaderText="Run">
                                            <ItemTemplate>
                                                <asp:ImageButton ID="imgbtnRun" runat="server" CssClass="imgbtn" CommandName="run"
                                                    CommandArgument='<%# DataBinder.Eval(Container,"DataItem.Trading_Partner")%>'
                                                    ImageUrl="~/images/run.png" CausesValidation="false" title="Click to run" />
                                            </ItemTemplate>
                                        </asp:TemplateColumn>
                                        <asp:TemplateColumn HeaderText="Trading Partner" SortExpression="Trading_Partner">
                                            <ItemTemplate>
                                                <asp:Label ID="lblTpId" Text='<%# DataBinder.Eval(Container,"DataItem.Trading_Partner")%>'
                                                    runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateColumn>
                                        <asp:TemplateColumn HeaderText="Run Details" SortExpression="Run_Details">
                                            <ItemTemplate>
                                                <asp:Label ID="lblRunDetails" Text='<%# DataBinder.Eval(Container,"DataItem.Run_Details")%>'
                                                    runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateColumn>
                                        <asp:TemplateColumn HeaderText="Time" SortExpression="Time">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSchedTime" Text='<%# DataBinder.Eval(Container,"DataItem.Time")%>'
                                                    runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateColumn>
                                        <asp:TemplateColumn HeaderText="Last Run Time">
                                            <ItemTemplate>
                                                <asp:Label ID="lblLastRunTime" Text='<%# DataBinder.Eval(Container,"DataItem.Last_RunTime")%>'
                                                    runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateColumn>
                                        <asp:TemplateColumn HeaderText="Next Run Time">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNextRunTime" Text='<%# DataBinder.Eval(Container,"DataItem.Next_RunTime")%>'
                                                    runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateColumn>
                                        <asp:TemplateColumn HeaderText="Status" SortExpression="Status">
                                            <ItemTemplate>
                                                <asp:Label ID="lblStatus" Text='<%# DataBinder.Eval(Container,"DataItem.Status")%>'
                                                    runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateColumn>
                                        <asp:TemplateColumn HeaderText="Enable/Disable">
                                            <ItemTemplate>
                                                <asp:HiddenField ID="hdnEnable" runat="server" Value='<%# DataBinder.Eval(Container,"DataItem.Enabled")%>' />
                                                <asp:ImageButton ID="imgbtnEnable" runat="server" CssClass="imgbtn" CommandName="enabledisable"
                                                    CommandArgument='<%# DataBinder.Eval(Container,"DataItem.Trading_Partner")%>'
                                                    CausesValidation="false" />
                                            </ItemTemplate>
                                        </asp:TemplateColumn>
                                        <asp:TemplateColumn HeaderText="Delete">
                                            <ItemTemplate>
                                                <asp:Button ID="deleteButton" runat="server" CssClass="imgbtn delete-btn" CommandName="delete"
                                                    CommandArgument='<%# DataBinder.Eval(Container,"DataItem.Trading_Partner")%>'
                                                    OnClientClick="return confirm('Are you sure you want to delete Trading Partner?');"
                                                    title='Click to delete' CausesValidation="false" />
                                            </ItemTemplate>
                                        </asp:TemplateColumn>
                                    </Columns>
                                </asp:DataGrid>
                            </div>
                            <div class="clearfix">
                            </div>
                            <div class="no-record-msg">
                                <asp:Label ID="lblNoRecord" runat="server" Text="No Record Available" Visible="false"></asp:Label>
                            </div>
                            <%--Start used to keep the session alive--%>
                            <div>
                                <iframe id="Iframe1" src="../KeepAlive.aspx" frameborder="0" width="0" height="0"
                                    runat="server"></iframe>
                            </div>
                            <%--End used to keep the session alive--%>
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
                        EDI- Communications Save
                    </h4>
                </div>
                <div class="modal-body">
                    <div class="row">
                        <div class="col-sm-3" style="padding: 8px;">
                            Enter Password</div>
                        <div class="col-sm-5">
                            <asp:TextBox ID="ViewPassword" runat="server" CssClass="form-control pwd-enter" TextMode="Password"
                                placeholder="Enter Password"></asp:TextBox>
                                <img class="show-hide show-password" src="<%= Page.ResolveUrl("~/images/show.png") %>" title="show password"/>
                        </div>
                        <div class="col-sm-4">
                            <asp:Button ID="btnPassword" runat="server" CausesValidation="False" CssClass="btn btn-primary btn-viewOk"
                                OnClientClick="return ValidatePwd();" OnClick="btnPassword_Click" Text="Ok" />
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
    <!-- Modal for confirmation whether to update OSI tables or just generate reports-->
    <div class="modal fade" id="receiveprocessmodalpopup" aria-hidden="true" data-backdrop="static"
        data-keyboard="false">
        <div class="modal-dialog modal-sm">
            <div class="modal-content">
                <div class="modal-header">
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true" onclick="ClosePopup()">&times;</span></button>
                    <h4 class="modal-title">
                        Confirmation for Receive file & EDI data Process
                    </h4>
                </div>
                <div class="modal-body">
                    <asp:CheckBoxList ID="chkbl" runat="server" CssClass="chkbl-popup">
                        <asp:ListItem Value="R" Selected="True" Enabled="false">Receive files only</asp:ListItem>
                        <asp:ListItem Value="RP">Receive & Process files</asp:ListItem>
                    </asp:CheckBoxList>
                    <p class="errormsg" style="color: Red;">
                    </p>
                </div>
                <div class="modal-footer">
                    <asp:Button ID="btnContinue" type="button" runat="server" CssClass="btn btn-primary"
                        Text="Continue" OnClientClick="return ValidateSelection();" OnClick="btnContinue_Click" />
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

    <script type="text/javascript" src="<%= Page.ResolveUrl("~/js/comman.js")%>"></script>

    <script type="text/javascript" src="<%= Page.ResolveUrl("~/js/custom-timepicker/custom-timepicker.js")%>"></script>

    <script type="text/javascript">
        $(function() {
            $(".gw-nav > li > a.trigger").on("click", function(e) {
                var current = $(this).next();
                current.toggle();
                e.stopPropagation();
            });
        });

        // datepicker
        $('#txtDate').datepicker({
            autoclose: true
        });

        $('.timepicker-default').timepicker();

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

            $(".tbl-automate td .imgbtn").tooltip();
        });

        function ShowProcessAndReceiveFileSelectionPopup() {
            $("#receiveprocessmodalpopup").modal("show", { backdrop: 'static', keyboard: false });
        }

        $('.chkbl-popup tr input[type="checkbox"]').change(function() {
            $("#receiveprocessmodalpopup").find(".modal-body p").text("");
        })

        function ValidateSelection() {
            var isChecked = false;

            $('.chkbl-popup tr input[type="checkbox"]').each(function() {
                if ($(this).prop("checked")) {
                    isChecked = true;
                }
            })

            if (isChecked) {
                $('.loaderpopup').fadeIn(100);
                $("#receiveprocessmodalpopup").modal("hide");
                return true;
            }
            else {
                $("#receiveprocessmodalpopup").find(".modal-body p").text("Please select your choice.");
                return false;
            }
        }

        $('#receiveprocessmodalpopup').on('shown.bs.modal', function(e) {
            $('.chkbl-popup tr input[type="checkbox"]:not(:first)').each(function() {
                $(this).prop("checked", false);
            })
        })

        $(window).load(function() {
            BindGridHead('dgSchedTask', 'staticheader', 'nonsearch');
        });

        $(window).resize(function() {
            BindGridHead('dgSchedTask', 'staticheader', 'search');
        });
        $(".show-password, .hide-password").click(function() {

            var titleMessage = "";
            var showImage = '<%= Page.ResolveUrl("~/images/show.png") %>';
            var hideImage = '<%= Page.ResolveUrl("~/images/hide.png") %>';
            if ($(this).hasClass("show-password")) {
                $(this).removeClass("show-password");
                $(this).addClass("hide-password");
                $(this).attr("src", hideImage);
                $('#<%= ViewPassword.ClientID %>').attr("type", "text");
                titleMessage = "hide password";
            }
            else {
                $(this).removeClass("hide-password");
                $(this).addClass("show-password");
                $(this).attr("src", showImage);
                $('#<%= ViewPassword.ClientID %>').attr("type", "password");
                titleMessage = "show password";
            }

            $(this).attr("data-original-title", titleMessage).tooltip();
        });
    </script>

    </form>
</body>
</html>
