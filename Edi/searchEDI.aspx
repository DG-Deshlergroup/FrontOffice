<%@ Page Title="" Language="C#" MasterPageFile="~/Master_Page/FrontOffice.master" %>



<script runat="server">

    protected void Page_Load(object sender, EventArgs e)
    {

    }
</script>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server"> 
    <link rel="stylesheet" href="<%= Page.ResolveUrl("~/css/custum.css") %>" type="text/css" />   
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">


  
<asp:Table ID="tblSearch" runat="server" CellPadding="5" CellSpacing="2" 
        HorizontalAlign="Center">
<asp:TableRow>
    <asp:TableCell><asp:Label ID="Label6" runat="server" Text="Trading Partner: "></asp:Label> 
</asp:TableCell>
    <asp:TableCell><asp:TextBox id="txtTradingPartner" runat="server" />
</asp:TableCell></asp:TableRow><asp:TableRow>
    <asp:TableCell><asp:Label ID="Label7" runat="server" Text="Plant: "></asp:Label>
     
</asp:TableCell><asp:TableCell><asp:TextBox id="txtPlant" runat="server" />
</asp:TableCell></asp:TableRow><asp:TableRow>
    <asp:TableCell><asp:Label ID="Label8" runat="server" Text="Part: "></asp:Label>
     
</asp:TableCell><asp:TableCell><asp:TextBox id="txtPart" runat="server" />
</asp:TableCell></asp:TableRow><asp:TableRow>
    <asp:TableCell><asp:Label ID="Label9" runat="server" Text="From Date: "></asp:Label>
     
</asp:TableCell><asp:TableCell><asp:TextBox id="txtFromDate" runat="server" />
</asp:TableCell><asp:TableCell><asp:Label ID="Label10" runat="server" Text="To Date: "></asp:Label>
     
</asp:TableCell><asp:TableCell><asp:TextBox id="txtToDate" runat="server" />
</asp:TableCell></asp:TableRow><asp:TableRow>
    <asp:TableCell><asp:Button ID="Button1" runat="server" Text="Search" />
</asp:TableCell></asp:TableRow></asp:Table>

</asp:Content>