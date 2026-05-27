<%@ Page Language="c#" Inherits="FrontOffice.UserControls.WebLookUp" Buffer="False"
    SmartNavigation="False" CodeFile="WebLookUp.aspx.cs" %>

<html>
<head>
    <title>Look Up</title>
    <link rel="icon" href="favicon.ico" />
    <meta http-equiv="Content-Type" content="text/html; charset=windows-1252" />
    <meta content="http://schemas.microsoft.com/intellisense/ie5" name="vs_targetSchema" />
</head>
<%--<frameset style="LEFT: 0px; MARGIN: 0px; WIDTH: 100%; TOP: 0px; HEIGHT: 100%" frameborder=0 framespacing="0" rows="100" cols="100">
		<frame name="main" src="LookUp.aspx?lookUpSql=<%= Request.QueryString["lookUpSql"] %>&lookUpWidth=<%= Request.QueryString["lookUpWidth"] %>" frameBorder=0 marginWidth="0" marginHeight="0" style="LEFT: 0px; MARGIN: 0px; WIDTH: 100%; TOP: 0px; HEIGHT: 100%" scrolling=no >
	</frameset>--%>
<frameset style="left: 0px; margin: 0px; width: 100%; top: 0px; height: 100%" frameborder="0"
    framespacing="0" rows="100" cols="100">
		<frame name="main" src="LookUp.aspx" frameBorder="0" marginWidth="0" marginHeight="0" style="LEFT: 0px; MARGIN: 0px; WIDTH: 100%; TOP: 0px; HEIGHT: 100%" scrolling=no >
	</frameset>
</html>
