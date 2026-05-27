<%@ Page Language="C#" AutoEventWireup="true" CodeFile="frmtradingpartners.aspx.cs"
   MaintainScrollPositionOnPostback="true" Inherits="FrontOffice.Edi.frmtradingpartners" %>
<%@ Register TagPrefix="ami" Namespace="AMI.Parts" Assembly="AMI.Parts" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN" >
<html xmlns="http://www.w3.org/1999/xhtml">
   <head>
      <meta http-equiv="X-UA-Compatible" content="IE=edge" />
      <meta name="viewport" content="width=device-width, initial-scale=1" />
      <!-- The above 3 meta tags *must* come first in the head; any other head content must come *after* these tags -->
      <meta name="description" content="" />
      <meta name="author" content="" />
      <link rel="icon" href="favicon.ico" />
      <title>AMI AutoAgent ERP</title>
      <link rel="stylesheet" href="<%= Page.ResolveUrl("~/css/style.css") %>" type="text/css" />
      <link rel="stylesheet" href="<%= Page.ResolveUrl("~/css/custum.css") %>" type="text/css" />
      <link rel="stylesheet" href="<%= Page.ResolveUrl("~/style/form.css") %>" type="text/css" />
      <script language="javascript" type="text/javascript">
          function FormatValue(ctrl) {
              var lenCtrl;
              var valCtrl;

              if (ctrl.id == "IntchgCtlNoLen" || ctrl.id == "txtIntchgCtlNo") {
                  lenCtrl = document.all("IntchgCtlNoLen");
                  valCtrl = document.all("txtIntchgCtlNo");
              }

              if (ctrl.id == "DataIntchgCtlNo" || ctrl.id == "txtFuncGrpCtlNo") {
                  lenCtrl = document.all("DataIntchgCtlNo");
                  valCtrl = document.all("txtFuncGrpCtlNo");
              }

              if (ctrl.id == "TsetCtlNoLen" || ctrl.id == "TsetCtlNo") {
                  lenCtrl = document.all("TsetCtlNoLen");
                  valCtrl = document.all("TsetCtlNo");
              }

              if (!isNaN(lenCtrl.value) && !isNaN(valCtrl.value)) {
                  var len = parseInt(lenCtrl.value, 10);
                  var val = parseInt(valCtrl.value, 10);

                  if (isNaN(val))
                      val = 0;

                  var valLen = val.toString().length;

                  for (var i = valLen; i < len; i++)
                      val = "0" + val;

                  valCtrl.value = val;
              }
          }

          function SetActiveMenu(id) {
              $.ajax({
                  type: "POST",
                  url: "../WebDefault.aspx/setActiveMenu",
                  data: '{id: "' + id + '" }',
                  contentType: "application/json; charset=utf-8",
                  dataType: "json",
                  success: function(response) { },
                  failure: function(response) {
                  }
              });

          }
      </script>
   </head>
   <body>
      <form id="Form1" method="post" runat="server" class="form-horizontal">
         <%--<nav class="navbar navbar-inverse navbar-fixed-top" role="navigation">
            <div class="navbar-header">
               <a href="home" class="logo"><img src="<%= Page.ResolveUrl("~/images/logo.png") %>" alt="" /></a>
               <a class="navbar-brand navbar-toggle" href="#menu-toggle" id="menu-toggle">
               <span class="icon-bar"></span>
               <span class="icon-bar"></span>
               <span class="icon-bar"></span>
               </a>
               <a href="contactus" class="button_contact"><i aria-hidden="true" class="fa fa-envelope"></i>Contact Us</a>
            </div>
         </nav>--%>
         <div id="wrapper" class="wrapper-tp">
            <!-- Sidebar -->
            <%--<div id="sidebar-wrapper">
               <ul class="gw-nav gw-nav-list">
                  <li class="init-un-active"><a href="home"><span class="gw-menu-text"><i>
                     <img src="<%= Page.ResolveUrl("~/images/home.png") %>" alt="Home" /></i>Dashboard</span>
                     </a>
                  </li>
                  <li id="EDI" onclick="SetActiveMenu(this.id)" class="init-arrow-down" runat="server">
                     <a runat="server" id="lnkEDI" href="javascript:void(0)"><span class="gw-menu-text"><i>
                     <img src="<%= Page.ResolveUrl("~/images/edi.png") %>" alt="EDI" /></i>EDI</span>
                     </a>
                     <ul class="gw-submenu" runat="server" id="ulEDI">
                        <li><a href="parameters"><i aria-hidden="true" class="fa fa-caret-right"></i>EDI System
                           Setup</a> 
                        </li>
                        <li class="active"><a href="tplist"><i aria-hidden="true" class="fa fa-caret-right">
                           </i>Trading Partner</a> 
                        </li>
                        <li><a href="inbound"><i aria-hidden="true" class="fa fa-caret-right"></i>Processing</a>
                        </li>
                        <li><a href="transset"><i aria-hidden="true" class="fa fa-caret-right"></i>Dictionary
                           Maintenance</a> 
                        </li>
                        <li><a href="asn"><i aria-hidden="true" class="fa fa-caret-right"></i>ASN Maintenance</a>
                        </li>
                        <li><a href="purgeedi"><i aria-hidden="true" class="fa fa-caret-right"></i>Document
                           Manager</a> 
                        </li>
                        <li><a href="setupcomm"><i aria-hidden="true" class="fa fa-caret-right"></i>Communications</a>
                        </li>
                     </ul>
                  </li>
                  <li id="VR" onclick="SetActiveMenu(this.id)" class="init-arrow-down">
                     <a href="javascript:void(0)">
                     <span class="gw-menu-text"><i>
                     <img src="<%= Page.ResolveUrl("~/images/vendor.png") %>" alt="Vendor Release" /></i>Vendor
                     Release</span></a>
                     <ul class="gw-submenu">
                        <li><a href="vendoroutbound"><i aria-hidden="true" class="fa fa-caret-right"></i>Vendor
                           EDI Process</a> 
                        </li>
                     </ul>
                  </li>
                  <li>
                     <a href="errorlog">
                        <i aria-hidden="true" class="fa fa-exclamation-triangle fa-error-log">
                        </i>Error Log&nbsp;
                        <asp:Label ID="lblErrorCount" runat="server"></asp:Label>
                     </a>
                  </li>
               </ul>
            </div>--%>
            <!-- /#sidebar-wrapper -->
            <!-- Page Content -->
            <div id="page-content-wrapper">
               <div class="page_heading page_heading_new" style="margin-left:0px;width:99%;padding:0px;">
                  <h1 id="headerTitle" runat="server">
                  </h1>
               </div>
            </div>
            <div class="main_content">
               <div class="content_box atw-p0 content_box_new" style="margin-left:-5px;margin-top:20px;height:100%;">
                  <div>
                     <!-- Nav tabs -->
                     <ul class="nav nav-tabs erp_tabs" role="tablist">
                        <li role="presentation" class="active"><a href="frmTradingPartnerList.aspx">General</a></li>
                        <li><a href="frmmapfilemaintxml.aspx">Inbound Map</a></li>
                        <li><a href="frmmapfilemaintout.aspx">Outbound Map</a></li>
                        <li><a href="frmcontactinfo.aspx">Contact Info</a></li>
                        <li><a href="frmspecialfields.aspx">Special Fields</a></li>
                    </ul>
                     <div class="tab-content erp_tab_content">
                        <!--General Info-->
                        <div role="tabpanel" class="tab-pane fade in active" id="tblMain" runat="server">
                           <div class="col-sm-12 atw-cta">
                              <asp:ImageButton ID="btnSave" AlternateText="Save" runat="server" ImageUrl="~/images/save.png">
                              </asp:ImageButton>
                              <asp:ImageButton ID="btnClear" runat="server" CausesValidation="false" ImageUrl="~/images/clear.png">
                              </asp:ImageButton>
                              <asp:ImageButton ID="btnDelete" runat="server" CausesValidation="false" ImageUrl="~/images/delete.png">
                              </asp:ImageButton>
                              <a class="btn btn-print print_rgt_btn" href="frmTradingPartnerList.aspx">Back</a>
                              <a id="lnkPrint" class="btn btn-print print_rgt_btn" href="../FormReport.aspx?Tp" style="margin-right:5px;">Print</a>
                              <button id="btnToTop" title="Go to top" class="btn-top">
                              <i class="fa fa-chevron-up"></i>
                              </button>
                           </div>
                           <asp:Label ID="lblError" runat="server" ForeColor="Red" EnableViewState="false" Font-Size="10pt"
                              Font-Bold="True"></asp:Label>
                           <div class="clearfix">
                           </div>
                           <hr class="hrmrg" />
                           <div class="col-sm-3">
                              <div class="atw-form-group trading_p_section">
                                 <asp:TextBox ID="txtTp" runat="server" CssClass="form-control atw-searchtxtbox" placeholder="&nbsp;" AutoPostBack="True"
                                    MaxLength="10" OnTextChanged="txtTp_TextChanged"></asp:TextBox>
                                 <label class="control-label r_label" for="server">
                                 Trading Partner<span class="asterisk">*</span></label>
                                 <asp:RequiredFieldValidator
                                    ID="rfvTp" runat="server" Display="Dynamic" ControlToValidate="txtTp" ErrorMessage="Trading Partner is required"></asp:RequiredFieldValidator>
                                 <div class="amidivpadd0">
                                    <ami:Lookup ID="TpLookup" runat="server" ImageUrl="../images/search.png" LookUpPostBack="True"
                                       CssClass="search_icon_content atw-searchicon" Sql="select * from EDI00100" CntrlId="txtTp" ControlId="txtTp"
                                       LkSql="select * from EDI00100"></ami:Lookup>
                                 </div>
                              </div>
                           </div>
                           <div class="col-sm-3">
                              <div class="atw-form-group">
                                 <asp:TextBox ID="txtName" runat="server" CssClass="form-control" placeholder="&nbsp;" MaxLength="35"></asp:TextBox>
                                 <label class="control-label r_label" for="server">
                                 Name</label>
                              </div>
                           </div>
                           <div class="col-sm-3">
                              <div class="atw-form-group">
                                 <asp:TextBox ID="txtAddr1" runat="server" CssClass="form-control" placeholder="&nbsp;" MaxLength="30"></asp:TextBox>
                                 <label class="control-label r_label" for="server">
                                 Address1</label>
                              </div>
                           </div>
                           <div class="col-sm-3">
                              <div class="atw-form-group">
                                 <asp:TextBox ID="txtAddr2" runat="server" CssClass="form-control" placeholder="&nbsp;" MaxLength="30"></asp:TextBox>
                                 <label class="control-label r_label" for="server">
                                 Address2</label>
                              </div>
                           </div>
                           <div class="clearfix"></div>
                           <div class="col-sm-3">
                              <div class="atw-form-group">
                                 <asp:TextBox ID="txtAddr3" runat="server" CssClass="form-control" placeholder="&nbsp;" MaxLength="30"></asp:TextBox>
                                 <label class="control-label r_label" for="server">
                                 Address3</label>
                              </div>
                           </div>
                           
                           <div class="col-sm-3">
                              <div class="atw-form-group">
                                 <asp:TextBox ID="txtCity" runat="server" CssClass="form-control" placeholder="&nbsp;" MaxLength="20"></asp:TextBox>
                                 <label class="control-label r_label" for="server">
                                 City</label>
                              </div>
                           </div>
                           <div class="col-sm-3">
                              <div class="atw-form-group">
                                 <asp:TextBox ID="txtState" runat="server" CssClass="form-control" placeholder="&nbsp;" MaxLength="2"></asp:TextBox>
                                 <label class="control-label r_label" for="db">
                                 State</label>
                              </div>
                           </div>
                           <div class="col-sm-3">
                              <div class="atw-form-group">
                                 <asp:TextBox ID="txtZip" runat="server" CssClass="form-control" placeholder="&nbsp;" MaxLength="10"></asp:TextBox>
                                 <label class="control-label r_label" for="db">
                                 Zip</label>
                              </div>
                           </div>
                           <div class="clearfix">
                           </div>
                           <div class="col-sm-2">
                              <div class="atw-form-group">
                                 <asp:TextBox ID="txtType" runat="server" CssClass="form-control" placeholder="&nbsp;" MaxLength="5"></asp:TextBox>
                                 <label class="control-label r_label" for="db">
                                 Header Type</label>
                                 <asp:RequiredFieldValidator
                                    ID="rfvType" runat="server" InitialValue="" Display="None" Enabled="true" ControlToValidate="txtType"
                                    CssClass="m_sign" ErrorMessage="- Header Type is required">*</asp:RequiredFieldValidator>
                              </div>
                           </div>
                           <div class="col-sm-2">
                              <div class="atw-form-group">
                                 <asp:TextBox ID="txtVan" runat="server" CssClass="form-control" placeholder="&nbsp;" MaxLength="10"></asp:TextBox>
                                 <label class="control-label r_label" for="db">
                                 Van/Network<span class="asterisk">*</span></label>
                                 <asp:RequiredFieldValidator
                                    ID="rfvVan" runat="server" Display="Dynamic" ControlToValidate="txtVan" ErrorMessage="Van/Network is required"></asp:RequiredFieldValidator>
                              </div>
                           </div>
                           <div class="col-sm-2">
                              <div class="atw-form-group">
                                 <asp:TextBox ID="txtAuthQual" runat="server" CssClass="form-control" placeholder="&nbsp;" MaxLength="2"></asp:TextBox>
                                 <label class="control-label r_label" for="db">
                                 Auth Qual<span class="asterisk">*</span></label>
                                 <asp:RequiredFieldValidator
                                    ID="rfvAuthQual" runat="server" Display="Dynamic" ControlToValidate="txtAuthQual" ErrorMessage="Auth Qual is required"></asp:RequiredFieldValidator>
                              </div>
                           </div>
                           <div class="col-sm-2">
                              <div class="atw-form-group">
                                 <asp:TextBox ID="txtAuthInfo" runat="server" CssClass="form-control" placeholder="&nbsp;" MaxLength="10"></asp:TextBox>
                                 <label class=" control-label r_label" for="db">
                                 Auth Info</label>
                              </div>
                           </div>
                           <div class="col-sm-2">
                              <div class="atw-form-group">
                                 <asp:TextBox ID="txtSecQual" runat="server" CssClass="form-control" placeholder="&nbsp;" MaxLength="2"></asp:TextBox>
                                 <label class="control-label r_label" for="db">
                                 Sec Qual<span class="asterisk">*</span></label>
                                 <asp:RequiredFieldValidator ID="rfvSecQual" runat="server" Display="Dynamic" ControlToValidate="txtSecQual" ErrorMessage="Sec Qual is required"></asp:RequiredFieldValidator>
                              </div>
                           </div>
                           <div class="col-sm-2">
                              <div class="atw-form-group">
                                 <asp:TextBox ID="txtSecInfo" runat="server" CssClass="form-control" placeholder="&nbsp;" MaxLength="10"></asp:TextBox>
                                 <label class="control-label r_label" for="db">
                                 Sec Info</label>
                              </div>
                           </div>
                           <div class="clearfix">
                           </div>
                           
                           
                           <hr class="hrmrg" />
                           <div class="col-lg-3 col-sm-6">
                              <div class="form-group">
                                 <label class="col-lg-12 control-label r_label" for="db">
                                 Intchg Std Id<span class="asterisk">*</span></label>
                                 <div class="col-lg-8">
                                    <asp:TextBox ID="txtIntchgStdId" runat="server" CssClass="form-control" placeholder="&nbsp;" MaxLength="1"></asp:TextBox>
                                    <asp:RequiredFieldValidator
                                       ID="rfvIntchgStdId" runat="server" Display="Dynamic" ControlToValidate="txtIntchgStdId" ErrorMessage="Intchg Std Id is required"></asp:RequiredFieldValidator>
                                 </div>
                              </div>
                           </div>
                           <div class="col-lg-3 col-sm-6">
                              <div class="form-group">
                                 <label class="col-lg-12 control-label r_label" for="db">
                                 Intchg Version<span class="asterisk">*</span></label>
                                 <div class="col-lg-8">
                                    <asp:TextBox ID="txtIntchgVersion" runat="server" CssClass="form-control" MaxLength="5"></asp:TextBox>
                                    <asp:RequiredFieldValidator
                                       ID="rfvIntchgVersion" runat="server" Display="Dynamic" ControlToValidate="txtIntchgVersion" ErrorMessage="Intchg Version is required"></asp:RequiredFieldValidator>
                                 </div>
                              </div>
                           </div>
                           <div class="col-lg-3 col-sm-6">
                              <div class="form-group">
                                 <label class="col-lg-12 control-label r_label" for="db">
                                 Status Ind<span class="asterisk">*</span></label>
                                 <div class="col-lg-8">
                                    <asp:TextBox ID="txtStatusInd" runat="server" CssClass="form-control" MaxLength="1"></asp:TextBox>
                                    <asp:RequiredFieldValidator
                                       ID="rfvStatusInd" runat="server" Display="Dynamic" ControlToValidate="txtStatusInd" ErrorMessage="Status Ind is required"></asp:RequiredFieldValidator>
                                 </div>
                              </div>
                           </div>
                           <div class="col-lg-3 col-sm-6">
                              <div class="form-group">
                                 <label class="col-lg-12 control-label r_label" for="db">
                                 Mfg Source<span class="asterisk">*</span></label>
                                 <div class="col-lg-8">
                                    <asp:TextBox ID="txtMfgSource" runat="server" CssClass="form-control" MaxLength="15"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="Requiredfieldvalidator1" runat="server" ErrorMessage="Mfg Source is required" ControlToValidate="txtMfgSource" Display="Dynamic"></asp:RequiredFieldValidator>
                                 </div>
                              </div>
                           </div>
                           <div class="clearfix">
                           </div>
                           <div class="col-lg-3 col-sm-6">
                              <div class="form-group">
                                 <label class="col-lg-12 control-label r_label" for="db">
                                 Ack Req<span class="asterisk">*</span></label>
                                 <div class="col-lg-8">
                                    <asp:TextBox ID="txtAckReq" runat="server" CssClass="form-control" MaxLength="1"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvAckReq" runat="server" ErrorMessage="Ack Req is required"
                                       ControlToValidate="txtAckReq" Display="Dynamic" ></asp:RequiredFieldValidator>
                                 </div>
                              </div>
                           </div>
                           <div class="col-lg-3 col-sm-6">
                              <div class="form-group">
                                 <label class="col-lg-12 control-label r_label" for="db">
                                 Resp Agency Code<span class="asterisk">*</span></label>
                                 <div class="col-lg-8">
                                    <asp:TextBox ID="txtRespAgencyCode" runat="server" CssClass="form-control" MaxLength="2"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvRespAgencyCode" runat="server" ErrorMessage="Resp Agency Code is required"
                                       ControlToValidate="txtRespAgencyCode" Display="Dynamic"></asp:RequiredFieldValidator>
                                 </div>
                              </div>
                           </div>
                           <div class="col-lg-3 col-sm-6">
                              <div class="form-group">
                                 <label class="col-lg-12 control-label r_label" for="db">
                                 Cat In Files</label>
                                 <div class="col-lg-8">
                                    <asp:DropDownList ID="CatInFiles" runat="server" CssClass="dropdown">
                                       <asp:ListItem Value="Y">Yes</asp:ListItem>
                                       <asp:ListItem Value="N" Selected="True">No</asp:ListItem>
                                    </asp:DropDownList>
                                 </div>
                              </div>
                           </div>
                           <div class="col-lg-3 col-sm-6">
                              <div class="form-group">
                                 <label class="col-lg-12 control-label r_label" for="db">
                                 Out File Name<span class="asterisk">*</span></label>
                                 <div class="col-lg-8">
                                    <asp:TextBox ID="OutboundFileName" runat="server" CssClass="form-control" MaxLength="10"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvOutboundFileName" runat="server" ErrorMessage="Outbound File Name is required"
                                       ControlToValidate="OutboundFileName" Display="Dynamic"></asp:RequiredFieldValidator>
                                 </div>
                              </div>
                           </div>
                           <div class="clearfix">
                           </div>
                           <hr class="hrmrg atw-mr5" />
                           <div class="col-sm-12">
                              <h6 class="sub_heading sub_heading_new atw-subheading">
                                 Data Separators
                              </h6>
                           </div>
                           <div class="col-md-4">
                              <div class="atw-form-group">
                                 
                                    <asp:TextBox ID="txtSegTerm" runat="server" CssClass="form-control" placeholder="&nbsp;" MaxLength="3"></asp:TextBox>
                                    <label class="control-label r_label" for="db">
                                 Seg Term<span class="asterisk">*</span></label>
                                 
                                    <asp:RequiredFieldValidator
                                       ID="rfvSegTerm" runat="server" Display="Dynamic" ControlToValidate="txtSegTerm" ErrorMessage="Seg Term is required"></asp:RequiredFieldValidator>
                                 
                              </div>
                           </div>
                           <div class="col-md-4">
                              <div class="atw-form-group">
                                 
                                 
                                    <asp:TextBox ID="txtElemSep" runat="server" CssClass="form-control" placeholder="&nbsp;" MaxLength="3"></asp:TextBox>
                                    <label class="control-label r_label" for="db">
                                 Elem Sep<span class="asterisk">*</span></label>
                                    <asp:RequiredFieldValidator
                                       ID="rfvElemSep" runat="server" Display="Dynamic" ControlToValidate="txtElemSep" ErrorMessage="Elem Sep is required"></asp:RequiredFieldValidator>
                                 
                              </div>
                           </div>
                           <div class="col-md-4">
                              <div class="atw-form-group">
                                 
                                
                                    <asp:TextBox ID="txtSubElemSep" runat="server" CssClass="form-control" placeholder="&nbsp;"  MaxLength="3"></asp:TextBox>
                                    <label class="col-lg-4 control-label r_label" for="db">
                                 Sub Elem Sep<span class="asterisk">*</span></label>
                                    <asp:RequiredFieldValidator
                                       ID="rfvSubElemSep" runat="server" Display="Dynamic" ControlToValidate="txtSubElemSep" ErrorMessage="Sub Elem Sep is required"></asp:RequiredFieldValidator>
                                
                              </div>
                           </div>
                           <div class="clearfix">
                           </div>
                           <hr class="hrmrg" />
                           <div class="col-lg-6">
                              <label class="col-xs-4 control-label r_label" for="db">
                              </label>
                              <div class="col-xs-4">
                                 <p class="sub_heading_small">
                                    Length
                                 </p>
                              </div>
                              <div class="col-xs-3">
                                 <p class="sub_heading_small">
                                    Value
                                 </p>
                              </div>
                           
                           <div class="clearfix">
                           </div>
                           <div class="">
                              <div class="form-group">
                                 <label class="col-xs-4 control-label r_label" for="db">
                                 Intchg Ctl No<span class="asterisk">*</span></label>
                                 <div class="col-xs-4">
                                    <asp:TextBox ID="IntchgCtlNoLen" runat="server" CssClass="form-control" MaxLength="2"></asp:TextBox>
                                    <asp:RegularExpressionValidator
                                       ID="Regularexpressionvalidator2" runat="server" Display="Dynamic" ControlToValidate="IntchgCtlNoLen" ErrorMessage="Intchg Ctl No Length is not valid number" ValidationExpression="^[+-]?\d{1,2}$"></asp:RegularExpressionValidator>
                                 </div>
                                 <div class="col-xs-4">
                                    <asp:TextBox ID="txtIntchgCtlNo" runat="server" CssClass="form-control" MaxLength="18"></asp:TextBox>
                                    <asp:RegularExpressionValidator
                                       ID="revIntchgCtlNo" runat="server" Display="Dynamic" ControlToValidate="txtIntchgCtlNo" ErrorMessage="Intchg Ctl No is not valid number" ValidationExpression="^\d{1,18}$"></asp:RegularExpressionValidator>
                                    <asp:RequiredFieldValidator
                                       ID="rfvIntchgCtlNo" runat="server" Display="Dynamic" ControlToValidate="txtIntchgCtlNo" ErrorMessage="Intchg Ctl No is required"></asp:RequiredFieldValidator>
                                 </div>
                              </div>
                           </div>
                           
                           <div class="clearfix">
                           </div>
                           <div class="">
                              <div class="form-group">
                                 <label class="col-md-4 col-xs-12 control-label r_label" for="db">
                                 Func Grp Ctl No<span class="asterisk">*</span></label>
                                 <div class="col-md-4 col-xs-6">
                                    <asp:TextBox ID="DataIntchgCtlNo" runat="server" CssClass="form-control" MaxLength="2"></asp:TextBox>
                                    <asp:RegularExpressionValidator
                                       ID="Regularexpressionvalidator3" runat="server" Display="Dynamic" ControlToValidate="DataIntchgCtlNo" ErrorMessage="Func Grp Ctl No Len is not valid number" ValidationExpression="^[+-]?\d{1,2}$"></asp:RegularExpressionValidator>
                                 </div>
                                 <div class="col-md-4 col-xs-6">
                                    <asp:TextBox ID="txtFuncGrpCtlNo" runat="server" CssClass="form-control" MaxLength="18"></asp:TextBox>
                                    <asp:RegularExpressionValidator
                                       ID="revFuncGrpCtlNo" runat="server" Display="Dynamic" ControlToValidate="txtFuncGrpCtlNo" ErrorMessage="Func Grp Ctl No is not valid number" ValidationExpression="^\d{1,18}$"></asp:RegularExpressionValidator>
                                    <asp:RequiredFieldValidator
                                       ID="rfvFuncGrpCtlNo" runat="server" Display="Dynamic" ControlToValidate="txtFuncGrpCtlNo" ErrorMessage="Func Grp Ctl No is required"></asp:RequiredFieldValidator>
                                 </div>
                              </div>
                           </div>
                           
                           <div class="clearfix">
                           </div>
                           <div class="">
                              <div class="form-group">
                                 <label class="col-xs-4 control-label r_label" for="db">
                                 Tset Ctl No<span class="asterisk">*</span></label>
                                 <div class="col-xs-4">
                                    <asp:TextBox ID="TsetCtlNoLen" runat="server" CssClass="form-control" MaxLength="2"></asp:TextBox>
                                    <asp:RegularExpressionValidator
                                       ID="Regularexpressionvalidator4" runat="server" Display="Dynamic" ControlToValidate="TsetCtlNoLen" ErrorMessage="Tset Ctl No Len is not valid number" ValidationExpression="^[+-]?\d{1,2}$"></asp:RegularExpressionValidator>
                                 </div>
                                 <div class="col-xs-4">
                                    <asp:TextBox ID="TsetCtlNo" runat="server" CssClass="form-control" MaxLength="18"></asp:TextBox>
                                    <asp:RegularExpressionValidator
                                       ID="Regularexpressionvalidator1" runat="server" Display="Dynamic" ControlToValidate="TsetCtlNo" ErrorMessage="Tset Ctl No is not valid number" ValidationExpression="^\d{1,18}$"></asp:RegularExpressionValidator>
                                    <asp:RequiredFieldValidator
                                       ID="Requiredfieldvalidator2" runat="server" Display="Dynamic" ControlToValidate="TsetCtlNo" ErrorMessage="Tset Ctl No is required"></asp:RequiredFieldValidator>
                                 </div>
                              </div>
                           </div>
                           
                           <div class="clearfix">
                           </div>
                           <div class="">
                              <div class="form-group">
                                 <label class="col-xs-4 control-label r_label" for="db">
                                 No of Inc Grps Len<span class="asterisk">*</span></label>
                                 <div class="col-xs-4">
                                    <asp:TextBox ID="NoOfIncGrps" runat="server" CssClass="form-control" MaxLength="18"></asp:TextBox>
                                    <asp:RegularExpressionValidator
                                       ID="Regularexpressionvalidator5" runat="server" Display="Dynamic" ControlToValidate="NoOfIncGrps" ErrorMessage="No Of Inc Grps Len is not valid number" ValidationExpression="^[+-]?\d{1,2}$"></asp:RegularExpressionValidator>
                                 </div>
                                 <div class="col-xs-4 sub_txt">
                                    [For IEA01 Length]
                                 </div>
                              </div>
                           </div>
                           <div class="clearfix">
                           </div>
                           <div class="">
                              <div class="form-group">
                                 <label class="col-xs-4 control-label r_label" for="db">
                                 Intchg Date Mask</label>
                                 <div class="col-xs-4">
                                    <asp:TextBox ID="DataIntchgDate" runat="server" CssClass="form-control" MaxLength="18"></asp:TextBox>
                                 </div>
                                 <div class="col-xs-4 sub_txt">
                                    [GS Date FMT]
                                 </div>
                              </div>
                           </div>
                           
                           <div class="clearfix">
                           </div>
                           </div>
                           
                           <div class="col-lg-6">
                              <label class="col-sm-3 control-label" for="server">
                              </label>
                              <div class="col-sm-4 r_sub_heading">
                                 <p class="sub_heading_small">
                                    Our
                                 </p>
                              </div>
                              <div class="col-sm-4 r_sub_heading">
                                 <p class="sub_heading_small">
                                    Their
                                 </p>
                              </div>
                           
                          
                          
                              <div class="form-group">
                                 <label class="col-sm-3 control-label" for="server">
                                 Intchg Id Qual
                                 </label>
                                 <div class="col-sm-4">
                                    <asp:TextBox ID="txtOurIntchgIdQual" runat="server" CssClass="form-control" MaxLength="2"></asp:TextBox>
                                 </div>
                             
                                 <div class="col-sm-4">
                                    <asp:TextBox ID="txtTheirIntchgIdQual" runat="server" CssClass="form-control" MaxLength="2"></asp:TextBox>
                                 </div>
                              </div>
                           
                              <div class="form-group">
                                 <label class="col-sm-3 control-label" for="server">
                                 Intchg Id
                                 </label>
                                 <div class="col-sm-4">
                                    <asp:TextBox ID="txtOurIntchgId" runat="server" CssClass="form-control" MaxLength="15"></asp:TextBox>
                                 </div>
                              
                                
                                 <div class="col-sm-4">
                                    <asp:TextBox ID="txtTheirIntchgId" runat="server" CssClass="form-control" MaxLength="15"></asp:TextBox>
                                 </div>
                              </div>
                           
                           
                              <div class="form-group">
                                 <label class="col-sm-3 control-label" for="server">
                                 Apple Id</label>
                                 <div class="col-sm-4">
                                    <asp:TextBox ID="txtOurApplId" runat="server" CssClass="form-control" MaxLength="12"></asp:TextBox>
                                 </div>
                              
                                 <div class="col-sm-4">
                                    <asp:TextBox ID="txtTheirApplId" runat="server" CssClass="form-control" MaxLength="12"></asp:TextBox>
                                 </div>
                              </div>
                           </div>
                           <div class="clearfix">
                           </div>
                           <hr class="hrmrg" />
                           <div class="action_btn">
                              <asp:ImageButton ID="btnFirst" runat="server" CausesValidation="false" ImageUrl="../images/previous_1.png" Visible= "false">
                              </asp:ImageButton>
                              <asp:ImageButton ID="btnPrevious" runat="server" CausesValidation="false" ImageUrl="../images/previous.png" Visible= "false">
                              </asp:ImageButton>
                              <asp:ImageButton ID="btnNext" runat="server" CausesValidation="false" ImageUrl="../images/next.png" Visible= "false">
                              </asp:ImageButton>
                              <asp:ImageButton ID="btnLast" runat="server" CausesValidation="false" ImageUrl="../images/next_1.png" Visible= "false">
                              </asp:ImageButton>
                           </div>
                        </div>
                     </div>
                  </div>
               </div>
            </div>
            <%--<asp:validationsummary id="ValidationSummary1" runat="server" ShowMessageBox="True" DisplayMode="List"
               ShowSummary="False" HeaderText="The following errors were found:"></asp:validationsummary>--%>
           <%-- <footer>© 2016 . All rights reserved. </footer>--%>
            <!-- /#page-content-wrapper -->
         </div>
         <!-- /#wrapper -->
         <!-- Bootstrap core JavaScript
            ================================================== -->
         <!-- Placed at the end of the document so the pages load faster -->
         <!-- Just for debugging purposes. Don't actually copy these 2 lines! -->
         <!--[if lt IE 9]><script src="js/ie8-responsive-file-warning.js"></script><![endif]-->
         <script type="text/javascript" src="<%= Page.ResolveUrl("~/js/ie-emulation-modes-warning.js")%>"></script>
         <!-- HTML5 shim and Respond.js for IE8 support of HTML5 elements and media queries -->
         <!--[if lt IE 9]>
         <script src="https://oss.maxcdn.com/html5shiv/3.7.2/html5shiv.min.js"></script>
         <script src="https://oss.maxcdn.com/respond/1.4.2/respond.min.js"></script>
         <![endif]-->
         <script type="text/javascript" src="<%= Page.ResolveUrl("~/js/jquery-2.2.3.min.js")%>"></script>
         <script type="text/javascript">             window.jQuery || document.write('<script src="<%= Page.ResolveUrl("~/js/jquery.min.js")%>"><\/script>')</script>
         <script type="text/javascript" src="<%= Page.ResolveUrl("~/js/bootstrap.min.js")%>"></script>
         <script type="text/javascript" src="<%= Page.ResolveUrl("~/js/menu.js")%>"></script>
         <!-- IE10 viewport hack for Surface/desktop Windows 8 bug -->
         <script type="text/javascript" src="<%= Page.ResolveUrl("~/js/comman.js")%>"></script>
         <script type="text/javascript">
             $(document).ready(function() {

                 //set active menu
                 setTimeout(function() {
                     var id = '<%=Session["ActiveMenuId"] %>';
                     //$('.gw-submenu').hide();
                     var ActiveMenu = '<%= Session["MainMenu"]%>';
                     $('#' + id).removeClass('arrow-down');
                     $('#' + id).addClass('arrow-up active');
                     $('#' + id).find('.gw-submenu').show();
                     $("#VR").find(".gw-submenu").hide();

                 }, 1000);

             });
         </script>
      </form>
   </body>
</html>