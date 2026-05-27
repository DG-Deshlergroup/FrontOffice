<%@ Page Language="C#" AutoEventWireup="true" CodeFile="FrameInbound856rpt.aspx.cs" Inherits="Edi_FrameInbound856rpt" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Inbound 856 Report</title>
</head>
  	<frameset style="MARGIN: 0px" frameborder="0" framespacing="0" rows="100" cols="100">
		<frame name="main" src='Inbound856rpt.aspx?<%= Request.Params["QUERY_STRING"].Replace("%20", " ").Trim() %>' frameBorder="no" marginWidth="0" marginHeight="0"
			style="MARGIN: 0px">
	</frameset>
</html>
