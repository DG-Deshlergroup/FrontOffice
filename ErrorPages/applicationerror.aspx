<%@ Reference Control="~/usercontrol/banner.ascx" %>
<%@ Page language="c#" Inherits="FrontOffice.ErrorPages.ApplicationError" CodeFile="ApplicationError.aspx.cs" %>
<%@ Register TagPrefix="myControl" TagName="Menu" Src="../UserControl/Menu.ascx" %>
<%@ Register TagPrefix="myControl" TagName="Banner" Src="../UserControl/Banner.ascx" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN" >
<HTML>
	<HEAD>
		<title>Application Error</title>
		<meta name="GENERATOR" Content="Microsoft Visual Studio 7.0">
		<meta name="CODE_LANGUAGE" Content="C#">
		<meta name="vs_defaultClientScript" content="JavaScript">
		<meta name="vs_targetSchema" content="http://schemas.microsoft.com/intellisense/ie5">
		<LINK href="../style/form.css" type="text/css" rel="stylesheet">
	</HEAD>
	<body bgColor="#f2f2e6">
		<form method="post" runat="server">
			<TABLE class="formpage" cellSpacing="0" cellPadding="0">
				<TBODY>
					<TR>
						<TD class="ban" colSpan="2" style="BACKGROUND-POSITION-Y: bottom; BACKGROUND-IMAGE: url(http://localhost/FrontOffice/images/bgrndban.gif); BACKGROUND-REPEAT: repeat-x">&nbsp;<mycontrol:banner id="banner" runat="server" HeaderName="Application Error"></mycontrol:banner></TD>
					</TR>
					<TR>
						<TD class="nav" id="nav" runat="server" style="BACKGROUND-POSITION-X: right; BACKGROUND-IMAGE: url(http://localhost/FrontOffice/images/bgrndnav.gif); BACKGROUND-REPEAT: repeat-y">&nbsp;<mycontrol:menu id="menu" runat="server" XmlMenuFile="../UserControl/Menu.xml"></mycontrol:menu></TD>
						<TD>
							<TABLE id="tblMain" style="MARGIN-TOP: 10px; Z-INDEX: 101; LEFT: 197px; MARGIN-LEFT: 16px; POSITION: absolute; TOP: 65px; HEIGHT: 300px"
								cellSpacing="0" cellPadding="0" border="0" runat="server">
								<TBODY>
									<tr>
										<td colspan="4"><h1 style="COLOR: #004e93">Application Error</h1>
										</td>
									</tr>
									<TR>
										<TD colSpan="4" height="100%" vAlign="top" style="COLOR: #004e93">
											Sorry there is a server application error, and we are unable to process your 
											request.
										</TD>
									</TR>
								</TBODY>
							</TABLE>
						</TD>
					</TR>
				</TBODY>
			</TABLE>
		</form>
	</body>
</HTML>
