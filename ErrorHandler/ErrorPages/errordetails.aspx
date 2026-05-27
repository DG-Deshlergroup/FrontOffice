<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="errordetails.aspx.cs" Inherits="ErrorLogHandling.ErrorHandler.ErrorPages.errordetails" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml" style="background-color:White;">
<head id="Head1" runat="server">
    <meta charset="utf-8" />
    <meta http-equiv="X-UA-Compatible" content="IE=edge" />
    <link href="<%= Page.ResolveUrl("~/ErrorHandler/images/errorlogo.ico") %>" rel="shortcut icon"/>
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
    <div id="topDiv" class="top-header top-header-new" runat="server">
        <div class="error-header-left">
            <div class="container-fluid">
                <div class="col-lg-9">
                    <span class="arrow"></span>
                    <h3 class="page-header">
                        Error Log Details :<asp:Label ID="lblMessage" runat="server"></asp:Label></h3>
                </div>
                <div class="col-lg-3 btn-error-log">
                    <a href="javascript:void(0)" onclick="window.history.back();">
                        <i class="fa fa-undo"></i>&nbsp;&nbsp;BACK</a>
                </div>
            </div>
        </div>
    </div>
    <div class="container-fluid error-details-list">
        <div class="row">
            <div class="col-md-12">
                <div class="error-details">
                    <p id="completeError" runat="server">
                    </p>
                </div>
            </div>
        </div>
    </div>
    </form>
</body>
</html>
