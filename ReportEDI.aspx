<%@ Page Language="C#" CodeFile="ReportEDI.aspx.cs" Inherits="FrontOffice.Edi.ReportEDI" %>
<%@ Reference Control="~/usercontrol/banner.ascx" %>
<%@ Register TagPrefix="myControl" TagName="Banner" Src="~/UserControl/Banner.ascx" %>
<%@ Register TagPrefix="myControl" TagName="Menu" Src="~/UserControl/Menu.ascx" %>
<%@ Register TagPrefix="ami" Namespace="AMI.Parts" Assembly="AMI.Parts" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
	<head>
		<title>Honda MPL - Reports</title>
		<meta content="Microsoft Visual Studio .NET 7.1" name="GENERATOR" />
		<meta content="C#" name="CODE_LANGUAGE"/>
		<meta content="JavaScript" name="vs_defaultClientScript"/>
		<meta content="http://schemas.microsoft.com/intellisense/ie5" name="vs_targetSchema"/>
		<link href="../style/form.css" type="text/css" rel="stylesheet"/>
		<script type="text/javascript" language="javascript">
<!--
	function PrintMplReport()
	{
		v1 = window.showModalDialog("Edi/HondaWebMPL.aspx", "", "dialogHeight:600px;dialogWidth:800px;dialogTop:100px;dialogLeft:50px;edge:Raised;center:Yes;status:no;resizable:yes;help:no;scroll:no;");
	}
	
//-->
		</script>
    </head>	
	<body bgcolor="#f2f2e6">
		<form id="Form1" method="post" runat="server">
			<table class="formpage" cellspacing="0" cellpadding="0">
				<tr>
					<td class="ban" style="background-position: bottom; BACKGROUND-IMAGE: url(http://localhost/FrontOffice/images/bgrndban.gif); BACKGROUND-REPEAT: repeat-x"
						colspan="2">&nbsp;<mycontrol:banner id="banner" runat="server" HeaderName="Shop Floor - Reports"></mycontrol:banner></td>
				</tr>
				<tr>
					<td class="nav" id="nav" style="background-position: right; BACKGROUND-IMAGE: url(http://localhost/FrontOffice/images/bgrndnav.gif); BACKGROUND-REPEAT: repeat-y"
						runat="server">&nbsp;<mycontrol:menu id="menu" runat="server" XmlMenuFile="UserControl/Menu.xml"></mycontrol:menu></td>
					<td>
						<table id="tab" style="LEFT: 197px; POSITION: absolute; TOP: 65px" cellspacing="0" cellpadding="0"
							border="0" runat="server">
							<tr>
								<td><asp:button id="btnReports" runat="server" Text="Reports" CausesValidation="False" CssClass="tabbuttonselect"></asp:button></td>   
										
							</tr>
						</table>
						
						<table class="mainformborder" id="tblMain" style="LEFT: 197px; WIDTH: 741px; POSITION: absolute; TOP: 88px; HEIGHT: 522px"
							cellspacing="0" cellpadding="0" border="0" runat="server">
							<tr>
								<td colspan="5"></td>
							</tr>
							<tr>
								<td valign="top" colspan="2" height="100%">
									<table id="Table1" cellspacing="0" cellpadding="0" width="100%" border="0">
										<tr>
											<td style="PADDING-RIGHT: 1px; PADDING-LEFT: 3px; PADDING-TOP: 2px" valign="middle"
												colspan="5" height="1">
												<div class="tabwc-one" style="WIDTH: 160px"><span onmouseover="javascript:this.style.color='#E62018'" style="WIDTH: 101%; HEIGHT: 22px"
														onclick="PrintMplReport()" onmouseout="javascript:this.style.color='midnightblue'">HONDA MPL REPORT</span>
												</div>
											</td>
										</tr>
										<tr>
											<td width="100%" colspan="5" height="100%">&nbsp;</td>
										</tr>
									</table>
								</td>
							</tr>
						</table>
					</td>
				</tr>
			</table>
		</form>
	</body>
</html>
