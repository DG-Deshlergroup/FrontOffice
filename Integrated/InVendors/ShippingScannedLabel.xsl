<?xml version="1.0"?>
<xsl:stylesheet xmlns:xsl="http://www.w3.org/TR/WD-xsl">
<xsl:template match="/">
<xsl:apply-templates />
</xsl:template>
<xsl:template match="list">
<html><head>
<title>OSI XML_EDI20120 Information </title>
</head>
<body><h2>OSI XML_EDI20120 Information</h2>
<xsl:apply-templates />
<xsl:for-each select="OSI_XML_EDI20120">
<table>
<tr><td><b>Invoice_Num: </b>
<xsl:value-of select="Invoice_Num" /></td></tr>
<tr><td><b>Part_Number: </b>
<xsl:value-of select="Part_Number" /></td></tr>
<tr><td><b>Serial_Num: </b>
<xsl:value-of select="Serial_Num" /></td></tr>
<tr><td><b>Ship_Quantity: </b>
<xsl:value-of select="Ship_Quantity" /></td></tr>
</table><br/>
</xsl:for-each>
<xsl:apply-templates />
</body></html></xsl:template></xsl:stylesheet>
