<?xml version="1.0"?>
<xsl:stylesheet xmlns:xsl="http://www.w3.org/TR/WD-xsl">
<xsl:template match="/">
<xsl:apply-templates />
</xsl:template>
<xsl:template match="list">
<html><head>
<title>OSI XML_EDI10005 Information </title>
</head>
<body><h2>OSI XML_EDI10005 Information</h2>
<xsl:apply-templates />
<xsl:for-each select="OSI_XML_EDI10005">
<table>
<tr><td><b>Shipper_Num: </b>
<xsl:value-of select="Shipper_Num" /></td></tr>
<tr><td><b>Invoice_Num: </b>
<xsl:value-of select="Invoice_Num" /></td></tr>
<tr><td><b>Ship_Date: </b>
<xsl:value-of select="Ship_Date" /></td></tr>
<tr><td><b>Supplier: </b>
<xsl:value-of select="Supplier" /></td></tr>
<tr><td><b>Bol_Num: </b>
<xsl:value-of select="Bol_Num" /></td></tr>
<tr><td><b>Cust_Code: </b>
<xsl:value-of select="Cust_Code" /></td></tr>
<tr><td><b>Cust_Name: </b>
<xsl:value-of select="Cust_Name" /></td></tr>
<tr><td><b>Cust_Addr1: </b>
<xsl:value-of select="Cust_Addr1" /></td></tr>
<tr><td><b>Cust_Addr2: </b>
<xsl:value-of select="Cust_Addr2" /></td></tr>
<tr><td><b>Cust_City: </b>
<xsl:value-of select="Cust_City" /></td></tr>
<tr><td><b>Cust_State: </b>
<xsl:value-of select="Cust_State" /></td></tr>
<tr><td><b>Cust_Zip_Code: </b>
<xsl:value-of select="Cust_Zip_Code" /></td></tr>
<tr><td><b>Ship_To: </b>
<xsl:value-of select="Ship_To" /></td></tr>
<tr><td><b>Cust_Ship_To_Name: </b>
<xsl:value-of select="Cust_Ship_To_Name" /></td></tr>
<tr><td><b>Cust_Ship_To_Addr1: </b>
<xsl:value-of select="Cust_Ship_To_Addr1" /></td></tr>
<tr><td><b>Cust_Ship_To_Addr2: </b>
<xsl:value-of select="Cust_Ship_To_Addr2" /></td></tr>
<tr><td><b>Cust_Ship_To_City: </b>
<xsl:value-of select="Cust_Ship_To_City" /></td></tr>
<tr><td><b>Cust_Ship_To_State: </b>
<xsl:value-of select="Cust_Ship_To_State" /></td></tr>
<tr><td><b>Cust_Ship_To_Zip_Code: </b>
<xsl:value-of select="Cust_Ship_To_Zip_Code" /></td></tr>
<tr><td><b>Carrier_Add1: </b>
<xsl:value-of select="Carrier_Add1" /></td></tr>
<tr><td><b>Carrier_Addr2: </b>
<xsl:value-of select="Carrier_Addr2" /></td></tr>
<tr><td><b>Term_Code: </b>
<xsl:value-of select="Term_Code" /></td></tr>
<tr><td><b>Mfg_Source: </b>
<xsl:value-of select="Mfg_Source" /></td></tr>
<tr><td><b>Asn_Destination: </b>
<xsl:value-of select="Asn_Destination" /></td></tr>
<tr><td><b>Asn_Mode: </b>
<xsl:value-of select="Asn_Mode" /></td></tr>
<tr><td><b>Source: </b>
<xsl:value-of select="Source" /></td></tr>
<tr><td><b>Container_Weight: </b>
<xsl:value-of select="Container_Weight" /></td></tr>
<tr><td><b>Total_Containers: </b>
<xsl:value-of select="Total_Containers" /></td></tr>
<tr><td><b>Total_Gross_Weight: </b>
<xsl:value-of select="Total_Gross_Weight" /></td></tr>
<tr><td><b>Sales_Tax: </b>
<xsl:value-of select="Sales_Tax" /></td></tr>
<tr><td><b>Handling: </b>
<xsl:value-of select="Handling" /></td></tr>
<tr><td><b>Freight: </b>
<xsl:value-of select="Freight" /></td></tr>
<tr><td><b>Setup_Charge: </b>
<xsl:value-of select="Setup_Charge" /></td></tr>
<tr><td><b>Sub_Total: </b>
<xsl:value-of select="Sub_Total" /></td></tr>
<tr><td><b>Other: </b>
<xsl:value-of select="Other" /></td></tr>
<tr><td><b>Lines: </b>
<xsl:value-of select="Lines" /></td></tr>
<tr><td><b>Ship_Code: </b>
<xsl:value-of select="Ship_Code" /></td></tr>
<tr><td><b>Total_Prim_Containers: </b>
<xsl:value-of select="Total_Prim_Containers" /></td></tr>
<tr><td><b>Total_Sec_Containers: </b>
<xsl:value-of select="Total_Sec_Containers" /></td></tr>
<tr><td><b>Bol_Msg_Cd: </b>
<xsl:value-of select="Bol_Msg_Cd" /></td></tr>
<tr><td><b>Asn_Flag: </b>
<xsl:value-of select="Asn_Flag" /></td></tr>
<tr><td><b>Asn_Supplier: </b>
<xsl:value-of select="Asn_Supplier" /></td></tr>
<tr><td><b>Asn_Pickup: </b>
<xsl:value-of select="Asn_Pickup" /></td></tr>
<tr><td><b>Abbr_Plt_Name: </b>
<xsl:value-of select="Abbr_Plt_Name" /></td></tr>
<tr><td><b>Consignee_Code: </b>
<xsl:value-of select="Consignee_Code" /></td></tr>
<tr><td><b>Consigned_To: </b>
<xsl:value-of select="Consigned_To" /></td></tr>
<tr><td><b>Delvr_Name: </b>
<xsl:value-of select="Delvr_Name" /></td></tr>
<tr><td><b>Delvr_Addr1: </b>
<xsl:value-of select="Delvr_Addr1" /></td></tr>
<tr><td><b>Delvr_Addr2: </b>
<xsl:value-of select="Delvr_Addr2" /></td></tr>
<tr><td><b>Delvr_Addr3: </b>
<xsl:value-of select="Delvr_Addr3" /></td></tr>
<tr><td><b>Consolidate: </b>
<xsl:value-of select="Consolidate" /></td></tr>
<tr><td><b>Aiag_Asn_Flag: </b>
<xsl:value-of select="Aiag_Asn_Flag" /></td></tr>
<tr><td><b>Prt_Shipper: </b>
<xsl:value-of select="Prt_Shipper" /></td></tr>
<tr><td><b>Prt_Bol: </b>
<xsl:value-of select="Prt_Bol" /></td></tr>
<tr><td><b>Prt_Invoice: </b>
<xsl:value-of select="Prt_Invoice" /></td></tr>
<tr><td><b>Prt_Export_Paper: </b>
<xsl:value-of select="Prt_Export_Paper" /></td></tr>
<tr><td><b>Send_Asn: </b>
<xsl:value-of select="Send_Asn" /></td></tr>
<tr><td><b>Export_Paper: </b>
<xsl:value-of select="Export_Paper" /></td></tr>
<tr><td><b>Premium_Trans: </b>
<xsl:value-of select="Premium_Trans" /></td></tr>
<tr><td><b>Window_Time: </b>
<xsl:value-of select="Window_Time" /></td></tr>
<tr><td><b>Depart_Time: </b>
<xsl:value-of select="Depart_Time" /></td></tr>
<tr><td><b>Aetc_Num: </b>
<xsl:value-of select="Aetc_Num" /></td></tr>
<tr><td><b>Aetc_Code: </b>
<xsl:value-of select="Aetc_Code" /></td></tr>
<tr><td><b>File_Id: </b>
<xsl:value-of select="File_Id" /></td></tr>
</table><br/>
</xsl:for-each>
<xsl:apply-templates />
</body></html></xsl:template></xsl:stylesheet>
