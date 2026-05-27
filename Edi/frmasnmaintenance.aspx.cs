using System;
using System.Text;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.IO;
using FrontOffice.Components;
using AMI.Parts;

namespace FrontOffice.Edi
{
    public partial class frmasnmaintenance : System.Web.UI.Page
    {
        MasterClass ObjMasterClass = new MasterClass();

        protected System.Data.SqlClient.SqlConnection conn;
        protected System.Data.SqlClient.SqlDataAdapter daHdr;
        protected System.Data.SqlClient.SqlDataAdapter daDtl;

        private DataSet ds;                                 // sam    
        SqlCommandBuilder cmdBuilder;                       // sam
        
        public string _tpId = "";                            // SAM NEW 12/22/2023
        ArrayList alDeletedLines = new ArrayList();         // SAM NEW 12/22/2023

        protected System.Data.SqlClient.SqlCommand sqlSelectCommand2;
        protected System.Data.SqlClient.SqlCommand sqlInsertCommand2;
        protected System.Data.SqlClient.SqlCommand sqlUpdateCommand2;
        protected System.Data.SqlClient.SqlCommand sqlDeleteCommand2;
        protected System.Data.SqlClient.SqlCommand sqlSelectCommand1;
        protected System.Data.SqlClient.SqlCommand sqlInsertCommand1;
        protected System.Data.SqlClient.SqlCommand sqlUpdateCommand1;
        protected System.Data.SqlClient.SqlCommand sqlDeleteCommand1;

        protected string AsnEntryValidation;

        private bool IsHistory
        {
            set
            {
                ViewState["IsHistory"] = value;
            }
            get
            {
                bool val = false;
                if (ViewState["IsHistory"] != null)
                    val = Convert.ToBoolean(ViewState["IsHistory"]);
                return val;
            }
        }

        private string hdr
        {
            get
            {
                return (IsHistory) ? "EDI10006" : "EDI10005";
            }
        }

        private string dtl
        {
            get
            {
                return (IsHistory) ? "EDI10011" : "EDI10010";
            }
        }


        protected void Page_Load(object sender, System.EventArgs e)
        {
            this.Form.Action = Request.RawUrl;
            // Vit.AddTabAttributes(new Object[] { btnAsn, btnShipTo, btnSerial });
            PremiumTrans.Attributes.Add("onclick", "PremChange()");
            ShipDate.Attributes.Add("onBlur", "onBlurDate(this,false)");
            //ShipTo.Attributes.Add("onchange", "javascript:document.all['Supplier'].value = this.value");
            //SetImport();
            // ShowHideTOC();
            SetValidationHdr();
            if (!IsPostBack)         // first time...when shipper # is clicked on Outbound Processing Screen
            {
                this.lkpShipperNum.LkSql = "Current: select * from EDI10005;" +
                    "History: SELECT TOP 100 Shipper_Num, Actual_Ship_Date, Invoice_Num, Ship_Date, Supplier, Bol_Num, Cust_Code, Cust_Name, Cust_Addr1, Cust_Addr2, Cust_City, " +
                    "Cust_State, Cust_Zip_Code, Ship_To, Cust_Ship_To_Name, Cust_Ship_To_Addr1, Cust_Ship_To_Addr2, Cust_Ship_To_City, Cust_Ship_To_State, " +
                    "Cust_Ship_To_Zip_Code, Carrier_Addr1, Carrier_Addr2, Ship_Via_Code, Ship_Via_Desc, Term_Code, Term_Desc, Mfg_Source, Asn_Destination, " +
                    "Asn_Mode, Source, Container_Weight, Total_Containers, Total_Gross_Weight, Sales_Tax, Freight, Handling, Setup_Charge, Sub_Total, Other, Total, " +
                    "Lines, Ship_Code, Total_Prim_Containers, Total_Sec_Containers, Bol_Msg_Cd, Asn_Flag, Asn_Supplier, Asn_Pickup, Asn_Deliver, " +
                    "Abbr_Plt_Name, Consignee_Code, Consigned_To, Delvr_Name, Delvr_Addr1, Delvr_Addr2, Delvr_Addr3, Consolidate, Aiag_Asn_Flag, Ship_Method, " +
                    "Ship_Method_Desc, Asn_Plant, Prt_Shipper, Prt_Bol, Prt_Invoice, Prt_Export_Paper, Send_Asn, Export_Paper, Premium_Trans, Window_Time, " +
                    "Depart_Time, Pool_Point, Dealer_Direct, Dealer_Order_Num, Dealer_Code, Carrier_Pro_Num, Broker_Carrier, Broker_Scac_Code, Trailer_Num, " +
                    "Airbill_Tracking_Num, Dock_Code, Line_Feed, Kanban, Plant_Code, Final_Dest, Mixed_Master_Serial_Num, Aetc_Num, Aetc_Code, Payment_Method, " +
                    "Order_Num, Delivery_Arrival_Date, Delivery_Arrival_Time, Ready_To_Send, Create_Trans_Set, File_Id " +
                    "FROM EDI10006";
                BindShipTo();

                if (Request.QueryString.Count > 0)       // QueryString contains the shipper # passed from O.B. Procssing
                {
                    string sn = Request.QueryString[0];
                    if (sn != null && sn.Trim().Length > 0)
                    {
                        this.ShipperNum.Text = sn.Trim();
                        ShipperNumChanged();                // read invoice hdr and set header fields
                    }
                }
            }
            else        // next postback is when we validate dropdown list for MfgSource, ShipTo....etc..
            {
                this.MfgSource.Text = Request[this.MfgSource.UniqueID];
                this.AsnMode.Text   = Request[this.AsnMode.UniqueID];
                this.AsnPickup.Text = Request[this.AsnPickup.UniqueID];
            }

            headerTitle.InnerHtml = "FrontOffice - <a href='../Home.aspx' class='lnkhover'>Home</a> > <a href='frmasnmaintenance.aspx' class='lnkhover'>EDI- ASN Maintenance</a> > ASN Maintenance";
            //lnkEDI.Attributes.Add("Style", "border-radius:5px;background-color:#0E469F;box-shadow:0 1px 2px 0 rgba(0, 0, 0, 0.7);font-weight:bold;font-size:13px;");
            //ulEDI.Attributes.Add("Style", "display:block;");
            //EDI.Attributes.Add("class", "arrow-up active");
            string returnURL = System.Configuration.ConfigurationSettings.AppSettings["asn"];
            HttpContext.Current.Session["returnURL"] = returnURL;
        }


        public void SetValidationHdr()
        {
            if (AsnEntryValidation == "N")
            {
                this.ShipTo.Visible              = false;
                this.txtShipTo.Visible           = true;
                this.rfvShipTo.ControlToValidate = "txtShipTo";
                this.rfvShipTo.InitialValue      = string.Empty;
                this.Supplier.ReadOnly           = false;
            }
        }

        public DataTable PartNumberTable
        {
            set { ViewState["PartNumberTable"] = value; }
            get { return (DataTable)ViewState["PartNumberTable"]; }
        }



