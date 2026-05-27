<%@ Page Language="C#" CodeFile="VerifyEngChg.aspx.cs" Inherits="FrontOffice.UserControl.VerifyEngChg" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >

<head runat="server">
    <title>Verify Engineering Change</title>
    <meta content="Microsoft Visual Studio .NET 7.1" name="GENERATOR">
	<meta content="C#" name="CODE_LANGUAGE">
	<meta content="JavaScript" name="vs_defaultClientScript">
	<meta content="http://schemas.microsoft.com/intellisense/ie5" name="vs_targetSchema">
	<LINK href="/FrontOffice/style/form.css" type="text/css" rel="stylesheet">
    <script language="javascript">
	<!--
                   
            
            
//-->
	</script>
        
</head>
<body style="width: 100%" bgcolor="#c6d7e7">
    <form id="form1" runat="server">
    <div>
        &nbsp; &nbsp;<asp:Panel ID="Panel2" runat="server" Height="53px" Width="701px">
            &nbsp;<asp:Label ID="Label1" runat="server" Text="Ship To: " Width="64px" CssClass="label"></asp:Label>
            <asp:TextBox ID="txtShipTo" runat="server" MaxLength="15" Width="93px" ReadOnly="True"></asp:TextBox>
            <asp:Label ID="lblValidShipTo" runat="server" ForeColor="Red" Text="Ship To Does Not Match Ordering Document !"
                Visible="False" Width="335px"></asp:Label></asp:Panel>
        <asp:GridView ID="GridView1" runat="server" AllowPaging="True" AutoGenerateColumns="False"
            BorderColor="Desktop" CellPadding="1" CssClass="grid" PageSize="8" UseAccessibleHeader="False"
            Width="100%">
            <FooterStyle CssClass="foot" />
            <Columns>
                <asp:TemplateField HeaderText="Line_No">
                    <ItemTemplate>
                        <asp:TextBox ID="txtLine_No" runat="server" CssClass="textbox" Text='<%# DataBinder.Eval(Container.DataItem, "Line_Num") %>'
                            Width="46px"></asp:TextBox>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Part Number">
                    <ItemTemplate>
                        <asp:TextBox ID="Part_Number" runat="server" CssClass="textbox" Text='<%# DataBinder.Eval(Container.DataItem, "Part_Number") %>'
                            Width="215px" ReadOnly="True"></asp:TextBox>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Valid Part">
                    <ItemTemplate>
                        <asp:TextBox ID="txtValidPart" runat="server" CssClass="textbox" MaxLength="1" Text='<%# DataBinder.Eval(Container.DataItem, "Valid_Part_Number") %>'
                            Width="40px"></asp:TextBox>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Quantity">
                    <ItemTemplate>
                        <asp:TextBox ID="txtQuantity" runat="server" CssClass="textbox" ReadOnly="True" Text='<%# DataBinder.Eval(Container.DataItem, "Qty_Shipped") %>'
                            Width="70px"></asp:TextBox>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Valid Qty">
                    <ItemTemplate>
                        <asp:TextBox ID="txtValidQty" runat="server" CssClass="textbox" MaxLength="1" Text='<%# DataBinder.Eval(Container.DataItem, "Valid_Qty_Shipped") %>'
                            Width="40px"></asp:TextBox>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="DC Part Level">
                    <ItemTemplate>
                        <asp:TextBox ID="Eng_Change" runat="server" CssClass="textbox" Text='<%# DataBinder.Eval(Container.DataItem, "Eng_Change") %>'
                            Width="130px" ReadOnly="True"></asp:TextBox>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="New DC Part Level">
                    <ItemTemplate>
                        <asp:TextBox ID="New_Dc_Part_Level" runat="server" CssClass="textbox" Text='<%# DataBinder.Eval(Container.DataItem, "New_Eng_Chg") %>'
                            Width="130px"></asp:TextBox>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Accept New DC">
                    <ItemTemplate>
                        <asp:CheckBox ID="chbAccept" runat="server" Checked='<%# (DataBinder.Eval(Container.DataItem, "chbAccept").ToString().Trim() == "Y")?true:false %>' />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
            <HeaderStyle CssClass="head" />
            <AlternatingRowStyle CssClass="alter" />
        </asp:GridView>
        <asp:Panel ID="Panel3" runat="server" Height="20px" Width="700px">
        </asp:Panel>
        </div>
        <asp:ImageButton ID="btnSave" runat="server" BackColor="LightSteelBlue" BorderColor="White"
            BorderStyle="Outset" BorderWidth="1px" ImageAlign="Baseline" ImageUrl="~/images/btnSave.gif" OnClick="btnSave_Click" EnableTheming="True" />
        <asp:ImageButton ID="btnCancel" runat="server" BackColor="LightSteelBlue" BorderStyle="Outset"
                BorderWidth="1px" ImageUrl="~/images/btnCancel.gif" OnClick="btnCancel_Click" />
            &nbsp; &nbsp; &nbsp;&nbsp;
        &nbsp; &nbsp; &nbsp;&nbsp; &nbsp; &nbsp; &nbsp;
    </form>
</body>
</html>
