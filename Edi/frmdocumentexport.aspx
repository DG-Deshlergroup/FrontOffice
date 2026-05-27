<%@ Reference Control="~/usercontrol/banner.ascx" %>
<%@ Page language="c#" Inherits="FrontOffice.Edi.frmdocumentexport" CodeFile="frmdocumentexport.aspx.cs" %>
<%@ Register TagPrefix="ami" Namespace="AMI.Parts" Assembly="AMI.Parts" %>
<%@ Register TagPrefix="myControl" TagName="Menu" Src="../UserControl/Menu.ascx" %>
<%@ Register TagPrefix="myControl" TagName="Banner" Src="../UserControl/Banner.ascx" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN" >
<HTML>
	<HEAD>
		<title>Document Export</title>
		<meta name="vs_targetSchema" content="http://schemas.microsoft.com/intellisense/ie5">
		<link rel="stylesheet" href="<%= Page.ResolveUrl("~/style/form.css") %>" type="text/css" />
	</HEAD>
	<body bgColor="#f2f2e6">
		<form method="post" runat="server">
			<TABLE class="formpage" cellSpacing="0" cellPadding="0">
				<TR>
					<TD class="ban" colSpan="2" style="BACKGROUND-POSITION-Y: bottom; BACKGROUND-IMAGE: url(http://localhost/FrontOffice/images/bgrndban.gif); BACKGROUND-REPEAT: repeat-x">&nbsp;<mycontrol:banner id="banner" runat="server" HeaderName="Export EDI Documents"></mycontrol:banner></TD>
				</TR>
				<TR>
					<TD class="nav" id="nav" runat="server" style="BACKGROUND-POSITION-X: right; BACKGROUND-IMAGE: url(http://localhost/FrontOffice/images/bgrndnav.gif); BACKGROUND-REPEAT: repeat-y">&nbsp;<mycontrol:menu id="menu" runat="server" XmlMenuFile="../UserControl/Menu.xml"></mycontrol:menu></TD>
					<TD>
						<TABLE class="mainformborder" id="tblMain" style="LEFT: 197px; WIDTH: 696px; POSITION: absolute; TOP: 65px; HEIGHT: 326px"
							height="326" cellSpacing="0" cellPadding="0" width="696" border="2" runat="server">
							<TR>
								<TD style="WIDTH: 677px; HEIGHT: 43px" vAlign="middle" align="center" colSpan="3">
									<TABLE id="tblImages" style="WIDTH: 725px; HEIGHT: 30px" cellSpacing="1" cellPadding="1"
										width="725" border="0">
										<TR>
											<TD bgColor="lightsteelblue"><asp:imagebutton id="btnProcess" runat="server" CssClass="buttons" BackColor="LightSteelBlue" BorderStyle="Outset"
													BorderWidth="1px" ImageAlign="Baseline" ImageUrl="../images/btnProcess.gif"></asp:imagebutton><asp:imagebutton id="btnClear" runat="server" CssClass="buttons" BackColor="LightSteelBlue" BorderStyle="Outset"
													BorderWidth="1px" ImageAlign="Baseline" ImageUrl="../images/btnClear.gif"></asp:imagebutton><asp:imagebutton id="btnBack" runat="server" CssClass="buttons" BackColor="LightSteelBlue" BorderStyle="Outset"
													BorderWidth="1px" ImageAlign="Baseline" ImageUrl="../images/btnBackLink.gif"></asp:imagebutton></TD>
										</TR>
									</TABLE>
								</TD>
							</TR>
							<TR>
								<TD style="WIDTH: 648px; HEIGHT: 37px" vAlign="middle" align="center" colSpan="1"><asp:label id="lblTp" runat="server" Font-Bold="True" Width="112px">Trading Partner:</asp:label><asp:dropdownlist id="TpId" runat="server" CssClass="textbox" Width="114px" AutoPostBack="True"></asp:dropdownlist></TD>
								<TD style="WIDTH: 677px; HEIGHT: 37px" vAlign="middle" align="center"><asp:label id="lblTransType" runat="server" Font-Bold="True" Width="125px">Transaction Type:</asp:label><asp:dropdownlist id="TransType" runat="server" CssClass="textbox" Width="93px"></asp:dropdownlist>&nbsp;&nbsp;
								</TD>
							</TR>
							<TR>
								<TD style="WIDTH: 587px; HEIGHT: 264px" vAlign="middle" align="center" colSpan="2"></TD>
							</TR>
						</TABLE>
					</TD>
				</TR>
			</TABLE>
		</form>
	</body>
</HTML>
