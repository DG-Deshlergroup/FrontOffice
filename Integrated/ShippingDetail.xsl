<?xml version="1.0"?>
<xsl:stylesheet xmlns:xsl="http://www.w3.org/TR/WD-xsl">
<xsl:template match="/">
<xsl:apply-templates />
</xsl:template>
<xsl:template match="list">
<html><head>
<title>OSI XML_EDI10006 Information </title>
</head>
<body><h2>OSI XML_EDI10006 Information</h2>
<xsl:apply-templates />
<xsl:for-each select="OSI_XML_EDI10006">
<table>
<tr><td><b>Shipper_Num: </b>
<xsl:value-of select="Shipper_Num" /></td></tr>
<tr><td><b>Line_Num: </b>
<xsl:value-of select="Line_Num" /></td></tr>
<tr><td><b>Item_Code: </b>
<xsl:value-of select="Item_Code" /></td></tr>
<tr><td><b>Po_No: </b>
<xsl:value-of select="Po_No" /></td></tr>
<tr><td><b>Part_Number: </b>
<xsl:value-of select="Part_Number" /></td></tr>
<tr><td><b>Part_Desc: </b>
<xsl:value-of select="Part_Desc" /></td></tr>
<tr><td><b>Cum_Shipped: </b>
<xsl:value-of select="Cum_Shipped" /></td></tr>
<tr><td><b>Gross_Weight: </b>
<xsl:value-of select="Gross_Weight" /></td></tr>
<tr><td><b>Qty_Shipped: </b>
<xsl:value-of select="Qty_Shipped" /></td></tr>
<tr><td><b>Unit_Price: </b>
<xsl:value-of select="Unit_Price" /></td></tr>
<tr><td><b>Extension: </b>
<xsl:value-of select="Extension" /></td></tr>
<tr><td><b>Num_Prim_Containers: </b>
<xsl:value-of select="Num_Prim_Containers" /></td></tr>
<tr><td><b>Prim_Container_Code: </b>
<xsl:value-of select="Prim_Container_Code" /></td></tr>
<tr><td><b>Prim_Container_Desc: </b>
<xsl:value-of select="Prim_Container_Desc" /></td></tr>
<tr><td><b>Prim_Container_Weight: </b>
<xsl:value-of select="Prim_Container_Weight" /></td></tr>
<tr><td><b>Num_Sec_Containers: </b>
<xsl:value-of select="Num_Sec_Containers" /></td></tr>
<tr><td><b>Sec_Container_Code: </b>
<xsl:value-of select="Sec_Container_Code" /></td></tr>
<tr><td><b>Sec_Container_Desc: </b>
<xsl:value-of select="Sec_Container_Desc" /></td></tr>
<tr><td><b>Sec_Container_Weight: </b>
<xsl:value-of select="Sec_Container_Weight" /></td></tr>
<tr><td><b>Uom: </b>
<xsl:value-of select="Uom" /></td></tr>
<tr><td><b>Unit_Cost: </b>
<xsl:value-of select="Unit_Cost" /></td></tr>
<tr><td><b>Salesman_Comm: </b>
<xsl:value-of select="Salesman_Comm" /></td></tr>
<tr><td><b>Sales_Rep: </b>
<xsl:value-of select="Sales_Rep" /></td></tr>
<tr><td><b>Lot_Number: </b>
<xsl:value-of select="Lot_Number" /></td></tr>
<tr><td><b>Deviation_Num: </b>
<xsl:value-of select="Deviation_Num" /></td></tr>
<tr><td><b>Loose_Container: </b>
<xsl:value-of select="Loose_Container" /></td></tr>
<tr><td><b>Handling_Charge: </b>
<xsl:value-of select="Handling_Charge" /></td></tr>
<tr><td><b>Setup_Charge: </b>
<xsl:value-of select="Setup_Charge" /></td></tr>
<tr><td><b>Job_Code: </b>
<xsl:value-of select="Job_Code" /></td></tr>
<tr><td><b>Model_Year: </b>
<xsl:value-of select="Model_Year" /></td></tr>
</table><br/>
</xsl:for-each>
<xsl:apply-templates />
</body></html></xsl:template></xsl:stylesheet>
