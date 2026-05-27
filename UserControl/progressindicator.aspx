<%@ Page language="c#" Inherits="FrontOffice.UserControl.ProgressIndicator" CodeFile="ProgressIndicator.aspx.cs" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN" >
<HTML>
	<HEAD>
		<title>Progress Indicator</title>
		<meta name="GENERATOR" Content="Microsoft Visual Studio .NET 7.1">
		<meta name="CODE_LANGUAGE" Content="C#">
		<meta name="vs_defaultClientScript" content="JavaScript">
		<meta name="vs_targetSchema" content="http://schemas.microsoft.com/intellisense/ie5">
		<script language="javascript">
	   
		var iLoopCounter = 1;
		var iMaxLoop = 5;
		var iIntervalId;
		var m1;
		
		function BeginPageLoad() {
			location.href = "<%= Request.QueryString["Page"]%>";
			m1 = "<%= Request.QueryString["m1"]%>";
			if(m1 != null && m1 != "")
				Message1.innerText = m1;
			iIntervalId = window.setInterval("iLoopCounter=UpdateProgress(iLoopCounter, iMaxLoop)", 500);
		}
	
		function EndPageLoad() {
			window.clearInterval(iIntervalId);
			Progress.innerText = "Page Loaded -- Not Transferring";
		}
	
		function UpdateProgress(iCurrentLoopCounter, iMaximumLoops) {
		
			iCurrentLoopCounter += 1;
			
			if (iCurrentLoopCounter <= iMaximumLoops) {
				Progress.innerText += ".";
				return iCurrentLoopCounter;
			}
			else {
				Progress.innerText = "";
				return 1;
			}
		}
		</script>
	</HEAD>
	<body onload="BeginPageLoad()" onunload="EndPageLoad()" bgColor="#fff">
		<form id="Form1" method="post" runat="server">
			<table border="0" cellpadding="0" cellspacing="0" width="99%" height="99%" align="center"
				valign="middle">
				<tr>
					<td align="center" valign="bottom"><IMG alt="" src="../images/clock1.gif" height="25" width="25">
					</td>
				</tr>
				<tr>
					<td align="center" valign="top"><font size="4" style="FONT-WEIGHT: normal; COLOR: #056DB5; FONT-FAMILY: Arial">
							<span id="Message1">Loading</span><span id="Message2">&nbsp;-- Please Wait</span>
							<span id="Progress" style="FONT-SIZE: 26pt; WIDTH: 40px; TEXT-ALIGN: left"></span>
						</font>
					</td>
				</tr>
			</table>
		</form>
	</body>
</HTML>
