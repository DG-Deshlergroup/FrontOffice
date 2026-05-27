<%@ Page language="c#" Inherits="FrontOffice.Edi.frmcustheatnumreport" CodeFile="frmcustheatnumreport.aspx.cs" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN" >
<HTML>
	<HEAD runat="server">
		<title>Customer Heat Number Report</title>
		<meta content="http://schemas.microsoft.com/intellisense/ie5" name="vs_targetSchema">
		<link rel="stylesheet" href="<%= Page.ResolveUrl("~/style/form.css") %>" type="text/css" />
	    <style type="text/css">
            .style1
            {
                height: 140px;
            }
            #Table1
            {
                height: 265px;
            }
            #Form1
            {
                height: 317px;
            }
            .style11
            {
                width: 230px;
                height: 29px;
            }
            .style16
            {
                width: 230px;
                height: 21px;
            }
            .style17
            {
                height: 120px;
            }
            .style37
            {
                width: 289px;
                height: 29px;
            }
            .style38
            {
                width: 289px;
                height: 21px;
            }
            .style39
            {
                width: 264px;
                height: 29px;
            }
            .style40
            {
                width: 264px;
                height: 21px;
            }
            .style41
            {
                height: 40px;
            }
        </style>
	</HEAD>
	<body bgColor="#f2f2e6">
		<form id="Form1" method="post" runat="server">
			<TABLE id="Table1" cellSpacing="0" cellPadding="0" width="100%" border="0">
				<TR>
					<TD class="style1">
						<TABLE id="Table2" style="MARGIN-BOTTOM: 12px; BORDER-BOTTOM: #416789 1px solid; height: 45px;"
							cellSpacing="4" cellPadding="0" width="100%" border="0" runat="server">
							<TR>
								<TD vAlign="top" align="left" width="25%" class="style41">
									<asp:label id="lblRptHdr" runat="server" CssClass="report-header" EnableViewState="False">HEAT NUMBER REPORT</asp:label></TD>
								<TD vAlign="top" align="center" width="25%" class="style41">
									<asp:linkbutton id="LinkButtonBack" runat="server" CssClass="links" CausesValidation="False" onclick="LinkButtonBack_Click">Back</asp:linkbutton></TD>
								<TD vAlign="top" align="center" width="25%" class="style41"></TD>
								<TD vAlign="top" align="right" width="33%" class="style41">
									<asp:panel id="PanelPrint" runat="server" EnableViewState="False" Height="1px" Visible="false">
										<TABLE id="Table3" style="WIDTH: 90px; HEIGHT: 1px" height="1" cellSpacing="0" cellPadding="0"
											border="0">
											<TR>
												<TD style="BORDER-RIGHT: black 1px solid" align="center">
                                                    <A class="labels" id="lnkBack" onmouseover="javascript:this.style.textDecorationUnderline=true"
														style="CURSOR: hand; COLOR: black" onclick="javascript:history.back()" onmouseout="javascript:this.style.textDecorationUnderline=false">Back</A></TD>
												<TD align="center"><A class="labels" id="lnkPrint" onmouseover="javascript:this.style.textDecorationUnderline=true"
														style="CURSOR: hand; COLOR: black" onclick="javascript:print()" onmouseout="javascript:this.style.textDecorationUnderline=false">Print</A>
												</TD>
											</TR>
										</TABLE>
									</asp:panel>
									<asp:linkbutton id="LinkButtonPrintView" runat="server" CssClass="links" onclick="LinkButtonPrintView_Click">Print View</asp:linkbutton></TD>
							</TR>
						</TABLE>
						<TABLE id="Table4" style="MARGIN-BOTTOM: 12px; BORDER-BOTTOM: #416789 1px solid; height: 68px;"
							cellSpacing="4" cellPadding="0" width="100%" border="0" runat="server">
							<TR>
								<TD vAlign="top" align="left" class="style37">
						<asp:label id="lblFromHeat" runat="server" Font-Size="8pt" Font-Bold="True" Width="115px" EnableViewState="False"
							Font-Names="Verdana">From Cust Heat :</asp:label>
						<asp:dropdownlist id="FromHeat" runat="server" Width="100px" AutoPostBack="True" 
                                        CssClass="textbox" onselectedindexchanged="FromHeat_SelectedIndexChanged"></asp:dropdownlist>
						<asp:requiredfieldvalidator id="RequiredFieldValidator1" runat="server" ErrorMessage="*" ControlToValidate="FromHeat"
							InitialValue="-Select One-"></asp:requiredfieldvalidator>
						        </TD>
								<TD vAlign="top" align="left" class="style39">
									<asp:label id="lblToHeat" runat="server" EnableViewState="False" 
                                        Font-Bold="True" Font-Names="Verdana" Font-Size="8pt">To Cust Heat:</asp:label>
                                    <asp:DropDownList ID="ToHeat" runat="server" AutoPostBack="True" 
                                        CssClass="textbox" onselectedindexchanged="ToHeat_SelectedIndexChanged" 
                                        TabIndex="1" Width="100px">
                                    </asp:DropDownList>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" 
                                        ControlToValidate="ToHeat" ErrorMessage="*"></asp:RequiredFieldValidator>
                                  
                                </TD>
								<TD vAlign="bottom" align="left" class="style11">
						            &nbsp;</TD>
							</TR>
							<TR>
								<TD vAlign="top" align="left" class="style38">
						            <asp:Label ID="lblFromHdr" runat="server" CssClass="labels" 
                                        EnableViewState="False" Text="From Heat:" Visible="False" Width="70px"></asp:Label>
						<asp:label id="lblFromHeatPrint" runat="server" CssClass="labels" EnableViewState="False" 
                                        Visible="False"></asp:label>&nbsp;&nbsp;&nbsp;&nbsp;
						</TD>
								<TD vAlign="top" align="left" class="style40">
									<asp:Label ID="lblToHdr" runat="server" CssClass="labels" 
                                        EnableViewState="False" Text="To Heat:" Visible="False" Width="55px"></asp:Label>
						<asp:label id="lblToHeatPrint" runat="server" CssClass="labels" EnableViewState="False" 
                                        Visible="False"></asp:label>
									</TD>
								<TD vAlign="top" align="left" class="style16">
									</TD>
							</TR>
						</TABLE>
						
					</TD>
				</TR>
				<TR>
					<TD width="70%" align="left" class="style17" valign="top">
						<asp:GridView ID="GridView1" runat="server" AllowPaging="True" 
                            BorderColor="Desktop" CellPadding="0" 
                            CssClass="grid" Font-Size="X-Small" 
                            onpageindexchanging="GridView1_PageIndexChanging" PageSize="20" 
                            Width="643px">
                            <RowStyle Height="0px" />
                            <FooterStyle CssClass="foot" />
                            <SelectedRowStyle CssClass="select" />
                            <HeaderStyle CssClass="head" Font-Bold="True" Font-Italic="False" 
                                Wrap="False" />
                            <AlternatingRowStyle CssClass="alter" />
                        </asp:GridView>
                    </TD>
				</TR>
			</TABLE>
			<asp:panel id="Panel1" runat="server" Width="100%" BorderWidth="0px" 
                BorderStyle="None" EnableViewState="False" Height="16px">
            </asp:panel></form>
	</body>
</HTML>


