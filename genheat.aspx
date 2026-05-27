<%@ Page Language="C#" AutoEventWireup="true" CodeFile="genheat.aspx.cs" Inherits="genheat" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Generate Heat Codes</title>
    <link href="style/form.css" rel="stylesheet" type="text/css" />
</head>
<body>
    <form id="form1" runat="server">
    <table id="tblMain" runat="server" cellpadding="0" cellspacing="0" height="430" width="100%">
							<tr>
								<td valign="top" colspan="2" height="100%" style="padding-right: 2px; padding-left: 1px; padding-top: 2px">
                                    &nbsp;<asp:Label ID="Label1" runat="server" Text="Next Sequential Heat Code:" Width="183px" CssClass="labels" Font-Size="11pt"></asp:Label>
    <asp:TextBox ID="NextHeat" runat="server" MaxLength="3" 
        Width="36px" Height="18px"></asp:TextBox>
                                    <asp:Button ID="btnGenerate" runat="server"
            OnClick="Button1_Click" Text="Generate" />&nbsp;
    <asp:Label ID="lblStatus" runat="server" CssClass="labels" ForeColor="DarkSlateBlue" EnableViewState="False"></asp:Label></td>
							</tr>
						</table>
    </form>
</body>
</html>
