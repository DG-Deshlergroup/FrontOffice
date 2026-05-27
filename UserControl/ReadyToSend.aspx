<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ReadyToSend.aspx.cs" Inherits="FrontOffice.UserControl.ReadyToSend" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head>
    <meta http-equiv="X-UA-Compatible" content="IE=edge" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <!-- The above 3 meta tags *must* come first in the head; any other head content must come *after* these tags -->
    <meta name="description" content="" />
    <meta name="author" content="" />
    <link rel="icon" href="../favicon.ico" />
    <title>AMI AutoAgent ERP</title>
    <link href="../css/style.css" rel="stylesheet" />
    <link href="../css/custum.css" rel="stylesheet" />
    <link rel="stylesheet" type="text/css" href="../css/Footable/footable.min.css" />

    <link href="../css/toastr.css" rel="Stylesheet" type="text/css" />
    <script src="../js/Footable/footable.min.js" type="text/javascript"></script>

    <script src="../js/toastr.js" type="text/javascript"></script>
    <script src="../js/jquery-2.2.3.min.js" type="text/javascript"></script>

    
    <script type="text/javascript" language="javascript">

        function DisableSLI()           // Sam added 9/19/2012 to disable SLI# if Ford is NOT service
        {
            var dsli = "<%=dimSli %>";
            if (dsli == "Y") {
                sli = document.all["Sli_Number"];
                CntrDisable(sli);
            }
        }

        function CheckBoxClick() {
            drct = document.all["Dealer_Direct"];
            if (drct != null) {
                code = document.all["Dealer_Code"];
                ordr = document.all["Dealer_Order_Num"];
                if (drct.checked) {
                    CntrEnable(code);
                    CntrEnable(ordr);
                }
                else {
                    CntrDisable(code);
                    CntrDisable(ordr);
                }
            }

            carr = document.all["Broker_Carrier"];
            if (carr != null) {
                scac = document.all["Broker_Scac_Code"];
                if (carr.checked)
                    CntrEnable(scac);
                else
                    CntrDisable(scac);
            }


            table = document.all["dgDtl"];
            if (table != null) {
                for (var i = 1; i < table.rows.length; i++) {
                    row = table.rows[i];
                    if (row.cells.length > 3 && row.cells[3].children.length > 0 && row.cells[3].children[0].children.length > 0)
                        CheckMiscCharges(row.cells[3].children[0].children[0]);
                }
            }
        }


        function CheckPurpCode() {

            var e = document.getElementById("Purp_Code");
            var pcode = e.options[e.selectedIndex].text;

            asndt = document.getElementById("Orig_Asn_Date");
            asntm = document.getElementById("Orig_Asn_Time");

            if (pcode == "Original") {
                CntrDisable(asndt);
                CntrDisable(asntm);
            }
            else {
                CntrEnable(asndt);
                CntrEnable(asntm);
            }
        }


        function CheckMiscCharges(chk) {
            var s = chk.id.split("_");
            if (s.length > 4 && s[3] == "Misc" && s[4] == "Charges") {
                no1 = document.all[s[0] + "_" + s[1] + "_" + s[2] + "_" + "Clause_No1"];
                no2 = document.all[s[0] + "_" + s[1] + "_" + s[2] + "_" + "Clause_No2"];
                no3 = document.all[s[0] + "_" + s[1] + "_" + s[2] + "_" + "Clause_No3"];
                amt1 = document.all[s[0] + "_" + s[1] + "_" + s[2] + "_" + "Charge_Amt1"];
                amt2 = document.all[s[0] + "_" + s[1] + "_" + s[2] + "_" + "Charge_Amt2"];
                amt3 = document.all[s[0] + "_" + s[1] + "_" + s[2] + "_" + "Charge_Amt3"];

                if (chk.checked) {
                    CntrEnable(no1);
                    CntrEnable(no2);
                    CntrEnable(no3);
                    CntrEnable(amt1);
                    CntrEnable(amt2);
                    CntrEnable(amt3);
                }
                else {
                    CntrDisable(no1);
                    CntrDisable(no2);
                    CntrDisable(no3);
                    CntrDisable(amt1);
                    CntrDisable(amt2);
                    CntrDisable(amt3);
                }
            }
        }
        function CntrDisable(cntr) {
            if (cntr != null) {
                cntr.disabled = true;
                cntr.style.backgroundColor = "#C6D7EC";
            }
        }
        function CntrEnable(cntr) {
            if (cntr != null) {
                cntr.disabled = false;
                cntr.style.backgroundColor = "white";
            }
        }

        // SAM 07/23/2025 change command to "window.open(....) so to work with new browsers. Was not opening  with window.showModalDialog

        function VerifyEngChgClick(sn) {
            var v1 = window.open("/FrontOffice/UserControl/WebVerifyEngChg.aspx?Sn=" + sn, "", "dialogHeight:400px;dialogWidth:800px;dialogTop:150px;dialogLeft:130px;edge:Raised;center:Yes;status:no;resizable:yes;help:no;scroll:no;");
            
        }
        
        
		
		function ShowMessage(message, type) {
		    if (type == "True") {
		        toastr.success(message);
		    }				
			else
			    toastr.warning(message);
        }
        
        window.onbeforeunload = function() {
            window.opener.postMessage('tabClosed', '*');
        };
        
    </script>
    
    
