<%@ Page language="c#" Inherits="FrontOffice.UserControl.WebReadyToSend" CodeFile="WebReadyToSend.aspx.cs" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN" > 
<HTML>
	<HEAD>
		<TITLE>Ready To Send</TITLE>
		<META http-equiv="Content-Type" content="text/html; charset=windows-1252">
		<meta content="http://schemas.microsoft.com/intellisense/ie5" name="vs_targetSchema">
	</HEAD>
	<frameset style="MARGIN: 0px" frameborder="0" framespacing="0" rows="100" cols="100">
		<frame name="main" src="ReadyToSend.aspx?Sn=<%= Request.QueryString["Sn"]%> &trans=<%= Request.QueryString["trans"]%>" frameBorder="no" marginWidth="0" marginHeight="0" style="MARGIN: 0px">
	</frameset>
</HTML>