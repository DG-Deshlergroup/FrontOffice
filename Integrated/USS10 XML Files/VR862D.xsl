<?xml version="1.0"?>
<xsl:stylesheet xmlns:xsl="http://www.w3.org/TR/WD-xsl">
<xsl:template match="/">
<xsl:apply-templates />
</xsl:template>
<xsl:template match="list">
<html><head>
<title>VRD XML_Vendor_Release_Detail Information </title>
</head>
<body><h2>VRD XML_Vendor_Release_Detail Information</h2>
<xsl:apply-templates />
<xsl:for-each select="VRD_XML_Vendor_Release_Detail">
<table>
<tr><td><b>Vendor_ID: </b>
<xsl:value-of select="Vendor_ID" /></td></tr>
<tr><td><b>PO_Number: </b>
<xsl:value-of select="PO_Number" /></td></tr>
<tr><td><b>RELEASENO: </b>
<xsl:value-of select="RELEASENO" /></td></tr>
<tr><td><b>Item_Number: </b>
<xsl:value-of select="Item_Number" /></td></tr>
<tr><td><b>Required_Date: </b>
<xsl:value-of select="Required_Date" /></td></tr>
<tr><td><b>NETQTYREQD: </b>
<xsl:value-of select="NETQTYREQD" /></td></tr>
<tr><td><b>CUMQTYREQD: </b>
<xsl:value-of select="CUMQTYREQD" /></td></tr>
<tr><td><b>PASTDUE: </b>
<xsl:value-of select="PASTDUE" /></td></tr>
<tr><td><b>REQTYPE: </b>
<xsl:value-of select="REQTYPE" /></td></tr>
</table><br/>
</xsl:for-each>
<xsl:apply-templates />
</body></html></xsl:template></xsl:stylesheet>