</head>
<body>
    <form id="frmContactInfo" runat="server" class="form-horizontal">
    <asp:ScriptManager ID="ScriptManager1" runat="server" ScriptMode="Release"></asp:ScriptManager>
       
    <div class="main_content">
        <div class="content_box" id="readyToSendContentBox" align="left">
        <button id="btnSearch" runat="server" causesvalidation="false" onserverclick="btnSearch_Click"
        style="display: none;" type="button"></button>
            <div>
                <div id="page-content-wrapper">
                    <div class="page_heading">
                        <h1>
                            Shipper Number:<asp:Label ID="lblShipperNum" runat="server"></asp:Label>
                        </h1>
                    </div>
                    <asp:Label ID="lblError" runat="server" ForeColor="Red" Text="Label" 
                        Visible="False"></asp:Label>
                </div>
                <div class="clearfix">
                </div>
                <hr></hr>
                <div>
                    <div class="form-horizontal form-group trading_p_section">
                        <div class="col-lg-12" id="dvtblHdr">
                            <asp:Table ID="tblHdr" class="table border_none" rules="none" runat="server">
                            </asp:Table>
                        </div>
                    </div>
                </div>
                <div class="clearfix">
                </div>
                
                <div class="col-md-12" style="overflow:auto;">
                
                    <asp:DataGrid ID="dgDtl" runat="server" Width="100%" PageSize="14" AllowPaging="True"
                        CellPadding="1" AutoGenerateColumns="False" CssClass="footable table" 
                        OnItemDataBound="dgDtl_ItemDataBound" 
                        OnPageIndexChanged="dgDtl_PageIndexChanged">
                        <%-- <SelectedItemStyle CssClass="select"></SelectedItemStyle>
                        <AlternatingItemStyle CssClass="alter"></AlternatingItemStyle>
                        <ItemStyle CssClass="item"></ItemStyle>
                        <HeaderStyle CssClass="head"></HeaderStyle>
                        <FooterStyle CssClass="foot"></FooterStyle>--%>
                        <Columns>
                            <asp:TemplateColumn HeaderText="Line Num">
                                <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="Line_Num" CssClass="col-lg-4 control-label r_label"
                                        Text='<%# DataBinder.Eval(Container.DataItem, "Line_Num")%>'>
                                    </asp:Label>
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn HeaderText="Part Num">
                                <ItemTemplate>
                                    <asp:Label ID="Part_Number" CssClass="col-lg-4 control-label r_label" runat="server"
                                        Text='<%# DataBinder.Eval(Container.DataItem, "Part_Number") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn HeaderText="PO Num">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="Po_No" CssClass="col-lg-4 control-label r_label" Text='<%# DataBinder.Eval(Container.DataItem, "Po_No")%>'>
                                    </asp:Label>
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn HeaderText="Misc Charges">
                                <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                <ItemTemplate>
                                    <asp:CheckBox runat="server" ID="Misc_Charges" Checked='<%# (DataBinder.Eval(Container.DataItem, "Misc_Charges").ToString().Trim() == "Y")?true:false %>'>
                                    </asp:CheckBox>
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn HeaderText="Clause No1">
                                <ItemTemplate>
                                    <asp:TextBox runat="server" ID="Clause_No1" Text='<%# DataBinder.Eval(Container.DataItem, "Clause_No1").ToString().Trim() %>'
                                        CssClass="form-control" MaxLength="10">
                                    </asp:TextBox>
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn HeaderText="Charge Amt1">
                                <ItemTemplate>
                                    <asp:TextBox runat="server" ID="Charge_Amt1" Text='<%# DataBinder.Eval(Container.DataItem, "Charge_Amt1").ToString().Trim() %>'
                                        CssClass="form-control" MaxLength="10">
                                    </asp:TextBox>
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn HeaderText="Clause No2">
                                <ItemTemplate>
                                    <asp:TextBox runat="server" ID="Clause_No2" Text='<%# DataBinder.Eval(Container.DataItem, "Clause_No2").ToString().Trim() %>'
                                        CssClass="form-control" MaxLength="10">
                                    </asp:TextBox>
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn HeaderText="Charge Amt2">
                                <ItemTemplate>
                                    <asp:TextBox runat="server" ID="Charge_Amt2" Text='<%# DataBinder.Eval(Container.DataItem, "Charge_Amt2").ToString().Trim() %>'
                                        CssClass="form-control" MaxLength="10">
                                    </asp:TextBox>
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn HeaderText="Clause No3">
                                <ItemTemplate>
                                    <asp:TextBox runat="server" ID="Clause_No3" Text='<%# DataBinder.Eval(Container.DataItem, "Clause_No3").ToString().Trim() %>'
                                        CssClass="form-control" MaxLength="10"></asp:TextBox>
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn HeaderText="Charge Amt3">
                                <ItemTemplate>
                                    <asp:TextBox runat="server" ID="Charge_Amt3" Text='<%# DataBinder.Eval(Container.DataItem, "Charge_Amt3").ToString().Trim() %>'
                                        CssClass="form-control" MaxLength="10">
                                    </asp:TextBox>
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn HeaderText="Pallet Serial No">
                                <ItemTemplate>
                                    <asp:TextBox ID="Pallet_Serial_No" runat="server" CssClass="form-control" Width="80px" MaxLength="20"
                                        Text='<%# DataBinder.Eval(Container.DataItem, "Pallet_Serial_No").ToString().Trim() %>'></asp:TextBox>
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn HeaderText="Container Serial No">
                                <ItemTemplate>
                                    <asp:TextBox ID="Cntr_Serial_No" runat="server" CssClass="form-control" Width="80px" MaxLength="20"
                                        Text='<%# DataBinder.Eval(Container.DataItem, "Cntr_Serial_No").ToString().Trim() %>'></asp:TextBox>
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            
                            <asp:TemplateColumn HeaderText="Quantity">
                                <ItemTemplate>
                                    <asp:TextBox ID="Qty_Shipped" runat="server" CssClass="form-control" Width="70px" MaxLength="20"
                                        Text='<%# DataBinder.Eval(Container.DataItem, "Qty_Shipped").ToString().Trim() %>'></asp:TextBox>
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            
                            
                            
                                                        
                            <asp:TemplateColumn HeaderText="DC Level">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="DC_Change" CssClass="col-lg-4 control-label r_label" Text='<%# DataBinder.Eval(Container.DataItem, "Eng_Change")%>'>
                                    </asp:Label>
                                </ItemTemplate>
                            </asp:TemplateColumn>                                                        
                            
                            <asp:TemplateColumn HeaderText="New DC Level">
                                <ItemTemplate>
                                    <asp:TextBox ID="New_Dc_Part_Level" runat="server" CssClass="form-control" Width="70px" MaxLength="20"
                                        Text='<%# DataBinder.Eval(Container.DataItem, "New_Dc_Part_Level").ToString().Trim() %>'></asp:TextBox>
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            
                            
                            
                            
                            
                            <asp:TemplateColumn HeaderText="Mfg Lot Number">
                                <ItemTemplate>
                                    <asp:TextBox ID="Lot_Number" runat="server" CssClass="form-control" Width="70px" MaxLength="20"
                                        Text='<%# DataBinder.Eval(Container.DataItem, "Lot_Number").ToString().Trim() %>'></asp:TextBox>
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn HeaderText="Internal Lot No">
                                <ItemTemplate>
                                    <asp:TextBox ID="Sellers_Lot_No" runat="server" CssClass="form-control" Width="70px" MaxLength="20"
                                        Text='<%# DataBinder.Eval(Container.DataItem, "Sellers_Lot_No").ToString().Trim() %>'></asp:TextBox>
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn HeaderText="IPP Reason Cd1">
                                <ItemTemplate>
                                    <asp:DropDownList ID="Ipp_Reason_Cd1" runat="server" CssClass="dropdown" Width="120px">
                                        <asp:ListItem Value="00" Selected="True">-- Select One ---</asp:ListItem>
                                        <asp:ListItem Value="01">Design Change</asp:ListItem>
                                        <asp:ListItem Value="02">New Supplier</asp:ListItem>
                                        <asp:ListItem Value="03">Material Change</asp:ListItem>
                                        <asp:ListItem Value="04">Mfg Method Chng</asp:ListItem>
                                        <asp:ListItem Value="05">Mfg Process Ord Chg</asp:ListItem>
                                        <asp:ListItem Value="06">Machine Change</asp:ListItem>
                                        <asp:ListItem Value="07">Jig/Tool Change</asp:ListItem>
                                        <asp:ListItem Value="08">Die/Mold Change</asp:ListItem>
                                        <asp:ListItem Value="09">Insp Mthd Chng</asp:ListItem>
                                        <asp:ListItem Value="10">Tran/Packing Chng</asp:ListItem>
                                        <asp:ListItem Value="11">Sort</asp:ListItem>
                                        <asp:ListItem Value="12">Other</asp:ListItem>
                                    </asp:DropDownList>
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn HeaderText="IPP Tag1">
                                <ItemTemplate>
                                    <asp:TextBox ID="Ipp_Tag_No1" runat="server" CssClass="form-control" Width="80px" MaxLength="20"
                                        Text='<%# DataBinder.Eval(Container.DataItem, "Ipp_Tag_No1").ToString().Trim() %>'></asp:TextBox>
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn HeaderText="IPP Reason Cd2">
                                <ItemTemplate>
                                    <asp:DropDownList ID="Ipp_Reason_Cd2" runat="server" CssClass="dropdown" Width="120px">
                                        <asp:ListItem Value="00">--- Select One ---</asp:ListItem>
                                        <asp:ListItem Value="01">Design Change</asp:ListItem>
                                        <asp:ListItem Value="02">New Supplier</asp:ListItem>
                                        <asp:ListItem Value="03">Mtrl Change</asp:ListItem>
                                        <asp:ListItem Value="04">Mfg Mthd Chng</asp:ListItem>
                                        <asp:ListItem Value="05">Mfg Process Ord Chg</asp:ListItem>
                                        <asp:ListItem Value="06">Machine Chng</asp:ListItem>
                                        <asp:ListItem Value="07">Jig/Tool Chng</asp:ListItem>
                                        <asp:ListItem Value="08">Die/Mold Chng</asp:ListItem>
                                        <asp:ListItem Value="09">Insp Mthd Chng</asp:ListItem>
                                        <asp:ListItem Value="10">Tran/Packing Chng</asp:ListItem>
                                        <asp:ListItem Value="11">Sort</asp:ListItem>
                                        <asp:ListItem Value="12">Other</asp:ListItem>
                                    </asp:DropDownList>
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn HeaderText="IPP Tag2">
                                <ItemTemplate>
                                    <asp:TextBox ID="Ipp_Tag_No2" runat="server" CssClass="form-control" Width="80px" MaxLength="20"
                                        Text='<%# DataBinder.Eval(Container.DataItem, "Ipp_Tag_No2").ToString().Trim() %>'></asp:TextBox>
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn HeaderText="Pallet Fixed Asset Tag">
                                <ItemTemplate>
                                    <asp:TextBox ID="Pallet_Fixed_Asset_Tag" runat="server" CssClass="form-control" Width="80px" MaxLength="20"
                                        
                                        Text='<%# DataBinder.Eval(Container.DataItem, "Pallet_Fixed_Asset_Tag").ToString().Trim() %>'></asp:TextBox>
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn HeaderText="Cntnr Fixed Asset Tag">
                                <ItemTemplate>
                                    <asp:TextBox ID="Cntnr_Fixed_Asset_Tag" runat="server" CssClass="form-control" Width="80px" MaxLength="20"
                                        Text='<%# DataBinder.Eval(Container.DataItem, "Cntnr_Fixed_Asset_Tag").ToString().Trim() %>'></asp:TextBox>
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            
                            <%--<asp:TemplateColumn HeaderText="DC Level">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="DC_Change" CssClass="col-lg-4 control-label r_label" Text='<%# DataBinder.Eval(Container.DataItem, "Eng_Change")%>'>
                                    </asp:Label>
                                </ItemTemplate>
                            </asp:TemplateColumn>--%>
                            
                        </Columns>
                    </asp:DataGrid>
                
                </div>
                <div class="clearfix">
                </div>
                <div class="col-sm-12">
                    <div class="form-group trading_p_section">
                        <label class="col-lg-2 control-label t_label" for="server">
                        </label>
                        <div class="col-lg-10">
                            <asp:ImageButton ID="btnSave" AlternateText="Save" runat="server" ImageUrl="~/images/save.png"
                                OnClick="btnSave_Click"></asp:ImageButton>
                            <asp:ImageButton ID="btncancel" AlternateText="Cancel" runat="server" ImageUrl="~/images/Cancel.png"
                                OnClientClick="javscript:top.window.close()"></asp:ImageButton>
                        </div>
                    </div>
                    <div class="clearfix">
                    </div>
                </div>
                <div class="clearfix">
                </div>
            </div>
        </div>
    </div>
    <!-- /#wrapper -->
    <!-- Bootstrap core JavaScript
         ================================================== -->
    <!-- Placed at the end of the document so the pages load faster -->
    <!-- Just for debugging purposes. Don't actually copy these 2 lines! -->
    <!--[if lt IE 9]><script src="js/ie8-responsive-file-warning.js"></script><![endif]-->

    <script src="../js/ie-emulation-modes-warning.js"></script>

    <!-- HTML5 shim and Respond.js for IE8 support of HTML5 elements and media queries -->
    <!--[if lt IE 9]>
      <script src="https://oss.maxcdn.com/html5shiv/3.7.2/html5shiv.min.js"></script>
      <script src="https://oss.maxcdn.com/respond/1.4.2/respond.min.js"></script>
      <![endif]-->

    <script type="text/javascript">        window.jQuery || document.write('<script src="../js/jquery.min.js"><\/script>')</script>

    <link rel="stylesheet" type="text/css" href="../css/Footable/footable.min.css" />

    <script src="../js/Footable/footable.min.js" type="text/javascript"></script>

    <!-- IE10 viewport hack for Surface/desktop Windows 8 bug -->

    <script src="../js/comman.js"></script>

    <script type="text/javascript">

        $(document).ready(function() {
            var s = $('#dvtblHdr').html();

            //$("#dvtblHdr td[style='white-space:nowrap;']").removeAttr("style");​

            s = s.split('table').join("div class='col-lg-12'");
            s = s.split('tbody').join("div class='col-lg-12'");
            s = s.split('<tr').join("<div class='row'");
            s = s.split('/tr').join("/div");
            s = s.split('td').join("div");
            $('#dvtblHdr').html(s);


            //new resonsive table


            //  if ($('#dgDtl tr').length > 0) {
            var $span = $("#dgDtl");
            if ($span.has("tbody")) $span.find("tbody").children().unwrap();
            $span.find("tr:first").wrap("<thead />");
            $span.find("tr").not(":first").wrapAll("<tbody />");
            var s = $span.find('thead').html();
            $span.find('thead').html(s.split('td').join('th'));
            var i = 0;
            $span.find('thead th').each(function() {

                if (i == 0 || i == 1) {
                    if (i == 0)
                    { $(this).attr("data-class", "expand"); }
                }
                else { $(this).attr("data-hide", "phone"); }

                $(this).attr("scope", "col");
                i++;
            });

            $span.footable();
            $span.find('tr:last td').removeClass("expand");

            //    }


        });
    </script>

    <%-- <SelectedItemStyle CssClass="select"></SelectedItemStyle>
                        <AlternatingItemStyle CssClass="alter"></AlternatingItemStyle>
                        <ItemStyle CssClass="item"></ItemStyle>
                        <HeaderStyle CssClass="head"></HeaderStyle>
                        <FooterStyle CssClass="foot"></FooterStyle>--%>

    </form>
</body>
</html>
