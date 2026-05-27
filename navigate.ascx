<%@ Control Language="c#" Inherits="FrontOffice.UserControls.navigate" CodeFile="navigate.ascx.cs" %>
<TABLE id="tblNav" cellSpacing="1" borderColorDark="#3979a5" cellPadding="1" border="0" runat="server">
	<TR>
		<TD>
			<asp:imagebutton id="btnFirst" runat="server" CausesValidation="false" ImageUrl="../images/leftlastarr.gif" BorderStyle="Outset" BorderWidth="1px" BackColor="#3979A5"></asp:imagebutton></TD>
		<TD>
			<asp:imagebutton id="btnPrevious" runat="server" CausesValidation="false" ImageUrl="../images/leftarr.gif" BorderStyle="Outset" BorderWidth="1px" BackColor="#3979A5"></asp:imagebutton></TD>
		<TD>
			<asp:imagebutton id="btnNext" runat="server" CausesValidation="false" ImageUrl="../images/rightarr.gif" BorderStyle="Outset" BorderWidth="1px" BackColor="#3979A5"></asp:imagebutton></TD>
		<TD>
			<asp:imagebutton id="btnLast" runat="server" CausesValidation="false" ImageUrl="../images/rightlastarr.gif" BorderStyle="Outset" BorderWidth="1px" BackColor="#3979A5"></asp:imagebutton></TD>
	</TR>
</TABLE>
