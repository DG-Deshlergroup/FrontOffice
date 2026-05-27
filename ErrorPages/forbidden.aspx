<%@ Reference Control="~/usercontrol/banner.ascx" %>
<%@ Register TagPrefix="myControl" TagName="Banner" Src="../UserControl/Banner.ascx" %>
<%@ Register TagPrefix="myControl" TagName="Menu" Src="../UserControl/Menu.ascx" %>
<%@ Page language="c#" Inherits="FrontOffice.ErrorPages.Forbidden" CodeFile="Forbidden.aspx.cs" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN" >
<HTML>
	<HEAD>
		<title>Page Forbidden</title>
		<meta content="Microsoft Visual Studio 7.0" name="GENERATOR">
		<meta content="C#" name="CODE_LANGUAGE">
		<meta content="JavaScript" name="vs_defaultClientScript">
		<meta content="http://schemas.microsoft.com/intellisense/ie5" name="vs_targetSchema">
		<LINK href="../style/form.css" type="text/css" rel="stylesheet">
	</HEAD>
	<body bgColor="#f2f2e6">
		<form method="post" runat="server">
			<TABLE class="formpage" cellSpacing="0" cellPadding="0">
				<TBODY>
					<TR>
						<TD class="ban" style="BACKGROUND-POSITION-Y: bottom; BACKGROUND-IMAGE: url(http://localhost/FrontOffice/images/bgrndban.gif); BACKGROUND-REPEAT: repeat-x"
							colSpan="2">&nbsp;<mycontrol:banner id="banner" runat="server" HeaderName="Page Forbidden"></mycontrol:banner></TD>
					</TR>
					<TR>
						<TD class="nav" id="nav" style="BACKGROUND-POSITION-X: right; BACKGROUND-IMAGE: url(http://localhost/FrontOffice/images/bgrndnav.gif); BACKGROUND-REPEAT: repeat-y"
							runat="server">&nbsp;<mycontrol:menu id="menu" runat="server" XmlMenuFile="../UserControl/Menu.xml"></mycontrol:menu></TD>
						<TD>
							<TABLE id="tblMain" style="MARGIN-TOP: 10px; Z-INDEX: 101; LEFT: 197px; MARGIN-LEFT: 16px; POSITION: absolute; TOP: 65px; HEIGHT: 300px"
								cellSpacing="0" cellPadding="0" border="0" runat="server">
								<TBODY>
									<tr>
										<td colSpan="4">
											<h1 style="COLOR: #004e93">Page Forbidden</h1>
										</td>
									</tr>
									<TR>
										<TD style="COLOR: #004e93" vAlign="top" colSpan="4" height="100%">Sorry&nbsp;this 
											page is forbidden, and we cannot fulfill your request.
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
