<%@ Page Language="C#" AutoEventWireup="true" CodeFile="frmedireceive.aspx.cs" Inherits="FrontOffice.UserControl.UserControl_frmedireceive" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <meta http-equiv="X-UA-Compatible" content="IE=edge" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <!-- The above 3 meta tags *must* come first in the head; any other head content must come *after* these tags -->
    <meta name="description" content="" />
    <meta name="author" content="" />
    <link rel="icon" href="favicon.ico" />
    <title>AMI AutoAgent ERP</title>
    <link rel="stylesheet" href="<%= Page.ResolveUrl("~/css/style.css") %>" type="text/css" />
    <link rel="stylesheet" href="<%= Page.ResolveUrl("~/css/custum.css") %>" type="text/css" />
    <link rel="stylesheet" href="<%= Page.ResolveUrl("~/css/datepicker.css") %>" type="text/css" />
    <%--To resolve the $ issue when jquery is written on page--%>

    <script type="text/javascript" src="<%= Page.ResolveUrl("~/js/jquery-1.7.2.min.js")%>"></script>

</head>
<body>
    <form id="form1" runat="server" class="form-horizontal">
    <br />
    <%--<div class="col-sm-6 top-btn">
         
            <asp:ImageButton ID="btnProcess" runat="server" ImageUrl="../images/Process.png"
                OnClick="btnProcess_Click"></asp:ImageButton>
            <asp:ImageButton ID="btnClear" runat="server" CausesValidation="False" ImageUrl="../images/Clear.png"
                OnClick="btnClear_Click"></asp:ImageButton>
        
    </div>
    <div class="clearfix">
    </div>--%>
    <button id="btnToTop" title="Go to top" class="btn-top">
        <i class="fa fa-chevron-up"></i>
    </button>
    <div class="col-sm-6 grid-disp">
        <div id='static-hdr-tbl-edireceive' style="display: none;">
            <table class="footable table table-striped table-bordered dt-responsive nowrap static-tbl-hdr-edireceive">
                <thead>
                    <tr class="head">
                        <td>
                            Trading Partner
                        </td>
                        <td>
                            Trading Partner Name
                        </td>
                        <td>
                            Van Network Id
                        </td>
                        <td>
                            File(s) Received
                        </td>
                        <td>
                            Receive
                        </td>
                    </tr>
                </thead>
            </table>
        </div>
        <asp:DataGrid ID="dgTpId" runat="server" CssClass="table edireceive-tbl" AutoGenerateColumns="False"
            DataSource="<%# TableTpId %>">
            <SelectedItemStyle CssClass="select"></SelectedItemStyle>
            <AlternatingItemStyle CssClass="alter"></AlternatingItemStyle>
            <ItemStyle CssClass="item"></ItemStyle>
            <HeaderStyle CssClass="head"></HeaderStyle>
            <FooterStyle CssClass="foot"></FooterStyle>
            <Columns>
                <%--<asp:TemplateColumn HeaderText="Select">
                    <ItemStyle Font-Bold="False" Font-Italic="False" Font-Overline="False" Font-Strikeout="False"
                        Font-Underline="False" HorizontalAlign="Center" />
                    <ItemTemplate>
                        <asp:CheckBox ID="cbSelect" runat="server" CssClass="labels" />
                    </ItemTemplate>
                </asp:TemplateColumn>--%>
                <asp:TemplateColumn HeaderText="Trading Partner">
                    <ItemTemplate>
                        <asp:Label ID="lblTpId" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.Tp_Id") %>'>
                        </asp:Label>
                    </ItemTemplate>
                </asp:TemplateColumn>
                <asp:TemplateColumn HeaderText="Trading Partner Name">
                    <ItemTemplate>
                        <asp:Label ID="lblTpName" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.Tp_Name") %>'>
                        </asp:Label>
                    </ItemTemplate>
                </asp:TemplateColumn>
                <asp:TemplateColumn HeaderText="Van Network Id">
                    <ItemStyle VerticalAlign="Top" HorizontalAlign="Center" />
                    <ItemTemplate>
                        <asp:Label ID="lblVanNetwrkId" Text='<%# DataBinder.Eval(Container, "DataItem.Van_Netwrk_Id") %>'
                            runat="server"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateColumn>
                <asp:TemplateColumn HeaderText="File(s) Received">
                    <ItemStyle HorizontalAlign="Center"></ItemStyle>
                    <ItemTemplate>
                        <asp:Label ID="lblStatus" runat="server" EnableViewState="true" CssClass="labels"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateColumn>
                <asp:TemplateColumn HeaderText="Receive">
                    <HeaderStyle Width="20%"></HeaderStyle>
                    <ItemStyle HorizontalAlign="Center"></ItemStyle>
                    <ItemTemplate>
                        <asp:ImageButton ID="btnConnect" runat="server" CausesValidation="false" CommandArgument='<%# DataBinder.Eval(Container.DataItem, "Connection_Type").ToString().Trim() %>'
                            BorderStyle="None" BorderWidth="0" ImageAlign="Middle"></asp:ImageButton>
                    </ItemTemplate>
                </asp:TemplateColumn>
            </Columns>
        </asp:DataGrid>
    </div>

    <script type="text/javascript" src="<%= Page.ResolveUrl("~/js/jquery-2.2.3.min.js")%>"></script>

    <script type="text/javascript" src="<%= Page.ResolveUrl("~/js/bootstrap.min.js")%>"></script>

    <script type="text/javascript">

        $(window).load(function() {
            getScrollPostion();
        })

        $(window).resize(function() {
            getScrollPostion();
        });

        //Set the dynamic width of the datagrid to the static table header
        function setDynamicWidth() {
            var getDynamicTableWidth = $(".edireceive-tbl").width();
            if (getDynamicTableWidth == null)
                $("#static-hdr-tbl-edireceive").css("display", "none");
            else {
                $(".static-tbl-hdr-edireceive").width(getDynamicTableWidth + 'px');
            }

            $(".edireceive-tbl .head td").each(function() {
                var getTdWidth = $(this).width();
                var getTdText = $(this).text();
                //var getTdWidthPrcnt = (getTdWidth / $(".dynamic-tbl").width()) * 100;
                $(".static-tbl-hdr-edireceive .head td").each(function() {
                    var getText = $(this).html();
                    if (getTdText.trim() == getText.trim())
                        $(this).width(getTdWidth + 'px');
                })
            })
        }

        $(window).scroll(function() {
            getScrollPostion();
        });

        function getScrollPostion() {
            if ($(window).scrollTop() != 0) {
                $("#static-hdr-tbl-edireceive").css("display", "block");
            }
            else {
                $("#static-hdr-tbl-edireceive").css("display", "none");
            }
            setDynamicWidth();
        }
    </script>

    </form>
</body>
</html>
