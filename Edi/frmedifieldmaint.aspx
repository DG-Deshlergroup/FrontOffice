<%@ Page Language="C#" AutoEventWireup="true" CodeFile="frmedifieldmaint.aspx.cs"
    Inherits="FrontOffice.Edi.frmedifieldmaint" MaintainScrollPositionOnPostback="true" %>

<%@ Register Src="~/UserControl/EnterPassword.ascx" TagPrefix="EnterPwd" TagName="EnterPassword" %>
<%@ Register Src="~/UserControl/SetPasswords.ascx" TagPrefix="SetPwds" TagName="SetPasswords" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml" style="background-color:White;">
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
    <meta content="http://schemas.microsoft.com/intellisense/ie5" name="vs_targetSchema" />
    <link rel="stylesheet" href="<%= Page.ResolveUrl("~/css/datepicker.css") %>" type="text/css" />

    <script type="text/javascript" src="<%= Page.ResolveUrl("~/js/jquery-2.2.3.min.js")%>"></script>

    <script language="javascript" type="text/javascript">
        function NameValidator(source, args) {
            var dg = document.getElementById("dgCode");
            var al = new Array();

            for (var i = 0; i < dg.rows.length; i++) {
                var cl = dg.rows[i].cells[1].children[0];
                if (cl != null) {
                    var col = RemoveSpaces(cl.value);
                    if (col != "") {
                        if (Count(col) > 1 && !IsExist(al, col))
                            al[al.length] = col;
                    }
                }
            }


            if (al.length > 0) {
                args.IsValid = false;
                var cv = document.getElementById("cvName");
                cv.errormessage = "";

                for (var i = 0; i < al.length; i++) {
                    cv.errormessage += al[i];
                    if (i < al.length - 1)
                        cv.errormessage += ", ";
                }
                cv.errormessage += " exists more than one time";
            }
            else
                args.IsValid = true;
        }

        function Count(col) {
            var dg = document.getElementById("dgCode");
            var count = 0;

            for (var i = 0; i < dg.rows.length; i++) {
                var cl = dg.rows[i].cells[1].children[0];
                if (cl != null) {
                    var colm = RemoveSpaces(cl.value);
                    if (colm != "" && col == colm)
                        count++;
                }
            }
            return count;
        }

        function RemoveSpaces(str) {
            var retStr = "";
            if (str != null) {
                var strSplit = str.split(" ");
                for (var i = 0; i < strSplit.length; i++) {
                    if (strSplit[i] != "")
                        retStr += strSplit[i];
                }
            }
            return retStr;
        }


        function IsExist(array, value) {
            for (var i = 0; i < array.length; i++) {
                if (array[i] == value)
                    return true;
            }
            return false;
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
    <form id="form1" runat="server">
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
                    <img src="<%= Page.ResolveUrl("~/images/home.png") %>" alt="Home"></i>Dashboard</span>
                </a></li>
                <li id="EDI" onclick="SetActiveMenu(this.id)" class="init-arrow-down" runat="server">
                    <a runat="server" id="lnkEDI" href="javascript:void(0)"><span class="gw-menu-text"><i>
                        <img src="<%= Page.ResolveUrl("~/images/edi.png") %>" alt="EDI"></i>EDI</span>
                    </a>
                    <ul class="gw-submenu" runat="server" id="ulEDI">
                        <li class="active"><a href="parameters"><i aria-hidden="true" class="fa fa-caret-right">
                        </i>EDI System Setup</a> </li>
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
                <li id="VR" onclick="SetActiveMenu(this.id)" class="init-arrow-down"><a href="javascript:void(0)">
                    <span class="gw-menu-text"><i>
                        <img src="<%= Page.ResolveUrl("~/images/vendor.png") %>" alt="Vendor Release"></i>Vendor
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
                <%--<div class="clearfix">
                </div>--%>
            </div>
        </div>
        <div class="main_content" style="background-color:White;">
            <div class="content_box atw-p0 content_box_new" style="margin-left:-5px;margin-top:20px;height:100%;">
                <div>
                    <!-- Nav tabs -->
                    <ul class="nav nav-tabs erp_tabs">
                        <li><a href="frmparamsetup.aspx">Parameters</a></li>
                        <li class="active"><a href="frmedifieldmaint.aspx">Application File</a></li>
                        <li><a href="javascript:void(0);" onclick="return openModalPopup(1);">Set Passwords</a></li>
                    </ul>
                    <!-- Application File Content -->
                    <div class="tab-content erp_tab_content">
                        <div class="col-sm-12">
                            <asp:ImageButton ID="btnSave" AlternateText="Save" runat="server" ImageUrl="~/images/save.png">
                            </asp:ImageButton>
                            <asp:ImageButton ID="btnClear" runat="server" CausesValidation="false" ImageUrl="~/images/clear.png">
                            </asp:ImageButton>
                            <asp:ImageButton ID="btnDelete" runat="server" CausesValidation="false" ImageUrl="~/images/delete.png">
                            </asp:ImageButton>
                            <a id="lnkPrint" class="btn btn-print content_right print_rgt_btn" href="../FormReport.aspx?If">
                                Print</a>
                            <button id="btnToTop" title="Go to top" class="btn-top">
                                <i class="fa fa-chevron-up"></i>
                            </button>
                        </div>
                        <div class="clearfix">
                        </div>
                        <hr class="hrmrg" />
                        <div class="content_tab">
                            <div class="content_left content_left_new">
                                <label>
                                    Transaction Set</label><asp:DropDownList ID="TransSet" runat="server" CssClass="dropdown dropdown_small"
                                        AutoPostBack="True" OnSelectedIndexChanged="TransSet_SelectedIndexChanged">
                                    </asp:DropDownList>
                                &nbsp;<asp:CustomValidator ID="cvName" runat="server" ErrorMessage="CustomValidator"
                                    Display="None" ClientValidationFunction="NameValidator"></asp:CustomValidator><asp:ValidationSummary
                                        ID="ValidationSummary1" runat="server" ShowSummary="False" ShowMessageBox="True">
                                    </asp:ValidationSummary>
                                <div class="clearfix">
                                </div>
                            </div>
                            <div class="clearfix">
                            </div>
                            <hr class="hrmrg" />
                        </div>
                        <!--Inbound Field-->
                        <div class="col-sm-12">
                        <input id="InsertRows" type="hidden" value="0" name="InsertRows" runat="server" />
                        <div id="staticheader">
                                </div>
                            <div class="table-responsive fixed-header">
                                <asp:DataGrid ID="dgCode" TabIndex="-1" runat="server" CssClass="table footable-loaded"
                                    AutoGenerateColumns="False" ShowFooter="true">
                                    <SelectedItemStyle CssClass="select"></SelectedItemStyle>
                                    <AlternatingItemStyle CssClass="alter"></AlternatingItemStyle>
                                    <ItemStyle CssClass="item"></ItemStyle>
                                    <HeaderStyle CssClass="head"></HeaderStyle>
                                    <FooterStyle CssClass="foot"></FooterStyle>
                                    <Columns>
                                        <asp:TemplateColumn HeaderText="Segment">
                                            <ItemTemplate>
                                                <asp:TextBox ID="Seg_Id" CssClass="form-control" Text='<%# DataBinder.Eval(Container,"DataItem.Seg_Id")%>'
                                                    runat="server" MaxLength="5">
                                                </asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateColumn>
                                        <asp:TemplateColumn HeaderText="Column Name">
                                            <ItemTemplate>
                                                <asp:TextBox runat="server" Text='<%# DataBinder.Eval(Container,"DataItem.Column_Name")%>'
                                                    ID="Column_Name" CssClass="form-control" MaxLength="60">
                                                </asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateColumn>
                                        <asp:TemplateColumn HeaderText="Data Type" ItemStyle-Width="10%">
                                            <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                            <ItemTemplate>
                                                <asp:DropDownList ID="Data_Type" runat="server" CssClass="dropdown" Width="90">
                                                    <asp:ListItem Value="Text">Text</asp:ListItem>
                                                    <asp:ListItem Value="Numeric">Numeric</asp:ListItem>
                                                    <asp:ListItem Value="Date">Date</asp:ListItem>
                                                    <asp:ListItem Value="Time">Time</asp:ListItem>
                                                </asp:DropDownList>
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
                        <!--Inbound Field-->
                    </div>
                    <!-- Application File Content -->
                </div>
            </div>
        </div>
    <%--    <footer>© 2016 . All rights reserved. </footer>--%>
        <!-- /#page-content-wrapper -->
    </div>
    <!-- Modal to enter the credentials-->
    <div class="modal" id="mysecurityModal" data-backdrop="static" data-keyboard="false">
        <EnterPwd:EnterPassword runat="server" ID="EnterPassword" />
    </div>
    <%--This Modal is for updating/Inserting the passwords in the table SFD41000 --%>
    <div class="modal" id="mysetPwdModal" data-backdrop="static" data-keyboard="false">
        <SetPwds:SetPasswords runat="server" ID="SetPasswords" />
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

    <script type="text/javascript" src="<%= Page.ResolveUrl("~/js/jquery.min.js")%>"></script>

    <script type="text/javascript">        window.jQuery || document.write('<script src="<%= Page.ResolveUrl("~/js/jquery.min.js")%>"><\/script>')</script>

    <script type="text/javascript" src="<%= Page.ResolveUrl("~/js/bootstrap.min.js")%>"></script>

    <script type="text/javascript" src="<%= Page.ResolveUrl("~/js/menu.js")%>"></script>

    <!-- IE10 viewport hack for Surface/desktop Windows 8 bug -->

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
