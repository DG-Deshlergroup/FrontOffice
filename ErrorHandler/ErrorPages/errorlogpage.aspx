<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="errorlogpage.aspx.cs" Inherits="ErrorLogHandling.ErrorHandler.ErrorPages.errorlogpage" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml" style="background-color:White;">
<head id="Head1" runat="server">
    <meta charset="utf-8" />
    <meta http-equiv="X-UA-Compatible" content="IE=edge" />
    <link href="<%= Page.ResolveUrl("~/ErrorHandler/images/errorlogo.ico") %>" rel="shortcut icon" />
    <title>ErroLogHandling -Log Page</title>
    <!-- Tell the browser to be responsive to screen width -->
    <meta content="width=device-width, initial-scale=1, maximum-scale=1, user-scalable=no"
        name="viewport" />
    <!-- Bootstrap 3.3.5 -->
    <link rel="stylesheet" href="<%= Page.ResolveUrl("~/Errorhandler/css/bootstrap.css") %>"
        type="text/css" />
    <!-- Font Awesome -->
    <link rel="stylesheet" href="https://maxcdn.bootstrapcdn.com/font-awesome/4.4.0/css/font-awesome.css" />
    <!-- Ionicons -->
    <!-- Theme style -->
    <link rel="stylesheet" href="<%= Page.ResolveUrl("~/Errorhandler/css/errorloghandling.css") %>"
        type="text/css" />
    <link rel="stylesheet" href="<%= Page.ResolveUrl("~/Errorhandler/css/bootstrap-datepicker.css") %>"
        type="text/css" />

    <script type="text/javascript" src="<%= Page.ResolveUrl("~/Errorhandler/js/jquery-1.11.0.min.js")%>"></script>

    <!-- HTML5 Shim and Respond.js IE8 support of HTML5 elements and media queries -->
    <!-- WARNING: Respond.js doesn't work if you view the page via file:// -->
    <!--[if lt IE 9]>
        <script src="https://oss.maxcdn.com/html5shiv/3.7.3/html5shiv.min.js"></script>
        <script src="https://oss.maxcdn.com/respond/1.4.2/respond.min.js"></script>
    <![endif]-->
