<%@ Page Language="C#" AutoEventWireup="true" MaintainScrollPositionOnPostback="true" 
CodeFile="frmSearchEDI.aspx.cs" Inherits="Edi_frmSearchEDI" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" style="background-color:White;"> 
<head runat="server">
   
    <meta http-equiv="X-UA-Compatible" content="IE=edge" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <!-- The above 3 meta tags *must* come first in the head; any other head content must come *after* these tags -->
    <meta name="description" content="" />
    <meta name="author" content="" />
    <link rel="icon" href="favicon.ico" />
    <title>Search EDI File</title>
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
        
       
        
        <script language="javascript" type="text/javascript">

            
            function ShowMessage(message, type) {
                if (type == "True")
                    toastr.success(message);
                else
                    toastr.warning(message);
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
    
    <style type="text/css">
        
        #lblRecordCount
        {
        	font:  normal bold 16px/30px Times New Roman, serif;
        }
        #lblNoRecord
        {
        	font:  normal bold 16px/30px Times New Roman, serif;
        }
    
    .paging a, .paging span{
	background: #056db5;
	padding: 6px 10px;
	border-radius: 4px;
	margin-right: 5px;
	color: white;
	cursor: pointer;
}

.paging a:hover, 
.paging a:focus, 
.paging span{
   background-color: #75c181;
   border-color: #75c181;
   color: #fff;
}

.paging a:before{
   display: none;
}
    </style>
</head>


<body>
    <form id="Form1" method="post" runat="server">   
    <asp:HiddenField ID="hdfIsDelete" runat="server" Value="0" />
    <asp:HiddenField ID="hdfIspostBack" runat="server" Value="No" />
    <asp:HiddenField ID="hdnIsCheckedAll" runat="server" Value="0" />
    <asp:HiddenField ID="hdnTransSetList" runat="server" Value="0" />
    <asp:HiddenField ID="hdnTradingPartner" runat="server" Value="0" />
    <asp:HiddenField ID="hdnIsProcessClicked" runat="server" Value="0" />
    <asp:HiddenField ID="hdnGetFileId" runat="server" Value="0" />
    
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    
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
                        <li><a href="tplist"><i aria-hidden="true" class="fa fa-caret-right"></i>Trading
                            Partner</a> </li>
                        <li class="active"><a href="inbound"><i aria-hidden="true" class="fa fa-caret-right">
                        </i>Processing</a> </li>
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
                        <li><a href="frminmanual.aspx">Inbound</a></li>
                        <li><a href="frmoutmanual.aspx">Outbound</a></li>
                        <li><a href="frmoutbound810.aspx">Outbound 810</a></li>
                        <li class="active"><a href="frmSearchEDI.aspx">search</a></li>
                    </ul>
                    
                  <div class="tab-content erp_tab_content">
                        <!-- Search EDI -->
                        
                   
                        
                     
                        <div id="searchEDI">
                                <div class="col-sm-8"> 
                                
                                <asp:Label ID="lblError" runat="server" 
                                        ForeColor="Red"></asp:Label>
                                
                                    
                                
                                <div class="form-group trading_p_section">
                                    <label class="col-lg-3 control-label r_label" for="server">
                                        Trading Partner :</label>
                                                                                
                                             <div class="col-lg-5">
                                        <asp:DropDownList ID="TpId" runat="server" CssClass="dropdown" AutoPostBack="False"
                                            DataSource="<%# TradingPartnersList %>" >
                                        </asp:DropDownList>
                                    </div>
                                    
                                </div>  
                                    <br>
                                   
                                    <div class="form-group trading_p_section">
                                        <label class="col-lg-3 control-label r_label" for="server">Plant :</label>
                                        <div class="col-lg-5">
                                            <asp:TextBox ID="txtPlant" runat="server" AutoPostBack="False" 
                                                CssClass="form-control" MaxLength="10"></asp:TextBox>
                                        </div>
                                    </div>
                                    <br>
                                  
                                    <div class="form-group trading_p_section">
                                        <label class="col-lg-3 control-label r_label" for="server">
                                        Part :</label>
                                        <div class="col-lg-5">
                                            <asp:TextBox ID="txtPart" runat="server" AutoPostBack="False" 
                                                CssClass="form-control" MaxLength="10"></asp:TextBox>
                                        </div>
                                    </div>
                                    <br>
                                    
                                    <div class="form-group row trading_p_section">
                                        <label class="col-xs-3 control-label r_label" for="server">
                                        From Date :<span class="asterisk">*</span></label>
                                        <div class="col-xs-3">
                                            <div class="input-group date">
                                                <div class="input-group-addon">
                                                    <i class="fa fa-calendar"></i>
                                                </div>
                                                <asp:TextBox ID="txtFromDate" runat="server" 
                                                    CssClass="form-control date-picker" MaxLength="10" Autocomplete="off" 
                                                    placeholder="MM/DD/YYYY"  ></asp:TextBox>
                                                   
                                            </div>
                                            
                                        </div>
                                        <label class="col-xs-2 control-label r_label" for="server">
                                        To Date :<span class="asterisk">*</span></label>
                                        <div class="col-xs-3">
                                            <div class="input-group date">
                                                <div class="input-group-addon">
                                                    <i class="fa fa-calendar"></i>
                                                </div>
                                                <asp:TextBox ID="txtToDate" runat="server" CssClass="form-control date-picker" 
                                                    MaxLength="10"  onfocusout="toDateFunction()" Autocomplete="off"
                                                    placeholder="MM/DD/YYYY" ></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>
                                    <br>
                                    <div class="col-sm-12">
                                     <div class="col-sm-8">
                                            <asp:Button ID="btnProcesss" runat="server" CssClass="btn-process" OnClick="btnProcess_Click"
                                    UseSubmitBehavior="false" />
                                            <asp:ImageButton ID="ImageButton1" runat="server" CausesValidation="False" 
                                                ImageUrl="../images/clear.png" onclick="ImageButton1_Click" />
                                        </div>
                                        
                                        <div class="col-sm-4">
                                        <asp:Button ID="btnSearchEDI" runat="server" onclick="btnSearch_Click" 
                                            Text="Search" />
                                       </div> 
                                    </div>
                                        
                            </div>       
                             
                                    <br />
                                    <br />
                                   
                                    
                                    <br />
                                    
                                    <asp:Table ID="tblSearchEDI" runat="server" BorderColor="Black" 
                                        BorderWidth="1px" CellPadding="2" CellSpacing="2">
                                    </asp:Table>
                                    
                                    <asp:DataGrid id="dgSearchEDI" runat="server" CssClass="table footable" 
                                    ShowHeaderWhenEmpty="False" EmptyDataText="No records Found"
                                    Width="100%" ShowHeader ="True"
                                   AutoGenerateColumns="False" CellPadding="3" BorderColor="Desktop" AllowPaging="True" 
                                        AllowSorting="True" onpageindexchanged="dgSearchEDI_PageIndexChanged" 
                                    SelectedIndex="-1" PageSize="20" PageButtonCount="5">
                                         <SelectedItemStyle CssClass="select"></SelectedItemStyle>
                                         <PagerStyle Mode="NumericPages" PageButtonCount="5" HorizontalAlign="Right" CssClass="paging" />
                                        <AlternatingItemStyle CssClass="alter"></AlternatingItemStyle>
                                        <ItemStyle CssClass="item"></ItemStyle>
                                        <HeaderStyle CssClass="head"></HeaderStyle>
                                        <FooterStyle CssClass="foot"></FooterStyle>
                                        
                                        <Columns>
                                        <asp:TemplateColumn HeaderText="Select">
                                                <HeaderStyle Width="10%"></HeaderStyle>
                                                <ItemTemplate>
                                                    <asp:CheckBox ID="chbSelect" runat="server"></asp:CheckBox>
                                                </ItemTemplate>
                                            </asp:TemplateColumn>
                                        <asp:BoundColumn HeaderText="File Id" ReadOnly="true"   DataField="File Id"/>
                                             
                                            <asp:BoundColumn HeaderText="File Name" ReadOnly="true" DataField="File Name"/>
                                             
                                             <asp:HyperLinkColumn  DataNavigateUrlField="File Id" DataNavigateUrlFormatString="javascript:window.open('frmEDIFileContent.aspx?fileid={0}',null,'resizable=no,toolbar=no,scrollbars=yes,menubar=no,status=no,top=100,left=500,width=500,height=400');"
                                                DataTextField="File Link" HeaderText="File Link" DataTextFormatString="{0}"   >
                                                <HeaderStyle Width="10%" ForeColor="Blue"></HeaderStyle>
                                            </asp:HyperLinkColumn>
                                            
                                            <asp:BoundColumn HeaderText="Rec Date" ReadOnly="true" DataField="Rec Date"/>

 <asp:BoundColumn HeaderText="Plant" ReadOnly="true" DataField="Plant"/>
   <asp:BoundColumn HeaderText="Part" ReadOnly="true" DataField="Part"/>
                                          
                                       </Columns>
                                       <%--<PagerStyle HorizontalAlign="Right" CssClass="paging" />
--%>                                    
                                    </asp:DataGrid>
                                    <asp:SqlDataSource ID="SqlDataSource1" runat="server"></asp:SqlDataSource>
                                    
                                    <div id="nfmsg" align="center" style=" font-weight:bold;">
                                   <b> <asp:Label  ID="lblNoRecord" runat="server" Text="Label" Visible="False" 
                                            ></asp:Label></b></div>
                                          <div align="center">
                                   <asp:Label  ID="lblRecordCount" runat="server" Text="Label" Visible="False" Font-Bold="True" 
                                            ></asp:Label></div>  
                                            
                                    <br>
                                    <br></br>
                                    <br>
                                    <br></br>
                                 
                                    
                         <%--To display the Loader when page refreshes--%>
        <%-- <div class="loaderpopup" data-backdrop="static" data-keyboard="false">
        <div class="center-display">
            <img src="images/processing-wait.gif" alt="loader" />
        </div>
    </div>--%>
                      
                       
                        <!-- Search EDI -->
                        
                        <div class="clearfix">
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <%--<footer>© 2016 . All rights reserved. lass="clearfix">
                        reserved. </footer>--%>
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
                                <img class="show-hide show-password" src="<%= Page.ResolveUrl("~/images/show.png") %>" title="show password"/>
                        </div>
                        <div class="col-sm-4">
                            <asp:Button ID="btnPassword" runat="server" CausesValidation="False" CssClass="btn btn-primary btn-viewOk"
                                 Text="Ok" OnClientClick="return isPostBack();" />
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
                        <asp:ListItem Value="O">Override EDI Data</asp:ListItem>
                        <asp:ListItem Value="R" Selected="True" Enabled="false">Report Only</asp:ListItem>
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

    <script type="text/javascript">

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

        $("#lblRecordCount").change(function() {
            $(this).style.fontWeight = "bold";
        });
       
        // datepicker
        $('#txtToDate').datepicker({
            autoclose: true,
            dateFormat: 'MM/DD/YYYY'
            
          
        });     

        $('#txtFromDate').datepicker({
            autoclose: true,
            dateFormat: 'MM/DD/YYYY'
            
        });

        $("#txtFromDate").focusout(function() {
           // alert("hello");

        });
       
        $(function() {
            $(".gw-nav > li > a.trigger").on("click", function(e) {
                var current = $(this).next();
                current.toggle();
                e.stopPropagation();
            });
        });

        $(window).on("load", function() {
        $("#btnSpinner").hide();
        
        });

        $(window).load(function() {
        HideLoader();
        });

        $(document).ready(function() {
            HideLoader();
           

            $("#btnSearchEDI").click(function() {
                ShowLoader();
            });


            $('.bootstrap-tagsinput').keypress(function(event) {
                event.preventDefault();
            });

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
    </script>

    </form>
</body>
</html>
