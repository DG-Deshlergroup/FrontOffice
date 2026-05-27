<%@ Page Language="C#" AutoEventWireup="true" CodeFile="editransmit.aspx.cs" Inherits="FrontOffice.UserControl.UserControl_editransmit" %>
<%@ Register Src="~/Edi/CommonModal.ascx" TagName="modal" TagPrefix="uc" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="X-UA-Compatible" content="IE=edge" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <!-- The above 3 meta tags *must* come first in the head; any other head content must come *after* these tags -->
    <meta name="description" content="" />
    <meta name="author" content="" />
    <link rel="icon" href="../favicon.ico" />
    <title>AMI AutoAgent ERP</title>
    <link rel="stylesheet" href="<%= Page.ResolveUrl("~/css/style.css") %>" type="text/css" />
    <link rel="stylesheet" href="<%= Page.ResolveUrl("~/css/custum.css") %>" type="text/css" />
    <link rel="stylesheet" href="<%= Page.ResolveUrl("~/css/datepicker.css") %>" type="text/css" />
      <link rel="stylesheet" href="<%= Page.ResolveUrl("~/css/toastr.css") %>" type="text/css" />
    <%--To resolve the $ issue when jquery is written on page--%>

    <script type="text/javascript" src="<%= Page.ResolveUrl("~/js/jquery-1.7.2.min.js")%>"></script>
    <script type="text/javascript" src="<%= Page.ResolveUrl("~/js/toastr.js")%>"></script>
    <script type="text/javascript" src="<%= Page.ResolveUrl("~/js/comman.js")%>"></script>
    
<script type="text/javascript" language="javascript">    
    function ShowMessage(message, type) {
        if (type == "True")
            toastr.success(message);
        else
            toastr.warning(message);
    }
    window.onbeforeunload = function() {
        // Send a message to the parent page before closing the tab
        window.opener.postMessage('tabClosed', '*');
    };
</script>
</head>
<body">
    <form id="form1" runat="server" class="form-horizontal">
    <uc:modal ID="ucModal" runat="server" />
    <asp:Button ID="btnSetSession" runat="server" style="display:none;" OnClick="btnSetSession_Click"/>
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <button id="btnToTop" title="Go to top" class="btn-top">
        <i class="fa fa-chevron-up"></i>
    </button>
    <div class="col-sm-6">
        <div id='static-hdr-tbl-editransmit' style="display: none;">
            <table class="footable table table-striped table-bordered dt-responsive nowrap static-tbl-hdr-editransmit">
                <thead>
                    <tr class="head">
                        <td>
                            Trading Partner
                        </td>
                        <td>
                            Trading Partner Name
                        </td>
                        <td>
                            File(s) Ready To Transmit
                        </td>
                        <td>
                            Transmit
                        </td>
                    </tr>
                </thead>
            </table>
        </div>
        <asp:UpdatePanel ID="panel1" runat="server" >
        <ContentTemplate>
            <asp:DataGrid ID="dgTpId" runat="server" CssClass="table editransmit-tbl" CellPadding="2"
            AutoGenerateColumns="False" DataSource="<%# TableTpId %>">
            <SelectedItemStyle CssClass="select"></SelectedItemStyle>
            <AlternatingItemStyle CssClass="alter"></AlternatingItemStyle>
            <ItemStyle CssClass="item"></ItemStyle>
            <HeaderStyle CssClass="head"></HeaderStyle>
            <FooterStyle CssClass="foot"></FooterStyle>
            <Columns>
                <asp:TemplateColumn HeaderText="Trading Partner">
                    <ItemTemplate>
                        <asp:Label ID="lblTpId" runat="server" CssClass="label-control" Text='<%# DataBinder.Eval(Container, "DataItem.Tp_Id") %>'>
                        </asp:Label>
                    </ItemTemplate>
                </asp:TemplateColumn>
                <asp:TemplateColumn HeaderText="Trading Partner Name">
                    <ItemTemplate>
                        <asp:Label ID="lblTpName" runat="server" CssClass="label-control" Text='<%# DataBinder.Eval(Container, "DataItem.Tp_Name") %>'>
                        </asp:Label>
                    </ItemTemplate>
                </asp:TemplateColumn>
                <asp:TemplateColumn HeaderText="File(s) Ready To Transmit">
                    <ItemStyle HorizontalAlign="Center"></ItemStyle>
                    <ItemTemplate>
                        <asp:Label ID="lblStatus" runat="server" EnableViewState="true" CssClass="label-control"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateColumn>
                <asp:TemplateColumn HeaderText="Transmit">
                    <HeaderStyle Width="20%"></HeaderStyle>
                    <ItemStyle HorizontalAlign="Center"></ItemStyle>
                    <ItemTemplate>
                        <asp:ImageButton ID="btnConnect" runat="server" CausesValidation="false" CommandArgument='<%# DataBinder.Eval(Container.DataItem, "Connection_Type").ToString().Trim() %>'
                            BorderStyle="None" BorderWidth="0" ImageAlign="Middle"></asp:ImageButton>
                    </ItemTemplate>
                </asp:TemplateColumn>
            </Columns>
        </asp:DataGrid>
        </ContentTemplate>
        <Triggers>
        <asp:AsyncPostBackTrigger ControlID="btnSetSession" EventName="" />
        </Triggers>        
        </asp:UpdatePanel>
        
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
            var getDynamicTableWidth = $(".editransmit-tbl").width();
            if (getDynamicTableWidth == null)
                $("#static-hdr-tbl-editransmit").css("display", "none");
            else {
                $(".static-tbl-hdr-editransmit").width(getDynamicTableWidth + 'px');
            }

            $(".editransmit-tbl .head td").each(function() {
                var getTdWidth = $(this).width();
                var getTdText = $(this).text();
                //var getTdWidthPrcnt = (getTdWidth / $(".dynamic-tbl").width()) * 100;
                $(".static-tbl-hdr-editransmit .head td").each(function() {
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
                $("#static-hdr-tbl-editransmit").css("display", "block");
            }
            else {
                $("#static-hdr-tbl-editransmit").css("display", "none");
            }
            setDynamicWidth();
        }
    </script>

    </form>
</body>
</html>
