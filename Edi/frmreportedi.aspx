<%@ Page Language="C#" CodeFile="frmreportedi.aspx.cs" Inherits="FrontOffice.Edi.frmreportedi" %>

<%@ Reference Control="~/usercontrol/banner.ascx" %>
<%@ Register TagPrefix="myControl" TagName="Banner" Src="~/UserControl/Banner.ascx" %>
<%@ Register TagPrefix="myControl" TagName="Menu" Src="~/UserControl/Menu.ascx" %>
<%@ Register TagPrefix="ami" Namespace="AMI.Parts" Assembly="AMI.Parts" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head>
    <title>Front Office - Reports</title>
    <meta content="Microsoft Visual Studio .NET 7.1" name="GENERATOR" />
    <meta content="C#" name="CODE_LANGUAGE" />
    <meta content="JavaScript" name="vs_defaultClientScript" />
    <meta content="http://schemas.microsoft.com/intellisense/ie5" name="vs_targetSchema" />
    <link rel="stylesheet" href="<%= Page.ResolveUrl("~/style/form.css") %>" type="text/css" />

    <script type="text/javascript" language="javascript">

        function PrintMplReport() {
            v1 = window.showModalDialog("frmhondawebmpl.aspx", "", "dialogHeight:600px;dialogWidth:800px;dialogTop:100px;dialogLeft:50px;edge:Raised;center:Yes;status:no;resizable:yes;help:no;scroll:no;");
        }
	
    </script>

</head>
<body bgcolor="#f2f2e6">
    <form id="Form1" method="post" runat="server">
    <table class="formpage" cellspacing="0" cellpadding="0">
        <tr>
            <td class="ban" style="background-position: bottom; background-image: url(http://localhost/FrontOffice/images/bgrndban.gif);
                background-repeat: repeat-x" colspan="2">
                &nbsp;<myControl:Banner ID="banner" runat="server" HeaderName="Front Office - Reports">
                </myControl:Banner>
            </td>
        </tr>
        <tr>
            <td class="nav" id="nav" style="background-position: right; background-image: url(http://localhost/FrontOffice/images/bgrndnav.gif);
                background-repeat: repeat-y" runat="server">
                &nbsp;<myControl:Menu ID="menu" runat="server" XmlMenuFile="/UserControl/Menu.xml">
                </myControl:Menu>
            </td>
            <td>
                <table id="tab" style="left: 197px; position: absolute; top: 65px" cellspacing="0"
                    cellpadding="0" border="0" runat="server">
                    <tr>
                        <td>
                            <asp:Button ID="btnReports" runat="server" Text="Reports" CausesValidation="False"
                                CssClass="tabbuttonselect"></asp:Button>
                        </td>
                    </tr>
                </table>
                <table class="mainformborder" id="tblMain" style="left: 197px; width: 741px; position: absolute;
                    top: 88px; height: 522px" cellspacing="0" cellpadding="0" border="0" runat="server">
                    <tr>
                        <td colspan="5">
                        </td>
                    </tr>
                    <tr>
                        <td valign="top" colspan="2" height="100%">
                            <table id="Table1" cellspacing="0" cellpadding="0" width="100%" border="0">
                                <tr>
                                    <td style="padding-right: 1px; padding-left: 3px; padding-top: 2px" valign="middle"
                                        colspan="5" height="1">
                                        <div class="tabwc-one" style="width: 160px">
                                            <span onmouseover="javascript:this.style.color='#E62018'" style="width: 101%; height: 22px"
                                                onclick="PrintMplReport()" onmouseout="javascript:this.style.color='midnightblue'">
                                                HONDA MPL REPORT</span>
                                        </div>
                                    </td>
                                </tr>
                                <tr>
                                    <td width="100%" colspan="5" height="100%">
                                        &nbsp;
                                    </td>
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
