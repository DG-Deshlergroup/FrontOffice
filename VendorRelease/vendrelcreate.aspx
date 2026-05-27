<%@ Page language="c#" Inherits="FrontOffice.VendorRelease.VendRelCreate" CodeFile="VendRelCreate.aspx.cs" %>
<%@ Register TagPrefix="myControl" TagName="Banner" Src="../UserControl/Banner.ascx" %>
<%@ Register TagPrefix="myControl" TagName="Menu" Src="../UserControl/Menu.ascx" %>
<%@ Register TagPrefix="ami" Namespace="AMI.Parts" Assembly="AMI.Parts" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN" >
<HTML>
	<HEAD>
		<title>Vendor Release Create</title>
		<meta content="False" name="vs_snapToGrid">
		<meta content="True" name="vs_showGrid">
		<meta content="http://schemas.microsoft.com/intellisense/ie5" name="vs_targetSchema">
		<LINK href="../style/form.css" rel="stylesheet">
		<script language="JavaScript" src="../JScript/NewRowGrid1.js"></script>
	</HEAD>
	<body bgColor="#f2f2e6">
		<form method="post" runat="server">
			<TABLE class="formpage" style="LEFT: 0px; TOP: 0px" cellSpacing="0" cellPadding="0">
				<TR>
					<TD class="ban" style="BACKGROUND-POSITION-Y: bottom; BACKGROUND-IMAGE: url(http://localhost/FrontOffice/images/bgrndban.gif); BACKGROUND-REPEAT: repeat-x"
						colSpan="2">&nbsp;<mycontrol:banner id="banner" runat="server" HeaderName="Vendor Release - Process"></mycontrol:banner></TD>
				</TR>
				<TR>
					<TD class="nav" id="nav" style="BACKGROUND-POSITION-X: right; BACKGROUND-IMAGE: url(http://localhost/FrontOffice/images/bgrndnav.gif); BACKGROUND-REPEAT: repeat-y"
						runat="server">&nbsp;<mycontrol:menu id="menu" runat="server" XmlMenuFile="../UserControl/Menu.xml"></mycontrol:menu></TD>
					<TD>
						<TABLE id="tab" style="LEFT: 197px; POSITION: absolute; TOP: 65px" cellSpacing="0" cellPadding="0"
							border="0" runat="server">
							<TR>
								<TD style="WIDTH: 256px"><asp:button id="btnVrCreate" runat="server" CssClass="tabbuttonselect" CausesValidation="False"
										Text="Create"></asp:button>&nbsp;<asp:button id="btnVrModify" runat="server" CssClass="tabbutton" CausesValidation="False" Text="Maintenance"></asp:button>&nbsp;<asp:button id="btnVrUpdate" runat="server" CssClass="tabbutton" CausesValidation="False" Text="Update"></asp:button>&nbsp;&nbsp;</TD>
							</TR>
						</TABLE>
						<TABLE class="mainformborder" id="tblMain" style="LEFT: 197px; POSITION: absolute; TOP: 88px"
							height="430" cellSpacing="0" cellPadding="0" width="696" border="0" runat="server">
							<TR>
								<TD class="buttonpanel" style="WIDTH: 732px; HEIGHT: 0%" vAlign="top" colSpan="5">
									<TABLE id="tblBtn" cellSpacing="1" cellPadding="1" width="100%" border="0">
										<TR>
											<TD><asp:imagebutton id="btnProcess" runat="server" CssClass="buttons" ImageUrl="../images/btnProcess.gif"
													ImageAlign="Baseline" BackColor="LightSteelBlue" BorderWidth="1px" BorderStyle="Outset"></asp:imagebutton><asp:imagebutton id="btnClear" runat="server" CssClass="buttons" CausesValidation="False" ImageUrl="../images/btnClear.gif"
													ImageAlign="Baseline" BackColor="LightSteelBlue" BorderWidth="1px" BorderStyle="Outset"></asp:imagebutton><asp:imagebutton id="btnDelete" runat="server" CssClass="buttons" ImageUrl="../images/btnDelete.gif"
													ImageAlign="Baseline" BackColor="LightSteelBlue" BorderWidth="1px" BorderStyle="Outset"></asp:imagebutton></TD>
											<TD align="right"><A class="labels" id="lnkPrint" href="../FormReport.aspx?Ts">Print</A>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</TD>
										</TR>
									</TABLE>
									<DIV style="WIDTH: 100%; POSITION: relative; HEIGHT: 93.64%"><asp:label id="lblVendor" style="Z-INDEX: 101; LEFT: 24px; POSITION: absolute; TOP: 24px" runat="server"
											CssClass="labels">Selected Vendors</asp:label><asp:label id="lblPo" style="Z-INDEX: 102; LEFT: 443px; POSITION: absolute; TOP: 24px" runat="server"
											CssClass="labels">Selected Purchase Orders</asp:label><asp:listbox id="lbxVendor" style="Z-INDEX: 103; LEFT: 25px; POSITION: absolute; TOP: 46px" runat="server"
											CssClass="labels" Height="166px" Width="149px" SelectionMode="Multiple"></asp:listbox><asp:listbox id="lbxPo" style="Z-INDEX: 104; LEFT: 444px; POSITION: absolute; TOP: 46px" runat="server"
											CssClass="labels" Height="164px" Width="155px" SelectionMode="Multiple"></asp:listbox>
										<asp:Label id="Label1" style="Z-INDEX: 105; LEFT: 35px; POSITION: absolute; TOP: 242px" runat="server"
											CssClass="labels">Increment to Minimum Buy</asp:Label>
										<asp:Label id="Label2" style="Z-INDEX: 106; LEFT: 69px; POSITION: absolute; TOP: 270px" runat="server"
											CssClass="labels">Release Begin Date</asp:Label>
										<asp:Label id="Label3" style="Z-INDEX: 107; LEFT: 104px; POSITION: absolute; TOP: 299px" runat="server"
											CssClass="labels">Release Date</asp:Label>
										<asp:Label id="Label4" style="Z-INDEX: 108; LEFT: 85px; POSITION: absolute; TOP: 328px" runat="server"
											CssClass="labels">Release Number</asp:Label>
										<asp:RadioButtonList id="RadioButtonList1" style="Z-INDEX: 109; LEFT: 188px; POSITION: absolute; TOP: 234px"
											runat="server" RepeatDirection="Horizontal" Width="93px">
											<asp:ListItem Value="Y">Yes</asp:ListItem>
											<asp:ListItem Value="N">No</asp:ListItem>
										</asp:RadioButtonList>
										<asp:TextBox id="TextBox1" style="Z-INDEX: 110; LEFT: 196px; POSITION: absolute; TOP: 264px"
											runat="server" Width="112px"></asp:TextBox>
										<asp:TextBox id="TextBox2" style="Z-INDEX: 111; LEFT: 197px; POSITION: absolute; TOP: 294px"
											runat="server" Width="111px"></asp:TextBox>
										<asp:TextBox id="TextBox3" style="Z-INDEX: 112; LEFT: 197px; POSITION: absolute; TOP: 323px"
											runat="server" Width="111px"></asp:TextBox></DIV>
								</TD>
							</TR>
						</TABLE>
					</TD>
				</TR>
			</TABLE>
		</form>
	</body>
</HTML>