        #region Web Form Designer generated code
        override protected void OnInit(EventArgs e)
        {
            // this.banner.TOCClick += new FrontOffice.UserControls.Banner.TOCClickHandler(this.banner_TOCClick);
            //
            // CODEGEN: This call is required by the ASP.NET Web Form Designer.
            //
            InitializeComponent();
            conn.ConnectionString = System.Configuration.ConfigurationSettings.AppSettings["cn.ConnectionString"];
            AsnEntryValidation = System.Configuration.ConfigurationSettings.AppSettings["AsnEntryValidation"];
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
            this.btnSave.Click += new System.Web.UI.ImageClickEventHandler(this.btnSave_Click);
            this.btnClear.Click += new System.Web.UI.ImageClickEventHandler(this.btnClear_Click);
            this.btnDelete.Click += new System.Web.UI.ImageClickEventHandler(this.btnDelete_Click);
            // this.btnImport.Click += new System.Web.UI.butImageClickEventHandler(this.btnImport_Click);

            this.dgDetail.ItemCreated += new System.Web.UI.WebControls.DataGridItemEventHandler(this.dgDetail_ItemCreated);
            this.dgDetail.PageIndexChanged += new System.Web.UI.WebControls.DataGridPageChangedEventHandler(this.dgDetail_PageIndexChanged);
            this.dgDetail.ItemDataBound += new System.Web.UI.WebControls.DataGridItemEventHandler(this.dgDetail_ItemDataBound);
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
                " security info=False;initial catalog=RMI";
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

        protected void ShipperNum_TextChanged(object sender, System.EventArgs e)
        {
            string sn = ShipperNum.Text;
            ClearForm();
            ShipperNum.Text = sn;

            if (lkpShipperNum.ReturnRow != null && lkpShipperNum.ReturnRow[0].ToString().Trim() == "History")
                this.IsHistory = true;
            else
                //netwin code
                if (array_store.Value != "")
                {
                    string[] ar = array_store.Value.Split('|');
                    if (lkpShipperNum.ReturnRow == null && ar[0].ToString().Trim() == "History")
                    {
                        this.IsHistory = true;

                    }
                }


            if (ShipperNum.Text != "" && Vit.IsNumber(ShipperNum.Text))
               // BindShipperNum(ShipperNum.Text);
                ShipperNumChanged(); 

            BolNum.Focus();
        }


        //---------------------------------------------------------------------

        private void ShipperNumChanged()
        {
            try
            {
                string sn = Vit.GetScalar("select Shipper_Num from EDI10005 where Shipper_Num = '" + ShipperNum.Text.Trim() + "'");
                if (sn != null && sn.Trim().Length > 0)
                {
                    this.IsHistory = false;
                    BindShipperNum(ShipperNum.Text.Trim());
                }
                else
                {
                    string asd = Vit.GetScalar("select Actual_Ship_Date from EDI10006 where Shipper_Num = '" + ShipperNum.Text.Trim() + "'");
                    if (asd != null && asd.Trim().Length > 0)
                    {
                        this.IsHistory = true;
                        BindShipperNum(ShipperNum.Text.Trim());
                    }
                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        private void BindShipperNum(string sn)
        {
            try
            {
                string sql = "select * from " + hdr + " where Shipper_Num = '" + sn + "'";
                DataTable dt = Vit.getTable(sql);
                if (dt.Rows.Count > 0)
                {
                    SetForm(dt);                    // set header fields on screen
                    BuildPartNumber();              // select part numbers from EDI40050
                }
                sql = "select * from " + dtl + " where Shipper_Num = '" + sn + "'";     // select Inv. Dtl recs.
                dt = Vit.getTable(sql);
                dt.PrimaryKey = new DataColumn[] { dt.Columns["Line_Num"] };
                Session["shipper"] = dt;
                BindDataGrid();
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }
        private void BindShipTo()
        {
            try
            {
                if (AsnEntryValidation == "Y")
                {
                    string SQL = @"SELECT Mfg_Plant FROM EDI40040";
                    ShipTo.DataSource = Vit.getTable(SQL);
                    ShipTo.DataTextField = "Mfg_Plant";
                    ShipTo.DataValueField = "Mfg_Plant";
                    ShipTo.DataBind();
                    if (ShipTo.Items.Count > 0)
                        ShipTo.Items.Insert(0, new ListItem("-Select One-", ""));
                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        private void SetForm(DataTable dt)
        {
            try
            {
                DataRow dr = dt.Rows[0];
                ShipperNum.Text = Vit.GetFieldValue(dr, "Shipper_Num");
                BolNum.Text = Vit.GetFieldValue(dr, "Bol_Num");
                string shipDate = Vit.GetFieldValue(dr, "Ship_Date");
                if (shipDate != "")
                {
                    DateTime dateTime = Convert.ToDateTime(shipDate);
                    ShipDate.Text = dateTime.ToString("MM/dd/yyyy");
                    ShipTime.Text = dateTime.ToString("HH:mm");
                }

                Supplier.Text = Vit.GetFieldValue(dr, "Asn_Supplier");            // sam Asn-Supplier

                // sam mods 9/21/2011 -----------------------------------------------------------
                string su = Supplier.Text.Trim();
                string st = Vit.GetFieldValue(dr, "Ship_To");
                if (su == "A253L")                                  // ford feblo                              
                    st = st + "L";
                if (su == "S277F")                                  // ford crown
                    st = st + "C";

                if (this.AsnEntryValidation == "N")
                    txtShipTo.Text = st;                 // Vit.GetFieldValue(dr, "Ship_To");
                else
                    SelectDropDown(ShipTo, st);             // Vit.GetFieldValue(dr, "Ship_To"));

                // sam end of mods ---------------------------------------------------------------------

                AsnMode.Text       = Vit.GetFieldValue(dr, "Asn_Mode");
                AsnPickup.Text     = Vit.GetFieldValue(dr, "Asn_Pickup");
                PaymentMethod.Text = Vit.GetFieldValue(dr, "Payment_Method");
                string premTrans   = Vit.GetFieldValue(dr, "Premium_Trans");

                if (premTrans == "Y")
                    PremiumTrans.Checked = true;

                AetcNum.Text            = Vit.GetFieldValue(dr, "Aetc_Num");
                AetcCode.Text           = Vit.GetFieldValue(dr, "Aetc_Code");
                AirbillTrackingNum.Text = Vit.GetFieldValue(dr, "Airbill_Tracking_Num");
                PoolPoint.Text          = Vit.GetFieldValue(dr, "Pool_Point");
                TotalGrossWeight.Text   = Vit.GetFieldValue(dr, "Total_Gross_Weight");
                ContainerWeight.Text    = Vit.GetFieldValue(dr, "Container_Weight");
                MfgSource.Text          = Vit.GetFieldValue(dr, "Mfg_Source");
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        private void SelectDropDown(DropDownList ddl, string val)
        {
            ddl.ClearSelection();
            foreach (ListItem li in ddl.Items)
            {
                if (li.Text.Trim() == val)
                {
                    li.Selected = true;
                    break;
                }
            }
           
            
        }
        private void ClearForm()
        {
            Vit.changeTextBoxes(tblMain, "Clear");
            ShipTo.ClearSelection();
            PremiumTrans.Checked = false;
            Session.Remove("shipper");
            ViewState.Remove("IsHistory");
            dgDetail.CurrentPageIndex = 0;
            PartNumberTable = null;
            BindDataGrid();
        }

        private void btnClear_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            ClearForm();
        }

        private void dgDetail_PageIndexChanged(object source, System.Web.UI.WebControls.DataGridPageChangedEventArgs e)
        {
            SaveDetailChanges();
            dgDetail.CurrentPageIndex = e.NewPageIndex;
            BindDataGrid();
        }

        private void BindDataGrid()
        {
            dgDetail.DataSource = GetDataGridTable();
            dgDetail.DataBind();
        }

        private void dgDetail_ItemCreated(object sender, System.Web.UI.WebControls.DataGridItemEventArgs e)
        {
            DataGridItem item = e.Item;
            ListItemType type = (ListItemType)item.ItemType;
            try
            {
                if (type == ListItemType.Pager)
                {
                    LinkButton btnCheckDelete = new LinkButton();
                    btnCheckDelete.ID = "btnCheckDelete";
                    btnCheckDelete.Text = "Delete";
                    btnCheckDelete.CausesValidation = false;
                    btnCheckDelete.Click += new System.EventHandler(btnCheckDelete_Click);
                    TableCell c1 = new TableCell();
                    c1.HorizontalAlign = HorizontalAlign.Center;
                    c1.Controls.Add(btnCheckDelete);

                    LinkButton btnNew = new LinkButton();
                    btnNew.ID = "btnNew";
                    btnNew.Text = "New";
                    btnNew.CausesValidation = false;
                    btnNew.Click += new System.EventHandler(btnNew_Click);
                    TableCell c2 = new TableCell();
                    c2.HorizontalAlign = HorizontalAlign.Center;
                    c2.Controls.Add(btnNew);

                    TableCell c3 = item.Cells[0];
                    c3.ColumnSpan = c3.ColumnSpan - 2;
                    c3.HorizontalAlign = HorizontalAlign.Right;

                    item.Cells.RemoveAt(0);
                    item.Cells.AddRange(new TableCell[] { c1, c2, c3 });
                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }


        //*************************************************************************
        private void btnNew_Click(object sender, System.EventArgs e)
        {
            try
            {
                SaveDetailChanges();
                AddDataGridRow();
                //dgDetail.CurrentPageIndex = GetLastPageIndex();
                BindDataGrid();
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        //*************************************************************************

        private void btnCheckDelete_Click(object sender, System.EventArgs e)
        {
            alDeletedLines.Clear();

            try
            {
                SaveDetailChanges();                            // writes datagrid rows to temp table and stores in Session["shipper"].
                DataTable dt = GetDataGridTable();              // gets datatable stored in Session["shipper"]
                bool delFlag = false;

                foreach (DataGridItem dgItem in dgDetail.Items)
                {
                    ListItemType itemType = dgItem.ItemType;
                    if (itemType.Equals(ListItemType.Item) || itemType.Equals(ListItemType.AlternatingItem))
                    {
                        CheckBox cb = (CheckBox)dgItem.Cells[0].FindControl("CheckDelete");
                        if (cb.Checked)
                        {
                            delFlag = true;
                            string ln = GetLineNo(dgItem);
                            DataRow dr = dt.Rows.Find(ln);
                            dt.Rows.Remove(dr);                 // remove row from temp table in Session

                            alDeletedLines.Add(ln);
                        }
                    }
                }

                Session["dellines"] = alDeletedLines;

                if (delFlag)
                {
                    RebuildLineNum(dt);                         // reorder detail line numbers
                    Session["shipper"] = dt;                    // save temp table back to Session["shipper"] after deleting line
                    int lastPageIndex = GetLastPageIndex();
                    if (dgDetail.CurrentPageIndex > lastPageIndex)
                    {
                        if (lastPageIndex == -1)
                            dgDetail.CurrentPageIndex = 0;
                        else
                            dgDetail.CurrentPageIndex = lastPageIndex;
                    }
                }
                BindDataGrid();                                 // bind temp table to datagrid
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        private string GetLineNo(DataGridItem dgItem)
        {
            Label l = (Label)dgItem.Cells[1].FindControl("LineNum");
            return l.Text;
        }

        private void RebuildLineNum(DataTable dt)
        {
            for (int i = 0; i < dt.Rows.Count; i++)
                dt.Rows[i]["Line_Num"] = i + 1;
        }


 //*************************************************************************
 
        private void AddDataGridRow()
        {
            DataTable dt = GetDataGridTable();

            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.NewRow();
                dr["Line_Num"] = Convert.ToInt32(dt.Rows[dt.Rows.Count - 1]["Line_Num"].ToString()) + 1;
                dt.Rows.Add(dr);
                Session["shipper"] = dt;
            }
            else                                // SAM NEW 6/17/2021 - ADDED entire 'Else' section because couldn't add a new line if creating new shipper.
            {
                DataRow dr = dt.NewRow();
                dr["Line_Num"] = 1;             
                dt.Rows.Add(dr);
                Session["shipper"] = dt;
            }
        }


        private DataTable GetDataGridTable()
        {
            DataTable dt;
            object o = Session["shipper"];
            if (o != null)
                dt = (DataTable)o;
            else
                dt = null;
            return dt;
        }

        private int GetLastPageIndex()
        {
            int rowCount = GetDataGridTable().Rows.Count;
            int pageSize = dgDetail.PageSize;
            int lastPageIndex = rowCount / pageSize;
            if (rowCount % pageSize == 0)
                lastPageIndex--;
            return lastPageIndex;
        }

        

      //================= Copy DataGrid rows to temp Datatable and save it in Session State ======================

        private void SaveDetailChanges()
        {
            try
            {
                DataTable dt = GetDataGridTable();
                foreach (DataGridItem dgItem in dgDetail.Items)
                {
                    ListItemType itemType = dgItem.ItemType;
                    if (itemType.Equals(ListItemType.Item) || itemType.Equals(ListItemType.AlternatingItem))
                    {
                        string  ln = GetLineNo(dgItem);
                        DataRow dr = dt.Rows.Find(ln);

                        dr["Shipper_Num"] = int.Parse(ShipperNum.Text.Trim());
                        dr["Line_Num"]    = GetControlNum(dgItem, 1, "LineNum");
                       
                        if (this.AsnEntryValidation == "N")
                            dr["Part_Number"] = GetControlStr(dgItem, 2, "txtPartNumber");
                        else
                            dr["Part_Number"] = GetControlStr(dgItem, 2, "PartNumber");

                        dr["Po_No"] = GetControlStr(dgItem, 3, "PoNo");
                        dr["Num_Prim_Containers"] = GetControlNum(dgItem, 4, "NumPrimContainers");
                        dr["Prim_Container_Code"] = GetControlStr(dgItem, 5, "PrimContainerCode");
                        dr["Prim_Container_Desc"] = GetControlStr(dgItem, 5, "PrimContainerCode"); // sam 3/20/12

                        dr["Num_Sec_Containers"] = GetControlNum(dgItem, 6, "NumSecContainers");
                        dr["Sec_Container_Code"] = GetControlStr(dgItem, 7, "SecContainerCode");
                        dr["Sec_Container_Desc"] = GetControlStr(dgItem, 7, "SecContainerCode");  // sam 3/20/12

                        dr["Qty_Shipped"]   = GetControlNum(dgItem, 8, "QtyShipped");
                        dr["Cum_Shipped"]   = GetControlNum(dgItem, 9, "CumShipped");
                        dr["Eng_Change"]    = GetControlStr(dgItem, 10, "EngChange");
                        dr["Unit_Price"]    = GetControlNum(dgItem, 11, "UnitPrice"); ;
                        dr["Uom"]           = GetControlStr(dgItem, 12, "Uom");
                        dr["Deviation_Num"] = GetControlStr(dgItem, 13, "ManifestNo");              // SAM NEW 06/15/2021 Manifest No for ICI Toyota (2/26/2024 chnged to "GetControlStr" instead of Num).
                    }
                }
                AcceptChanges(dt);
                Session["shipper"] = dt;
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        private object GetControlStr(DataGridItem item, int cellIndex, string field)
        {
            Control c = item.Cells[cellIndex].FindControl(field);
            object o = Convert.DBNull;
            if (c.GetType().Equals(typeof(Label)))
                o = ((Label)c).Text.Trim();
            else if (c.GetType().Equals(typeof(TextBox)))
                o = ((TextBox)c).Text.Trim();
            else if (c.GetType().Equals(typeof(DropDownList)) && ((DropDownList)c).SelectedIndex > 0)
                o = ((DropDownList)c).SelectedItem.Text.Trim();

            return o;
        }

        private object GetControlNum(DataGridItem item, int cellIndex, string field)
        {
            object o = GetControlStr(item, cellIndex, field);
            return (o.Equals("") || o.Equals(Convert.DBNull) || !Vit.IsNumber(o.ToString())) ? Convert.DBNull : (object)int.Parse(o.ToString());
        }

        private void AcceptChanges(DataTable dt)
        {
            if (dt.HasErrors)
            {
                foreach (DataRow errRow in dt.GetErrors())
                    errRow.RejectChanges();
            }
            dt.AcceptChanges();
        }

        private void dgDetail_ItemDataBound(object sender, System.Web.UI.WebControls.DataGridItemEventArgs e)
        {
            DataGridItem item = e.Item;
            ListItemType type = (ListItemType)item.ItemType;

            try
            {
                if (type == ListItemType.Item || type == ListItemType.AlternatingItem)
                {
                    SetLookup(item, "SecContainerCode");
                    SetLookup(item, "PrimContainerCode");
                    Lookup lkpQty = SetLookup(item, "QtyShipped");
                    Lookup lkpPo = SetLookup(item, "PoNo");
                    Lookup lkpEng = SetLookup(item, "EngChange");

                    //----------------------------
                    DropDownList ddl = (DropDownList)item.Cells[2].FindControl("PartNumber");
                    if (this.AsnEntryValidation == "N")
                    {
                        ddl.Visible = false;
                        TextBox txt = (TextBox)item.Cells[2].FindControl("txtPartNumber");
                        txt.Visible = true;
                    }
                    else
                    {
                        HtmlInputHidden hdn = (HtmlInputHidden)item.Cells[2].FindControl("hdnPartNumber");
                        ddl.DataBind();
                        SelectDropDown(ddl, hdn.Value.Trim());



                        string ship = (ShipTo.Items.Count > 0) ? ShipTo.SelectedItem.Text.Trim() : string.Empty;
                        string part = (ddl.Items.Count > 0) ? ddl.SelectedItem.Text.Trim() : string.Empty;

                        string where = string.Format(@" WHERE Mfg_Plant = \'{0}\' AND Part_Number = \'{1}\'", ship, part);
                        lkpEng.LkSql += where;

                        DateTime shipDateTime = ValidateDateTime(ShipDate.Text.Trim(), ShipTime.Text.Trim());
                        DateTime shipDate = new DateTime(shipDateTime.Year, shipDateTime.Month, shipDateTime.Day);
                        DateTime shipTime = new DateTime(1900, 1, 1, shipDateTime.Hour, shipDateTime.Minute, shipDateTime.Second);

                        where += string.Format(@" AND Ship_Date = CONVERT(DATETIME, \'{0}\', 102) AND TIME1 = CONVERT(DATETIME, \'{1}\', 102)", shipDate.ToString("MM/dd/yyyy"), shipTime.ToString("MM/dd/yyyy HH:mm"));


                        // SAM 4/5/2011 ------------------------------- MODS......

                        DataTable dtTime;               // Sam 4/5/2011
                        string asnSrc = "S";            // Sam 4/5/2011 default to 862

                        dtTime = Vit.GetDataRecords(string.Format(@"SELECT * FROM EDI40055 WHERE Mfg_Plant = '" + ship + "' AND Part_Number = '" + part + "' AND Ship_Date = CONVERT(DATETIME, \'{0}\', 102) AND TIME1 = CONVERT(DATETIME, \'{1}\', 102)", shipDate.ToString("MM/dd/yyyy"), shipTime.ToString("MM/dd/yyyy HH:mm")));
                        if (dtTime.Rows.Count > 0)
                            asnSrc = "S";               // SAM 4/5/2011 ASN data from 862
                        else
                        {
                            dtTime = Vit.GetDataRecords(string.Format(@"SELECT * FROM EDI850TM WHERE Mfg_Plant = '" + ship + "' AND Part_Number = '" + part + "' AND Ship_Date = CONVERT(DATETIME, \'{0}\', 102) AND TIME1 = CONVERT(DATETIME, \'{1}\', 102)", shipDate.ToString("MM/dd/yyyy"), shipTime.ToString("MM/dd/yyyy HH:mm")));
                            if (dtTime.Rows.Count > 0)
                                asnSrc = "P";           // SAM 4/5/2011 ASN data from 850
                        }

                        if (asnSrc == "P")          // if from PO file EDI850TM then set LkSql statements
                        {                           // otherwise statements are set in the source of design scrn
                            lkpQty.LkSql = "SELECT Ship_Quantity, Ship_Date FROM EDI850TM";  // Sam 4/5/2011
                            lkpPo.LkSql = "SELECT Po_No, Ship_Date FROM EDI850TM";          // SAM 4/5/2011
                        }

                        lkpQty.LkSql += where.Replace(":", "^");
                        lkpPo.LkSql += where.Replace(":", "^");

                        string qtys = "";
                        string ords = "";

                        DataTable dt55;             // Sam 4/5/2011
                        if (asnSrc == "S")          // Sam 4/5/2011
                            dt55 = Vit.GetDataRecords("SELECT Ship_Quantity, Order_No FROM EDI40055" + where.Replace("\\", ""));
                        else
                            dt55 = Vit.GetDataRecords("SELECT Ship_Quantity, Po_No FROM EDI850TM" + where.Replace("\\", ""));


                        foreach (DataRow dr55 in dt55.Rows)
                        {
                            if (qtys.Length != 0)
                                qtys += "|";
                            qtys += Vit.GetFieldValue(dr55, "Ship_Quantity");

                            if (ords.Length != 0)
                                ords += "|";

                            if (asnSrc == "S")                                 // Sam 4/5/2011 if from EDI40055
                                ords += Vit.GetFieldValue(dr55, "Order_No");
                            else
                                ords += Vit.GetFieldValue(dr55, "Po_No");      // Sam 4/5/2011 if from EDI850TM
                        }

                        // Sam 4/5/2011 - end of mods...........................................................       

                        TextBox qtyShipped = (TextBox)item.FindControl("QtyShipped");
                        qtyShipped.Attributes.Add("onchange", "OnChangeValidate(this, '" + qtys + "','Quantity Shipped Mismatch Occurred!')");

                        TextBox poNo = (TextBox)item.FindControl("PoNo");
                        poNo.Attributes.Add("onchange", "OnChangeValidate(this, '" + ords + "','Order Number Mismatch Occurred!')");

                        TextBox engChange = (TextBox)item.FindControl("EngChange");
                        engChange.Attributes.Add("onchange", "EngChange(this)");
                    }
                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }

        }


        private Lookup SetLookup(DataGridItem item, string cname)
        {
            TextBox textbox = (TextBox)item.FindControl(cname);
            Lookup lookup = (Lookup)item.FindControl("lkp" + cname);
            lookup.ControlId = textbox.ClientID;
            return lookup;
        }



        private void btnDelete_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            try
            {
                string sn = ShipperNum.Text;
                ClearForm();
                if (sn != "" && Vit.IsNumber(sn))
                {
                    DeleteDetail(sn);
                    DeleteHeader(sn);
                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }
        private void DeleteHeader(string sn)
        {
            string sql = "DELETE FROM " + hdr + " WHERE Shipper_Num = " + sn;
            Vit.UpdateDB(sql);
        }
        private void DeleteDetail(string sn)
        {
            string sql = "DELETE FROM " + dtl + " WHERE Shipper_Num = " + sn;
            Vit.UpdateDB(sql);
        }


        // ********************************** SAVE SHIPPER ******************************************      

        protected void btnSave_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            try
            {
                SaveDetailChanges();            // copy DataGrid rows to temp datatable and save in Session state.
                if (Page.IsValid)
                {
                    if (SaveHeader())
                        SaveDetail();           // deletes detail lines and rewrites back from datagrid.

                    ClearForm();
                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        //*********************************** SAVE HEADER *******************************************

        private bool SaveHeader()
        {
            try
            {
                string sn = ShipperNum.Text.Trim();
         
                ds = new DataSet();                         // instantiate new dataset
                DataTable dtInvHdr = new DataTable(hdr);    // create new datatable (EDI10005 or EDI10006)
                ds.Tables.Add(dtInvHdr);                    // add datatable to dataset

                SqlDataAdapter daShpHdr = new SqlDataAdapter("SELECT * FROM " + hdr + " WHERE Shipper_Num = '" + sn + "'", conn);
                cmdBuilder = new SqlCommandBuilder(daShpHdr);
                daShpHdr.Fill(ds, hdr);
                               

                DataRow dr;
                if (ds.Tables[hdr].Rows.Count > 0)
                    dr = ds.Tables[hdr].Rows[0];            // if row exists get it.
                else
                {
                    dr = ds.Tables[hdr].NewRow();
                    ds.Tables[hdr].Rows.Add(dr);            // else add new row.
                }

                dr["Shipper_Num"] = int.Parse(sn);
                dr["Invoice_Num"] = int.Parse(sn);
                dr["Bol_Num"] = int.Parse(BolNum.Text.Trim());
                dr["Ship_Date"] = ValidateDateTime(ShipDate.Text.Trim(), ShipTime.Text.Trim());


                // sam mods 9/21/2011 -------------------------------------------------
                string sup = Supplier.Text.Trim();
                string shp = "";

                if (this.AsnEntryValidation == "N")
                    shp = txtShipTo.Text.Trim();
                else
                    shp = ShipTo.SelectedItem.Text.Trim();

                if (sup == "A253L")                 // FORD FEBLO
                {
                    if (shp.Length > 5)
                        shp = shp.Substring(0, 5);           // remove suffix "L" if exists
                }
                if (sup == "S277F")                 // FORD CROWN
                {
                    if (shp.Length > 5)
                        shp = shp.Substring(0, 5);          // remove suffix "C" if exists
                }

                // sam end of mods ----------------------------------------------------

                if (this.AsnEntryValidation == "N")
                {
                    dr["Asn_Destination"] = shp;              // txtShipTo.Text.Trim();
                    dr["Ship_To"] = shp;              // txtShipTo.Text.Trim();
                }
                else
                {
                    dr["Asn_Destination"] = shp;              // ShipTo.SelectedItem.Text.Trim();
                    dr["Ship_To"] = shp;              // ShipTo.SelectedItem.Text.Trim();
                }

                dr["Supplier"]     = Supplier.Text.Trim();
                dr["Asn_Supplier"] = Supplier.Text.Trim();              // sam added new 8/6/2009
                dr["Asn_Mode"]     = AsnMode.Text.Trim();

                if (MfgSource.Text.Trim().Length > 12)                          // sam 3/16/2011 Source is
                    dr["Source"] = MfgSource.Text.Trim().Substring(0, 12);      // 12 char long while 
                else                                                            // while MfgSource is 15.
                    dr["Source"] = MfgSource.Text.Trim();                       // added to only take 12

                dr["Mfg_Source"]           = MfgSource.Text.Trim();             // sam added new 8/6/2009
                dr["Asn_Pickup"]           = AsnPickup.Text.Trim();
                dr["Payment_Method"]       = PaymentMethod.Text.Trim();
                dr["Premium_Trans"]        = (PremiumTrans.Checked) ? "Y" : "N";
                dr["Aetc_Num"]             = (PremiumTrans.Checked) ? AetcNum.Text.Trim() : string.Empty;
                dr["Aetc_Code"]            = (PremiumTrans.Checked) ? AetcCode.Text.Trim() : string.Empty;
                dr["Airbill_Tracking_Num"] = AirbillTrackingNum.Text.Trim();
                dr["Pool_Point"]           = PoolPoint.Text.Trim();
                dr["Total_Gross_Weight"]   = int.Parse(TotalGrossWeight.Text.Trim());
                dr["Container_Weight"]     = int.Parse(ContainerWeight.Text.Trim());

                if (!IsHistory)     // if NOT history
                {
                    if (dr["Ready_To_Send"] != null && dr["Ready_To_Send"].ToString().Trim() != "true")
                        dr["Ready_To_Send"] = "false";
                }



                // Sam 4/21/2011 - mods to get Tp_Id and add it to header table EDI10005/6 

                string shipTo  = txtShipTo.Text.Trim();     // SAM 11/12/2023
                string asnSupl = Supplier.Text.Trim();          // asn supplier
                string mfgSrc  = MfgSource.Text.Trim();         // mfg source
                string mSrc = "";                            // sam 4/21/2011 to check for Honda codes. 
                string sqll = "";
                string tpId = "";

                if (mfgSrc.Trim().Length > 4)
                    mSrc = mfgSrc.Substring(0, 4);   // sam 4/21/2011 to check for Honda codes.

                if (mfgSrc == "F159B" || mfgSrc == "04000" || mfgSrc == "BENTUSA" || mfgSrc == "BENTMEX" || mfgSrc == "MS158145")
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
                    if (mfgSrc == "88835" || mfgSrc == "88120" || mfgSrc == "88121" || mfgSrc == "88122" ||
                        mfgSrc == "17501" || mfgSrc == "14001" || mfgSrc == "14502")
                    {
                        sqll = @"SELECT Tp_Id FROM EDI80005 WHERE Asn_Supplier = '" + asnSupl + "' AND Mfg_Source = '" + mfgSrc + "'";
                        tpId = Vit.GetScalar(sqll);
                    }
                    else
                    {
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
                                {                    // L&W Engineering
                                    if (mfgSrc == "606645075" || mfgSrc == "801685900")
                                    {
                                        sqll = @"SELECT Tp_Id FROM EDI80005 WHERE Asn_Supplier = '" + asnSupl + "' AND Mfg_Source = '" + mfgSrc + "'";
                                        tpId = Vit.GetScalar(sqll);
                                    }
                                    else
                                    {
                                        if (mfgSrc == "005356878" || mfgSrc == "033575437" || mfgSrc == "036226483" || mfgSrc == "812563302" || mfgSrc == "812823415")
                                        {
                                            sqll = @"SELECT Tp_Id FROM EDI80005 WHERE Asn_Supplier = '" + asnSupl + "' AND Mfg_Source = '" + mfgSrc + "'";
                                            tpId = Vit.GetScalar(sqll);
                                        }
                                        else
                                        {               // MIDWAY
                                            if (mfgSrc == "144220613" || mfgSrc == "944401769" || mfgSrc == "614352086" || mfgSrc == "603229485" || mfgSrc == "076159925")     // sam new for MIDWAY 4/20/2016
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


                dr["Tp_Id"] = tpId;

                // SAM - End of Tp_Id mods. ===========================================================


                daShpHdr.Update(ds, hdr);

            }
            catch (Exception e)
            {
                ObjMasterClass.WriteLogToFile(e);
                string m = e.Message;
                return false;
            }
            return true;
        }





        //****************************************** SAVE DETAIL *******************************************

        private void SaveDetail()
        {
            int sn = int.Parse(ShipperNum.Text.Trim());

            DataTable dthead = Vit.GetDataRecords("SELECT * FROM " + hdr + " WHERE Shipper_Num = " + sn);
            if (dthead != null && dthead.Rows.Count > 0)
                _tpId = Vit.GetFieldValue(dthead.Rows[0], "Tp_Id");


            object asd = null;

            if (IsHistory)
            {
                DataTable asdTable = Vit.getTable("SELECT Actual_Ship_Date FROM " + hdr + " WHERE Shipper_Num = " + sn);
                if (asdTable != null && asdTable.Rows.Count > 0)
                    asd = asdTable.Rows[0]["Actual_Ship_Date"];
                else
                    return;
            }


            DeleteDetail(ShipperNum.Text.Trim());       // delete detail records from invoice detail file
            DataTable dt = GetDataGridTable();          // get detail lines from screens data grid
            if (dt != null)
            {          
                try
                {
                    string actShipDate = "";
                    string paramActShipDate = "";

                    if (IsHistory)
                    {
                        actShipDate = "Actual_Ship_Date, ";
                        paramActShipDate = "@Actual_Ship_Date, ";
                    }


                    DataTable dtInvDtl = new DataTable(dtl);    // create new datatable (EDI10010 or EDI10011)
                    ds.Tables.Add(dtInvDtl);                    // add datatable to dataset

                    SqlDataAdapter daShpDtl = new SqlDataAdapter("SELECT * FROM " + dtl + " WHERE Shipper_Num = '" + sn + "'", conn);
                    cmdBuilder = new SqlCommandBuilder(daShpDtl);
                    daShpDtl.Fill(ds, dtl);
                    
                    SqlCommand command = new SqlCommand();
                                        
                    int i = 0;
                    foreach (DataRow dr in dt.Rows)      // loop thru detail rows from DataGrid
                    {
                        if (!RowIsEmpty(dr))             // if DataGrid rows exist then update them
                        {
                            i++;

                            DataRow drShpDtl;
                          
                            drShpDtl = ds.Tables[dtl].NewRow();         // create a new row from detail (EDI10010 or EDI10011)
                            ds.Tables[dtl].Rows.Add(drShpDtl);          // add new row to inv. detail table
                           
                            if (IsHistory)
                                drShpDtl["Actual_Ship_Date"] = asd;

                            drShpDtl["Shipper_Num"]           = dr["Shipper_Num"];
                            drShpDtl["Line_Num"]              = i;
                            drShpDtl["Item_Code"]             = dr["Item_Code"];
                            drShpDtl["Po_No"]                 = dr["Po_No"];
                            drShpDtl["Part_Number"]           = dr["Part_Number"];
                            drShpDtl["Part_Desc"]             = dr["Part_Desc"];
                            drShpDtl["Cum_Shipped"]           = dr["Cum_Shipped"];
                            drShpDtl["Gross_Weight"]          = dr["Gross_Weight"];

                            drShpDtl["Qty_Shipped"]           = dr["Qty_Shipped"];
                            drShpDtl["Unit_Price"]            = dr["Unit_Price"];
                            drShpDtl["Extension"]             = dr["Extension"];
                                                  
                            drShpDtl["Num_Prim_Containers"]   = dr["Num_Prim_Containers"];
                            drShpDtl["Prim_Container_Code"]   = dr["Prim_Container_Code"];
                            drShpDtl["Prim_Container_Desc"]   = dr["Prim_Container_Desc"];
                            drShpDtl["Prim_Container_Weight"] = dr["Prim_Container_Weight"];
                            drShpDtl["Num_Sec_Containers"]    = dr["Num_Sec_Containers"];
                            drShpDtl["Sec_Container_Code"]    = dr["Sec_Container_Code"];
                            drShpDtl["Sec_Container_Desc"]    = dr["Sec_Container_Desc"];
                            drShpDtl["Sec_Container_Weight"]  = dr["Sec_Container_Weight"];

                            drShpDtl["Uom"]                   = dr["Uom"];
                            drShpDtl["Unit_Cost"]             = dr["Unit_Cost"];
                            drShpDtl["Salesman_Comm"]         = dr["Salesman_Comm"];
                            drShpDtl["Sales_Rep"]             = dr["Sales_Rep"];
                            drShpDtl["Heat_Number"]           = dr["Heat_Number"];
                            drShpDtl["Lot_Number"]            = dr["Lot_Number"];
                            drShpDtl["Warehouse_Code"]        = dr["Warehouse_Code"];

                            drShpDtl["Deviation_Num"]         = dr["Deviation_Num"];                // SAM NEW 11/2023 added 
                            
                            drShpDtl["Invoice_Num"]           = dr["Invoice_Num"];
                            drShpDtl["Loose_Container"]       = dr["Loose_Container"];
                            drShpDtl["Handling_Charge"]       = dr["Handling_Charge"];
                            drShpDtl["Setup_Charge"]          = dr["Setup_Charge"];
                            drShpDtl["Job_Code"]              = dr["Job_Code"];
                            drShpDtl["Model_Year"]            = dr["Model_Year"];
                            drShpDtl["Eng_Change"]            = dr["Eng_Change"];

                            drShpDtl["Misc_Charges"]          = dr["Misc_Charges"];
                            drShpDtl["Clause_No1"]            = dr["Clause_No1"];
                            drShpDtl["Charge_Amt1"]           = dr["Charge_Amt1"];
                            drShpDtl["Clause_No2"]            = dr["Clause_No2"];
                            drShpDtl["Charge_Amt2"]           = dr["Charge_Amt2"];
                            drShpDtl["Clause_No3"]            = dr["Clause_No3"];
                            drShpDtl["Charge_Amt3"]           = dr["Charge_Amt3"];


                            drShpDtl["Ipp_Reason_Cd1"]         = dr["Ipp_Reason_Cd1"];
                            drShpDtl["Ipp_Tag_No1"]            = dr["Ipp_Tag_No1"];
                            drShpDtl["Ipp_Reason_Cd2"]         = dr["Ipp_Reason_Cd2"];
                            drShpDtl["Ipp_Tag_No2"]            = dr["Ipp_Tag_No2"];

                            drShpDtl["Pallet_Fixed_Asset_Tag"] = dr["Pallet_Fixed_Asset_Tag"];      // SAM 11/10/2023 correct new detail fields. Was causing error and detail line was not
                            drShpDtl["Cntnr_Fixed_Asset_Tag"]  = dr["Cntnr_Fixed_Asset_Tag"];       //      added back and was missing after saving changes.
                            drShpDtl["Pallet_Serial_No"]       = dr["Pallet_Serial_No"];
                            drShpDtl["Cntr_Serial_No"]         = dr["Cntr_Serial_No"];

                            drShpDtl["Sellers_Lot_No"]         = dr["Sellers_Lot_No"];
                            drShpDtl["Valid_Part_Number"]      = dr["Valid_Part_Number"];
                            drShpDtl["Valid_Qty_Shipped"]      = dr["Valid_Qty_Shipped"];
                            drShpDtl["Valid_Eng_Change"]       = dr["Valid_Eng_Change"];
                            drShpDtl["Valid_Batch_No"]         = dr["Valid_Batch_No"];

                            daShpDtl.Update(ds, dtl);
                                                     
                                                        
                        }
                    }

                    UpdateOsiHdrDtl(dtInvDtl, ds, sn);      // SAM NEW 12/20/2023
                }
                catch (Exception e)
                {
                    ObjMasterClass.WriteLogToFile(e);
                    string m = e.Message;
                }
                
            }
        }



      //===========================================================================================================
        
        private void UpdateOsiHdrDtl(DataTable dtInvDtl, DataSet dset, int sn)
        {
            string sql = "";
            int shpqty1     = 0;
            int totshpQty   = 0;
            decimal uprice1 = 0;
            decimal exten1  = 0;
            decimal totExt  = 0;
            decimal hdrTot  = 0;

            int primCnts    = 0;
            int totprimc    = 0;
            int secnCnts    = 0;
            int totsecc     = 0;
            int hdrtotpc    = 0;        // total prim cntrs for header OSI20080
            int hdrtotsc    = 0;        // total secn cntrs for header
            int lines       = 0;
            int ln = 0;

            string sid = sn.ToString();
            bool status = false;

            DataTable dtOSI = Vit.GetDataRecords(string.Format(@"SELECT * FROM OSI20081 WHERE INVCNMBR = '" + sn + "'"));

            if (dtOSI.Rows.Count > 0)
            {

                lines = dtOSI.Rows.Count;       // dtInvDtl.Rows.Count;      // to update header table OSI20080

                string dev_num   = "";
                string prev_devn = "";
                string up        = "";


                foreach (DataRow drDtl in dtInvDtl.Rows)            // EDI10010 or EDI10011
                {
                    dev_num = drDtl["Deviation_Num"].ToString();

                    if (_tpId == "HONDA" || _tpId == "TOYOTA" || _tpId == "HYUNDAI")
                    {
                        DataRow[] dr = dtOSI.Select("Manifest_No = '" + dev_num + "'");     // get OSI20081 row with manifest no.
                        up = Vit.GetFieldValue(dr[0], "Unit_Price");                        // get the unit price from row.
                        uprice1 = decimal.Parse(up);

                        if ((dev_num != prev_devn) && prev_devn.Trim().Length > 0)          // when dev_num changes in EDI10010/11 we reset totals.
                        {                                                        
                            totExt   = 0;
                            totprimc = 0;
                            totsecc  = 0;
                            totshpQty = 0;
                        }
                    }
                    else
                    {
                        ln = int.Parse(drDtl["Line_Num"].ToString());
                        ln = (ln * 10);
                        string lin = ln.ToString();
                        
                        DataRow[] dr = dtOSI.Select("LineNumber = '" + ln + "'");       // select OSI20081 detail row by Line number from EDI10010 or 11.
                        up = Vit.GetFieldValue(dr[0], "Unit_Price");
                        uprice1 = decimal.Parse(up);
                    }

                                            

                    shpqty1 = int.Parse(drDtl["Qty_Shipped"].ToString());
                    exten1 = (shpqty1 * uprice1);

                    totshpQty += shpqty1;                       
                    totExt += exten1;                   // OSI20081 line total              // to update header table OSI20080
                    hdrTot += exten1;                   // OSI20080 header total

                    int cumshpd   = int.Parse(drDtl["Cum_Shipped"].ToString());
                    string pcntCd = drDtl["Prim_Container_Code"].ToString();
                    string scntCd = drDtl["Sec_Container_Code"].ToString();

                    if (drDtl["Num_Prim_Containers"].ToString() != null && drDtl["Num_Prim_Containers"].ToString().Length > 0)
                        primCnts = int.Parse(drDtl["Num_Prim_Containers"].ToString());
                    else
                        primCnts = 0;
                    
                    if (drDtl["Num_Sec_Containers"].ToString() != null && drDtl["Num_Sec_Containers"].ToString().Length > 0)
                        secnCnts = int.Parse(drDtl["Num_Sec_Containers"].ToString());
                    else
                        secnCnts = 0;

                    totprimc += primCnts;
                    totsecc  += secnCnts;

                    hdrtotpc += primCnts;
                    hdrtotsc += secnCnts;

                    prev_devn = dev_num;

              //    sql = string.Format(@"UPDATE OSI20081 SET Ship_Quantity = {0}, Cum_Shp = {1}, Number_of_Primary = {2}, Primary_Package_Type = '{3}', Number_of_Secondary = {4}, Secondary_Package_Type = '{5}', Extension_Ami = {6} WHERE INVCNMBR = '{7}' AND Manifest_No = '{8}'", new object[] { shpqty1, cumshpd, primCnts, pcntCd, secnCnts, scntCd, exten1, sid, prev_devn });

                    if (_tpId == "HONDA" || _tpId == "TOYOTA" || _tpId == "HYUNDAI")
                        sql = string.Format(@"UPDATE OSI20081 SET Ship_Quantity = {0}, Number_of_Primary = {1}, Number_of_Secondary = {2}, Extension_Ami = {3} WHERE INVCNMBR = '{4}' AND Manifest_No = '{5}'", new object[] { totshpQty, totprimc, totsecc, totExt, sid, prev_devn });
                    else
                        sql = string.Format(@"UPDATE OSI20081 SET Ship_Quantity = {0}, Number_of_Primary = {1}, Number_of_Secondary = {2}, Extension_Ami = {3} WHERE INVCNMBR = '{4}' AND LineNumber = '{5}'", new object[] { totshpQty, totprimc, totsecc, totExt, sid, ln });
                                        
                    status = Vit.UpdateDB(sql);
                
                }

              
                if (status)             // if OSI20081 detail is updated then update header OSI20080
                {
                    sql = "UPDATE OSI20080 SET SUBTOTAL = " + hdrTot + ", TOTAL = " + hdrTot + ", Number_of_Primary = " + hdrtotpc + ", Number_of_Secondary = " + hdrtotsc + ", Number_Of_Lines = " + lines + " WHERE INVCNMBR = '" + sn + "'";
                    status = Vit.UpdateDB(sql);
                                       
                }
            
            }
        }



        //private void RemoveDeletedLines(string sn)
        //{
        //    int ln = 0;
        //    string lin = "";

        //    for (int i = 0; i < alDeletedLines.Count; i++)
        //    {
        //        lin = alDeletedLines[i].ToString().Trim();
        //        ln = int.Parse(lin);
        //        ln = (ln * 10);

        //        string sql = "DELETE FROM OSI20081 WHERE (INVCNMBR = '" + sn + "' AND LineNumber = '" + ln + "')";
        //        Vit.UpdateDB(sql);
                                                           
        //    }


        //    lines = dtInvDtl.Rows.Count;                                            // to update header table OSI20080

        //    object o = Session["delLines"];
        //    if (o != null)
        //        alDeletedLines = (ArrayList)o;

        //    if (alDeletedLines.Count > 0)
        //        RemoveDeletedLines(sid);

        //    foreach (DataRow drDtl in dtInvDtl.Rows)
        //    {                      
        //        int ln = int.Parse(drDtl["Line_Num"].ToString());
        //        ln = (ln * 10);
        //        string lin = ln.ToString();

        //        DataRow[] dr = dtOSI.Select("LineNumber = '" + ln + "'");
        //        string up = Vit.GetFieldValue(dr[0], "Unit_Price");
        //        uprice1 = decimal.Parse(up);

        //        shpqty1 = int.Parse(drDtl["Qty_Shipped"].ToString());
        //        exten1 = (shpqty1 * uprice1);

        //        totExt += exten1;                                                   // to update header table OSI20080

        //        int cumshpd = int.Parse(drDtl["Cum_Shipped"].ToString());
        //        string pcntCd = drDtl["Prim_Container_Code"].ToString();
        //        string scntCd = drDtl["Sec_Container_Code"].ToString();

        //        primCnts = int.Parse(drDtl["Num_Prim_Containers"].ToString());
        //        secnCnts = int.Parse(drDtl["Num_Sec_Containers"].ToString());
        //        totprimc += primCnts;
        //        totsecc += secnCnts;
   

        //}



        //-----------------------------------------------------------------------------------------------

        private bool RowIsEmpty(DataRow dr)
        {
            string[] fields = new string[] { "Part_Number", "Po_No", "Num_Prim_Containers", "Prim_Container_Code", "Num_Sec_Containers", "Sec_Container_Code", "Qty_Shipped", "Cum_Shipped", "Eng_Change", "Unit_Price", "Uom", "Deviation_Num" };    // SAM 6/15/2021 for ICI Toyota Manifest_No
            foreach (string s in fields)
            {
                if (!dr[s].Equals(null) && !dr[s].Equals(Convert.DBNull) && !dr[s].ToString().Trim().Equals(""))
                    return false;
            }
            return true;
        }

        protected void ShipTo_SelectedIndexChanged(object sender, System.EventArgs e)
        {
            BuildPartNumber();
            string sn = ShipperNum.Text.Trim();
            if (sn != "" && Vit.IsNumber(sn))
            {
                SaveDetailChanges();
                BindDataGrid();
            }
        }

        private void BuildPartNumber()
        {
            if (this.AsnEntryValidation == "N")
                return;

            if (ShipTo.SelectedIndex > 0)
            {
                string st = ShipTo.SelectedItem.Text.Trim();

                PartNumberTable = Vit.GetDataRecords("SELECT LTRIM(RTRIM(Part_Number)) AS Part_Number, LTRIM(RTRIM(Part_Number)) + '|' + LTRIM(RTRIM(Eng_Change)) AS Part_Eng from EDI40050 where Mfg_Plant = '" + st + "'");
                PartNumberTable.Rows.InsertAt(PartNumberTable.NewRow(), 0);

                string sc = Vit.GetScalar(@"SELECT Supplier_Code FROM EDI40040 WHERE Mfg_Plant = '" + st + "'");
                if (sc != null)
                    Supplier.Text = sc.Trim();
                else
                    Supplier.Text = "";
            }
            else
            {
                PartNumberTable = null;
                Supplier.Text = "";
            }
        }

        //****************************************** IMPORT SHIPPERS ****************************************

        protected void btnImport_Click(object sender, EventArgs e)
        {
            try
            {
                DataRow[] hdrRows = GetXmlHdrRows();
                if (hdrRows != null && hdrRows.Length > 0)
                {
                    ArrayList alNew = GetNewShippers(hdrRows);

                    string filterDtl = BuildCond(alNew, "OR", "Shipper_Num", "=");
                    DataRow[] dtlRows = GetXmlRows("Dtl.xml", filterDtl);

                    UpdateProcessing(hdrRows, daHdr, "EDI10005");
                    if (dtlRows != null && dtlRows.Length > 0)
                        UpdateProcessing(dtlRows, daDtl, "EDI10010");

                    UpdateReturnable(hdrRows, dtlRows);
                    UpdateSerial(hdrRows, dtlRows);
                }
                SetImport();
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        private void SetImport()
        {
            string integrated = System.Configuration.ConfigurationSettings.AppSettings["Integrated"];
            if (integrated == "Y")
            {
                btnImport.Visible = true;
                int count = CountShippers();
                LabelCount.Text = string.Format(" {0} new shipper(s) ", count);
                if (count > 0)
                    btnImport.Enabled = true;
            }
        }

        private int CountShippers()
        {
            DataRow[] hdrRows = GetXmlHdrRows();
            if (hdrRows != null && hdrRows.Length > 0)
                return GetNewShippers(hdrRows).Count;
            return 0;
        }


        //******************************************************************************
        private ArrayList GetCurrentShippers()
        {
            return Vit.getArrayList("SELECT EDI10005.Shipper_Num FROM EDI10005 " +
                                    "UNION SELECT EDI10006.Shipper_Num FROM EDI10006");
        }

        private string BuildCond(ArrayList al, string signCol, string col, string signVal)
        {
            StringBuilder where = new StringBuilder();
            foreach (string val in al)
            {
                if (where.ToString().Trim() == "")
                    where.Append(string.Format(" {0} {1} '{2}'", col, signVal, val));
                else
                    where.Append(string.Format(" {0} {1} {2} '{3}'", signCol, col, signVal, val));
            }
            return where.ToString().Trim();
        }

        private DataRow[] GetXmlHdrRows()
        {
            ArrayList alCur = GetCurrentShippers();
            string filterHdr = BuildCond(alCur, "AND", "Shipper_Num", "<>");
            return GetXmlRows("Hdr.xml", filterHdr);
        }

        private DataRow[] GetXmlRows(string fileName, string filter)
        {
            string path = string.Format("{0}/Integrated/In/{1}", Server.MapPath(Request.ApplicationPath), fileName);
            if (File.Exists(path))
            {
                DataSet ds = new DataSet();
                ds.ReadXml(path);
                if (ds.Tables.Count > 0)
                    return ds.Tables[0].Select(filter);
            }
            return null;
        }

        private ArrayList GetNewShippers(DataRow[] rows)
        {
            ArrayList al = new ArrayList();
            foreach (DataRow dr in rows)
            {
                string s = Vit.GetFieldValue(dr, "Shipper_Num");
                if (al.IndexOf(s) < 0)
                    al.Add(s);
            }
            return al;
        }


        //*********************************************************************************************

        private void UpdateProcessing(DataRow[] rows, SqlDataAdapter da, string tname)
        {
            try
            {
                DataTable toTable = new DataTable(tname);
                da.SelectCommand.Parameters["@Shipper_Num"].Value = Convert.ToDecimal(Vit.GetFieldValue(rows[0], "Shipper_Num"));
                da.Fill(toTable);
                foreach (DataRow fromRow in rows)
                {
                    DataRow toRow = toTable.NewRow();
                    foreach (DataColumn toCol in toRow.Table.Columns)
                    {
                        if (toCol.ColumnName.TrimEnd() == "Ship_To")
                            SetValue(fromRow, "Asn_Destination", toRow, toCol.ColumnName);
                        else
                            SetValue(fromRow, toRow, toCol.ColumnName);
                    }

                    toTable.Rows.Add(toRow);
                }
                UpdateTable(da, toTable);
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }


        private void SetValue(DataRow fromRow, DataRow toRow, string name)
        {
            SetValue(fromRow, name, toRow, name);
        }


        private void SetValue(DataRow fromRow, string fname, DataRow toRow, string tname)
        {
            if (toRow.Table.Columns.Contains(tname))
            {
                Object o = Convert.DBNull;
                if (fromRow.Table.Columns.Contains(fname))
                {
                    Type type = toRow.Table.Columns[tname].DataType;
                    string val = Vit.GetFieldValue(fromRow, fname);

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
        }

        private void SetValue(string val, DataRow toRow, string tname)
        {
            if (toRow.Table.Columns.Contains(tname))
            {
                Object o = Convert.DBNull;

                Type type = toRow.Table.Columns[tname].DataType;
                if (type == typeof(string))
                    o = val;
                if (type == typeof(int) && val != "")
                    o = Convert.ToInt32(val);
                if (type == typeof(decimal) && val != "")
                    o = Convert.ToDecimal(val);

                toRow[tname] = o;
            }
        }

        private string RemovePrefix(string s, string prefix)
        {
            if (s.Length > prefix.Length && s.Substring(0, prefix.Length) == prefix)
                s = s.Substring(prefix.Length);
            return s;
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

        private void UpdateReturnable(DataRow[] hdrRows, DataRow[] dtlRows)
        {
            ArrayList alPlant = new ArrayList();
            ArrayList alPart = new ArrayList();
            ArrayList alRtrn = new ArrayList();

            try
            {
                foreach (DataRow drHdr in hdrRows)
                {
                    string inv = Vit.GetFieldValue(drHdr, "Shipper_Num");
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
            catch (Exception ex)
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
                                    string where = @" WHERE Invoice_Num = " + inv + @" AND Part_Number = '" + part + @"' AND Serial_Num = " + sn;
                                    string s = Vit.GetScalar("SELECT * FROM EDI20120" + where);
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
            catch (Exception ex)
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


        protected void PartNumber_SelectedIndexChanged(object sender, EventArgs e)
        {
            SaveDetailChanges();
            dgDetail.CurrentPageIndex = GetLastPageIndex();
            BindDataGrid();
        }

        private DateTime ValidateDateTime(string d, string t)
        {
            if (d.Length > 0 && t.Length > 0)
            {
                string month = string.Empty;
                string day = string.Empty;
                string year = string.Empty;
                string hour = string.Empty;
                string min = string.Empty;

                string[] sd = d.Split('/');
                string[] st = t.Replace(".", ":").Split(':');

                if (sd.Length > 0)
                    month = sd[0].Trim();

                if (sd.Length > 1)
                    day = sd[1].Trim();

                if (sd.Length > 2)
                    year = sd[2].Trim();

                if (st.Length > 0)
                {
                    hour = st[0].Trim();
                    if (hour.Length > 2)
                        hour = hour.Substring(0, 2);
                }

                if (st.Length > 1)
                    min = st[1].Trim();
                else if (st.Length > 0 && st[0].Trim().Length > 2)
                {
                    min = st[0].Trim().Substring(2);
                    if (min.Length > 2)
                        min = min.Substring(0, 2);
                }

                while (min.Length < 2)
                    min += "0";

                if (Vit.IsNumber(month) && Vit.IsNumber(day) && Vit.IsNumber(year) && Vit.IsNumber(hour) && Vit.IsNumber(min) && year.Length == 4)
                {
                    int M = int.Parse(month);
                    int D = int.Parse(day);
                    int y = int.Parse(year);
                    int h = int.Parse(hour);
                    int m = int.Parse(min);

                    if (M < 13 && M > 0 && D < 32 && D > 0 && h < 24 && h > -1 && m < 60 && m > -1)
                    {
                        try
                        {
                            return new DateTime(y, M, D, h, m, 0);
                        }
                        catch (Exception ex)
                        {
                            ObjMasterClass.WriteLogToFile(ex);
                        }
                    }
                }
            }
            return DateTime.MinValue;
        }


      
}
}