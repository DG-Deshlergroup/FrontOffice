<%@ Reference Control="~/usercontrol/banner.ascx" %>

<%@ Page Language="c#" Inherits="FrontOffice.Edi.frmCodemaint" CodeFile="frmCodemaint.aspx.cs" %>

<%@ Register TagPrefix="myControl" TagName="Menu" Src="../UserControl/Menu.ascx" %>
<%@ Register TagPrefix="myControl" TagName="Banner" Src="../UserControl/Banner.ascx" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN" >
<html>
<head>
    <title>Code Maintenance</title>
    <meta name="GENERATOR" content="Microsoft Visual Studio 7.0">
    <meta name="CODE_LANGUAGE" content="C#">
    <meta name="vs_defaultClientScript" content="JavaScript">
    <meta name="vs_targetSchema" content="http://schemas.microsoft.com/intellisense/ie5">
    <link rel="stylesheet" href="<%= Page.ResolveUrl("~/style/form.css") %>" type="text/css" />

    <script type="text/javascript" src="<%= Page.ResolveUrl("~/JScript/NewRowGrid.js")%>"></script>

</head>
<body bgcolor="#f2f2e6">
    <form method="post" runat="server">
    <table class="formpage" cellspacing="0" cellpadding="0">
        <tr>
            <td class="ban" colspan="2" style="background-position-y: bottom; background-image: url(http://localhost/FrontOffice/images/bgrndban.gif);
                background-repeat: repeat-x">
                &nbsp;<myControl:Banner ID="banner" runat="server" HeaderName="EDI - Code Maintenance">
                </myControl:Banner>
            </td>
        </tr>
        <tr>
            <td class="nav" id="nav" runat="server" style="background-position-x: right; background-image: url(http://localhost/FrontOffice/images/bgrndnav.gif);
                background-repeat: repeat-y">
                &nbsp;<myControl:Menu ID="menu" runat="server" XmlMenuFile="../UserControl/Menu.xml">
                </myControl:Menu>
            </td>
            <td>
                <table id="tab" style="left: 197px; position: absolute; top: 65px" cellspacing="0"
                    cellpadding="0" border="0" runat="server">
                    <tr>
                        <td>
                            <asp:Button ID="btnDict" runat="server" Text="Trans. Set" CausesValidation="False"
                                CssClass="tabbutton" OnClick="btnDict_Click"></asp:Button>
                            <asp:Button ID="btnSeg" runat="server" Text="Segment" CausesValidation="False" CssClass="tabbutton"
                                OnClick="btnSeg_Click"></asp:Button>
                            <asp:Button ID="btnElem" runat="server" Text="Element" CausesValidation="False" CssClass="tabbutton"
                                OnClick="btnElem_Click"></asp:Button>
                            <asp:Button ID="btnSubElem" runat="server" CssClass="tabbutton" CausesValidation="False"
                                Text="Sub Element" OnClick="btnSubElem_Click"></asp:Button>
                            <asp:Button ID="btnCode" runat="server" Text="Code" CausesValidation="False" CssClass="tabbuttonselect"
                                OnClick="btnCode_Click"></asp:Button>
                            <asp:Button ID="btnTool" runat="server" Text="Tools" CausesValidation="False" CssClass="tabbutton"
                                OnClick="btnTool_Click"></asp:Button>
                        </td>
                    </tr>
                </table>
                <table class="mainformborder" id="tblMain" style="left: 197px; position: absolute;
                    top: 88px" height="430" cellspacing="0" cellpadding="0" width="696" border="0"
                    runat="server">
                    <tr>
                        <td class="buttonpanel" colspan="5" valign="middle">
                            <table id="tblBtn" cellspacing="1" cellpadding="1" width="100%" border="0">
                                <tr>
                                    <td>
                                        <asp:ImageButton ID="btnSave" runat="server" ImageUrl="../images/btnSave.gif" ImageAlign="Baseline"
                                            BackColor="LightSteelBlue" BorderWidth="1px" BorderStyle="Outset" CssClass="buttons">
                                        </asp:ImageButton><asp:ImageButton ID="btnDelete" runat="server" CausesValidation="False"
                                            ImageUrl="../images/btnDelete.gif" ImageAlign="Baseline" BackColor="LightSteelBlue"
                                            BorderWidth="1px" BorderStyle="Outset" CssClass="buttons"></asp:ImageButton><asp:ImageButton
                                                ID="btnClear" runat="server" CausesValidation="False" ImageUrl="../images/btnClear.gif"
                                                ImageAlign="Baseline" BackColor="LightSteelBlue" BorderWidth="1px" BorderStyle="Outset"
                                                CssClass="buttons"></asp:ImageButton>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td width="20%" height="5" style="height: 5px">
                            <asp:Label ID="lblElemId" runat="server" CssClass="labels" ToolTip="Trans Set Id Lookup"
                                Width="100%"> Elem Id</asp:Label>
                        </td>
                        <td height="5" width="80%" style="height: 5px">
                            <asp:DropDownList ID="ElemId" runat="server" CssClass="textbox" Width="99px" AutoPostBack="True"
                                OnSelectedIndexChanged="ElemId_SelectedIndexChanged">
                            </asp:DropDownList>
                        </td>
                        <td height="5" style="height: 5px">
                        </td>
                    </tr>
                    <tr>
                        <td style="height: 5px" width="20%" height="5">
                        </td>
                        <td style="height: 5px" width="80%" height="5">
                        </td>
                        <td style="height: 5px" height="5">
                        </td>
                    </tr>
                    <tr>
                        <td valign="top" align="center" colspan="2">
                            <input id="InsertRows" type="hidden" value="0" name="InsertRows" runat="server">
                            <div id="Div1" style="display: inline; overflow: auto; width: 660px; height: 100%"
                                align="center">
                                <asp:DataGrid ID="dgCode" TabIndex="-1" runat="server" CssClass="grid" AutoGenerateColumns="False"
                                    CellPadding="3" PageSize="6" HorizontalAlign="Left" AllowSorting="True" BorderColor="#3979A5"
                                    Width="100%" DataSource="<%# dsCode %>" DataMember="Code">
                                    <SelectedItemStyle CssClass="select"></SelectedItemStyle>
                                    <AlternatingItemStyle CssClass="alter"></AlternatingItemStyle>
                                    <ItemStyle CssClass="item"></ItemStyle>
                                    <HeaderStyle CssClass="head"></HeaderStyle>
                                    <FooterStyle CssClass="foot"></FooterStyle>
                                    <Columns>
                                        <asp:TemplateColumn HeaderText="Elem Code">
                                            <ItemTemplate>
                                                <asp:TextBox ID="Elem_Code" CssClass="textbox" Text='<%# DataBinder.Eval(Container,"DataItem.Elem_Code")%>'
                                                    runat="server" Width="40" MaxLength="5">
                                                </asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateColumn>
                                        <asp:TemplateColumn HeaderText="Elem Code Desc">
                                            <ItemTemplate>
                                                <asp:TextBox runat="server" Text='<%# DataBinder.Eval(Container,"DataItem.Elem_Code_Desc")%>'
                                                    ID="Elem_Code_Desc" CssClass="textbox" Width="580" MaxLength="60">
                                                </asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateColumn>
                                    </Columns>
                                    <PagerStyle Visible="False" HorizontalAlign="Left" ForeColor="#000066" BackColor="White"
                                        Mode="NumericPages"></PagerStyle>
                                </asp:DataGrid></div>
                        </td>
                        <td>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
    </form>
</body>
</html>