</head>
<body style="background-color:White;">
    <form id="form1" runat="server">
    <div id="topDiv" class="top-header" runat="server" visible="false">
        <div class="error-header-left">
            <div class="container-fluid">
                <div class="col-lg-9">
                    <span class="arrow"></span>
                    <h3 class="page-header">
                        Error Log List</h3>
                </div>
                <div class="col-lg-3 btn-error-log">
                    <a id="lnkBack" href="javascript:void(0)"><i class="fa fa-undo"></i>&nbsp;&nbsp;BACK</a>
                    <button id="btnReset" type="button" runat="server" class="btn-btn btn-reset" onserverclick="btnReset_click"
                        causesvalidation="false">
                        <i class="fa fa-refresh" aria-hidden="true"></i>&nbsp;&nbsp;Reset</button>
                </div>
            </div>
        </div>
        <div class="container-fluid">
            <div class="row">
                <div class="grid_outer">
                    <div class="col-xs-12 col-md-5">
                        <div class="col-sm-6">
                            <div class="form-group">
                                <div>
                                    <label class="col-sm-4 lbl-fromdate" for="fromdate">
                                        From Date</label>
                                </div>
                                <div class="input-group date col-sm-8">
                                    <div class="input-group-addon">
                                        <i class="fa fa-calendar"></i>
                                    </div>
                                    <asp:TextBox ID="txtFromDate" runat="server" CssClass="form-control date-picker"
                                        placeholder="MM/DD/YYYY" MaxLength="10" onkeypress="return false;" autocomplete="off"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidatorFromDate" runat="server" Display="Dynamic"
                                        ControlToValidate="txtFromDate" Style="position: absolute;">*</asp:RequiredFieldValidator>
                                </div>
                            </div>
                        </div>
                        <div class="col-sm-6">
                            <div class="form-group">
                                <div>
                                    <label class="col-sm-4" for="todate">
                                        To Date</label>
                                </div>
                                <div class="input-group date col-sm-8">
                                    <div class="input-group-addon">
                                        <i class="fa fa-calendar"></i>
                                    </div>
                                    <asp:TextBox ID="txtToDate" runat="server" CssClass="form-control date-picker" placeholder="MM/DD/YYYY"
                                        autocomplete="off" MaxLength="10" onkeypress="return false;"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidatorToDate" runat="server" ControlToValidate="txtToDate"
                                        Display="Dynamic" Style="position: absolute;">*</asp:RequiredFieldValidator>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="col-xs-12 col-md-7">
                        <div class="form-inline box">
                            <div class="form-group mar-right">
                                <button id="btnExportExcel" type="button" runat="server" class="btn-btn btn-export-excel"
                                    onserverclick="btnExportExcel_click" visible="false">
                                    <i class="fa fa-file-excel-o" aria-hidden="true"></i>&nbsp;&nbsp;Export To Excel</button>
                                <label for="errortype">
                                    Select error type</label>
                                <asp:DropDownList ID="ddlErrorType" runat="server" CssClass="form-control">
                                    <asp:ListItem Value="Error">Error</asp:ListItem>
                                    <asp:ListItem Value="Host">Host</asp:ListItem>
                                    <asp:ListItem Value="Type">Type</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="form-group mar-right">
                                <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtSearch"
                                    Display="Dynamic">*</asp:RequiredFieldValidator>
                            </div>
                            <button id="btnSearch" type="button" class="btn-btn" runat="server" onserverclick="btnSearch_click">
                                <i class="fa fa-search"></i>
                            </button>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <div class="container-fluid error-details-list">
        <div class="row">
            <div id="maindiv" class="col-md-12" runat="server" visible="false">
                <asp:DataGrid ID="dgLogError" runat="server" CellPadding="3" CssClass="error-tbl"
                    AutoGenerateColumns="False" AllowPaging="true" PageSize="10" OnPageIndexChanged="dgLogError_PageIndexChanged"
                    AllowSorting="true" OnSortCommand="dgLogError_SortCommand">
                    <HeaderStyle CssClass="head"></HeaderStyle>
                    <Columns>
                        <asp:TemplateColumn HeaderText="Resolved">
                            <ItemTemplate>
                                <asp:LinkButton ID="lnkbtnResolved" runat="server" OnCommand="lnkbtnResolved_Click"
                                    CommandArgument='<%# DataBinder.Eval(Container, "DataItem.ErrorId") %>' CausesValidation="false"><i class="fa fa-check" aria-hidden="true"></i>&nbsp;Resolved</asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn HeaderText="Application" SortExpression="Application">
                            <ItemTemplate>
                                <asp:Label ID="lblApplication" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.Application") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn HeaderText="Host" SortExpression="Host">
                            <ItemTemplate>
                                <asp:Label ID="lblHost" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.Host") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn HeaderText="Type" SortExpression="Type">
                            <ItemTemplate>
                                <asp:Label ID="lblType" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.Type") %>'>
                                </asp:Label>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn HeaderText="Error" SortExpression="Message">
                            <ItemTemplate>
                                <asp:Label ID="lblError" CssClass="control-label" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.Message") %>'>
                                </asp:Label>
                                <asp:LinkButton ID="lnkbtnShowFullError" runat="server" OnCommand="lnkbtnShowFullError_Click"
                                    CommandArgument='<%# DataBinder.Eval(Container, "DataItem.ErrorId") %>' CausesValidation="false">Details</asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn HeaderText="User" SortExpression="User">
                            <ItemTemplate>
                                <asp:Label ID="lblUser" CssClass="control-label" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.User") %>'>
                                </asp:Label>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn HeaderText="Date" SortExpression="Date">
                            <ItemTemplate>
                                <asp:Label ID="lblDate" runat="server" CssClass="control-label" Text='<%# DataBinder.Eval(Container, "DataItem.Date") %>'>
                                </asp:Label>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn HeaderText="Time" SortExpression="Time">
                            <ItemTemplate>
                                <asp:Label ID="lblTime" runat="server" CssClass="control-label" Text='<%# DataBinder.Eval(Container, "DataItem.Time") %>'>
                                </asp:Label>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                    </Columns>
                    <PagerStyle HorizontalAlign="Right" CssClass="paging" Mode="NumericPages" />
                </asp:DataGrid>
            </div>
            <div id="Div2" class="no-record-msg">
                <asp:Label ID="lblNoRecord" runat="server"></asp:Label>
            </div>
        </div>
    </div>
    <!-- Modal to enter the credentials-->
    <div class="modal" id="mysecurityModal" data-backdrop="static" data-keyboard="false">
        <div class="modal-dialog modal-sm">
            <div class="modal-content">
                <div class="modal-header">
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span></button>
                    <h4 class="modal-title">
                        Password Details
                    </h4>
                </div>
                <div class="modal-body">
                    <div class="form-group">
                        <label class="form-label" for="password">
                            Enter Password</label>
                        <asp:TextBox ID="txtPwd" runat="server" placeholder="Password" CssClass="form-control pwd-txt"
                            TextMode="Password"></asp:TextBox>
                    </div>
                    <div>
                        <asp:Button ID="btnTestPwd" runat="server" Text="OK" CssClass="btn btn-success" OnClientClick="return ValidatePwd()"
                            OnClick="btnTestPwd_Click" />
                        <button type="button" class="btn btn-danger" data-dismiss="modal">
                            Cancel</button>
                    </div>
                </div>
                <div class="modal-footer">
                    <p class="errormsg" style="color: Red;">
                    </p>
                </div>
            </div>
        </div>
    </div>

    <script type="text/javascript" src="<%= Page.ResolveUrl("~/Errorhandler/js/bootstrap.js")%>"></script>

    <script type="text/javascript" src="<%= Page.ResolveUrl("~/Errorhandler/js/bootstrap-datepicker.js")%>"></script>

    <script type="text/javascript">
        $(document).ready(function() {
            $('.pwd-txt').focus();
        });

        $('.pwd-txt').keydown(function(e) {
            if (e.keyCode == 13) {
                e.preventDefault();
                if ($(this).val() == "") {
                    $("#mysecurityModal").modal("show");
                    $(".modal-footer").html("<p style='color:Red;'>Password field can't be empty</p>");
                    e.preventDefault();
                }
                else {
                    $("#btnTestPwd")[0].click();

                }
            }
        });

        function DisplayModalPopup(val) {
            if (val == "1") {
                $("#mysecurityModal").modal("show");
            }
            else {
                $("#mysecurityModal").modal("show");
                $(".modal-footer").html("<p style='color:Red;'>Please enter the correct password</p>");
            }
        }

        function ValidatePwd() {
            if ($("#txtPwd").val() == "") {
                $("#mysecurityModal").modal("show");
                $(".modal-footer").html("<p style='color:Red;'>Password field can't be empty</p>");
                return false;
            }
            else
                return true;
        }

        //TODO: To remove the displayed error if user starts typing in field
        $(".pwd-txt").keyup(function(e) {
            if (e.keyCode != 13) {
                $("#mysecurityModal .modal-footer").html("");
            }
        });

        $('.date-picker').datepicker({
            autoclose: true,
            format: "m/d/yyyy"
        });

        //TODO: To resolve the issue when selecting the day(date) that already is selected, the field is populated with empty value.
        $('.date-picker').on('show', function(e) {
            if (e.date) {
                $(this).data('stickyDate', e.date);
            }
            else {
                $(this).data('stickyDate', null);
            }
        });

        $('.date-picker').on('hide', function(e) {
            var stickyDate = $(this).data('stickyDate');

            if (!e.date && stickyDate) {
                $(this).datepicker('setDate', stickyDate);
                $(this).data('stickyDate', null);
            }
        });

        $('#txtSearch').keydown(function(e) {
            if (e.keyCode == 13) {
                e.preventDefault();
                if ($(this).val() == "") {
                    e.preventDefault();
                }
                else {
                    $("#btnSearch")[0].click();

                }
            }
        });

        $("#lnkBack").click(function(e) {
            e.preventDefault();
            location.href = "home";
        })
    </script>

    </form>
</body>
</html>
