<?xml version="1.0"?>
<xsl:stylesheet xmlns:xsl="http://www.w3.org/TR/WD-xsl">
<xsl:template match="/">
<xsl:apply-templates />
</xsl:template>
<xsl:template match="list">
<html><head>
<title>VRD XML_Vendor_Release_Header Information </title>
</head>
<body><h2>VRD XML_Vendor_Release_Header Information</h2>
<xsl:apply-templates />
<xsl:for-each select="VRD_XML_Vendor_Release_Header">
<table>
<tr><td><b>Vendor_ID: </b>
<xsl:value-of select="Vendor_ID" /></td></tr>
<tr><td><b>PO_Number: </b>
<xsl:value-of select="PO_Number" /></td></tr>
<tr><td><b>RELEASENO: </b>
<xsl:value-of select="RELEASENO" /></td></tr>
<tr><td><b>Item_Number: </b>
<xsl:value-of select="Item_Number" /></td></tr>
<tr><td><b>RELDATE: </b>
<xsl:value-of select="RELDATE" /></td></tr>
<tr><td><b>RELHORZDATE: </b>
<xsl:value-of select="RELHORZDATE" /></td></tr>
<tr><td><b>CUMREQD: </b>
<xsl:value-of select="CUMREQD" /></td></tr>
<tr><td><b>CUMRCVD: </b>
<xsl:value-of select="CUMRCVD" /></td></tr>
<tr><td><b>FABAUTH: </b>
<xsl:value-of select="FABAUTH" /></td></tr>
<tr><td><b>RAWAUTH: </b>
<xsl:value-of select="RAWAUTH" /></td></tr>
<tr><td><b>PASTDUE: </b>
<xsl:value-of select="PASTDUE" /></td></tr>
<tr><td><b>RELNOTES: </b>
<xsl:value-of select="RELNOTES" /></td></tr>
<tr><td><b>Create_Trans_Set: </b>
<xsl:value-of select="Create_Trans_Set" /></td></tr>
<tr><td><b>File_Id: </b>
<xsl:value-of select="File_Id" /></td></tr>
<tr><td><b>Ready_To_Send: </b>
<xsl:value-of select="Ready_To_Send" /></td></tr>
<tr><td><b>Grade: </b>
<xsl:value-of select="Grade" /></td></tr>
<tr><td><b>Diameter: </b>
<xsl:value-of select="Diameter" /></td></tr>
<tr><td><b>Length: </b>
<xsl:value-of select="Length" /></td></tr>
<tr><td><b>MPS: </b>
<xsl:value-of select="MPS" /></td></tr>
</table><br/>
</xsl:for-each>
<xsl:apply-templates />
</body></html></xsl:template></xsl:stylesheet>
