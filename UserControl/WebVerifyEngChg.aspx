<%@ Page Language="C#" CodeFile="WebVerifyEngChg.aspx.cs" Inherits="FrontOffice.UserControl.WebVerifyEngChg" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN" > 
<HTML>
	<HEAD>
		<TITLE>Verify Engineering Change</TITLE>
		<META http-equiv="Content-Type" content="text/html; charset=windows-1252">
		<meta content="http://schemas.microsoft.com/intellisense/ie5" name="vs_targetSchema">
	</HEAD>
	<frameset style="MARGIN: 0px" frameborder="0" framespacing="0" rows="100" cols="100">
		<frame name="main" src="VerifyEngChg.aspx?Sn=<%= Request.QueryString["Sn"] %>" frameBorder="no" marginWidth="0" marginHeight="0" style="MARGIN: 0px">
	</frameset>
</HTML>
