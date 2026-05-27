using System;
using System.IO;
using System.Reflection;
using System.Security.Policy;           // sam for evidence object
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Text;
using System.Globalization;
using FrontOffice.Components;
using FrontOffice.Edi.Components;
using System.Diagnostics;

namespace FrontOffice.Edi
{
    public partial class frmoutmanual : System.Web.UI.Page
    {

        MasterClass ObjMasterClass = new MasterClass();
        FrontOffice.UserControl.Setpasswords ObjSetpasswords = new FrontOffice.UserControl.Setpasswords();

        protected System.Web.UI.WebControls.Button btnInSchedule;
        protected System.Web.UI.WebControls.Button btnOutSchedule;

        protected DateTime shpDt = new DateTime();
        protected DateTime shipDt = new DateTime();         // ship date
        protected DateTime shipTm = new DateTime();         // ship time

        protected string windTm = "";           // window time from imported file
        protected string shipTo = "";
        protected string plantId = "";          // to add plant id to honda invoices from 862
        protected string asnSrc = "";           // sam 3/23/2011 to flag if ASN data is from 862 or 850                

        protected string ediIntgr = "";         // sam 7/25/2011 for EDI Integration or stand alone
        protected int pk1 = 1;                  // sam 5/7/2012 for Chrysler expendable multi packing list

        protected string prtNum = "";           // SAM 11/10/22 for Hyundai DCR No.
        protected string sidNo = "";
        protected string tpId = "";             // sam added new 4/21/2008
        string SsPo = "";                       // sam added to check if reading from 862 or 850
        string theirAppId = "";                 // sam added 9/16/2008 for Honda MPL

        string elecInv = "";                    // sam 10/8/2014 to check if ASNs need to send 810 invoice

        protected int HLcount;
        protected int prevHLcount;              // sam new 12/16/2014 to correct HL Counts

        protected int HLcountS;                 // sam added new 4/21/2008
        protected int HLcountT;
        protected int HLcountI;
        protected int HLcountO;
        protected int HLcountP;                 // sam 11/10/2014 for new Modine 856 vers. 005010

        protected string prev_HL = "";          // sam 7/24/2012 save previous HL level.

        protected int CPScount;
        protected int Linecount;

        string txtfile = "";

        Object Overlay;
        MethodInfo OverlayInfo;

        private DataSet ds;                     // sam    
        SqlCommandBuilder cmdBuilder;           // sam

        protected System.Data.SqlClient.SqlDataAdapter daHdr;
        protected System.Data.SqlClient.SqlCommand sqlSelectCommand1;
        protected System.Data.SqlClient.SqlCommand sqlInsertCommand1;
        protected System.Data.SqlClient.SqlCommand sqlUpdateCommand1;
        protected System.Data.SqlClient.SqlCommand sqlDeleteCommand1;
        protected System.Data.SqlClient.SqlConnection conn;
        protected System.Data.SqlClient.SqlDataAdapter daDtl;
        protected System.Data.SqlClient.SqlCommand sqlSelectCommand2;
        protected System.Data.SqlClient.SqlCommand sqlInsertCommand2;
        protected System.Data.SqlClient.SqlCommand sqlUpdateCommand2;
        protected System.Data.SqlClient.SqlCommand sqlDeleteCommand2;
        protected bool isSearch = false;

        public string PrivateBinPath { get; set; }

        protected string SortColumn
        {
            get
            {
                object o = ViewState["SortColumn"];
                if (o != null)
                {
                    if (TransMode == "856" && (string)o == "Inv_Advice_No")
                    {
                        //ViewState["SortColumn"] = "Shipper_Num";
                        //ViewState["SortColumn"] = "Create_Date";
                        ViewState["SortColumn"] = "Ship_Date";
                        return "Ship_Date";
                    }
                    if (TransMode == "846" && (string)o == "Ship_Date")
                    {
                        ViewState["SortColumn"] = "Inv_Advice_No";
                        return "Inv_Advice_No";
                    }

                    return (string)o;
                }
                else
                    return (TransMode == "856") ? "Ship_Date" : "Inv_Advice_No";
            }
            set
            {
                ViewState["SortColumn"] = value;
            }
        }
        protected bool SortAscend
        {
            get
            {
                object o = ViewState["SortAscend"];
                if (o != null)
                    return (bool)o;
                else
                    return true;
            }
            set
            {
                ViewState["SortAscend"] = value;
            }
        }

        protected string TransMode
        {
            get
            {
                return (string)ViewState["TransMode"];
            }
            set
            {
                ViewState["TransMode"] = value;
            }
        }

        protected DataGrid DataGridWork
        {
            get
            {
                if (TransMode == "856")
                    return dgShipper;
                else if (TransMode == "846")
                    return dgIA;
                else
                    return new DataGrid();
            }
        }


        protected string SidSrch                                        // SAM NEW 5/19/2015
        {
            get
            {
                object o = ViewState["_SidSrch"];
                return (o != null) ? o.ToString().Trim() : "";
            }
            set
            {
                if (value != null)
                    ViewState["_SidSrch"] = value.Trim();
                else
                    ViewState["_SidSrch"] = "";
            }
        }


        //------------------------------------------------------------------------------------------

        protected void Page_Load(object sender, System.EventArgs e)
        {
            this.Form.Action = Request.RawUrl;
            ImportExportFiles ieFiles = new ImportExportFiles(Server.MapPath(Request.ApplicationPath) + "\\EdiDocs");
            SetExport(ieFiles);
            SetTradingPartner(ieFiles);

            if (IsPostBack)              // first time = false
            {
                SaveSelection();
                BindDataGrid();
                responsiveDatagrid();                
            }
            else
            {
                // sam 7/25/2011 to check if EDI is Integrated with OSI or stand alone.
                ediIntgr = System.Configuration.ConfigurationSettings.AppSettings["Integrated"];

                string intgrComm = System.Configuration.ConfigurationSettings.AppSettings["IntegratedCommunication"];
                if (intgrComm == "N")
                {
                    btnTransmit.Visible = false;
                    LabelCount.Visible = false;
                    btnCancelTransmit.Visible = false;
                }

                Session.Remove("PageId");
                Session.Remove("minLimit");
                Session.Remove("maxLimit");
                Session.Remove("PageSearchId");
                Session.Remove("iminLimit");
                Session.Remove("imaxLimit");
                Session.Remove("RowsCnt");

                btnTransmit.Attributes.Add("onclick", "return EdiTransmit()");                      // transmit button.

                btnCancelTransmit.Attributes.Add("onclick", "return CancelEdiTransmit()");
                Session["RemoveExportClick"] = "0";
                string ProcessOutBoundPwd = ObjSetpasswords.GetSetPasswordValue(SetParamName());
                ViewState["ProcessOutBoundPwd"] = ProcessOutBoundPwd;

                if (!string.IsNullOrEmpty(ProcessOutBoundPwd) && ProcessOutBoundPwd != "")
                {
                    //Display popup for entering password only if password respective column id available in the table EDI41000
                    hdfIsDelete.Value = "0";
                    txtPassword.Focus();
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "popupDisplay", "DisplayPopup(1);", true);
                }
                else
                    pnltblBtn.Visible = true;

            }
            //ShowHideTOC();           

            headerTitle.InnerHtml = "FrontOffice - <a href='../Home.aspx' class='lnkhover'>Home</a> > <a href='frminmanual.aspx' class='lnkhover'>EDI Processing</a> > Outbound";
            //lnkEDI.Attributes.Add("Style", "border-radius:5px;background-color:#0E469F;box-shadow:0 1px 2px 0 rgba(0, 0, 0, 0.7);font-weight:bold;font-size:13px;");
            //ulEDI.Attributes.Add("Style", "display:block;");
            //EDI.Attributes.Add("class", "arrow-up active");
            string returnURL = System.Configuration.ConfigurationSettings.AppSettings["outbound"];
            HttpContext.Current.Session["returnURL"] = returnURL;
        }

        private void responsiveDatagrid()
        {
            try
            {
                if (dgShipper.Items.Count > 0)
                {
                    DataGridItem dataGridHeader = (DataGridItem)dgShipper.Controls[0].Controls[0];
                    dataGridHeader.TableSection = TableRowSection.TableHeader;
                    dgShipper.UseAccessibleHeader = true;                    
                }

                if (dgIA.Items.Count > 0)
                {

                    DataGridItem dataGridHeader = (DataGridItem)dgIA.Controls[0].Controls[0];
                    dataGridHeader.TableSection = TableRowSection.TableHeader;
                    dgIA.UseAccessibleHeader = true;
                }                
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        private void SetExport(ImportExportFiles ieFiles)
        {
            int count = ieFiles.ExportCount();
            LabelCount.Text = string.Format(" {0} file(s) ready to transmit ", count);
            //if(count > 0)
            //	btnExport.Enabled = true;
        }

        private void SetTradingPartner(ImportExportFiles ieFiles)
        {
            List<string> list = ieFiles.TradingPartnerList();
            ddlTp.Items.Clear();
            ddlTp.Items.Add(new ListItem { Text = "-Select-", Value = "" });
            checkboxList.Items.Clear();
            if (list.Count > 0)
            {               
                foreach (string s in list)
                {
                    ddlTp.Items.Add(new ListItem { Text = s,Value = s});
                    checkboxList.Items.Add(new ListItem { Text = s, Value = s });
                }                
            }
        }

        private void SetExport(ImportExportFilesOut ieFiles)
        {
            int count = ieFiles.ExportCount();
            LabelCount.Text = string.Format(" {0} file(s) ready to transmit ", count);
            //if(count > 0)
            //	btnExport.Enabled = true;
        }

        private void SetTradingPartner(ImportExportFilesOut ieFiles)
        {
            List<string> list = ieFiles.TradingPartnerList();
            ddlTp.Items.Clear();
            ddlTp.Items.Add(new ListItem { Text = "-Select-", Value = "" });
            checkboxList.Items.Clear();
            if (list.Count > 0)
            {
                foreach (string s in list)
                {
                    ddlTp.Items.Add(new ListItem { Text = s, Value = s });
                    checkboxList.Items.Add(new ListItem { Text = s, Value = s });
                }
            }
        }


        private void SaveSelection()
        {
            try
            {
                DataTable dt = (DataTable)ViewState["grid"];
                for (int i = 0; i < DataGridWork.Items.Count; i++)
                {
                    ListItemType itemType = DataGridWork.Items[i].ItemType;
                    if (itemType.Equals(ListItemType.Item) || itemType.Equals(ListItemType.AlternatingItem))
                    {
                        CheckBox cb = (CheckBox)DataGridWork.Items[i].Cells[0].FindControl("chbSelect");
                        string key = DataGridItemKey(DataGridWork.Items[i]);
                        if (key != "" && ViewState["grid"] != null)
                        {
                            DataRow[] dtrows = dt.Select(GetFilter(key));
                            if (dtrows.Length > 0)
                            {
                                if (cb.Checked)
                                    dtrows[0]["Selection"] = true;
                                else
                                    dtrows[0]["Selection"] = false;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        #region Data Grid Item Values
        private string DataGridItemKey(DataGridItem dgItem)
        {
            return GetDataGridValue(dgItem, GetKeyIndex());
        }

        private string DataGridItemTpId(DataGridItem dgItem)
        {
            return GetDataGridValue(dgItem, GetTpIdIndex());
        }

        private string DataGridItemFileId(DataGridItem dgItem)
        {
            string url = GetDataGridUrl(dgItem, GetFileIdIndex());
            if (url != null && url != "")
            {
                string[] urlSplit = url.Split(new char[] { '=', '&' });
                if (urlSplit.Length > 1)
                    return urlSplit[1].Trim();
            }
            return "";
        }

        private HyperLink GetDataGridHyperLink(DataGridItem dgItem, int index)
        {
            if (index >= 0)
            {
                if (dgItem.Cells[index].Controls.Count > 0)
                    return (HyperLink)dgItem.Cells[index].Controls[0];
            }
            return null;
        }

        private string GetDataGridValue(DataGridItem dgItem, int index)
        {
            HyperLink hl = GetDataGridHyperLink(dgItem, index);
            if (hl != null)
                return hl.Text.Trim();
            return string.Empty;
        }

        private string GetDataGridUrl(DataGridItem dgItem, int index)
        {
            HyperLink hl = GetDataGridHyperLink(dgItem, index);
            if (hl != null)
                return hl.NavigateUrl.Trim();
            return string.Empty;
        }

        private int GetKeyIndex()
        {
            if (TransMode == "856")
                return 2;
            else if (TransMode == "846")
                return 1;
            else
                return -1;
        }

        private int GetShipDateIndex()
        {
            if (TransMode == "856")
                return 3;
            else if (TransMode == "846")
                return 2;
            else
                return -1;
        }

        private int GetShipToIndex()
        {
            if (TransMode == "856")
                return 5;
            else if (TransMode == "846")
                return 4;
            else
                return -1;
        }

        private int GetTpIdIndex()
        {
            if (TransMode == "856")
                return 6;
            else if (TransMode == "846")
                return 5;
            else
                return -1;
        }

        private int GetFileIdIndex()
        {
            if (TransMode == "856")
                return 7;
            else if (TransMode == "846")
                return 6;
            else
                return -1;
        }

        #endregion

        #region Table Of Contents
        public void banner_TOCClick(object sender, System.EventArgs e)
        {
            //ShowHideTOC();
        }


        #endregion

        #region Web Form Designer generated code
        override protected void OnInit(EventArgs e)
        {

            //
            // CODEGEN: This call is required by the ASP.NET Web Form Designer.
            //
            InitializeComponent();
            conn.ConnectionString = System.Configuration.ConfigurationSettings.AppSettings["cn.ConnectionString"];
            base.OnInit(e);
        }

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.daHdr = new System.Data.SqlClient.SqlDataAdapter();
            this.sqlDeleteCommand1 = new System.Data.SqlClient.SqlCommand();
            this.conn = new System.Data.SqlClient.SqlConnection();
            this.sqlInsertCommand1 = new System.Data.SqlClient.SqlCommand();
            this.sqlSelectCommand1 = new System.Data.SqlClient.SqlCommand();
            this.sqlUpdateCommand1 = new System.Data.SqlClient.SqlCommand();
            this.daDtl = new System.Data.SqlClient.SqlDataAdapter();
            this.sqlDeleteCommand2 = new System.Data.SqlClient.SqlCommand();
            this.sqlInsertCommand2 = new System.Data.SqlClient.SqlCommand();
            this.sqlSelectCommand2 = new System.Data.SqlClient.SqlCommand();
            this.sqlUpdateCommand2 = new System.Data.SqlClient.SqlCommand();

            //this.btnProcess.Click += new System.Web.UI.ImageClickEventHandler(this.btnProcess_Click);         // SAM 3/5/2020 causing Click procedure to run twice
            //this.btnClear.Click += new System.Web.UI.ImageClickEventHandler(this.btnClear_Click);

            //this.btnExport.Click += new System.Web.UI.ImageClickEventHandler(this.btnExport_Click);
            //this.btnTransmit.Click += new System.Web.UI.ImageClickEventHandler(this.btnTransmit_Click);

            this.dgShipper.PageIndexChanged += new System.Web.UI.WebControls.DataGridPageChangedEventHandler(this.dgShipper_PageIndexChanged);
            this.dgShipper.SortCommand += new System.Web.UI.WebControls.DataGridSortCommandEventHandler(this.dgShipper_SortCommand);
            this.dgShipper.ItemDataBound += new System.Web.UI.WebControls.DataGridItemEventHandler(this.dgShipper_ItemDataBound);
            this.dgIA.PageIndexChanged += new System.Web.UI.WebControls.DataGridPageChangedEventHandler(this.dgIA_PageIndexChanged);
            this.dgIA.SortCommand += new System.Web.UI.WebControls.DataGridSortCommandEventHandler(this.dgIA_SortCommand);
            this.dgIA.ItemDataBound += new System.Web.UI.WebControls.DataGridItemEventHandler(this.dgIA_ItemDataBound);
            // 
            // daHdr
            // 
            this.daHdr.DeleteCommand = this.sqlDeleteCommand1;
            this.daHdr.InsertCommand = this.sqlInsertCommand1;
            this.daHdr.SelectCommand = this.sqlSelectCommand1;
            this.daHdr.TableMappings.AddRange(new System.Data.Common.DataTableMapping[] {
																							new System.Data.Common.DataTableMapping("Table", "EDI10005", new System.Data.Common.DataColumnMapping[] {
																																																		new System.Data.Common.DataColumnMapping("Shipper_Num", "Shipper_Num"),
																																																		new System.Data.Common.DataColumnMapping("Invoice_Num", "Invoice_Num"),
																																																		new System.Data.Common.DataColumnMapping("Ship_Date", "Ship_Date"),
																																																		new System.Data.Common.DataColumnMapping("Supplier", "Supplier"),
																																																		new System.Data.Common.DataColumnMapping("Bol_Num", "Bol_Num"),
																																																		new System.Data.Common.DataColumnMapping("Cust_Code", "Cust_Code"),
																																																		new System.Data.Common.DataColumnMapping("Cust_Name", "Cust_Name"),
																																																		new System.Data.Common.DataColumnMapping("Cust_Addr1", "Cust_Addr1"),
																																																		new System.Data.Common.DataColumnMapping("Cust_Addr2", "Cust_Addr2"),
																																																		new System.Data.Common.DataColumnMapping("Cust_City", "Cust_City"),
																																																		new System.Data.Common.DataColumnMapping("Cust_State", "Cust_State"),
																																																		new System.Data.Common.DataColumnMapping("Cust_Zip_Code", "Cust_Zip_Code"),
																																																		new System.Data.Common.DataColumnMapping("Ship_To", "Ship_To"),
																																																		new System.Data.Common.DataColumnMapping("Cust_Ship_To_Name", "Cust_Ship_To_Name"),
																																																		new System.Data.Common.DataColumnMapping("Cust_Ship_To_Addr1", "Cust_Ship_To_Addr1"),
																																																		new System.Data.Common.DataColumnMapping("Cust_Ship_To_Addr2", "Cust_Ship_To_Addr2"),
																																																		new System.Data.Common.DataColumnMapping("Cust_Ship_To_City", "Cust_Ship_To_City"),
																																																		new System.Data.Common.DataColumnMapping("Cust_Ship_To_State", "Cust_Ship_To_State"),
																																																		new System.Data.Common.DataColumnMapping("Cust_Ship_To_Zip_Code", "Cust_Ship_To_Zip_Code"),
																																																		new System.Data.Common.DataColumnMapping("Carrier_Addr1", "Carrier_Addr1"),
																																																		new System.Data.Common.DataColumnMapping("Carrier_Addr2", "Carrier_Addr2"),
																																																		new System.Data.Common.DataColumnMapping("Ship_Via_Code", "Ship_Via_Code"),
																																																		new System.Data.Common.DataColumnMapping("Ship_Via_Desc", "Ship_Via_Desc"),
																																																		new System.Data.Common.DataColumnMapping("Term_Code", "Term_Code"),
																																																		new System.Data.Common.DataColumnMapping("Term_Desc", "Term_Desc"),
																																																		new System.Data.Common.DataColumnMapping("Mfg_Source", "Mfg_Source"),
																																																		new System.Data.Common.DataColumnMapping("Asn_Destination", "Asn_Destination"),
																																																		new System.Data.Common.DataColumnMapping("Asn_Mode", "Asn_Mode"),
																																																		new System.Data.Common.DataColumnMapping("Source", "Source"),
																																																		new System.Data.Common.DataColumnMapping("Container_Weight", "Container_Weight"),
																																																		new System.Data.Common.DataColumnMapping("Total_Containers", "Total_Containers"),
																																																		new System.Data.Common.DataColumnMapping("Total_Gross_Weight", "Total_Gross_Weight"),
																																																		new System.Data.Common.DataColumnMapping("Sales_Tax", "Sales_Tax"),
																																																		new System.Data.Common.DataColumnMapping("Freight", "Freight"),
																																																		new System.Data.Common.DataColumnMapping("Handling", "Handling"),
																																																		new System.Data.Common.DataColumnMapping("Setup_Charge", "Setup_Charge"),
																																																		new System.Data.Common.DataColumnMapping("Sub_Total", "Sub_Total"),
																																																		new System.Data.Common.DataColumnMapping("Other", "Other"),
																																																		new System.Data.Common.DataColumnMapping("Total", "Total"),
																																																		new System.Data.Common.DataColumnMapping("Lines", "Lines"),
																																																		new System.Data.Common.DataColumnMapping("Ship_Code", "Ship_Code"),
																																																		new System.Data.Common.DataColumnMapping("Total_Prim_Containers", "Total_Prim_Containers"),
																																																		new System.Data.Common.DataColumnMapping("Total_Sec_Containers", "Total_Sec_Containers"),
																																																		new System.Data.Common.DataColumnMapping("Bol_Msg_Cd", "Bol_Msg_Cd"),
																																																		new System.Data.Common.DataColumnMapping("Asn_Flag", "Asn_Flag"),
																																																		new System.Data.Common.DataColumnMapping("Asn_Supplier", "Asn_Supplier"),
																																																		new System.Data.Common.DataColumnMapping("Asn_Pickup", "Asn_Pickup"),
																																																		new System.Data.Common.DataColumnMapping("Asn_Deliver", "Asn_Deliver"),
																																																		new System.Data.Common.DataColumnMapping("Abbr_Plt_Name", "Abbr_Plt_Name"),
																																																		new System.Data.Common.DataColumnMapping("Consignee_Code", "Consignee_Code"),
																																																		new System.Data.Common.DataColumnMapping("Consigned_To", "Consigned_To"),
																																																		new System.Data.Common.DataColumnMapping("Delvr_Name", "Delvr_Name"),
																																																		new System.Data.Common.DataColumnMapping("Delvr_Addr1", "Delvr_Addr1"),
																																																		new System.Data.Common.DataColumnMapping("Delvr_Addr2", "Delvr_Addr2"),
																																																		new System.Data.Common.DataColumnMapping("Delvr_Addr3", "Delvr_Addr3"),
																																																		new System.Data.Common.DataColumnMapping("Consolidate", "Consolidate"),
																																																		new System.Data.Common.DataColumnMapping("Aiag_Asn_Flag", "Aiag_Asn_Flag"),
																																																		new System.Data.Common.DataColumnMapping("Ship_Method", "Ship_Method"),
																																																		new System.Data.Common.DataColumnMapping("Ship_Method_Desc", "Ship_Method_Desc"),
																																																		new System.Data.Common.DataColumnMapping("Asn_Plant", "Asn_Plant"),
																																																		new System.Data.Common.DataColumnMapping("Prt_Shipper", "Prt_Shipper"),
																																																		new System.Data.Common.DataColumnMapping("Prt_Bol", "Prt_Bol"),
																																																		new System.Data.Common.DataColumnMapping("Prt_Invoice", "Prt_Invoice"),
																																																		new System.Data.Common.DataColumnMapping("Prt_Export_Paper", "Prt_Export_Paper"),
																																																		new System.Data.Common.DataColumnMapping("Send_Asn", "Send_Asn"),
																																																		new System.Data.Common.DataColumnMapping("Export_Paper", "Export_Paper"),
																																																		new System.Data.Common.DataColumnMapping("Premium_Trans", "Premium_Trans"),
																																																		new System.Data.Common.DataColumnMapping("Window_Time", "Window_Time"),
																																																		new System.Data.Common.DataColumnMapping("Depart_Time", "Depart_Time"),
																																																		new System.Data.Common.DataColumnMapping("Pool_Point", "Pool_Point"),
																																																		new System.Data.Common.DataColumnMapping("Dealer_Direct", "Dealer_Direct"),
																																																		new System.Data.Common.DataColumnMapping("Dealer_Order_Num", "Dealer_Order_Num"),
																																																		new System.Data.Common.DataColumnMapping("Dealer_Code", "Dealer_Code"),
																																																		new System.Data.Common.DataColumnMapping("Carrier_Pro_Num", "Carrier_Pro_Num"),
																																																		new System.Data.Common.DataColumnMapping("Broker_Carrier", "Broker_Carrier"),
																																																		new System.Data.Common.DataColumnMapping("Broker_Scac_Code", "Broker_Scac_Code"),
																																																		new System.Data.Common.DataColumnMapping("Trailer_Num", "Trailer_Num"),
																																																		new System.Data.Common.DataColumnMapping("Airbill_Tracking_Num", "Airbill_Tracking_Num"),
																																																		new System.Data.Common.DataColumnMapping("Dock_Code", "Dock_Code"),
																																																		new System.Data.Common.DataColumnMapping("Line_Feed", "Line_Feed"),
																																																		new System.Data.Common.DataColumnMapping("Kanban", "Kanban"),
																																																		new System.Data.Common.DataColumnMapping("Plant_Code", "Plant_Code"),
																																																		new System.Data.Common.DataColumnMapping("Final_Dest", "Final_Dest"),
																																																		new System.Data.Common.DataColumnMapping("Mixed_Master_Serial_Num", "Mixed_Master_Serial_Num"),
																																																		new System.Data.Common.DataColumnMapping("Aetc_Num", "Aetc_Num"),
																																																		new System.Data.Common.DataColumnMapping("Aetc_Code", "Aetc_Code"),
																																																		new System.Data.Common.DataColumnMapping("Payment_Method", "Payment_Method"),
																																																		new System.Data.Common.DataColumnMapping("Order_Num", "Order_Num"),
																																																		new System.Data.Common.DataColumnMapping("Delivery_Arrival_Date", "Delivery_Arrival_Date"),
																																																		new System.Data.Common.DataColumnMapping("Delivery_Arrival_Time", "Delivery_Arrival_Time"),
																																																		new System.Data.Common.DataColumnMapping("File_Id", "File_Id"),
																																																		new System.Data.Common.DataColumnMapping("Ready_To_Send", "Ready_To_Send"),
																																																		new System.Data.Common.DataColumnMapping("Create_Trans_Set", "Create_Trans_Set"),
																																																		new System.Data.Common.DataColumnMapping("Equipment_Code", "Equipment_Code"),
																																																		new System.Data.Common.DataColumnMapping("Service_Plant", "Service_Plant")})});
            this.daHdr.UpdateCommand = this.sqlUpdateCommand1;
            // 
            // sqlDeleteCommand1
            // 
            this.sqlDeleteCommand1.CommandText = "DELETE FROM EDI10005 WHERE (Shipper_Num = @Original_Shipper_Num) AND (Abbr_Plt_Na" +
                "me = @Original_Abbr_Plt_Name OR @Original_Abbr_Plt_Name IS NULL AND Abbr_Plt_Nam" +
                "e IS NULL) AND (Aetc_Code = @Original_Aetc_Code OR @Original_Aetc_Code IS NULL A" +
                "ND Aetc_Code IS NULL) AND (Aetc_Num = @Original_Aetc_Num OR @Original_Aetc_Num I" +
                "S NULL AND Aetc_Num IS NULL) AND (Aiag_Asn_Flag = @Original_Aiag_Asn_Flag OR @Or" +
                "iginal_Aiag_Asn_Flag IS NULL AND Aiag_Asn_Flag IS NULL) AND (Airbill_Tracking_Nu" +
                "m = @Original_Airbill_Tracking_Num OR @Original_Airbill_Tracking_Num IS NULL AND" +
                " Airbill_Tracking_Num IS NULL) AND (Asn_Deliver = @Original_Asn_Deliver OR @Orig" +
                "inal_Asn_Deliver IS NULL AND Asn_Deliver IS NULL) AND (Asn_Destination = @Origin" +
                "al_Asn_Destination OR @Original_Asn_Destination IS NULL AND Asn_Destination IS N" +
                "ULL) AND (Asn_Flag = @Original_Asn_Flag OR @Original_Asn_Flag IS NULL AND Asn_Fl" +
                "ag IS NULL) AND (Asn_Mode = @Original_Asn_Mode OR @Original_Asn_Mode IS NULL AND" +
                " Asn_Mode IS NULL) AND (Asn_Pickup = @Original_Asn_Pickup OR @Original_Asn_Picku" +
                "p IS NULL AND Asn_Pickup IS NULL) AND (Asn_Plant = @Original_Asn_Plant OR @Origi" +
                "nal_Asn_Plant IS NULL AND Asn_Plant IS NULL) AND (Asn_Supplier = @Original_Asn_S" +
                "upplier OR @Original_Asn_Supplier IS NULL AND Asn_Supplier IS NULL) AND (Bol_Msg" +
                "_Cd = @Original_Bol_Msg_Cd OR @Original_Bol_Msg_Cd IS NULL AND Bol_Msg_Cd IS NUL" +
                "L) AND (Bol_Num = @Original_Bol_Num OR @Original_Bol_Num IS NULL AND Bol_Num IS " +
                "NULL) AND (Broker_Carrier = @Original_Broker_Carrier OR @Original_Broker_Carrier" +
                " IS NULL AND Broker_Carrier IS NULL) AND (Broker_Scac_Code = @Original_Broker_Sc" +
                "ac_Code OR @Original_Broker_Scac_Code IS NULL AND Broker_Scac_Code IS NULL) AND " +
                "(Carrier_Addr1 = @Original_Carrier_Addr1 OR @Original_Carrier_Addr1 IS NULL AND " +
                "Carrier_Addr1 IS NULL) AND (Carrier_Addr2 = @Original_Carrier_Addr2 OR @Original" +
                "_Carrier_Addr2 IS NULL AND Carrier_Addr2 IS NULL) AND (Carrier_Pro_Num = @Origin" +
                "al_Carrier_Pro_Num OR @Original_Carrier_Pro_Num IS NULL AND Carrier_Pro_Num IS N" +
                "ULL) AND (Consigned_To = @Original_Consigned_To OR @Original_Consigned_To IS NUL" +
                "L AND Consigned_To IS NULL) AND (Consignee_Code = @Original_Consignee_Code OR @O" +
                "riginal_Consignee_Code IS NULL AND Consignee_Code IS NULL) AND (Consolidate = @O" +
                "riginal_Consolidate OR @Original_Consolidate IS NULL AND Consolidate IS NULL) AN" +
                "D (Container_Weight = @Original_Container_Weight OR @Original_Container_Weight I" +
                "S NULL AND Container_Weight IS NULL) AND (Create_Trans_Set = @Original_Create_Tr" +
                "ans_Set OR @Original_Create_Trans_Set IS NULL AND Create_Trans_Set IS NULL) AND " +
                "(Cust_Addr1 = @Original_Cust_Addr1 OR @Original_Cust_Addr1 IS NULL AND Cust_Addr" +
                "1 IS NULL) AND (Cust_Addr2 = @Original_Cust_Addr2 OR @Original_Cust_Addr2 IS NUL" +
                "L AND Cust_Addr2 IS NULL) AND (Cust_City = @Original_Cust_City OR @Original_Cust" +
                "_City IS NULL AND Cust_City IS NULL) AND (Cust_Code = @Original_Cust_Code OR @Or" +
                "iginal_Cust_Code IS NULL AND Cust_Code IS NULL) AND (Cust_Name = @Original_Cust_" +
                "Name OR @Original_Cust_Name IS NULL AND Cust_Name IS NULL) AND (Cust_Ship_To_Add" +
                "r1 = @Original_Cust_Ship_To_Addr1 OR @Original_Cust_Ship_To_Addr1 IS NULL AND Cu" +
                "st_Ship_To_Addr1 IS NULL) AND (Cust_Ship_To_Addr2 = @Original_Cust_Ship_To_Addr2" +
                " OR @Original_Cust_Ship_To_Addr2 IS NULL AND Cust_Ship_To_Addr2 IS NULL) AND (Cu" +
                "st_Ship_To_City = @Original_Cust_Ship_To_City OR @Original_Cust_Ship_To_City IS " +
                "NULL AND Cust_Ship_To_City IS NULL) AND (Cust_Ship_To_Name = @Original_Cust_Ship" +
                "_To_Name OR @Original_Cust_Ship_To_Name IS NULL AND Cust_Ship_To_Name IS NULL) A" +
                "ND (Cust_Ship_To_State = @Original_Cust_Ship_To_State OR @Original_Cust_Ship_To_" +
                "State IS NULL AND Cust_Ship_To_State IS NULL) AND (Cust_Ship_To_Zip_Code = @Orig" +
                "inal_Cust_Ship_To_Zip_Code OR @Original_Cust_Ship_To_Zip_Code IS NULL AND Cust_S" +
                "hip_To_Zip_Code IS NULL) AND (Cust_State = @Original_Cust_State OR @Original_Cus" +
                "t_State IS NULL AND Cust_State IS NULL) AND (Cust_Zip_Code = @Original_Cust_Zip_" +
                "Code OR @Original_Cust_Zip_Code IS NULL AND Cust_Zip_Code IS NULL) AND (Dealer_C" +
                "ode = @Original_Dealer_Code OR @Original_Dealer_Code IS NULL AND Dealer_Code IS " +
                "NULL) AND (Dealer_Direct = @Original_Dealer_Direct OR @Original_Dealer_Direct IS" +
                " NULL AND Dealer_Direct IS NULL) AND (Dealer_Order_Num = @Original_Dealer_Order_" +
                "Num OR @Original_Dealer_Order_Num IS NULL AND Dealer_Order_Num IS NULL) AND (Del" +
                "ivery_Arrival_Date = @Original_Delivery_Arrival_Date OR @Original_Delivery_Arriv" +
                "al_Date IS NULL AND Delivery_Arrival_Date IS NULL) AND (Delivery_Arrival_Time = " +
                "@Original_Delivery_Arrival_Time OR @Original_Delivery_Arrival_Time IS NULL AND D" +
                "elivery_Arrival_Time IS NULL) AND (Delvr_Addr1 = @Original_Delvr_Addr1 OR @Origi" +
                "nal_Delvr_Addr1 IS NULL AND Delvr_Addr1 IS NULL) AND (Delvr_Addr2 = @Original_De" +
                "lvr_Addr2 OR @Original_Delvr_Addr2 IS NULL AND Delvr_Addr2 IS NULL) AND (Delvr_A" +
                "ddr3 = @Original_Delvr_Addr3 OR @Original_Delvr_Addr3 IS NULL AND Delvr_Addr3 IS" +
                " NULL) AND (Delvr_Name = @Original_Delvr_Name OR @Original_Delvr_Name IS NULL AN" +
                "D Delvr_Name IS NULL) AND (Depart_Time = @Original_Depart_Time OR @Original_Depa" +
                "rt_Time IS NULL AND Depart_Time IS NULL) AND (Dock_Code = @Original_Dock_Code OR" +
                " @Original_Dock_Code IS NULL AND Dock_Code IS NULL) AND (Equipment_Code = @Origi" +
                "nal_Equipment_Code OR @Original_Equipment_Code IS NULL AND Equipment_Code IS NUL" +
                "L) AND (Export_Paper = @Original_Export_Paper OR @Original_Export_Paper IS NULL " +
                "AND Export_Paper IS NULL) AND (File_Id = @Original_File_Id OR @Original_File_Id " +
                "IS NULL AND File_Id IS NULL) AND (Final_Dest = @Original_Final_Dest OR @Original" +
                "_Final_Dest IS NULL AND Final_Dest IS NULL) AND (Freight = @Original_Freight OR " +
                "@Original_Freight IS NULL AND Freight IS NULL) AND (Handling = @Original_Handlin" +
                "g OR @Original_Handling IS NULL AND Handling IS NULL) AND (Invoice_Num = @Origin" +
                "al_Invoice_Num OR @Original_Invoice_Num IS NULL AND Invoice_Num IS NULL) AND (Ka" +
                "nban = @Original_Kanban OR @Original_Kanban IS NULL AND Kanban IS NULL) AND (Lin" +
                "e_Feed = @Original_Line_Feed OR @Original_Line_Feed IS NULL AND Line_Feed IS NUL" +
                "L) AND (Lines = @Original_Lines OR @Original_Lines IS NULL AND Lines IS NULL) AN" +
                "D (Mfg_Source = @Original_Mfg_Source OR @Original_Mfg_Source IS NULL AND Mfg_Sou" +
                "rce IS NULL) AND (Mixed_Master_Serial_Num = @Original_Mixed_Master_Serial_Num OR" +
                " @Original_Mixed_Master_Serial_Num IS NULL AND Mixed_Master_Serial_Num IS NULL) " +
                "AND (Order_Num = @Original_Order_Num OR @Original_Order_Num IS NULL AND Order_Nu" +
                "m IS NULL) AND (Other = @Original_Other OR @Original_Other IS NULL AND Other IS " +
                "NULL) AND (Payment_Method = @Original_Payment_Method OR @Original_Payment_Method" +
                " IS NULL AND Payment_Method IS NULL) AND (Plant_Code = @Original_Plant_Code OR @" +
                "Original_Plant_Code IS NULL AND Plant_Code IS NULL) AND (Pool_Point = @Original_" +
                "Pool_Point OR @Original_Pool_Point IS NULL AND Pool_Point IS NULL) AND (Premium_" +
                "Trans = @Original_Premium_Trans OR @Original_Premium_Trans IS NULL AND Premium_T" +
                "rans IS NULL) AND (Prt_Bol = @Original_Prt_Bol OR @Original_Prt_Bol IS NULL AND " +
                "Prt_Bol IS NULL) AND (Prt_Export_Paper = @Original_Prt_Export_Paper OR @Original" +
                "_Prt_Export_Paper IS NULL AND Prt_Export_Paper IS NULL) AND (Prt_Invoice = @Orig" +
                "inal_Prt_Invoice OR @Original_Prt_Invoice IS NULL AND Prt_Invoice IS NULL) AND (" +
                "Prt_Shipper = @Original_Prt_Shipper OR @Original_Prt_Shipper IS NULL AND Prt_Shi" +
                "pper IS NULL) AND (Ready_To_Send = @Original_Ready_To_Send OR @Original_Ready_To" +
                "_Send IS NULL AND Ready_To_Send IS NULL) AND (Sales_Tax = @Original_Sales_Tax OR" +
                " @Original_Sales_Tax IS NULL AND Sales_Tax IS NULL) AND (Send_Asn = @Original_Se" +
                "nd_Asn OR @Original_Send_Asn IS NULL AND Send_Asn IS NULL) AND (Service_Plant = " +
                "@Original_Service_Plant OR @Original_Service_Plant IS NULL AND Service_Plant IS " +
                "NULL) AND (Setup_Charge = @Original_Setup_Charge OR @Original_Setup_Charge IS NU" +
                "LL AND Setup_Charge IS NULL) AND (Ship_Code = @Original_Ship_Code OR @Original_S" +
                "hip_Code IS NULL AND Ship_Code IS NULL) AND (Ship_Date = @Original_Ship_Date OR " +
                "@Original_Ship_Date IS NULL AND Ship_Date IS NULL) AND (Ship_Method = @Original_" +
                "Ship_Method OR @Original_Ship_Method IS NULL AND Ship_Method IS NULL) AND (Ship_" +
                "Method_Desc = @Original_Ship_Method_Desc OR @Original_Ship_Method_Desc IS NULL A" +
                "ND Ship_Method_Desc IS NULL) AND (Ship_To = @Original_Ship_To OR @Original_Ship_" +
                "To IS NULL AND Ship_To IS NULL) AND (Ship_Via_Code = @Original_Ship_Via_Code OR " +
                "@Original_Ship_Via_Code IS NULL AND Ship_Via_Code IS NULL) AND (Ship_Via_Desc = " +
                "@Original_Ship_Via_Desc OR @Original_Ship_Via_Desc IS NULL AND Ship_Via_Desc IS " +
                "NULL) AND (Source = @Original_Source OR @Original_Source IS NULL AND Source IS N" +
                "ULL) AND (Sub_Total = @Original_Sub_Total OR @Original_Sub_Total IS NULL AND Sub" +
                "_Total IS NULL) AND (Supplier = @Original_Supplier OR @Original_Supplier IS NULL" +
                " AND Supplier IS NULL) AND (Term_Code = @Original_Term_Code OR @Original_Term_Co" +
                "de IS NULL AND Term_Code IS NULL) AND (Term_Desc = @Original_Term_Desc OR @Origi" +
                "nal_Term_Desc IS NULL AND Term_Desc IS NULL) AND (Total = @Original_Total OR @Or" +
                "iginal_Total IS NULL AND Total IS NULL) AND (Total_Containers = @Original_Total_" +
                "Containers OR @Original_Total_Containers IS NULL AND Total_Containers IS NULL) A" +
                "ND (Total_Gross_Weight = @Original_Total_Gross_Weight OR @Original_Total_Gross_W" +
                "eight IS NULL AND Total_Gross_Weight IS NULL) AND (Total_Prim_Containers = @Orig" +
                "inal_Total_Prim_Containers OR @Original_Total_Prim_Containers IS NULL AND Total_" +
                "Prim_Containers IS NULL) AND (Total_Sec_Containers = @Original_Total_Sec_Contain" +
                "ers OR @Original_Total_Sec_Containers IS NULL AND Total_Sec_Containers IS NULL) " +
                "AND (Trailer_Num = @Original_Trailer_Num OR @Original_Trailer_Num IS NULL AND Tr" +
                "ailer_Num IS NULL) AND (Window_Time = @Original_Window_Time OR @Original_Window_" +
                "Time IS NULL AND Window_Time IS NULL)";
            this.sqlDeleteCommand1.Connection = this.conn;
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Shipper_Num", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Shipper_Num", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Abbr_Plt_Name", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Abbr_Plt_Name", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Aetc_Code", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Aetc_Code", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Aetc_Num", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Aetc_Num", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Aiag_Asn_Flag", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Aiag_Asn_Flag", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Airbill_Tracking_Num", System.Data.SqlDbType.VarChar, 30, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Airbill_Tracking_Num", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Asn_Deliver", System.Data.SqlDbType.VarChar, 12, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Asn_Deliver", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Asn_Destination", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Asn_Destination", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Asn_Flag", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Asn_Flag", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Asn_Mode", System.Data.SqlDbType.VarChar, 3, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Asn_Mode", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Asn_Pickup", System.Data.SqlDbType.VarChar, 12, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Asn_Pickup", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Asn_Plant", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Asn_Plant", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Asn_Supplier", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Asn_Supplier", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Bol_Msg_Cd", System.Data.SqlDbType.VarChar, 2, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Bol_Msg_Cd", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Bol_Num", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Bol_Num", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Broker_Carrier", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Broker_Carrier", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Broker_Scac_Code", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Broker_Scac_Code", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Carrier_Addr1", System.Data.SqlDbType.VarChar, 30, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Carrier_Addr1", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Carrier_Addr2", System.Data.SqlDbType.VarChar, 30, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Carrier_Addr2", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Carrier_Pro_Num", System.Data.SqlDbType.VarChar, 12, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Carrier_Pro_Num", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Consigned_To", System.Data.SqlDbType.VarChar, 30, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Consigned_To", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Consignee_Code", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Consignee_Code", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Consolidate", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Consolidate", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Container_Weight", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Container_Weight", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Create_Trans_Set", System.Data.SqlDbType.VarChar, 3, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Create_Trans_Set", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Cust_Addr1", System.Data.SqlDbType.VarChar, 35, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Cust_Addr1", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Cust_Addr2", System.Data.SqlDbType.VarChar, 35, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Cust_Addr2", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Cust_City", System.Data.SqlDbType.VarChar, 25, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Cust_City", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Cust_Code", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Cust_Code", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Cust_Name", System.Data.SqlDbType.VarChar, 35, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Cust_Name", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Cust_Ship_To_Addr1", System.Data.SqlDbType.VarChar, 35, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Cust_Ship_To_Addr1", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Cust_Ship_To_Addr2", System.Data.SqlDbType.VarChar, 35, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Cust_Ship_To_Addr2", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Cust_Ship_To_City", System.Data.SqlDbType.VarChar, 25, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Cust_Ship_To_City", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Cust_Ship_To_Name", System.Data.SqlDbType.VarChar, 35, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Cust_Ship_To_Name", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Cust_Ship_To_State", System.Data.SqlDbType.VarChar, 6, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Cust_Ship_To_State", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Cust_Ship_To_Zip_Code", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Cust_Ship_To_Zip_Code", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Cust_State", System.Data.SqlDbType.VarChar, 2, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Cust_State", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Cust_Zip_Code", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Cust_Zip_Code", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Dealer_Code", System.Data.SqlDbType.VarChar, 12, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Dealer_Code", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Dealer_Direct", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Dealer_Direct", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Dealer_Order_Num", System.Data.SqlDbType.VarChar, 12, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Dealer_Order_Num", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Delivery_Arrival_Date", System.Data.SqlDbType.DateTime, 8, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Delivery_Arrival_Date", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Delivery_Arrival_Time", System.Data.SqlDbType.DateTime, 8, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Delivery_Arrival_Time", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Delvr_Addr1", System.Data.SqlDbType.VarChar, 30, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Delvr_Addr1", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Delvr_Addr2", System.Data.SqlDbType.VarChar, 30, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Delvr_Addr2", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Delvr_Addr3", System.Data.SqlDbType.VarChar, 30, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Delvr_Addr3", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Delvr_Name", System.Data.SqlDbType.VarChar, 30, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Delvr_Name", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Depart_Time", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Depart_Time", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Dock_Code", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Dock_Code", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Equipment_Code", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Equipment_Code", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Export_Paper", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Export_Paper", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_File_Id", System.Data.SqlDbType.Int, 4, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "File_Id", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Final_Dest", System.Data.SqlDbType.VarChar, 12, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Final_Dest", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Freight", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Freight", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Handling", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Handling", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Invoice_Num", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Invoice_Num", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Kanban", System.Data.SqlDbType.VarChar, 12, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Kanban", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Line_Feed", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Line_Feed", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Lines", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Lines", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Mfg_Source", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Mfg_Source", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Mixed_Master_Serial_Num", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Mixed_Master_Serial_Num", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Order_Num", System.Data.SqlDbType.VarChar, 16, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Order_Num", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Other", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Other", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Payment_Method", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Payment_Method", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Plant_Code", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Plant_Code", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Pool_Point", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Pool_Point", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Premium_Trans", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Premium_Trans", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Prt_Bol", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Prt_Bol", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Prt_Export_Paper", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Prt_Export_Paper", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Prt_Invoice", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Prt_Invoice", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Prt_Shipper", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Prt_Shipper", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Ready_To_Send", System.Data.SqlDbType.VarChar, 5, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Ready_To_Send", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Sales_Tax", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Sales_Tax", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Send_Asn", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Send_Asn", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Service_Plant", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Service_Plant", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Setup_Charge", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Setup_Charge", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Ship_Code", System.Data.SqlDbType.VarChar, 4, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Ship_Code", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Ship_Date", System.Data.SqlDbType.DateTime, 8, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Ship_Date", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Ship_Method", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Ship_Method", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Ship_Method_Desc", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Ship_Method_Desc", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Ship_To", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Ship_To", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Ship_Via_Code", System.Data.SqlDbType.VarChar, 2, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Ship_Via_Code", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Ship_Via_Desc", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Ship_Via_Desc", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Source", System.Data.SqlDbType.VarChar, 12, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Source", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Sub_Total", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Sub_Total", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Supplier", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Supplier", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Term_Code", System.Data.SqlDbType.VarChar, 2, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Term_Code", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Term_Desc", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Term_Desc", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Total", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Total", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Total_Containers", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Total_Containers", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Total_Gross_Weight", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Total_Gross_Weight", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Total_Prim_Containers", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Total_Prim_Containers", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Total_Sec_Containers", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Total_Sec_Containers", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Trailer_Num", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Trailer_Num", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Window_Time", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Window_Time", System.Data.DataRowVersion.Original, null));
            // 
            // conn
            // 
            this.conn.ConnectionString = "workstation id=VITALIYO;packet size=4096;user id=vit;data source=PARTSDEV;persist" +
                " security info=True;initial catalog=RMI;password=vit";
            // 
            // sqlInsertCommand1
            // 
            this.sqlInsertCommand1.CommandText = "INSERT INTO EDI10005(Shipper_Num, Invoice_Num, Ship_Date, Supplier, Bol_Num, Cust" +
                "_Code, Cust_Name, Cust_Addr1, Cust_Addr2, Cust_City, Cust_State, Cust_Zip_Code, " +
                "Ship_To, Cust_Ship_To_Name, Cust_Ship_To_Addr1, Cust_Ship_To_Addr2, Cust_Ship_To" +
                "_City, Cust_Ship_To_State, Cust_Ship_To_Zip_Code, Carrier_Addr1, Carrier_Addr2, " +
                "Ship_Via_Code, Ship_Via_Desc, Term_Code, Term_Desc, Mfg_Source, Asn_Destination," +
                " Asn_Mode, Source, Container_Weight, Total_Containers, Total_Gross_Weight, Sales" +
                "_Tax, Freight, Handling, Setup_Charge, Sub_Total, Other, Total, Lines, Ship_Code" +
                ", Total_Prim_Containers, Total_Sec_Containers, Bol_Msg_Cd, Asn_Flag, Asn_Supplie" +
                "r, Asn_Pickup, Asn_Deliver, Abbr_Plt_Name, Consignee_Code, Consigned_To, Delvr_N" +
                "ame, Delvr_Addr1, Delvr_Addr2, Delvr_Addr3, Consolidate, Aiag_Asn_Flag, Ship_Met" +
                "hod, Ship_Method_Desc, Asn_Plant, Prt_Shipper, Prt_Bol, Prt_Invoice, Prt_Export_" +
                "Paper, Send_Asn, Export_Paper, Premium_Trans, Window_Time, Depart_Time, Pool_Poi" +
                "nt, Dealer_Direct, Dealer_Order_Num, Dealer_Code, Carrier_Pro_Num, Broker_Carrie" +
                "r, Broker_Scac_Code, Trailer_Num, Airbill_Tracking_Num, Dock_Code, Line_Feed, Ka" +
                "nban, Plant_Code, Final_Dest, Mixed_Master_Serial_Num, Aetc_Num, Aetc_Code, Paym" +
                "ent_Method, Order_Num, Delivery_Arrival_Date, Delivery_Arrival_Time, File_Id, Re" +
                "ady_To_Send, Create_Trans_Set, Equipment_Code, Service_Plant) VALUES (@Shipper_N" +
                "um, @Invoice_Num, @Ship_Date, @Supplier, @Bol_Num, @Cust_Code, @Cust_Name, @Cust" +
                "_Addr1, @Cust_Addr2, @Cust_City, @Cust_State, @Cust_Zip_Code, @Ship_To, @Cust_Sh" +
                "ip_To_Name, @Cust_Ship_To_Addr1, @Cust_Ship_To_Addr2, @Cust_Ship_To_City, @Cust_" +
                "Ship_To_State, @Cust_Ship_To_Zip_Code, @Carrier_Addr1, @Carrier_Addr2, @Ship_Via" +
                "_Code, @Ship_Via_Desc, @Term_Code, @Term_Desc, @Mfg_Source, @Asn_Destination, @A" +
                "sn_Mode, @Source, @Container_Weight, @Total_Containers, @Total_Gross_Weight, @Sa" +
                "les_Tax, @Freight, @Handling, @Setup_Charge, @Sub_Total, @Other, @Total, @Lines," +
                " @Ship_Code, @Total_Prim_Containers, @Total_Sec_Containers, @Bol_Msg_Cd, @Asn_Fl" +
                "ag, @Asn_Supplier, @Asn_Pickup, @Asn_Deliver, @Abbr_Plt_Name, @Consignee_Code, @" +
                "Consigned_To, @Delvr_Name, @Delvr_Addr1, @Delvr_Addr2, @Delvr_Addr3, @Consolidat" +
                "e, @Aiag_Asn_Flag, @Ship_Method, @Ship_Method_Desc, @Asn_Plant, @Prt_Shipper, @P" +
                "rt_Bol, @Prt_Invoice, @Prt_Export_Paper, @Send_Asn, @Export_Paper, @Premium_Tran" +
                "s, @Window_Time, @Depart_Time, @Pool_Point, @Dealer_Direct, @Dealer_Order_Num, @" +
                "Dealer_Code, @Carrier_Pro_Num, @Broker_Carrier, @Broker_Scac_Code, @Trailer_Num," +
                " @Airbill_Tracking_Num, @Dock_Code, @Line_Feed, @Kanban, @Plant_Code, @Final_Des" +
                "t, @Mixed_Master_Serial_Num, @Aetc_Num, @Aetc_Code, @Payment_Method, @Order_Num," +
                " @Delivery_Arrival_Date, @Delivery_Arrival_Time, @File_Id, @Ready_To_Send, @Crea" +
                "te_Trans_Set, @Equipment_Code, @Service_Plant); SELECT Shipper_Num, Invoice_Num," +
                " Ship_Date, Supplier, Bol_Num, Cust_Code, Cust_Name, Cust_Addr1, Cust_Addr2, Cus" +
                "t_City, Cust_State, Cust_Zip_Code, Ship_To, Cust_Ship_To_Name, Cust_Ship_To_Addr" +
                "1, Cust_Ship_To_Addr2, Cust_Ship_To_City, Cust_Ship_To_State, Cust_Ship_To_Zip_C" +
                "ode, Carrier_Addr1, Carrier_Addr2, Ship_Via_Code, Ship_Via_Desc, Term_Code, Term" +
                "_Desc, Mfg_Source, Asn_Destination, Asn_Mode, Source, Container_Weight, Total_Co" +
                "ntainers, Total_Gross_Weight, Sales_Tax, Freight, Handling, Setup_Charge, Sub_To" +
                "tal, Other, Total, Lines, Ship_Code, Total_Prim_Containers, Total_Sec_Containers" +
                ", Bol_Msg_Cd, Asn_Flag, Asn_Supplier, Asn_Pickup, Asn_Deliver, Abbr_Plt_Name, Co" +
                "nsignee_Code, Consigned_To, Delvr_Name, Delvr_Addr1, Delvr_Addr2, Delvr_Addr3, C" +
                "onsolidate, Aiag_Asn_Flag, Ship_Method, Ship_Method_Desc, Asn_Plant, Prt_Shipper" +
                ", Prt_Bol, Prt_Invoice, Prt_Export_Paper, Send_Asn, Export_Paper, Premium_Trans," +
                " Window_Time, Depart_Time, Pool_Point, Dealer_Direct, Dealer_Order_Num, Dealer_C" +
                "ode, Carrier_Pro_Num, Broker_Carrier, Broker_Scac_Code, Trailer_Num, Airbill_Tra" +
                "cking_Num, Dock_Code, Line_Feed, Kanban, Plant_Code, Final_Dest, Mixed_Master_Se" +
                "rial_Num, Aetc_Num, Aetc_Code, Payment_Method, Order_Num, Delivery_Arrival_Date," +
                " Delivery_Arrival_Time, File_Id, Ready_To_Send, Create_Trans_Set, Equipment_Code" +
                ", Service_Plant FROM EDI10005 WHERE (Shipper_Num = @Shipper_Num)";
            this.sqlInsertCommand1.Connection = this.conn;
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Shipper_Num", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Shipper_Num", System.Data.DataRowVersion.Current, null));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Invoice_Num", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Invoice_Num", System.Data.DataRowVersion.Current, null));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Ship_Date", System.Data.SqlDbType.DateTime, 8, "Ship_Date"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Supplier", System.Data.SqlDbType.VarChar, 15, "Supplier"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Bol_Num", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Bol_Num", System.Data.DataRowVersion.Current, null));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Cust_Code", System.Data.SqlDbType.VarChar, 10, "Cust_Code"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Cust_Name", System.Data.SqlDbType.VarChar, 35, "Cust_Name"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Cust_Addr1", System.Data.SqlDbType.VarChar, 35, "Cust_Addr1"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Cust_Addr2", System.Data.SqlDbType.VarChar, 35, "Cust_Addr2"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Cust_City", System.Data.SqlDbType.VarChar, 25, "Cust_City"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Cust_State", System.Data.SqlDbType.VarChar, 2, "Cust_State"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Cust_Zip_Code", System.Data.SqlDbType.VarChar, 10, "Cust_Zip_Code"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Ship_To", System.Data.SqlDbType.VarChar, 15, "Ship_To"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Cust_Ship_To_Name", System.Data.SqlDbType.VarChar, 35, "Cust_Ship_To_Name"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Cust_Ship_To_Addr1", System.Data.SqlDbType.VarChar, 35, "Cust_Ship_To_Addr1"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Cust_Ship_To_Addr2", System.Data.SqlDbType.VarChar, 35, "Cust_Ship_To_Addr2"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Cust_Ship_To_City", System.Data.SqlDbType.VarChar, 25, "Cust_Ship_To_City"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Cust_Ship_To_State", System.Data.SqlDbType.VarChar, 6, "Cust_Ship_To_State"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Cust_Ship_To_Zip_Code", System.Data.SqlDbType.VarChar, 10, "Cust_Ship_To_Zip_Code"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Carrier_Addr1", System.Data.SqlDbType.VarChar, 30, "Carrier_Addr1"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Carrier_Addr2", System.Data.SqlDbType.VarChar, 30, "Carrier_Addr2"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Ship_Via_Code", System.Data.SqlDbType.VarChar, 2, "Ship_Via_Code"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Ship_Via_Desc", System.Data.SqlDbType.VarChar, 15, "Ship_Via_Desc"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Term_Code", System.Data.SqlDbType.VarChar, 2, "Term_Code"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Term_Desc", System.Data.SqlDbType.VarChar, 15, "Term_Desc"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Mfg_Source", System.Data.SqlDbType.VarChar, 15, "Mfg_Source"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Asn_Destination", System.Data.SqlDbType.VarChar, 15, "Asn_Destination"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Asn_Mode", System.Data.SqlDbType.VarChar, 3, "Asn_Mode"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Source", System.Data.SqlDbType.VarChar, 12, "Source"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Container_Weight", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Container_Weight", System.Data.DataRowVersion.Current, null));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Total_Containers", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Total_Containers", System.Data.DataRowVersion.Current, null));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Total_Gross_Weight", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Total_Gross_Weight", System.Data.DataRowVersion.Current, null));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Sales_Tax", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Sales_Tax", System.Data.DataRowVersion.Current, null));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Freight", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Freight", System.Data.DataRowVersion.Current, null));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Handling", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Handling", System.Data.DataRowVersion.Current, null));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Setup_Charge", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Setup_Charge", System.Data.DataRowVersion.Current, null));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Sub_Total", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Sub_Total", System.Data.DataRowVersion.Current, null));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Other", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Other", System.Data.DataRowVersion.Current, null));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Total", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Total", System.Data.DataRowVersion.Current, null));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Lines", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Lines", System.Data.DataRowVersion.Current, null));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Ship_Code", System.Data.SqlDbType.VarChar, 4, "Ship_Code"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Total_Prim_Containers", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Total_Prim_Containers", System.Data.DataRowVersion.Current, null));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Total_Sec_Containers", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Total_Sec_Containers", System.Data.DataRowVersion.Current, null));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Bol_Msg_Cd", System.Data.SqlDbType.VarChar, 2, "Bol_Msg_Cd"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Asn_Flag", System.Data.SqlDbType.VarChar, 1, "Asn_Flag"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Asn_Supplier", System.Data.SqlDbType.VarChar, 15, "Asn_Supplier"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Asn_Pickup", System.Data.SqlDbType.VarChar, 12, "Asn_Pickup"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Asn_Deliver", System.Data.SqlDbType.VarChar, 12, "Asn_Deliver"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Abbr_Plt_Name", System.Data.SqlDbType.VarChar, 15, "Abbr_Plt_Name"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Consignee_Code", System.Data.SqlDbType.VarChar, 15, "Consignee_Code"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Consigned_To", System.Data.SqlDbType.VarChar, 30, "Consigned_To"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Delvr_Name", System.Data.SqlDbType.VarChar, 30, "Delvr_Name"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Delvr_Addr1", System.Data.SqlDbType.VarChar, 30, "Delvr_Addr1"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Delvr_Addr2", System.Data.SqlDbType.VarChar, 30, "Delvr_Addr2"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Delvr_Addr3", System.Data.SqlDbType.VarChar, 30, "Delvr_Addr3"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Consolidate", System.Data.SqlDbType.VarChar, 1, "Consolidate"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Aiag_Asn_Flag", System.Data.SqlDbType.VarChar, 1, "Aiag_Asn_Flag"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Ship_Method", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Ship_Method", System.Data.DataRowVersion.Current, null));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Ship_Method_Desc", System.Data.SqlDbType.VarChar, 10, "Ship_Method_Desc"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Asn_Plant", System.Data.SqlDbType.VarChar, 15, "Asn_Plant"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Prt_Shipper", System.Data.SqlDbType.VarChar, 1, "Prt_Shipper"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Prt_Bol", System.Data.SqlDbType.VarChar, 1, "Prt_Bol"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Prt_Invoice", System.Data.SqlDbType.VarChar, 1, "Prt_Invoice"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Prt_Export_Paper", System.Data.SqlDbType.VarChar, 1, "Prt_Export_Paper"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Send_Asn", System.Data.SqlDbType.VarChar, 1, "Send_Asn"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Export_Paper", System.Data.SqlDbType.VarChar, 1, "Export_Paper"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Premium_Trans", System.Data.SqlDbType.VarChar, 1, "Premium_Trans"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Window_Time", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Window_Time", System.Data.DataRowVersion.Current, null));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Depart_Time", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Depart_Time", System.Data.DataRowVersion.Current, null));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Pool_Point", System.Data.SqlDbType.VarChar, 15, "Pool_Point"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Dealer_Direct", System.Data.SqlDbType.VarChar, 1, "Dealer_Direct"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Dealer_Order_Num", System.Data.SqlDbType.VarChar, 12, "Dealer_Order_Num"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Dealer_Code", System.Data.SqlDbType.VarChar, 12, "Dealer_Code"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Carrier_Pro_Num", System.Data.SqlDbType.VarChar, 12, "Carrier_Pro_Num"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Broker_Carrier", System.Data.SqlDbType.VarChar, 1, "Broker_Carrier"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Broker_Scac_Code", System.Data.SqlDbType.VarChar, 10, "Broker_Scac_Code"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Trailer_Num", System.Data.SqlDbType.VarChar, 10, "Trailer_Num"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Airbill_Tracking_Num", System.Data.SqlDbType.VarChar, 30, "Airbill_Tracking_Num"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Dock_Code", System.Data.SqlDbType.VarChar, 10, "Dock_Code"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Line_Feed", System.Data.SqlDbType.VarChar, 10, "Line_Feed"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Kanban", System.Data.SqlDbType.VarChar, 12, "Kanban"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Plant_Code", System.Data.SqlDbType.VarChar, 10, "Plant_Code"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Final_Dest", System.Data.SqlDbType.VarChar, 12, "Final_Dest"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Mixed_Master_Serial_Num", System.Data.SqlDbType.VarChar, 10, "Mixed_Master_Serial_Num"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Aetc_Num", System.Data.SqlDbType.VarChar, 10, "Aetc_Num"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Aetc_Code", System.Data.SqlDbType.VarChar, 10, "Aetc_Code"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Payment_Method", System.Data.SqlDbType.VarChar, 10, "Payment_Method"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Order_Num", System.Data.SqlDbType.VarChar, 16, "Order_Num"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Delivery_Arrival_Date", System.Data.SqlDbType.DateTime, 8, "Delivery_Arrival_Date"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Delivery_Arrival_Time", System.Data.SqlDbType.DateTime, 8, "Delivery_Arrival_Time"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@File_Id", System.Data.SqlDbType.Int, 4, "File_Id"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Ready_To_Send", System.Data.SqlDbType.VarChar, 5, "Ready_To_Send"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Create_Trans_Set", System.Data.SqlDbType.VarChar, 3, "Create_Trans_Set"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Equipment_Code", System.Data.SqlDbType.VarChar, 10, "Equipment_Code"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Service_Plant", System.Data.SqlDbType.VarChar, 1, "Service_Plant"));
            // 
            // sqlSelectCommand1
            // 
            this.sqlSelectCommand1.CommandText = @"SELECT Shipper_Num, Invoice_Num, Ship_Date, Supplier, Bol_Num, Cust_Code, Cust_Name, Cust_Addr1, Cust_Addr2, Cust_City, Cust_State, Cust_Zip_Code, Ship_To, Cust_Ship_To_Name, Cust_Ship_To_Addr1, Cust_Ship_To_Addr2, Cust_Ship_To_City, Cust_Ship_To_State, Cust_Ship_To_Zip_Code, Carrier_Addr1, Carrier_Addr2, Ship_Via_Code, Ship_Via_Desc, Term_Code, Term_Desc, Mfg_Source, Asn_Destination, Asn_Mode, Source, Container_Weight, Total_Containers, Total_Gross_Weight, Sales_Tax, Freight, Handling, Setup_Charge, Sub_Total, Other, Total, Lines, Ship_Code, Total_Prim_Containers, Total_Sec_Containers, Bol_Msg_Cd, Asn_Flag, Asn_Supplier, Asn_Pickup, Asn_Deliver, Abbr_Plt_Name, Consignee_Code, Consigned_To, Delvr_Name, Delvr_Addr1, Delvr_Addr2, Delvr_Addr3, Consolidate, Aiag_Asn_Flag, Ship_Method, Ship_Method_Desc, Asn_Plant, Prt_Shipper, Prt_Bol, Prt_Invoice, Prt_Export_Paper, Send_Asn, Export_Paper, Premium_Trans, Window_Time, Depart_Time, Pool_Point, Dealer_Direct, Dealer_Order_Num, Dealer_Code, Carrier_Pro_Num, Broker_Carrier, Broker_Scac_Code, Trailer_Num, Airbill_Tracking_Num, Dock_Code, Line_Feed, Kanban, Plant_Code, Final_Dest, Mixed_Master_Serial_Num, Aetc_Num, Aetc_Code, Payment_Method, Order_Num, Delivery_Arrival_Date, Delivery_Arrival_Time, File_Id, Ready_To_Send, Create_Trans_Set, Equipment_Code, Service_Plant FROM EDI10005 WHERE (Shipper_Num = @Shipper_Num)";
            this.sqlSelectCommand1.Connection = this.conn;
            this.sqlSelectCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Shipper_Num", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Shipper_Num", System.Data.DataRowVersion.Current, null));
            // 
            // sqlUpdateCommand1
            // 
            this.sqlUpdateCommand1.CommandText = "UPDATE EDI10005 SET Shipper_Num = @Shipper_Num, Invoice_Num = @Invoice_Num, Ship_" +
                "Date = @Ship_Date, Supplier = @Supplier, Bol_Num = @Bol_Num, Cust_Code = @Cust_C" +
                "ode, Cust_Name = @Cust_Name, Cust_Addr1 = @Cust_Addr1, Cust_Addr2 = @Cust_Addr2," +
                " Cust_City = @Cust_City, Cust_State = @Cust_State, Cust_Zip_Code = @Cust_Zip_Cod" +
                "e, Ship_To = @Ship_To, Cust_Ship_To_Name = @Cust_Ship_To_Name, Cust_Ship_To_Addr" +
                "1 = @Cust_Ship_To_Addr1, Cust_Ship_To_Addr2 = @Cust_Ship_To_Addr2, Cust_Ship_To_" +
                "City = @Cust_Ship_To_City, Cust_Ship_To_State = @Cust_Ship_To_State, Cust_Ship_T" +
                "o_Zip_Code = @Cust_Ship_To_Zip_Code, Carrier_Addr1 = @Carrier_Addr1, Carrier_Add" +
                "r2 = @Carrier_Addr2, Ship_Via_Code = @Ship_Via_Code, Ship_Via_Desc = @Ship_Via_D" +
                "esc, Term_Code = @Term_Code, Term_Desc = @Term_Desc, Mfg_Source = @Mfg_Source, A" +
                "sn_Destination = @Asn_Destination, Asn_Mode = @Asn_Mode, Source = @Source, Conta" +
                "iner_Weight = @Container_Weight, Total_Containers = @Total_Containers, Total_Gro" +
                "ss_Weight = @Total_Gross_Weight, Sales_Tax = @Sales_Tax, Freight = @Freight, Han" +
                "dling = @Handling, Setup_Charge = @Setup_Charge, Sub_Total = @Sub_Total, Other =" +
                " @Other, Total = @Total, Lines = @Lines, Ship_Code = @Ship_Code, Total_Prim_Cont" +
                "ainers = @Total_Prim_Containers, Total_Sec_Containers = @Total_Sec_Containers, B" +
                "ol_Msg_Cd = @Bol_Msg_Cd, Asn_Flag = @Asn_Flag, Asn_Supplier = @Asn_Supplier, Asn" +
                "_Pickup = @Asn_Pickup, Asn_Deliver = @Asn_Deliver, Abbr_Plt_Name = @Abbr_Plt_Nam" +
                "e, Consignee_Code = @Consignee_Code, Consigned_To = @Consigned_To, Delvr_Name = " +
                "@Delvr_Name, Delvr_Addr1 = @Delvr_Addr1, Delvr_Addr2 = @Delvr_Addr2, Delvr_Addr3" +
                " = @Delvr_Addr3, Consolidate = @Consolidate, Aiag_Asn_Flag = @Aiag_Asn_Flag, Shi" +
                "p_Method = @Ship_Method, Ship_Method_Desc = @Ship_Method_Desc, Asn_Plant = @Asn_" +
                "Plant, Prt_Shipper = @Prt_Shipper, Prt_Bol = @Prt_Bol, Prt_Invoice = @Prt_Invoic" +
                "e, Prt_Export_Paper = @Prt_Export_Paper, Send_Asn = @Send_Asn, Export_Paper = @E" +
                "xport_Paper, Premium_Trans = @Premium_Trans, Window_Time = @Window_Time, Depart_" +
                "Time = @Depart_Time, Pool_Point = @Pool_Point, Dealer_Direct = @Dealer_Direct, D" +
                "ealer_Order_Num = @Dealer_Order_Num, Dealer_Code = @Dealer_Code, Carrier_Pro_Num" +
                " = @Carrier_Pro_Num, Broker_Carrier = @Broker_Carrier, Broker_Scac_Code = @Broke" +
                "r_Scac_Code, Trailer_Num = @Trailer_Num, Airbill_Tracking_Num = @Airbill_Trackin" +
                "g_Num, Dock_Code = @Dock_Code, Line_Feed = @Line_Feed, Kanban = @Kanban, Plant_C" +
                "ode = @Plant_Code, Final_Dest = @Final_Dest, Mixed_Master_Serial_Num = @Mixed_Ma" +
                "ster_Serial_Num, Aetc_Num = @Aetc_Num, Aetc_Code = @Aetc_Code, Payment_Method = " +
                "@Payment_Method, Order_Num = @Order_Num, Delivery_Arrival_Date = @Delivery_Arriv" +
                "al_Date, Delivery_Arrival_Time = @Delivery_Arrival_Time, File_Id = @File_Id, Rea" +
                "dy_To_Send = @Ready_To_Send, Create_Trans_Set = @Create_Trans_Set, Equipment_Cod" +
                "e = @Equipment_Code, Service_Plant = @Service_Plant WHERE (Shipper_Num = @Origin" +
                "al_Shipper_Num) AND (Abbr_Plt_Name = @Original_Abbr_Plt_Name OR @Original_Abbr_P" +
                "lt_Name IS NULL AND Abbr_Plt_Name IS NULL) AND (Aetc_Code = @Original_Aetc_Code " +
                "OR @Original_Aetc_Code IS NULL AND Aetc_Code IS NULL) AND (Aetc_Num = @Original_" +
                "Aetc_Num OR @Original_Aetc_Num IS NULL AND Aetc_Num IS NULL) AND (Aiag_Asn_Flag " +
                "= @Original_Aiag_Asn_Flag OR @Original_Aiag_Asn_Flag IS NULL AND Aiag_Asn_Flag I" +
                "S NULL) AND (Airbill_Tracking_Num = @Original_Airbill_Tracking_Num OR @Original_" +
                "Airbill_Tracking_Num IS NULL AND Airbill_Tracking_Num IS NULL) AND (Asn_Deliver " +
                "= @Original_Asn_Deliver OR @Original_Asn_Deliver IS NULL AND Asn_Deliver IS NULL" +
                ") AND (Asn_Destination = @Original_Asn_Destination OR @Original_Asn_Destination " +
                "IS NULL AND Asn_Destination IS NULL) AND (Asn_Flag = @Original_Asn_Flag OR @Orig" +
                "inal_Asn_Flag IS NULL AND Asn_Flag IS NULL) AND (Asn_Mode = @Original_Asn_Mode O" +
                "R @Original_Asn_Mode IS NULL AND Asn_Mode IS NULL) AND (Asn_Pickup = @Original_A" +
                "sn_Pickup OR @Original_Asn_Pickup IS NULL AND Asn_Pickup IS NULL) AND (Asn_Plant" +
                " = @Original_Asn_Plant OR @Original_Asn_Plant IS NULL AND Asn_Plant IS NULL) AND" +
                " (Asn_Supplier = @Original_Asn_Supplier OR @Original_Asn_Supplier IS NULL AND As" +
                "n_Supplier IS NULL) AND (Bol_Msg_Cd = @Original_Bol_Msg_Cd OR @Original_Bol_Msg_" +
                "Cd IS NULL AND Bol_Msg_Cd IS NULL) AND (Bol_Num = @Original_Bol_Num OR @Original" +
                "_Bol_Num IS NULL AND Bol_Num IS NULL) AND (Broker_Carrier = @Original_Broker_Car" +
                "rier OR @Original_Broker_Carrier IS NULL AND Broker_Carrier IS NULL) AND (Broker" +
                "_Scac_Code = @Original_Broker_Scac_Code OR @Original_Broker_Scac_Code IS NULL AN" +
                "D Broker_Scac_Code IS NULL) AND (Carrier_Addr1 = @Original_Carrier_Addr1 OR @Ori" +
                "ginal_Carrier_Addr1 IS NULL AND Carrier_Addr1 IS NULL) AND (Carrier_Addr2 = @Ori" +
                "ginal_Carrier_Addr2 OR @Original_Carrier_Addr2 IS NULL AND Carrier_Addr2 IS NULL" +
                ") AND (Carrier_Pro_Num = @Original_Carrier_Pro_Num OR @Original_Carrier_Pro_Num " +
                "IS NULL AND Carrier_Pro_Num IS NULL) AND (Consigned_To = @Original_Consigned_To " +
                "OR @Original_Consigned_To IS NULL AND Consigned_To IS NULL) AND (Consignee_Code " +
                "= @Original_Consignee_Code OR @Original_Consignee_Code IS NULL AND Consignee_Cod" +
                "e IS NULL) AND (Consolidate = @Original_Consolidate OR @Original_Consolidate IS " +
                "NULL AND Consolidate IS NULL) AND (Container_Weight = @Original_Container_Weight" +
                " OR @Original_Container_Weight IS NULL AND Container_Weight IS NULL) AND (Create" +
                "_Trans_Set = @Original_Create_Trans_Set OR @Original_Create_Trans_Set IS NULL AN" +
                "D Create_Trans_Set IS NULL) AND (Cust_Addr1 = @Original_Cust_Addr1 OR @Original_" +
                "Cust_Addr1 IS NULL AND Cust_Addr1 IS NULL) AND (Cust_Addr2 = @Original_Cust_Addr" +
                "2 OR @Original_Cust_Addr2 IS NULL AND Cust_Addr2 IS NULL) AND (Cust_City = @Orig" +
                "inal_Cust_City OR @Original_Cust_City IS NULL AND Cust_City IS NULL) AND (Cust_C" +
                "ode = @Original_Cust_Code OR @Original_Cust_Code IS NULL AND Cust_Code IS NULL) " +
                "AND (Cust_Name = @Original_Cust_Name OR @Original_Cust_Name IS NULL AND Cust_Nam" +
                "e IS NULL) AND (Cust_Ship_To_Addr1 = @Original_Cust_Ship_To_Addr1 OR @Original_C" +
                "ust_Ship_To_Addr1 IS NULL AND Cust_Ship_To_Addr1 IS NULL) AND (Cust_Ship_To_Addr" +
                "2 = @Original_Cust_Ship_To_Addr2 OR @Original_Cust_Ship_To_Addr2 IS NULL AND Cus" +
                "t_Ship_To_Addr2 IS NULL) AND (Cust_Ship_To_City = @Original_Cust_Ship_To_City OR" +
                " @Original_Cust_Ship_To_City IS NULL AND Cust_Ship_To_City IS NULL) AND (Cust_Sh" +
                "ip_To_Name = @Original_Cust_Ship_To_Name OR @Original_Cust_Ship_To_Name IS NULL " +
                "AND Cust_Ship_To_Name IS NULL) AND (Cust_Ship_To_State = @Original_Cust_Ship_To_" +
                "State OR @Original_Cust_Ship_To_State IS NULL AND Cust_Ship_To_State IS NULL) AN" +
                "D (Cust_Ship_To_Zip_Code = @Original_Cust_Ship_To_Zip_Code OR @Original_Cust_Shi" +
                "p_To_Zip_Code IS NULL AND Cust_Ship_To_Zip_Code IS NULL) AND (Cust_State = @Orig" +
                "inal_Cust_State OR @Original_Cust_State IS NULL AND Cust_State IS NULL) AND (Cus" +
                "t_Zip_Code = @Original_Cust_Zip_Code OR @Original_Cust_Zip_Code IS NULL AND Cust" +
                "_Zip_Code IS NULL) AND (Dealer_Code = @Original_Dealer_Code OR @Original_Dealer_" +
                "Code IS NULL AND Dealer_Code IS NULL) AND (Dealer_Direct = @Original_Dealer_Dire" +
                "ct OR @Original_Dealer_Direct IS NULL AND Dealer_Direct IS NULL) AND (Dealer_Ord" +
                "er_Num = @Original_Dealer_Order_Num OR @Original_Dealer_Order_Num IS NULL AND De" +
                "aler_Order_Num IS NULL) AND (Delivery_Arrival_Date = @Original_Delivery_Arrival_" +
                "Date OR @Original_Delivery_Arrival_Date IS NULL AND Delivery_Arrival_Date IS NUL" +
                "L) AND (Delivery_Arrival_Time = @Original_Delivery_Arrival_Time OR @Original_Del" +
                "ivery_Arrival_Time IS NULL AND Delivery_Arrival_Time IS NULL) AND (Delvr_Addr1 =" +
                " @Original_Delvr_Addr1 OR @Original_Delvr_Addr1 IS NULL AND Delvr_Addr1 IS NULL)" +
                " AND (Delvr_Addr2 = @Original_Delvr_Addr2 OR @Original_Delvr_Addr2 IS NULL AND D" +
                "elvr_Addr2 IS NULL) AND (Delvr_Addr3 = @Original_Delvr_Addr3 OR @Original_Delvr_" +
                "Addr3 IS NULL AND Delvr_Addr3 IS NULL) AND (Delvr_Name = @Original_Delvr_Name OR" +
                " @Original_Delvr_Name IS NULL AND Delvr_Name IS NULL) AND (Depart_Time = @Origin" +
                "al_Depart_Time OR @Original_Depart_Time IS NULL AND Depart_Time IS NULL) AND (Do" +
                "ck_Code = @Original_Dock_Code OR @Original_Dock_Code IS NULL AND Dock_Code IS NU" +
                "LL) AND (Equipment_Code = @Original_Equipment_Code OR @Original_Equipment_Code I" +
                "S NULL AND Equipment_Code IS NULL) AND (Export_Paper = @Original_Export_Paper OR" +
                " @Original_Export_Paper IS NULL AND Export_Paper IS NULL) AND (File_Id = @Origin" +
                "al_File_Id OR @Original_File_Id IS NULL AND File_Id IS NULL) AND (Final_Dest = @" +
                "Original_Final_Dest OR @Original_Final_Dest IS NULL AND Final_Dest IS NULL) AND " +
                "(Freight = @Original_Freight OR @Original_Freight IS NULL AND Freight IS NULL) A" +
                "ND (Handling = @Original_Handling OR @Original_Handling IS NULL AND Handling IS " +
                "NULL) AND (Invoice_Num = @Original_Invoice_Num OR @Original_Invoice_Num IS NULL " +
                "AND Invoice_Num IS NULL) AND (Kanban = @Original_Kanban OR @Original_Kanban IS N" +
                "ULL AND Kanban IS NULL) AND (Line_Feed = @Original_Line_Feed OR @Original_Line_F" +
                "eed IS NULL AND Line_Feed IS NULL) AND (Lines = @Original_Lines OR @Original_Lin" +
                "es IS NULL AND Lines IS NULL) AND (Mfg_Source = @Original_Mfg_Source OR @Origina" +
                "l_Mfg_Source IS NULL AND Mfg_Source IS NULL) AND (Mixed_Master_Serial_Num = @Ori" +
                "ginal_Mixed_Master_Serial_Num OR @Original_Mixed_Master_Serial_Num IS NULL AND M" +
                "ixed_Master_Serial_Num IS NULL) AND (Order_Num = @Original_Order_Num OR @Origina" +
                "l_Order_Num IS NULL AND Order_Num IS NULL) AND (Other = @Original_Other OR @Orig" +
                "inal_Other IS NULL AND Other IS NULL) AND (Payment_Method = @Original_Payment_Me" +
                "thod OR @Original_Payment_Method IS NULL AND Payment_Method IS NULL) AND (Plant_" +
                "Code = @Original_Plant_Code OR @Original_Plant_Code IS NULL AND Plant_Code IS NU" +
                "LL) AND (Pool_Point = @Original_Pool_Point OR @Original_Pool_Point IS NULL AND P" +
                "ool_Point IS NULL) AND (Premium_Trans = @Original_Premium_Trans OR @Original_Pre" +
                "mium_Trans IS NULL AND Premium_Trans IS NULL) AND (Prt_Bol = @Original_Prt_Bol O" +
                "R @Original_Prt_Bol IS NULL AND Prt_Bol IS NULL) AND (Prt_Export_Paper = @Origin" +
                "al_Prt_Export_Paper OR @Original_Prt_Export_Paper IS NULL AND Prt_Export_Paper I" +
                "S NULL) AND (Prt_Invoice = @Original_Prt_Invoice OR @Original_Prt_Invoice IS NUL" +
                "L AND Prt_Invoice IS NULL) AND (Prt_Shipper = @Original_Prt_Shipper OR @Original" +
                "_Prt_Shipper IS NULL AND Prt_Shipper IS NULL) AND (Ready_To_Send = @Original_Rea" +
                "dy_To_Send OR @Original_Ready_To_Send IS NULL AND Ready_To_Send IS NULL) AND (Sa" +
                "les_Tax = @Original_Sales_Tax OR @Original_Sales_Tax IS NULL AND Sales_Tax IS NU" +
                "LL) AND (Send_Asn = @Original_Send_Asn OR @Original_Send_Asn IS NULL AND Send_As" +
                "n IS NULL) AND (Service_Plant = @Original_Service_Plant OR @Original_Service_Pla" +
                "nt IS NULL AND Service_Plant IS NULL) AND (Setup_Charge = @Original_Setup_Charge" +
                " OR @Original_Setup_Charge IS NULL AND Setup_Charge IS NULL) AND (Ship_Code = @O" +
                "riginal_Ship_Code OR @Original_Ship_Code IS NULL AND Ship_Code IS NULL) AND (Shi" +
                "p_Date = @Original_Ship_Date OR @Original_Ship_Date IS NULL AND Ship_Date IS NUL" +
                "L) AND (Ship_Method = @Original_Ship_Method OR @Original_Ship_Method IS NULL AND" +
                " Ship_Method IS NULL) AND (Ship_Method_Desc = @Original_Ship_Method_Desc OR @Ori" +
                "ginal_Ship_Method_Desc IS NULL AND Ship_Method_Desc IS NULL) AND (Ship_To = @Ori" +
                "ginal_Ship_To OR @Original_Ship_To IS NULL AND Ship_To IS NULL) AND (Ship_Via_Co" +
                "de = @Original_Ship_Via_Code OR @Original_Ship_Via_Code IS NULL AND Ship_Via_Cod" +
                "e IS NULL) AND (Ship_Via_Desc = @Original_Ship_Via_Desc OR @Original_Ship_Via_De" +
                "sc IS NULL AND Ship_Via_Desc IS NULL) AND (Source = @Original_Source OR @Origina" +
                "l_Source IS NULL AND Source IS NULL) AND (Sub_Total = @Original_Sub_Total OR @Or" +
                "iginal_Sub_Total IS NULL AND Sub_Total IS NULL) AND (Supplier = @Original_Suppli" +
                "er OR @Original_Supplier IS NULL AND Supplier IS NULL) AND (Term_Code = @Origina" +
                "l_Term_Code OR @Original_Term_Code IS NULL AND Term_Code IS NULL) AND (Term_Desc" +
                " = @Original_Term_Desc OR @Original_Term_Desc IS NULL AND Term_Desc IS NULL) AND" +
                " (Total = @Original_Total OR @Original_Total IS NULL AND Total IS NULL) AND (Tot" +
                "al_Containers = @Original_Total_Containers OR @Original_Total_Containers IS NULL" +
                " AND Total_Containers IS NULL) AND (Total_Gross_Weight = @Original_Total_Gross_W" +
                "eight OR @Original_Total_Gross_Weight IS NULL AND Total_Gross_Weight IS NULL) AN" +
                "D (Total_Prim_Containers = @Original_Total_Prim_Containers OR @Original_Total_Pr" +
                "im_Containers IS NULL AND Total_Prim_Containers IS NULL) AND (Total_Sec_Containe" +
                "rs = @Original_Total_Sec_Containers OR @Original_Total_Sec_Containers IS NULL AN" +
                "D Total_Sec_Containers IS NULL) AND (Trailer_Num = @Original_Trailer_Num OR @Ori" +
                "ginal_Trailer_Num IS NULL AND Trailer_Num IS NULL) AND (Window_Time = @Original_" +
                "Window_Time OR @Original_Window_Time IS NULL AND Window_Time IS NULL); SELECT Sh" +
                "ipper_Num, Invoice_Num, Ship_Date, Supplier, Bol_Num, Cust_Code, Cust_Name, Cust" +
                "_Addr1, Cust_Addr2, Cust_City, Cust_State, Cust_Zip_Code, Ship_To, Cust_Ship_To_" +
                "Name, Cust_Ship_To_Addr1, Cust_Ship_To_Addr2, Cust_Ship_To_City, Cust_Ship_To_St" +
                "ate, Cust_Ship_To_Zip_Code, Carrier_Addr1, Carrier_Addr2, Ship_Via_Code, Ship_Vi" +
                "a_Desc, Term_Code, Term_Desc, Mfg_Source, Asn_Destination, Asn_Mode, Source, Con" +
                "tainer_Weight, Total_Containers, Total_Gross_Weight, Sales_Tax, Freight, Handlin" +
                "g, Setup_Charge, Sub_Total, Other, Total, Lines, Ship_Code, Total_Prim_Container" +
                "s, Total_Sec_Containers, Bol_Msg_Cd, Asn_Flag, Asn_Supplier, Asn_Pickup, Asn_Del" +
                "iver, Abbr_Plt_Name, Consignee_Code, Consigned_To, Delvr_Name, Delvr_Addr1, Delv" +
                "r_Addr2, Delvr_Addr3, Consolidate, Aiag_Asn_Flag, Ship_Method, Ship_Method_Desc," +
                " Asn_Plant, Prt_Shipper, Prt_Bol, Prt_Invoice, Prt_Export_Paper, Send_Asn, Expor" +
                "t_Paper, Premium_Trans, Window_Time, Depart_Time, Pool_Point, Dealer_Direct, Dea" +
                "ler_Order_Num, Dealer_Code, Carrier_Pro_Num, Broker_Carrier, Broker_Scac_Code, T" +
                "railer_Num, Airbill_Tracking_Num, Dock_Code, Line_Feed, Kanban, Plant_Code, Fina" +
                "l_Dest, Mixed_Master_Serial_Num, Aetc_Num, Aetc_Code, Payment_Method, Order_Num," +
                " Delivery_Arrival_Date, Delivery_Arrival_Time, File_Id, Ready_To_Send, Create_Tr" +
                "ans_Set, Equipment_Code, Service_Plant FROM EDI10005 WHERE (Shipper_Num = @Shipp" +
                "er_Num)";
            this.sqlUpdateCommand1.Connection = this.conn;
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Shipper_Num", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Shipper_Num", System.Data.DataRowVersion.Current, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Invoice_Num", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Invoice_Num", System.Data.DataRowVersion.Current, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Ship_Date", System.Data.SqlDbType.DateTime, 8, "Ship_Date"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Supplier", System.Data.SqlDbType.VarChar, 15, "Supplier"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Bol_Num", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Bol_Num", System.Data.DataRowVersion.Current, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Cust_Code", System.Data.SqlDbType.VarChar, 10, "Cust_Code"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Cust_Name", System.Data.SqlDbType.VarChar, 35, "Cust_Name"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Cust_Addr1", System.Data.SqlDbType.VarChar, 35, "Cust_Addr1"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Cust_Addr2", System.Data.SqlDbType.VarChar, 35, "Cust_Addr2"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Cust_City", System.Data.SqlDbType.VarChar, 25, "Cust_City"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Cust_State", System.Data.SqlDbType.VarChar, 2, "Cust_State"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Cust_Zip_Code", System.Data.SqlDbType.VarChar, 10, "Cust_Zip_Code"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Ship_To", System.Data.SqlDbType.VarChar, 15, "Ship_To"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Cust_Ship_To_Name", System.Data.SqlDbType.VarChar, 35, "Cust_Ship_To_Name"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Cust_Ship_To_Addr1", System.Data.SqlDbType.VarChar, 35, "Cust_Ship_To_Addr1"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Cust_Ship_To_Addr2", System.Data.SqlDbType.VarChar, 35, "Cust_Ship_To_Addr2"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Cust_Ship_To_City", System.Data.SqlDbType.VarChar, 25, "Cust_Ship_To_City"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Cust_Ship_To_State", System.Data.SqlDbType.VarChar, 6, "Cust_Ship_To_State"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Cust_Ship_To_Zip_Code", System.Data.SqlDbType.VarChar, 10, "Cust_Ship_To_Zip_Code"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Carrier_Addr1", System.Data.SqlDbType.VarChar, 30, "Carrier_Addr1"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Carrier_Addr2", System.Data.SqlDbType.VarChar, 30, "Carrier_Addr2"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Ship_Via_Code", System.Data.SqlDbType.VarChar, 2, "Ship_Via_Code"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Ship_Via_Desc", System.Data.SqlDbType.VarChar, 15, "Ship_Via_Desc"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Term_Code", System.Data.SqlDbType.VarChar, 2, "Term_Code"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Term_Desc", System.Data.SqlDbType.VarChar, 15, "Term_Desc"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Mfg_Source", System.Data.SqlDbType.VarChar, 15, "Mfg_Source"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Asn_Destination", System.Data.SqlDbType.VarChar, 15, "Asn_Destination"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Asn_Mode", System.Data.SqlDbType.VarChar, 3, "Asn_Mode"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Source", System.Data.SqlDbType.VarChar, 12, "Source"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Container_Weight", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Container_Weight", System.Data.DataRowVersion.Current, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Total_Containers", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Total_Containers", System.Data.DataRowVersion.Current, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Total_Gross_Weight", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Total_Gross_Weight", System.Data.DataRowVersion.Current, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Sales_Tax", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Sales_Tax", System.Data.DataRowVersion.Current, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Freight", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Freight", System.Data.DataRowVersion.Current, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Handling", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Handling", System.Data.DataRowVersion.Current, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Setup_Charge", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Setup_Charge", System.Data.DataRowVersion.Current, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Sub_Total", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Sub_Total", System.Data.DataRowVersion.Current, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Other", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Other", System.Data.DataRowVersion.Current, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Total", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Total", System.Data.DataRowVersion.Current, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Lines", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Lines", System.Data.DataRowVersion.Current, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Ship_Code", System.Data.SqlDbType.VarChar, 4, "Ship_Code"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Total_Prim_Containers", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Total_Prim_Containers", System.Data.DataRowVersion.Current, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Total_Sec_Containers", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Total_Sec_Containers", System.Data.DataRowVersion.Current, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Bol_Msg_Cd", System.Data.SqlDbType.VarChar, 2, "Bol_Msg_Cd"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Asn_Flag", System.Data.SqlDbType.VarChar, 1, "Asn_Flag"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Asn_Supplier", System.Data.SqlDbType.VarChar, 15, "Asn_Supplier"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Asn_Pickup", System.Data.SqlDbType.VarChar, 12, "Asn_Pickup"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Asn_Deliver", System.Data.SqlDbType.VarChar, 12, "Asn_Deliver"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Abbr_Plt_Name", System.Data.SqlDbType.VarChar, 15, "Abbr_Plt_Name"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Consignee_Code", System.Data.SqlDbType.VarChar, 15, "Consignee_Code"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Consigned_To", System.Data.SqlDbType.VarChar, 30, "Consigned_To"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Delvr_Name", System.Data.SqlDbType.VarChar, 30, "Delvr_Name"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Delvr_Addr1", System.Data.SqlDbType.VarChar, 30, "Delvr_Addr1"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Delvr_Addr2", System.Data.SqlDbType.VarChar, 30, "Delvr_Addr2"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Delvr_Addr3", System.Data.SqlDbType.VarChar, 30, "Delvr_Addr3"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Consolidate", System.Data.SqlDbType.VarChar, 1, "Consolidate"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Aiag_Asn_Flag", System.Data.SqlDbType.VarChar, 1, "Aiag_Asn_Flag"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Ship_Method", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Ship_Method", System.Data.DataRowVersion.Current, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Ship_Method_Desc", System.Data.SqlDbType.VarChar, 10, "Ship_Method_Desc"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Asn_Plant", System.Data.SqlDbType.VarChar, 15, "Asn_Plant"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Prt_Shipper", System.Data.SqlDbType.VarChar, 1, "Prt_Shipper"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Prt_Bol", System.Data.SqlDbType.VarChar, 1, "Prt_Bol"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Prt_Invoice", System.Data.SqlDbType.VarChar, 1, "Prt_Invoice"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Prt_Export_Paper", System.Data.SqlDbType.VarChar, 1, "Prt_Export_Paper"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Send_Asn", System.Data.SqlDbType.VarChar, 1, "Send_Asn"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Export_Paper", System.Data.SqlDbType.VarChar, 1, "Export_Paper"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Premium_Trans", System.Data.SqlDbType.VarChar, 1, "Premium_Trans"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Window_Time", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Window_Time", System.Data.DataRowVersion.Current, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Depart_Time", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Depart_Time", System.Data.DataRowVersion.Current, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Pool_Point", System.Data.SqlDbType.VarChar, 15, "Pool_Point"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Dealer_Direct", System.Data.SqlDbType.VarChar, 1, "Dealer_Direct"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Dealer_Order_Num", System.Data.SqlDbType.VarChar, 12, "Dealer_Order_Num"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Dealer_Code", System.Data.SqlDbType.VarChar, 12, "Dealer_Code"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Carrier_Pro_Num", System.Data.SqlDbType.VarChar, 12, "Carrier_Pro_Num"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Broker_Carrier", System.Data.SqlDbType.VarChar, 1, "Broker_Carrier"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Broker_Scac_Code", System.Data.SqlDbType.VarChar, 10, "Broker_Scac_Code"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Trailer_Num", System.Data.SqlDbType.VarChar, 10, "Trailer_Num"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Airbill_Tracking_Num", System.Data.SqlDbType.VarChar, 30, "Airbill_Tracking_Num"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Dock_Code", System.Data.SqlDbType.VarChar, 10, "Dock_Code"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Line_Feed", System.Data.SqlDbType.VarChar, 10, "Line_Feed"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Kanban", System.Data.SqlDbType.VarChar, 12, "Kanban"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Plant_Code", System.Data.SqlDbType.VarChar, 10, "Plant_Code"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Final_Dest", System.Data.SqlDbType.VarChar, 12, "Final_Dest"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Mixed_Master_Serial_Num", System.Data.SqlDbType.VarChar, 10, "Mixed_Master_Serial_Num"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Aetc_Num", System.Data.SqlDbType.VarChar, 10, "Aetc_Num"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Aetc_Code", System.Data.SqlDbType.VarChar, 10, "Aetc_Code"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Payment_Method", System.Data.SqlDbType.VarChar, 10, "Payment_Method"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Order_Num", System.Data.SqlDbType.VarChar, 16, "Order_Num"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Delivery_Arrival_Date", System.Data.SqlDbType.DateTime, 8, "Delivery_Arrival_Date"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Delivery_Arrival_Time", System.Data.SqlDbType.DateTime, 8, "Delivery_Arrival_Time"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@File_Id", System.Data.SqlDbType.Int, 4, "File_Id"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Ready_To_Send", System.Data.SqlDbType.VarChar, 5, "Ready_To_Send"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Create_Trans_Set", System.Data.SqlDbType.VarChar, 3, "Create_Trans_Set"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Equipment_Code", System.Data.SqlDbType.VarChar, 10, "Equipment_Code"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Service_Plant", System.Data.SqlDbType.VarChar, 1, "Service_Plant"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Shipper_Num", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Shipper_Num", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Abbr_Plt_Name", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Abbr_Plt_Name", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Aetc_Code", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Aetc_Code", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Aetc_Num", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Aetc_Num", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Aiag_Asn_Flag", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Aiag_Asn_Flag", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Airbill_Tracking_Num", System.Data.SqlDbType.VarChar, 30, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Airbill_Tracking_Num", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Asn_Deliver", System.Data.SqlDbType.VarChar, 12, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Asn_Deliver", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Asn_Destination", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Asn_Destination", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Asn_Flag", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Asn_Flag", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Asn_Mode", System.Data.SqlDbType.VarChar, 3, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Asn_Mode", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Asn_Pickup", System.Data.SqlDbType.VarChar, 12, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Asn_Pickup", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Asn_Plant", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Asn_Plant", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Asn_Supplier", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Asn_Supplier", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Bol_Msg_Cd", System.Data.SqlDbType.VarChar, 2, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Bol_Msg_Cd", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Bol_Num", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Bol_Num", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Broker_Carrier", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Broker_Carrier", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Broker_Scac_Code", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Broker_Scac_Code", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Carrier_Addr1", System.Data.SqlDbType.VarChar, 30, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Carrier_Addr1", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Carrier_Addr2", System.Data.SqlDbType.VarChar, 30, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Carrier_Addr2", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Carrier_Pro_Num", System.Data.SqlDbType.VarChar, 12, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Carrier_Pro_Num", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Consigned_To", System.Data.SqlDbType.VarChar, 30, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Consigned_To", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Consignee_Code", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Consignee_Code", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Consolidate", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Consolidate", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Container_Weight", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Container_Weight", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Create_Trans_Set", System.Data.SqlDbType.VarChar, 3, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Create_Trans_Set", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Cust_Addr1", System.Data.SqlDbType.VarChar, 35, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Cust_Addr1", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Cust_Addr2", System.Data.SqlDbType.VarChar, 35, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Cust_Addr2", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Cust_City", System.Data.SqlDbType.VarChar, 25, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Cust_City", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Cust_Code", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Cust_Code", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Cust_Name", System.Data.SqlDbType.VarChar, 35, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Cust_Name", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Cust_Ship_To_Addr1", System.Data.SqlDbType.VarChar, 35, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Cust_Ship_To_Addr1", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Cust_Ship_To_Addr2", System.Data.SqlDbType.VarChar, 35, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Cust_Ship_To_Addr2", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Cust_Ship_To_City", System.Data.SqlDbType.VarChar, 25, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Cust_Ship_To_City", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Cust_Ship_To_Name", System.Data.SqlDbType.VarChar, 35, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Cust_Ship_To_Name", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Cust_Ship_To_State", System.Data.SqlDbType.VarChar, 6, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Cust_Ship_To_State", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Cust_Ship_To_Zip_Code", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Cust_Ship_To_Zip_Code", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Cust_State", System.Data.SqlDbType.VarChar, 2, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Cust_State", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Cust_Zip_Code", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Cust_Zip_Code", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Dealer_Code", System.Data.SqlDbType.VarChar, 12, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Dealer_Code", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Dealer_Direct", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Dealer_Direct", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Dealer_Order_Num", System.Data.SqlDbType.VarChar, 12, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Dealer_Order_Num", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Delivery_Arrival_Date", System.Data.SqlDbType.DateTime, 8, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Delivery_Arrival_Date", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Delivery_Arrival_Time", System.Data.SqlDbType.DateTime, 8, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Delivery_Arrival_Time", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Delvr_Addr1", System.Data.SqlDbType.VarChar, 30, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Delvr_Addr1", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Delvr_Addr2", System.Data.SqlDbType.VarChar, 30, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Delvr_Addr2", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Delvr_Addr3", System.Data.SqlDbType.VarChar, 30, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Delvr_Addr3", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Delvr_Name", System.Data.SqlDbType.VarChar, 30, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Delvr_Name", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Depart_Time", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Depart_Time", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Dock_Code", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Dock_Code", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Equipment_Code", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Equipment_Code", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Export_Paper", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Export_Paper", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_File_Id", System.Data.SqlDbType.Int, 4, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "File_Id", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Final_Dest", System.Data.SqlDbType.VarChar, 12, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Final_Dest", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Freight", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Freight", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Handling", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Handling", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Invoice_Num", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Invoice_Num", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Kanban", System.Data.SqlDbType.VarChar, 12, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Kanban", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Line_Feed", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Line_Feed", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Lines", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Lines", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Mfg_Source", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Mfg_Source", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Mixed_Master_Serial_Num", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Mixed_Master_Serial_Num", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Order_Num", System.Data.SqlDbType.VarChar, 16, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Order_Num", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Other", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Other", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Payment_Method", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Payment_Method", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Plant_Code", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Plant_Code", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Pool_Point", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Pool_Point", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Premium_Trans", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Premium_Trans", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Prt_Bol", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Prt_Bol", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Prt_Export_Paper", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Prt_Export_Paper", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Prt_Invoice", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Prt_Invoice", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Prt_Shipper", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Prt_Shipper", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Ready_To_Send", System.Data.SqlDbType.VarChar, 5, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Ready_To_Send", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Sales_Tax", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Sales_Tax", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Send_Asn", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Send_Asn", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Service_Plant", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Service_Plant", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Setup_Charge", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Setup_Charge", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Ship_Code", System.Data.SqlDbType.VarChar, 4, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Ship_Code", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Ship_Date", System.Data.SqlDbType.DateTime, 8, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Ship_Date", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Ship_Method", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Ship_Method", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Ship_Method_Desc", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Ship_Method_Desc", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Ship_To", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Ship_To", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Ship_Via_Code", System.Data.SqlDbType.VarChar, 2, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Ship_Via_Code", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Ship_Via_Desc", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Ship_Via_Desc", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Source", System.Data.SqlDbType.VarChar, 12, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Source", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Sub_Total", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Sub_Total", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Supplier", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Supplier", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Term_Code", System.Data.SqlDbType.VarChar, 2, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Term_Code", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Term_Desc", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Term_Desc", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Total", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Total", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Total_Containers", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Total_Containers", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Total_Gross_Weight", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Total_Gross_Weight", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Total_Prim_Containers", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Total_Prim_Containers", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Total_Sec_Containers", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Total_Sec_Containers", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Trailer_Num", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Trailer_Num", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Window_Time", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Window_Time", System.Data.DataRowVersion.Original, null));
            // 
            // daDtl
            // 
            this.daDtl.DeleteCommand = this.sqlDeleteCommand2;
            this.daDtl.InsertCommand = this.sqlInsertCommand2;
            this.daDtl.SelectCommand = this.sqlSelectCommand2;
            this.daDtl.TableMappings.AddRange(new System.Data.Common.DataTableMapping[] {
																							new System.Data.Common.DataTableMapping("Table", "EDI10010", new System.Data.Common.DataColumnMapping[] {
																																																		new System.Data.Common.DataColumnMapping("Shipper_Num", "Shipper_Num"),
																																																		new System.Data.Common.DataColumnMapping("Line_Num", "Line_Num"),
																																																		new System.Data.Common.DataColumnMapping("Item_Code", "Item_Code"),
																																																		new System.Data.Common.DataColumnMapping("Po_No", "Po_No"),
																																																		new System.Data.Common.DataColumnMapping("Part_Number", "Part_Number"),
																																																		new System.Data.Common.DataColumnMapping("Part_Desc", "Part_Desc"),
																																																		new System.Data.Common.DataColumnMapping("Cum_Shipped", "Cum_Shipped"),
																																																		new System.Data.Common.DataColumnMapping("Gross_Weight", "Gross_Weight"),
																																																		new System.Data.Common.DataColumnMapping("Qty_Shipped", "Qty_Shipped"),
																																																		new System.Data.Common.DataColumnMapping("Unit_Price", "Unit_Price"),
																																																		new System.Data.Common.DataColumnMapping("Extension", "Extension"),
																																																		new System.Data.Common.DataColumnMapping("Num_Prim_Containers", "Num_Prim_Containers"),
																																																		new System.Data.Common.DataColumnMapping("Prim_Container_Code", "Prim_Container_Code"),
																																																		new System.Data.Common.DataColumnMapping("Prim_Container_Desc", "Prim_Container_Desc"),
																																																		new System.Data.Common.DataColumnMapping("Prim_Container_Weight", "Prim_Container_Weight"),
																																																		new System.Data.Common.DataColumnMapping("Num_Sec_Containers", "Num_Sec_Containers"),
																																																		new System.Data.Common.DataColumnMapping("Sec_Container_Code", "Sec_Container_Code"),
																																																		new System.Data.Common.DataColumnMapping("Sec_Container_Desc", "Sec_Container_Desc"),
																																																		new System.Data.Common.DataColumnMapping("Sec_Container_Weight", "Sec_Container_Weight"),
																																																		new System.Data.Common.DataColumnMapping("Uom", "Uom"),
																																																		new System.Data.Common.DataColumnMapping("Unit_Cost", "Unit_Cost"),
																																																		new System.Data.Common.DataColumnMapping("Salesman_Comm", "Salesman_Comm"),
																																																		new System.Data.Common.DataColumnMapping("Sales_Rep", "Sales_Rep"),
																																																		new System.Data.Common.DataColumnMapping("Heat_Number", "Heat_Number"),
																																																		new System.Data.Common.DataColumnMapping("Lot_Number", "Lot_Number"),
																																																		new System.Data.Common.DataColumnMapping("Warehouse_Code", "Warehouse_Code"),
																																																		new System.Data.Common.DataColumnMapping("Deviation_Num", "Deviation_Num"),
																																																		new System.Data.Common.DataColumnMapping("Invoice_Num", "Invoice_Num"),
																																																		new System.Data.Common.DataColumnMapping("Loose_Container", "Loose_Container"),
																																																		new System.Data.Common.DataColumnMapping("Handling_Charge", "Handling_Charge"),
																																																		new System.Data.Common.DataColumnMapping("Setup_Charge", "Setup_Charge"),
																																																		new System.Data.Common.DataColumnMapping("Job_Code", "Job_Code"),
																																																		new System.Data.Common.DataColumnMapping("Model_Year", "Model_Year"),
																																																		new System.Data.Common.DataColumnMapping("Eng_Change", "Eng_Change"),
																																																		new System.Data.Common.DataColumnMapping("Misc_Charges", "Misc_Charges"),
																																																		new System.Data.Common.DataColumnMapping("Clause_No1", "Clause_No1"),
																																																		new System.Data.Common.DataColumnMapping("Charge_Amt1", "Charge_Amt1"),
																																																		new System.Data.Common.DataColumnMapping("Clause_No2", "Clause_No2"),
																																																		new System.Data.Common.DataColumnMapping("Charge_Amt2", "Charge_Amt2"),
																																																		new System.Data.Common.DataColumnMapping("Clause_No3", "Clause_No3"),
																																																		new System.Data.Common.DataColumnMapping("Charge_Amt3", "Charge_Amt3")})});
            this.daDtl.UpdateCommand = this.sqlUpdateCommand2;
            // 
            // sqlDeleteCommand2
            // 
            this.sqlDeleteCommand2.CommandText = "DELETE FROM EDI10010 WHERE (Line_Num = @Original_Line_Num) AND (Shipper_Num = @Or" +
                "iginal_Shipper_Num) AND (Charge_Amt1 = @Original_Charge_Amt1 OR @Original_Charge" +
                "_Amt1 IS NULL AND Charge_Amt1 IS NULL) AND (Charge_Amt2 = @Original_Charge_Amt2 " +
                "OR @Original_Charge_Amt2 IS NULL AND Charge_Amt2 IS NULL) AND (Charge_Amt3 = @Or" +
                "iginal_Charge_Amt3 OR @Original_Charge_Amt3 IS NULL AND Charge_Amt3 IS NULL) AND" +
                " (Clause_No1 = @Original_Clause_No1 OR @Original_Clause_No1 IS NULL AND Clause_N" +
                "o1 IS NULL) AND (Clause_No2 = @Original_Clause_No2 OR @Original_Clause_No2 IS NU" +
                "LL AND Clause_No2 IS NULL) AND (Clause_No3 = @Original_Clause_No3 OR @Original_C" +
                "lause_No3 IS NULL AND Clause_No3 IS NULL) AND (Cum_Shipped = @Original_Cum_Shipp" +
                "ed OR @Original_Cum_Shipped IS NULL AND Cum_Shipped IS NULL) AND (Deviation_Num " +
                "= @Original_Deviation_Num OR @Original_Deviation_Num IS NULL AND Deviation_Num I" +
                "S NULL) AND (Eng_Change = @Original_Eng_Change OR @Original_Eng_Change IS NULL A" +
                "ND Eng_Change IS NULL) AND (Extension = @Original_Extension OR @Original_Extensi" +
                "on IS NULL AND Extension IS NULL) AND (Gross_Weight = @Original_Gross_Weight OR " +
                "@Original_Gross_Weight IS NULL AND Gross_Weight IS NULL) AND (Handling_Charge = " +
                "@Original_Handling_Charge OR @Original_Handling_Charge IS NULL AND Handling_Char" +
                "ge IS NULL) AND (Heat_Number = @Original_Heat_Number OR @Original_Heat_Number IS" +
                " NULL AND Heat_Number IS NULL) AND (Invoice_Num = @Original_Invoice_Num OR @Orig" +
                "inal_Invoice_Num IS NULL AND Invoice_Num IS NULL) AND (Item_Code = @Original_Ite" +
                "m_Code OR @Original_Item_Code IS NULL AND Item_Code IS NULL) AND (Job_Code = @Or" +
                "iginal_Job_Code OR @Original_Job_Code IS NULL AND Job_Code IS NULL) AND (Loose_C" +
                "ontainer = @Original_Loose_Container OR @Original_Loose_Container IS NULL AND Lo" +
                "ose_Container IS NULL) AND (Lot_Number = @Original_Lot_Number OR @Original_Lot_N" +
                "umber IS NULL AND Lot_Number IS NULL) AND (Misc_Charges = @Original_Misc_Charges" +
                " OR @Original_Misc_Charges IS NULL AND Misc_Charges IS NULL) AND (Model_Year = @" +
                "Original_Model_Year OR @Original_Model_Year IS NULL AND Model_Year IS NULL) AND " +
                "(Num_Prim_Containers = @Original_Num_Prim_Containers OR @Original_Num_Prim_Conta" +
                "iners IS NULL AND Num_Prim_Containers IS NULL) AND (Num_Sec_Containers = @Origin" +
                "al_Num_Sec_Containers OR @Original_Num_Sec_Containers IS NULL AND Num_Sec_Contai" +
                "ners IS NULL) AND (Part_Desc = @Original_Part_Desc OR @Original_Part_Desc IS NUL" +
                "L AND Part_Desc IS NULL) AND (Part_Number = @Original_Part_Number OR @Original_P" +
                "art_Number IS NULL AND Part_Number IS NULL) AND (Po_No = @Original_Po_No OR @Ori" +
                "ginal_Po_No IS NULL AND Po_No IS NULL) AND (Prim_Container_Code = @Original_Prim" +
                "_Container_Code OR @Original_Prim_Container_Code IS NULL AND Prim_Container_Code" +
                " IS NULL) AND (Prim_Container_Desc = @Original_Prim_Container_Desc OR @Original_" +
                "Prim_Container_Desc IS NULL AND Prim_Container_Desc IS NULL) AND (Prim_Container" +
                "_Weight = @Original_Prim_Container_Weight OR @Original_Prim_Container_Weight IS " +
                "NULL AND Prim_Container_Weight IS NULL) AND (Qty_Shipped = @Original_Qty_Shipped" +
                " OR @Original_Qty_Shipped IS NULL AND Qty_Shipped IS NULL) AND (Sales_Rep = @Ori" +
                "ginal_Sales_Rep OR @Original_Sales_Rep IS NULL AND Sales_Rep IS NULL) AND (Sales" +
                "man_Comm = @Original_Salesman_Comm OR @Original_Salesman_Comm IS NULL AND Salesm" +
                "an_Comm IS NULL) AND (Sec_Container_Code = @Original_Sec_Container_Code OR @Orig" +
                "inal_Sec_Container_Code IS NULL AND Sec_Container_Code IS NULL) AND (Sec_Contain" +
                "er_Desc = @Original_Sec_Container_Desc OR @Original_Sec_Container_Desc IS NULL A" +
                "ND Sec_Container_Desc IS NULL) AND (Sec_Container_Weight = @Original_Sec_Contain" +
                "er_Weight OR @Original_Sec_Container_Weight IS NULL AND Sec_Container_Weight IS " +
                "NULL) AND (Setup_Charge = @Original_Setup_Charge OR @Original_Setup_Charge IS NU" +
                "LL AND Setup_Charge IS NULL) AND (Unit_Cost = @Original_Unit_Cost OR @Original_U" +
                "nit_Cost IS NULL AND Unit_Cost IS NULL) AND (Unit_Price = @Original_Unit_Price O" +
                "R @Original_Unit_Price IS NULL AND Unit_Price IS NULL) AND (Uom = @Original_Uom " +
                "OR @Original_Uom IS NULL AND Uom IS NULL) AND (Warehouse_Code = @Original_Wareho" +
                "use_Code OR @Original_Warehouse_Code IS NULL AND Warehouse_Code IS NULL)";
            this.sqlDeleteCommand2.Connection = this.conn;
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Line_Num", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Line_Num", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Shipper_Num", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Shipper_Num", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Charge_Amt1", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Charge_Amt1", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Charge_Amt2", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Charge_Amt2", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Charge_Amt3", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Charge_Amt3", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Clause_No1", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Clause_No1", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Clause_No2", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Clause_No2", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Clause_No3", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Clause_No3", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Cum_Shipped", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Cum_Shipped", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Deviation_Num", System.Data.SqlDbType.VarChar, 45, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Deviation_Num", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Eng_Change", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Eng_Change", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Extension", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Extension", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Gross_Weight", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Gross_Weight", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Handling_Charge", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Handling_Charge", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Heat_Number", System.Data.SqlDbType.VarChar, 16, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Heat_Number", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Invoice_Num", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Invoice_Num", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Item_Code", System.Data.SqlDbType.VarChar, 22, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Item_Code", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Job_Code", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Job_Code", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Loose_Container", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Loose_Container", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Lot_Number", System.Data.SqlDbType.VarChar, 16, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Lot_Number", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Misc_Charges", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Misc_Charges", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Model_Year", System.Data.SqlDbType.VarChar, 2, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Model_Year", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Num_Prim_Containers", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Num_Prim_Containers", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Num_Sec_Containers", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Num_Sec_Containers", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Part_Desc", System.Data.SqlDbType.VarChar, 35, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Part_Desc", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Part_Number", System.Data.SqlDbType.VarChar, 22, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Part_Number", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Po_No", System.Data.SqlDbType.VarChar, 20, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Po_No", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Prim_Container_Code", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Prim_Container_Code", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Prim_Container_Desc", System.Data.SqlDbType.VarChar, 25, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Prim_Container_Desc", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Prim_Container_Weight", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Prim_Container_Weight", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Qty_Shipped", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Qty_Shipped", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Sales_Rep", System.Data.SqlDbType.VarChar, 6, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Sales_Rep", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Salesman_Comm", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Salesman_Comm", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Sec_Container_Code", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Sec_Container_Code", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Sec_Container_Desc", System.Data.SqlDbType.VarChar, 25, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Sec_Container_Desc", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Sec_Container_Weight", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Sec_Container_Weight", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Setup_Charge", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Setup_Charge", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Unit_Cost", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Unit_Cost", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Unit_Price", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Unit_Price", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Uom", System.Data.SqlDbType.VarChar, 4, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Uom", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Warehouse_Code", System.Data.SqlDbType.VarChar, 6, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Warehouse_Code", System.Data.DataRowVersion.Original, null));
            // 
            // sqlInsertCommand2
            // 
            this.sqlInsertCommand2.CommandText = "INSERT INTO EDI10010(Shipper_Num, Line_Num, Item_Code, Po_No, Part_Number, Part_D" +
                "esc, Cum_Shipped, Gross_Weight, Qty_Shipped, Unit_Price, Extension, Num_Prim_Con" +
                "tainers, Prim_Container_Code, Prim_Container_Desc, Prim_Container_Weight, Num_Se" +
                "c_Containers, Sec_Container_Code, Sec_Container_Desc, Sec_Container_Weight, Uom," +
                " Unit_Cost, Salesman_Comm, Sales_Rep, Heat_Number, Lot_Number, Warehouse_Code, D" +
                "eviation_Num, Invoice_Num, Loose_Container, Handling_Charge, Setup_Charge, Job_C" +
                "ode, Model_Year, Eng_Change, Misc_Charges, Clause_No1, Charge_Amt1, Clause_No2, " +
                "Charge_Amt2, Clause_No3, Charge_Amt3) VALUES (@Shipper_Num, @Line_Num, @Item_Cod" +
                "e, @Po_No, @Part_Number, @Part_Desc, @Cum_Shipped, @Gross_Weight, @Qty_Shipped, " +
                "@Unit_Price, @Extension, @Num_Prim_Containers, @Prim_Container_Code, @Prim_Conta" +
                "iner_Desc, @Prim_Container_Weight, @Num_Sec_Containers, @Sec_Container_Code, @Se" +
                "c_Container_Desc, @Sec_Container_Weight, @Uom, @Unit_Cost, @Salesman_Comm, @Sale" +
                "s_Rep, @Heat_Number, @Lot_Number, @Warehouse_Code, @Deviation_Num, @Invoice_Num," +
                " @Loose_Container, @Handling_Charge, @Setup_Charge, @Job_Code, @Model_Year, @Eng" +
                "_Change, @Misc_Charges, @Clause_No1, @Charge_Amt1, @Clause_No2, @Charge_Amt2, @C" +
                "lause_No3, @Charge_Amt3); SELECT Shipper_Num, Line_Num, Item_Code, Po_No, Part_N" +
                "umber, Part_Desc, Cum_Shipped, Gross_Weight, Qty_Shipped, Unit_Price, Extension," +
                " Num_Prim_Containers, Prim_Container_Code, Prim_Container_Desc, Prim_Container_W" +
                "eight, Num_Sec_Containers, Sec_Container_Code, Sec_Container_Desc, Sec_Container" +
                "_Weight, Uom, Unit_Cost, Salesman_Comm, Sales_Rep, Heat_Number, Lot_Number, Ware" +
                "house_Code, Deviation_Num, Invoice_Num, Loose_Container, Handling_Charge, Setup_" +
                "Charge, Job_Code, Model_Year, Eng_Change, Misc_Charges, Clause_No1, Charge_Amt1," +
                " Clause_No2, Charge_Amt2, Clause_No3, Charge_Amt3 FROM EDI10010 WHERE (Line_Num " +
                "= @Line_Num) AND (Shipper_Num = @Shipper_Num)";
            this.sqlInsertCommand2.Connection = this.conn;
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Shipper_Num", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Shipper_Num", System.Data.DataRowVersion.Current, null));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Line_Num", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Line_Num", System.Data.DataRowVersion.Current, null));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Item_Code", System.Data.SqlDbType.VarChar, 22, "Item_Code"));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Po_No", System.Data.SqlDbType.VarChar, 20, "Po_No"));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Part_Number", System.Data.SqlDbType.VarChar, 22, "Part_Number"));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Part_Desc", System.Data.SqlDbType.VarChar, 35, "Part_Desc"));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Cum_Shipped", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Cum_Shipped", System.Data.DataRowVersion.Current, null));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Gross_Weight", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Gross_Weight", System.Data.DataRowVersion.Current, null));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Qty_Shipped", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Qty_Shipped", System.Data.DataRowVersion.Current, null));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Unit_Price", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Unit_Price", System.Data.DataRowVersion.Current, null));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Extension", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Extension", System.Data.DataRowVersion.Current, null));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Num_Prim_Containers", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Num_Prim_Containers", System.Data.DataRowVersion.Current, null));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Prim_Container_Code", System.Data.SqlDbType.VarChar, 10, "Prim_Container_Code"));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Prim_Container_Desc", System.Data.SqlDbType.VarChar, 25, "Prim_Container_Desc"));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Prim_Container_Weight", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Prim_Container_Weight", System.Data.DataRowVersion.Current, null));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Num_Sec_Containers", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Num_Sec_Containers", System.Data.DataRowVersion.Current, null));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Sec_Container_Code", System.Data.SqlDbType.VarChar, 10, "Sec_Container_Code"));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Sec_Container_Desc", System.Data.SqlDbType.VarChar, 25, "Sec_Container_Desc"));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Sec_Container_Weight", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Sec_Container_Weight", System.Data.DataRowVersion.Current, null));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Uom", System.Data.SqlDbType.VarChar, 4, "Uom"));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Unit_Cost", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Unit_Cost", System.Data.DataRowVersion.Current, null));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Salesman_Comm", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Salesman_Comm", System.Data.DataRowVersion.Current, null));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Sales_Rep", System.Data.SqlDbType.VarChar, 6, "Sales_Rep"));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Heat_Number", System.Data.SqlDbType.VarChar, 16, "Heat_Number"));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Lot_Number", System.Data.SqlDbType.VarChar, 16, "Lot_Number"));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Warehouse_Code", System.Data.SqlDbType.VarChar, 6, "Warehouse_Code"));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Deviation_Num", System.Data.SqlDbType.VarChar, 45, "Deviation_Num"));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Invoice_Num", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Invoice_Num", System.Data.DataRowVersion.Current, null));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Loose_Container", System.Data.SqlDbType.VarChar, 1, "Loose_Container"));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Handling_Charge", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Handling_Charge", System.Data.DataRowVersion.Current, null));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Setup_Charge", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Setup_Charge", System.Data.DataRowVersion.Current, null));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Job_Code", System.Data.SqlDbType.VarChar, 1, "Job_Code"));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Model_Year", System.Data.SqlDbType.VarChar, 2, "Model_Year"));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Eng_Change", System.Data.SqlDbType.VarChar, 10, "Eng_Change"));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Misc_Charges", System.Data.SqlDbType.VarChar, 1, "Misc_Charges"));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Clause_No1", System.Data.SqlDbType.VarChar, 10, "Clause_No1"));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Charge_Amt1", System.Data.SqlDbType.VarChar, 10, "Charge_Amt1"));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Clause_No2", System.Data.SqlDbType.VarChar, 10, "Clause_No2"));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Charge_Amt2", System.Data.SqlDbType.VarChar, 10, "Charge_Amt2"));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Clause_No3", System.Data.SqlDbType.VarChar, 10, "Clause_No3"));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Charge_Amt3", System.Data.SqlDbType.VarChar, 10, "Charge_Amt3"));
            // 
            // sqlSelectCommand2
            // 
            this.sqlSelectCommand2.CommandText = @"SELECT Shipper_Num, Line_Num, Item_Code, Po_No, Part_Number, Part_Desc, Cum_Shipped, Gross_Weight, Qty_Shipped, Unit_Price, Extension, Num_Prim_Containers, Prim_Container_Code, Prim_Container_Desc, Prim_Container_Weight, Num_Sec_Containers, Sec_Container_Code, Sec_Container_Desc, Sec_Container_Weight, Uom, Unit_Cost, Salesman_Comm, Sales_Rep, Heat_Number, Lot_Number, Warehouse_Code, Deviation_Num, Invoice_Num, Loose_Container, Handling_Charge, Setup_Charge, Job_Code, Model_Year, Eng_Change, Misc_Charges, Clause_No1, Charge_Amt1, Clause_No2, Charge_Amt2, Clause_No3, Charge_Amt3 FROM EDI10010 WHERE (Shipper_Num = @Shipper_Num)";
            this.sqlSelectCommand2.Connection = this.conn;
            this.sqlSelectCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Shipper_Num", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Shipper_Num", System.Data.DataRowVersion.Current, null));
            // 
            // sqlUpdateCommand2
            // 
            this.sqlUpdateCommand2.CommandText = "UPDATE EDI10010 SET Shipper_Num = @Shipper_Num, Line_Num = @Line_Num, Item_Code =" +
                " @Item_Code, Po_No = @Po_No, Part_Number = @Part_Number, Part_Desc = @Part_Desc," +
                " Cum_Shipped = @Cum_Shipped, Gross_Weight = @Gross_Weight, Qty_Shipped = @Qty_Sh" +
                "ipped, Unit_Price = @Unit_Price, Extension = @Extension, Num_Prim_Containers = @" +
                "Num_Prim_Containers, Prim_Container_Code = @Prim_Container_Code, Prim_Container_" +
                "Desc = @Prim_Container_Desc, Prim_Container_Weight = @Prim_Container_Weight, Num" +
                "_Sec_Containers = @Num_Sec_Containers, Sec_Container_Code = @Sec_Container_Code," +
                " Sec_Container_Desc = @Sec_Container_Desc, Sec_Container_Weight = @Sec_Container" +
                "_Weight, Uom = @Uom, Unit_Cost = @Unit_Cost, Salesman_Comm = @Salesman_Comm, Sal" +
                "es_Rep = @Sales_Rep, Heat_Number = @Heat_Number, Lot_Number = @Lot_Number, Wareh" +
                "ouse_Code = @Warehouse_Code, Deviation_Num = @Deviation_Num, Invoice_Num = @Invo" +
                "ice_Num, Loose_Container = @Loose_Container, Handling_Charge = @Handling_Charge," +
                " Setup_Charge = @Setup_Charge, Job_Code = @Job_Code, Model_Year = @Model_Year, E" +
                "ng_Change = @Eng_Change, Misc_Charges = @Misc_Charges, Clause_No1 = @Clause_No1," +
                " Charge_Amt1 = @Charge_Amt1, Clause_No2 = @Clause_No2, Charge_Amt2 = @Charge_Amt" +
                "2, Clause_No3 = @Clause_No3, Charge_Amt3 = @Charge_Amt3 WHERE (Line_Num = @Origi" +
                "nal_Line_Num) AND (Shipper_Num = @Original_Shipper_Num) AND (Charge_Amt1 = @Orig" +
                "inal_Charge_Amt1 OR @Original_Charge_Amt1 IS NULL AND Charge_Amt1 IS NULL) AND (" +
                "Charge_Amt2 = @Original_Charge_Amt2 OR @Original_Charge_Amt2 IS NULL AND Charge_" +
                "Amt2 IS NULL) AND (Charge_Amt3 = @Original_Charge_Amt3 OR @Original_Charge_Amt3 " +
                "IS NULL AND Charge_Amt3 IS NULL) AND (Clause_No1 = @Original_Clause_No1 OR @Orig" +
                "inal_Clause_No1 IS NULL AND Clause_No1 IS NULL) AND (Clause_No2 = @Original_Clau" +
                "se_No2 OR @Original_Clause_No2 IS NULL AND Clause_No2 IS NULL) AND (Clause_No3 =" +
                " @Original_Clause_No3 OR @Original_Clause_No3 IS NULL AND Clause_No3 IS NULL) AN" +
                "D (Cum_Shipped = @Original_Cum_Shipped OR @Original_Cum_Shipped IS NULL AND Cum_" +
                "Shipped IS NULL) AND (Deviation_Num = @Original_Deviation_Num OR @Original_Devia" +
                "tion_Num IS NULL AND Deviation_Num IS NULL) AND (Eng_Change = @Original_Eng_Chan" +
                "ge OR @Original_Eng_Change IS NULL AND Eng_Change IS NULL) AND (Extension = @Ori" +
                "ginal_Extension OR @Original_Extension IS NULL AND Extension IS NULL) AND (Gross" +
                "_Weight = @Original_Gross_Weight OR @Original_Gross_Weight IS NULL AND Gross_Wei" +
                "ght IS NULL) AND (Handling_Charge = @Original_Handling_Charge OR @Original_Handl" +
                "ing_Charge IS NULL AND Handling_Charge IS NULL) AND (Heat_Number = @Original_Hea" +
                "t_Number OR @Original_Heat_Number IS NULL AND Heat_Number IS NULL) AND (Invoice_" +
                "Num = @Original_Invoice_Num OR @Original_Invoice_Num IS NULL AND Invoice_Num IS " +
                "NULL) AND (Item_Code = @Original_Item_Code OR @Original_Item_Code IS NULL AND It" +
                "em_Code IS NULL) AND (Job_Code = @Original_Job_Code OR @Original_Job_Code IS NUL" +
                "L AND Job_Code IS NULL) AND (Loose_Container = @Original_Loose_Container OR @Ori" +
                "ginal_Loose_Container IS NULL AND Loose_Container IS NULL) AND (Lot_Number = @Or" +
                "iginal_Lot_Number OR @Original_Lot_Number IS NULL AND Lot_Number IS NULL) AND (M" +
                "isc_Charges = @Original_Misc_Charges OR @Original_Misc_Charges IS NULL AND Misc_" +
                "Charges IS NULL) AND (Model_Year = @Original_Model_Year OR @Original_Model_Year " +
                "IS NULL AND Model_Year IS NULL) AND (Num_Prim_Containers = @Original_Num_Prim_Co" +
                "ntainers OR @Original_Num_Prim_Containers IS NULL AND Num_Prim_Containers IS NUL" +
                "L) AND (Num_Sec_Containers = @Original_Num_Sec_Containers OR @Original_Num_Sec_C" +
                "ontainers IS NULL AND Num_Sec_Containers IS NULL) AND (Part_Desc = @Original_Par" +
                "t_Desc OR @Original_Part_Desc IS NULL AND Part_Desc IS NULL) AND (Part_Number = " +
                "@Original_Part_Number OR @Original_Part_Number IS NULL AND Part_Number IS NULL) " +
                "AND (Po_No = @Original_Po_No OR @Original_Po_No IS NULL AND Po_No IS NULL) AND (" +
                "Prim_Container_Code = @Original_Prim_Container_Code OR @Original_Prim_Container_" +
                "Code IS NULL AND Prim_Container_Code IS NULL) AND (Prim_Container_Desc = @Origin" +
                "al_Prim_Container_Desc OR @Original_Prim_Container_Desc IS NULL AND Prim_Contain" +
                "er_Desc IS NULL) AND (Prim_Container_Weight = @Original_Prim_Container_Weight OR" +
                " @Original_Prim_Container_Weight IS NULL AND Prim_Container_Weight IS NULL) AND " +
                "(Qty_Shipped = @Original_Qty_Shipped OR @Original_Qty_Shipped IS NULL AND Qty_Sh" +
                "ipped IS NULL) AND (Sales_Rep = @Original_Sales_Rep OR @Original_Sales_Rep IS NU" +
                "LL AND Sales_Rep IS NULL) AND (Salesman_Comm = @Original_Salesman_Comm OR @Origi" +
                "nal_Salesman_Comm IS NULL AND Salesman_Comm IS NULL) AND (Sec_Container_Code = @" +
                "Original_Sec_Container_Code OR @Original_Sec_Container_Code IS NULL AND Sec_Cont" +
                "ainer_Code IS NULL) AND (Sec_Container_Desc = @Original_Sec_Container_Desc OR @O" +
                "riginal_Sec_Container_Desc IS NULL AND Sec_Container_Desc IS NULL) AND (Sec_Cont" +
                "ainer_Weight = @Original_Sec_Container_Weight OR @Original_Sec_Container_Weight " +
                "IS NULL AND Sec_Container_Weight IS NULL) AND (Setup_Charge = @Original_Setup_Ch" +
                "arge OR @Original_Setup_Charge IS NULL AND Setup_Charge IS NULL) AND (Unit_Cost " +
                "= @Original_Unit_Cost OR @Original_Unit_Cost IS NULL AND Unit_Cost IS NULL) AND " +
                "(Unit_Price = @Original_Unit_Price OR @Original_Unit_Price IS NULL AND Unit_Pric" +
                "e IS NULL) AND (Uom = @Original_Uom OR @Original_Uom IS NULL AND Uom IS NULL) AN" +
                "D (Warehouse_Code = @Original_Warehouse_Code OR @Original_Warehouse_Code IS NULL" +
                " AND Warehouse_Code IS NULL); SELECT Shipper_Num, Line_Num, Item_Code, Po_No, Pa" +
                "rt_Number, Part_Desc, Cum_Shipped, Gross_Weight, Qty_Shipped, Unit_Price, Extens" +
                "ion, Num_Prim_Containers, Prim_Container_Code, Prim_Container_Desc, Prim_Contain" +
                "er_Weight, Num_Sec_Containers, Sec_Container_Code, Sec_Container_Desc, Sec_Conta" +
                "iner_Weight, Uom, Unit_Cost, Salesman_Comm, Sales_Rep, Heat_Number, Lot_Number, " +
                "Warehouse_Code, Deviation_Num, Invoice_Num, Loose_Container, Handling_Charge, Se" +
                "tup_Charge, Job_Code, Model_Year, Eng_Change, Misc_Charges, Clause_No1, Charge_A" +
                "mt1, Clause_No2, Charge_Amt2, Clause_No3, Charge_Amt3 FROM EDI10010 WHERE (Line_" +
                "Num = @Line_Num) AND (Shipper_Num = @Shipper_Num)";
            this.sqlUpdateCommand2.Connection = this.conn;
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Shipper_Num", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Shipper_Num", System.Data.DataRowVersion.Current, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Line_Num", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Line_Num", System.Data.DataRowVersion.Current, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Item_Code", System.Data.SqlDbType.VarChar, 22, "Item_Code"));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Po_No", System.Data.SqlDbType.VarChar, 20, "Po_No"));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Part_Number", System.Data.SqlDbType.VarChar, 22, "Part_Number"));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Part_Desc", System.Data.SqlDbType.VarChar, 35, "Part_Desc"));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Cum_Shipped", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Cum_Shipped", System.Data.DataRowVersion.Current, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Gross_Weight", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Gross_Weight", System.Data.DataRowVersion.Current, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Qty_Shipped", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Qty_Shipped", System.Data.DataRowVersion.Current, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Unit_Price", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Unit_Price", System.Data.DataRowVersion.Current, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Extension", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Extension", System.Data.DataRowVersion.Current, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Num_Prim_Containers", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Num_Prim_Containers", System.Data.DataRowVersion.Current, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Prim_Container_Code", System.Data.SqlDbType.VarChar, 10, "Prim_Container_Code"));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Prim_Container_Desc", System.Data.SqlDbType.VarChar, 25, "Prim_Container_Desc"));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Prim_Container_Weight", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Prim_Container_Weight", System.Data.DataRowVersion.Current, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Num_Sec_Containers", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Num_Sec_Containers", System.Data.DataRowVersion.Current, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Sec_Container_Code", System.Data.SqlDbType.VarChar, 10, "Sec_Container_Code"));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Sec_Container_Desc", System.Data.SqlDbType.VarChar, 25, "Sec_Container_Desc"));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Sec_Container_Weight", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Sec_Container_Weight", System.Data.DataRowVersion.Current, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Uom", System.Data.SqlDbType.VarChar, 4, "Uom"));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Unit_Cost", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Unit_Cost", System.Data.DataRowVersion.Current, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Salesman_Comm", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Salesman_Comm", System.Data.DataRowVersion.Current, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Sales_Rep", System.Data.SqlDbType.VarChar, 6, "Sales_Rep"));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Heat_Number", System.Data.SqlDbType.VarChar, 16, "Heat_Number"));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Lot_Number", System.Data.SqlDbType.VarChar, 16, "Lot_Number"));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Warehouse_Code", System.Data.SqlDbType.VarChar, 6, "Warehouse_Code"));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Deviation_Num", System.Data.SqlDbType.VarChar, 45, "Deviation_Num"));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Invoice_Num", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Invoice_Num", System.Data.DataRowVersion.Current, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Loose_Container", System.Data.SqlDbType.VarChar, 1, "Loose_Container"));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Handling_Charge", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Handling_Charge", System.Data.DataRowVersion.Current, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Setup_Charge", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Setup_Charge", System.Data.DataRowVersion.Current, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Job_Code", System.Data.SqlDbType.VarChar, 1, "Job_Code"));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Model_Year", System.Data.SqlDbType.VarChar, 2, "Model_Year"));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Eng_Change", System.Data.SqlDbType.VarChar, 10, "Eng_Change"));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Misc_Charges", System.Data.SqlDbType.VarChar, 1, "Misc_Charges"));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Clause_No1", System.Data.SqlDbType.VarChar, 10, "Clause_No1"));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Charge_Amt1", System.Data.SqlDbType.VarChar, 10, "Charge_Amt1"));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Clause_No2", System.Data.SqlDbType.VarChar, 10, "Clause_No2"));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Charge_Amt2", System.Data.SqlDbType.VarChar, 10, "Charge_Amt2"));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Clause_No3", System.Data.SqlDbType.VarChar, 10, "Clause_No3"));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Charge_Amt3", System.Data.SqlDbType.VarChar, 10, "Charge_Amt3"));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Line_Num", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Line_Num", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Shipper_Num", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Shipper_Num", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Charge_Amt1", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Charge_Amt1", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Charge_Amt2", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Charge_Amt2", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Charge_Amt3", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Charge_Amt3", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Clause_No1", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Clause_No1", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Clause_No2", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Clause_No2", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Clause_No3", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Clause_No3", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Cum_Shipped", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Cum_Shipped", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Deviation_Num", System.Data.SqlDbType.VarChar, 45, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Deviation_Num", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Eng_Change", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Eng_Change", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Extension", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Extension", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Gross_Weight", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Gross_Weight", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Handling_Charge", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Handling_Charge", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Heat_Number", System.Data.SqlDbType.VarChar, 16, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Heat_Number", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Invoice_Num", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Invoice_Num", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Item_Code", System.Data.SqlDbType.VarChar, 22, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Item_Code", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Job_Code", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Job_Code", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Loose_Container", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Loose_Container", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Lot_Number", System.Data.SqlDbType.VarChar, 16, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Lot_Number", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Misc_Charges", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Misc_Charges", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Model_Year", System.Data.SqlDbType.VarChar, 2, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Model_Year", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Num_Prim_Containers", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Num_Prim_Containers", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Num_Sec_Containers", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Num_Sec_Containers", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Part_Desc", System.Data.SqlDbType.VarChar, 35, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Part_Desc", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Part_Number", System.Data.SqlDbType.VarChar, 22, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Part_Number", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Po_No", System.Data.SqlDbType.VarChar, 20, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Po_No", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Prim_Container_Code", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Prim_Container_Code", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Prim_Container_Desc", System.Data.SqlDbType.VarChar, 25, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Prim_Container_Desc", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Prim_Container_Weight", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Prim_Container_Weight", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Qty_Shipped", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Qty_Shipped", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Sales_Rep", System.Data.SqlDbType.VarChar, 6, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Sales_Rep", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Salesman_Comm", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Salesman_Comm", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Sec_Container_Code", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Sec_Container_Code", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Sec_Container_Desc", System.Data.SqlDbType.VarChar, 25, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Sec_Container_Desc", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Sec_Container_Weight", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Sec_Container_Weight", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Setup_Charge", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Setup_Charge", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Unit_Cost", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Unit_Cost", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Unit_Price", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Unit_Price", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Uom", System.Data.SqlDbType.VarChar, 4, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Uom", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Warehouse_Code", System.Data.SqlDbType.VarChar, 6, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Warehouse_Code", System.Data.DataRowVersion.Original, null));

        }
        #endregion


        private void GetSelection(bool clearSelection)
        {
            try
            {
                DataTable dt_prev = (DataTable)ViewState["grid"];
                ViewState.Remove("grid");
                int iMinLimit = 0;
                int iMaxLimit = 0;
                string searchParam = string.Empty;

                if (rblTrans.SelectedIndex >= 0 && rblSelection.SelectedIndex >= 0)
                {
                    hdnTrasValue.Value = rblTrans.SelectedIndex.ToString();
                    hdnSelectionValue.Value = rblSelection.SelectedIndex.ToString();
                    if (Session["PageId"] == null)
                    {
                        iMinLimit = 1;
                        iMaxLimit = 50;
                        Session["PageId"] = 1;
                    }
                    else
                    {
                        iMinLimit = Convert.ToInt32(Session["minLimit"]);
                        iMaxLimit = Convert.ToInt32(Session["maxLimit"]);

                        if (iMinLimit == 0 && iMaxLimit == 0)
                        {
                            iMinLimit = 1;
                            iMaxLimit = 50;
                        }
                    }

                    string trans = TransMode;
                    string sel = rblSelection.SelectedItem.Value;

                    string sql = string.Empty;
                    string sid = txtGoTo.Text.Trim();

                    if (isSearch)
                    {
                        if (ddlSearchField.SelectedValue == "Tp_Id")
                        {
                            searchParam = string.Format("AND Tp_Id LIKE '%{0}%'", txtSearch.Text);
                        }
                        else if (ddlSearchField.SelectedValue == "Ship_To")
                        {
                            searchParam = string.Format("AND Ship_To LIKE '%{0}%'", txtSearch.Text);
                        }
                    }
                    if (sel == "New")
                    {
                        if (trans == "856")
                        {
                            if (SidSrch == "Y" && sid.Length > 0)                           
                            {
                                sql = "SELECT * FROM EDI1000V WHERE Shipper_Num >='" + sid + "' " + searchParam;
                            }
                            else
                            {
                                searchParam = searchParam.Replace("AND", "WHERE");
                                sql = "SELECT * FROM EDI1000V " + searchParam + " ORDER BY " + SortColumn + " DESC";
                            }

                            string path = "";
                            string backupDir = "";

                            path = string.Format("{0}/Integrated/In/", Server.MapPath(Request.ApplicationPath));
                            ImportShippers(path);

                            string hdrXml = path + "ShippingHeader.xml";    // sam 5/31/2013 backup and delete XML files
                            if (File.Exists(hdrXml))
                            {
                                backupDir = path + "XmlBackups/";
                                string mon = DateTime.Now.Month.ToString("00");
                                string day = DateTime.Now.Day.ToString("00");
                                string year = DateTime.Now.Year.ToString();

                                string hrs = DateTime.Now.TimeOfDay.Hours.ToString();
                                string mins = DateTime.Now.TimeOfDay.Minutes.ToString();

                                string time = year + mon + day + hrs + mins;

                                string hdrRename = backupDir + "ShippingHeader_" + time + ".xml";
                                File.Move(hdrXml, hdrRename);   // rename file

                                File.Delete(hdrXml);

                            }

                            string dtlXml = path + "ShippingDetail.xml";    // sam 5/31/2013 backup and delete XML files
                            if (File.Exists(dtlXml))
                            {
                                backupDir = path + "XmlBackups/";

                                string mon = DateTime.Now.Month.ToString("00");
                                string day = DateTime.Now.Day.ToString("00");
                                string year = DateTime.Now.Year.ToString();

                                string hrs = DateTime.Now.TimeOfDay.Hours.ToString();
                                string mins = DateTime.Now.TimeOfDay.Minutes.ToString();

                                string time = year + mon + day + hrs + mins;

                                string dtlRename = backupDir + "ShippingDetail_" + time + ".xml";
                                File.Move(dtlXml, dtlRename);   // rename file

                                File.Delete(dtlXml);
                            }


                            //// Sam - 02/02/2012 - Read text files and convert to XML (Feblo - Nexteer EDI).

                            string fn = "seasnf.txt";
                            string ff = string.Format("{0}/Integrated/FlatFiles/{1}", Server.MapPath(Request.ApplicationPath), fn);

                            if (File.Exists(ff))
                            {
                                ConvertTextToXml.IntegrateTextToXml(Server.MapPath(Request.ApplicationPath));
                                path = string.Format("{0}/Integrated/FlatFiles/", Server.MapPath(Request.ApplicationPath));
                                ImportShippers(path);
                            }

                        }
                        else if (trans == "846")
                        {
                            searchParam = string.Format("AND EDI60100.Tp_Id LIKE '%{0}%'", txtSearch.Text);

                            sql = @"SELECT EDI60100.Inv_Advice_No, EDI60100.Inv_Advice_Date, EDI60100.Plant_Id, EDI60100.Function_Cd," +
                                  @"EDI60100.Tp_Id,EDI20000.File_Id, EDI20000.File_Name, EDI20000.File_Size, EDI20000.Create_Date, " +
                                  @" '' as Ready_To_Send, '' as Shipper_Num,'' as Ship_Date, '' as Cust_Code, '' as Ship_To FROM EDI60100 LEFT OUTER JOIN EDI20000 ON EDI60100.File_Id = EDI20000.File_Id " + searchParam;
                        }
                    }


                    if (sel == "History")
                    {
                        if (trans == "856")
                        {
                            if (!clearSelection)
                            {
                                if (SidSrch == "Y" && sid.Length > 0)
                                {
                                    sql = "SELECT * FROM EDI2000V WHERE Shipper_Num >= '" + sid + "'" +" "+searchParam ;
                                }
                                else
                                {
                                    searchParam = searchParam.Replace("AND", "WHERE");
                                    
                                    sql = @"select * from EDI2000V " + searchParam + " ORDER BY " + SortColumn + " DESC";
                                }
                            }
                            else
                            {
                                searchParam = searchParam.Replace("AND", "WHERE");

                                sql = @"select * from EDI2000V " + searchParam + " ORDER BY " + SortColumn + " DESC";
                            }
                        }
                        else if (trans == "846")  // added on 03/11/21
                        {
                            searchParam = string.Format("AND EDI60100.Tp_Id LIKE '%{0}%'", txtSearch.Text);
                          
                            sql = @"SELECT EDI60100.Inv_Advice_No, EDI60100.Inv_Advice_Date, EDI60100.Plant_Id, " +
                                  @"EDI60100.Function_Cd, EDI60100.Tp_Id, EDI20000.File_Id, EDI20000.File_Name, EDI20000.File_Size, " +
                                  @"EDI20000.Create_Date,'' as Ready_To_Send, '' as Shipper_Num,'' as Ship_Date, '' as Cust_Code, '' as Ship_To " +
                                  @" FROM EDI60100 LEFT OUTER JOIN EDI20000 ON EDI60100.File_Id = EDI20000.File_Id " + searchParam ;
                        }
                    }

                    if (sql != string.Empty)
                    {
                        DataTable dt = Vit.GetDataRecords(sql);   // datatable from view EDI1000V or EDI2000V
                        int RowsCnt = 0;
                        //foreach (DataRow drw in dt.Rows)        // for each row in the view
                        //{                       
                        //    string tp1 = Vit.GetFieldValue(drw, "Tp_Id");
                        //    string tp2 = Vit.GetFieldValue(drw, "TpId");
                        //    if (tp1 == null || tp1.Length == 0)
                        //        drw["Tp_Id"] = drw["TpId"];
                        //}

                        if (dt.Rows.Count > 0)
                        {
                            //RowsCnt = Convert.ToInt32(dt.Rows[0]["RowsCnt"]);
                            RowsCnt = dt.Rows.Count;
                        }
                        Session["RowsCnt"] = RowsCnt;

                        if (iMaxLimit >= RowsCnt)
                            btnTopNext.Visible = btnNext.Visible = false;
                        else
                            btnTopNext.Visible = btnNext.Visible = true;

                        //dt.Columns.Remove("RowsCnt");
                        //dt.Columns.Remove("Row_Num");

                        if (Convert.ToInt32(Session["PageId"]) > 1)
                            btnPrevious.Visible = btnTopPrev.Visible = true;
                        else
                            btnPrevious.Visible = btnTopPrev.Visible = false;


                        DataColumn dc = new DataColumn("Selection", typeof(bool));
                        dc.DefaultValue = false;
                        dt.Columns.Add(dc);

                        if (!clearSelection)
                        {
                            for (int i = 0; i < dt.Rows.Count; i++)
                            {
                                string select = string.Empty;
                                if (trans == "856") // mark 3-13-15: correction from 'sel' to 'trans'
                                    select = GetFilter(Vit.GetFieldValue(dt.Rows[i], "Shipper_Num"));
                                else if (trans == "846")
                                    select = GetFilter(Vit.GetFieldValue(dt.Rows[i], "Inv_Advice_Num"));

                                if (select.Length > 0)
                                {
                                    DataRow[] dr_prev = dt_prev.Select(select);
                                    if (dr_prev.Length > 0)
                                        dt.Rows[i]["Selection"] = dr_prev[0]["Selection"];
                                }
                            }
                        }
                        ViewState["grid"] = dt;
                       
                    }
                    else
                    {
                        btnTopPrev.Visible = btnTopNext.Visible = btnPrevious.Visible = btnNext.Visible = false;
                    }
                }
                BindDataGrid();
                //SortDataGrid("Create_Date");
                setPageNumber();
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        private string GetFilter(string val)
        {
            if (TransMode == "856")
                return "Shipper_Num = " + val;
            else if (TransMode == "846")
                return "Inv_Advice_No = '" + val + "'";
            else
                return string.Empty;
        }


        // ====================================== IMPORT SHIPPERS =====================================

        #region Import Shippers
        private void ImportShippers(string xmlpath)         // sam new 2/3/12 added param "xmlpath" to 
        {                                                   // to pass both paths for XML files.
                       
            try
            {
                DataRow[] hdrRows = GetXmlRows("ShippingHeader.xml", xmlpath);    // sam 2/2/12 replaces above line

                if (hdrRows != null && hdrRows.Length > 0)   // hdrRows - only contains new shippers not imported
                {  
                  
                    DataRow[] dtlRows = GetXmlRows("ShippingDetail.xml", xmlpath);           // SAM 12/2/2010

                    foreach (DataRow dr in hdrRows)             // loop thru header rows 
                    {
                        string sid5 = "", sid6 = "", xmlSid = "";
                        string sqll = "";

                        xmlSid = Vit.GetFieldValue(dr, "Shipper_Num");     // SAM GET SHIPPER NO FROM XML
                        sqll = @"SELECT Shipper_Num FROM EDI10005 WHERE Shipper_Num = '" + xmlSid + "'";
                        sid5 = Vit.GetScalar(sqll);

                        sqll = @"SELECT Shipper_Num FROM EDI10006 WHERE Shipper_Num = '" + xmlSid + "'";
                        sid6 = Vit.GetScalar(sqll);

                        if (sid5 == null && sid6 == null)  // SAM 12/2/2010 if shipper doesn't exist then import.
                        {
                            UpdateProcessing(new DataRow[] { dr }, daHdr, "EDI10005");      // update header row

                            if (dtlRows != null && dtlRows.Length > 0)
                            {
                                ArrayList dtlArray = new ArrayList();
                                foreach (DataRow drr in dtlRows)            // select all detail rows matching hdr row
                                {
                                    if (Vit.GetFieldValue(dr, "Shipper_Num").Length > 0 && Vit.GetFieldValue(dr, "Shipper_Num") == Vit.GetFieldValue(drr, "Shipper_Num"))
                                        dtlArray.Add(drr);
                                }
                                if (dtlArray.Count > 0)                     // update corresponding detail records.
                                    UpdateProcessing((DataRow[])dtlArray.ToArray(typeof(DataRow)), daDtl, "EDI10010");
                            }
                        }
                    }

                    UpdateReturnable(hdrRows, dtlRows);
                    UpdateSerial(hdrRows, dtlRows);
                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        private DataRow[] GetXmlRows(string fileName, string filter)
        {
            //string path = string.Format("{0}/Integrated/In/{1}", Server.MapPath(Request.ApplicationPath), fileName);

            string path = filter + fileName;        // sam new 2/2/2012 passed path in filter string
            if (File.Exists(path))
            {
                DataSet ds = new DataSet();
                ds.ReadXml(path);                    // read XML header/detail files
                if (ds.Tables.Count > 0)             // if table found then...
                    return ds.Tables[0].Select();    // Sam 12/2/2010 select ALL shippers in XML file 
            }
            return null;
        }

        //---------------------------------------------------------------------------------------------------
        //private ArrayList GetNewShippers(DataRow[] rows)
        //{
        //    ArrayList al = new ArrayList();
        //    foreach (DataRow dr in rows)
        //    {
        //        string s = Vit.GetFieldValue(dr, "Shipper_Num");
        //        if (al.IndexOf(s) < 0)
        //            al.Add(s);
        //    }
        //    return al;
        //}


        //------------------------------------ UPDATE IMPORTED FILES -------------------------------------

        // sam testing check out option 2/18/2010....

        private void UpdateProcessing(DataRow[] rows, SqlDataAdapter da, string tname)
        {
            try
            {
                DataTable toTable = new DataTable(tname);
                da = CreateDataAdapter(tname, Vit.GetFieldValue(rows[0], "Shipper_Num"));
                da.Fill(toTable);

                DataTable InvTable;
                SqlDataAdapter da810;

                if (tname == "EDI10005")
                {
                    InvTable = new DataTable("EDI10020");
                    da810 = new SqlDataAdapter();
                    da810 = CreateDataAdapter("EDI10020", Vit.GetFieldValue(rows[0], "Shipper_Num"));
                }
                else
                {
                    InvTable = new DataTable("EDI10025");
                    da810 = new SqlDataAdapter();
                    da810 = CreateDataAdapter("EDI10025", Vit.GetFieldValue(rows[0], "Shipper_Num"));
                }
                da810.Fill(InvTable);


                //da.SelectCommand.Parameters["@Shipper_Num"].Value = Convert.ToDecimal(Vit.GetFieldValue(rows[0], "Shipper_Num"));


                if (tname == "EDI10005")                           // if importing header file
                {
                    foreach (DataRow fromRow in rows)              // rows from xml import file
                    {
                        shipTo = Vit.GetFieldValue(fromRow, "Asn_Destination");
                        sidNo = Vit.GetFieldValue(fromRow, "Shipper_Num");

                        //   get trading partner Id from TP file.
                        string mfgSrc = Vit.GetFieldValue(fromRow, "Mfg_Source");
                        string asnSupl = Vit.GetFieldValue(fromRow, "Asn_Supplier");

                        string sqll = "";
                        string divCd = "";
                        string mSrc = "";                    // sam 3/21/2011 to check for Honda codes. 

                        if (mfgSrc.Trim().Length > 4)
                            mSrc = mfgSrc.Substring(0, 4);   // sam 3/21/2011 to check for Honda codes.

                        if (mfgSrc == "F159B" || mfgSrc == "04000" || mfgSrc == "BENTUSA" || mfgSrc == "BENTMEX" || mfgSrc == "MS158145")   // SAM 5/18/18 ADDED "MS158145" for OMMC/OMMCGS
                        {
                            if (mfgSrc == "04000" && asnSupl != null && asnSupl.Length >= 5)
                            {
                                asnSupl = asnSupl.Substring(0, 5);
                                sqll = @"SELECT Tp_Id FROM EDI00100 WHERE Mfg_Source = '" + mfgSrc + "' AND (LEFT(Our_Intchg_Id, 5) = '" + asnSupl + "')";
                            }
                            else
                            {
                                if (mfgSrc == "MS158145" && asnSupl != null && asnSupl.Length >= 5)     // SAM NEW 7/25/2019    FOR OMMC/OMMCGS
                                    sqll = @"SELECT Tp_Id FROM EDI00100 WHERE Mfg_Source = '" + mfgSrc + "' AND (SUBSTRING(Our_Intchg_Id, 4, 5) = '" + asnSupl + "')";
                                else
                                    sqll = @"SELECT Tp_Id FROM EDI00100 WHERE Mfg_Source = '" + mfgSrc + "' AND Our_Intchg_Id = '" + asnSupl + "'";
                            }

                            tpId = Vit.GetScalar(sqll);
                        }
                        else
                        {
                            if (mfgSrc == "88835" || mfgSrc == "88120" || mfgSrc == "88121" ||
                                mfgSrc == "88122" || mfgSrc == "17501" || mfgSrc == "14001" ||
                                mfgSrc == "14502")
                            {
                                sqll = @"SELECT Tp_Id FROM EDI80005 WHERE Asn_Supplier = '" + asnSupl + "' AND Mfg_Source = '" + mfgSrc + "'";

                                //sqll = @"SELECT Tp_Id FROM EDI00100 WHERE Our_Appl_Id = '" + asnSupl + "' AND Mfg_Source IN ('88835', '88120', '88121', '88122', '17501', '14502', '14001')";
                                tpId = Vit.GetScalar(sqll);

                            }
                            else
                            {           // sam 3/21/2011 added following if statement for Honda Mfg Divisions.
                                //if (mSrc == "HOAM" || mSrc == "HAHM" || mSrc == "HCAN" || mSrc == "HMFG" ||
                                //    mSrc == "HCMH" || mSrc == "HTRN" || mSrc == "HHPE" || mSrc == "HSCT" || mSrc == "HHPG")

                                if (mfgSrc == "HONDANAEDIPRD")      // SAM NEW 3/9/2023 For new Honda mfg source.
                                {
                                    sqll = @"SELECT Tp_Id FROM EDI80005 WHERE Asn_Supplier = '" + asnSupl + "' AND Mfg_Source = '" + mfgSrc + "'";
                                    tpId = Vit.GetScalar(sqll);
                                                                       
                                }
                                else
                                {                 // sam 4/5/2011 DURA division codes...
                                    if (mfgSrc == "005461520S" || mfgSrc == "789367273S" || mfgSrc == "812883379S")
                                    {
                                        sqll = @"SELECT Tp_Id FROM EDI80005 WHERE Asn_Supplier = '" + asnSupl + "' AND Mfg_Source = '" + mfgSrc + "'";
                                        tpId = Vit.GetScalar(sqll);
                                    }
                                    else
                                    {            // sam 4/5/2011 TOWER division codes...
                                        if (mfgSrc == "005398615" || mfgSrc == "006407126" ||
                                            mfgSrc == "139890557" || mfgSrc == "877233502" ||
                                            mfgSrc == "879719912")
                                        {
                                            sqll = @"SELECT Tp_Id FROM EDI80005 WHERE Asn_Supplier = '" + asnSupl + "' AND Mfg_Source = '" + mfgSrc + "'";
                                            tpId = Vit.GetScalar(sqll);
                                        }
                                        else
                                        {            // L&W Engineering
                                            if (mfgSrc == "606645075" || mfgSrc == "801685900")
                                            {
                                                sqll = @"SELECT Tp_Id FROM EDI80005 WHERE Asn_Supplier = '" + asnSupl + "' AND Mfg_Source = '" + mfgSrc + "'";
                                                tpId = Vit.GetScalar(sqll);
                                            }
                                            else
                                            {                   // sam new 6/29/2015 for Nexteer & NexteerJy USA or Nexteer Mexico
                                                if (mfgSrc == "005356878" || mfgSrc == "033575437" || mfgSrc == "036226483" || mfgSrc == "812563302" || mfgSrc == "812823415")
                                                {
                                                    sqll = @"SELECT Tp_Id FROM EDI80005 WHERE Asn_Supplier = '" + asnSupl + "' AND Mfg_Source = '" + mfgSrc + "'";
                                                    tpId = Vit.GetScalar(sqll);
                                                }
                                                else
                                                {               // MIDWAY
                                                    if (mfgSrc == "144220613" || mfgSrc == "944401769" || mfgSrc == "614352086" || mfgSrc == "603229485" || mfgSrc == "076159925" ||     // sam new for MIDWAY 4/20/2016
                                                        mfgSrc == "611727616" || mfgSrc == "929288082" || mfgSrc == "101647709")
                                                    {
                                                        sqll = @"SELECT Tp_Id FROM EDI80005 WHERE Asn_Supplier = '" + asnSupl + "' AND Mfg_Source = '" + mfgSrc + "'";
                                                        tpId = Vit.GetScalar(sqll);
                                                    }
                                                    else
                                                    {           // PISTON & THK - SAM 2/1/2019 COMBINED BOTH TP
                                                        if (mfgSrc == "109507379" || mfgSrc == "081013490" ||                               // PISTON: 2 plants 10/18/2018
                                                            mfgSrc == "202564167" || mfgSrc == "203582838" || mfgSrc == "079871790" ||      //    THK: 3 plants 2/01/2019
                                                            mfgSrc == "078500497" || mfgSrc == "079431012" || mfgSrc == "106754013" || mfgSrc == "115307787" || mfgSrc == "809700909")  // TENNECO: 4 plants 3/4/2019
                                                        {
                                                            sqll = @"SELECT Tp_Id FROM EDI80005 WHERE Asn_Supplier = '" + asnSupl + "' AND Mfg_Source = '" + mfgSrc + "'";
                                                            tpId = Vit.GetScalar(sqll);
                                                        }
                                                        else
                                                        {
                                                            if (mfgSrc == "002121064" || mfgSrc == "071890305" || mfgSrc == "107978962" || mfgSrc == "161955380" || mfgSrc == "170114776" ||      // TOYOTA 5/10/2021
                                                                mfgSrc == "808369495" || mfgSrc == "812678378" || mfgSrc == "812821996" || mfgSrc == "961659588" || mfgSrc == "965703366")
                                                            {
                                                                sqll = @"SELECT Tp_Id FROM EDI80005 WHERE Asn_Supplier = '" + asnSupl + "' AND Mfg_Source = '" + mfgSrc + "'";
                                                                tpId = Vit.GetScalar(sqll);
                                                            }
                                                            else
                                                            {
                                                                if (mfgSrc == "012839643")          // SAM NEW 7/24/2017 DELPHIABB and GMCH (BOTH DELPHI PLANTS)
                                                                {
                                                                    if (shipTo == "J201")
                                                                        tpId = "GMCH";              // SAM NEW 7/24/2017 had to hardcode T.P. because both use the same
                                                                    else                            // Mfg_Source and Asn_Supplier.
                                                                        tpId = "DELPHIABB";         // shipTo = "J701" DELPHIABB/MAHLE
                                                                }
                                                                else
                                                                {
                                                                    if (mfgSrc == "831144196" || mfgSrc == "831144063")      // sam new 5/24/2021 Ventra
                                                                    {
                                                                        sqll = @"SELECT Tp_Id FROM EDI80005 WHERE Asn_Supplier = '" + asnSupl + "' AND Mfg_Source = '" + mfgSrc + "'";
                                                                        tpId = Vit.GetScalar(sqll);
                                                                    }
                                                                    else
                                                                    {
                                                                        if (mfgSrc == "081325097" || mfgSrc == "957906738")         // sam new 9/5/2023 COOPER
                                                                        {
                                                                            sqll = @"SELECT Tp_Id FROM EDI80005 WHERE Asn_Supplier = '" + asnSupl + "' AND Mfg_Source = '" + mfgSrc + "'";
                                                                            tpId = Vit.GetScalar(sqll);
                                                                        }
                                                                        else
                                                                        {
                                                                            sqll = @"SELECT Tp_Id FROM EDI00100 WHERE Mfg_Source = '" + mfgSrc + "'";
                                                                            tpId = Vit.GetScalar(sqll);
                                                                        }
                                                                    }
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }

                        plantId = Vit.GetScalar("SELECT Plant_Id FROM EDI40040 WHERE Mfg_Plant = '" + shipTo + "'");

                        if (plantId == null || plantId.Length == 0)
                            plantId = Vit.GetScalar("SELECT Plant_Id FROM EDI850HD WHERE Ship_To = '" + shipTo + "'");


                        string inDate = Vit.GetFieldValue(fromRow, "Ship_Date");
                        shpDt = DateTime.Parse(inDate);
                        shipDt = new DateTime(shpDt.Year, shpDt.Month, shpDt.Day);

                        windTm = Vit.GetFieldValue(fromRow, "Window_Time");
                        windTm = windTm.Replace(".", ":");
                        int colPos = windTm.IndexOf(":");
                        if (windTm.Length > 3)
                        {
                            int hr = int.Parse(windTm.Substring(0, colPos));        // hr = 0 thru 23
                            int mn = int.Parse(windTm.Substring(colPos + 1));       // mn = 0 thru 59
                            int sc = 00;                                            // sc = 0 thru 59
                            if (mn > 59)
                                mn = 59;

                            shipTm = new DateTime(1900, 1, 1, hr, mn, sc);
                        }
                        else
                            windTm = "12:00";     // default

                        fromRow["Ship_Date"] = inDate + " " + windTm;
                        fromRow["Mfg_Source"] = mfgSrc;                     // Sam added new 8/18/2009

                        DataRow toRow = toTable.NewRow();                   // CREATE NEW ROW
                        foreach (DataColumn toCol in toRow.Table.Columns)
                            SetValue(fromRow, toRow, toCol.ColumnName);     // updates column by column

                        toTable.Rows.Add(toRow);                            // toRow = EDI10005 or EDI10010 hdr/dtl 



                        // sam 10/8/2014 new to update 810 Inv. Header file EDI10020 for Outbound810 processing

                        string intPlnt = Vit.GetFieldValue(fromRow, "Ship_To");
                        elecInv = Vit.GetScalar("SELECT Ele_Inv_Flg FROM OSI00120 WHERE Plant = '" + intPlnt + "'");
                        if (elecInv != null && elecInv.Trim() == "Y")
                        {
                            DataRow invHdrRow = InvTable.NewRow();
                            foreach (DataColumn hdrCol in invHdrRow.Table.Columns)
                                SetValue(fromRow, invHdrRow, hdrCol.ColumnName);

                            InvTable.Rows.Add(invHdrRow);
                        }

                    }
                }
                else              // If EDI10010 detail
                {
                    if (tpId != "HONDA" && tpId != "HONDATV" && tpId != "PLEX" && tpId != "MIDWAY" && tpId != "MODINE" &&
                        tpId != "OMMC"  && tpId != "OMMCGS"  && tpId != "MINERVA" && tpId != "BENTELER")                    // SAM Added BENTELER 3/17/2025     // && tpId != "COOPER")
                    {
                        foreach (DataRow fromRow in rows)                       // rows from xml import file
                        {
                            prtNum = Vit.GetFieldValue(fromRow, "Part_Number");     // SAM 11/10/22 for Hyundai DCR No.
                            
                            DataRow toRow = toTable.NewRow();                   // CREATE NEW ROW
                            foreach (DataColumn toCol in toRow.Table.Columns)
                                SetValue(fromRow, toRow, toCol.ColumnName);

                            toTable.Rows.Add(toRow);


                            //  sam 10/8/2014 new section below to update new 810 Inv. Detail file EDI10025 

                            if (elecInv != null && elecInv.Trim() == "Y")
                            {
                                DataRow invDtlRow = InvTable.NewRow();
                                foreach (DataColumn dtlCol in invDtlRow.Table.Columns)
                                    SetValue(fromRow, invDtlRow, dtlCol.ColumnName);

                                InvTable.Rows.Add(invDtlRow);
                            }

                        }

                    }
                    else              // do if PLEX, MIDWAY, MODINE, OMMC, MINERVA, COOPER
                    {
                        if (tpId == "PLEX" || tpId == "MIDWAY" || tpId == "MODINE" || tpId == "OMMC" || tpId == "OMMCGS" || tpId == "MINERVA" || tpId == "BENTELER")  // SAM 3/17/25    // || tpId == "COOPER")
                        {
                            int lineNo = 0;

                            DataTable dt = Vit.GetDataRecords("SELECT * FROM OSI20160 WHERE INVCNMBR = " + sidNo);
                            if (dt.Rows.Count > 0)
                            {
                                string lstMastSerl = "";
                                string lstPart = "";

                                int totalCntQty = 0;                     // sum up total qty per container

                                foreach (DataRow dr in dt.Rows)          // for each row in OSI20160 serial no's
                                {
                                    DataRow toRow = toTable.NewRow();    // create new EDI10010 Dtl row

                                    string part     = Vit.GetFieldValue(dr, "Part_Number");                  // part from OSI20160
                                    string mastSerl = Vit.GetFieldValue(dr, "Master_Serial_Num");
                                    string cntrSerl = Vit.GetFieldValue(dr, "Container_Serial_Num");
                                    string cntrQty  = Vit.GetFieldValue(dr, "Container_Qty");
                                    int        cQty = int.Parse(cntrQty);

                                    foreach (DataRow fromRow in rows)      // row from XML Dtl file
                                    {
                                        string fromPart = Vit.GetFieldValue(fromRow, "Part_Number");                      // dr      = datarow from OSI20160
                                        string poNumber = Vit.GetFieldValue(fromRow, "Po_No");                            // toRow   = new row for table EDI10010
                                        string uom      = Vit.GetFieldValue(fromRow, "Uom");                              // fromRow = row from XML detail file (EDI10010)
                                        string prmCntr  = Vit.GetFieldValue(fromRow, "Prim_Container_Code");
                                        string secCntr  = Vit.GetFieldValue(fromRow, "Sec_Container_Code").Trim();

                                        if (part == fromPart)         // if parts from OSI20160 & XML Dtl file are equal
                                        {
                                            if (mastSerl != lstMastSerl)        // if new master serial then add
                                            {
                                                lineNo = lineNo + 1;

                                                toRow["Shipper_Num"] = Convert.ToInt32(sidNo);
                                                toRow["Line_Num"] = Convert.ToInt32(lineNo);
                                                toRow["Po_No"] = poNumber;
                                                toRow["Part_Number"] = part;
                                                toRow["Part_Desc"] = Vit.GetFieldValue(fromRow, "Part_Desc");
                                                toRow["Cum_Shipped"] = Vit.GetFieldValue(fromRow, "Cum_Shipped");
                                                toRow["Qty_Shipped"] = cQty.ToString();
                                                toRow["Uom"] = uom;
                                                toRow["Unit_Price"] = fromRow["Unit_Price"];

                                                toRow["Num_Prim_Containers"] = 1;
                                                toRow["Num_Sec_Containers"] = 1;
                                                toRow["Prim_Container_Code"] = fromRow["Prim_Container_Code"];
                                                toRow["Sec_Container_Code"] = fromRow["Sec_Container_Code"];
                                                toRow["Sec_Container_Desc"] = fromRow["Sec_Container_Desc"];
                                                toRow["Prim_Container_Desc"] = fromRow["Prim_Container_Desc"];
                                                toRow["Pallet_Serial_No"] = mastSerl;

                                                totalCntQty += cQty;        // cum up the cntr quantities

                                                toTable.Rows.Add(toRow);

                                                lstMastSerl = mastSerl;
                                                lstPart = part;

                                            }
                                            else                  // else if same master serial then update
                                            {
                                                if (mastSerl != null && mastSerl.Length > 0)
                                                {
                                                    string shpQty = toTable.Rows[lineNo - 1]["Qty_Shipped"].ToString();
                                                    string numCtn = toTable.Rows[lineNo - 1]["Num_Sec_Containers"].ToString();

                                                    int sq1 = int.Parse(shpQty) + cQty;
                                                    int nc1 = int.Parse(numCtn) + 1;

                                                    toTable.Rows[lineNo - 1].Delete();                  // delete the last row and rewrite new row.

                                                    toRow["Shipper_Num"] = Convert.ToInt32(sidNo);
                                                    toRow["Line_Num"] = Convert.ToInt32(lineNo);
                                                    toRow["Po_No"] = poNumber;
                                                    toRow["Part_Number"] = part;
                                                    toRow["Part_Desc"] = Vit.GetFieldValue(fromRow, "Part_Desc");
                                                    toRow["Cum_Shipped"] = Vit.GetFieldValue(fromRow, "Cum_Shipped");
                                                    toRow["Qty_Shipped"] = sq1.ToString();
                                                    toRow["Uom"] = uom;
                                                    toRow["Unit_Price"] = fromRow["Unit_Price"];

                                                    toRow["Num_Prim_Containers"] = 1;
                                                    toRow["Num_Sec_Containers"] = nc1;
                                                    toRow["Prim_Container_Code"] = fromRow["Prim_Container_Code"];
                                                    toRow["Sec_Container_Code"] = fromRow["Sec_Container_Code"];
                                                    toRow["Sec_Container_Desc"] = fromRow["Sec_Container_Desc"];
                                                    toRow["Prim_Container_Desc"] = fromRow["Prim_Container_Desc"];
                                                    toRow["Pallet_Serial_No"] = mastSerl;

                                                    toTable.Rows.Add(toRow);

                                                    lstMastSerl = mastSerl;
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                        else                        // DO HONDA....
                        {
                            int numSecCtr = 0;      // sam 9/25/2013 new to cum up seconary cntrs and add to header
                            int lineNo = 0;
                            DataTable dt = Vit.GetDataRecords("SELECT * FROM OSI20160 WHERE INVCNMBR = " + sidNo);

                            if (dt.Rows.Count > 0)
                            {
                                string lstMastSerl = "";
                                string batchNo  = "";
                                string lstBatch = "";
                                string lotNo    = "";
                                string lstLotNo = "";
                                string lstPart  = "";
                                string lstDevNo = "";           // SAM NEW 11/27/2023 new to check on if Order No changes.
                                                            
                                int totalCntQty = 0;            // sum up total qty per container
                                string line = "";
                                int totOrdQty = 0;              // SAM NEW 11/27/2023 Total qty per Order No.

                                ArrayList lnArray = new ArrayList();

                                foreach (DataRow dr in dt.Rows)          // for each row in OSI20160 serial no's
                                {
                                    DataRow toRow = toTable.NewRow();    // create new EDI10010 Dtl row
                                    lineNo = lineNo + 1;                 // line number for detail file

                                    string part     = Vit.GetFieldValue(dr, "Part_Number");              // part from OSI20160
                                    string mastSerl = Vit.GetFieldValue(dr, "Master_Serial_Num");
                                    string cntrSerl = Vit.GetFieldValue(dr, "Container_Serial_Num");
                                    string cntrQty  = Vit.GetFieldValue(dr, "Container_Qty");
                                    int cQty = int.Parse(cntrQty);

                                    string pickOrdNo = Vit.GetFieldValue(dr, "Pick_Order_Number");
                                    string seqNum    = Vit.GetFieldValue(dr, "Seq_Num");

                                    string skip = "";

                                    DataTable dtTime;       // sam 3/23/2011

                                    totOrdQty += cQty;      // SAM NEW 11/27/2023
                                    
                                    int occur = 0;
                                    int exists = 0;
                                    foreach (DataRow xmlrws in rows)        // xml detail rows.
                                    {
                                        string xmlPart = Vit.GetFieldValue(xmlrws, "Part_Number");
                                        if (part == xmlPart)
                                            exists = exists + 1;  // count number of times same part exists in XML file
                                    }


                                    DataRow prevRw = null;

                                    foreach (DataRow fromRow in rows)      // row from XML Dtl file
                                    {
                                        if (skip == "y")
                                            continue;
                                        
                                        string fromPart = Vit.GetFieldValue(fromRow, "Part_Number");
                                        string poNumber = Vit.GetFieldValue(fromRow, "Po_No");       // to read 850
                                        string uom      = Vit.GetFieldValue(fromRow, "Uom");         // SAM 10/11/2018

                                        decimal qtyShpd  = decimal.Parse(Vit.GetFieldValue(fromRow, "Qty_Shipped"));
                                        int qtyshp = Convert.ToInt32(qtyShpd);
                                        string devNum   = Vit.GetFieldValue(fromRow, "Manifest_No");        // SAM 11/2/2023 NEW FOR HONDA. Order_No from GP is stored in Manifest_No in XML file.


                                        if (part == fromPart)    // if parts from OSI20160 & XML Dtl file are equal
                                        {

                                            //========================================== SAM NEW 02/02/2024 Get Ipp tags/Cds from new table OSI10455...table is built in GP
                                            string ippCd1  = "", ippCd2  = "";
                                            string ippTag1 = "", ippTag2 = "";
                                                                                     
                                            DataTable dt10455 = Vit.GetDataRecords(string.Format(@"SELECT * FROM OSI10455 WHERE INVCNMBR = '" + sidNo + "' AND Part_Number = '" + part + "' AND Container_Serial_Num = '" + cntrSerl + "'"));
                                            if (dt10455.Rows.Count > 0)
                                            {
                                                ippCd1  = Vit.GetFieldValue(dt10455.Rows[0], "Ipp_Reason_Cd1");
                                                ippTag1 = Vit.GetFieldValue(dt10455.Rows[0], "Ipp_Tag_No1");
                                                ippCd2  = Vit.GetFieldValue(dt10455.Rows[0], "Ipp_Reason_Cd2");
                                                ippTag2 = Vit.GetFieldValue(dt10455.Rows[0], "Ipp_Tag_No2");

                                            }
                                            //=========================================== End of Ipp Tag mods.


                                            
                                         // Sam ----------------------------------------------------------------------------------------
                                            asnSrc = "S";           // default to 862

                                            dtTime = Vit.GetDataRecords(string.Format(@"SELECT * FROM EDI40055 WHERE Mfg_Plant = '" + shipTo + "' AND Part_Number = '" + part + "' AND Order_No = '" + devNum + "'"));
                                            if (dtTime.Rows.Count > 0)
                                                asnSrc = "S";            // SAM 3/23/2011 ASN data from 862 update Asn_Flag in header table EDI10005
                                            else
                                            {
                                                dtTime = Vit.GetDataRecords(string.Format(@"SELECT * FROM EDI850TM WHERE Mfg_Plant = '" + shipTo + "' AND Part_Number = '" + part + "' AND Po_No = '" + poNumber + "'"));
                                                if (dtTime.Rows.Count > 0)
                                                    asnSrc = "P";           // SAM 3/23/2011 ASN data from 850
                                            }
                                         // Sam ----------------------------------------------------------------------------------------

                                            
                                            line = Vit.GetFieldValue(fromRow, "Line_Num");

                                            occur = occur + 1;       // number of times same part is found

                                            if (exists > 1 && exists > occur)       // only check if part exists
                                            {                                       // more than once
                                                foreach (string ln in lnArray)
                                                {
                                                    if (ln == line)
                                                        skip = "y";
                                                }
                                            }

                                            if (skip == "y")             // if lines in array then skip
                                            {
                                                skip = "";
                                                continue;
                                            }
                                            else
                                            {
                                                skip = "y";

                                                if (totOrdQty >= qtyshp)        // SAM 11/27/2023 NEW - cum up the serial qty's in (OSI20160) and check against Qty Shipped in invoice detail (EDI10010).
                                                {
                                                    totOrdQty = 0;              // once all serial qty is equal to the Qty Shipped then reset back to zero and add
                                                    lnArray.Add(line);          // add the detail line to the array so not to check that line again in the invoice detail.
                                                }

                                                if (uom != null && uom.Length > 3)                           // SAM 10/11/2018
                                                {
                                                    if (uom == "EACH")
                                                        uom = "EA";
                                                }
                                                
                                                string prmCntr = Vit.GetFieldValue(fromRow, "Prim_Container_Code");
                                                string secCntr = Vit.GetFieldValue(fromRow, "Sec_Container_Code").Trim();

                                                // GET ENG CHANGE FROM 862 RELEASE FILE OR 850 RELEASE FILE
                                                string enChng = "";
                                                string ordNum = poNumber;       // sam added 4/8/2011
                                                string partMatch = "N";

                                                if (asnSrc == "S")
                                                {
                                                    DataTable sDtbl = Vit.GetDataRecords("SELECT * FROM EDI40050 WHERE Mfg_Plant = '" + shipTo + "' AND Part_Number = '" + part + "'");
                                                    if (sDtbl.Rows.Count > 0)
                                                    {
                                                        partMatch = "Y";     // if record exists in 40050 then part is valid
                                                        enChng = Vit.GetFieldValue(sDtbl.Rows[0], "Eng_Change");
                                                    }
                                                }
                                                else
                                                {
                                                    DataTable dt850 = Vit.GetDataRecords("SELECT * FROM EDI850DT WHERE Plant_Id = '" + plantId + "' AND Part_Number = '" + part + "' AND Po_No = '" + poNumber + "'");
                                                    if (dt850.Rows.Count > 0)
                                                    {
                                                        partMatch = "Y";    // if record exists then part is valid
                                                        enChng = Vit.GetFieldValue(dt850.Rows[0], "Eng_Change");
                                                    }
                                                }


                                                // READ 862 JIT FILE (EDI40055) AND GET LOT & ORDER NUMBERS
                                                string rlseQty   = "";
                                                string rlseOrdNo = "";
                                                string qtyMatch  = "N";
                                                string pkOrdNo   = "";

                                                // READ PICK ORDER DETAIL FILE
                                                DataTable dtPick = Vit.GetDataRecords("SELECT * FROM OSI20107 WHERE Pick_Order_Number = '" + pickOrdNo + "' AND Seq_Num = '" + seqNum + "'");
                                                if (dtPick.Rows.Count > 0)
                                                {
                                                    DataRow drPk = dtPick.Rows[0];                          // only one row per key
                                                    batchNo = Vit.GetFieldValue(drPk, "Batch_No");
                                                    lotNo   = Vit.GetFieldValue(drPk, "Mfg_Lot_No");
                                                    pkOrdNo = Vit.GetFieldValue(drPk, "Order_No");          // Sam 4/5/2011

                                                    if (pkOrdNo.Trim().Length > 0)                          // Sam
                                                        ordNum = pkOrdNo;                                   // Sam
                                                }


                                                if (asnSrc == "S")
                                                {
                                                 // dtTime = Vit.GetDataRecords(string.Format(@"SELECT * FROM EDI40055 WHERE Mfg_Plant = '" + shipTo + "' AND Part_Number = '" + part + "' AND Ship_Date = CONVERT(DATETIME, \'{0}\', 102) AND TIME1 = CONVERT(DATETIME, \'{1}\', 102)", shipDt.ToString("MM/dd/yyyy"), shipTm.ToString("MM/dd/yyyy HH:mm")));
                                                    dtTime = Vit.GetDataRecords(string.Format(@"SELECT * FROM EDI40055 WHERE Mfg_Plant = '" + shipTo + "' AND Part_Number = '" + part + "' AND Order_No = '" + devNum + "'"));
                                                    if (dtTime.Rows.Count > 0)
                                                    {
                                                        foreach (DataRow drow55 in dtTime.Rows)
                                                        {
                                                            rlseQty   = Vit.GetFieldValue(drow55, "Ship_Quantity");
                                                            rlseOrdNo = Vit.GetFieldValue(drow55, "Order_No");

                                                            if (ordNum == rlseOrdNo)     // check order no if multi records in EDI40055
                                                                if (cntrQty == rlseQty)  // if Scan qty (OSI20160) = rlse qty (EDI40055)
                                                                    qtyMatch = "Y";      // set qty match flag.
                                                        }
                                                    }
                                                }
                                                else
                                                {
                                                 // dtTime = Vit.GetDataRecords(string.Format(@"SELECT * FROM EDI850TM WHERE Mfg_Plant = '" + shipTo + "' AND Part_Number = '" + part + "' AND Ship_Date = CONVERT(DATETIME, \'{0}\', 102) AND TIME1 = CONVERT(DATETIME, \'{1}\', 102)", shipDt.ToString("MM/dd/yyyy"), shipTm.ToString("MM/dd/yyyy HH:mm")));
                                                    dtTime = Vit.GetDataRecords(string.Format(@"SELECT * FROM EDI850TM WHERE Mfg_Plant = '" + shipTo + "' AND Part_Number = '" + part + "' AND Po_No = '" + ordNum + "'")); 
                                                    if (dtTime.Rows.Count > 0)
                                                    {
                                                        foreach (DataRow drow55 in dtTime.Rows)
                                                        {
                                                            rlseQty   = Vit.GetFieldValue(drow55, "Ship_Quantity");
                                                            rlseOrdNo = Vit.GetFieldValue(drow55, "Po_No");

                                                            if (ordNum == rlseOrdNo)     // check order no if multi records in EDI40055
                                                                if (cntrQty == rlseQty)  // if Scan qty (OSI20160) = rlse qty (EDI40055)
                                                                    qtyMatch = "Y";      // set qty match flag.
                                                        }
                                                    }
                                                }



                                                string sql;

                                                // READ CONTAINER FILE AND GET PALLET TYPE
                                                sql = @"SELECT Asn_Cnt_Code FROM OSI00155 WHERE Container_CD = '" + prmCntr + "'";
                                                string pltType = Vit.GetScalar(sql);

                                                // READ CONTAINER FILE AND GET CONTAINER TYPE
                                                sql = @"SELECT Asn_Cnt_Code FROM OSI00155 WHERE Container_CD = '" + secCntr + "'";
                                                string cntType = Vit.GetScalar(sql);

                                                // READ CONTAINER FILE AND GET STANDARD PACK QTY
                                                sql = @"SELECT Standard_Pack_Qty FROM OSI00155 WHERE Container_CD = '" + secCntr + "'";
                                                string stndPack = Vit.GetScalar(sql);
                                                int sPack = 0;
                                                if (stndPack != null && stndPack.Trim().Length > 0)
                                                    sPack = int.Parse(stndPack);


                                                toRow["Shipper_Num"] = Convert.ToInt32(sidNo);
                                                toRow["Line_Num"]    = Convert.ToInt32(lineNo);
                                                toRow["Po_No"]       = ordNum;
                                                toRow["Part_Number"] = part;
                                                toRow["Item_Code"]   = Vit.GetFieldValue(fromRow, "Item_Code");
                                                toRow["Part_Desc"]   = Vit.GetFieldValue(fromRow, "Part_Desc");
                                                toRow["Cum_Shipped"] = Vit.GetFieldValue(fromRow, "Cum_Shipped");
                                                toRow["Qty_Shipped"] = dr["Container_Qty"];
                                                toRow["Uom"]         = uom;
                                                toRow["Num_Prim_Containers"] = 1;
                                                toRow["Num_Sec_Containers"]  = 1;
                                                toRow["Lot_Number"] = lotNo;
                                                toRow["Eng_Change"] = enChng;
                                                toRow["Deviation_Num"] = devNum;        // SAM 11/2/2023 storing "Order_No" from EDI40055. Comes on the XML file from GP in the Manifest_No field. 

                                                numSecCtr += 1;                 // sam 9/25/13 

                                                if (partMatch == "Y")                   // if valid part number then
                                                    toRow["Valid_Part_Number"] = "Y";   // set flag to "Y" for valid
                                                else
                                                    toRow["Valid_Part_Number"] = "N";


                                                if (qtyMatch == "Y")                // ship qty matches whats on order
                                                    toRow["Valid_Qty_Shipped"] = "Y";   // flag for verification
                                                else
                                                    toRow["Valid_Qty_Shipped"] = "N";



                                                if (mastSerl == lstMastSerl)       // same pallet
                                                {
                                                    toRow["Pallet_Serial_No"]    = "";
                                                    toRow["Prim_Container_Code"] = "";

                                                    totalCntQty += cQty;        // cum up the cntr quantities from OSI20160

                                                    if (totalCntQty < sPack)
                                                        numSecCtr -= 1;

                                                    if (cQty < sPack)           // (not full cntr) if cntr label qty is < stnd pack
                                                    {
                                                        if (batchNo == lstBatch)        // same batch
                                                        {
                                                            if (lotNo == lstLotNo)      // same lot
                                                            {
                 // SAM remmed per Mike 2/5/2024                //if (totalCntQty <= sPack)                 // i.e. 3 parts in one container
                 //     ICI ships partial qtys                  //    toRow["Sec_Container_Code"] = "XX";   // one part gets cntnr code
                 //                                             //else                                      // others get "XX"
                                                                //{
                                                                    toRow["Sec_Container_Code"] = cntType;  // if totalCntQty > sPack then
                                                                    totalCntQty = cQty;                     // new cntr is used
                                                                //}
                                                            }
                                                            else            // same batch, diff lot
                                                            {
                 // SAM remmed per Mike 2/5/2024                //if (totalCntQty <= sPack)
                                                                //    toRow["Sec_Container_Code"] = "XX";
                                                                //else
                                                                //{
                                                                    toRow["Sec_Container_Code"] = cntType;
                                                                    totalCntQty = cQty;
                                                                //}
                                                            }
                                                        }
                                                        else
                                                        {
                                                            if (part == lstPart)               // same part, diff batch
                                                            {
                  // SAM remmed per Mike 2/5/2024               //if (totalCntQty <= sPack)
                                                                //    toRow["Sec_Container_Code"] = "XX";
                                                                //else
                                                                //{
                                                                    toRow["Sec_Container_Code"] = cntType;
                                                                    totalCntQty = cQty;
                                                                //}
                                                            }
                                                            else                               // diff part / diff batch
                                                            {
                                                                toRow["Sec_Container_Code"] = cntType;
                                                                totalCntQty = cQty;
                                                            }
                                                        }

                                                    }
                                                    else              // if equal to standard pack (full cntr)
                                                    {
                                                        toRow["Sec_Container_Code"] = cntType;
                                                        totalCntQty = 0;                                // reset 
                                                    }
                                                }
                                                else                 // first time or when master serial # changes
                                                {
                                                    if (cQty < sPack)
                                                        totalCntQty = cQty;        // if less than stnd pack add qty
                                                    else                           // if full container
                                                        totalCntQty = 0;           // else reset

                                                    toRow["Pallet_Serial_No"]    = dr["Master_Serial_Num"];  // row from OSI20160
                                                    toRow["Prim_Container_Code"] = pltType;                  // fromRow["Prim_Container_Code"];
                                                    toRow["Sec_Container_Code"]  = cntType;                  // fromRow["Sec_Container_Code"];

                                                    if (mastSerl == cntrSerl)       // for cntr/trailer is the pallet
                                                        toRow["Sec_Container_Code"] = "XX";
                                                }


                                                toRow["Cntr_Serial_No"] = dr["Container_Serial_Num"];
                                                toRow["Sellers_Lot_No"] = dr["LOTNUMBR"];

                                                //==================== SAM new 02/01/2024 get IPP Codes/Desc from new table OSI10455 =====================

                                                toRow["Ipp_Reason_Cd1"] = ippCd1;
                                                toRow["Ipp_Tag_No1"]    = ippTag1;
                                                toRow["Ipp_Reason_Cd2"] = ippCd2;
                                                toRow["Ipp_Tag_No2"]    = ippTag2;
                                                
                                                //====================================================================================

                                                toTable.Rows.Add(toRow);

                                                lstMastSerl = mastSerl;
                                                lstBatch  = batchNo;
                                                lstLotNo  = lotNo;
                                                lstPart   = part;

                                                lstDevNo  = devNum;
                                                prevRw    = fromRow;
                                            }                           // if statement for skip flag....
                                        }
                                    }
                                }
                            }
                            if (numSecCtr > 0)       // sam new 9/25/2013
                            {
                                string sql = @"UPDATE EDI10005 SET Total_Sec_Containers = '" + numSecCtr.ToString() + "' WHERE Shipper_Num = '" + sidNo + "'";
                                Vit.UpdateDB(sql);
                            }

                        }
                    }
                }

                if (asnSrc.Length > 0)
                {
                    string sql = @"UPDATE EDI10005 SET Asn_Flag = '" + asnSrc + "' WHERE Shipper_Num = '" + sidNo + "'";
                    Vit.UpdateDB(sql);
                }

                UpdateTable(da, toTable);
                UpdateTable(da810, InvTable);           // sam new 10/8/2014 for updating new 810 Inv. tables
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }


        //--------------------------------------- BUILD DATA ADAPTOR -----------------------------------------

        private SqlDataAdapter CreateDataAdapter(string tname, string sn)
        {
            SqlDataAdapter da = new SqlDataAdapter("select * from " + tname + " where Shipper_Num = '" + sn + "'", conn);
            cmdBuilder = new SqlCommandBuilder(da);
            //da.Fill(dt);
            return da;
        }

        //----------------------------------------------------------------------------------------------------


        private void SetValue(DataRow fromRow, DataRow toRow, string name)
        {
            SetValue(fromRow, name, toRow, name);
        }


        private void SetValue(DataRow fromRow, string fname, DataRow toRow, string tname)
        {
            //          if (toRow.Table.Columns.Contains("Plant_Code"))          // sam added new 12/17/2008 for 
            try
            {
                if (toRow.Table.Columns.Contains(tname))
                {
                    Object o = Convert.DBNull;
                    if (fromRow.Table.Columns.Contains(fname))
                    {
                        Type type = toRow.Table.Columns[tname].DataType;
                        string val = Vit.GetFieldValue(fromRow, fname);

                        if (fname == "Term_Code" && val.Length > 2)         // SAM 4/4/2011 truncate if too 
                            val = val.Substring(0, 2);                      // long for field 

                        if (fname == "Source" && val.Length > 12)           // Sam 4/4/2011 truncate if too
                            val = val.Substring(0, 12);                     // long for field.

                        if (fname == "Uom" && val.Length > 3)               // Sam 11/21/2018
                        {
                            if (val == "EACH")
                                val = "EA";
                        }

                        if (type == typeof(string))
                            o = val;
                        if (type == typeof(int) && val != "")
                            o = Convert.ToInt32(val);
                        if (type == typeof(decimal) && val != "")
                            o = Convert.ToDecimal(val);
                        if (type == typeof(DateTime))
                            o = fromRow[fname];
                    }
                    toRow[tname] = o;
                }

                if (toRow.Table.Columns.Contains("Tp_Id"))          // sam new 4/21/2011 to populate new
                    toRow["Tp_Id"] = tpId;                          // Tp_Id field in Inv. Header EDI10005/6
                // to use in views EDI1000V/2000V.

                if (tname == "Plant_Code")
                    toRow["Plant_Code"] = plantId;                       // honda. get plant Id from 862


                if (tname == "Ship_To")                                  // sam added new 02/02/2009 for 
                    toRow["Ship_To"] = shipTo;                           // honda. write asn-dest to ship_to

              
                
                if (tpId == "TOYOTA")           // || tpId == "HONDA")      // SAM NEW 11/2/2023 Added "HONDA" to write "Manifest_No" field from XML file to "Deviation_Num" field
                {                                             //   for HONDA we are storing the Order_No from EDI40055 in the Manifest_No field from GP and using it in the OverlayHONDA.
                    if (tname == "Deviation_Num")
                        toRow["Deviation_Num"] = Vit.GetFieldValue(fromRow, "Manifest_No");
                }

                
                if (tpId == "HYUNDAI")                               // SAM NEW 11/10/2021 to get DCR No. from table OSI20360 and write to field "Deviation_Num" 
                {
                    if (tname == "Deviation_Num")
                    {
                        string dcrnum = "";

                        DataTable dt20360 = Vit.GetDataRecords(string.Format(@"SELECT * FROM OSI20360 WHERE INVCNMBR = '" + sidNo + "' AND Part_Number = '" + prtNum + "'"));
                        if (dt20360 != null && dt20360.Rows.Count > 0)
                            dcrnum = Vit.GetFieldValue(dt20360.Rows[0], "DCR_Number");

                        toRow["Deviation_Num"] = dcrnum;
                    }
                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }


        private void SetValue(string val, DataRow toRow, string tname)
        {
            try
            {
                if (toRow.Table.Columns.Contains(tname))
                {
                    Object o = Convert.DBNull;

                    Type type = toRow.Table.Columns[tname].DataType;       // get column data-type

                    if (type == typeof(string))
                        o = val;
                    if (type == typeof(int) && val != "")
                        o = Convert.ToInt32(val);
                    if (type == typeof(decimal) && val != "")
                        o = Convert.ToDecimal(val);

                    toRow[tname] = o;
                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        private void UpdateTable(SqlDataAdapter da, DataTable dt)
        {

            try
            {
                da.Update(dt);
                dt.AcceptChanges();
            }
            catch (SqlException ex)
            {
                dt.RejectChanges();
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        //-----------------------------------------------------------------------------------------------

        private void UpdateReturnable(DataRow[] hdrRows, DataRow[] dtlRows)
        {
            ArrayList alPlant = new ArrayList();
            ArrayList alPart = new ArrayList();
            ArrayList alRtrn = new ArrayList();
            try
            {
                foreach (DataRow drHdr in hdrRows)
                {
                    string inv   = Vit.GetFieldValue(drHdr, "Shipper_Num");
                    string plant = Vit.GetFieldValue(drHdr, "Ship_To");
                    DataRow[] dtlRowsInv = GetShipperDetail(dtlRows, inv);

                    if (dtlRowsInv != null)
                    {
                        foreach (DataRow drDtl in dtlRowsInv)
                        {
                            string part = Vit.GetFieldValue(drDtl, "Part_Number");
                            string rtrn = Vit.GetFieldValue(drDtl, "Returnable_Ctr_Flg");

                            if (alPlant.Contains(plant) && alPart.Contains(part))
                            {
                                if (rtrn.Length > 0)
                                {
                                    int index = alPlant.IndexOf(plant);
                                    if (alRtrn[index].ToString().Trim().Length == 0)
                                        alRtrn[index] = rtrn;
                                }
                            }
                            else
                            {
                                alPlant.Add(plant);
                                alPart.Add(part);
                                alRtrn.Add(rtrn);
                            }
                        }
                    }
                }
                if (alPlant.Count > 0)
                {
                    for (int i = 0; i < alPlant.Count; i++)
                    {
                        string plant = alPlant[i].ToString().Trim();
                        string part = alPart[i].ToString().Trim();
                        string rtrn = alRtrn[i].ToString().Trim();
                        if (rtrn.Length == 0)
                            rtrn = "N";

                        string sHdr = Vit.GetScalar("SELECT * FROM EDI40040 WHERE Mfg_Plant = '" + plant + "'");
                        if (sHdr == null)
                            Vit.UpdateDB("INSERT INTO EDI40040(Mfg_Plant) VALUES ('" + plant + "')");

                        string sDtl = Vit.GetScalar("SELECT * FROM EDI40050 WHERE Mfg_Plant = '" + plant + "' AND Part_Number = '" + part + "'");
                        if (sDtl == null)
                            Vit.UpdateDB("INSERT INTO EDI40050(Mfg_Plant, Part_Number, Returnable_Cntr) VALUES ('" + plant + "', '" + part + "', '" + rtrn + "')");
                    }
                }
            }
            catch (SqlException ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }


        private DataRow[] GetShipperDetail(DataRow[] rows, string inv)
        {
            if (rows.Length > 0)
            {
                return rows[0].Table.Select("Shipper_Num = '" + inv + "'");
            }
            return null;
        }


        private DataRow[] GetShipperPartDetail(DataRow[] rows, string inv, string part)
        {
            if (rows.Length > 0)
            {
                return rows[0].Table.Select("Invoice_Num = '" + inv + "' AND Part_Number = '" + part + "'");
            }
            return null;
        }

        //----------------------------- new mods included for Integrated flag --------------------------

        private void UpdateSerial(DataRow[] hdrRows, DataRow[] dtlRows)
        {
            try
            {
                DataRow[] serRows = GetXmlRows("Serial.xml", "");
                if (serRows != null && serRows.Length > 0)
                {
                    ArrayList alPair = new ArrayList();
                    foreach (DataRow drHdr in hdrRows)
                    {
                        string inv = Vit.GetFieldValue(drHdr, "Shipper_Num");
                        DataRow[] dtlRowsInv = GetShipperDetail(dtlRows, inv);
                        if (dtlRowsInv != null)
                        {
                            foreach (DataRow drDtl in dtlRowsInv)
                            {
                                string part = Vit.GetFieldValue(drDtl, "Part_Number");
                                if (inv.Length > 0 && part.Length > 0)
                                {
                                    if (!IsPairExist(alPair, inv, part))
                                        alPair.Add(new Pair(inv, part));
                                }
                            }
                        }
                    }
                    if (alPair.Count > 0)
                    {
                        foreach (Pair p in alPair)
                        {
                            string inv = p.First.ToString().Trim();
                            string part = p.Second.ToString().Trim();

                            DataRow[] serPartRows = GetShipperPartDetail(serRows, inv, part);
                            foreach (DataRow dr in serPartRows)
                            {
                                string sn = Vit.GetFieldValue(dr, "Serial_Num");
                                if (sn.Length > 0)
                                {
                                    string qty = Vit.GetFieldValue(dr, "Ship_Quantity");
                                    string where = "";
                                    string s = "";

                                    if (ediIntgr == "Y")
                                    {
                                        inv = "IVC" + inv;

                                        where = @" WHERE INVCNMBR = " + inv + @" AND Part_Number = '" + part + @"' AND Serial_Num = " + sn;

                                        s = Vit.GetScalar("SELECT * FROM OSI20120" + where);
                                        if (s == null)
                                            Vit.UpdateDB(@"INSERT INTO OSI20120(INVCNMBR, Part_Number, Serial_Num, Ship_Quantity) VALUES (" + inv + @", '" + part + @"', " + sn + @", " + qty + @")");
                                        else
                                            Vit.UpdateDB(@"UPDATE OSI20120 SET Ship_Quantity = " + qty + where);
                                    }
                                    else
                                    {
                                        where = @" WHERE Invoice_Num = " + inv + @" AND Part_Number = '" + part + @"' AND Serial_Num = " + sn;

                                        s = Vit.GetScalar("SELECT * FROM EDI20120" + where);
                                        if (s == null)
                                            Vit.UpdateDB(@"INSERT INTO EDI20120(Invoice_Num, Part_Number, Serial_Num, Ship_Quantity) VALUES (" + inv + @", '" + part + @"', " + sn + @", " + qty + @")");
                                        else
                                            Vit.UpdateDB(@"UPDATE EDI20120 SET Ship_Quantity = " + qty + where);
                                    }

                                }
                            }
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        private bool IsPairExist(ArrayList alPair, string x, string y)
        {
            foreach (Pair p in alPair)
            {
                if (p.First.ToString().Trim() == x && p.Second.ToString().Trim() == y)
                    return true;
            }
            return false;
        }
        #endregion

        private void BindDataGrid()
        {
            try
            {
                
                object o = ViewState["grid"];
                if (o != null)
                {
                    DataView dv = new DataView((DataTable)o);

                    if (!SortAscend)
                        dv.Sort = SortColumn;
                    else
                        dv.Sort = SortColumn + " DESC";
                   
                    DataGridWork.DataSource = dv;
                }
                else
                {
                    DataGridWork.DataSource = null;
                    btnTopPrev.Visible = btnTopNext.Visible = btnPrevious.Visible = btnNext.Visible = false;
                }
                DataGridWork.DataBind();
                if (DataGridWork.Items.Count > 0)
                {
                    if (rblSelection.SelectedIndex > -1 && rblTrans.SelectedIndex > -1)
                    {
                        lblMessage.Visible = false;
                        PanelGrid.Visible = true;
                    }
                }
                else
                {
                    if (rblSelection.SelectedIndex > -1 && rblTrans.SelectedIndex > -1)
                    {
                        lblMessage.Visible = true;
                        PanelGrid.Visible = false;
                    }
                }               
                if (DataGridWork.PageCount > 0)
                {
                    int RowsCount = Convert.ToInt32(Session["RowsCnt"] == null ? "0" : Session["RowsCnt"].ToString());

                    lblPageCount.Visible = true;
                    lblPageCount.Text = "Pages " + (DataGridWork.CurrentPageIndex + 1) + " of " + DataGridWork.PageCount;
                    lblTotalRecords.Visible = true;
                    lblTotalRecords.Text = "Total Records : " + RowsCount.ToString();
                }
                else
                {
                    lblPageCount.Visible = false;
                    lblTotalRecords.Visible = false;
                }
                responsiveDatagrid();
            }
            catch (SqlException ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        protected void btnSearch_click(object sender, EventArgs e)
        {
            txtGoTo.Text = string.Empty;

            Session.Remove("PageId");
            Session.Remove("minLimit");
            Session.Remove("maxLimit");
            Session.Remove("PageSearchId");
            Session.Remove("iminLimit");
            Session.Remove("imaxLimit");
            ViewState.Remove("grid");

            dgShipper.CurrentPageIndex = 0;
            dgIA.CurrentPageIndex = 0;
            isSearch = true;
            GetSelection(true);
            responsiveDatagrid();
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "hideloader", "HideLoader();", true);

        }

        protected void btnClearSearch_click(object sender, EventArgs e)
        {
            txtGoTo.Text = string.Empty;

            Session.Remove("PageId");
            Session.Remove("minLimit");
            Session.Remove("maxLimit");
            Session.Remove("PageSearchId");
            Session.Remove("iminLimit");
            Session.Remove("imaxLimit");
            ViewState.Remove("grid");
            ddlSearchField.SelectedValue = "-1";
            txtSearch.Text = string.Empty;
            dgShipper.CurrentPageIndex = 0;
            dgIA.CurrentPageIndex = 0;
            isSearch = false;
            GetSelection(true);
            responsiveDatagrid();
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "hideloader", "HideLoader();", true);
        }

        //************************************* PROCESS BUTTON *******************************************		

        protected void btnProcess_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            if (!IsValid)
                return;

            try
            {
                string prev_bol = "";

                foreach (DataGridItem dgItem in DataGridWork.Items)
                {
                    ListItemType itemType = dgItem.ItemType;
                    if (itemType.Equals(ListItemType.Item) || itemType.Equals(ListItemType.AlternatingItem))
                    {
                        CheckBox cb = (CheckBox)dgItem.Cells[0].FindControl("chbSelect");
                        if (cb.Checked)                          // if row is checked then process
                        {

                            pk1 = 1;            // sam 9/6/12 reset multi packing slip for Chrysler per shipper

                            string sql = null;
                            string key = DataGridItemKey(dgItem);
                            string tp = DataGridItemTpId(dgItem);
                            string hdrName = GetHeaderFileName(key);            // get invoice hdr file EDI10005/6
                            string dtlName = GetDetailFileName(hdrName);        // get invoice dtl file EDI10010/11

                            ClearFileId(hdrName, DataGridItemFileId(dgItem));

                            if (key.Length > 0 && tp.Length > 0)
                            {
                                sql = @"SELECT Intchg_Hdr_Type, Group_Ver_Id FROM EDI00100 WHERE Tp_Id = '" + tp + "'";
                                DataTable dt = Vit.GetDataRecords(sql);

                                string iht = string.Empty;
                                if (dt.Rows.Count > 0)
                                    iht = Vit.GetFieldValue(dt.Rows[0], "Intchg_Hdr_Type");

                                if (iht.Length > 0)
                                {
                                    DataRow hdrRow = GetShipperHeaderRow(hdrName, key);
                                    string ts = GetTransSet(iht, hdrRow);


                                    // Sam 6/22/2020 Code to group consolidated shippers... Consolidated w/AETC Num .............
                                    if (tp == "CHRY" || tp == "CHRYGS" || tp == "CHRYAWT")
                                    {
                                        string blnum = Vit.GetFieldValue(hdrRow, "Bol_Num");
                                        string consol = Vit.GetFieldValue(hdrRow, "Consolidate");
                                        string aetcno = Vit.GetFieldValue(hdrRow, "Aetc_Num");

                                        if (consol != null && consol.Length > 0 && aetcno.Length > 0)
                                        {
                                            if (prev_bol == blnum)
                                                continue;

                                            prev_bol = blnum;

                                            DataTable dtd = new DataTable(dtlName);

                                            DataTable dthdr = Vit.GetDataRecords(@"SELECT * FROM " + hdrName + " WHERE Bol_Num = '" + blnum + "'");
                                            if (dthdr != null && dthdr.Rows.Count > 0)
                                            {
                                                //DataRow[] dtlrows;
                                                //DataTable dttemp = new DataTable();
                                                string shpno = "", shpto = "";

                                                foreach (DataRow hdrow in dthdr.Rows)
                                                {
                                                    shpno = Vit.GetFieldValue(hdrow, "Shipper_Num");
                                                    shpto = Vit.GetFieldValue(hdrow, "Asn_Destination");

                                                    dtd = Vit.GetDataRecords(@"SELECT * FROM " + dtlName + " WHERE Shipper_Num = '" + shpno + "'");

                                                    dtd = AddColumnsToDetail(dtd, shpno, shpto, blnum);

                                                    //dttemp = dtdtl.Clone();
                                                    //foreach (DataRow drw in dtdtl.Rows)
                                                    //    dttemp.ImportRow(drw);
                                                }
                                                //dtlrows = dttemp.Select();
                                                dtd.TableName = dtlName;


                                                if (ts != null)
                                                {
                                                    CreateOverlayAssembly(tp, ts, hdrRow);
                                                    CreateFile(key, tp, ts, hdrName, dtlName);

                                                }
                                            }
                                        }
                                        else
                                        {
                                            if (ts != null)
                                            {
                                                CreateOverlayAssembly(tp, ts, hdrRow);
                                                CreateFile(key, tp, ts, hdrName, dtlName);

                                            }
                                        }
                                    }                       // SAM - End of code....................................................
                                    else
                                    {
                                        if (ts != null)
                                        {
                                            CreateOverlayAssembly(tp, ts, hdrRow);
                                            CreateFile(key, tp, ts, hdrName, dtlName);

                                        }
                                    }
                                }
                            }
                        }
                    }
                }

                ImportExportFiles ieFiles = new ImportExportFiles(Server.MapPath(Request.ApplicationPath) + "\\EdiDocs");
                SetExport(ieFiles);
                GetSelection(false);
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "hideloader", "HideLoader();", true);
            }
            catch (SqlException ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "hideloader", "HideLoader();", true);
            }
        }



        //================Sam new 6/22/2020 Chrysler Consolidated w/AETC Num ========================================

        private DataTable AddColumnsToDetail(DataTable dtdtl, string shpno, string shpto, string blnum)
        {

            DataColumn dc1 = new DataColumn("Sid_Number", typeof(string));
            dc1.MaxLength = 20;
            dtdtl.Columns.Add(dc1);

            DataColumn dc2 = new DataColumn("Plant_Shipto", typeof(string));
            dc2.MaxLength = 20;
            dtdtl.Columns.Add(dc2);

            DataColumn dc3 = new DataColumn("Bill_Lading", typeof(string));
            dc3.MaxLength = 20;
            dtdtl.Columns.Add(dc3);

            for (int i = 0; i < dtdtl.Rows.Count; i++)          // loop thru invoice detail records.
            {
                dtdtl.Rows[i]["Sid_Number"] = shpno;
                dtdtl.Rows[i]["Plant_Shipto"] = shpto;
                dtdtl.Rows[i]["Bill_Lading"] = blnum;
            }

            return dtdtl;

        }


        //***********************************************************************************************

        private string GetTransSet(string hdrType, DataRow hdrRow)//
        {
            string ts = null;
            string tsType = null;
            string val = "";                         // sam 2/22/2013

            if (TransMode == "856")
                tsType = Vit.GetFieldValue(hdrRow, "Create_Trans_Set");
            if (TransMode == "846")
                ts = "846";

            val = "ASN";                                // sam 2/22/2013
            hdrRow["Create_Trans_Set"] = val;           // sam 2/22/2013 update field


            if (hdrType == "ISA")
            {
                //if(tsType == "ASN")
                ts = "856";

                //if(tsType == "MIN" || tsType == "PIN")      // sam was... if(tsType == "INV")
                //	ts = "810";                             // changed 5/12/11 to check for Misc or Prod 
            }                                               // invoices. Changes also in "ReadyToSend.aspx.cs"

            if (hdrType == "UNB")
            {
                //if(tsType == "ASN")
                ts = "DSAD";

                //if(tsType == "MIN" || tsType == "PIN")      // sam 5/12/2011 was -  if(tsType == "INV")
                //	ts = "INVC";                            // added "MIN"/"PIN" to "ReadyToSend" to 
            }                                               // check if Misc/Prod Invoice.

            return ts;
        }


        //----------------------------------------- CREATE OVERLAYS -----------------------------------------

        private void CreateOverlayAssembly(string tp, string ts, DataRow hdrRow)//
        {
            Overlay = null;
            OverlayInfo = null;

            tp = tp.ToUpper();

            try
            {
                if (File.Exists(AppDomain.CurrentDomain.BaseDirectory + "bin/overlay/FrontOffice.Edi.Overlay." + tp + ".dll"))
                {
                    AppDomain.CurrentDomain.AppendPrivatePath("bin\\overlay");

                    // string sPath = AppDomain.CurrentDomain.RelativeSearchPath;
                    Assembly.Load("FrontOffice.Edi.Overlay");
                    Assembly assembly = Assembly.Load("FrontOffice.Edi.Overlay." + tp);
                    AppDomain.CurrentDomain.ClearPrivatePath();

                    //txtfile = AppDomain.CurrentDomain.BaseDirectory + "oPath.txt";        // sam for testing ...writes to text file 
                    //FileStream fs = null;
                    //if (!File.Exists(txtfile))                // if file doesn't exist
                    //    using (fs = File.Create(txtfile)) ;
                    //System.IO.File.AppendAllText(txtfile, sPath + "\r\n");

                    //   FrontOffice.Edi.Overlay.BENTAWT.OverlayBENTAWT bentAWT = new FrontOffice.Edi.Overlay.BENTAWT.OverlayBENTAWT(hdrRow, ts);


                    Type type = assembly.GetType("FrontOffice.Edi.Overlay." + tp + ".Overlay" + tp);
                    Object[] args = new object[] { hdrRow, ts };

                    Overlay = Activator.CreateInstance(type, args);
                    OverlayInfo = type.GetMethod("ProcessSegment");

                    //-----------------------------------------------------------------------------------
                }
            }
            catch (SqlException ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        //------------------------------------------------------------------------------------------------

        private DataRow GetShipperHeaderRow(string hdrName, string key) //
        {
            string filter = GetFilter(key);

            if (hdrName.Length > 0 && filter.Length > 0)
            {
                string Sql = @"SELECT * FROM " + hdrName + " WHERE (" + filter + @")";
                DataTable dt = Vit.GetDataRecords(Sql);

                if (dt != null && dt.Rows.Count > 0)
                    return dt.Rows[0];
                else
                    return null;
            }
            return null;
        }

        private string GetHeaderFileName(string key) //
        {
            if (TransMode == "856")
            {
                string sql = @"SELECT Shipper_Num FROM EDI10005 WHERE Shipper_Num = " + key;
                string sn = Vit.GetScalar(sql);
                return (sn != null) ? "EDI10005" : "EDI10006";
            }
            if (TransMode == "846")
            {
                return (rblSelection.SelectedValue == "New") ? "EDI60100" : string.Empty;
            }
            return string.Empty;
        }

        private string GetDetailFileName(string hdrName) //
        {
            switch (hdrName)
            {
                case "EDI10005":
                    return "EDI10010";
                case "EDI10006":
                    return "EDI10011";
                case "EDI60100":
                    return "EDI60105";
            }
            return string.Empty;
        }
        //--------------------------------------------------------------------------------------

        private void ClearFileId(string hdrName, string fileId) // 
        {
            try
            {
                if (hdrName.Length > 0 && fileId.Length > 0)
                {
                    SqlCommand command = new SqlCommand();
                    command.CommandText = "UPDATE " + hdrName + " SET File_Id=@File_Id WHERE File_Id = " + fileId;
                    command.CommandType = CommandType.Text;
                    command.CommandTimeout = 30;
                    command.Parameters.Add("@File_Id", SqlDbType.Int, 4, "File_Id");
                    command.Parameters["@File_Id"].Value = Convert.DBNull;
                    Vit.UpdateDB(command);

                    Vit.UpdateDB("DELETE FROM EDI20000 WHERE File_Id = " + fileId);
                }
            }
            catch (SqlException ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }


        protected void dgShipper_PageIndexChanged(object source, System.Web.UI.WebControls.DataGridPageChangedEventArgs e)
        {
            dgShipper.CurrentPageIndex = e.NewPageIndex;
            BindDataGrid();

            SidSrch = "";      // sam reset SID search flag 5/14/2015 
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "hideloader", "HideLoader();", true);
        }

        protected void dgIA_PageIndexChanged(object source, System.Web.UI.WebControls.DataGridPageChangedEventArgs e)
        {
            dgIA.CurrentPageIndex = e.NewPageIndex;
            BindDataGrid();
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "hideloader", "HideLoader();", true);
        }

        //====================================== Call Ready To Send ===============================================

        private void dgShipper_ItemDataBound(object sender, System.Web.UI.WebControls.DataGridItemEventArgs e)
        {
            try
            {
                DataGridItem dgi = (DataGridItem)e.Item;

                if (dgi.ItemType == ListItemType.Header)
                {
                    System.Web.UI.WebControls.Image icon = new System.Web.UI.WebControls.Image();
                    icon.ImageUrl = (SortAscend) ? "~/images/sort-asc.png" : "~/images/sort-desc.png";
                    icon.ToolTip = (SortAscend) ? "sorted by ascending order" : "sorted by descending order";

                    for (int i = 0; i < e.Item.Cells.Count; i++)
                    {
                        TableCell theCell = e.Item.Cells[i];
                        if (theCell.HasControls())
                        {
                            LinkButton lb = (LinkButton)theCell.Controls[0];

                            if (SortColumn == "Shipper_Num")
                                theCell = dgi.Cells[GetKeyIndex()];
                            else if (SortColumn == "Ship_Date")
                                theCell = dgi.Cells[GetShipDateIndex()];
                            else if (SortColumn == "Ship_To")
                                theCell = dgi.Cells[GetShipToIndex()];
                            else if (SortColumn == "Tp_Id")
                                theCell = dgi.Cells[GetTpIdIndex()];

                            if (SortColumn == lb.CommandArgument)
                            {
                                theCell.Controls.Add(new LiteralControl("&nbsp;"));
                                theCell.Controls.Add(icon);
                            }
                        }
                    }
                }
                else if (dgi.ItemType == ListItemType.Item || dgi.ItemType == ListItemType.AlternatingItem)
                {
                    LinkButton r = (LinkButton)dgi.Cells[1].FindControl("ReadyToSend");
                    if (!string.IsNullOrEmpty(r.CommandArgument))
                    {

                        r.Attributes.Add("onclick", "return ReadyToSendClick(" + r.CommandArgument + ")");
                        r.Command += new System.Web.UI.WebControls.CommandEventHandler(ReadyToSend_Click);

                        if (r.Text.Trim() == "Yes")
                            r.ForeColor = Color.Green;
                        else
                            r.ForeColor = Color.Red;
                    }
                }
            }
            catch (SqlException ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        private void dgIA_ItemDataBound(object sender, System.Web.UI.WebControls.DataGridItemEventArgs e)
        {
            try
            {
                DataGridItem dgi = (DataGridItem)e.Item;

                if (dgi.ItemType == ListItemType.Header)
                {
                    System.Web.UI.WebControls.Image icon = new System.Web.UI.WebControls.Image();
                    icon.ImageUrl = (SortAscend) ? "~/images/sort-asc.png" : "~/images/sort-desc.png";
                    icon.ToolTip = (SortAscend) ? "sorted by ascending order" : "sorted by descending order";

                    for (int i = 0; i < e.Item.Cells.Count; i++)
                    {
                        TableCell theCell = e.Item.Cells[i];
                        if (theCell.HasControls())
                        {
                            LinkButton lb = (LinkButton)theCell.Controls[0];

                            if (SortColumn == "Inv_Advice_No")
                                theCell = dgi.Cells[GetKeyIndex()];
                            else if (SortColumn == "Tp_Id")
                                theCell = dgi.Cells[GetTpIdIndex()];

                            if (SortColumn == lb.CommandArgument)
                            {
                                theCell.Controls.Add(new LiteralControl("&nbsp;"));
                                theCell.Controls.Add(icon);
                            }
                        }
                    }
                }
                else if (dgi.ItemType == ListItemType.Item || dgi.ItemType == ListItemType.AlternatingItem)
                {
                    LinkButton r = (LinkButton)dgi.Cells[1].FindControl("ReadyToSend");
                    if (!string.IsNullOrEmpty(r.CommandArgument))
                    {

                        r.Attributes.Add("onclick", "return ReadyToSendClick(" + r.CommandArgument + ")");
                        r.Command += new System.Web.UI.WebControls.CommandEventHandler(ReadyToSend_Click);

                        if (r.Text.Trim() == "Yes")
                            r.ForeColor = Color.Green;
                        else
                            r.ForeColor = Color.Red;
                    }
                }
            }
            catch (SqlException ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        private void ReadyToSend_Click(object sender, System.Web.UI.WebControls.CommandEventArgs e)
        {
            GetSelection(false);

            SidSrch = "";      // sam 5/14/2015 reset flag
        }

        protected void btnClear_Click(object sender, System.EventArgs e)
        {
            rblTrans.ClearSelection();
            rblSelection.ClearSelection();
            GetSelection(true);
        }

        // Password to delete entries:
        //private string deletePassword = "4321";

        protected void btnDelete_Click(object sender, System.EventArgs e)
        {
            string ProcessOutBoundPwd = ObjSetpasswords.GetSetPasswordValue(SetParamName());
            ViewState["ProcessOutBoundPwd"] = ProcessOutBoundPwd;

            if (!string.IsNullOrEmpty(ProcessOutBoundPwd) && ProcessOutBoundPwd != "")
            {
                //Display popup for entering password only if password respective column id available in the table EDI41000
                txtPassword.Focus();
                hdfIsDelete.Value = "1";
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "popupDisplay", "DisplayPopup(1);", true);
            }
            else
                deleteProcedure(); // If respective column id password not available in table EDI41000 then delete
        }

        // 'Ok' button for entering in password     (NEW mp 9/29/14)
        protected void btnPassword_Click(object sender, EventArgs e)
        {
            string ProcessOutBoundPwd = string.Empty;

            try
            {
                if (ViewState["ProcessOutBoundPwd"] != null)
                    ProcessOutBoundPwd = ViewState["ProcessOutBoundPwd"].ToString();

                if (txtPassword.Text.Trim().Equals(ProcessOutBoundPwd))
                {
                    if (hdfIsDelete.Value == "1")
                    {
                        deleteProcedure();
                        hdfIsDelete.Value = "0";
                    }
                    else
                        pnltblBtn.Visible = true;
                }
                else
                {
                    txtPassword.Focus();
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "popupDisplay", "DisplayPopup(2);", true);
                }
            }
            catch (SqlException ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        // Procedure for deleting selected records
        private void deleteProcedure()
        {
            try
            {
                foreach (DataGridItem dgItem in DataGridWork.Items)
                {
                    ListItemType itemType = dgItem.ItemType;
                    if (itemType.Equals(ListItemType.Item) || itemType.Equals(ListItemType.AlternatingItem))
                    {
                        CheckBox cb = (CheckBox)dgItem.Cells[0].FindControl("chbSelect");
                        if (cb.Checked)
                        {

                            string key = DataGridItemKey(dgItem);
                            string hdrName = GetHeaderFileName(key);
                            string dtlName = GetDetailFileName(hdrName);

                            string sql = "DELETE FROM " + dtlName + " WHERE " + GetFilter(key);
                            Vit.UpdateDB(sql);

                            sql = "SELECT File_Id FROM " + hdrName + " WHERE (File_Id = (SELECT File_Id " +
                                "FROM " + hdrName + " WHERE " + GetFilter(key) + "))";
                            DataTable dt = Vit.GetDataRecords(sql);

                            sql = "DELETE FROM " + hdrName + " WHERE " + GetFilter(key);
                            Vit.UpdateDB(sql);

                            if (dt.Rows.Count == 1)
                            {
                                string fileId = Vit.GetFieldValue(dt.Rows[0], "File_Id");
                                if (fileId != "")
                                {
                                    sql = "DELETE FROM EDI20000 WHERE File_Id = " + Vit.GetFieldValue(dt.Rows[0], "File_Id");
                                    Vit.UpdateDB(sql);
                                }
                            }
                        }
                    }
                }

                dgShipper.CurrentPageIndex = 0;
                ImportExportFiles ieFiles = new ImportExportFiles(Server.MapPath(Request.ApplicationPath) + "\\EdiDocs");
                SetExport(ieFiles);
                GetSelection(true);
            }
            catch (SqlException ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        private void dgShipper_SortCommand(object source, System.Web.UI.WebControls.DataGridSortCommandEventArgs e)
        {
            SortDataGrid(e.SortExpression);
        }

        private void dgIA_SortCommand(object source, System.Web.UI.WebControls.DataGridSortCommandEventArgs e)
        {
            SortDataGrid(e.SortExpression);
        }

        private void SortDataGrid(string sort)
        {
            string currentSortColumn = SortColumn;
            SortColumn = sort;
            if (currentSortColumn == SortColumn)
                SortAscend = !SortAscend;
            else
                SortAscend = true;
            BindDataGrid();
           
        }

      

        //*************************************** CREATE ASN FILE *****************************************

        private void CreateFile(string sn, string tp, string ts, string hdrName, string dtlName)//
        {
            OutboundMapProcess MapProcess = new OutboundMapProcess();
            MapProcess.ShipperNum = sn;
            MapProcess.TpId = tp;
            MapProcess.TransSetId = ts;

            bool status = SetMapProcessFromTpFile(MapProcess);
            if (!status)
                return;

            string path = Server.MapPath(Request.ApplicationPath) + "\\Temp\\" + MapProcess.OutboundFileName;

            HLcount = 0;
            prevHLcount = 0;    // sam new 12/16/2014          

            HLcountT = 0;
            HLcountS = 0;      // SAM ADDED 4/21/2008 
            HLcountI = 0;
            HLcountO = 0;
            HLcountP = 0;      // sam 11/10/2014 new for Modine 856
            prev_HL = "";     // sam 7/24/2012 reset previous HL level

            CPScount = 0;
            Linecount = 0;

            Stream outputStream = null;
            try
            {
                outputStream = File.Open(path, FileMode.Create, FileAccess.Write, FileShare.ReadWrite);
                MapProcess.RowCreated += new OutboundMapRowEventHandler(this.MapProcess_RowCreated);
                MapProcess.HdrName = hdrName;
                MapProcess.DtlName = dtlName;
                MapProcess.KeyFilter = GetFilter(sn);
                MapProcess.BuildMap();  			//PrintMapPair(outputStream, MapProcess.Map); 

                ArrayList al = MapProcess.BindMap();     // al = includes all segments from BSN to CTT  
                MapProcess.NumOfSeg = al.Count + 2;  // ST + SE // UNH + UNT

                if (MapProcess.IntchgHdrType == "UNB")
                {
                    AddSegment("UNH", MapProcess, al);

                    AddSegment("UNB", MapProcess, al);

                    if (tp == "HBPO")                           // SAM - added 8/15/20808 for HBPO
                        AddSegment("UNA", MapProcess, al);

                    // pos end
                    AddSegment("UNT", MapProcess, al);
                    AddSegment("UNZ", MapProcess, al);
                }
                else
                {
                    AddSegment("ST", MapProcess, al);
                    AddSegment("GS", MapProcess, al);
                    AddSegment("ISA", MapProcess, al);
                    // pos end
                    AddSegment("SE", MapProcess, al);
                    AddSegment("GE", MapProcess, al);
                    AddSegment("IEA", MapProcess, al);
                }

                foreach (string s in al)
                {
                    char[] charArray = s.ToCharArray();
                    foreach (char c in charArray)
                        outputStream.WriteByte(Convert.ToByte(c));

                    if (s.Length >= 3 && s.Substring(0, 3) == "ISA")
                    {
                        outputStream.WriteByte(Convert.ToByte(MapProcess.Separator.ToCharArray()[0]));
                        outputStream.WriteByte(Convert.ToByte(MapProcess.SubElemSep.ToCharArray()[0]));
                    }
                    if (s.Substring(0, 3) == "UNB")
                    {
                        if (tpId != "HBPO" && tpId != "DELPHIABB" && tpId != "NEXTEER" && tpId != "NEXTEERJY" && tpId != "THK" && tpId != "FAURECIA")    // SAM - 8/18/2008 add "HBPO", 7/2/2015 added "NEXTEER"
                        {                                             // SAM 3/28/2014 Added "DELPHIABB" to skip
                            for (int j = 0; j < 4; j++)               //     last 4 elements in UNB "++++"
                                outputStream.WriteByte(Convert.ToByte(MapProcess.Separator.ToCharArray()[0]));
                        }

                        //      if (tpId == "NEXTEER")
                        //          outputStream.WriteByte(Convert.ToByte(49));         // sam new 6/29/2015 add "1" to end of UNB Segment for test.
                    }
                    outputStream.WriteByte(Convert.ToByte(MapProcess.SegTerm.ToCharArray()[0]));
                }

            }
            catch (SqlException ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
            finally
            {
                outputStream.Close();
            }

            DataUpdate(path, sn);
            CtlNoUpdate(MapProcess);

            UpdateHonda856(MapProcess);                 // UPDATE HONDA MPL FILES.......
            UpdateHmmaDcrFiles(MapProcess);             // SAM NEW 1/17/2020 TO UPDATE NEW TABLES EDI60120/125 FOR HYUNDAI DELIVERY CONFIRMATION REPORT HmmaDCR.
        }



        private void DataUpdate(string path, string sn)//
        {
            FileStream fs = null;
            try
            {
                fs = File.Open(path, FileMode.Open);
                int fileSize = (int)fs.Length;
                if (fileSize != 0)
                {
                    byte[] fileData = new byte[fileSize];

                    fs.Read(fileData, 0, fileSize);
                    SqlCommand command = new SqlCommand();
                    command.CommandText = "INSERT INTO EDI20000 (File_Name, File_Size, File_Data) VALUES (@File_Name, @File_Size, @File_Data) SELECT @@IDENTITY AS [@@IDENTITY]";
                    command.CommandType = CommandType.Text;
                    command.CommandTimeout = 30;
                    command.Parameters.Add("@File_Name", SqlDbType.NChar, 255, "File_Id");
                    command.Parameters.Add("@File_Data", SqlDbType.Image, 2147483647, "Log_Data");
                    command.Parameters.Add("@File_Size", SqlDbType.Real, 4, "Log_Size");

                    string[] pathArray = path.Split(new char[] { '\\' });
                    string fileName = pathArray[pathArray.Length - 1];

                    DateTime fileDate = new DateTime(DateTime.Now.Ticks);
                    command.Parameters["@File_Name"].Value = fileName;
                    command.Parameters["@File_Data"].Value = fileData;
                    command.Parameters["@File_Size"].Value = fileSize;


                    string fileId = Vit.GetScalar(command);
                    if (fileId != null)
                    {
                        string sql = "UPDATE " + GetHeaderFileName(sn) + " SET File_Id = " + fileId + " WHERE " + GetFilter(sn);
                        Vit.UpdateDB(sql);
                    }
                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
            finally
            {
                fs.Close();
                if (File.Exists(path))
                    File.Delete(path);
            }
        }

        private void CtlNoUpdate(OutboundMapProcess mp)
        {
            string sql = "UPDATE EDI00100 SET Tset_Ctl_No = " + mp.TsetCtlNo + ", Intchg_Ctl_No = " + long.Parse(mp.IntchgCtlNo) + ", Func_Grp_Ctl_No = " + mp.FuncGrpCtlNo + " WHERE Tp_Id = '" + mp.TpId + "'";
            Vit.UpdateDB(sql);
        }


        //======================================== UPDATE HONDA MPL FILES =====================================


        private void UpdateHonda856(OutboundMapProcess mp)
        {
            if ((mp.TpId != "HONDA" && mp.TpId != "HONDATV") || mp.TransSetId != "856")
                return;

            try
            {
                ClearHonda856(mp.ShipperNum);

                HondaMPL.HondaMPL dsMpl = new HondaMPL.HondaMPL();

                SqlDataAdapter da1 = new SqlDataAdapter("select * from EDI60050", conn);
                SqlDataAdapter da2 = new SqlDataAdapter("select * from EDI60055", conn);
                SqlDataAdapter da3 = new SqlDataAdapter("select * from EDI60060", conn);
                SqlDataAdapter da4 = new SqlDataAdapter("select * from EDI60065", conn);
                SqlCommandBuilder cb1 = new SqlCommandBuilder(da1);
                SqlCommandBuilder cb2 = new SqlCommandBuilder(da2);
                SqlCommandBuilder cb3 = new SqlCommandBuilder(da3);
                SqlCommandBuilder cb4 = new SqlCommandBuilder(da4);

                da1.Fill(dsMpl.EDI60050);
                da2.Fill(dsMpl.EDI60055);
                da3.Fill(dsMpl.EDI60060);
                da4.Fill(dsMpl.EDI60065);

                DataTable dt50 = UpdateHonda856Hdr(mp, dsMpl);
                DataTable dt = UpdateHonda856Dtl(mp, dsMpl, dt50);

                // UpdateHonda856Lot(mp, dsMpl, dt50);               // get lot numbers from EDI40050 or EDI850DT

                UpdateHonda856Lot(mp, dsMpl, dt);          // get lot numbers from EDI10010 (Inv. Dtl)
                UpdateHonda856Cntr(mp, dsMpl, dt);

                da1.Update(dsMpl.EDI60050);
                da2.Update(dsMpl.EDI60055);
                da3.Update(dsMpl.EDI60060);
                da4.Update(dsMpl.EDI60065);
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        private void ClearHonda856(string sn)
        {
            //Vit.UpdateDB("DELETE FROM EDI60055 WHERE Shipper_Num = " + sn);
            //Vit.UpdateDB("DELETE FROM EDI60050 WHERE Shipper_Num = " + sn);
            //Vit.UpdateDB("DELETE FROM EDI60060 WHERE Shipper_Num = " + sn);
            //Vit.UpdateDB("DELETE FROM EDI60065 WHERE Shipper_Num = " + sn);
            try
            {
                Vit.UpdateDB("DELETE FROM EDI60055");
                Vit.UpdateDB("DELETE FROM EDI60050");
                Vit.UpdateDB("DELETE FROM EDI60060");
                Vit.UpdateDB("DELETE FROM EDI60065");
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }


        //------UPDATE HEADER FILE EDI60050

        private DataTable UpdateHonda856Hdr(OutboundMapProcess mp, HondaMPL.HondaMPL dsMpl)
        {

            DataTable dt50 = new DataTable();
            try
            {                           // mp.HdrName = "EDI10005
                DataTable dt = Vit.GetDataRecords("SELECT * FROM " + mp.HdrName + " WHERE Shipper_Num = " + mp.ShipperNum);

                foreach (DataRow dr in dt.Rows)
                {
                    string st = Vit.GetFieldValue(dr, "Asn_Destination");      // used for 862 files
                    // string mfs  = Vit.GetFieldValue(dr, "Mfg_Source");         // used for reading 850 Files

                    string pId = Vit.GetFieldValue(dr, "Plant_Code");    // Sam 3/24/11 plant code for 850
                    string aFlg = Vit.GetFieldValue(dr, "Asn_Flag");      // Sam 3/24/11 check if 862 or 850

                    DataTable dt40;
                    DataRow dr40;

                    if (aFlg == "S")                    // if Ship Schedule 862
                    {
                        dt40 = Vit.GetDataRecords("SELECT * FROM EDI40040 WHERE Mfg_Plant = '" + st + "'");
                        if (dt40.Rows.Count > 0)
                        {
                            SsPo = "SS";                // set flag to ship schedule 862
                            dr40 = dt40.Rows[0];
                            dt50 = Vit.GetDataRecords("SELECT * FROM EDI40050 WHERE Mfg_Plant = '" + st + "'");
                        }
                    }
                    else
                    {
                        dt40 = Vit.GetDataRecords("SELECT * FROM EDI850HD WHERE Plant_Id = '" + pId + "'");
                        if (dt40.Rows.Count > 0)
                        {
                            SsPo = "PO";                // set flag to PO 850s.
                            dr40 = dt40.Rows[0];
                            dt50 = Vit.GetDataRecords("SELECT * FROM EDI850DT WHERE Plant_Id = '" + pId + "'");
                        }
                    }


                    if (dt40.Rows.Count > 0 && dt50.Rows.Count > 0)
                    {
                        dr40 = dt40.Rows[0];

                        HondaMPL.HondaMPL.EDI60050Row drHdr = dsMpl.EDI60050.NewEDI60050Row();

                        drHdr.Shipper_Num = decimal.Parse(mp.ShipperNum);

                        Honda856SetValue(dr, "Ship_Date", drHdr, "Ship_Date");
                        Honda856SetValue(dr, "Bol_Num", drHdr, "Bol_Num");

                        drHdr.Ship_To = st;

                        if (SsPo == "SS")
                        {
                            drHdr.Ship_To_Name = Vit.GetFieldValue(dr40, "Ship_To_Name");
                            drHdr.Ship_To_Addr = Vit.GetFieldValue(dr40, "Ship_To_Addr1");
                        }
                        // else
                        // if from PO then get ship-to name & address when updating the detail below.


                        drHdr.Plant_Id = Vit.GetFieldValue(dr40, "Plant_Id");
                        drHdr.Supl_Id = Vit.GetFieldValue(dr40, "Supplier_Code");
                        drHdr.Supl_Name = Vit.GetFieldValue(dr40, "Supplier_Name");
                        drHdr.Scac_Code = Vit.GetFieldValue(dr, "Asn_Pickup");
                        drHdr.Trailer_No = Vit.GetFieldValue(dr, "Trailer_Num");

                        dsMpl.EDI60050.Rows.Add(drHdr);
                    }
                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
            return dt50;
        }


        //------UPDATE DETAIL FILE EDI60055

        private DataTable UpdateHonda856Dtl(OutboundMapProcess mp, HondaMPL.HondaMPL dsMpl, DataTable dt50)
        {
            DataTable dt = new DataTable();
            try
            {
                if (dt50.Rows.Count > 0)
                {
                    HondaMPL.HondaMPL.EDI60050Row drHdr = (HondaMPL.HondaMPL.EDI60050Row)dsMpl.EDI60050.Rows[dsMpl.EDI60050.Rows.Count - 1];       // = dsMpl.EDI60050.NewEDI60050Row();


                    //...SELECT SHIPPERS FROM INVOICE DETAIL FILE EDI10010
                    dt = Vit.GetDataRecords("SELECT * FROM " + mp.DtlName + " WHERE Shipper_Num = " + mp.ShipperNum);

                    foreach (DataRow dr in dt.Rows)         // FOR EACH ROW IN INV DTL EDI10010
                    {
                        string part  = Vit.GetFieldValue(dr, "Part_Number");
                        string pono  = Vit.GetFieldValue(dr, "Po_No");           // sam added for 850
                        string devno = Vit.GetFieldValue(dr, "Deviation_Num");    // SAM 11/03/2023 new to read EDI40055

                        string authNum = "";                // sam - new 8/14/2008
                        if (SsPo == "SS")                   // sam
                            authNum = "S-" + devno;         // SAM 11/28/2023 changed to devno.... was pono;
                        else
                            authNum = "P-" + pono;          // sam

                        DataRow[] rows50;

                        if (SsPo == "SS")
                            rows50 = dt50.Select("Part_Number = '" + part + "'");   // for reading EDI40050
                        else
                            rows50 = dt50.Select("Part_Number = '" + part + "' AND Po_No = '" + pono + "'");   // for EDI850DT


                        DataRow dr50 = null;
                        if (rows50.Length > 0)
                            dr50 = rows50[0];

                        HondaMPL.HondaMPL.EDI60055Row drDtl = dsMpl.EDI60055.NewEDI60055Row();

                        string dtQlf = "";
                        if (SsPo == "SS")                                           // IF FROM 862
                            dtQlf = Vit.GetFieldValue(dr50, "Ship_Delv_Dt_Qlf");
                        else
                        {                                                           // IF FROM 850
                            dtQlf = Vit.GetFieldValue(dr50, "Ship_Delv_Qlf");

                            drHdr.Ship_To_Name = Vit.GetFieldValue(dr50, "Ship_To_Name");
                            drHdr.Ship_To_Addr = Vit.GetFieldValue(dr50, "Ship_To_Addr1");
                        }


                        if (dtQlf == "010")         // ship date/time
                        {
                            drHdr.Plan_Ship_Date = drHdr.Ship_Date.Date;
                            drHdr.Plan_Ship_Time = drHdr.Ship_Date.ToString("HH:mm");
                        }
                        if (dtQlf == "002")         // delv date/time
                        {
                            drHdr.Plan_Delv_Date = drHdr.Ship_Date.Date;
                            drHdr.Plan_Delv_Time = drHdr.Ship_Date.ToString("HH:mm");
                        }



                        if (SsPo == "SS")                       // if from 862
                        {
                            DataTable dtTime;
                            string shpTo = drHdr.Ship_To;
                            DateTime shpDt = drHdr.Ship_Date.Date;
                            DateTime shpTm = drHdr.Ship_Date;              // .ToString("HH:mm");
                            shpTm = new DateTime(1900, 1, 1, shpTm.Hour, shpTm.Minute, shpTm.Second);

                   //       dtTime = Vit.GetDataRecords(string.Format(@"SELECT * FROM EDI40055 WHERE Mfg_Plant = '" + shpTo + "' AND Part_Number = '" + part + "' AND Ship_Date = CONVERT(DATETIME, \'{0}\', 102) AND TIME1 = CONVERT(DATETIME, \'{1}\', 102)", shpDt.ToString("MM/dd/yyyy"), shpTm.ToString("MM/dd/yyyy HH:mm")));
                            dtTime = Vit.GetDataRecords(string.Format(@"SELECT * FROM EDI40055 WHERE Mfg_Plant = '" + shpTo + "' AND Part_Number = '" + part + "' AND Order_No = '" + devno + "'"));
                            if (dtTime.Rows.Count > 0)
                            {
                                DateTime delvDt = DateTime.Parse(Vit.GetFieldValue(dtTime.Rows[0], "Delivery_Date"));
                                DateTime delvTm = DateTime.Parse(Vit.GetFieldValue(dtTime.Rows[0], "Delivery_Time"));

                                drHdr.Plan_Ship_Date = shpDt;
                                drHdr.Plan_Ship_Time = shpTm.ToString("HH:mm");

                                drHdr.Plan_Delv_Date = delvDt.Date;
                                drHdr.Plan_Delv_Time = delvTm.ToString("HH:mm");
                            }
                        }
                        else                                    // if from 850 
                        {
                            if (dtQlf == "010")      // ship date/time
                            {
                                drHdr.Plan_Ship_Date = drHdr.Ship_Date.Date;
                                drHdr.Plan_Ship_Time = drHdr.Ship_Date.ToString("HH:mm");
                            }
                            if (dtQlf == "002")      // delv date/time
                            {
                                drHdr.Plan_Delv_Date = drHdr.Ship_Date.Date;
                                drHdr.Plan_Delv_Time = drHdr.Ship_Date.ToString("HH:mm");
                            }
                        }


                        string pltId = Vit.GetFieldValue(drHdr, "Plant_Id");
                        string color = "";
                        string part1 = part.Substring(0, 2);

                        // if (theirAppId != "008860389")        // don't format AHM division

                        if (pltId != null && pltId != "AHM")    // skip "AHM" division...don't format part
                        {
                            if (Vit.IsNumber(part1) && int.Parse(part1) < 92)
                            {
                                if (part.Length >= 19)
                                {
                                    color = part.Substring(18);              // get color
                                    part = part.Substring(0, 17);
                                }

                                part = part.Trim();                     // remove all spaces at end.

                                if (part.Length >= 16)
                                {
                                    part = part.Insert(5, "-");
                                    part = part.Insert(10, "-");
                                    part = part.Insert(15, "-");
                                    part = part.Insert(18, "-");
                                }
                                else
                                {
                                    if (part.Length >= 14)
                                    {
                                        part = part.Insert(5, "-");
                                        part = part.Insert(10, "-");
                                        part = part.Insert(15, "-");
                                    }
                                    else
                                    {
                                        if (part.Length >= 12)
                                        {
                                            part = part.Insert(5, "-");
                                            part = part.Insert(10, "-");
                                        }
                                    }
                                }
                            }
                            else
                            {
                                part = part.Insert(5, "-");
                                part = part.Insert(11, "-");
                            }
                        }

                        string engCh = "";
                        string ec = Vit.GetFieldValue(dr, "Eng_Change");
                        if (ec != null && ec.Length > 0)
                        {
                            if (ec.Length > 5)
                                engCh = ec.Substring(0, 2) + "-" + ec.Substring(2, 2) + "-" + ec.Substring(4, 2);
                            else
                            {
                                if (ec.Length > 2)
                                    engCh = ec.Substring(0, 2) + "-" + ec.Substring(2);
                                else
                                    engCh = ec;
                            }

                        }


                        //...sam 10/9/2013 new to update Quantities for same part numbers. Don't show dup parts on MPL

                        if (SsPo == "SS")           // Only do if shipping off of 862...skip if from 850
                        {
                            string skip = "";
                            if (dsMpl.EDI60055.Rows.Count > 0)     // if same part found in MPL Detail EDI60055 then
                            {
                                foreach (DataRow drmpl in dsMpl.EDI60055.Rows)
                                {
                                    string mplPart   = Vit.GetFieldValue(drmpl, "Part_Number");
                                    string mplColor  = Vit.GetFieldValue(drmpl, "Color");

                                    string mplEchng  = Vit.GetFieldValue(drmpl, "Eng_Change");       // SAM NEW 12/06/2023 to check if all 4 fields are dups then cum qty to one line only
                                    string mplAuthNo = Vit.GetFieldValue(drmpl, "Ship_Auth_No");     // SAM ""

                                    if (mplPart == part && mplColor == color && mplAuthNo == authNum && mplEchng == engCh)
                                    {
                                        int ln = int.Parse(Vit.GetFieldValue(drmpl, "Line_No"));
                                        decimal sn = decimal.Parse(mp.ShipperNum);

                                        HondaMPL.HondaMPL.EDI60055Row drDtl55 = dsMpl.EDI60055.FindByShipper_NumLine_NoPart_Number(sn, ln, part);
                                        Honda856AddValue(dr, "Qty_Shipped", drDtl55, "Delv_Qty");       // cum qty
                                        skip = "Y";
                                    }
                                }
                                if (skip == "Y")
                                    continue;

                            }
                        }
                        //...sam end of mod.


                        if (pltId.Length > 0 && pltId.Trim() == "AHM")
                            drDtl.Part_Desc = Vit.GetFieldValue(dr, "Part_Desc");

                        drHdr.Project_No = Vit.GetFieldValue(dr50, "Project_No");           // From either table EDI40050 or EDI850DT
                        
                        drDtl.Shipper_Num = decimal.Parse(mp.ShipperNum);
                        drDtl.Line_No = Vit.GetFieldValueInt(dr, "Line_Num");
                        drDtl.Part_Number = part;
                        drDtl.Color = color;
                        drDtl.Eng_Change = engCh;               // Vit.GetFieldValue(dr, "Eng_Change");
                        drDtl.Ship_Auth_No = authNum;

                        string ipp = Vit.GetFieldValue(dr, "Ipp_Tag_No1");
                        if (ipp != null && ipp.Length > 0)
                            drDtl.Ipp_Tag = "Y";

                        Honda856SetValue(dr, "Qty_Shipped", drDtl, "Delv_Qty");
                        dsMpl.EDI60055.Rows.Add(drDtl);
                    }
                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
            return dt;
        }


        //------UPDATE LOT NUMBERS EDI60060 .....CHANGE THE CALL PROCEDURE TO USE CORRECT PROCEDURE BELOW

        // get lot numbers from EDI40050 or EDI850DT...
        //private void UpdateHonda856Lot(OutboundMapProcess mp, HondaMPL.HondaMPL dsMpl, DataTable dt50)
        //{
        //    DataTable dt = new DataTable();

        //    try
        //    {
        //        if (dt50.Rows.Count > 0)
        //        {
        //            dt = Vit.GetDataRecords("SELECT * FROM " + mp.DtlName + " WHERE Shipper_Num = " + mp.ShipperNum);

        //            string prevLot = "";
        //            foreach (DataRow dr in dt.Rows)
        //            {
        //                string part = Vit.GetFieldValue(dr, "Part_Number");
        //                string pono = Vit.GetFieldValue(dr, "Po_No");           // sam added for 850

        //                DataRow[] rows50;

        //                if (SsPo == "SS")
        //                    rows50 = dt50.Select("Part_Number = '" + part + "'");      // for reading EDI40050
        //                else
        //                    rows50 = dt50.Select("Part_Number = '" + part + "' AND Po_No = '" + pono + "'");   // for EDI850DT


        //                DataRow dr50 = null;
        //                if (rows50.Length > 0)
        //                    dr50 = rows50[0];


        //                HondaMPL.HondaMPL.EDI60060Row drLot = dsMpl.EDI60060.NewEDI60060Row();

        //                drLot.Shipper_Num = decimal.Parse(mp.ShipperNum);

        //                string lot = Vit.GetFieldValue(dr50, "Lot_No");
        //                if (lot.Length > 0)
        //                {
        //                    if (lot != prevLot)
        //                    {
        //                        drLot.Lot_No = lot;
        //                        dsMpl.EDI60060.Rows.Add(drLot);

        //                        prevLot = lot;
        //                    }
        //                }
        //            }
        //        }
        //    }
        //    catch { }
        //}


        // get lot numbers from EDI10010 (Invoice Detail)...
        private void UpdateHonda856Lot(OutboundMapProcess mp, HondaMPL.HondaMPL dsMpl, DataTable dt)
        {
            try
            {
                string prevLot = "";

                foreach (DataRow dr in dt.Rows)
                {
                    HondaMPL.HondaMPL.EDI60060Row drLot = dsMpl.EDI60060.NewEDI60060Row();
                    drLot.Shipper_Num = decimal.Parse(mp.ShipperNum);

                    string lot = Vit.GetFieldValue(dr, "Lot_Number");
                    if (lot.Length > 0)
                    {
                        if (lot != prevLot)
                        {
                            drLot.Lot_No = lot;
                            dsMpl.EDI60060.Rows.Add(drLot);

                            prevLot = lot;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }


        //------UPDATE CNTNR NUMBERS EDI60065

        private void UpdateHonda856Cntr(OutboundMapProcess mp, HondaMPL.HondaMPL dsMpl, DataTable dt)
        {
            try
            {
                decimal sn = decimal.Parse(mp.ShipperNum);
                string prevPc = "";                         // holds last primary container code 

                foreach (DataRow dr in dt.Rows)
                {
                    string pType = Vit.GetFieldValue(dr, "Prim_Container_Code");

                    if (pType != null && pType.Length > 0)   // sam 6/10/2008 added to compare to
                        prevPc = pType;                      // secondary cont. type. don't add if the same.

                    if (pType.Length > 0 && pType != "XX")                                                          // sam new 02/24/2022 added "XX"
                    {
                        HondaMPL.HondaMPL.EDI60065Row drCntr = dsMpl.EDI60065.FindByShipper_NumCntr_Type(sn, pType);
                        if (drCntr == null)         // if container type doesn't exist in EDI60065 then add new
                        {
                            drCntr = dsMpl.EDI60065.NewEDI60065Row();

                            drCntr.Shipper_Num = sn;
                            drCntr.Cntr_Type = pType;
                            Honda856SetValue(dr, "Num_Prim_Containers", drCntr, "Cntr_Qty");
                            dsMpl.EDI60065.Rows.Add(drCntr);
                        }
                        else                        // update container qty
                            Honda856AddValue(dr, "Num_Prim_Containers", drCntr, "Cntr_Qty");
                    }




                    string sType = Vit.GetFieldValue(dr, "Sec_Container_Code");

                    //....if prim_cntr_cd is the same as the sec_cntr_cd then don't add to qty.
                    //  if (sType != prevPc)     
                    //  {                      
                    if (sType.Length > 0 && sType != "XX")                                                         // sam new 02/24/2022 added "XX"
                    {
                        HondaMPL.HondaMPL.EDI60065Row drCntr = dsMpl.EDI60065.FindByShipper_NumCntr_Type(sn, sType);
                        if (drCntr == null)
                        {
                            drCntr = dsMpl.EDI60065.NewEDI60065Row();
                            drCntr.Shipper_Num = sn;
                            drCntr.Cntr_Type = sType;
                            Honda856SetValue(dr, "Num_Sec_Containers", drCntr, "Cntr_Qty");
                            dsMpl.EDI60065.Rows.Add(drCntr);
                        }
                        else
                            Honda856AddValue(dr, "Num_Sec_Containers", drCntr, "Cntr_Qty");
                    }
                    //  }
                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }


        private void Honda856SetValue(DataRow dr1, string f1, DataRow dr2, string f2)
        {
            try
            {
                string val = Vit.GetFieldValue(dr1, f1);
                if (val.Length > 0)
                {
                    Type t = dr2.Table.Columns[f2].DataType;

                    if (t.Name == typeof(decimal).Name)
                        dr2[f2] = decimal.Parse(val);
                    else if (t.Name == typeof(DateTime).Name)
                        dr2[f2] = DateTime.Parse(val);

                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        private void Honda856AddValue(DataRow dr1, string f1, DataRow dr2, string f2)
        {
            string val1 = Vit.GetFieldValue(dr1, f1);      // f1 = no of cntrs
            string val2 = Vit.GetFieldValue(dr2, f2);      // f2 = total cntr qty
            if (val1.Length > 0)
            {
                if (val2.Length > 0)
                    dr2[f2] = decimal.Parse(val2) + decimal.Parse(val1);
                else
                    dr2[f2] = decimal.Parse(val1);
            }
        }


        //======================================== END MPL PROCESSING ============================================




        //======================================== UPDATE HMMA (HYUNDAI) DCR TABLES ==============================


        private void UpdateHmmaDcrFiles(OutboundMapProcess mp)
        {
            if (mp.TpId != "HYUNDAI" || mp.TransSetId != "856")
                return;

            try
            {
                ClearHmmaTables(mp.ShipperNum);

                HmmaDCR dsDcr = new HmmaDCR();

                SqlDataAdapter da1 = new SqlDataAdapter("select * from EDI60120", conn);
                SqlDataAdapter da2 = new SqlDataAdapter("select * from EDI60125", conn);

                SqlCommandBuilder cb1 = new SqlCommandBuilder(da1);
                SqlCommandBuilder cb2 = new SqlCommandBuilder(da2);

                da1.Fill(dsDcr.EDI60120);
                da2.Fill(dsDcr.EDI60125);


                DataTable dt50  = UpdateHmmaHdr(mp, dsDcr);
                DataTable dt125 = UpdateHmmaDtl(mp, dsDcr, dt50);

                da1.Update(dsDcr.EDI60120);
                da2.Update(dsDcr.EDI60125);

            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        private void ClearHmmaTables(string sn)
        {
            try
            {
                Vit.UpdateDB("DELETE FROM EDI60120");
                Vit.UpdateDB("DELETE FROM EDI60125");
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }


        //------UPDATE HEADER FILE EDI60120

        private DataTable UpdateHmmaHdr(OutboundMapProcess mp, HmmaDCR dsDcr)
        {

            DataTable dt50 = new DataTable();
            try
            {                           // mp.HdrName = "EDI10005
                DataTable dt = Vit.GetDataRecords("SELECT * FROM " + mp.HdrName + " WHERE Shipper_Num = " + mp.ShipperNum);

                foreach (DataRow dr in dt.Rows)
                {
                    string st = Vit.GetFieldValue(dr, "Asn_Destination");      // used for 862 files

                    DataRow dr40;

                    DataTable dt40 = Vit.GetDataRecords("SELECT * FROM EDI40040 WHERE Mfg_Plant = '" + st + "'");
                    if (dt40.Rows.Count > 0)
                    {
                        dr40 = dt40.Rows[0];
                        dt50 = Vit.GetDataRecords("SELECT * FROM EDI40050 WHERE Mfg_Plant = '" + st + "'");
                    }


                    if (dt40.Rows.Count > 0 && dt50.Rows.Count > 0)
                    {
                        dr40 = dt40.Rows[0];

                        HmmaDCR.EDI60120Row drHdr = dsDcr.EDI60120.NewEDI60120Row();

                        drHdr.Shipper_Num = decimal.Parse(mp.ShipperNum);

                        HmmaSetValue(dr, "Ship_Date", drHdr, "Ship_Date");
                        HmmaSetValue(dr, "Bol_Num", drHdr, "Bol_Num");

                        drHdr.Ship_To = st;

                        drHdr.Ship_To_Name = Vit.GetFieldValue(dr, "Cust_Name");            // (dr40, "Ship_To_Name");

                        string custcity = Vit.GetFieldValue(dr, "Cust_Ship_To_City");
                        string custstate = Vit.GetFieldValue(dr, "Cust_Ship_To_State");
                        string custaddr = custcity.Trim() + ", " + custstate.Trim();

                        drHdr.Ship_To_Addr = custaddr;                                      // Vit.GetFieldValue(dr40, "Ship_To_Addr1");

                        drHdr.Plant_Code = Vit.GetFieldValue(dr40, "Plant_Id");
                        drHdr.Supl_Id = Vit.GetFieldValue(dr, "Supplier");               // (dr40, "Supplier_Code");
                        drHdr.Supl_Name = "International Crankshaft, Inc.";                // Vit.GetFieldValue(dr40, "Supplier_Name");
                        drHdr.Supl_Addr = "Georgetown, KY 40324";                          // sample data

                        string sucd = Vit.GetFieldValue(dr, "Supplier");                    // (dr40, "Supplier_Code");
                        string shpdt = Vit.GetFieldValue(dr, "Ship_Date");
                        DateTime dtm = DateTime.Parse(shpdt);
                        shpdt = dtm.ToString("yyMMdd");


                    //  string serlno = GetDCRSerialNum(mp.TpId, "serl");               // get serial number from EDI00200
                        string dcr_no = "T" + sucd + shpdt; // +serlno;

                        drHdr.DCR_Number = dcr_no;                                 // DCR Number on Report Header
                        drHdr.Confirmation_No = dcr_no;                                 //// sample - provided by HMMA           

                        dsDcr.EDI60120.Rows.Add(drHdr);

                    //  UpdateSerialToteNum(int.Parse(serlno), mp.TpId, "serl");        // update serial number in EDI00200
                    }
                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
            return dt50;
        }


        //----------------------------------------------------------------------

        //private string GetDCRSerialNum(string tp, string flg)
        //{
        //    int srn = 0;
        //    string serlNo = "", toteNo = "", shipdt = "";
        //    DateTime shpdt;
        //    DateTime sysdt = DateTime.Now.Date;

        //    DataTable dt = Vit.GetDataRecords(string.Format(@"SELECT * FROM EDI00200 WHERE Tp_Id = '" + tp + "'"));
        //    if (dt != null && dt.Rows.Count > 0)
        //    {
        //        serlNo = Vit.GetFieldValue(dt.Rows[0], "Serial_Num");
        //        toteNo = Vit.GetFieldValue(dt.Rows[0], "Tote_Num");
        //        shipdt = Vit.GetFieldValue(dt.Rows[0], "Ship_Date");

        //        shpdt = DateTime.Parse(shipdt).Date;
        //        if (sysdt > shpdt)              // IF next day then start numbers at "1"
        //        {
        //            serlNo = "1";
        //            toteNo = "1";
        //            UpdateShipDate(tp);         // reset if next day
        //        }
        //    }

        //    if (flg == "serl")
        //    {
        //        srn = int.Parse(serlNo);
        //        serlNo = srn.ToString("D3");

        //        return serlNo;
        //    }
        //    else
        //    {
        //        srn = int.Parse(toteNo);
        //        toteNo = srn.ToString();

        //        return toteNo;
        //    }
        //}


        //private void UpdateShipDate(string tp)
        //{
        //    int snum = 1;
        //    DateTime sd = DateTime.Now.Date;
        //    string sql = string.Format("UPDATE EDI00200 SET Serial_Num = {0}, Tote_Num = {1}, Ship_Date = '{2}' WHERE (Tp_Id = '{3}')", snum, snum, sd, tp);

        //    Vit.UpdateDB(sql);
        //}

        //private void UpdateSerialToteNum(int srn, string tp, string flg)
        //{
        //    string sql = "";

        //    if (flg == "serl")
        //    {
        //        srn += 1;

        //        sql = string.Format("UPDATE EDI00200 SET Serial_Num = {0} WHERE (Tp_Id = '{1}')", srn, tp);
        //    }
        //    else
        //    {
        //        sql = string.Format("UPDATE EDI00200 SET Tote_Num = {0} WHERE (Tp_Id = '{1}')", srn, tp);
        //    }

        //    Vit.UpdateDB(sql);
        //}

        //----------------------------------------------------------------------

        //------UPDATE DETAIL FILE EDI60125

        private DataTable UpdateHmmaDtl(OutboundMapProcess mp, HmmaDCR dsDcr, DataTable dt50)
        {
            DataTable dt = new DataTable();

            try
            {
                if (dt50.Rows.Count > 0)
                {
                    HmmaDCR.EDI60120Row drHdr = (HmmaDCR.EDI60120Row)dsDcr.EDI60120.Rows[dsDcr.EDI60120.Rows.Count - 1];

                    //...SELECT SHIPPERS FROM INVOICE DETAIL FILE EDI10010
                    dt = Vit.GetDataRecords("SELECT * FROM " + mp.DtlName + " WHERE Shipper_Num = " + mp.ShipperNum);


              //      string toteNo = GetDCRSerialNum(mp.TpId, "tote");               // get tote number from EDI00200
                    int lineNo = 0;     // int.Parse(toteNo);

                    foreach (DataRow dr in dt.Rows)         // FOR EACH ROW IN EDI10010
                    {
                        string part = Vit.GetFieldValue(dr, "Part_Number");                                                 // dt/dr     = EDI10010
                        string pono = Vit.GetFieldValue(dr, "Po_No");           // sam added for 850                        // dt50/dr50 = EDI40050
                        // drHdr     = EDI60120
                        DataRow[] rows50;                                                                                   // dr160     = OSI20160 serial records.
                        rows50 = dt50.Select("Part_Number = '" + part + "'");   // for reading EDI40050                     // drDtl     = EDI60125

                        DataRow dr50 = null;
                        if (rows50.Length > 0)
                            dr50 = rows50[0];



                   // ^^^^^^^^^^^^ READ OSI20160 ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^

                      //DataTable dt20120 = Vit.GetDataRecords(string.Format(@"SELECT * FROM OSI20120 WHERE INVCNMBR = '" + mp.ShipperNum + "' AND Part_Number = '" + part + "'"));


                    // SAM 01/30/2022 USING new table OSI20360 for Handling_Unit and Serial numbers.
                        DataTable dt20360 = Vit.GetDataRecords(string.Format(@"SELECT * FROM OSI20360 WHERE INVCNMBR = '" + mp.ShipperNum + "' AND Part_Number = '" + part + "'"));
                        if (dt20360 != null && dt20360.Rows.Count > 0)
                        {
                            foreach (DataRow dr360 in dt20360.Rows)          // for each row in OSI20360 serial no's
                            {
                                lineNo += 1;

                                HmmaDCR.EDI60125Row drDtl = dsDcr.EDI60125.NewEDI60125Row();

                                string osipart  = Vit.GetFieldValue(dr360, "Part_Number");               
                                string hndlUnit = Vit.GetFieldValue(dr360, "Handling_Unit");            
                                string cntrQty  = Vit.GetFieldValue(dr360, "Quantity_Due");             
                                int cQty = int.Parse(cntrQty);

                                //^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^

                                string dtQlf = Vit.GetFieldValue(dr50, "Ship_Delv_Dt_Qlf");     // from EDI40050

                                //drHdr.Plan_Delv_Date = drHdr.Ship_Date.Date;
                                //drHdr.Plan_Delv_Time = drHdr.Ship_Date.ToString("HH:mm");
                                                                
                                string shpTo   = drHdr.Ship_To;
                                DateTime shpDt = drHdr.Ship_Date.Date;
                                DateTime shpTm = drHdr.Ship_Date;              // .ToString("HH:mm");
                                shpTm = new DateTime(1900, 1, 1, shpTm.Hour, shpTm.Minute, shpTm.Second);

                                DateTime delvDt = DateTime.Now;
                                DateTime delvTm = DateTime.Now;
                                
                           //   DataTable dtTime = Vit.GetDataRecords(string.Format(@"SELECT * FROM EDI40055 WHERE Mfg_Plant = '" + shpTo + "' AND Part_Number = '" + part + "' AND Ship_Date = CONVERT(DATETIME, \'{0}\', 102) AND TIME1 = CONVERT(DATETIME, \'{1}\', 102)", shpDt.ToString("MM/dd/yyyy"), shpTm.ToString("MM/dd/yyyy HH:mm")));
                           //   if (dtTime.Rows.Count > 0)
                           //   {
                                    delvDt = DateTime.Parse(Vit.GetFieldValue(dr360, "Delivery_Date"));
                                    delvTm = DateTime.Parse(Vit.GetFieldValue(dr360, "Delivery_Time"));

                                    drHdr.Plan_Ship_Date = shpDt;
                                    drHdr.Plan_Ship_Time = shpTm.ToString("HH:mm");

                                    drHdr.Plan_Delv_Date = delvDt.Date;
                                    drHdr.Plan_Delv_Time = delvTm.ToString("HH:mm");
                           //   }

                                drDtl.Shipper_Num = decimal.Parse(mp.ShipperNum);
                                drDtl.Line_No     = lineNo;                                  // Vit.GetFieldValueInt(dr, "Line_Num");
                                drDtl.Part_Number = osipart;
                                drDtl.Part_Desc   = Vit.GetFieldValue(dr, "Part_Desc");       // EDI10010/11

                                //string sucd  = Vit.GetFieldValue(drHdr, "Supl_Id");            // hdr EDI60120
                                //string shpdt = Vit.GetFieldValue(drHdr, "Ship_Date");
                                //DateTime dtm = DateTime.Parse(shpdt);
                                //shpdt = dtm.ToString("yyMMdd");
                                //string hndUnt = sucd + shpdt + lineNo.ToString("0000");


                                drDtl.Handling_Unit = hndlUnit;             // hndUnt;               //// cntrSerl;      

                                drDtl.Cntr_Qty = cQty;                                        ////// sample data
                                drDtl.Dock_Code = Vit.GetFieldValue(dr50, "Dock_Code");

                                if (delvDt != null)
                                {
                                    drDtl.Delivery_Date = delvDt;
                                    drDtl.Delivery_Time = delvTm.ToString("HH:mm");
                                }
                                else
                                {
                                    drDtl.Delivery_Date = DateTime.Now;
                                    drDtl.Delivery_Time = DateTime.Now.ToString("HH:mm");
                                }
                                //HmmaSetValue(dr, "Qty_Shipped", drDtl, "Cntr_Qty");

                                dsDcr.EDI60125.Rows.Add(drDtl);

                             //   lineNo += 1;
                            }
                        }
                    }

                    //toteNo = lineNo.ToString();
                    //UpdateSerialToteNum(int.Parse(toteNo), mp.TpId, "tote");            // update tote number in EDI00200
                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
            return dt;
        }


    //------------------------------------ Set Hmma Values ------------------------------------

        private void HmmaSetValue(DataRow dr1, string f1, DataRow dr2, string f2)
        {
            try
            {
                string val = Vit.GetFieldValue(dr1, f1);
                if (val.Length > 0)
                {
                    Type t = dr2.Table.Columns[f2].DataType;

                    if (t.Name == typeof(decimal).Name)
                        dr2[f2] = decimal.Parse(val);
                    else if (t.Name == typeof(DateTime).Name)
                        dr2[f2] = DateTime.Parse(val);

                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }


    //======================================== END OF HMMA DCR PROCESSING =====================================




        private bool SetMapProcessFromTpFile(OutboundMapProcess mp)//
        {
            try
            {
                //Elem_Sep, Seg_Term, Outbound_File_Name, Tset_Ctl_No
                string sql = @"SELECT * FROM EDI00100 WHERE Tp_Id = '" + mp.TpId + "'";
                DataTable dt = Vit.GetDataRecords(sql);

                if (dt.Rows.Count == 0)
                    return false;

                DataRow dr = dt.Rows[0];

                // theirAppId           = (string)dr["Their_Appl_Id"];    // sam added 9/16/2008 used in Honda MPL

                mp.Separator = (string)dr["Elem_Sep"];
                if (Vit.GetFieldValue(dt.Rows[0], "Tset_Ctl_No") != "")
                    mp.TsetCtlNo = long.Parse(dr["Tset_Ctl_No"].ToString());
                mp.IntchgHdrType = Vit.GetFieldValue(dr, "Intchg_Hdr_Type");
                mp.AuthQual = (string)dr["Auth_Qual"];
                mp.AuthInfo = Vit.GetFieldValue(dr, "Auth_Info");  // (string) dr["Auth_Info"];	
                mp.SecQual = (string)dr["Sec_Qual"];
                mp.SecInfo = (string)dr["Sec_Info"];

                mp.OurIntchgIdQual = (string)dr["Our_Intchg_Id_Qual"];
                mp.OurIntchgId = (string)dr["Our_Intchg_Id"];
                mp.TheirIntchgIdQual = (string)dr["Their_Intchg_Id_Qual"];
                mp.TheirIntchgId = (string)dr["Their_Intchg_Id"];

                mp.IntchgStdId = (string)dr["Intchg_Std_Id"];
                mp.IntchgVersion = (string)dr["Intchg_Version"];
                if (Vit.GetFieldValue(dt.Rows[0], "Intchg_Ctl_No") != "")
                    mp.IntchgCtlNo = dr["Intchg_Ctl_No"].ToString();
                mp.AckReq = (string)dr["Ack_Req"];
                mp.StatusInd = (string)dr["Status_Ind"];
                mp.SubElemSep = (string)dr["Sub_Elem_Sep"];
                mp.SegTerm = (string)dr["Seg_Term"];
                mp.OutboundFileName = (string)dr["Outbound_File_Name"];
                if (Vit.GetFieldValue(dt.Rows[0], "Func_Grp_Ctl_No") != "")
                    mp.FuncGrpCtlNo = long.Parse(dr["Func_Grp_Ctl_No"].ToString());
                mp.RespAgencyCode = (string)dr["Resp_Agency_Code"];
                mp.TsetCtlNoLen = Vit.GetFieldValueInt(dr, "Tset_Ctl_No_Len");
                mp.IntchgCtlNoLen = Vit.GetFieldValueInt(dr, "Intchg_Ctl_No_Len");
                mp.NoOfIncGrps = Vit.GetFieldValueInt(dr, "No_Of_Inc_Grps");
                mp.DataIntchgCtlNo = Vit.GetFieldValueInt(dr, "Data_Intchg_Ctl_No");
                mp.DataIntchgDate = Vit.GetFieldValue(dr, "Data_Intchg_Date");

                string ver = Vit.GetScalar(@"SELECT Group_Ver_Id FROM EDI40017 " +
                    "WHERE (Tp_Id = '" + mp.TpId
                    + @"') AND (Trans_Set_Id = '" + mp.TransSetId + @"')");
                if (ver != null)
                    mp.Version = ver.Trim();

                string fun = Vit.GetScalar(@"SELECT Func_Id_Code FROM EDI40018 " +
                    "WHERE (Trans_Set_Id = '" + mp.TransSetId + @"')");
                if (fun != null)
                    mp.FuncIdCode = fun.Trim();

                return true;
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
                return false;
            }
        }

        private void PrintMapPair(Stream outputStream, ArrayList al)
        {
            try
            {
                foreach (Pair p in al)
                {
                    if (p.First.GetType().Equals(typeof(DataRow)))
                    {
                        DataRow dr = (DataRow)p.First;
                        foreach (object o in dr.ItemArray)
                        {
                            char[] charArray = o.ToString().ToCharArray();
                            foreach (char c in charArray)
                                outputStream.WriteByte(Convert.ToByte(c));
                            outputStream.WriteByte(Convert.ToByte('#'));
                        }
                        outputStream.WriteByte(Convert.ToByte('$'));
                    }
                    else
                        PrintMapPair(outputStream, (ArrayList)p.First);
                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        //------------------------------------------------------------------------------------------------------

        //  Sam 10/11/2017 - new mods to use the Ship_Date from the Invoice header table EDI10005/6 instead of
        //                   the System date when processing the ASN's. 
        //  Added new field "ShipDate" to "OutboundMapProcess.cs" to pull the value from the inv. header tables
        //  and added field to Maps in the BSN/DTM segments. Job# (18335)

        private void AddSegment(string segName, OutboundMapProcess mp, ArrayList al)
        {
            DateTime ASN_DT;

            try
            {
                if (tpId.Trim() == "GM" || tpId.Trim() == "GMAWT" || tpId == "GMCH")
                    ASN_DT = mp.ShipDate;                   // ShipDate from Invoice header "EDI10005/6"
                else
                    ASN_DT = mp.CreateDateTime;             // System Date

                
                if (tpId.Trim() == "HONDA")         // SAM 12/5/2024 for ICI. Honda needs this to be "0", but it needs to be "1" in the TP file to send back a 997 for inbound files.
                    mp.AckReq = "0";


                string[] s = null;
                string pos = "Start";
                switch (segName)
                {
                    case "ISA":
                        s = new string[]{segName, mp.AuthQual,
										mp.AuthInfo,
										mp.SecQual,
										mp.SecInfo,
										mp.OurIntchgIdQual,
										mp.OurIntchgId,
										mp.TheirIntchgIdQual,
										mp.TheirIntchgId,
										//mp.CreateDateTime.ToString("yyMMdd", DateTimeFormatInfo.InvariantInfo), 
										ASN_DT.ToString("yyMMdd", DateTimeFormatInfo.InvariantInfo),               // sam 10/11/2017 use ShipDate from Inv Header
                                        mp.CreateDateTime.ToString("HHmm", DateTimeFormatInfo.InvariantInfo),
										mp.IntchgStdId,
										mp.IntchgVersion,
										AddLeadZeros(mp.IntchgCtlNo, mp.IntchgCtlNoLen),
										mp.AckReq,
										mp.StatusInd};
                        break;
                    case "UNA":                                     // SAM - 8/15/2008 for HBPO vers D:05B
                        s = new string[] { segName + ":+.?*", "" };
                        break;

                    case "UNB":
                        string dtFmt;                       // sam added on 9/14/2010
                        if (tpId == "MEADW")                // sam
                            dtFmt = "yyyyMMdd";             // sam
                        else                                // sam
                            dtFmt = "yyMMdd";               // sam

                        if (tpId == "HBPO")                         // SAM - 8/15/2008 for HBPO 
                            s = new string[]{segName, "UNOC" + mp.SubElemSep + "3",
										mp.OurIntchgId.Trim() + mp.SubElemSep + mp.OurIntchgIdQual,
										mp.TheirIntchgId.Trim() + mp.SubElemSep + mp.TheirIntchgIdQual,     // sam
										mp.CreateDateTime.ToString("yyyyMMdd", DateTimeFormatInfo.InvariantInfo) + mp.SubElemSep +
										mp.CreateDateTime.ToString("HHmm", DateTimeFormatInfo.InvariantInfo),
										AddLeadZeros(mp.IntchgCtlNo, mp.IntchgCtlNoLen)};
                        else
                            s = new string[]{segName, "UNOA" + mp.SubElemSep + "2",
										mp.OurIntchgId.Trim() + mp.SubElemSep + mp.OurIntchgIdQual,
										mp.TheirIntchgId.Trim() + mp.SubElemSep + mp.TheirIntchgIdQual,     // sam
										//mp.CreateDateTime.ToString(dtFmt, DateTimeFormatInfo.InvariantInfo) + mp.SubElemSep +
									    ASN_DT.ToString(dtFmt, DateTimeFormatInfo.InvariantInfo) + mp.SubElemSep +               // sam 10/11/2017 using ShipDate
                                        mp.CreateDateTime.ToString("HHmm", DateTimeFormatInfo.InvariantInfo),
										AddLeadZeros(mp.IntchgCtlNo, mp.IntchgCtlNoLen),
										"",
										mp.AuthInfo.Trim()};    // sam added trim() on 9/14/2010 remove spaces
                        // and added "dtFmt" to the date string above

                        mp.UNBUNZcount++;
                        break;
                    case "GS":
                        s = new string[]{segName, mp.FuncIdCode.Trim(), 
										mp.OurIntchgId.Trim(), 
										mp.TheirIntchgId.Trim(), 
										//FormatDateString(mp.CreateDateTime, mp.DataIntchgDate), 
										FormatDateString(ASN_DT, mp.DataIntchgDate),
                                        mp.CreateDateTime.ToString("HHmm", DateTimeFormatInfo.InvariantInfo),
										mp.FuncGrpCtlNo.ToString().Trim(),
										mp.RespAgencyCode.Trim(),
										mp.Version.Trim()};
                        mp.GSGEcount++;
                        break;
                    case "ST":
                        s = new string[]{segName, mp.TransSetId,
											 AddLeadZeros(mp.TsetCtlNo.ToString(), mp.TsetCtlNoLen)};
                        mp.STSEcount++;
                        break;
                    case "UNH":
                        string ts = (mp.TransSetId.Trim() == "DSAD") ? "DESADV" : mp.TransSetId.Trim();
                        //		s = new string[]{segName, mp.TsetCtlNo.ToString(), ts + mp.SubElemSep + mp.Version.Trim() + mp.SubElemSep + "97A" + mp.SubElemSep + mp.RespAgencyCode.Trim(),};
                        s = new string[]{segName, AddLeadZeros(mp.TsetCtlNo.ToString(), mp.TsetCtlNoLen), 
											 ts + mp.SubElemSep + mp.IntchgVersion.Trim() + mp.SubElemSep + mp.RespAgencyCode.Trim()};
                        mp.STSEcount++;
                        break;
                    case "SE":
                        pos = "End";
                        s = new string[]{segName, mp.NumOfSeg.ToString(), 
											 AddLeadZeros(mp.TsetCtlNo.ToString(), mp.TsetCtlNoLen)};
                        mp.TsetCtlNo++;
                        break;
                    case "UNT":
                        goto case "SE";
                    case "GE":
                        pos = "End";
                        s = new string[] { segName, mp.STSEcount.ToString(), mp.FuncGrpCtlNo.ToString() };
                        mp.FuncGrpCtlNo++;
                        break;
                    case "IEA":
                        pos = "End";
                        s = new string[]{segName, AddLeadZeros(mp.GSGEcount.ToString(), mp.NoOfIncGrps),
											 AddLeadZeros(mp.IntchgCtlNo, mp.IntchgCtlNoLen)};
                        mp.IntchgCtlNo = (long.Parse(mp.IntchgCtlNo) + 1).ToString();
                        break;
                    case "UNZ": //
                        pos = "End";
                        s = new string[]{segName, AddLeadZeros(mp.UNBUNZcount.ToString(), mp.NoOfIncGrps),
											 AddLeadZeros(mp.IntchgCtlNo, mp.IntchgCtlNoLen)};
                        mp.IntchgCtlNo = (long.Parse(mp.IntchgCtlNo) + 1).ToString();
                        break;
                    default:
                        break;
                }
                if (s != null)
                {
                    if (pos == "Start")
                        mp.AddSegmentStart(al, new ArrayList(s));
                    else
                        mp.AddSegmentEnd(al, new ArrayList(s));
                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        //==================================================================================================

        // this procedure is called from "OutboundMapProcess.GetSegRow()"

        private void MapProcess_RowCreated(object sender, OutboundMapRowEventArgs e)
        {
            OutboundMapProcess omp = (OutboundMapProcess)sender;
            ArrayList al = e.Row;          // al = processes each segment. ie 'BSN*00*1015*20080313*1015

            tpId = omp.TpId;                 // sam parm for hash

            string segm = al[0].ToString();         // al[0] = BSN
            switch (segm)
            {
                case "HL":
                    ProcessHL(e);
                    break;
                case "CPS":
                    ProcessCPS(e);
                    break;
                case "LIN":
                    if (tpId == "HONDA" || tpId == "HONDATV")        // ONLY for Honda
                    {
                        if (al[2].ToString() == "PG")
                            ProcessLIN();
                        else
                            ProcessLINH(e);                   // pass Eng_Change to verify changes
                    }
                    else
                        ProcessLIN();
                    break;
                case "CTT":
                    ProcessCTT(e);
                    break;
                case "UNB":
                    ProcessUNB(e);
                    break;
                case "UNG":
                    ProcessUNG(omp, e);
                    break;
                case "UNE":
                    ProcessUNE(omp, e);
                    break;

                case "DTM":                                 // sam added 1/07/2011 for purpose code mods.
                    ProcessDTM(omp, e);
                    break;
                case "BGM":                                 // sam added 1/07/2011 for purpose code mods.
                    ProcessBGM(omp, e);
                    break;
                case "BSN":                                 // sam added 1/07/2011 for purpose code mods.
                    ProcessBSN(omp, e);
                    break;
                case "ISA":                                 // sam added 1/07/2011 for purpose code mods.
                    ProcessISA(omp, e);
                    break;
                case "GS":                                  // sam added 1/07/2011 for purpose code mods.
                    ProcessGS(omp, e);
                    break;

            }

            if (Overlay != null && OverlayInfo != null)
            {
                ediIntgr = System.Configuration.ConfigurationSettings.AppSettings["Integrated"];

                ArrayList hash = new ArrayList();

                hash.Add(omp.HashTotal);
                hash.Add(CPScount);
                hash.Add(Linecount);
                hash.Add(tpId);
                hash.Add(ediIntgr);         // sam 8/19/2011 new to check if integrated EDI in overlays.
                hash.Add(pk1);              // sam 5/7/2012 for chrysler multi REF*PK for expendables.

                // Added tyr Catch to avoid Target Invocation Exception
                try
                {
                    Object[] parameters = new object[] { e.Row, e.DtlRow, hash };
                    if (OverlayInfo != null && Overlay != null && parameters != null)
                        OverlayInfo.Invoke(Overlay, parameters);
                }
                catch (Exception ex)
                {
                    //ObjMasterClass.WriteLogToFile(ex);
                }

                omp.HashTotal = (int)hash[0];
                CPScount = (int)hash[1];
                Linecount = (int)hash[2];
                pk1 = (int)hash[5];   // sam - 5/7/2012 for Chrysler unique REF*PK for expendables
            }
        }


        //********************************* PROCESS SEGMENTS ***************************************

        //private void ProcessHL(OutboundMapRowEventArgs e)
        //{
        //    HLcount++;

        //    SetElem(e.Row, 1, HLcount.ToString());                          // write Elem[1]

        //    if (HLcount - HLcountT - 1 > 0)
        //        SetElem(e.Row, 2, (HLcount - HLcountT - 1).ToString());     // write Elem[2]


        //    ArrayList Elem = e.Row;
        //    if (Elem.Count > 3)
        //    {
        //        if (tpId == "HONDA")
        //        {
        //            if (Elem[3].ToString().Trim() == "S")
        //                HLcountS++;


        //            if (Elem[3].ToString().Trim() == "T")
        //            {
        //                string pltSer = e.DtlRow["Pallet_Serial_No"].ToString().Trim();
        //                if (pltSer.Length > 0)
        //                {
        //                    HLcountT = HLcount;
        //                    Elem[2] = HLcountS;
        //                }
        //                else
        //                    HLcount--;
        //            }

        //            if (Elem[3].ToString().Trim() == "I")
        //            {
        //                Elem[2] = HLcountT;
        //            }
        //        }
        //        else
        //        {
        //            if (Elem[3].ToString().Trim() == "T")
        //            {
        //                string splant = e.HdrRow["Service_Plant"].ToString().Trim();
        //                if (splant == "Y")
        //                {
        //                    if (HLcount > 1)
        //                        HLcountT++;
        //                    if (HLcountT > 0)
        //                        Elem[2] = HLcountT;
        //                }
        //                else
        //                    HLcount--;
        //            }
        //        }
        //    }
        //}

        // ====== New HL Process ===================================================

        private void ProcessHL(OutboundMapRowEventArgs e)
        {            
            HLcount++;

            try
            {
                SetElem(e.Row, 1, HLcount.ToString());                          // write Elem[1]

                if (e.Row[3].ToString().Trim() != "S")
                {

                    if (e.Row[3].ToString().Trim() != prev_HL)
                    {
                        
                        if (e.Row[3].ToString().Trim() == "T")
                        {
                            HLcountT++;

                            if (tpId == "HYUNDAI")
                                SetElem(e.Row, 2, "1");
                            else
                                SetElem(e.Row, 2, prevHLcount.ToString());

                            // SetElem(e.Row, 2, (HLcount - HLcountT).ToString());
                        }


                        if (e.Row[3].ToString().Trim() == "I")
                        {
                            if (tpId == "MODATEK")
                            {
                                if (e.DtlRow["Job_Code"].ToString().Trim() == "R") 
                                {
                                    HLcount--;
                                    prevHLcount--;
                                }
                                else
                                {
                                    HLcountI++;
                                    SetElem(e.Row, 2, prevHLcount.ToString());
                                }
                            }
                            else
                            {
                                HLcountI++;
                                SetElem(e.Row, 2, prevHLcount.ToString());
                            }
                            // SetElem(e.Row, 2, (HLcount - HLcountI).ToString());
                        }

                        if (e.Row[3].ToString().Trim() == "O")
                        {
                            HLcountO++;

                            if (tpId == "MODINE" || tpId == "BRADFORD75" || tpId == "MODATEK" || tpId == "COVINGTON")
                            {
                                if (tpId == "MODATEK")
                                {
                                    if (e.DtlRow["Job_Code"].ToString().Trim() == "R")
                                    {
                                        HLcount--;
                                        prevHLcount--;

                                        SetElem(e.Row, 1, (HLcount - 1).ToString());
                                        SetElem(e.Row, 2, (HLcount - prevHLcount).ToString());
                                    }
                                    else
                                        SetElem(e.Row, 2, (HLcount - prevHLcount).ToString());
                                }
                                else
                                    SetElem(e.Row, 2, (HLcount - prevHLcount).ToString());
                            }
                            else if (tpId == "TOYOTA")
                                SetElem(e.Row, 2, "1");
                            else
                                SetElem(e.Row, 2, prevHLcount.ToString());

                            // SetElem(e.Row, 2, (HLcount - HLcountO).ToString());        // write Elem[2]
                        }


                        if (e.Row[3].ToString().Trim() == "P")
                        {
                            HLcountP++;
                            SetElem(e.Row, 2, prevHLcount.ToString());
                            // SetElem(e.Row, 2, (HLcount - HLcountP).ToString());
                        }

                    }
                    else
                    {
                        if (e.Row[3].ToString().Trim() == "I")
                            SetElem(e.Row, 2, HLcountI.ToString());

                        if (e.Row[3].ToString().Trim() == "O")
                            SetElem(e.Row, 2, HLcountO.ToString());

                    }
                }


                ArrayList Elem = e.Row;
                if (Elem.Count > 3)
                {
                    if (tpId == "HONDA" || tpId == "HONDATV")
                    {
                        if (Elem[3].ToString().Trim() == "S")
                            HLcountS++;


                        if (Elem[3].ToString().Trim() == "T")
                        {
                            string pltSer = e.DtlRow["Pallet_Serial_No"].ToString().Trim();
                            if (pltSer.Length > 0)
                            {
                                HLcountT = HLcount;
                                Elem[2] = HLcountS;
                            }
                            else
                            {
                                HLcount--;
                                HLcountT--;         // sam 3/1/2022 new for Honda
                            }
                        }

                        if (Elem[3].ToString().Trim() == "I")
                        {
                            Elem[2] = HLcountT;
                        }
                    }
                    else
                    {
                        if (tpId != "PLEX" && tpId != "MIDWAY" && tpId != "MODINE" && tpId != "OMMC" && tpId != "OMMCGS" && tpId != "MINERVA" && tpId != "HYUNDAI" && tpId != "BRADFORD75" && tpId != "COVINGTON")
                        {
                            if (Elem[3].ToString().Trim() == "T")
                            {
                                string splant = e.HdrRow["Service_Plant"].ToString().Trim();
                                if (splant == "Y")
                                {
                                    if (HLcount > 1)
                                        HLcountT++;
                                    if (HLcountT > 0)
                                        Elem[2] = HLcountT;
                                }
                                else
                                    HLcount--;
                            }
                        }
                    }
                }

                prev_HL = Elem[3].ToString().Trim();                // save last HL level
                prevHLcount = HLcount;                         // sam new 12/15/2014
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        //==================================================================================



        private void ProcessCPS(OutboundMapRowEventArgs e)
        {
            CPScount++;
            SetElem(e.Row, 1, CPScount.ToString());

            try
            {
                if (tpId == "HBPO")                                 // sam - 5/12/2010 added this "If" section
                {
                    string npc = e.DtlRow["Num_Prim_Containers"].ToString().Trim();
                    string nsc = e.DtlRow["Num_Sec_Containers"].ToString().Trim();

                    if (e.Row[3].ToString().Trim() == "3")          // if not using both pallets/cntrs then
                    {                                               // skip CPS Segment for pallet and subtract
                        if (npc.Length == 0 || nsc.Length == 0)     // from CPScount.  Sam 5/12/2010
                            CPScount--;
                    }
                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        private void ProcessLIN()
        {
            Linecount++;
        }

        private void ProcessLINH(OutboundMapRowEventArgs e)    // sam - added 10/20/2008 to verify eng. Change
        {
            Linecount++;
        }



        private void ProcessCTT(OutboundMapRowEventArgs e)
        {
            SetElem(e.Row, 1, HLcount.ToString());
        }

        private void ProcessUNG(OutboundMapProcess omp, OutboundMapRowEventArgs e)
        {
            AddLeadZeros(e.Row, 5, omp.DataIntchgCtlNo);
        }

        private void ProcessUNE(OutboundMapProcess omp, OutboundMapRowEventArgs e)
        {
            AddLeadZeros(e.Row, 2, omp.DataIntchgCtlNo);
        }

        private void FormatDateNow(ArrayList Elem, int index, string format)
        {
            FormatDate(Elem, index, DateTime.Now, format);
        }

        private void FormatDate(ArrayList Elem, int index, DateTime date, string format)
        {
            if (Elem.Count > index)
                Elem[index] = FormatDateString(date, format);
        }

        private string FormatDateString(DateTime date, string format)
        {
            if (format.Trim().Length <= 6)
                format = "yyMMdd";
            else
                format = "yyyyMMdd";

            return date.ToString(format, DateTimeFormatInfo.InvariantInfo);
        }
         
        private void AddLeadZeros(ArrayList Elem, int index, int size)
        {
            if (Elem.Count > index)
                Elem[index] = AddLeadZeros(Elem[index].ToString(), size);
        }

        private string AddLeadZeros(string s, int size)
        {
            if (/*size > s.Trim().Length && */IsValidNumber(s))
            {
                if (size > 0)
                {
                    string format = "{0:d" + size + "}";
                    return string.Format(format, long.Parse(s.Trim()));
                }
                else
                    return long.Parse(s.Trim()).ToString();
            }
            return s;
        }

        private bool IsValidNumber(string s)
        {
            s = s.Trim();
            if (s.Length == 0)
                return false;
            else
            {
                for (int i = 0; i < s.Length; i++)
                {
                    if (!char.IsNumber(s, i))
                        return false;
                }
            }
            return true;
        }

        //================================================================================================

        private void ProcessDTM(OutboundMapProcess omp, OutboundMapRowEventArgs e)
        {
            ArrayList Elem = e.Row;
            string qlf = "", frmt = "";
            string dad = "", dtime = "";
            string intchHdr = omp.IntchgHdrType;
                        
            try
            {
                if (intchHdr == "UNB")
                {
                    frmt = "yyyyMMdd";
                    qlf = Elem[1].ToString().Substring(0, 3);
                    if (qlf.Contains(":"))
                        qlf = qlf.Substring(0, 2);
                }
                else
                {
                    qlf = Elem[1].ToString();
                    string ver = omp.Version.Substring(0, 3);

                    if (ver == "004" || ver == "005")         // if (Elem[2].ToString().Length > 6)
                        frmt = "yyyyMMdd";
                    else
                        frmt = "yyMMdd";
                }


                // SAM 2/27/2024 for ICI to use Ship_Date instead of system date.

                //if (intchHdr == "UNB")
                //{
                //    if (qlf == "11" || qlf == "137")
                //    {
                //        string[] dttime = Elem[1].ToString().Split(':');
                //        string timm = dttime[1].ToString();
                //        if (timm.Length > 8)                        // date + time (ie...  202402291030)
                //            timm = timm.Substring(8, 4);

                //        DateTime shpd = (DateTime)e.HdrRow["Ship_Date"];
                //        string shpDate = FormatDateString(shpd, frmt).ToString();
                //        Elem[1] = qlf + ":" + shpDate + timm + ":" + dttime[2].ToString();
                //    }
                //}
                //else
                //{
                //    if (Elem[1].ToString() == "011")
                //    {
                //        DateTime shpd = (DateTime)e.HdrRow["Ship_Date"];
                //        string shpDate = FormatDateString(shpd, frmt).ToString();
                //        Elem[2] = shpDate;
                //    }
                //}
                // SAM ...
                

                if (e.HdrRow["Purp_Code"].ToString().Trim() == "Cancel" || e.HdrRow["Purp_Code"].ToString().Trim() == "Replace")
                {
                    DateTime dtm = (DateTime)e.HdrRow["Orig_Asn_Date"];       // .ToString().Trim();
                    string otm = e.HdrRow["Orig_Asn_Time"].ToString().Trim();
                    string dts = FormatDateString(dtm, frmt).ToString();

                    if (qlf == "132" || qlf == "017")
                    {
                        DateTime ead = (DateTime)e.HdrRow["Delivery_Arrival_Date"];
                        dad = FormatDateString(ead, frmt).ToString();
                        DateTime dat = (DateTime)e.HdrRow["Delivery_Arrival_Time"];
                        dtime = dat.ToString("HHmm", DateTimeFormatInfo.InvariantInfo);
                    }

                    if (intchHdr == "UNB")
                    {
                        if (qlf == "132" || qlf == "017")
                            Elem[1] = qlf + ":" + dad + dtime + ":203";
                        else
                            Elem[1] = qlf + ":" + dts + otm + ":203";
                    }
                    else
                    {
                        if (qlf == "132" || qlf == "017")
                        {
                            Elem[2] = dad;
                            Elem[3] = dtime;
                        }
                        else
                        {
                            string transSet = e.HdrRow["Create_Trans_Set"].ToString().Trim();
                            if (transSet == "ASN")
                            {
                                Elem[2] = dts;
                                Elem[3] = otm;
                            }
                            else
                                Elem[2] = dts;              // sam 5/16/2011 for 810 only has 2 elements
                        }
                    }
                }
                else
                {
                    if (qlf == "132" || qlf == "017")
                    {
                        DateTime ead;
                        DateTime dat;
                        string delvad = e.HdrRow["Delivery_Arrival_Date"].ToString();

                        if (delvad == "")
                        {
                            ead = DateTime.Today;
                            dat = DateTime.Now;

                        }
                        else
                        {
                            ead = (DateTime)e.HdrRow["Delivery_Arrival_Date"];
                            dat = (DateTime)e.HdrRow["Delivery_Arrival_Time"];
                        }

                        dad = FormatDateString(ead, frmt).ToString();
                        dtime = dat.ToString("HHmm", DateTimeFormatInfo.InvariantInfo);

                        if (intchHdr == "UNB")
                            Elem[1] = qlf + ":" + dad + dtime + ":203";
                        else
                        {
                            Elem[2] = dad;
                            Elem[3] = dtime;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

                
    //==================================================================================================

        private void ProcessBSN(OutboundMapProcess omp, OutboundMapRowEventArgs e)
        {
            ArrayList Elem = e.Row;
            try
            {
                // SAM 2/27/2024 for ICI to use Ship_Date instead of system date.

                //string frmt = "";
                //string ver = omp.Version.Substring(0, 3);

                //if (ver == "004" || ver == "005")         // if (Elem[2].ToString().Length > 6)
                //    frmt = "yyyyMMdd";
                //else
                //    frmt = "yyMMdd";


                //DateTime shpd = (DateTime)e.HdrRow["Ship_Date"];
                //string shpDate = FormatDateString(shpd, frmt).ToString();
                //Elem[3] = shpDate;

                // SAM................................................................


                string frmt = "";
                string ver = omp.Version.Substring(0, 3);

                if (ver == "004" || ver == "005")   
                    frmt = "yyyyMMdd";
                else
                    frmt = "yyMMdd";

                
                if (e.HdrRow["Purp_Code"].ToString().Trim() == "Cancel")
                {
                    DateTime dtm = (DateTime)e.HdrRow["Orig_Asn_Date"];
                    string otm = e.HdrRow["Orig_Asn_Time"].ToString().Trim();
                    string dts = FormatDateString(dtm, frmt).ToString();

                    Elem[1] = "01";
                    Elem[3] = dts;            // date
                    Elem[4] = otm;            // time
                }
                if (e.HdrRow["Purp_Code"].ToString().Trim() == "Replace")
                {
                    DateTime dtm = (DateTime)e.HdrRow["Orig_Asn_Date"];
                    string otm = e.HdrRow["Orig_Asn_Time"].ToString().Trim();
                    string dts = FormatDateString(dtm, frmt).ToString();

                    Elem[1] = "05";
                    Elem[3] = dts;            // date
                    Elem[4] = otm;            // time
                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

    //===============================================================================================================

        private void ProcessBGM(OutboundMapProcess omp, OutboundMapRowEventArgs e)
        {
            ArrayList Elem = e.Row;
            if (e.HdrRow["Purp_Code"].ToString().Trim() == "Cancel")
                Elem[3] = "1";
            if (e.HdrRow["Purp_Code"].ToString().Trim() == "Replace")
                Elem[3] = "5";
        }

        private void ProcessISA(OutboundMapProcess omp, OutboundMapRowEventArgs e)
        {
            ArrayList Elem = e.Row;
            if (e.HdrRow["Purp_Code"].ToString().Trim() == "Cancel" || e.HdrRow["Purp_Code"].ToString().Trim() == "Replace")
            {
                DateTime dtm = (DateTime)e.HdrRow["Orig_Asn_Date"];
                string otm = e.HdrRow["Orig_Asn_Time"].ToString().Trim();
                string dts = FormatDateString(dtm, "yyMMdd").ToString();

                Elem[9] = dts;
                Elem[10] = otm;
            }
        }

        private void ProcessGS(OutboundMapProcess omp, OutboundMapRowEventArgs e)
        {
            ArrayList Elem = e.Row;
            if (e.HdrRow["Purp_Code"].ToString().Trim() == "Cancel" || e.HdrRow["Purp_Code"].ToString().Trim() == "Replace")
            {
                string frmt = "";
                string ver = omp.Version.Substring(0, 3);

                if (ver == "004" || ver == "005")   
                    frmt = "yyyyMMdd";
                else
                    frmt = "yyMMdd";

                DateTime dtm = (DateTime)e.HdrRow["Orig_Asn_Date"];
                string otm = e.HdrRow["Orig_Asn_Time"].ToString().Trim();
                string dts = FormatDateString(dtm, frmt).ToString();

                Elem[4] = dts;
                Elem[5] = otm;
            }
        }


        //========================================================================================================

        private void ProcessUNB(OutboundMapRowEventArgs e)
        {
            ArrayList Elem = e.Row;
            try
            {
                // Sam added 1/10/2011 for purpose code mods.
                if (e.HdrRow["Purp_Code"].ToString().Trim() == "Cancel" || e.HdrRow["Purp_Code"].ToString().Trim() == "Replace")
                {
                    DateTime dtm = (DateTime)e.HdrRow["Orig_Asn_Date"];       // .ToString().Trim();
                    string otm = e.HdrRow["Orig_Asn_Time"].ToString().Trim();
                    string dts = FormatDateString(dtm, "yyMMdd").ToString();
                    Elem[4] = dts + ":" + otm;
                }

                switch (e.HdrRow["Mfg_Source"].ToString().Trim())
                {
                    case "14001":
                        Elem[3] = "CNO:ZZ";
                        break;
                    case "14502":
                        Elem[3] = "PAF:ZZ";
                        break;
                    case "17501":
                        goto case "14502";
                    case "18001":
                        Elem[3] = "ADM:ZZ";
                        break;
                    case "51160":
                        Elem[3] = "COM:ZZ";
                        break;
                    case "51192":
                        Elem[3] = "CFM:ZZ";
                        break;
                    case "60328":
                        Elem[3] = "A2Y:ZZ";
                        break;
                    case "88120":
                        Elem[3] = "MZ7:ZZ";
                        break;
                    case "88121":
                        Elem[3] = "MZ8:ZZ";
                        break;
                    case "88122":
                        Elem[3] = "BFT:ZZ";
                        break;
                    case "88835":
                        Elem[3] = "BFT:ZZ";
                        break;
                    case "000107177":
                        Elem[3] = "SPA:ZZ";
                        break;
                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        protected bool SetElem(ArrayList Elem, int index, string val)
        {
            if (Elem.Count > index && val != null && val.Trim().Length > 0)
            {
                Elem[index] = val;
                return true;
            }
            return false;
        }


        //*********************************************************************************************

        protected void btnExport_Click(object sender, System.EventArgs e)
        {
            if (!IsValid)
                return;

            ArrayList al = new ArrayList();
            string tp = "";                         // SAM 12/14/2023 moved string here

            try
            {
                if (HttpContext.Current.Session["IsRefresh"] != null)
                {
                    hdnRefresh.Value = HttpContext.Current.Session["IsRefresh"].ToString();
                }

                if (hdnRefresh.Value == "1")
                {
                    foreach (DataGridItem dgItem in DataGridWork.Items)
                    {
                        ListItemType itemType = dgItem.ItemType;
                        if (itemType.Equals(ListItemType.Item) || itemType.Equals(ListItemType.AlternatingItem))
                        {
                            //CheckBox cb = (CheckBox)dgItem.Cells[0].FindControl("chbSelect");
                            //cb.Checked = false;
                            ((CheckBox)dgItem.Cells[0].FindControl("chbSelect")).Checked = false;
                        }
                    }
                    HttpContext.Current.Session["IsRefresh"] = "0";
                }

               
                foreach (DataGridItem dgItem in DataGridWork.Items)
                {
                    ListItemType itemType = dgItem.ItemType;
                    if (itemType.Equals(ListItemType.Item) || itemType.Equals(ListItemType.AlternatingItem))
                    {
                        CheckBox cb = (CheckBox)dgItem.Cells[0].FindControl("chbSelect");
                        if (cb.Checked)
                        {
                            string fileId = DataGridItemFileId(dgItem);
                            tp = DataGridItemTpId(dgItem);

                            //------------------------------ SAM 12/8/2023 NEW process to update NON-EDI shippers ICI
                            if (tp == null || tp.Trim().Length == 0)
                            {
                                tp = "NON-EDI";
                                string sidn = "";                                         // SAM 12/08/2023 read by SID for NON-EDI plants
                                HyperLink h1 = (HyperLink)dgItem.Cells[2].Controls[0];    //    because they don't have a fileId unless you process them.
                                if (h1 != null)
                                    sidn = h1.Text.ToString();

                                UpdateHist(tp, sidn);
                                tp = "";                // SAM reset tp

                                continue;
                            }
                            //------------------------------------------------------------------------------------------------


                            if (fileId != "" && tp != "")
                            {
                                bool exist = false;
                                foreach (Pair p in al)
                                {
                                    if (p.First.ToString() == fileId && p.Second.ToString() == tp)
                                        exist = true;
                                }
                                if (!exist)
                                    al.Add(new Pair(fileId, tp));
                            }
                        }
                    }
                }

               
                ImportExportFilesOut ieFiles = new ImportExportFilesOut(Server.MapPath(Request.ApplicationPath) + "\\EdiDocs");
                ArrayList statusArray = ieFiles.Export(al);

                if (al.Count == 0 && tp == "")                          // SAM 12/8/2023 to not display message "File not available."
                    al.Add(new Pair("0", "NON-EDI"));
                
                DateTime now = DateTime.Now;
                for (int i = 0; i < statusArray.Count; i++)
                {
                    if (Convert.ToBoolean(statusArray[i]))
                    {
                        if (TransMode == "856")
                        {
                            Pair p = (Pair)al[i];
                            string fileId = p.First.ToString();
                            DataTable dtHdr = Vit.GetDataRecords("SELECT * FROM EDI10005 WHERE File_Id = " + fileId);

                            DataSet ds = new DataSet();
                            CreateHistTable(ds, "EDI10006", dtHdr.Columns);
                            foreach (DataRow drHdr in dtHdr.Rows)
                            {
                                CopyHistRow(ds, "EDI10006", now, drHdr);

                                string sn = Vit.GetFieldValue(drHdr, "Shipper_Num");
                                DataTable dtDtl = Vit.GetDataRecords("SELECT * FROM EDI10010 WHERE Shipper_Num = " + sn);

                                CreateHistTable(ds, "EDI10011", dtDtl.Columns);
                                foreach (DataRow drDtl in dtDtl.Rows)
                                    CopyHistRow(ds, "EDI10011", now, drDtl);
                            }

                            try
                            {
                                if (DataSetUpdate.Update(ds))
                                {
                                    foreach (DataRow drHdr in dtHdr.Rows)
                                        Vit.UpdateDB("DELETE FROM EDI10010 WHERE Shipper_Num = " + Vit.GetFieldValue(drHdr, "Shipper_Num"));

                                    Vit.UpdateDB("DELETE FROM EDI10005 WHERE File_Id = " + fileId);
                                }
                            }
                            catch (Exception ex)
                            {
                                string m = ex.Message;
                                string s = ex.StackTrace;
                                ObjMasterClass.WriteLogToFile(ex);
                            }

                        }
                    }
                }
                // Change count files
                SetExport(ieFiles);
                SetTradingPartner(ieFiles);
                GetSelection(true);
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "hideloader", "HideLoader();", true);

                if (hdnRefresh.Value == "1")
                {
                    HttpContext.Current.Session["IsRefresh"] = "0";
                    hdnRefresh.Value = "0";
                    return;
                }

                if (al.Count > 0)
                {
                    string displayMsg = "Successfully exported file.";
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Confirm", "showSuccessModal(\"" + displayMsg + "\"," + "\"" + true + "\");", true);
                    //Page.ClientScript.RegisterStartupScript(this.GetType(), "popup", "alert('Successfully exported file.');", true);
                }
                else
                {
                    string displayMsg = "File not available.";
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Confirm", "showSuccessModal(\"" + displayMsg + "\"," + "\"" + true + "\");", true);
                    //Page.ClientScript.RegisterStartupScript(Type.GetType("Error"), "popup", "alert('File not available');", true);
                }
                
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
                string displayMsg = "Something went wrong.";
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Confirm", "showSuccessModal(\"" + displayMsg + "\"," + "\"" + false + "\");", true);
                //Page.ClientScript.RegisterStartupScript(this.GetType(), "popup", "alert('Something went wrong!');", true);
            }
        }


    //=================== SAM NEW 12/8/2023 =======================================================================

        private void UpdateHist(string tp, string sidn)
        {
            if (TransMode == "856")
            {
                UpdateEDI20000(tp, sidn);

                DateTime now = DateTime.Now;
                DataTable dtHdr = Vit.GetDataRecords("SELECT * FROM EDI10005 WHERE Shipper_Num = " + sidn);

                DataSet ds = new DataSet();
                CreateHistTable(ds, "EDI10006", dtHdr.Columns);
                foreach (DataRow drHdr in dtHdr.Rows)
                {
                    CopyHistRow(ds, "EDI10006", now, drHdr);
                    
                    DataTable dtDtl = Vit.GetDataRecords("SELECT * FROM EDI10010 WHERE Shipper_Num = " + sidn);

                    CreateHistTable(ds, "EDI10011", dtDtl.Columns);
                    foreach (DataRow drDtl in dtDtl.Rows)
                        CopyHistRow(ds, "EDI10011", now, drDtl);
                }

                try
                {
                    if (DataSetUpdate.Update(ds))
                    {
                        foreach (DataRow drHdr in dtHdr.Rows)
                            Vit.UpdateDB("DELETE FROM EDI10010 WHERE Shipper_Num = " + Vit.GetFieldValue(drHdr, "Shipper_Num"));

                        Vit.UpdateDB("DELETE FROM EDI10005 WHERE Shipper_Num = " + sidn);
                    }
                }
                catch (Exception ex)
                {
                    string m = ex.Message;
                    string s = ex.StackTrace;
                    ObjMasterClass.WriteLogToFile(ex);
                }
            }
        }

        
        private void UpdateEDI20000(string tp, string sn)
        {

            try
            {
                int fileSize = 1;
                if (fileSize != 0)
                {
                    byte[] fileData = new byte[fileSize];

                    SqlCommand command = new SqlCommand();
                    command.CommandText = "INSERT INTO EDI20000 (File_Name, File_Size, File_Data) VALUES (@File_Name, @File_Size, @File_Data) SELECT @@IDENTITY AS [@@IDENTITY]";
                    command.CommandType = CommandType.Text;
                    command.CommandTimeout = 30;
                    command.Parameters.Add("@File_Name", SqlDbType.NChar, 255, "File_Id");
                    command.Parameters.Add("@File_Data", SqlDbType.Image, 2147483647, "Log_Data");
                    command.Parameters.Add("@File_Size", SqlDbType.Real, 4, "Log_Size");

                    string fileName = "NON-EDI";

                    DateTime fileDate = new DateTime(DateTime.Now.Ticks);
                    command.Parameters["@File_Name"].Value = fileName;
                    command.Parameters["@File_Data"].Value = fileData;
                    command.Parameters["@File_Size"].Value = fileSize;


                    string fileId = Vit.GetScalar(command);
                    if (fileId != null)
                    {
                        string sql = string.Format("UPDATE EDI10005 SET File_Id = {0}, Tp_Id = '{1}' WHERE Shipper_Num = {2}", fileId, tp, sn);
                        Vit.UpdateDB(sql);
                    }
                }
            }
            catch (Exception ex)
            {
                string m = ex.Message;
                string s = ex.StackTrace;
                ObjMasterClass.WriteLogToFile(ex);
            }
        }



    //============================================== COPY SHIPPERS TO HISTORY ===================================

        private void CreateHistTable(DataSet ds, string tname, DataColumnCollection cols)
        {
            try
            {
                if (!ds.Tables.Contains(tname))
                {
                    DataTable dt = new DataTable();
                    dt.TableName = tname;
                    ds.Tables.Add(dt);

                    dt.Columns.Add("Actual_Ship_Date", typeof(DateTime));
                    foreach (DataColumn dc in cols)
                    {
                        if (dc.ColumnName == "Orig_Asn_Time" && tname == "EDI10006")   //Added condition By Vishal on(16/01/2018)
                            dc.ColumnName = "Orig_Asn_time";

                        dt.Columns.Add(dc.ColumnName, dc.DataType);
                    }
                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        private void CopyHistRow(DataSet ds, string tname, DateTime now, DataRow dr)
        {
            try
            {
                DataTable dt = ds.Tables[tname];
                dt.Rows.Add(dt.NewRow());
                dt.Rows[dt.Rows.Count - 1]["Actual_Ship_Date"] = now;
                for (int i = 0; i < dr.Table.Columns.Count; i++)
                    dt.Rows[dt.Rows.Count - 1][i + 1] = dr[i];
            }
            catch (Exception ex)
            {
                string m = ex.Message;
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

    //========================================================================================================


        protected void btnTransmit_Click(object sender, System.EventArgs e)
        {
            //btnExport.Click -= new EventHandler(this.btnExport_Click);
            //Page.ClientScript.RegisterStartupScript(GetType(), "popup", "EdiTransmit();", true);
        }

        protected void btnRemove_Click(object sender, System.EventArgs e)
        {
            try
            {
                string tp = hdnTp.Value;
                ImportExportFiles ieFiles = new ImportExportFiles(Server.MapPath(Request.ApplicationPath) + "\\EdiDocs");
                string[] strTp = tp.Split(',');
                bool isDeleted = false;
                foreach (string str in strTp)
                {
                    isDeleted = ieFiles.DeleteFiles(str, string.Empty);
                }       
                //bool isDeleted = ieFiles.DeleteFiles(tp);
                SetTradingPartner(ieFiles);
                SetExport(ieFiles);
                GetSelection(false);        // 1/28/2024 new by vishal
                if (isDeleted)
                {
                    string displayMsg = "File removed successfully.";
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "popup", "showSuccessModal(\"" + displayMsg + "\"," + "\"" + true + "\");", true);
                    GetSelection(false);    // 1/28/2024 new by vishal

                    //ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "hideloader", "HideCancelTransmit('File removed successfully.');", true);
                    //Page.ClientScript.RegisterStartupScript(GetType(), "popupAlert", "alert('File removed successfully.');", true);
                }
                else
                {
                    string displayMsg = "File not removed.";
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "popup", "showSuccessModal(\"" + displayMsg + "\"," + "\"" + true + "\");", true);

                    //ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "hideloader", "HideCancelTransmit('File not removed.');", true);
                    //Page.ClientScript.RegisterStartupScript(GetType(), "popupAlert", "alert('File not removed.');", true);                    
                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "hideloader", "HideCancelTransmit('Something went wrong!');", true);
                //Page.ClientScript.RegisterStartupScript(GetType(), "popup", "alert('Something went wrong!');", true);
            }
        }
        protected void ddlTp_SelectedIndexChanged(object sender, System.EventArgs e)
        {
           
        }
        protected void rblTrans_SelectedIndexChanged(object sender, EventArgs e)
        {
            dgIA.Visible = false;
            dgShipper.Visible = false;
            TransMode = null;
            //if (rblTrans.SelectedIndex > -1 && rblSelection.SelectedIndex > -1)
            //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "showloader", "ShowLoader();", true);
            try
            {
                if (rblTrans.SelectedValue == "846")
                {
                    dgIA.Visible = true;
                    TransMode = "846";
                }

                if (rblTrans.SelectedValue == "856")
                {
                    dgShipper.Visible = true;
                    TransMode = "856";
                }

                Session.Remove("PageId");
                Session.Remove("minLimit");
                Session.Remove("maxLimit");
                Session.Remove("PageSearchId");
                Session.Remove("iminLimit");
                Session.Remove("imaxLimit");
                ViewState.Remove("grid");
                txtSearch.Text = string.Empty;
                dgShipper.CurrentPageIndex = 0;
                dgIA.CurrentPageIndex = 0;
                GetSelection(true);
                responsiveDatagrid();

                if (rblTrans.SelectedIndex > -1 && rblSelection.SelectedIndex > -1)
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "hideloader", "HideLoader();", true);
            }
            catch (Exception ex)
            {
                string m = ex.Message;
                ObjMasterClass.WriteLogToFile(ex);
            }
        }
        protected void rblSelection_SelectedIndexChanged(object sender, System.EventArgs e)
        {
            //if (rblTrans.SelectedIndex > -1 && rblSelection.SelectedIndex > -1)
            //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "showloader", "ShowLoader();", true);

            txtGoTo.Text = string.Empty;
            txtSearch.Text = string.Empty;

            Session.Remove("PageId");
            Session.Remove("minLimit");
            Session.Remove("maxLimit");
            Session.Remove("PageSearchId");
            Session.Remove("iminLimit");
            Session.Remove("imaxLimit");
            ViewState.Remove("grid");

            dgShipper.CurrentPageIndex = 0;
            dgIA.CurrentPageIndex = 0;
            GetSelection(true);
            BindDataGrid();
            responsiveDatagrid();

            if (rblTrans.SelectedIndex > -1 && rblSelection.SelectedIndex > -1)
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "hideloader", "HideLoader();", true);

        }

        //=========================================== New GOTO SID search button =========================================

        private void searchSID()
        {
            Session.Remove("PageId");
            Session.Remove("minLimit");
            Session.Remove("maxLimit");

            DataTable dt_prev = (DataTable)ViewState["grid"];
            ViewState.Remove("grid");
            int iMinLimit = 0;
            int iMaxLimit = 0;

            try
            {
                if (rblTrans.SelectedIndex >= 0 && rblSelection.SelectedIndex >= 0)
                {
                    string sid = txtGoTo.Text.Trim();
                    if (sid.Length > 0)
                    {
                        if (Session["PageSearchId"] == null)
                        {
                            iMinLimit = 1;
                            iMaxLimit = 50;
                            Session["PageSearchId"] = 1;
                        }
                        else
                        {
                            iMinLimit = Convert.ToInt32(Session["iminLimit"]);
                            iMaxLimit = Convert.ToInt32(Session["imaxLimit"]);
                        }

                        string trans = TransMode;
                        string sel = rblSelection.SelectedItem.Value;
                        string sql = string.Empty;

                        if (sel == "New")
                        {
                            if (trans == "856")
                            {
                                //sql = @"SELECT * FROM(SELECT *,Row_number() OVER (ORDER BY Shipper_Num) AS Row_num,COUNT(*) OVER (PARTITION BY 1) " +
                                    //  @"AS RowsCnt from EDI1000V where Shipper_Num >='" + sid + "')" + "AS TempTable";
                                      //+  @" where TempTable.Row_num " + "BETWEEN " + iMinLimit + " AND " + iMaxLimit;
                                sql = "SELECT * FROM EDI1000V WHERE Shipper_Num >= '" + sid + "'";
                            }
                            else if (trans == "846")
                            {
                                /*
                                sql = @"SELECT * FROM(SELECT EDI60100.Inv_Advice_No, EDI60100.Inv_Advice_Date, EDI60100.Plant_Id, EDI60100.Function_Cd," +
                                      @"EDI60100.Tp_Id,EDI20000.File_Id, EDI20000.File_Name, EDI20000.File_Size, EDI20000.Create_Date,ROW_NUMBER()" +
                                      @"OVER (ORDER BY EDI60100.Inv_Advice_No) AS Row_num,COUNT(*) OVER (PARTITION BY 1) AS RowsCnt" +
                                      @"FROM EDI60100 LEFT OUTER JOIN EDI20000 ON EDI60100.File_Id = EDI20000.File_Id) AS TempTable ";
                                      //+ @" where TempTable.Row_num " + @"BETWEEN " + iMinLimit + " AND " + iMaxLimit;
                                */
                                sql = @"SELECT EDI60100.Inv_Advice_No, EDI60100.Inv_Advice_Date, EDI60100.Plant_Id, EDI60100.Function_Cd," +
                                      @"EDI60100.Tp_Id,EDI20000.File_Id, EDI20000.File_Name, EDI20000.File_Size, EDI20000.Create_Date" +
                                      @"FROM EDI60100 LEFT OUTER JOIN EDI20000 ON EDI60100.File_Id = EDI20000.File_Id";
                            }
                        }

                        if (sel == "History")
                        {
                            if (trans == "856")
                                sql = "SELECT * FROM EDI2000V WHERE Shipper_Num >= '" + sid + "'";
                                //sql = @"SELECT * FROM(SELECT *,Row_number() OVER (ORDER BY Shipper_Num) as Row_num,COUNT(*) OVER (PARTITION BY 1) " +
                                      //@"AS RowsCnt from EDI2000V where Shipper_Num >='" + sid + "')" + "AS TempTable";
                                      //+ @" where TempTable.Row_num " + "BETWEEN " + iMinLimit + " AND " + iMaxLimit;
                        }

                        if (sql != string.Empty)
                        {
                            DataTable dt = Vit.GetDataRecords(sql);   // datatable from view EDI1000V or EDI2000V
                            int RowsCnt = 0;

                            DataColumn dc = new DataColumn("Selection", typeof(bool));
                            dc.DefaultValue = false;
                            dt.Columns.Add(dc);

                            if (dt.Rows.Count > 0)
                            {
                                //RowsCnt = Convert.ToInt32(dt.Rows[0]["RowsCnt"]);
                                RowsCnt = dt.Rows.Count;
                            }
                            Session["RowsCnt"] = RowsCnt;
                            if (iMaxLimit >= RowsCnt)
                                btnTopNext.Visible = btnNext.Visible = false;
                            else
                                btnTopNext.Visible = btnNext.Visible = true;

                            //dt.Columns.Remove("RowsCnt");
                            //dt.Columns.Remove("Row_Num");

                            if (Convert.ToInt32(Session["PageSearchId"]) > 1)
                                btnPrevious.Visible = btnTopPrev.Visible = true;
                            else
                                btnPrevious.Visible = btnTopPrev.Visible = false;


                            if (true)                      // (!clearSelection)
                            {
                                for (int i = 0; i < dt.Rows.Count; i++)
                                {
                                    string select = string.Empty;
                                    if (trans == "856")
                                        select = GetFilter(Vit.GetFieldValue(dt.Rows[i], "Shipper_Num"));
                                    else if (trans == "846")
                                        select = GetFilter(Vit.GetFieldValue(dt.Rows[i], "Inv_Advice_Num"));

                                    if (select.Length > 0)
                                    {
                                        DataRow[] dr_prev = dt_prev.Select(select);
                                        if (dr_prev.Length > 0)
                                            dt.Rows[i]["Selection"] = dr_prev[0]["Selection"];
                                    }
                                }
                            }
                            ViewState["grid"] = dt;
                            SortAscend = false;
                            SortColumn = "Shipper_Num";
                        }
                        BindDataGrid();
                    }
                    else
                    {
                        GetSelection(true);
                        BindDataGrid();
                    }
                }
            }
            catch (Exception ex)
            {
                DataGridWork.DataSource = null;
                DataGridWork.DataBind();
                BindDataGrid();
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        protected void btnGoTo_Click(object sender, EventArgs e)
        {
            hdnIsCheckedAll.Value = "0";
            SidSrch = "Y";     // sam set sid search flag to Yes 5/14/2015
            if (Session["PageSearchId"] != null)
                Session.Remove("PageSearchId");      //If again search for Shipper_num,then remove session

            searchSID();
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            txtGoTo.Text = string.Empty;
            SortAscend = true;
            SortColumn = "Ship_Date";        // "Shipper_Num";
            hdnIsCheckedAll.Value = "0";
            SidSrch = "";
            if (Session["PageSearchId"] != null)
                Session.Remove("PageSearchId");

            ViewState.Remove("isSearch");
            GetSelection(true);
        }

        protected void btnPrevious_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            GetMinAndMax_Limit(0);
        }

        protected void btnNext_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            GetMinAndMax_Limit(1);
        }

        private void GetMinAndMax_Limit(int getVal)
        {
            int iMaxLimit = 0;
            int iMinLimit = 0;
            int PageId = 0;

            try
            {
                if (SidSrch != "Y")
                    PageId = Convert.ToInt32(Session["PageId"]);
                else
                    PageId = Convert.ToInt32(Session["PageSearchId"]);
                if (getVal == 0)
                    PageId = PageId - 1;

                iMinLimit = PageId * 50;
                iMaxLimit = iMinLimit + 50;

                if (PageId >= 1 && getVal == 0)
                {
                    iMinLimit = iMinLimit - 50;
                    iMaxLimit = iMaxLimit - 50;
                }

                if (getVal == 1)
                {
                    if (SidSrch != "Y")
                        Session["PageId"] = Convert.ToInt32(Session["PageId"]) + 1;
                    else
                        Session["PageSearchId"] = Convert.ToInt32(Session["PageSearchId"]) + 1;
                }
                else
                {
                    if (SidSrch != "Y")
                        Session["PageId"] = Convert.ToInt32(Session["PageId"]) - 1;
                    else
                        Session["PageSearchId"] = Convert.ToInt32(Session["PageSearchId"]) - 1;
                }

                iMinLimit = iMinLimit + 1;

                if (SidSrch != "Y")
                {
                    Session["minLimit"] = iMinLimit;
                    Session["maxLimit"] = iMaxLimit;
                }
                else
                {
                    Session["iminLimit"] = iMinLimit;
                    Session["imaxLimit"] = iMaxLimit;
                }

                if (SidSrch != "Y")
                    GetSelection(true);
                else
                    searchSID();
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        protected void btnClearAll_Click(object sender, EventArgs e)
        {
            if (rblTrans.SelectedIndex >= 0 && rblSelection.SelectedIndex >= 0)
            {
                GetSelection(true);
            }
            else
            {
                Page.Response.Redirect(Page.Request.Url.ToString(), true);
            }
        }

        private void SetCheckUnCheck(bool IsCheckUnCheck)
        {
            DataGrid DtGrid;
           
            if (dgShipper.Visible)
                DtGrid = dgShipper;
            else
                DtGrid = dgIA;

            foreach (DataGridItem items in DtGrid.Items)
            {
                CheckBox chkcheck = (CheckBox)items.FindControl("chbSelect");
                chkcheck.Checked = IsCheckUnCheck;
            }
        }

        //EDI41000 column name
        private string SetParamName()
        {
            return "Processing_Outbound";
        }

        private void setPageNumber()
        {
            int PageId = Convert.ToInt32(Session["PageId"]);
            int RowsCount = Convert.ToInt32(Session["RowsCnt"] == null ? "0" : Session["RowsCnt"].ToString());
            if (RowsCount > 1)
            {
                int PageCount = ((RowsCount / 50) < 1 ? 1 : (int)Math.Ceiling((double)RowsCount / 50));
                string message = string.Format("Page {0} of {1}", PageId, PageCount);
                lblBottomRowCount.Text = message;
                lblTopRowCount.Text = message;
            }
            else
            {
                lblBottomRowCount.Text = "";
                lblTopRowCount.Text = "";
            }
        }

        [System.Web.Services.WebMethod]
        ///Call this function to set hidden field values.
        public static void SetValues()
        {
            HttpContext.Current.Session["IsRefresh"] = "1";
        }
    }
}