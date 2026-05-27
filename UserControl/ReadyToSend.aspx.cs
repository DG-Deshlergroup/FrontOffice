using System;
using System.Collections;
using System.Globalization;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using FrontOffice.Components;
using FrontOffice.Edi.Components;
using System.Text;
 
namespace FrontOffice.UserControl
{

    public partial class ReadyToSend : System.Web.UI.Page
    {
        protected DataTable hdrTable;
        protected DataTable dtlTable;
       
        protected System.Data.SqlClient.SqlConnection conn;

        protected System.Data.SqlClient.SqlDataAdapter daEDI10005;
        protected System.Data.SqlClient.SqlDataAdapter daEDI10010;
        protected System.Data.SqlClient.SqlDataAdapter daEDI10006;
        protected System.Data.SqlClient.SqlDataAdapter daEDI10011;

        protected System.Data.SqlClient.SqlDataAdapter daEDI10020;
        protected System.Data.SqlClient.SqlDataAdapter daEDI10025;
        protected System.Data.SqlClient.SqlDataAdapter daEDI10030;
        protected System.Data.SqlClient.SqlDataAdapter daEDI10035;

        protected System.Data.SqlClient.SqlCommand sqlSelectCommand1;
        protected System.Data.SqlClient.SqlCommand sqlInsertCommand1;
        protected System.Data.SqlClient.SqlCommand sqlUpdateCommand1;
        protected System.Data.SqlClient.SqlCommand sqlDeleteCommand1;

        protected System.Data.SqlClient.SqlCommand sqlSelectCommand2;
        protected System.Data.SqlClient.SqlCommand sqlInsertCommand2;
        protected System.Data.SqlClient.SqlCommand sqlUpdateCommand2;
        protected System.Data.SqlClient.SqlCommand sqlDeleteCommand2;

        protected System.Data.SqlClient.SqlCommand sqlSelectCommand3;
        protected System.Data.SqlClient.SqlCommand sqlInsertCommand3;
        protected System.Data.SqlClient.SqlCommand sqlUpdateCommand3;
        protected System.Data.SqlClient.SqlCommand sqlDeleteCommand3;

        protected System.Data.SqlClient.SqlCommand sqlSelectCommand4;
        protected System.Data.SqlClient.SqlCommand sqlInsertCommand4;
        protected System.Data.SqlClient.SqlCommand sqlUpdateCommand4;
        protected System.Data.SqlClient.SqlCommand sqlDeleteCommand4;

        protected FrontOffice.Edi.dsEdiComm dsEdiComm1;

        public ArrayList columnList = new ArrayList();
        SqlCommandBuilder cmdBuilder;              // sam

        string invalidFlag = "";                   // sam - flag to verify if ASN data is validated	
        string purpCd = "";
        string servPlt = "";                       // sam 9/19/2012 to check if FORD plant is service.
        string tset = "";                       // sam 2/22/2013
        protected string dimSli;

        DropDownList ddls = new DropDownList();

        private string ShipperNum
        {
            get { return lblShipperNum.Text; }
            set
            {
                if (value != null)
                    lblShipperNum.Text = value.Trim();
                else
                    lblShipperNum.Text = "";
            }
        }

        private string HdrName
        {
            get
            {
                object o = ViewState["_HdrName"];
                return (o != null) ? o.ToString().Trim() : "";
            }
            set
            {
                if (value != null)
                    ViewState["_HdrName"] = value.Trim();
                else
                    ViewState["_HdrName"] = "";
            }
        }

        private string DtlName
        {
            // get{return (HdrName == "EDI10005")?"EDI10010":"EDI10011";}

            get
            {
                if (HdrName == "EDI10005")
                    return "EDI10010";
                else if (HdrName == "EDI10006")
                    return "EDI10011";
                else if (HdrName == "EDI10020")
                    return "EDI10025";
                else
                    return "EDI10035";
            }
        }


        private string MfgSource
        {
            get
            {
                object o = ViewState["_MfgSource"];
                return (o != null) ? o.ToString().Trim() : "";
            }
            set
            {
                if (value != null)
                    ViewState["_MfgSource"] = value.Trim();
                else
                    ViewState["_MfgSource"] = "";
            }
        }


        private string MfgPlant
        {
            get
            {
                object o = ViewState["_MfgPlant"];
                return (o != null) ? o.ToString().Trim() : "";
            }
            set
            {
                if (value != null)
                    ViewState["_MfgPlant"] = value.Trim();
                else
                    ViewState["_MfgPlant"] = "";
            }
        }

        private string AsnSupplier
        {
            get
            {
                object o = ViewState["_AsnSupplier"];
                return (o != null) ? o.ToString().Trim() : "";
            }
            set
            {
                if (value != null)
                    ViewState["_AsnSupplier"] = value.Trim();
                else
                    ViewState["_AsnSupplier"] = "";
            }
        }

        private string PlantCd
        {
            get
            {
                object o = ViewState["_PlantCd"];
                return (o != null) ? o.ToString().Trim() : "";
            }
            set
            {
                if (value != null)
                    ViewState["_PlantCd"] = value.Trim();
                else
                    ViewState["_PlantCd"] = "";
            }
        }



        private string TpId
        {
            get
            {
                object o = ViewState["_TpId"];
                return (o != null) ? o.ToString().Trim() : "";
            }
            set
            {
                if (value != null)
                    ViewState["_TpId"] = value.Trim();
                else
                    ViewState["_TpId"] = "";
            }
        }




        //------------------------------------------------------------------------------

        private DataTable ColumnNames
        {
            get
            {
                object o = ViewState["_ColumnNames"];
                if (o == null)
                {
                    o = new DataTable();
                    ViewState["_ColumnNames"] = o;
                }
                return (DataTable)o;
            }
            set
            {
                if (value != null)
                    ViewState["_ColumnNames"] = value;
                else
                    ViewState["_ColumnNames"] = new DataTable();
            }
        }

        private DataSet ShipperData
        {
            get
            {
                object o = ViewState["_ShipperData"];
                if (o == null)
                {
                    o = new DataSet();
                    ViewState["_ShipperData"] = o;
                }
                return (DataSet)o;
            }
            set
            {
                if (value != null)
                    ViewState["_ShipperData"] = value;
                else
                    ViewState["_ShipperData"] = new DataSet();
            }
        }


        //-------------------------------------------------------------------------------------


        protected void Page_Load(object sender, System.EventArgs e)
        {
            int c  = tblHdr.Rows.Count;
            int ic = dgDtl.Items.Count;

            if (!IsPostBack)                         // first time IsPostBack = false
            {
                ShipperNum = Request.QueryString["Sn"];
                tset = Request.QueryString["trans"];        // sam 2/22/2013 added another string to 
                // "webreadytosend", "Outbound810", & "OutManual"
                
                HdrName     = GetHdrName();
                MfgSource   = GetMfgSource();
                MfgPlant    = GetMfgPlant();                    // sam added 10/28/2008 to verify DC level
                AsnSupplier = GetAsnSupplier();                 // sam 4/8/2011 new
                PlantCd     = GetPlantCd();                     // sam 4/8/2011
                TpId        = GetTpId();

                ColumnNames = GetColumnNames();                 // get Column names from EDI00105 & EDI00110

                DataTable dtHdr = new DataTable(HdrName);           // EDI10005/6
                ShipperData.Tables.Add(dtHdr);
                DataTable dtDtl = new DataTable(DtlName);           // EDI10010/11
                ShipperData.Tables.Add(dtDtl);


                if (TpId == "FORD" || TpId == "FORDFEB" || TpId == "FORDCRWN")    // sam 9/19/12 added If stmt.
                {
                    string plt = "";
                    string sql = @"SELECT Plant FROM OSI00100 WHERE Mfg_Plant = '" + MfgPlant + @"'";
                    plt = Vit.GetScalar(sql);         // internal plant code

                    if (plt != null && plt.Trim().Length > 0)
                    {
                        sql = @"SELECT Service_Plt_Ind FROM OSI00120 WHERE Plant = '" + plt + @"'";
                        servPlt = Vit.GetScalar(sql);
                    }
                }


                ReadShipper();
                BuildHeader();
                BuildDetail();

                btnSave.Attributes.Add("onload", "CheckPurpCode()");    // sam 3/29/2012 to disable orig asn date/time


                VerifyAsnInfo();

                if (TpId == "HONDA" || TpId == "HONDATV")
                {
                    if (invalidFlag == "Y")
                      //btnSave.Attributes.Add("onclick", "VerifyEngChgClick('" + ShipperNum + "');");
                        btnSave.OnClientClick = "VerifyEngChgClick('" + ShipperNum + "'); return false;";

                }

            }
            else
            {
                tset = Request.QueryString["trans"];            // sam 2/22/2013

                ReadShipper();
                BuildHeader();
            }


            if (TpId != "CHRY" && TpId != "CHRYAWT" && TpId != "CHRYGS" && TpId != "HONDA" && TpId != "HONDATV")   // all other T.P.
            {
                for (int i = 3; i < dgDtl.Columns.Count; i++)
                    dgDtl.Columns[i].Visible = false;

                if (TpId == "AAM" || TpId == "PLEX" || TpId == "OMMC" || TpId == "MODINE" || TpId == "MIDWAY" || TpId == "MINERVA")    // sam 9/27/2016 added MINERVA to list.
                    dgDtl.Columns[10].Visible = true;                                           // pallet serial column to display
            }
            else
            {
                if (TpId != "CHRY" && TpId != "CHRYAWT" && TpId != "CHRYGS")   // if Honda 
                {
                    for (int i = 3; i < 10; i++)
                        dgDtl.Columns[i].Visible = false;
                }
                else
                    if (TpId != "HONDA" && TpId != "HONDATV")                  // if Chrysler
                    {
                        for (int i = 10; i < dgDtl.Columns.Count; i++)
                            dgDtl.Columns[i].Visible = false;
                    }
            }
        }



        //=================================================================================


        //#region Web Form Designer generated code
        //override protected void OnInit(EventArgs e)
        //{
        //    //
        //    // CODEGEN: This call is required by the ASP.NET Web Form Designer.
        //    //
        //    InitializeComponent();
        //    conn.ConnectionString = System.Configuration.ConfigurationSettings.AppSettings["cn.ConnectionString"];
        //    base.OnInit(e);
        //}

        ///// <summary>
        ///// Required method for Designer support - do not modify
        ///// the contents of this method with the code editor.
        ///// </summary>
        //private void InitializeComponent()
        //{    
        //    this.daEDI10010 = new System.Data.SqlClient.SqlDataAdapter();
        //    this.sqlDeleteCommand1 = new System.Data.SqlClient.SqlCommand();
        //    this.conn = new System.Data.SqlClient.SqlConnection();
        //    this.sqlInsertCommand1 = new System.Data.SqlClient.SqlCommand();
        //    this.sqlSelectCommand1 = new System.Data.SqlClient.SqlCommand();
        //    this.sqlUpdateCommand1 = new System.Data.SqlClient.SqlCommand();
        //    this.daEDI10005 = new System.Data.SqlClient.SqlDataAdapter();
        //    this.daEDI10006 = new System.Data.SqlClient.SqlDataAdapter();
        //    this.sqlDeleteCommand4 = new System.Data.SqlClient.SqlCommand();
        //    this.sqlInsertCommand4 = new System.Data.SqlClient.SqlCommand();
        //    this.sqlSelectCommand3 = new System.Data.SqlClient.SqlCommand();
        //    this.sqlUpdateCommand4 = new System.Data.SqlClient.SqlCommand();
        //    this.daEDI10011 = new System.Data.SqlClient.SqlDataAdapter();
        //    this.sqlDeleteCommand3 = new System.Data.SqlClient.SqlCommand();
        //    this.sqlInsertCommand3 = new System.Data.SqlClient.SqlCommand();
        //    this.sqlSelectCommand4 = new System.Data.SqlClient.SqlCommand();
        //    this.sqlUpdateCommand3 = new System.Data.SqlClient.SqlCommand();
        //    this.dsEdiComm1 = new FrontOffice.Edi.dsEdiComm();
        //    this.sqlSelectCommand2 = new System.Data.SqlClient.SqlCommand();
        //    this.sqlInsertCommand2 = new System.Data.SqlClient.SqlCommand();
        //    this.sqlUpdateCommand2 = new System.Data.SqlClient.SqlCommand();
        //    this.sqlDeleteCommand2 = new System.Data.SqlClient.SqlCommand();
        //    ((System.ComponentModel.ISupportInitialize)(this.dsEdiComm1)).BeginInit();
        //    this.dgDtl.PageIndexChanged += new System.Web.UI.WebControls.DataGridPageChangedEventHandler(this.dgDtl_PageIndexChanged);
        //    this.dgDtl.ItemDataBound += new System.Web.UI.WebControls.DataGridItemEventHandler(this.dgDtl_ItemDataBound);
        //    this.btnSave.Click += new System.Web.UI.ImageClickEventHandler(this.btnSave_Click);
        //    // 
        //    // daEDI10010
        //    // 
        //    this.daEDI10010.DeleteCommand = this.sqlDeleteCommand1;
        //    this.daEDI10010.InsertCommand = this.sqlInsertCommand1;
        //    this.daEDI10010.SelectCommand = this.sqlSelectCommand1;
        //    this.daEDI10010.TableMappings.AddRange(new System.Data.Common.DataTableMapping[] {
        //                                                                                         new System.Data.Common.DataTableMapping("Table", "EDI10010", new System.Data.Common.DataColumnMapping[] {
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Shipper_Num", "Shipper_Num"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Line_Num", "Line_Num"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Item_Code", "Item_Code"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Po_No", "Po_No"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Part_Number", "Part_Number"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Part_Desc", "Part_Desc"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Cum_Shipped", "Cum_Shipped"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Gross_Weight", "Gross_Weight"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Qty_Shipped", "Qty_Shipped"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Unit_Price", "Unit_Price"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Extension", "Extension"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Num_Prim_Containers", "Num_Prim_Containers"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Prim_Container_Code", "Prim_Container_Code"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Prim_Container_Desc", "Prim_Container_Desc"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Prim_Container_Weight", "Prim_Container_Weight"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Num_Sec_Containers", "Num_Sec_Containers"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Sec_Container_Code", "Sec_Container_Code"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Sec_Container_Desc", "Sec_Container_Desc"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Sec_Container_Weight", "Sec_Container_Weight"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Uom", "Uom"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Unit_Cost", "Unit_Cost"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Salesman_Comm", "Salesman_Comm"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Sales_Rep", "Sales_Rep"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Heat_Number", "Heat_Number"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Lot_Number", "Lot_Number"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Warehouse_Code", "Warehouse_Code"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Deviation_Num", "Deviation_Num"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Invoice_Num", "Invoice_Num"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Loose_Container", "Loose_Container"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Handling_Charge", "Handling_Charge"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Setup_Charge", "Setup_Charge"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Job_Code", "Job_Code"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Model_Year", "Model_Year"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Eng_Change", "Eng_Change"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Misc_Charges", "Misc_Charges"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Clause_No1", "Clause_No1"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Charge_Amt1", "Charge_Amt1"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Clause_No2", "Clause_No2"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Charge_Amt2", "Charge_Amt2"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Clause_No3", "Clause_No3"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Charge_Amt3", "Charge_Amt3")})});
        //    this.daEDI10010.UpdateCommand = this.sqlUpdateCommand1;
        //    // 
        //    // sqlDeleteCommand1
        //    // 
        //    this.sqlDeleteCommand1.CommandText = "DELETE FROM EDI10010 WHERE (Line_Num = @Original_Line_Num) AND (Shipper_Num = @Or" +
        //        "iginal_Shipper_Num) AND (Charge_Amt1 = @Original_Charge_Amt1 OR @Original_Charge" +
        //        "_Amt1 IS NULL AND Charge_Amt1 IS NULL) AND (Charge_Amt2 = @Original_Charge_Amt2 " +
        //        "OR @Original_Charge_Amt2 IS NULL AND Charge_Amt2 IS NULL) AND (Charge_Amt3 = @Or" +
        //        "iginal_Charge_Amt3 OR @Original_Charge_Amt3 IS NULL AND Charge_Amt3 IS NULL) AND" +
        //        " (Clause_No1 = @Original_Clause_No1 OR @Original_Clause_No1 IS NULL AND Clause_N" +
        //        "o1 IS NULL) AND (Clause_No2 = @Original_Clause_No2 OR @Original_Clause_No2 IS NU" +
        //        "LL AND Clause_No2 IS NULL) AND (Clause_No3 = @Original_Clause_No3 OR @Original_C" +
        //        "lause_No3 IS NULL AND Clause_No3 IS NULL) AND (Cum_Shipped = @Original_Cum_Shipp" +
        //        "ed OR @Original_Cum_Shipped IS NULL AND Cum_Shipped IS NULL) AND (Deviation_Num " +
        //        "= @Original_Deviation_Num OR @Original_Deviation_Num IS NULL AND Deviation_Num I" +
        //        "S NULL) AND (Eng_Change = @Original_Eng_Change OR @Original_Eng_Change IS NULL A" +
        //        "ND Eng_Change IS NULL) AND (Extension = @Original_Extension OR @Original_Extensi" +
        //        "on IS NULL AND Extension IS NULL) AND (Gross_Weight = @Original_Gross_Weight OR " +
        //        "@Original_Gross_Weight IS NULL AND Gross_Weight IS NULL) AND (Handling_Charge = " +
        //        "@Original_Handling_Charge OR @Original_Handling_Charge IS NULL AND Handling_Char" +
        //        "ge IS NULL) AND (Heat_Number = @Original_Heat_Number OR @Original_Heat_Number IS" +
        //        " NULL AND Heat_Number IS NULL) AND (Invoice_Num = @Original_Invoice_Num OR @Orig" +
        //        "inal_Invoice_Num IS NULL AND Invoice_Num IS NULL) AND (Item_Code = @Original_Ite" +
        //        "m_Code OR @Original_Item_Code IS NULL AND Item_Code IS NULL) AND (Job_Code = @Or" +
        //        "iginal_Job_Code OR @Original_Job_Code IS NULL AND Job_Code IS NULL) AND (Loose_C" +
        //        "ontainer = @Original_Loose_Container OR @Original_Loose_Container IS NULL AND Lo" +
        //        "ose_Container IS NULL) AND (Lot_Number = @Original_Lot_Number OR @Original_Lot_N" +
        //        "umber IS NULL AND Lot_Number IS NULL) AND (Misc_Charges = @Original_Misc_Charges" +
        //        " OR @Original_Misc_Charges IS NULL AND Misc_Charges IS NULL) AND (Model_Year = @" +
        //        "Original_Model_Year OR @Original_Model_Year IS NULL AND Model_Year IS NULL) AND " +
        //        "(Num_Prim_Containers = @Original_Num_Prim_Containers OR @Original_Num_Prim_Conta" +
        //        "iners IS NULL AND Num_Prim_Containers IS NULL) AND (Num_Sec_Containers = @Origin" +
        //        "al_Num_Sec_Containers OR @Original_Num_Sec_Containers IS NULL AND Num_Sec_Contai" +
        //        "ners IS NULL) AND (Part_Desc = @Original_Part_Desc OR @Original_Part_Desc IS NUL" +
        //        "L AND Part_Desc IS NULL) AND (Part_Number = @Original_Part_Number OR @Original_P" +
        //        "art_Number IS NULL AND Part_Number IS NULL) AND (Po_No = @Original_Po_No OR @Ori" +
        //        "ginal_Po_No IS NULL AND Po_No IS NULL) AND (Prim_Container_Code = @Original_Prim" +
        //        "_Container_Code OR @Original_Prim_Container_Code IS NULL AND Prim_Container_Code" +
        //        " IS NULL) AND (Prim_Container_Desc = @Original_Prim_Container_Desc OR @Original_" +
        //        "Prim_Container_Desc IS NULL AND Prim_Container_Desc IS NULL) AND (Prim_Container" +
        //        "_Weight = @Original_Prim_Container_Weight OR @Original_Prim_Container_Weight IS " +
        //        "NULL AND Prim_Container_Weight IS NULL) AND (Qty_Shipped = @Original_Qty_Shipped" +
        //        " OR @Original_Qty_Shipped IS NULL AND Qty_Shipped IS NULL) AND (Sales_Rep = @Ori" +
        //        "ginal_Sales_Rep OR @Original_Sales_Rep IS NULL AND Sales_Rep IS NULL) AND (Sales" +
        //        "man_Comm = @Original_Salesman_Comm OR @Original_Salesman_Comm IS NULL AND Salesm" +
        //        "an_Comm IS NULL) AND (Sec_Container_Code = @Original_Sec_Container_Code OR @Orig" +
        //        "inal_Sec_Container_Code IS NULL AND Sec_Container_Code IS NULL) AND (Sec_Contain" +
        //        "er_Desc = @Original_Sec_Container_Desc OR @Original_Sec_Container_Desc IS NULL A" +
        //        "ND Sec_Container_Desc IS NULL) AND (Sec_Container_Weight = @Original_Sec_Contain" +
        //        "er_Weight OR @Original_Sec_Container_Weight IS NULL AND Sec_Container_Weight IS " +
        //        "NULL) AND (Setup_Charge = @Original_Setup_Charge OR @Original_Setup_Charge IS NU" +
        //        "LL AND Setup_Charge IS NULL) AND (Unit_Cost = @Original_Unit_Cost OR @Original_U" +
        //        "nit_Cost IS NULL AND Unit_Cost IS NULL) AND (Unit_Price = @Original_Unit_Price O" +
        //        "R @Original_Unit_Price IS NULL AND Unit_Price IS NULL) AND (Uom = @Original_Uom " +
        //        "OR @Original_Uom IS NULL AND Uom IS NULL) AND (Warehouse_Code = @Original_Wareho" +
        //        "use_Code OR @Original_Warehouse_Code IS NULL AND Warehouse_Code IS NULL)";
        //    this.sqlDeleteCommand1.Connection = this.conn;
        //    this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Line_Num", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Line_Num", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Shipper_Num", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Shipper_Num", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Charge_Amt1", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Charge_Amt1", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Charge_Amt2", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Charge_Amt2", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Charge_Amt3", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Charge_Amt3", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Clause_No1", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Clause_No1", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Clause_No2", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Clause_No2", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Clause_No3", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Clause_No3", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Cum_Shipped", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Cum_Shipped", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Deviation_Num", System.Data.SqlDbType.VarChar, 45, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Deviation_Num", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Eng_Change", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Eng_Change", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Extension", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Extension", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Gross_Weight", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Gross_Weight", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Handling_Charge", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Handling_Charge", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Heat_Number", System.Data.SqlDbType.VarChar, 16, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Heat_Number", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Invoice_Num", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Invoice_Num", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Item_Code", System.Data.SqlDbType.VarChar, 22, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Item_Code", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Job_Code", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Job_Code", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Loose_Container", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Loose_Container", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Lot_Number", System.Data.SqlDbType.VarChar, 16, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Lot_Number", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Misc_Charges", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Misc_Charges", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Model_Year", System.Data.SqlDbType.VarChar, 2, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Model_Year", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Num_Prim_Containers", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Num_Prim_Containers", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Num_Sec_Containers", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Num_Sec_Containers", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Part_Desc", System.Data.SqlDbType.VarChar, 35, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Part_Desc", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Part_Number", System.Data.SqlDbType.VarChar, 22, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Part_Number", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Po_No", System.Data.SqlDbType.VarChar, 20, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Po_No", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Prim_Container_Code", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Prim_Container_Code", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Prim_Container_Desc", System.Data.SqlDbType.VarChar, 25, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Prim_Container_Desc", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Prim_Container_Weight", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Prim_Container_Weight", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Qty_Shipped", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Qty_Shipped", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Sales_Rep", System.Data.SqlDbType.VarChar, 6, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Sales_Rep", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Salesman_Comm", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Salesman_Comm", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Sec_Container_Code", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Sec_Container_Code", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Sec_Container_Desc", System.Data.SqlDbType.VarChar, 25, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Sec_Container_Desc", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Sec_Container_Weight", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Sec_Container_Weight", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Setup_Charge", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Setup_Charge", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Unit_Cost", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Unit_Cost", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Unit_Price", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Unit_Price", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Uom", System.Data.SqlDbType.VarChar, 4, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Uom", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Warehouse_Code", System.Data.SqlDbType.VarChar, 6, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Warehouse_Code", System.Data.DataRowVersion.Original, null));
        //    // 
        //    // conn
        //    // 
        //    this.conn.ConnectionString = "workstation id=VITALIYO;packet size=4096;user id=vit;data source=PARTSDEV;persist" +
        //        " security info=True;initial catalog=RMI;password=vit";
        //    // 
        //    // sqlInsertCommand1
        //    // 
        //    this.sqlInsertCommand1.CommandText = "INSERT INTO EDI10010(Shipper_Num, Line_Num, Item_Code, Po_No, Part_Number, Part_D" +
        //        "esc, Cum_Shipped, Gross_Weight, Qty_Shipped, Unit_Price, Extension, Num_Prim_Con" +
        //        "tainers, Prim_Container_Code, Prim_Container_Desc, Prim_Container_Weight, Num_Se" +
        //        "c_Containers, Sec_Container_Code, Sec_Container_Desc, Sec_Container_Weight, Uom," +
        //        " Unit_Cost, Salesman_Comm, Sales_Rep, Heat_Number, Lot_Number, Warehouse_Code, D" +
        //        "eviation_Num, Invoice_Num, Loose_Container, Handling_Charge, Setup_Charge, Job_C" +
        //        "ode, Model_Year, Eng_Change, Misc_Charges, Clause_No1, Charge_Amt1, Clause_No2, " +
        //        "Charge_Amt2, Clause_No3, Charge_Amt3) VALUES (@Shipper_Num, @Line_Num, @Item_Cod" +
        //        "e, @Po_No, @Part_Number, @Part_Desc, @Cum_Shipped, @Gross_Weight, @Qty_Shipped, " +
        //        "@Unit_Price, @Extension, @Num_Prim_Containers, @Prim_Container_Code, @Prim_Conta" +
        //        "iner_Desc, @Prim_Container_Weight, @Num_Sec_Containers, @Sec_Container_Code, @Se" +
        //        "c_Container_Desc, @Sec_Container_Weight, @Uom, @Unit_Cost, @Salesman_Comm, @Sale" +
        //        "s_Rep, @Heat_Number, @Lot_Number, @Warehouse_Code, @Deviation_Num, @Invoice_Num," +
        //        " @Loose_Container, @Handling_Charge, @Setup_Charge, @Job_Code, @Model_Year, @Eng" +
        //        "_Change, @Misc_Charges, @Clause_No1, @Charge_Amt1, @Clause_No2, @Charge_Amt2, @C" +
        //        "lause_No3, @Charge_Amt3); SELECT Shipper_Num, Line_Num, Item_Code, Po_No, Part_N" +
        //        "umber, Part_Desc, Cum_Shipped, Gross_Weight, Qty_Shipped, Unit_Price, Extension," +
        //        " Num_Prim_Containers, Prim_Container_Code, Prim_Container_Desc, Prim_Container_W" +
        //        "eight, Num_Sec_Containers, Sec_Container_Code, Sec_Container_Desc, Sec_Container" +
        //        "_Weight, Uom, Unit_Cost, Salesman_Comm, Sales_Rep, Heat_Number, Lot_Number, Ware" +
        //        "house_Code, Deviation_Num, Invoice_Num, Loose_Container, Handling_Charge, Setup_" +
        //        "Charge, Job_Code, Model_Year, Eng_Change, Misc_Charges, Clause_No1, Charge_Amt1," +
        //        " Clause_No2, Charge_Amt2, Clause_No3, Charge_Amt3 FROM EDI10010 WHERE (Line_Num " +
        //        "= @Line_Num) AND (Shipper_Num = @Shipper_Num)";
        //    this.sqlInsertCommand1.Connection = this.conn;
        //    this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Shipper_Num", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Shipper_Num", System.Data.DataRowVersion.Current, null));
        //    this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Line_Num", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Line_Num", System.Data.DataRowVersion.Current, null));
        //    this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Item_Code", System.Data.SqlDbType.VarChar, 22, "Item_Code"));
        //    this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Po_No", System.Data.SqlDbType.VarChar, 20, "Po_No"));
        //    this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Part_Number", System.Data.SqlDbType.VarChar, 22, "Part_Number"));
        //    this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Part_Desc", System.Data.SqlDbType.VarChar, 35, "Part_Desc"));
        //    this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Cum_Shipped", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Cum_Shipped", System.Data.DataRowVersion.Current, null));
        //    this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Gross_Weight", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Gross_Weight", System.Data.DataRowVersion.Current, null));
        //    this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Qty_Shipped", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Qty_Shipped", System.Data.DataRowVersion.Current, null));
        //    this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Unit_Price", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Unit_Price", System.Data.DataRowVersion.Current, null));
        //    this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Extension", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Extension", System.Data.DataRowVersion.Current, null));
        //    this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Num_Prim_Containers", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Num_Prim_Containers", System.Data.DataRowVersion.Current, null));
        //    this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Prim_Container_Code", System.Data.SqlDbType.VarChar, 10, "Prim_Container_Code"));
        //    this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Prim_Container_Desc", System.Data.SqlDbType.VarChar, 25, "Prim_Container_Desc"));
        //    this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Prim_Container_Weight", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Prim_Container_Weight", System.Data.DataRowVersion.Current, null));
        //    this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Num_Sec_Containers", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Num_Sec_Containers", System.Data.DataRowVersion.Current, null));
        //    this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Sec_Container_Code", System.Data.SqlDbType.VarChar, 10, "Sec_Container_Code"));
        //    this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Sec_Container_Desc", System.Data.SqlDbType.VarChar, 25, "Sec_Container_Desc"));
        //    this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Sec_Container_Weight", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Sec_Container_Weight", System.Data.DataRowVersion.Current, null));
        //    this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Uom", System.Data.SqlDbType.VarChar, 4, "Uom"));
        //    this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Unit_Cost", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Unit_Cost", System.Data.DataRowVersion.Current, null));
        //    this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Salesman_Comm", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Salesman_Comm", System.Data.DataRowVersion.Current, null));
        //    this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Sales_Rep", System.Data.SqlDbType.VarChar, 6, "Sales_Rep"));
        //    this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Heat_Number", System.Data.SqlDbType.VarChar, 16, "Heat_Number"));
        //    this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Lot_Number", System.Data.SqlDbType.VarChar, 16, "Lot_Number"));
        //    this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Warehouse_Code", System.Data.SqlDbType.VarChar, 6, "Warehouse_Code"));
        //    this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Deviation_Num", System.Data.SqlDbType.VarChar, 45, "Deviation_Num"));
        //    this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Invoice_Num", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Invoice_Num", System.Data.DataRowVersion.Current, null));
        //    this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Loose_Container", System.Data.SqlDbType.VarChar, 1, "Loose_Container"));
        //    this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Handling_Charge", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Handling_Charge", System.Data.DataRowVersion.Current, null));
        //    this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Setup_Charge", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Setup_Charge", System.Data.DataRowVersion.Current, null));
        //    this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Job_Code", System.Data.SqlDbType.VarChar, 1, "Job_Code"));
        //    this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Model_Year", System.Data.SqlDbType.VarChar, 2, "Model_Year"));
        //    this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Eng_Change", System.Data.SqlDbType.VarChar, 10, "Eng_Change"));
        //    this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Misc_Charges", System.Data.SqlDbType.VarChar, 1, "Misc_Charges"));
        //    this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Clause_No1", System.Data.SqlDbType.VarChar, 10, "Clause_No1"));
        //    this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Charge_Amt1", System.Data.SqlDbType.VarChar, 10, "Charge_Amt1"));
        //    this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Clause_No2", System.Data.SqlDbType.VarChar, 10, "Clause_No2"));
        //    this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Charge_Amt2", System.Data.SqlDbType.VarChar, 10, "Charge_Amt2"));
        //    this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Clause_No3", System.Data.SqlDbType.VarChar, 10, "Clause_No3"));
        //    this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Charge_Amt3", System.Data.SqlDbType.VarChar, 10, "Charge_Amt3"));
        //    // 
        //    // sqlSelectCommand1
        //    // 
        //    this.sqlSelectCommand1.CommandText = @"SELECT Shipper_Num, Line_Num, Item_Code, Po_No, Part_Number, Part_Desc, Cum_Shipped, Gross_Weight, Qty_Shipped, Unit_Price, Extension, Num_Prim_Containers, Prim_Container_Code, Prim_Container_Desc, Prim_Container_Weight, Num_Sec_Containers, Sec_Container_Code, Sec_Container_Desc, Sec_Container_Weight, Uom, Unit_Cost, Salesman_Comm, Sales_Rep, Heat_Number, Lot_Number, Warehouse_Code, Deviation_Num, Invoice_Num, Loose_Container, Handling_Charge, Setup_Charge, Job_Code, Model_Year, Eng_Change, Misc_Charges, Clause_No1, Charge_Amt1, Clause_No2, Charge_Amt2, Clause_No3, Charge_Amt3 FROM EDI10010 WHERE (Shipper_Num = @Shipper_Num)";
        //    this.sqlSelectCommand1.Connection = this.conn;
        //    this.sqlSelectCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Shipper_Num", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Shipper_Num", System.Data.DataRowVersion.Current, null));
        //    // 
        //    // sqlUpdateCommand1
        //    // 
        //    this.sqlUpdateCommand1.CommandText = "UPDATE EDI10010 SET Shipper_Num = @Shipper_Num, Line_Num = @Line_Num, Item_Code =" +
        //        " @Item_Code, Po_No = @Po_No, Part_Number = @Part_Number, Part_Desc = @Part_Desc," +
        //        " Cum_Shipped = @Cum_Shipped, Gross_Weight = @Gross_Weight, Qty_Shipped = @Qty_Sh" +
        //        "ipped, Unit_Price = @Unit_Price, Extension = @Extension, Num_Prim_Containers = @" +
        //        "Num_Prim_Containers, Prim_Container_Code = @Prim_Container_Code, Prim_Container_" +
        //        "Desc = @Prim_Container_Desc, Prim_Container_Weight = @Prim_Container_Weight, Num" +
        //        "_Sec_Containers = @Num_Sec_Containers, Sec_Container_Code = @Sec_Container_Code," +
        //        " Sec_Container_Desc = @Sec_Container_Desc, Sec_Container_Weight = @Sec_Container" +
        //        "_Weight, Uom = @Uom, Unit_Cost = @Unit_Cost, Salesman_Comm = @Salesman_Comm, Sal" +
        //        "es_Rep = @Sales_Rep, Heat_Number = @Heat_Number, Lot_Number = @Lot_Number, Wareh" +
        //        "ouse_Code = @Warehouse_Code, Deviation_Num = @Deviation_Num, Invoice_Num = @Invo" +
        //        "ice_Num, Loose_Container = @Loose_Container, Handling_Charge = @Handling_Charge," +
        //        " Setup_Charge = @Setup_Charge, Job_Code = @Job_Code, Model_Year = @Model_Year, E" +
        //        "ng_Change = @Eng_Change, Misc_Charges = @Misc_Charges, Clause_No1 = @Clause_No1," +
        //        " Charge_Amt1 = @Charge_Amt1, Clause_No2 = @Clause_No2, Charge_Amt2 = @Charge_Amt" +
        //        "2, Clause_No3 = @Clause_No3, Charge_Amt3 = @Charge_Amt3 WHERE (Line_Num = @Origi" +
        //        "nal_Line_Num) AND (Shipper_Num = @Original_Shipper_Num) AND (Charge_Amt1 = @Orig" +
        //        "inal_Charge_Amt1 OR @Original_Charge_Amt1 IS NULL AND Charge_Amt1 IS NULL) AND (" +
        //        "Charge_Amt2 = @Original_Charge_Amt2 OR @Original_Charge_Amt2 IS NULL AND Charge_" +
        //        "Amt2 IS NULL) AND (Charge_Amt3 = @Original_Charge_Amt3 OR @Original_Charge_Amt3 " +
        //        "IS NULL AND Charge_Amt3 IS NULL) AND (Clause_No1 = @Original_Clause_No1 OR @Orig" +
        //        "inal_Clause_No1 IS NULL AND Clause_No1 IS NULL) AND (Clause_No2 = @Original_Clau" +
        //        "se_No2 OR @Original_Clause_No2 IS NULL AND Clause_No2 IS NULL) AND (Clause_No3 =" +
        //        " @Original_Clause_No3 OR @Original_Clause_No3 IS NULL AND Clause_No3 IS NULL) AN" +
        //        "D (Cum_Shipped = @Original_Cum_Shipped OR @Original_Cum_Shipped IS NULL AND Cum_" +
        //        "Shipped IS NULL) AND (Deviation_Num = @Original_Deviation_Num OR @Original_Devia" +
        //        "tion_Num IS NULL AND Deviation_Num IS NULL) AND (Eng_Change = @Original_Eng_Chan" +
        //        "ge OR @Original_Eng_Change IS NULL AND Eng_Change IS NULL) AND (Extension = @Ori" +
        //        "ginal_Extension OR @Original_Extension IS NULL AND Extension IS NULL) AND (Gross" +
        //        "_Weight = @Original_Gross_Weight OR @Original_Gross_Weight IS NULL AND Gross_Wei" +
        //        "ght IS NULL) AND (Handling_Charge = @Original_Handling_Charge OR @Original_Handl" +
        //        "ing_Charge IS NULL AND Handling_Charge IS NULL) AND (Heat_Number = @Original_Hea" +
        //        "t_Number OR @Original_Heat_Number IS NULL AND Heat_Number IS NULL) AND (Invoice_" +
        //        "Num = @Original_Invoice_Num OR @Original_Invoice_Num IS NULL AND Invoice_Num IS " +
        //        "NULL) AND (Item_Code = @Original_Item_Code OR @Original_Item_Code IS NULL AND It" +
        //        "em_Code IS NULL) AND (Job_Code = @Original_Job_Code OR @Original_Job_Code IS NUL" +
        //        "L AND Job_Code IS NULL) AND (Loose_Container = @Original_Loose_Container OR @Ori" +
        //        "ginal_Loose_Container IS NULL AND Loose_Container IS NULL) AND (Lot_Number = @Or" +
        //        "iginal_Lot_Number OR @Original_Lot_Number IS NULL AND Lot_Number IS NULL) AND (M" +
        //        "isc_Charges = @Original_Misc_Charges OR @Original_Misc_Charges IS NULL AND Misc_" +
        //        "Charges IS NULL) AND (Model_Year = @Original_Model_Year OR @Original_Model_Year " +
        //        "IS NULL AND Model_Year IS NULL) AND (Num_Prim_Containers = @Original_Num_Prim_Co" +
        //        "ntainers OR @Original_Num_Prim_Containers IS NULL AND Num_Prim_Containers IS NUL" +
        //        "L) AND (Num_Sec_Containers = @Original_Num_Sec_Containers OR @Original_Num_Sec_C" +
        //        "ontainers IS NULL AND Num_Sec_Containers IS NULL) AND (Part_Desc = @Original_Par" +
        //        "t_Desc OR @Original_Part_Desc IS NULL AND Part_Desc IS NULL) AND (Part_Number = " +
        //        "@Original_Part_Number OR @Original_Part_Number IS NULL AND Part_Number IS NULL) " +
        //        "AND (Po_No = @Original_Po_No OR @Original_Po_No IS NULL AND Po_No IS NULL) AND (" +
        //        "Prim_Container_Code = @Original_Prim_Container_Code OR @Original_Prim_Container_" +
        //        "Code IS NULL AND Prim_Container_Code IS NULL) AND (Prim_Container_Desc = @Origin" +
        //        "al_Prim_Container_Desc OR @Original_Prim_Container_Desc IS NULL AND Prim_Contain" +
        //        "er_Desc IS NULL) AND (Prim_Container_Weight = @Original_Prim_Container_Weight OR" +
        //        " @Original_Prim_Container_Weight IS NULL AND Prim_Container_Weight IS NULL) AND " +
        //        "(Qty_Shipped = @Original_Qty_Shipped OR @Original_Qty_Shipped IS NULL AND Qty_Sh" +
        //        "ipped IS NULL) AND (Sales_Rep = @Original_Sales_Rep OR @Original_Sales_Rep IS NU" +
        //        "LL AND Sales_Rep IS NULL) AND (Salesman_Comm = @Original_Salesman_Comm OR @Origi" +
        //        "nal_Salesman_Comm IS NULL AND Salesman_Comm IS NULL) AND (Sec_Container_Code = @" +
        //        "Original_Sec_Container_Code OR @Original_Sec_Container_Code IS NULL AND Sec_Cont" +
        //        "ainer_Code IS NULL) AND (Sec_Container_Desc = @Original_Sec_Container_Desc OR @O" +
        //        "riginal_Sec_Container_Desc IS NULL AND Sec_Container_Desc IS NULL) AND (Sec_Cont" +
        //        "ainer_Weight = @Original_Sec_Container_Weight OR @Original_Sec_Container_Weight " +
        //        "IS NULL AND Sec_Container_Weight IS NULL) AND (Setup_Charge = @Original_Setup_Ch" +
        //        "arge OR @Original_Setup_Charge IS NULL AND Setup_Charge IS NULL) AND (Unit_Cost " +
        //        "= @Original_Unit_Cost OR @Original_Unit_Cost IS NULL AND Unit_Cost IS NULL) AND " +
        //        "(Unit_Price = @Original_Unit_Price OR @Original_Unit_Price IS NULL AND Unit_Pric" +
        //        "e IS NULL) AND (Uom = @Original_Uom OR @Original_Uom IS NULL AND Uom IS NULL) AN" +
        //        "D (Warehouse_Code = @Original_Warehouse_Code OR @Original_Warehouse_Code IS NULL" +
        //        " AND Warehouse_Code IS NULL); SELECT Shipper_Num, Line_Num, Item_Code, Po_No, Pa" +
        //        "rt_Number, Part_Desc, Cum_Shipped, Gross_Weight, Qty_Shipped, Unit_Price, Extens" +
        //        "ion, Num_Prim_Containers, Prim_Container_Code, Prim_Container_Desc, Prim_Contain" +
        //        "er_Weight, Num_Sec_Containers, Sec_Container_Code, Sec_Container_Desc, Sec_Conta" +
        //        "iner_Weight, Uom, Unit_Cost, Salesman_Comm, Sales_Rep, Heat_Number, Lot_Number, " +
        //        "Warehouse_Code, Deviation_Num, Invoice_Num, Loose_Container, Handling_Charge, Se" +
        //        "tup_Charge, Job_Code, Model_Year, Eng_Change, Misc_Charges, Clause_No1, Charge_A" +
        //        "mt1, Clause_No2, Charge_Amt2, Clause_No3, Charge_Amt3 FROM EDI10010 WHERE (Line_" +
        //        "Num = @Line_Num) AND (Shipper_Num = @Shipper_Num)";
        //    this.sqlUpdateCommand1.Connection = this.conn;
        //    this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Shipper_Num", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Shipper_Num", System.Data.DataRowVersion.Current, null));
        //    this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Line_Num", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Line_Num", System.Data.DataRowVersion.Current, null));
        //    this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Item_Code", System.Data.SqlDbType.VarChar, 22, "Item_Code"));
        //    this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Po_No", System.Data.SqlDbType.VarChar, 20, "Po_No"));
        //    this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Part_Number", System.Data.SqlDbType.VarChar, 22, "Part_Number"));
        //    this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Part_Desc", System.Data.SqlDbType.VarChar, 35, "Part_Desc"));
        //    this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Cum_Shipped", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Cum_Shipped", System.Data.DataRowVersion.Current, null));
        //    this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Gross_Weight", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Gross_Weight", System.Data.DataRowVersion.Current, null));
        //    this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Qty_Shipped", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Qty_Shipped", System.Data.DataRowVersion.Current, null));
        //    this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Unit_Price", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Unit_Price", System.Data.DataRowVersion.Current, null));
        //    this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Extension", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Extension", System.Data.DataRowVersion.Current, null));
        //    this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Num_Prim_Containers", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Num_Prim_Containers", System.Data.DataRowVersion.Current, null));
        //    this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Prim_Container_Code", System.Data.SqlDbType.VarChar, 10, "Prim_Container_Code"));
        //    this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Prim_Container_Desc", System.Data.SqlDbType.VarChar, 25, "Prim_Container_Desc"));
        //    this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Prim_Container_Weight", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Prim_Container_Weight", System.Data.DataRowVersion.Current, null));
        //    this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Num_Sec_Containers", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Num_Sec_Containers", System.Data.DataRowVersion.Current, null));
        //    this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Sec_Container_Code", System.Data.SqlDbType.VarChar, 10, "Sec_Container_Code"));
        //    this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Sec_Container_Desc", System.Data.SqlDbType.VarChar, 25, "Sec_Container_Desc"));
        //    this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Sec_Container_Weight", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Sec_Container_Weight", System.Data.DataRowVersion.Current, null));
        //    this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Uom", System.Data.SqlDbType.VarChar, 4, "Uom"));
        //    this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Unit_Cost", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Unit_Cost", System.Data.DataRowVersion.Current, null));
        //    this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Salesman_Comm", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Salesman_Comm", System.Data.DataRowVersion.Current, null));
        //    this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Sales_Rep", System.Data.SqlDbType.VarChar, 6, "Sales_Rep"));
        //    this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Heat_Number", System.Data.SqlDbType.VarChar, 16, "Heat_Number"));
        //    this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Lot_Number", System.Data.SqlDbType.VarChar, 16, "Lot_Number"));
        //    this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Warehouse_Code", System.Data.SqlDbType.VarChar, 6, "Warehouse_Code"));
        //    this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Deviation_Num", System.Data.SqlDbType.VarChar, 45, "Deviation_Num"));
        //    this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Invoice_Num", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Invoice_Num", System.Data.DataRowVersion.Current, null));
        //    this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Loose_Container", System.Data.SqlDbType.VarChar, 1, "Loose_Container"));
        //    this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Handling_Charge", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Handling_Charge", System.Data.DataRowVersion.Current, null));
        //    this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Setup_Charge", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Setup_Charge", System.Data.DataRowVersion.Current, null));
        //    this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Job_Code", System.Data.SqlDbType.VarChar, 1, "Job_Code"));
        //    this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Model_Year", System.Data.SqlDbType.VarChar, 2, "Model_Year"));
        //    this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Eng_Change", System.Data.SqlDbType.VarChar, 10, "Eng_Change"));
        //    this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Misc_Charges", System.Data.SqlDbType.VarChar, 1, "Misc_Charges"));
        //    this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Clause_No1", System.Data.SqlDbType.VarChar, 10, "Clause_No1"));
        //    this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Charge_Amt1", System.Data.SqlDbType.VarChar, 10, "Charge_Amt1"));
        //    this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Clause_No2", System.Data.SqlDbType.VarChar, 10, "Clause_No2"));
        //    this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Charge_Amt2", System.Data.SqlDbType.VarChar, 10, "Charge_Amt2"));
        //    this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Clause_No3", System.Data.SqlDbType.VarChar, 10, "Clause_No3"));
        //    this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Charge_Amt3", System.Data.SqlDbType.VarChar, 10, "Charge_Amt3"));
        //    this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Line_Num", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Line_Num", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Shipper_Num", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Shipper_Num", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Charge_Amt1", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Charge_Amt1", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Charge_Amt2", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Charge_Amt2", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Charge_Amt3", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Charge_Amt3", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Clause_No1", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Clause_No1", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Clause_No2", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Clause_No2", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Clause_No3", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Clause_No3", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Cum_Shipped", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Cum_Shipped", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Deviation_Num", System.Data.SqlDbType.VarChar, 45, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Deviation_Num", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Eng_Change", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Eng_Change", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Extension", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Extension", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Gross_Weight", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Gross_Weight", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Handling_Charge", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Handling_Charge", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Heat_Number", System.Data.SqlDbType.VarChar, 16, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Heat_Number", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Invoice_Num", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Invoice_Num", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Item_Code", System.Data.SqlDbType.VarChar, 22, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Item_Code", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Job_Code", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Job_Code", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Loose_Container", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Loose_Container", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Lot_Number", System.Data.SqlDbType.VarChar, 16, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Lot_Number", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Misc_Charges", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Misc_Charges", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Model_Year", System.Data.SqlDbType.VarChar, 2, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Model_Year", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Num_Prim_Containers", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Num_Prim_Containers", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Num_Sec_Containers", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Num_Sec_Containers", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Part_Desc", System.Data.SqlDbType.VarChar, 35, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Part_Desc", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Part_Number", System.Data.SqlDbType.VarChar, 22, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Part_Number", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Po_No", System.Data.SqlDbType.VarChar, 20, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Po_No", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Prim_Container_Code", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Prim_Container_Code", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Prim_Container_Desc", System.Data.SqlDbType.VarChar, 25, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Prim_Container_Desc", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Prim_Container_Weight", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Prim_Container_Weight", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Qty_Shipped", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Qty_Shipped", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Sales_Rep", System.Data.SqlDbType.VarChar, 6, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Sales_Rep", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Salesman_Comm", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Salesman_Comm", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Sec_Container_Code", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Sec_Container_Code", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Sec_Container_Desc", System.Data.SqlDbType.VarChar, 25, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Sec_Container_Desc", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Sec_Container_Weight", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Sec_Container_Weight", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Setup_Charge", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Setup_Charge", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Unit_Cost", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Unit_Cost", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Unit_Price", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Unit_Price", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Uom", System.Data.SqlDbType.VarChar, 4, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Uom", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Warehouse_Code", System.Data.SqlDbType.VarChar, 6, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Warehouse_Code", System.Data.DataRowVersion.Original, null));
        //    // 
        //    // daEDI10005
        //    // 
        //    this.daEDI10005.DeleteCommand = this.sqlDeleteCommand2;
        //    this.daEDI10005.InsertCommand = this.sqlInsertCommand2;
        //    this.daEDI10005.SelectCommand = this.sqlSelectCommand2;
        //    this.daEDI10005.TableMappings.AddRange(new System.Data.Common.DataTableMapping[] {
        //                                                                                         new System.Data.Common.DataTableMapping("Table", "EDI10005", new System.Data.Common.DataColumnMapping[] {
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Shipper_Num", "Shipper_Num"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Invoice_Num", "Invoice_Num"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Ship_Date", "Ship_Date"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Supplier", "Supplier"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Bol_Num", "Bol_Num"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Cust_Code", "Cust_Code"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Cust_Name", "Cust_Name"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Cust_Addr1", "Cust_Addr1"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Cust_Addr2", "Cust_Addr2"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Cust_City", "Cust_City"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Cust_State", "Cust_State"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Cust_Zip_Code", "Cust_Zip_Code"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Ship_To", "Ship_To"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Cust_Ship_To_Name", "Cust_Ship_To_Name"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Cust_Ship_To_Addr1", "Cust_Ship_To_Addr1"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Cust_Ship_To_Addr2", "Cust_Ship_To_Addr2"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Cust_Ship_To_City", "Cust_Ship_To_City"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Cust_Ship_To_State", "Cust_Ship_To_State"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Cust_Ship_To_Zip_Code", "Cust_Ship_To_Zip_Code"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Carrier_Addr1", "Carrier_Addr1"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Carrier_Addr2", "Carrier_Addr2"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Ship_Via_Code", "Ship_Via_Code"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Ship_Via_Desc", "Ship_Via_Desc"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Term_Code", "Term_Code"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Term_Desc", "Term_Desc"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Mfg_Source", "Mfg_Source"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Asn_Destination", "Asn_Destination"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Asn_Mode", "Asn_Mode"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Source", "Source"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Container_Weight", "Container_Weight"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Total_Containers", "Total_Containers"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Total_Gross_Weight", "Total_Gross_Weight"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Sales_Tax", "Sales_Tax"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Freight", "Freight"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Handling", "Handling"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Setup_Charge", "Setup_Charge"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Sub_Total", "Sub_Total"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Other", "Other"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Total", "Total"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Lines", "Lines"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Ship_Code", "Ship_Code"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Total_Prim_Containers", "Total_Prim_Containers"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Total_Sec_Containers", "Total_Sec_Containers"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Bol_Msg_Cd", "Bol_Msg_Cd"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Asn_Flag", "Asn_Flag"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Asn_Supplier", "Asn_Supplier"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Asn_Pickup", "Asn_Pickup"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Asn_Deliver", "Asn_Deliver"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Abbr_Plt_Name", "Abbr_Plt_Name"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Consignee_Code", "Consignee_Code"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Consigned_To", "Consigned_To"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Delvr_Name", "Delvr_Name"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Delvr_Addr1", "Delvr_Addr1"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Delvr_Addr2", "Delvr_Addr2"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Delvr_Addr3", "Delvr_Addr3"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Consolidate", "Consolidate"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Aiag_Asn_Flag", "Aiag_Asn_Flag"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Ship_Method", "Ship_Method"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Ship_Method_Desc", "Ship_Method_Desc"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Asn_Plant", "Asn_Plant"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Prt_Shipper", "Prt_Shipper"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Prt_Bol", "Prt_Bol"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Prt_Invoice", "Prt_Invoice"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Prt_Export_Paper", "Prt_Export_Paper"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Send_Asn", "Send_Asn"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Export_Paper", "Export_Paper"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Premium_Trans", "Premium_Trans"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Window_Time", "Window_Time"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Depart_Time", "Depart_Time"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Pool_Point", "Pool_Point"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Dealer_Direct", "Dealer_Direct"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Dealer_Order_Num", "Dealer_Order_Num"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Dealer_Code", "Dealer_Code"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Carrier_Pro_Num", "Carrier_Pro_Num"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Broker_Carrier", "Broker_Carrier"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Broker_Scac_Code", "Broker_Scac_Code"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Trailer_Num", "Trailer_Num"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Airbill_Tracking_Num", "Airbill_Tracking_Num"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Dock_Code", "Dock_Code"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Line_Feed", "Line_Feed"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Kanban", "Kanban"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Plant_Code", "Plant_Code"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Final_Dest", "Final_Dest"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Mixed_Master_Serial_Num", "Mixed_Master_Serial_Num"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Aetc_Num", "Aetc_Num"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Aetc_Code", "Aetc_Code"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Payment_Method", "Payment_Method"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Order_Num", "Order_Num"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Delivery_Arrival_Date", "Delivery_Arrival_Date"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Delivery_Arrival_Time", "Delivery_Arrival_Time"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("File_Id", "File_Id"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Ready_To_Send", "Ready_To_Send"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Create_Trans_Set", "Create_Trans_Set"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Equipment_Code", "Equipment_Code"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Service_Plant", "Service_Plant"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Sli_Number", "Sli_Number"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Draw_Rev_Num", "Draw_Rev_Num"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Tracking_Number", "Tracking_Number")})});
        //    this.daEDI10005.UpdateCommand = this.sqlUpdateCommand2;
        //    // 
        //    // daEDI10006
        //    // 
        //    this.daEDI10006.DeleteCommand = this.sqlDeleteCommand4;
        //    this.daEDI10006.InsertCommand = this.sqlInsertCommand4;
        //    this.daEDI10006.SelectCommand = this.sqlSelectCommand3;
        //    this.daEDI10006.TableMappings.AddRange(new System.Data.Common.DataTableMapping[] {
        //                                                                                         new System.Data.Common.DataTableMapping("Table", "EDI10006", new System.Data.Common.DataColumnMapping[] {
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Actual_Ship_Date", "Actual_Ship_Date"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Shipper_Num", "Shipper_Num"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Invoice_Num", "Invoice_Num"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Ship_Date", "Ship_Date"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Supplier", "Supplier"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Bol_Num", "Bol_Num"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Cust_Code", "Cust_Code"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Cust_Name", "Cust_Name"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Cust_Addr1", "Cust_Addr1"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Cust_Addr2", "Cust_Addr2"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Cust_City", "Cust_City"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Cust_State", "Cust_State"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Cust_Zip_Code", "Cust_Zip_Code"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Ship_To", "Ship_To"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Cust_Ship_To_Name", "Cust_Ship_To_Name"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Cust_Ship_To_Addr1", "Cust_Ship_To_Addr1"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Cust_Ship_To_Addr2", "Cust_Ship_To_Addr2"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Cust_Ship_To_City", "Cust_Ship_To_City"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Cust_Ship_To_State", "Cust_Ship_To_State"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Cust_Ship_To_Zip_Code", "Cust_Ship_To_Zip_Code"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Carrier_Addr1", "Carrier_Addr1"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Carrier_Addr2", "Carrier_Addr2"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Ship_Via_Code", "Ship_Via_Code"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Ship_Via_Desc", "Ship_Via_Desc"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Term_Code", "Term_Code"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Term_Desc", "Term_Desc"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Mfg_Source", "Mfg_Source"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Asn_Destination", "Asn_Destination"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Asn_Mode", "Asn_Mode"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Source", "Source"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Container_Weight", "Container_Weight"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Total_Containers", "Total_Containers"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Total_Gross_Weight", "Total_Gross_Weight"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Sales_Tax", "Sales_Tax"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Freight", "Freight"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Handling", "Handling"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Setup_Charge", "Setup_Charge"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Sub_Total", "Sub_Total"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Other", "Other"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Total", "Total"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Lines", "Lines"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Ship_Code", "Ship_Code"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Total_Prim_Containers", "Total_Prim_Containers"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Total_Sec_Containers", "Total_Sec_Containers"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Bol_Msg_Cd", "Bol_Msg_Cd"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Asn_Flag", "Asn_Flag"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Asn_Supplier", "Asn_Supplier"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Asn_Pickup", "Asn_Pickup"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Asn_Deliver", "Asn_Deliver"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Abbr_Plt_Name", "Abbr_Plt_Name"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Consignee_Code", "Consignee_Code"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Consigned_To", "Consigned_To"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Delvr_Name", "Delvr_Name"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Delvr_Addr1", "Delvr_Addr1"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Delvr_Addr2", "Delvr_Addr2"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Delvr_Addr3", "Delvr_Addr3"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Consolidate", "Consolidate"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Aiag_Asn_Flag", "Aiag_Asn_Flag"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Ship_Method", "Ship_Method"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Ship_Method_Desc", "Ship_Method_Desc"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Asn_Plant", "Asn_Plant"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Prt_Shipper", "Prt_Shipper"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Prt_Bol", "Prt_Bol"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Prt_Invoice", "Prt_Invoice"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Prt_Export_Paper", "Prt_Export_Paper"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Send_Asn", "Send_Asn"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Export_Paper", "Export_Paper"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Premium_Trans", "Premium_Trans"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Window_Time", "Window_Time"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Depart_Time", "Depart_Time"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Pool_Point", "Pool_Point"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Dealer_Direct", "Dealer_Direct"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Dealer_Order_Num", "Dealer_Order_Num"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Dealer_Code", "Dealer_Code"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Carrier_Pro_Num", "Carrier_Pro_Num"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Broker_Carrier", "Broker_Carrier"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Broker_Scac_Code", "Broker_Scac_Code"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Trailer_Num", "Trailer_Num"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Airbill_Tracking_Num", "Airbill_Tracking_Num"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Dock_Code", "Dock_Code"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Line_Feed", "Line_Feed"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Kanban", "Kanban"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Plant_Code", "Plant_Code"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Final_Dest", "Final_Dest"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Mixed_Master_Serial_Num", "Mixed_Master_Serial_Num"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Aetc_Num", "Aetc_Num"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Aetc_Code", "Aetc_Code"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Payment_Method", "Payment_Method"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Order_Num", "Order_Num"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Delivery_Arrival_Date", "Delivery_Arrival_Date"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Delivery_Arrival_Time", "Delivery_Arrival_Time"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("File_Id", "File_Id"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Ready_To_Send", "Ready_To_Send"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Create_Trans_Set", "Create_Trans_Set"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Equipment_Code", "Equipment_Code"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Service_Plant", "Service_Plant"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Sli_Number", "Sli_Number"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Draw_Rev_Num", "Draw_Rev_Num")})});
        //    this.daEDI10006.UpdateCommand = this.sqlUpdateCommand4;
        //    // 
        //    // sqlDeleteCommand4
        //    // 
        //    this.sqlDeleteCommand4.CommandText = "DELETE FROM EDI10006 WHERE (Actual_Ship_Date = @Original_Actual_Ship_Date) AND (S" +
        //        "hipper_Num = @Original_Shipper_Num) AND (Abbr_Plt_Name = @Original_Abbr_Plt_Name" +
        //        " OR @Original_Abbr_Plt_Name IS NULL AND Abbr_Plt_Name IS NULL) AND (Aetc_Code = " +
        //        "@Original_Aetc_Code OR @Original_Aetc_Code IS NULL AND Aetc_Code IS NULL) AND (A" +
        //        "etc_Num = @Original_Aetc_Num OR @Original_Aetc_Num IS NULL AND Aetc_Num IS NULL)" +
        //        " AND (Aiag_Asn_Flag = @Original_Aiag_Asn_Flag OR @Original_Aiag_Asn_Flag IS NULL" +
        //        " AND Aiag_Asn_Flag IS NULL) AND (Airbill_Tracking_Num = @Original_Airbill_Tracki" +
        //        "ng_Num OR @Original_Airbill_Tracking_Num IS NULL AND Airbill_Tracking_Num IS NUL" +
        //        "L) AND (Asn_Deliver = @Original_Asn_Deliver OR @Original_Asn_Deliver IS NULL AND" +
        //        " Asn_Deliver IS NULL) AND (Asn_Destination = @Original_Asn_Destination OR @Origi" +
        //        "nal_Asn_Destination IS NULL AND Asn_Destination IS NULL) AND (Asn_Flag = @Origin" +
        //        "al_Asn_Flag OR @Original_Asn_Flag IS NULL AND Asn_Flag IS NULL) AND (Asn_Mode = " +
        //        "@Original_Asn_Mode OR @Original_Asn_Mode IS NULL AND Asn_Mode IS NULL) AND (Asn_" +
        //        "Pickup = @Original_Asn_Pickup OR @Original_Asn_Pickup IS NULL AND Asn_Pickup IS " +
        //        "NULL) AND (Asn_Plant = @Original_Asn_Plant OR @Original_Asn_Plant IS NULL AND As" +
        //        "n_Plant IS NULL) AND (Asn_Supplier = @Original_Asn_Supplier OR @Original_Asn_Sup" +
        //        "plier IS NULL AND Asn_Supplier IS NULL) AND (Bol_Msg_Cd = @Original_Bol_Msg_Cd O" +
        //        "R @Original_Bol_Msg_Cd IS NULL AND Bol_Msg_Cd IS NULL) AND (Bol_Num = @Original_" +
        //        "Bol_Num OR @Original_Bol_Num IS NULL AND Bol_Num IS NULL) AND (Broker_Carrier = " +
        //        "@Original_Broker_Carrier OR @Original_Broker_Carrier IS NULL AND Broker_Carrier " +
        //        "IS NULL) AND (Broker_Scac_Code = @Original_Broker_Scac_Code OR @Original_Broker_" +
        //        "Scac_Code IS NULL AND Broker_Scac_Code IS NULL) AND (Carrier_Addr1 = @Original_C" +
        //        "arrier_Addr1 OR @Original_Carrier_Addr1 IS NULL AND Carrier_Addr1 IS NULL) AND (" +
        //        "Carrier_Addr2 = @Original_Carrier_Addr2 OR @Original_Carrier_Addr2 IS NULL AND C" +
        //        "arrier_Addr2 IS NULL) AND (Carrier_Pro_Num = @Original_Carrier_Pro_Num OR @Origi" +
        //        "nal_Carrier_Pro_Num IS NULL AND Carrier_Pro_Num IS NULL) AND (Consigned_To = @Or" +
        //        "iginal_Consigned_To OR @Original_Consigned_To IS NULL AND Consigned_To IS NULL) " +
        //        "AND (Consignee_Code = @Original_Consignee_Code OR @Original_Consignee_Code IS NU" +
        //        "LL AND Consignee_Code IS NULL) AND (Consolidate = @Original_Consolidate OR @Orig" +
        //        "inal_Consolidate IS NULL AND Consolidate IS NULL) AND (Container_Weight = @Origi" +
        //        "nal_Container_Weight OR @Original_Container_Weight IS NULL AND Container_Weight " +
        //        "IS NULL) AND (Create_Trans_Set = @Original_Create_Trans_Set OR @Original_Create_" +
        //        "Trans_Set IS NULL AND Create_Trans_Set IS NULL) AND (Cust_Addr1 = @Original_Cust" +
        //        "_Addr1 OR @Original_Cust_Addr1 IS NULL AND Cust_Addr1 IS NULL) AND (Cust_Addr2 =" +
        //        " @Original_Cust_Addr2 OR @Original_Cust_Addr2 IS NULL AND Cust_Addr2 IS NULL) AN" +
        //        "D (Cust_City = @Original_Cust_City OR @Original_Cust_City IS NULL AND Cust_City " +
        //        "IS NULL) AND (Cust_Code = @Original_Cust_Code OR @Original_Cust_Code IS NULL AND" +
        //        " Cust_Code IS NULL) AND (Cust_Name = @Original_Cust_Name OR @Original_Cust_Name " +
        //        "IS NULL AND Cust_Name IS NULL) AND (Cust_Ship_To_Addr1 = @Original_Cust_Ship_To_" +
        //        "Addr1 OR @Original_Cust_Ship_To_Addr1 IS NULL AND Cust_Ship_To_Addr1 IS NULL) AN" +
        //        "D (Cust_Ship_To_Addr2 = @Original_Cust_Ship_To_Addr2 OR @Original_Cust_Ship_To_A" +
        //        "ddr2 IS NULL AND Cust_Ship_To_Addr2 IS NULL) AND (Cust_Ship_To_City = @Original_" +
        //        "Cust_Ship_To_City OR @Original_Cust_Ship_To_City IS NULL AND Cust_Ship_To_City I" +
        //        "S NULL) AND (Cust_Ship_To_Name = @Original_Cust_Ship_To_Name OR @Original_Cust_S" +
        //        "hip_To_Name IS NULL AND Cust_Ship_To_Name IS NULL) AND (Cust_Ship_To_State = @Or" +
        //        "iginal_Cust_Ship_To_State OR @Original_Cust_Ship_To_State IS NULL AND Cust_Ship_" +
        //        "To_State IS NULL) AND (Cust_Ship_To_Zip_Code = @Original_Cust_Ship_To_Zip_Code O" +
        //        "R @Original_Cust_Ship_To_Zip_Code IS NULL AND Cust_Ship_To_Zip_Code IS NULL) AND" +
        //        " (Cust_State = @Original_Cust_State OR @Original_Cust_State IS NULL AND Cust_Sta" +
        //        "te IS NULL) AND (Cust_Zip_Code = @Original_Cust_Zip_Code OR @Original_Cust_Zip_C" +
        //        "ode IS NULL AND Cust_Zip_Code IS NULL) AND (Dealer_Code = @Original_Dealer_Code " +
        //        "OR @Original_Dealer_Code IS NULL AND Dealer_Code IS NULL) AND (Dealer_Direct = @" +
        //        "Original_Dealer_Direct OR @Original_Dealer_Direct IS NULL AND Dealer_Direct IS N" +
        //        "ULL) AND (Dealer_Order_Num = @Original_Dealer_Order_Num OR @Original_Dealer_Orde" +
        //        "r_Num IS NULL AND Dealer_Order_Num IS NULL) AND (Delivery_Arrival_Date = @Origin" +
        //        "al_Delivery_Arrival_Date OR @Original_Delivery_Arrival_Date IS NULL AND Delivery" +
        //        "_Arrival_Date IS NULL) AND (Delivery_Arrival_Time = @Original_Delivery_Arrival_T" +
        //        "ime OR @Original_Delivery_Arrival_Time IS NULL AND Delivery_Arrival_Time IS NULL" +
        //        ") AND (Delvr_Addr1 = @Original_Delvr_Addr1 OR @Original_Delvr_Addr1 IS NULL AND " +
        //        "Delvr_Addr1 IS NULL) AND (Delvr_Addr2 = @Original_Delvr_Addr2 OR @Original_Delvr" +
        //        "_Addr2 IS NULL AND Delvr_Addr2 IS NULL) AND (Delvr_Addr3 = @Original_Delvr_Addr3" +
        //        " OR @Original_Delvr_Addr3 IS NULL AND Delvr_Addr3 IS NULL) AND (Delvr_Name = @Or" +
        //        "iginal_Delvr_Name OR @Original_Delvr_Name IS NULL AND Delvr_Name IS NULL) AND (D" +
        //        "epart_Time = @Original_Depart_Time OR @Original_Depart_Time IS NULL AND Depart_T" +
        //        "ime IS NULL) AND (Dock_Code = @Original_Dock_Code OR @Original_Dock_Code IS NULL" +
        //        " AND Dock_Code IS NULL) AND (Draw_Rev_Num = @Original_Draw_Rev_Num OR @Original_" +
        //        "Draw_Rev_Num IS NULL AND Draw_Rev_Num IS NULL) AND (Equipment_Code = @Original_E" +
        //        "quipment_Code OR @Original_Equipment_Code IS NULL AND Equipment_Code IS NULL) AN" +
        //        "D (Export_Paper = @Original_Export_Paper OR @Original_Export_Paper IS NULL AND E" +
        //        "xport_Paper IS NULL) AND (File_Id = @Original_File_Id OR @Original_File_Id IS NU" +
        //        "LL AND File_Id IS NULL) AND (Final_Dest = @Original_Final_Dest OR @Original_Fina" +
        //        "l_Dest IS NULL AND Final_Dest IS NULL) AND (Freight = @Original_Freight OR @Orig" +
        //        "inal_Freight IS NULL AND Freight IS NULL) AND (Handling = @Original_Handling OR " +
        //        "@Original_Handling IS NULL AND Handling IS NULL) AND (Invoice_Num = @Original_In" +
        //        "voice_Num) AND (Kanban = @Original_Kanban OR @Original_Kanban IS NULL AND Kanban" +
        //        " IS NULL) AND (Line_Feed = @Original_Line_Feed OR @Original_Line_Feed IS NULL AN" +
        //        "D Line_Feed IS NULL) AND (Lines = @Original_Lines OR @Original_Lines IS NULL AND" +
        //        " Lines IS NULL) AND (Mfg_Source = @Original_Mfg_Source OR @Original_Mfg_Source I" +
        //        "S NULL AND Mfg_Source IS NULL) AND (Mixed_Master_Serial_Num = @Original_Mixed_Ma" +
        //        "ster_Serial_Num OR @Original_Mixed_Master_Serial_Num IS NULL AND Mixed_Master_Se" +
        //        "rial_Num IS NULL) AND (Order_Num = @Original_Order_Num OR @Original_Order_Num IS" +
        //        " NULL AND Order_Num IS NULL) AND (Other = @Original_Other OR @Original_Other IS " +
        //        "NULL AND Other IS NULL) AND (Payment_Method = @Original_Payment_Method OR @Origi" +
        //        "nal_Payment_Method IS NULL AND Payment_Method IS NULL) AND (Plant_Code = @Origin" +
        //        "al_Plant_Code OR @Original_Plant_Code IS NULL AND Plant_Code IS NULL) AND (Pool_" +
        //        "Point = @Original_Pool_Point OR @Original_Pool_Point IS NULL AND Pool_Point IS N" +
        //        "ULL) AND (Premium_Trans = @Original_Premium_Trans OR @Original_Premium_Trans IS " +
        //        "NULL AND Premium_Trans IS NULL) AND (Prt_Bol = @Original_Prt_Bol OR @Original_Pr" +
        //        "t_Bol IS NULL AND Prt_Bol IS NULL) AND (Prt_Export_Paper = @Original_Prt_Export_" +
        //        "Paper OR @Original_Prt_Export_Paper IS NULL AND Prt_Export_Paper IS NULL) AND (P" +
        //        "rt_Invoice = @Original_Prt_Invoice OR @Original_Prt_Invoice IS NULL AND Prt_Invo" +
        //        "ice IS NULL) AND (Prt_Shipper = @Original_Prt_Shipper OR @Original_Prt_Shipper I" +
        //        "S NULL AND Prt_Shipper IS NULL) AND (Ready_To_Send = @Original_Ready_To_Send OR " +
        //        "@Original_Ready_To_Send IS NULL AND Ready_To_Send IS NULL) AND (Sales_Tax = @Ori" +
        //        "ginal_Sales_Tax OR @Original_Sales_Tax IS NULL AND Sales_Tax IS NULL) AND (Send_" +
        //        "Asn = @Original_Send_Asn OR @Original_Send_Asn IS NULL AND Send_Asn IS NULL) AND" +
        //        " (Service_Plant = @Original_Service_Plant OR @Original_Service_Plant IS NULL AND" +
        //        " Service_Plant IS NULL) AND (Setup_Charge = @Original_Setup_Charge OR @Original_" +
        //        "Setup_Charge IS NULL AND Setup_Charge IS NULL) AND (Ship_Code = @Original_Ship_C" +
        //        "ode OR @Original_Ship_Code IS NULL AND Ship_Code IS NULL) AND (Ship_Date = @Orig" +
        //        "inal_Ship_Date) AND (Ship_Method = @Original_Ship_Method OR @Original_Ship_Metho" +
        //        "d IS NULL AND Ship_Method IS NULL) AND (Ship_Method_Desc = @Original_Ship_Method" +
        //        "_Desc OR @Original_Ship_Method_Desc IS NULL AND Ship_Method_Desc IS NULL) AND (S" +
        //        "hip_To = @Original_Ship_To OR @Original_Ship_To IS NULL AND Ship_To IS NULL) AND" +
        //        " (Ship_Via_Code = @Original_Ship_Via_Code OR @Original_Ship_Via_Code IS NULL AND" +
        //        " Ship_Via_Code IS NULL) AND (Ship_Via_Desc = @Original_Ship_Via_Desc OR @Origina" +
        //        "l_Ship_Via_Desc IS NULL AND Ship_Via_Desc IS NULL) AND (Sli_Number = @Original_S" +
        //        "li_Number OR @Original_Sli_Number IS NULL AND Sli_Number IS NULL) AND (Source = " +
        //        "@Original_Source OR @Original_Source IS NULL AND Source IS NULL) AND (Sub_Total " +
        //        "= @Original_Sub_Total OR @Original_Sub_Total IS NULL AND Sub_Total IS NULL) AND " +
        //        "(Supplier = @Original_Supplier OR @Original_Supplier IS NULL AND Supplier IS NUL" +
        //        "L) AND (Term_Code = @Original_Term_Code OR @Original_Term_Code IS NULL AND Term_" +
        //        "Code IS NULL) AND (Term_Desc = @Original_Term_Desc OR @Original_Term_Desc IS NUL" +
        //        "L AND Term_Desc IS NULL) AND (Total = @Original_Total OR @Original_Total IS NULL" +
        //        " AND Total IS NULL) AND (Total_Containers = @Original_Total_Containers OR @Origi" +
        //        "nal_Total_Containers IS NULL AND Total_Containers IS NULL) AND (Total_Gross_Weig" +
        //        "ht = @Original_Total_Gross_Weight OR @Original_Total_Gross_Weight IS NULL AND To" +
        //        "tal_Gross_Weight IS NULL) AND (Total_Prim_Containers = @Original_Total_Prim_Cont" +
        //        "ainers OR @Original_Total_Prim_Containers IS NULL AND Total_Prim_Containers IS N" +
        //        "ULL) AND (Total_Sec_Containers = @Original_Total_Sec_Containers OR @Original_Tot" +
        //        "al_Sec_Containers IS NULL AND Total_Sec_Containers IS NULL) AND (Trailer_Num = @" +
        //        "Original_Trailer_Num OR @Original_Trailer_Num IS NULL AND Trailer_Num IS NULL) A" +
        //        "ND (Window_Time = @Original_Window_Time OR @Original_Window_Time IS NULL AND Win" +
        //        "dow_Time IS NULL)";
        //    this.sqlDeleteCommand4.Connection = this.conn;
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Actual_Ship_Date", System.Data.SqlDbType.DateTime, 8, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Actual_Ship_Date", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Shipper_Num", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Shipper_Num", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Abbr_Plt_Name", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Abbr_Plt_Name", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Aetc_Code", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Aetc_Code", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Aetc_Num", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Aetc_Num", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Aiag_Asn_Flag", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Aiag_Asn_Flag", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Airbill_Tracking_Num", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Airbill_Tracking_Num", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Asn_Deliver", System.Data.SqlDbType.VarChar, 12, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Asn_Deliver", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Asn_Destination", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Asn_Destination", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Asn_Flag", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Asn_Flag", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Asn_Mode", System.Data.SqlDbType.VarChar, 3, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Asn_Mode", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Asn_Pickup", System.Data.SqlDbType.VarChar, 12, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Asn_Pickup", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Asn_Plant", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Asn_Plant", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Asn_Supplier", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Asn_Supplier", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Bol_Msg_Cd", System.Data.SqlDbType.VarChar, 2, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Bol_Msg_Cd", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Bol_Num", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Bol_Num", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Broker_Carrier", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Broker_Carrier", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Broker_Scac_Code", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Broker_Scac_Code", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Carrier_Addr1", System.Data.SqlDbType.VarChar, 30, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Carrier_Addr1", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Carrier_Addr2", System.Data.SqlDbType.VarChar, 30, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Carrier_Addr2", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Carrier_Pro_Num", System.Data.SqlDbType.VarChar, 12, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Carrier_Pro_Num", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Consigned_To", System.Data.SqlDbType.VarChar, 30, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Consigned_To", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Consignee_Code", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Consignee_Code", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Consolidate", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Consolidate", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Container_Weight", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Container_Weight", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Create_Trans_Set", System.Data.SqlDbType.VarChar, 3, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Create_Trans_Set", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Cust_Addr1", System.Data.SqlDbType.VarChar, 35, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Cust_Addr1", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Cust_Addr2", System.Data.SqlDbType.VarChar, 35, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Cust_Addr2", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Cust_City", System.Data.SqlDbType.VarChar, 25, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Cust_City", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Cust_Code", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Cust_Code", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Cust_Name", System.Data.SqlDbType.VarChar, 35, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Cust_Name", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Cust_Ship_To_Addr1", System.Data.SqlDbType.VarChar, 35, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Cust_Ship_To_Addr1", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Cust_Ship_To_Addr2", System.Data.SqlDbType.VarChar, 35, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Cust_Ship_To_Addr2", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Cust_Ship_To_City", System.Data.SqlDbType.VarChar, 25, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Cust_Ship_To_City", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Cust_Ship_To_Name", System.Data.SqlDbType.VarChar, 35, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Cust_Ship_To_Name", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Cust_Ship_To_State", System.Data.SqlDbType.VarChar, 6, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Cust_Ship_To_State", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Cust_Ship_To_Zip_Code", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Cust_Ship_To_Zip_Code", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Cust_State", System.Data.SqlDbType.VarChar, 2, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Cust_State", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Cust_Zip_Code", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Cust_Zip_Code", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Dealer_Code", System.Data.SqlDbType.VarChar, 12, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Dealer_Code", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Dealer_Direct", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Dealer_Direct", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Dealer_Order_Num", System.Data.SqlDbType.VarChar, 12, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Dealer_Order_Num", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Delivery_Arrival_Date", System.Data.SqlDbType.DateTime, 8, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Delivery_Arrival_Date", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Delivery_Arrival_Time", System.Data.SqlDbType.DateTime, 8, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Delivery_Arrival_Time", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Delvr_Addr1", System.Data.SqlDbType.VarChar, 30, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Delvr_Addr1", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Delvr_Addr2", System.Data.SqlDbType.VarChar, 30, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Delvr_Addr2", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Delvr_Addr3", System.Data.SqlDbType.VarChar, 30, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Delvr_Addr3", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Delvr_Name", System.Data.SqlDbType.VarChar, 30, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Delvr_Name", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Depart_Time", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Depart_Time", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Dock_Code", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Dock_Code", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Draw_Rev_Num", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Draw_Rev_Num", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Equipment_Code", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Equipment_Code", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Export_Paper", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Export_Paper", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_File_Id", System.Data.SqlDbType.Int, 4, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "File_Id", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Final_Dest", System.Data.SqlDbType.VarChar, 12, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Final_Dest", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Freight", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Freight", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Handling", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Handling", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Invoice_Num", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Invoice_Num", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Kanban", System.Data.SqlDbType.VarChar, 12, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Kanban", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Line_Feed", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Line_Feed", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Lines", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Lines", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Mfg_Source", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Mfg_Source", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Mixed_Master_Serial_Num", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Mixed_Master_Serial_Num", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Order_Num", System.Data.SqlDbType.VarChar, 16, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Order_Num", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Other", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Other", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Payment_Method", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Payment_Method", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Plant_Code", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Plant_Code", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Pool_Point", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Pool_Point", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Premium_Trans", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Premium_Trans", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Prt_Bol", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Prt_Bol", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Prt_Export_Paper", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Prt_Export_Paper", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Prt_Invoice", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Prt_Invoice", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Prt_Shipper", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Prt_Shipper", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Ready_To_Send", System.Data.SqlDbType.VarChar, 5, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Ready_To_Send", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Sales_Tax", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Sales_Tax", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Send_Asn", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Send_Asn", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Service_Plant", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Service_Plant", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Setup_Charge", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Setup_Charge", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Ship_Code", System.Data.SqlDbType.VarChar, 4, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Ship_Code", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Ship_Date", System.Data.SqlDbType.DateTime, 8, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Ship_Date", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Ship_Method", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Ship_Method", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Ship_Method_Desc", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Ship_Method_Desc", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Ship_To", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Ship_To", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Ship_Via_Code", System.Data.SqlDbType.VarChar, 2, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Ship_Via_Code", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Ship_Via_Desc", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Ship_Via_Desc", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Sli_Number", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Sli_Number", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Source", System.Data.SqlDbType.VarChar, 12, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Source", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Sub_Total", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Sub_Total", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Supplier", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Supplier", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Term_Code", System.Data.SqlDbType.VarChar, 2, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Term_Code", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Term_Desc", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Term_Desc", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Total", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Total", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Total_Containers", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Total_Containers", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Total_Gross_Weight", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Total_Gross_Weight", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Total_Prim_Containers", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Total_Prim_Containers", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Total_Sec_Containers", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Total_Sec_Containers", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Trailer_Num", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Trailer_Num", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Window_Time", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Window_Time", System.Data.DataRowVersion.Original, null));
        //    // 
        //    // sqlInsertCommand4
        //    // 
        //    this.sqlInsertCommand4.CommandText = "INSERT INTO EDI10006(Actual_Ship_Date, Shipper_Num, Invoice_Num, Ship_Date, Suppl" +
        //        "ier, Bol_Num, Cust_Code, Cust_Name, Cust_Addr1, Cust_Addr2, Cust_City, Cust_Stat" +
        //        "e, Cust_Zip_Code, Ship_To, Cust_Ship_To_Name, Cust_Ship_To_Addr1, Cust_Ship_To_A" +
        //        "ddr2, Cust_Ship_To_City, Cust_Ship_To_State, Cust_Ship_To_Zip_Code, Carrier_Addr" +
        //        "1, Carrier_Addr2, Ship_Via_Code, Ship_Via_Desc, Term_Code, Term_Desc, Mfg_Source" +
        //        ", Asn_Destination, Asn_Mode, Source, Container_Weight, Total_Containers, Total_G" +
        //        "ross_Weight, Sales_Tax, Freight, Handling, Setup_Charge, Sub_Total, Other, Total" +
        //        ", Lines, Ship_Code, Total_Prim_Containers, Total_Sec_Containers, Bol_Msg_Cd, Asn" +
        //        "_Flag, Asn_Supplier, Asn_Pickup, Asn_Deliver, Abbr_Plt_Name, Consignee_Code, Con" +
        //        "signed_To, Delvr_Name, Delvr_Addr1, Delvr_Addr2, Delvr_Addr3, Consolidate, Aiag_" +
        //        "Asn_Flag, Ship_Method, Ship_Method_Desc, Asn_Plant, Prt_Shipper, Prt_Bol, Prt_In" +
        //        "voice, Prt_Export_Paper, Send_Asn, Export_Paper, Premium_Trans, Window_Time, Dep" +
        //        "art_Time, Pool_Point, Dealer_Direct, Dealer_Order_Num, Dealer_Code, Carrier_Pro_" +
        //        "Num, Broker_Carrier, Broker_Scac_Code, Trailer_Num, Airbill_Tracking_Num, Dock_C" +
        //        "ode, Line_Feed, Kanban, Plant_Code, Final_Dest, Mixed_Master_Serial_Num, Aetc_Nu" +
        //        "m, Aetc_Code, Payment_Method, Order_Num, Delivery_Arrival_Date, Delivery_Arrival" +
        //        "_Time, File_Id, Ready_To_Send, Create_Trans_Set, Equipment_Code, Service_Plant, " +
        //        "Sli_Number, Draw_Rev_Num) VALUES (@Actual_Ship_Date, @Shipper_Num, @Invoice_Num," +
        //        " @Ship_Date, @Supplier, @Bol_Num, @Cust_Code, @Cust_Name, @Cust_Addr1, @Cust_Add" +
        //        "r2, @Cust_City, @Cust_State, @Cust_Zip_Code, @Ship_To, @Cust_Ship_To_Name, @Cust" +
        //        "_Ship_To_Addr1, @Cust_Ship_To_Addr2, @Cust_Ship_To_City, @Cust_Ship_To_State, @C" +
        //        "ust_Ship_To_Zip_Code, @Carrier_Addr1, @Carrier_Addr2, @Ship_Via_Code, @Ship_Via_" +
        //        "Desc, @Term_Code, @Term_Desc, @Mfg_Source, @Asn_Destination, @Asn_Mode, @Source," +
        //        " @Container_Weight, @Total_Containers, @Total_Gross_Weight, @Sales_Tax, @Freight" +
        //        ", @Handling, @Setup_Charge, @Sub_Total, @Other, @Total, @Lines, @Ship_Code, @Tot" +
        //        "al_Prim_Containers, @Total_Sec_Containers, @Bol_Msg_Cd, @Asn_Flag, @Asn_Supplier" +
        //        ", @Asn_Pickup, @Asn_Deliver, @Abbr_Plt_Name, @Consignee_Code, @Consigned_To, @De" +
        //        "lvr_Name, @Delvr_Addr1, @Delvr_Addr2, @Delvr_Addr3, @Consolidate, @Aiag_Asn_Flag" +
        //        ", @Ship_Method, @Ship_Method_Desc, @Asn_Plant, @Prt_Shipper, @Prt_Bol, @Prt_Invo" +
        //        "ice, @Prt_Export_Paper, @Send_Asn, @Export_Paper, @Premium_Trans, @Window_Time, " +
        //        "@Depart_Time, @Pool_Point, @Dealer_Direct, @Dealer_Order_Num, @Dealer_Code, @Car" +
        //        "rier_Pro_Num, @Broker_Carrier, @Broker_Scac_Code, @Trailer_Num, @Airbill_Trackin" +
        //        "g_Num, @Dock_Code, @Line_Feed, @Kanban, @Plant_Code, @Final_Dest, @Mixed_Master_" +
        //        "Serial_Num, @Aetc_Num, @Aetc_Code, @Payment_Method, @Order_Num, @Delivery_Arriva" +
        //        "l_Date, @Delivery_Arrival_Time, @File_Id, @Ready_To_Send, @Create_Trans_Set, @Eq" +
        //        "uipment_Code, @Service_Plant, @Sli_Number, @Draw_Rev_Num); SELECT Actual_Ship_Da" +
        //        "te, Shipper_Num, Invoice_Num, Ship_Date, Supplier, Bol_Num, Cust_Code, Cust_Name" +
        //        ", Cust_Addr1, Cust_Addr2, Cust_City, Cust_State, Cust_Zip_Code, Ship_To, Cust_Sh" +
        //        "ip_To_Name, Cust_Ship_To_Addr1, Cust_Ship_To_Addr2, Cust_Ship_To_City, Cust_Ship" +
        //        "_To_State, Cust_Ship_To_Zip_Code, Carrier_Addr1, Carrier_Addr2, Ship_Via_Code, S" +
        //        "hip_Via_Desc, Term_Code, Term_Desc, Mfg_Source, Asn_Destination, Asn_Mode, Sourc" +
        //        "e, Container_Weight, Total_Containers, Total_Gross_Weight, Sales_Tax, Freight, H" +
        //        "andling, Setup_Charge, Sub_Total, Other, Total, Lines, Ship_Code, Total_Prim_Con" +
        //        "tainers, Total_Sec_Containers, Bol_Msg_Cd, Asn_Flag, Asn_Supplier, Asn_Pickup, A" +
        //        "sn_Deliver, Abbr_Plt_Name, Consignee_Code, Consigned_To, Delvr_Name, Delvr_Addr1" +
        //        ", Delvr_Addr2, Delvr_Addr3, Consolidate, Aiag_Asn_Flag, Ship_Method, Ship_Method" +
        //        "_Desc, Asn_Plant, Prt_Shipper, Prt_Bol, Prt_Invoice, Prt_Export_Paper, Send_Asn," +
        //        " Export_Paper, Premium_Trans, Window_Time, Depart_Time, Pool_Point, Dealer_Direc" +
        //        "t, Dealer_Order_Num, Dealer_Code, Carrier_Pro_Num, Broker_Carrier, Broker_Scac_C" +
        //        "ode, Trailer_Num, Airbill_Tracking_Num, Dock_Code, Line_Feed, Kanban, Plant_Code" +
        //        ", Final_Dest, Mixed_Master_Serial_Num, Aetc_Num, Aetc_Code, Payment_Method, Orde" +
        //        "r_Num, Delivery_Arrival_Date, Delivery_Arrival_Time, File_Id, Ready_To_Send, Cre" +
        //        "ate_Trans_Set, Equipment_Code, Service_Plant, Sli_Number, Draw_Rev_Num FROM EDI1" +
        //        "0006 WHERE (Actual_Ship_Date = @Actual_Ship_Date) AND (Shipper_Num = @Shipper_Nu" +
        //        "m)";
        //    this.sqlInsertCommand4.Connection = this.conn;
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Actual_Ship_Date", System.Data.SqlDbType.DateTime, 8, "Actual_Ship_Date"));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Shipper_Num", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Shipper_Num", System.Data.DataRowVersion.Current, null));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Invoice_Num", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Invoice_Num", System.Data.DataRowVersion.Current, null));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Ship_Date", System.Data.SqlDbType.DateTime, 8, "Ship_Date"));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Supplier", System.Data.SqlDbType.VarChar, 15, "Supplier"));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Bol_Num", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Bol_Num", System.Data.DataRowVersion.Current, null));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Cust_Code", System.Data.SqlDbType.VarChar, 10, "Cust_Code"));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Cust_Name", System.Data.SqlDbType.VarChar, 35, "Cust_Name"));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Cust_Addr1", System.Data.SqlDbType.VarChar, 35, "Cust_Addr1"));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Cust_Addr2", System.Data.SqlDbType.VarChar, 35, "Cust_Addr2"));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Cust_City", System.Data.SqlDbType.VarChar, 25, "Cust_City"));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Cust_State", System.Data.SqlDbType.VarChar, 2, "Cust_State"));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Cust_Zip_Code", System.Data.SqlDbType.VarChar, 10, "Cust_Zip_Code"));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Ship_To", System.Data.SqlDbType.VarChar, 15, "Ship_To"));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Cust_Ship_To_Name", System.Data.SqlDbType.VarChar, 35, "Cust_Ship_To_Name"));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Cust_Ship_To_Addr1", System.Data.SqlDbType.VarChar, 35, "Cust_Ship_To_Addr1"));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Cust_Ship_To_Addr2", System.Data.SqlDbType.VarChar, 35, "Cust_Ship_To_Addr2"));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Cust_Ship_To_City", System.Data.SqlDbType.VarChar, 25, "Cust_Ship_To_City"));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Cust_Ship_To_State", System.Data.SqlDbType.VarChar, 6, "Cust_Ship_To_State"));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Cust_Ship_To_Zip_Code", System.Data.SqlDbType.VarChar, 10, "Cust_Ship_To_Zip_Code"));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Carrier_Addr1", System.Data.SqlDbType.VarChar, 30, "Carrier_Addr1"));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Carrier_Addr2", System.Data.SqlDbType.VarChar, 30, "Carrier_Addr2"));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Ship_Via_Code", System.Data.SqlDbType.VarChar, 2, "Ship_Via_Code"));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Ship_Via_Desc", System.Data.SqlDbType.VarChar, 15, "Ship_Via_Desc"));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Term_Code", System.Data.SqlDbType.VarChar, 2, "Term_Code"));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Term_Desc", System.Data.SqlDbType.VarChar, 15, "Term_Desc"));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Mfg_Source", System.Data.SqlDbType.VarChar, 15, "Mfg_Source"));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Asn_Destination", System.Data.SqlDbType.VarChar, 15, "Asn_Destination"));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Asn_Mode", System.Data.SqlDbType.VarChar, 3, "Asn_Mode"));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Source", System.Data.SqlDbType.VarChar, 12, "Source"));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Container_Weight", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Container_Weight", System.Data.DataRowVersion.Current, null));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Total_Containers", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Total_Containers", System.Data.DataRowVersion.Current, null));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Total_Gross_Weight", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Total_Gross_Weight", System.Data.DataRowVersion.Current, null));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Sales_Tax", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Sales_Tax", System.Data.DataRowVersion.Current, null));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Freight", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Freight", System.Data.DataRowVersion.Current, null));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Handling", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Handling", System.Data.DataRowVersion.Current, null));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Setup_Charge", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Setup_Charge", System.Data.DataRowVersion.Current, null));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Sub_Total", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Sub_Total", System.Data.DataRowVersion.Current, null));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Other", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Other", System.Data.DataRowVersion.Current, null));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Total", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Total", System.Data.DataRowVersion.Current, null));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Lines", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Lines", System.Data.DataRowVersion.Current, null));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Ship_Code", System.Data.SqlDbType.VarChar, 4, "Ship_Code"));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Total_Prim_Containers", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Total_Prim_Containers", System.Data.DataRowVersion.Current, null));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Total_Sec_Containers", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Total_Sec_Containers", System.Data.DataRowVersion.Current, null));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Bol_Msg_Cd", System.Data.SqlDbType.VarChar, 2, "Bol_Msg_Cd"));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Asn_Flag", System.Data.SqlDbType.VarChar, 1, "Asn_Flag"));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Asn_Supplier", System.Data.SqlDbType.VarChar, 15, "Asn_Supplier"));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Asn_Pickup", System.Data.SqlDbType.VarChar, 12, "Asn_Pickup"));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Asn_Deliver", System.Data.SqlDbType.VarChar, 12, "Asn_Deliver"));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Abbr_Plt_Name", System.Data.SqlDbType.VarChar, 15, "Abbr_Plt_Name"));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Consignee_Code", System.Data.SqlDbType.VarChar, 15, "Consignee_Code"));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Consigned_To", System.Data.SqlDbType.VarChar, 30, "Consigned_To"));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Delvr_Name", System.Data.SqlDbType.VarChar, 30, "Delvr_Name"));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Delvr_Addr1", System.Data.SqlDbType.VarChar, 30, "Delvr_Addr1"));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Delvr_Addr2", System.Data.SqlDbType.VarChar, 30, "Delvr_Addr2"));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Delvr_Addr3", System.Data.SqlDbType.VarChar, 30, "Delvr_Addr3"));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Consolidate", System.Data.SqlDbType.VarChar, 1, "Consolidate"));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Aiag_Asn_Flag", System.Data.SqlDbType.VarChar, 1, "Aiag_Asn_Flag"));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Ship_Method", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Ship_Method", System.Data.DataRowVersion.Current, null));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Ship_Method_Desc", System.Data.SqlDbType.VarChar, 10, "Ship_Method_Desc"));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Asn_Plant", System.Data.SqlDbType.VarChar, 15, "Asn_Plant"));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Prt_Shipper", System.Data.SqlDbType.VarChar, 1, "Prt_Shipper"));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Prt_Bol", System.Data.SqlDbType.VarChar, 1, "Prt_Bol"));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Prt_Invoice", System.Data.SqlDbType.VarChar, 1, "Prt_Invoice"));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Prt_Export_Paper", System.Data.SqlDbType.VarChar, 1, "Prt_Export_Paper"));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Send_Asn", System.Data.SqlDbType.VarChar, 1, "Send_Asn"));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Export_Paper", System.Data.SqlDbType.VarChar, 1, "Export_Paper"));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Premium_Trans", System.Data.SqlDbType.VarChar, 1, "Premium_Trans"));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Window_Time", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Window_Time", System.Data.DataRowVersion.Current, null));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Depart_Time", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Depart_Time", System.Data.DataRowVersion.Current, null));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Pool_Point", System.Data.SqlDbType.VarChar, 15, "Pool_Point"));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Dealer_Direct", System.Data.SqlDbType.VarChar, 1, "Dealer_Direct"));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Dealer_Order_Num", System.Data.SqlDbType.VarChar, 12, "Dealer_Order_Num"));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Dealer_Code", System.Data.SqlDbType.VarChar, 12, "Dealer_Code"));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Carrier_Pro_Num", System.Data.SqlDbType.VarChar, 12, "Carrier_Pro_Num"));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Broker_Carrier", System.Data.SqlDbType.VarChar, 1, "Broker_Carrier"));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Broker_Scac_Code", System.Data.SqlDbType.VarChar, 10, "Broker_Scac_Code"));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Trailer_Num", System.Data.SqlDbType.VarChar, 10, "Trailer_Num"));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Airbill_Tracking_Num", System.Data.SqlDbType.VarChar, 10, "Airbill_Tracking_Num"));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Dock_Code", System.Data.SqlDbType.VarChar, 10, "Dock_Code"));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Line_Feed", System.Data.SqlDbType.VarChar, 10, "Line_Feed"));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Kanban", System.Data.SqlDbType.VarChar, 12, "Kanban"));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Plant_Code", System.Data.SqlDbType.VarChar, 10, "Plant_Code"));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Final_Dest", System.Data.SqlDbType.VarChar, 12, "Final_Dest"));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Mixed_Master_Serial_Num", System.Data.SqlDbType.VarChar, 10, "Mixed_Master_Serial_Num"));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Aetc_Num", System.Data.SqlDbType.VarChar, 10, "Aetc_Num"));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Aetc_Code", System.Data.SqlDbType.VarChar, 10, "Aetc_Code"));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Payment_Method", System.Data.SqlDbType.VarChar, 10, "Payment_Method"));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Order_Num", System.Data.SqlDbType.VarChar, 16, "Order_Num"));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Delivery_Arrival_Date", System.Data.SqlDbType.DateTime, 8, "Delivery_Arrival_Date"));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Delivery_Arrival_Time", System.Data.SqlDbType.DateTime, 8, "Delivery_Arrival_Time"));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@File_Id", System.Data.SqlDbType.Int, 4, "File_Id"));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Ready_To_Send", System.Data.SqlDbType.VarChar, 5, "Ready_To_Send"));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Create_Trans_Set", System.Data.SqlDbType.VarChar, 3, "Create_Trans_Set"));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Equipment_Code", System.Data.SqlDbType.VarChar, 10, "Equipment_Code"));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Service_Plant", System.Data.SqlDbType.VarChar, 1, "Service_Plant"));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Sli_Number", System.Data.SqlDbType.VarChar, 10, "Sli_Number"));
        //    this.sqlInsertCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Draw_Rev_Num", System.Data.SqlDbType.VarChar, 10, "Draw_Rev_Num"));
        //    // 
        //    // sqlSelectCommand3
        //    // 
        //    this.sqlSelectCommand3.CommandText = @"SELECT Actual_Ship_Date, Shipper_Num, Invoice_Num, Ship_Date, Supplier, Bol_Num, Cust_Code, Cust_Name, Cust_Addr1, Cust_Addr2, Cust_City, Cust_State, Cust_Zip_Code, Ship_To, Cust_Ship_To_Name, Cust_Ship_To_Addr1, Cust_Ship_To_Addr2, Cust_Ship_To_City, Cust_Ship_To_State, Cust_Ship_To_Zip_Code, Carrier_Addr1, Carrier_Addr2, Ship_Via_Code, Ship_Via_Desc, Term_Code, Term_Desc, Mfg_Source, Asn_Destination, Asn_Mode, Source, Container_Weight, Total_Containers, Total_Gross_Weight, Sales_Tax, Freight, Handling, Setup_Charge, Sub_Total, Other, Total, Lines, Ship_Code, Total_Prim_Containers, Total_Sec_Containers, Bol_Msg_Cd, Asn_Flag, Asn_Supplier, Asn_Pickup, Asn_Deliver, Abbr_Plt_Name, Consignee_Code, Consigned_To, Delvr_Name, Delvr_Addr1, Delvr_Addr2, Delvr_Addr3, Consolidate, Aiag_Asn_Flag, Ship_Method, Ship_Method_Desc, Asn_Plant, Prt_Shipper, Prt_Bol, Prt_Invoice, Prt_Export_Paper, Send_Asn, Export_Paper, Premium_Trans, Window_Time, Depart_Time, Pool_Point, Dealer_Direct, Dealer_Order_Num, Dealer_Code, Carrier_Pro_Num, Broker_Carrier, Broker_Scac_Code, Trailer_Num, Airbill_Tracking_Num, Dock_Code, Line_Feed, Kanban, Plant_Code, Final_Dest, Mixed_Master_Serial_Num, Aetc_Num, Aetc_Code, Payment_Method, Order_Num, Delivery_Arrival_Date, Delivery_Arrival_Time, File_Id, Ready_To_Send, Create_Trans_Set, Equipment_Code, Service_Plant, Sli_Number, Draw_Rev_Num FROM EDI10006 WHERE (Shipper_Num = @Shipper_Num)";
        //    this.sqlSelectCommand3.Connection = this.conn;
        //    this.sqlSelectCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Shipper_Num", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Shipper_Num", System.Data.DataRowVersion.Current, null));
        //    // 
        //    // sqlUpdateCommand4
        //    // 
        //    this.sqlUpdateCommand4.CommandText = "UPDATE EDI10006 SET Actual_Ship_Date = @Actual_Ship_Date, Shipper_Num = @Shipper_" +
        //        "Num, Invoice_Num = @Invoice_Num, Ship_Date = @Ship_Date, Supplier = @Supplier, B" +
        //        "ol_Num = @Bol_Num, Cust_Code = @Cust_Code, Cust_Name = @Cust_Name, Cust_Addr1 = " +
        //        "@Cust_Addr1, Cust_Addr2 = @Cust_Addr2, Cust_City = @Cust_City, Cust_State = @Cus" +
        //        "t_State, Cust_Zip_Code = @Cust_Zip_Code, Ship_To = @Ship_To, Cust_Ship_To_Name =" +
        //        " @Cust_Ship_To_Name, Cust_Ship_To_Addr1 = @Cust_Ship_To_Addr1, Cust_Ship_To_Addr" +
        //        "2 = @Cust_Ship_To_Addr2, Cust_Ship_To_City = @Cust_Ship_To_City, Cust_Ship_To_St" +
        //        "ate = @Cust_Ship_To_State, Cust_Ship_To_Zip_Code = @Cust_Ship_To_Zip_Code, Carri" +
        //        "er_Addr1 = @Carrier_Addr1, Carrier_Addr2 = @Carrier_Addr2, Ship_Via_Code = @Ship" +
        //        "_Via_Code, Ship_Via_Desc = @Ship_Via_Desc, Term_Code = @Term_Code, Term_Desc = @" +
        //        "Term_Desc, Mfg_Source = @Mfg_Source, Asn_Destination = @Asn_Destination, Asn_Mod" +
        //        "e = @Asn_Mode, Source = @Source, Container_Weight = @Container_Weight, Total_Con" +
        //        "tainers = @Total_Containers, Total_Gross_Weight = @Total_Gross_Weight, Sales_Tax" +
        //        " = @Sales_Tax, Freight = @Freight, Handling = @Handling, Setup_Charge = @Setup_C" +
        //        "harge, Sub_Total = @Sub_Total, Other = @Other, Total = @Total, Lines = @Lines, S" +
        //        "hip_Code = @Ship_Code, Total_Prim_Containers = @Total_Prim_Containers, Total_Sec" +
        //        "_Containers = @Total_Sec_Containers, Bol_Msg_Cd = @Bol_Msg_Cd, Asn_Flag = @Asn_F" +
        //        "lag, Asn_Supplier = @Asn_Supplier, Asn_Pickup = @Asn_Pickup, Asn_Deliver = @Asn_" +
        //        "Deliver, Abbr_Plt_Name = @Abbr_Plt_Name, Consignee_Code = @Consignee_Code, Consi" +
        //        "gned_To = @Consigned_To, Delvr_Name = @Delvr_Name, Delvr_Addr1 = @Delvr_Addr1, D" +
        //        "elvr_Addr2 = @Delvr_Addr2, Delvr_Addr3 = @Delvr_Addr3, Consolidate = @Consolidat" +
        //        "e, Aiag_Asn_Flag = @Aiag_Asn_Flag, Ship_Method = @Ship_Method, Ship_Method_Desc " +
        //        "= @Ship_Method_Desc, Asn_Plant = @Asn_Plant, Prt_Shipper = @Prt_Shipper, Prt_Bol" +
        //        " = @Prt_Bol, Prt_Invoice = @Prt_Invoice, Prt_Export_Paper = @Prt_Export_Paper, S" +
        //        "end_Asn = @Send_Asn, Export_Paper = @Export_Paper, Premium_Trans = @Premium_Tran" +
        //        "s, Window_Time = @Window_Time, Depart_Time = @Depart_Time, Pool_Point = @Pool_Po" +
        //        "int, Dealer_Direct = @Dealer_Direct, Dealer_Order_Num = @Dealer_Order_Num, Deale" +
        //        "r_Code = @Dealer_Code, Carrier_Pro_Num = @Carrier_Pro_Num, Broker_Carrier = @Bro" +
        //        "ker_Carrier, Broker_Scac_Code = @Broker_Scac_Code, Trailer_Num = @Trailer_Num, A" +
        //        "irbill_Tracking_Num = @Airbill_Tracking_Num, Dock_Code = @Dock_Code, Line_Feed =" +
        //        " @Line_Feed, Kanban = @Kanban, Plant_Code = @Plant_Code, Final_Dest = @Final_Des" +
        //        "t, Mixed_Master_Serial_Num = @Mixed_Master_Serial_Num, Aetc_Num = @Aetc_Num, Aet" +
        //        "c_Code = @Aetc_Code, Payment_Method = @Payment_Method, Order_Num = @Order_Num, D" +
        //        "elivery_Arrival_Date = @Delivery_Arrival_Date, Delivery_Arrival_Time = @Delivery" +
        //        "_Arrival_Time, File_Id = @File_Id, Ready_To_Send = @Ready_To_Send, Create_Trans_" +
        //        "Set = @Create_Trans_Set, Equipment_Code = @Equipment_Code, Service_Plant = @Serv" +
        //        "ice_Plant, Sli_Number = @Sli_Number, Draw_Rev_Num = @Draw_Rev_Num WHERE (Actual_" +
        //        "Ship_Date = @Original_Actual_Ship_Date) AND (Shipper_Num = @Original_Shipper_Num" +
        //        ") AND (Abbr_Plt_Name = @Original_Abbr_Plt_Name OR @Original_Abbr_Plt_Name IS NUL" +
        //        "L AND Abbr_Plt_Name IS NULL) AND (Aetc_Code = @Original_Aetc_Code OR @Original_A" +
        //        "etc_Code IS NULL AND Aetc_Code IS NULL) AND (Aetc_Num = @Original_Aetc_Num OR @O" +
        //        "riginal_Aetc_Num IS NULL AND Aetc_Num IS NULL) AND (Aiag_Asn_Flag = @Original_Ai" +
        //        "ag_Asn_Flag OR @Original_Aiag_Asn_Flag IS NULL AND Aiag_Asn_Flag IS NULL) AND (A" +
        //        "irbill_Tracking_Num = @Original_Airbill_Tracking_Num OR @Original_Airbill_Tracki" +
        //        "ng_Num IS NULL AND Airbill_Tracking_Num IS NULL) AND (Asn_Deliver = @Original_As" +
        //        "n_Deliver OR @Original_Asn_Deliver IS NULL AND Asn_Deliver IS NULL) AND (Asn_Des" +
        //        "tination = @Original_Asn_Destination OR @Original_Asn_Destination IS NULL AND As" +
        //        "n_Destination IS NULL) AND (Asn_Flag = @Original_Asn_Flag OR @Original_Asn_Flag " +
        //        "IS NULL AND Asn_Flag IS NULL) AND (Asn_Mode = @Original_Asn_Mode OR @Original_As" +
        //        "n_Mode IS NULL AND Asn_Mode IS NULL) AND (Asn_Pickup = @Original_Asn_Pickup OR @" +
        //        "Original_Asn_Pickup IS NULL AND Asn_Pickup IS NULL) AND (Asn_Plant = @Original_A" +
        //        "sn_Plant OR @Original_Asn_Plant IS NULL AND Asn_Plant IS NULL) AND (Asn_Supplier" +
        //        " = @Original_Asn_Supplier OR @Original_Asn_Supplier IS NULL AND Asn_Supplier IS " +
        //        "NULL) AND (Bol_Msg_Cd = @Original_Bol_Msg_Cd OR @Original_Bol_Msg_Cd IS NULL AND" +
        //        " Bol_Msg_Cd IS NULL) AND (Bol_Num = @Original_Bol_Num OR @Original_Bol_Num IS NU" +
        //        "LL AND Bol_Num IS NULL) AND (Broker_Carrier = @Original_Broker_Carrier OR @Origi" +
        //        "nal_Broker_Carrier IS NULL AND Broker_Carrier IS NULL) AND (Broker_Scac_Code = @" +
        //        "Original_Broker_Scac_Code OR @Original_Broker_Scac_Code IS NULL AND Broker_Scac_" +
        //        "Code IS NULL) AND (Carrier_Addr1 = @Original_Carrier_Addr1 OR @Original_Carrier_" +
        //        "Addr1 IS NULL AND Carrier_Addr1 IS NULL) AND (Carrier_Addr2 = @Original_Carrier_" +
        //        "Addr2 OR @Original_Carrier_Addr2 IS NULL AND Carrier_Addr2 IS NULL) AND (Carrier" +
        //        "_Pro_Num = @Original_Carrier_Pro_Num OR @Original_Carrier_Pro_Num IS NULL AND Ca" +
        //        "rrier_Pro_Num IS NULL) AND (Consigned_To = @Original_Consigned_To OR @Original_C" +
        //        "onsigned_To IS NULL AND Consigned_To IS NULL) AND (Consignee_Code = @Original_Co" +
        //        "nsignee_Code OR @Original_Consignee_Code IS NULL AND Consignee_Code IS NULL) AND" +
        //        " (Consolidate = @Original_Consolidate OR @Original_Consolidate IS NULL AND Conso" +
        //        "lidate IS NULL) AND (Container_Weight = @Original_Container_Weight OR @Original_" +
        //        "Container_Weight IS NULL AND Container_Weight IS NULL) AND (Create_Trans_Set = @" +
        //        "Original_Create_Trans_Set OR @Original_Create_Trans_Set IS NULL AND Create_Trans" +
        //        "_Set IS NULL) AND (Cust_Addr1 = @Original_Cust_Addr1 OR @Original_Cust_Addr1 IS " +
        //        "NULL AND Cust_Addr1 IS NULL) AND (Cust_Addr2 = @Original_Cust_Addr2 OR @Original" +
        //        "_Cust_Addr2 IS NULL AND Cust_Addr2 IS NULL) AND (Cust_City = @Original_Cust_City" +
        //        " OR @Original_Cust_City IS NULL AND Cust_City IS NULL) AND (Cust_Code = @Origina" +
        //        "l_Cust_Code OR @Original_Cust_Code IS NULL AND Cust_Code IS NULL) AND (Cust_Name" +
        //        " = @Original_Cust_Name OR @Original_Cust_Name IS NULL AND Cust_Name IS NULL) AND" +
        //        " (Cust_Ship_To_Addr1 = @Original_Cust_Ship_To_Addr1 OR @Original_Cust_Ship_To_Ad" +
        //        "dr1 IS NULL AND Cust_Ship_To_Addr1 IS NULL) AND (Cust_Ship_To_Addr2 = @Original_" +
        //        "Cust_Ship_To_Addr2 OR @Original_Cust_Ship_To_Addr2 IS NULL AND Cust_Ship_To_Addr" +
        //        "2 IS NULL) AND (Cust_Ship_To_City = @Original_Cust_Ship_To_City OR @Original_Cus" +
        //        "t_Ship_To_City IS NULL AND Cust_Ship_To_City IS NULL) AND (Cust_Ship_To_Name = @" +
        //        "Original_Cust_Ship_To_Name OR @Original_Cust_Ship_To_Name IS NULL AND Cust_Ship_" +
        //        "To_Name IS NULL) AND (Cust_Ship_To_State = @Original_Cust_Ship_To_State OR @Orig" +
        //        "inal_Cust_Ship_To_State IS NULL AND Cust_Ship_To_State IS NULL) AND (Cust_Ship_T" +
        //        "o_Zip_Code = @Original_Cust_Ship_To_Zip_Code OR @Original_Cust_Ship_To_Zip_Code " +
        //        "IS NULL AND Cust_Ship_To_Zip_Code IS NULL) AND (Cust_State = @Original_Cust_Stat" +
        //        "e OR @Original_Cust_State IS NULL AND Cust_State IS NULL) AND (Cust_Zip_Code = @" +
        //        "Original_Cust_Zip_Code OR @Original_Cust_Zip_Code IS NULL AND Cust_Zip_Code IS N" +
        //        "ULL) AND (Dealer_Code = @Original_Dealer_Code OR @Original_Dealer_Code IS NULL A" +
        //        "ND Dealer_Code IS NULL) AND (Dealer_Direct = @Original_Dealer_Direct OR @Origina" +
        //        "l_Dealer_Direct IS NULL AND Dealer_Direct IS NULL) AND (Dealer_Order_Num = @Orig" +
        //        "inal_Dealer_Order_Num OR @Original_Dealer_Order_Num IS NULL AND Dealer_Order_Num" +
        //        " IS NULL) AND (Delivery_Arrival_Date = @Original_Delivery_Arrival_Date OR @Origi" +
        //        "nal_Delivery_Arrival_Date IS NULL AND Delivery_Arrival_Date IS NULL) AND (Delive" +
        //        "ry_Arrival_Time = @Original_Delivery_Arrival_Time OR @Original_Delivery_Arrival_" +
        //        "Time IS NULL AND Delivery_Arrival_Time IS NULL) AND (Delvr_Addr1 = @Original_Del" +
        //        "vr_Addr1 OR @Original_Delvr_Addr1 IS NULL AND Delvr_Addr1 IS NULL) AND (Delvr_Ad" +
        //        "dr2 = @Original_Delvr_Addr2 OR @Original_Delvr_Addr2 IS NULL AND Delvr_Addr2 IS " +
        //        "NULL) AND (Delvr_Addr3 = @Original_Delvr_Addr3 OR @Original_Delvr_Addr3 IS NULL " +
        //        "AND Delvr_Addr3 IS NULL) AND (Delvr_Name = @Original_Delvr_Name OR @Original_Del" +
        //        "vr_Name IS NULL AND Delvr_Name IS NULL) AND (Depart_Time = @Original_Depart_Time" +
        //        " OR @Original_Depart_Time IS NULL AND Depart_Time IS NULL) AND (Dock_Code = @Ori" +
        //        "ginal_Dock_Code OR @Original_Dock_Code IS NULL AND Dock_Code IS NULL) AND (Draw_" +
        //        "Rev_Num = @Original_Draw_Rev_Num OR @Original_Draw_Rev_Num IS NULL AND Draw_Rev_" +
        //        "Num IS NULL) AND (Equipment_Code = @Original_Equipment_Code OR @Original_Equipme" +
        //        "nt_Code IS NULL AND Equipment_Code IS NULL) AND (Export_Paper = @Original_Export" +
        //        "_Paper OR @Original_Export_Paper IS NULL AND Export_Paper IS NULL) AND (File_Id " +
        //        "= @Original_File_Id OR @Original_File_Id IS NULL AND File_Id IS NULL) AND (Final" +
        //        "_Dest = @Original_Final_Dest OR @Original_Final_Dest IS NULL AND Final_Dest IS N" +
        //        "ULL) AND (Freight = @Original_Freight OR @Original_Freight IS NULL AND Freight I" +
        //        "S NULL) AND (Handling = @Original_Handling OR @Original_Handling IS NULL AND Han" +
        //        "dling IS NULL) AND (Invoice_Num = @Original_Invoice_Num) AND (Kanban = @Original" +
        //        "_Kanban OR @Original_Kanban IS NULL AND Kanban IS NULL) AND (Line_Feed = @Origin" +
        //        "al_Line_Feed OR @Original_Line_Feed IS NULL AND Line_Feed IS NULL) AND (Lines = " +
        //        "@Original_Lines OR @Original_Lines IS NULL AND Lines IS NULL) AND (Mfg_Source = " +
        //        "@Original_Mfg_Source OR @Original_Mfg_Source IS NULL AND Mfg_Source IS NULL) AND" +
        //        " (Mixed_Master_Serial_Num = @Original_Mixed_Master_Serial_Num OR @Original_Mixed" +
        //        "_Master_Serial_Num IS NULL AND Mixed_Master_Serial_Num IS NULL) AND (Order_Num =" +
        //        " @Original_Order_Num OR @Original_Order_Num IS NULL AND Order_Num IS NULL) AND (" +
        //        "Other = @Original_Other OR @Original_Other IS NULL AND Other IS NULL) AND (Payme" +
        //        "nt_Method = @Original_Payment_Method OR @Original_Payment_Method IS NULL AND Pay" +
        //        "ment_Method IS NULL) AND (Plant_Code = @Original_Plant_Code OR @Original_Plant_C" +
        //        "ode IS NULL AND Plant_Code IS NULL) AND (Pool_Point = @Original_Pool_Point OR @O" +
        //        "riginal_Pool_Point IS NULL AND Pool_Point IS NULL) AND (Premium_Trans = @Origina" +
        //        "l_Premium_Trans OR @Original_Premium_Trans IS NULL AND Premium_Trans IS NULL) AN" +
        //        "D (Prt_Bol = @Original_Prt_Bol OR @Original_Prt_Bol IS NULL AND Prt_Bol IS NULL)" +
        //        " AND (Prt_Export_Paper = @Original_Prt_Export_Paper OR @Original_Prt_Export_Pape" +
        //        "r IS NULL AND Prt_Export_Paper IS NULL) AND (Prt_Invoice = @Original_Prt_Invoice" +
        //        " OR @Original_Prt_Invoice IS NULL AND Prt_Invoice IS NULL) AND (Prt_Shipper = @O" +
        //        "riginal_Prt_Shipper OR @Original_Prt_Shipper IS NULL AND Prt_Shipper IS NULL) AN" +
        //        "D (Ready_To_Send = @Original_Ready_To_Send OR @Original_Ready_To_Send IS NULL AN" +
        //        "D Ready_To_Send IS NULL) AND (Sales_Tax = @Original_Sales_Tax OR @Original_Sales" +
        //        "_Tax IS NULL AND Sales_Tax IS NULL) AND (Send_Asn = @Original_Send_Asn OR @Origi" +
        //        "nal_Send_Asn IS NULL AND Send_Asn IS NULL) AND (Service_Plant = @Original_Servic" +
        //        "e_Plant OR @Original_Service_Plant IS NULL AND Service_Plant IS NULL) AND (Setup" +
        //        "_Charge = @Original_Setup_Charge OR @Original_Setup_Charge IS NULL AND Setup_Cha" +
        //        "rge IS NULL) AND (Ship_Code = @Original_Ship_Code OR @Original_Ship_Code IS NULL" +
        //        " AND Ship_Code IS NULL) AND (Ship_Date = @Original_Ship_Date) AND (Ship_Method =" +
        //        " @Original_Ship_Method OR @Original_Ship_Method IS NULL AND Ship_Method IS NULL)" +
        //        " AND (Ship_Method_Desc = @Original_Ship_Method_Desc OR @Original_Ship_Method_Des" +
        //        "c IS NULL AND Ship_Method_Desc IS NULL) AND (Ship_To = @Original_Ship_To OR @Ori" +
        //        "ginal_Ship_To IS NULL AND Ship_To IS NULL) AND (Ship_Via_Code = @Original_Ship_V" +
        //        "ia_Code OR @Original_Ship_Via_Code IS NULL AND Ship_Via_Code IS NULL) AND (Ship_" +
        //        "Via_Desc = @Original_Ship_Via_Desc OR @Original_Ship_Via_Desc IS NULL AND Ship_V" +
        //        "ia_Desc IS NULL) AND (Sli_Number = @Original_Sli_Number OR @Original_Sli_Number " +
        //        "IS NULL AND Sli_Number IS NULL) AND (Source = @Original_Source OR @Original_Sour" +
        //        "ce IS NULL AND Source IS NULL) AND (Sub_Total = @Original_Sub_Total OR @Original" +
        //        "_Sub_Total IS NULL AND Sub_Total IS NULL) AND (Supplier = @Original_Supplier OR " +
        //        "@Original_Supplier IS NULL AND Supplier IS NULL) AND (Term_Code = @Original_Term" +
        //        "_Code OR @Original_Term_Code IS NULL AND Term_Code IS NULL) AND (Term_Desc = @Or" +
        //        "iginal_Term_Desc OR @Original_Term_Desc IS NULL AND Term_Desc IS NULL) AND (Tota" +
        //        "l = @Original_Total OR @Original_Total IS NULL AND Total IS NULL) AND (Total_Con" +
        //        "tainers = @Original_Total_Containers OR @Original_Total_Containers IS NULL AND T" +
        //        "otal_Containers IS NULL) AND (Total_Gross_Weight = @Original_Total_Gross_Weight " +
        //        "OR @Original_Total_Gross_Weight IS NULL AND Total_Gross_Weight IS NULL) AND (Tot" +
        //        "al_Prim_Containers = @Original_Total_Prim_Containers OR @Original_Total_Prim_Con" +
        //        "tainers IS NULL AND Total_Prim_Containers IS NULL) AND (Total_Sec_Containers = @" +
        //        "Original_Total_Sec_Containers OR @Original_Total_Sec_Containers IS NULL AND Tota" +
        //        "l_Sec_Containers IS NULL) AND (Trailer_Num = @Original_Trailer_Num OR @Original_" +
        //        "Trailer_Num IS NULL AND Trailer_Num IS NULL) AND (Window_Time = @Original_Window" +
        //        "_Time OR @Original_Window_Time IS NULL AND Window_Time IS NULL); SELECT Actual_S" +
        //        "hip_Date, Shipper_Num, Invoice_Num, Ship_Date, Supplier, Bol_Num, Cust_Code, Cus" +
        //        "t_Name, Cust_Addr1, Cust_Addr2, Cust_City, Cust_State, Cust_Zip_Code, Ship_To, C" +
        //        "ust_Ship_To_Name, Cust_Ship_To_Addr1, Cust_Ship_To_Addr2, Cust_Ship_To_City, Cus" +
        //        "t_Ship_To_State, Cust_Ship_To_Zip_Code, Carrier_Addr1, Carrier_Addr2, Ship_Via_C" +
        //        "ode, Ship_Via_Desc, Term_Code, Term_Desc, Mfg_Source, Asn_Destination, Asn_Mode," +
        //        " Source, Container_Weight, Total_Containers, Total_Gross_Weight, Sales_Tax, Frei" +
        //        "ght, Handling, Setup_Charge, Sub_Total, Other, Total, Lines, Ship_Code, Total_Pr" +
        //        "im_Containers, Total_Sec_Containers, Bol_Msg_Cd, Asn_Flag, Asn_Supplier, Asn_Pic" +
        //        "kup, Asn_Deliver, Abbr_Plt_Name, Consignee_Code, Consigned_To, Delvr_Name, Delvr" +
        //        "_Addr1, Delvr_Addr2, Delvr_Addr3, Consolidate, Aiag_Asn_Flag, Ship_Method, Ship_" +
        //        "Method_Desc, Asn_Plant, Prt_Shipper, Prt_Bol, Prt_Invoice, Prt_Export_Paper, Sen" +
        //        "d_Asn, Export_Paper, Premium_Trans, Window_Time, Depart_Time, Pool_Point, Dealer" +
        //        "_Direct, Dealer_Order_Num, Dealer_Code, Carrier_Pro_Num, Broker_Carrier, Broker_" +
        //        "Scac_Code, Trailer_Num, Airbill_Tracking_Num, Dock_Code, Line_Feed, Kanban, Plan" +
        //        "t_Code, Final_Dest, Mixed_Master_Serial_Num, Aetc_Num, Aetc_Code, Payment_Method" +
        //        ", Order_Num, Delivery_Arrival_Date, Delivery_Arrival_Time, File_Id, Ready_To_Sen" +
        //        "d, Create_Trans_Set, Equipment_Code, Service_Plant, Sli_Number, Draw_Rev_Num FRO" +
        //        "M EDI10006 WHERE (Actual_Ship_Date = @Actual_Ship_Date) AND (Shipper_Num = @Ship" +
        //        "per_Num)";
        //    this.sqlUpdateCommand4.Connection = this.conn;
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Actual_Ship_Date", System.Data.SqlDbType.DateTime, 8, "Actual_Ship_Date"));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Shipper_Num", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Shipper_Num", System.Data.DataRowVersion.Current, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Invoice_Num", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Invoice_Num", System.Data.DataRowVersion.Current, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Ship_Date", System.Data.SqlDbType.DateTime, 8, "Ship_Date"));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Supplier", System.Data.SqlDbType.VarChar, 15, "Supplier"));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Bol_Num", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Bol_Num", System.Data.DataRowVersion.Current, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Cust_Code", System.Data.SqlDbType.VarChar, 10, "Cust_Code"));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Cust_Name", System.Data.SqlDbType.VarChar, 35, "Cust_Name"));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Cust_Addr1", System.Data.SqlDbType.VarChar, 35, "Cust_Addr1"));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Cust_Addr2", System.Data.SqlDbType.VarChar, 35, "Cust_Addr2"));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Cust_City", System.Data.SqlDbType.VarChar, 25, "Cust_City"));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Cust_State", System.Data.SqlDbType.VarChar, 2, "Cust_State"));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Cust_Zip_Code", System.Data.SqlDbType.VarChar, 10, "Cust_Zip_Code"));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Ship_To", System.Data.SqlDbType.VarChar, 15, "Ship_To"));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Cust_Ship_To_Name", System.Data.SqlDbType.VarChar, 35, "Cust_Ship_To_Name"));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Cust_Ship_To_Addr1", System.Data.SqlDbType.VarChar, 35, "Cust_Ship_To_Addr1"));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Cust_Ship_To_Addr2", System.Data.SqlDbType.VarChar, 35, "Cust_Ship_To_Addr2"));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Cust_Ship_To_City", System.Data.SqlDbType.VarChar, 25, "Cust_Ship_To_City"));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Cust_Ship_To_State", System.Data.SqlDbType.VarChar, 6, "Cust_Ship_To_State"));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Cust_Ship_To_Zip_Code", System.Data.SqlDbType.VarChar, 10, "Cust_Ship_To_Zip_Code"));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Carrier_Addr1", System.Data.SqlDbType.VarChar, 30, "Carrier_Addr1"));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Carrier_Addr2", System.Data.SqlDbType.VarChar, 30, "Carrier_Addr2"));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Ship_Via_Code", System.Data.SqlDbType.VarChar, 2, "Ship_Via_Code"));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Ship_Via_Desc", System.Data.SqlDbType.VarChar, 15, "Ship_Via_Desc"));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Term_Code", System.Data.SqlDbType.VarChar, 2, "Term_Code"));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Term_Desc", System.Data.SqlDbType.VarChar, 15, "Term_Desc"));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Mfg_Source", System.Data.SqlDbType.VarChar, 15, "Mfg_Source"));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Asn_Destination", System.Data.SqlDbType.VarChar, 15, "Asn_Destination"));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Asn_Mode", System.Data.SqlDbType.VarChar, 3, "Asn_Mode"));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Source", System.Data.SqlDbType.VarChar, 12, "Source"));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Container_Weight", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Container_Weight", System.Data.DataRowVersion.Current, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Total_Containers", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Total_Containers", System.Data.DataRowVersion.Current, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Total_Gross_Weight", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Total_Gross_Weight", System.Data.DataRowVersion.Current, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Sales_Tax", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Sales_Tax", System.Data.DataRowVersion.Current, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Freight", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Freight", System.Data.DataRowVersion.Current, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Handling", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Handling", System.Data.DataRowVersion.Current, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Setup_Charge", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Setup_Charge", System.Data.DataRowVersion.Current, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Sub_Total", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Sub_Total", System.Data.DataRowVersion.Current, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Other", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Other", System.Data.DataRowVersion.Current, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Total", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Total", System.Data.DataRowVersion.Current, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Lines", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Lines", System.Data.DataRowVersion.Current, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Ship_Code", System.Data.SqlDbType.VarChar, 4, "Ship_Code"));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Total_Prim_Containers", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Total_Prim_Containers", System.Data.DataRowVersion.Current, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Total_Sec_Containers", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Total_Sec_Containers", System.Data.DataRowVersion.Current, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Bol_Msg_Cd", System.Data.SqlDbType.VarChar, 2, "Bol_Msg_Cd"));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Asn_Flag", System.Data.SqlDbType.VarChar, 1, "Asn_Flag"));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Asn_Supplier", System.Data.SqlDbType.VarChar, 15, "Asn_Supplier"));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Asn_Pickup", System.Data.SqlDbType.VarChar, 12, "Asn_Pickup"));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Asn_Deliver", System.Data.SqlDbType.VarChar, 12, "Asn_Deliver"));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Abbr_Plt_Name", System.Data.SqlDbType.VarChar, 15, "Abbr_Plt_Name"));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Consignee_Code", System.Data.SqlDbType.VarChar, 15, "Consignee_Code"));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Consigned_To", System.Data.SqlDbType.VarChar, 30, "Consigned_To"));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Delvr_Name", System.Data.SqlDbType.VarChar, 30, "Delvr_Name"));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Delvr_Addr1", System.Data.SqlDbType.VarChar, 30, "Delvr_Addr1"));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Delvr_Addr2", System.Data.SqlDbType.VarChar, 30, "Delvr_Addr2"));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Delvr_Addr3", System.Data.SqlDbType.VarChar, 30, "Delvr_Addr3"));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Consolidate", System.Data.SqlDbType.VarChar, 1, "Consolidate"));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Aiag_Asn_Flag", System.Data.SqlDbType.VarChar, 1, "Aiag_Asn_Flag"));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Ship_Method", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Ship_Method", System.Data.DataRowVersion.Current, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Ship_Method_Desc", System.Data.SqlDbType.VarChar, 10, "Ship_Method_Desc"));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Asn_Plant", System.Data.SqlDbType.VarChar, 15, "Asn_Plant"));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Prt_Shipper", System.Data.SqlDbType.VarChar, 1, "Prt_Shipper"));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Prt_Bol", System.Data.SqlDbType.VarChar, 1, "Prt_Bol"));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Prt_Invoice", System.Data.SqlDbType.VarChar, 1, "Prt_Invoice"));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Prt_Export_Paper", System.Data.SqlDbType.VarChar, 1, "Prt_Export_Paper"));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Send_Asn", System.Data.SqlDbType.VarChar, 1, "Send_Asn"));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Export_Paper", System.Data.SqlDbType.VarChar, 1, "Export_Paper"));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Premium_Trans", System.Data.SqlDbType.VarChar, 1, "Premium_Trans"));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Window_Time", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Window_Time", System.Data.DataRowVersion.Current, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Depart_Time", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Depart_Time", System.Data.DataRowVersion.Current, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Pool_Point", System.Data.SqlDbType.VarChar, 15, "Pool_Point"));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Dealer_Direct", System.Data.SqlDbType.VarChar, 1, "Dealer_Direct"));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Dealer_Order_Num", System.Data.SqlDbType.VarChar, 12, "Dealer_Order_Num"));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Dealer_Code", System.Data.SqlDbType.VarChar, 12, "Dealer_Code"));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Carrier_Pro_Num", System.Data.SqlDbType.VarChar, 12, "Carrier_Pro_Num"));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Broker_Carrier", System.Data.SqlDbType.VarChar, 1, "Broker_Carrier"));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Broker_Scac_Code", System.Data.SqlDbType.VarChar, 10, "Broker_Scac_Code"));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Trailer_Num", System.Data.SqlDbType.VarChar, 10, "Trailer_Num"));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Airbill_Tracking_Num", System.Data.SqlDbType.VarChar, 10, "Airbill_Tracking_Num"));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Dock_Code", System.Data.SqlDbType.VarChar, 10, "Dock_Code"));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Line_Feed", System.Data.SqlDbType.VarChar, 10, "Line_Feed"));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Kanban", System.Data.SqlDbType.VarChar, 12, "Kanban"));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Plant_Code", System.Data.SqlDbType.VarChar, 10, "Plant_Code"));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Final_Dest", System.Data.SqlDbType.VarChar, 12, "Final_Dest"));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Mixed_Master_Serial_Num", System.Data.SqlDbType.VarChar, 10, "Mixed_Master_Serial_Num"));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Aetc_Num", System.Data.SqlDbType.VarChar, 10, "Aetc_Num"));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Aetc_Code", System.Data.SqlDbType.VarChar, 10, "Aetc_Code"));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Payment_Method", System.Data.SqlDbType.VarChar, 10, "Payment_Method"));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Order_Num", System.Data.SqlDbType.VarChar, 16, "Order_Num"));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Delivery_Arrival_Date", System.Data.SqlDbType.DateTime, 8, "Delivery_Arrival_Date"));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Delivery_Arrival_Time", System.Data.SqlDbType.DateTime, 8, "Delivery_Arrival_Time"));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@File_Id", System.Data.SqlDbType.Int, 4, "File_Id"));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Ready_To_Send", System.Data.SqlDbType.VarChar, 5, "Ready_To_Send"));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Create_Trans_Set", System.Data.SqlDbType.VarChar, 3, "Create_Trans_Set"));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Equipment_Code", System.Data.SqlDbType.VarChar, 10, "Equipment_Code"));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Service_Plant", System.Data.SqlDbType.VarChar, 1, "Service_Plant"));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Sli_Number", System.Data.SqlDbType.VarChar, 10, "Sli_Number"));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Draw_Rev_Num", System.Data.SqlDbType.VarChar, 10, "Draw_Rev_Num"));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Actual_Ship_Date", System.Data.SqlDbType.DateTime, 8, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Actual_Ship_Date", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Shipper_Num", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Shipper_Num", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Abbr_Plt_Name", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Abbr_Plt_Name", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Aetc_Code", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Aetc_Code", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Aetc_Num", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Aetc_Num", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Aiag_Asn_Flag", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Aiag_Asn_Flag", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Airbill_Tracking_Num", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Airbill_Tracking_Num", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Asn_Deliver", System.Data.SqlDbType.VarChar, 12, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Asn_Deliver", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Asn_Destination", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Asn_Destination", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Asn_Flag", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Asn_Flag", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Asn_Mode", System.Data.SqlDbType.VarChar, 3, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Asn_Mode", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Asn_Pickup", System.Data.SqlDbType.VarChar, 12, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Asn_Pickup", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Asn_Plant", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Asn_Plant", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Asn_Supplier", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Asn_Supplier", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Bol_Msg_Cd", System.Data.SqlDbType.VarChar, 2, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Bol_Msg_Cd", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Bol_Num", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Bol_Num", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Broker_Carrier", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Broker_Carrier", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Broker_Scac_Code", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Broker_Scac_Code", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Carrier_Addr1", System.Data.SqlDbType.VarChar, 30, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Carrier_Addr1", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Carrier_Addr2", System.Data.SqlDbType.VarChar, 30, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Carrier_Addr2", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Carrier_Pro_Num", System.Data.SqlDbType.VarChar, 12, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Carrier_Pro_Num", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Consigned_To", System.Data.SqlDbType.VarChar, 30, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Consigned_To", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Consignee_Code", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Consignee_Code", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Consolidate", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Consolidate", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Container_Weight", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Container_Weight", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Create_Trans_Set", System.Data.SqlDbType.VarChar, 3, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Create_Trans_Set", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Cust_Addr1", System.Data.SqlDbType.VarChar, 35, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Cust_Addr1", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Cust_Addr2", System.Data.SqlDbType.VarChar, 35, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Cust_Addr2", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Cust_City", System.Data.SqlDbType.VarChar, 25, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Cust_City", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Cust_Code", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Cust_Code", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Cust_Name", System.Data.SqlDbType.VarChar, 35, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Cust_Name", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Cust_Ship_To_Addr1", System.Data.SqlDbType.VarChar, 35, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Cust_Ship_To_Addr1", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Cust_Ship_To_Addr2", System.Data.SqlDbType.VarChar, 35, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Cust_Ship_To_Addr2", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Cust_Ship_To_City", System.Data.SqlDbType.VarChar, 25, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Cust_Ship_To_City", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Cust_Ship_To_Name", System.Data.SqlDbType.VarChar, 35, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Cust_Ship_To_Name", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Cust_Ship_To_State", System.Data.SqlDbType.VarChar, 6, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Cust_Ship_To_State", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Cust_Ship_To_Zip_Code", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Cust_Ship_To_Zip_Code", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Cust_State", System.Data.SqlDbType.VarChar, 2, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Cust_State", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Cust_Zip_Code", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Cust_Zip_Code", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Dealer_Code", System.Data.SqlDbType.VarChar, 12, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Dealer_Code", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Dealer_Direct", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Dealer_Direct", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Dealer_Order_Num", System.Data.SqlDbType.VarChar, 12, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Dealer_Order_Num", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Delivery_Arrival_Date", System.Data.SqlDbType.DateTime, 8, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Delivery_Arrival_Date", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Delivery_Arrival_Time", System.Data.SqlDbType.DateTime, 8, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Delivery_Arrival_Time", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Delvr_Addr1", System.Data.SqlDbType.VarChar, 30, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Delvr_Addr1", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Delvr_Addr2", System.Data.SqlDbType.VarChar, 30, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Delvr_Addr2", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Delvr_Addr3", System.Data.SqlDbType.VarChar, 30, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Delvr_Addr3", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Delvr_Name", System.Data.SqlDbType.VarChar, 30, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Delvr_Name", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Depart_Time", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Depart_Time", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Dock_Code", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Dock_Code", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Draw_Rev_Num", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Draw_Rev_Num", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Equipment_Code", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Equipment_Code", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Export_Paper", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Export_Paper", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_File_Id", System.Data.SqlDbType.Int, 4, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "File_Id", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Final_Dest", System.Data.SqlDbType.VarChar, 12, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Final_Dest", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Freight", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Freight", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Handling", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Handling", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Invoice_Num", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Invoice_Num", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Kanban", System.Data.SqlDbType.VarChar, 12, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Kanban", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Line_Feed", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Line_Feed", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Lines", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Lines", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Mfg_Source", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Mfg_Source", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Mixed_Master_Serial_Num", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Mixed_Master_Serial_Num", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Order_Num", System.Data.SqlDbType.VarChar, 16, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Order_Num", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Other", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Other", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Payment_Method", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Payment_Method", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Plant_Code", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Plant_Code", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Pool_Point", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Pool_Point", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Premium_Trans", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Premium_Trans", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Prt_Bol", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Prt_Bol", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Prt_Export_Paper", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Prt_Export_Paper", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Prt_Invoice", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Prt_Invoice", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Prt_Shipper", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Prt_Shipper", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Ready_To_Send", System.Data.SqlDbType.VarChar, 5, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Ready_To_Send", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Sales_Tax", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Sales_Tax", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Send_Asn", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Send_Asn", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Service_Plant", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Service_Plant", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Setup_Charge", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Setup_Charge", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Ship_Code", System.Data.SqlDbType.VarChar, 4, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Ship_Code", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Ship_Date", System.Data.SqlDbType.DateTime, 8, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Ship_Date", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Ship_Method", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Ship_Method", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Ship_Method_Desc", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Ship_Method_Desc", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Ship_To", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Ship_To", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Ship_Via_Code", System.Data.SqlDbType.VarChar, 2, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Ship_Via_Code", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Ship_Via_Desc", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Ship_Via_Desc", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Sli_Number", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Sli_Number", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Source", System.Data.SqlDbType.VarChar, 12, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Source", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Sub_Total", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Sub_Total", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Supplier", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Supplier", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Term_Code", System.Data.SqlDbType.VarChar, 2, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Term_Code", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Term_Desc", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Term_Desc", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Total", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Total", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Total_Containers", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Total_Containers", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Total_Gross_Weight", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Total_Gross_Weight", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Total_Prim_Containers", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Total_Prim_Containers", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Total_Sec_Containers", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Total_Sec_Containers", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Trailer_Num", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Trailer_Num", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Window_Time", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Window_Time", System.Data.DataRowVersion.Original, null));
        //    // 
        //    // daEDI10011
        //    // 
        //    this.daEDI10011.DeleteCommand = this.sqlDeleteCommand3;
        //    this.daEDI10011.InsertCommand = this.sqlInsertCommand3;
        //    this.daEDI10011.SelectCommand = this.sqlSelectCommand4;
        //    this.daEDI10011.TableMappings.AddRange(new System.Data.Common.DataTableMapping[] {
        //                                                                                         new System.Data.Common.DataTableMapping("Table", "EDI10011", new System.Data.Common.DataColumnMapping[] {
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Actual_Ship_Date", "Actual_Ship_Date"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Shipper_Num", "Shipper_Num"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Line_Num", "Line_Num"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Item_Code", "Item_Code"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Po_No", "Po_No"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Part_Number", "Part_Number"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Part_Desc", "Part_Desc"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Cum_Shipped", "Cum_Shipped"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Gross_Weight", "Gross_Weight"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Qty_Shipped", "Qty_Shipped"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Unit_Price", "Unit_Price"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Extension", "Extension"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Num_Prim_Containers", "Num_Prim_Containers"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Prim_Container_Code", "Prim_Container_Code"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Prim_Container_Desc", "Prim_Container_Desc"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Prim_Container_Weight", "Prim_Container_Weight"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Num_Sec_Containers", "Num_Sec_Containers"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Sec_Container_Code", "Sec_Container_Code"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Sec_Container_Desc", "Sec_Container_Desc"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Sec_Container_Weight", "Sec_Container_Weight"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Uom", "Uom"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Unit_Cost", "Unit_Cost"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Salesman_Comm", "Salesman_Comm"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Sales_Rep", "Sales_Rep"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Heat_Number", "Heat_Number"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Lot_Number", "Lot_Number"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Warehouse_Code", "Warehouse_Code"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Deviation_Num", "Deviation_Num"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Invoice_Num", "Invoice_Num"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Loose_Container", "Loose_Container"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Handling_Charge", "Handling_Charge"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Setup_Charge", "Setup_Charge"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Job_Code", "Job_Code"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Model_Year", "Model_Year"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Eng_Change", "Eng_Change"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Misc_Charges", "Misc_Charges"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Clause_No1", "Clause_No1"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Charge_Amt1", "Charge_Amt1"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Clause_No2", "Clause_No2"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Charge_Amt2", "Charge_Amt2"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Clause_No3", "Clause_No3"),
        //                                                                                                                                                                                                     new System.Data.Common.DataColumnMapping("Charge_Amt3", "Charge_Amt3")})});
        //    this.daEDI10011.UpdateCommand = this.sqlUpdateCommand3;
        //    // 
        //    // sqlDeleteCommand3
        //    // 
        //    this.sqlDeleteCommand3.CommandText = "DELETE FROM EDI10011 WHERE (Actual_Ship_Date = @Original_Actual_Ship_Date) AND (L" +
        //        "ine_Num = @Original_Line_Num) AND (Shipper_Num = @Original_Shipper_Num) AND (Cha" +
        //        "rge_Amt1 = @Original_Charge_Amt1 OR @Original_Charge_Amt1 IS NULL AND Charge_Amt" +
        //        "1 IS NULL) AND (Charge_Amt2 = @Original_Charge_Amt2 OR @Original_Charge_Amt2 IS " +
        //        "NULL AND Charge_Amt2 IS NULL) AND (Charge_Amt3 = @Original_Charge_Amt3 OR @Origi" +
        //        "nal_Charge_Amt3 IS NULL AND Charge_Amt3 IS NULL) AND (Clause_No1 = @Original_Cla" +
        //        "use_No1 OR @Original_Clause_No1 IS NULL AND Clause_No1 IS NULL) AND (Clause_No2 " +
        //        "= @Original_Clause_No2 OR @Original_Clause_No2 IS NULL AND Clause_No2 IS NULL) A" +
        //        "ND (Clause_No3 = @Original_Clause_No3 OR @Original_Clause_No3 IS NULL AND Clause" +
        //        "_No3 IS NULL) AND (Cum_Shipped = @Original_Cum_Shipped OR @Original_Cum_Shipped " +
        //        "IS NULL AND Cum_Shipped IS NULL) AND (Deviation_Num = @Original_Deviation_Num OR" +
        //        " @Original_Deviation_Num IS NULL AND Deviation_Num IS NULL) AND (Eng_Change = @O" +
        //        "riginal_Eng_Change OR @Original_Eng_Change IS NULL AND Eng_Change IS NULL) AND (" +
        //        "Extension = @Original_Extension OR @Original_Extension IS NULL AND Extension IS " +
        //        "NULL) AND (Gross_Weight = @Original_Gross_Weight OR @Original_Gross_Weight IS NU" +
        //        "LL AND Gross_Weight IS NULL) AND (Handling_Charge = @Original_Handling_Charge OR" +
        //        " @Original_Handling_Charge IS NULL AND Handling_Charge IS NULL) AND (Heat_Number" +
        //        " = @Original_Heat_Number OR @Original_Heat_Number IS NULL AND Heat_Number IS NUL" +
        //        "L) AND (Invoice_Num = @Original_Invoice_Num OR @Original_Invoice_Num IS NULL AND" +
        //        " Invoice_Num IS NULL) AND (Item_Code = @Original_Item_Code OR @Original_Item_Cod" +
        //        "e IS NULL AND Item_Code IS NULL) AND (Job_Code = @Original_Job_Code OR @Original" +
        //        "_Job_Code IS NULL AND Job_Code IS NULL) AND (Loose_Container = @Original_Loose_C" +
        //        "ontainer OR @Original_Loose_Container IS NULL AND Loose_Container IS NULL) AND (" +
        //        "Lot_Number = @Original_Lot_Number OR @Original_Lot_Number IS NULL AND Lot_Number" +
        //        " IS NULL) AND (Misc_Charges = @Original_Misc_Charges OR @Original_Misc_Charges I" +
        //        "S NULL AND Misc_Charges IS NULL) AND (Model_Year = @Original_Model_Year OR @Orig" +
        //        "inal_Model_Year IS NULL AND Model_Year IS NULL) AND (Num_Prim_Containers = @Orig" +
        //        "inal_Num_Prim_Containers OR @Original_Num_Prim_Containers IS NULL AND Num_Prim_C" +
        //        "ontainers IS NULL) AND (Num_Sec_Containers = @Original_Num_Sec_Containers OR @Or" +
        //        "iginal_Num_Sec_Containers IS NULL AND Num_Sec_Containers IS NULL) AND (Part_Desc" +
        //        " = @Original_Part_Desc OR @Original_Part_Desc IS NULL AND Part_Desc IS NULL) AND" +
        //        " (Part_Number = @Original_Part_Number OR @Original_Part_Number IS NULL AND Part_" +
        //        "Number IS NULL) AND (Po_No = @Original_Po_No OR @Original_Po_No IS NULL AND Po_N" +
        //        "o IS NULL) AND (Prim_Container_Code = @Original_Prim_Container_Code OR @Original" +
        //        "_Prim_Container_Code IS NULL AND Prim_Container_Code IS NULL) AND (Prim_Containe" +
        //        "r_Desc = @Original_Prim_Container_Desc OR @Original_Prim_Container_Desc IS NULL " +
        //        "AND Prim_Container_Desc IS NULL) AND (Prim_Container_Weight = @Original_Prim_Con" +
        //        "tainer_Weight OR @Original_Prim_Container_Weight IS NULL AND Prim_Container_Weig" +
        //        "ht IS NULL) AND (Qty_Shipped = @Original_Qty_Shipped OR @Original_Qty_Shipped IS" +
        //        " NULL AND Qty_Shipped IS NULL) AND (Sales_Rep = @Original_Sales_Rep OR @Original" +
        //        "_Sales_Rep IS NULL AND Sales_Rep IS NULL) AND (Salesman_Comm = @Original_Salesma" +
        //        "n_Comm OR @Original_Salesman_Comm IS NULL AND Salesman_Comm IS NULL) AND (Sec_Co" +
        //        "ntainer_Code = @Original_Sec_Container_Code OR @Original_Sec_Container_Code IS N" +
        //        "ULL AND Sec_Container_Code IS NULL) AND (Sec_Container_Desc = @Original_Sec_Cont" +
        //        "ainer_Desc OR @Original_Sec_Container_Desc IS NULL AND Sec_Container_Desc IS NUL" +
        //        "L) AND (Sec_Container_Weight = @Original_Sec_Container_Weight OR @Original_Sec_C" +
        //        "ontainer_Weight IS NULL AND Sec_Container_Weight IS NULL) AND (Setup_Charge = @O" +
        //        "riginal_Setup_Charge OR @Original_Setup_Charge IS NULL AND Setup_Charge IS NULL)" +
        //        " AND (Unit_Cost = @Original_Unit_Cost OR @Original_Unit_Cost IS NULL AND Unit_Co" +
        //        "st IS NULL) AND (Unit_Price = @Original_Unit_Price OR @Original_Unit_Price IS NU" +
        //        "LL AND Unit_Price IS NULL) AND (Uom = @Original_Uom OR @Original_Uom IS NULL AND" +
        //        " Uom IS NULL) AND (Warehouse_Code = @Original_Warehouse_Code OR @Original_Wareho" +
        //        "use_Code IS NULL AND Warehouse_Code IS NULL)";
        //    this.sqlDeleteCommand3.Connection = this.conn;
        //    this.sqlDeleteCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Actual_Ship_Date", System.Data.SqlDbType.DateTime, 8, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Actual_Ship_Date", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Line_Num", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Line_Num", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Shipper_Num", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Shipper_Num", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Charge_Amt1", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Charge_Amt1", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Charge_Amt2", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Charge_Amt2", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Charge_Amt3", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Charge_Amt3", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Clause_No1", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Clause_No1", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Clause_No2", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Clause_No2", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Clause_No3", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Clause_No3", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Cum_Shipped", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Cum_Shipped", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Deviation_Num", System.Data.SqlDbType.VarChar, 45, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Deviation_Num", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Eng_Change", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Eng_Change", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Extension", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Extension", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Gross_Weight", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Gross_Weight", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Handling_Charge", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Handling_Charge", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Heat_Number", System.Data.SqlDbType.VarChar, 16, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Heat_Number", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Invoice_Num", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Invoice_Num", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Item_Code", System.Data.SqlDbType.VarChar, 22, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Item_Code", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Job_Code", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Job_Code", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Loose_Container", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Loose_Container", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Lot_Number", System.Data.SqlDbType.VarChar, 16, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Lot_Number", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Misc_Charges", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Misc_Charges", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Model_Year", System.Data.SqlDbType.VarChar, 2, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Model_Year", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Num_Prim_Containers", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Num_Prim_Containers", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Num_Sec_Containers", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Num_Sec_Containers", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Part_Desc", System.Data.SqlDbType.VarChar, 35, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Part_Desc", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Part_Number", System.Data.SqlDbType.VarChar, 22, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Part_Number", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Po_No", System.Data.SqlDbType.VarChar, 20, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Po_No", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Prim_Container_Code", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Prim_Container_Code", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Prim_Container_Desc", System.Data.SqlDbType.VarChar, 25, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Prim_Container_Desc", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Prim_Container_Weight", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Prim_Container_Weight", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Qty_Shipped", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Qty_Shipped", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Sales_Rep", System.Data.SqlDbType.VarChar, 6, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Sales_Rep", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Salesman_Comm", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Salesman_Comm", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Sec_Container_Code", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Sec_Container_Code", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Sec_Container_Desc", System.Data.SqlDbType.VarChar, 25, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Sec_Container_Desc", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Sec_Container_Weight", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Sec_Container_Weight", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Setup_Charge", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Setup_Charge", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Unit_Cost", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Unit_Cost", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Unit_Price", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Unit_Price", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Uom", System.Data.SqlDbType.VarChar, 4, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Uom", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Warehouse_Code", System.Data.SqlDbType.VarChar, 6, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Warehouse_Code", System.Data.DataRowVersion.Original, null));
        //    // 
        //    // sqlInsertCommand3
        //    // 
        //    this.sqlInsertCommand3.CommandText = "INSERT INTO EDI10011(Actual_Ship_Date, Shipper_Num, Line_Num, Item_Code, Po_No, P" +
        //        "art_Number, Part_Desc, Cum_Shipped, Gross_Weight, Qty_Shipped, Unit_Price, Exten" +
        //        "sion, Num_Prim_Containers, Prim_Container_Code, Prim_Container_Desc, Prim_Contai" +
        //        "ner_Weight, Num_Sec_Containers, Sec_Container_Code, Sec_Container_Desc, Sec_Cont" +
        //        "ainer_Weight, Uom, Unit_Cost, Salesman_Comm, Sales_Rep, Heat_Number, Lot_Number," +
        //        " Warehouse_Code, Deviation_Num, Invoice_Num, Loose_Container, Handling_Charge, S" +
        //        "etup_Charge, Job_Code, Model_Year, Eng_Change, Misc_Charges, Clause_No1, Charge_" +
        //        "Amt1, Clause_No2, Charge_Amt2, Clause_No3, Charge_Amt3) VALUES (@Actual_Ship_Dat" +
        //        "e, @Shipper_Num, @Line_Num, @Item_Code, @Po_No, @Part_Number, @Part_Desc, @Cum_S" +
        //        "hipped, @Gross_Weight, @Qty_Shipped, @Unit_Price, @Extension, @Num_Prim_Containe" +
        //        "rs, @Prim_Container_Code, @Prim_Container_Desc, @Prim_Container_Weight, @Num_Sec" +
        //        "_Containers, @Sec_Container_Code, @Sec_Container_Desc, @Sec_Container_Weight, @U" +
        //        "om, @Unit_Cost, @Salesman_Comm, @Sales_Rep, @Heat_Number, @Lot_Number, @Warehous" +
        //        "e_Code, @Deviation_Num, @Invoice_Num, @Loose_Container, @Handling_Charge, @Setup" +
        //        "_Charge, @Job_Code, @Model_Year, @Eng_Change, @Misc_Charges, @Clause_No1, @Charg" +
        //        "e_Amt1, @Clause_No2, @Charge_Amt2, @Clause_No3, @Charge_Amt3); SELECT Actual_Shi" +
        //        "p_Date, Shipper_Num, Line_Num, Item_Code, Po_No, Part_Number, Part_Desc, Cum_Shi" +
        //        "pped, Gross_Weight, Qty_Shipped, Unit_Price, Extension, Num_Prim_Containers, Pri" +
        //        "m_Container_Code, Prim_Container_Desc, Prim_Container_Weight, Num_Sec_Containers" +
        //        ", Sec_Container_Code, Sec_Container_Desc, Sec_Container_Weight, Uom, Unit_Cost, " +
        //        "Salesman_Comm, Sales_Rep, Heat_Number, Lot_Number, Warehouse_Code, Deviation_Num" +
        //        ", Invoice_Num, Loose_Container, Handling_Charge, Setup_Charge, Job_Code, Model_Y" +
        //        "ear, Eng_Change, Misc_Charges, Clause_No1, Charge_Amt1, Clause_No2, Charge_Amt2," +
        //        " Clause_No3, Charge_Amt3 FROM EDI10011 WHERE (Actual_Ship_Date = @Actual_Ship_Da" +
        //        "te) AND (Line_Num = @Line_Num) AND (Shipper_Num = @Shipper_Num)";
        //    this.sqlInsertCommand3.Connection = this.conn;
        //    this.sqlInsertCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Actual_Ship_Date", System.Data.SqlDbType.DateTime, 8, "Actual_Ship_Date"));
        //    this.sqlInsertCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Shipper_Num", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Shipper_Num", System.Data.DataRowVersion.Current, null));
        //    this.sqlInsertCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Line_Num", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Line_Num", System.Data.DataRowVersion.Current, null));
        //    this.sqlInsertCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Item_Code", System.Data.SqlDbType.VarChar, 22, "Item_Code"));
        //    this.sqlInsertCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Po_No", System.Data.SqlDbType.VarChar, 20, "Po_No"));
        //    this.sqlInsertCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Part_Number", System.Data.SqlDbType.VarChar, 22, "Part_Number"));
        //    this.sqlInsertCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Part_Desc", System.Data.SqlDbType.VarChar, 35, "Part_Desc"));
        //    this.sqlInsertCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Cum_Shipped", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Cum_Shipped", System.Data.DataRowVersion.Current, null));
        //    this.sqlInsertCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Gross_Weight", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Gross_Weight", System.Data.DataRowVersion.Current, null));
        //    this.sqlInsertCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Qty_Shipped", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Qty_Shipped", System.Data.DataRowVersion.Current, null));
        //    this.sqlInsertCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Unit_Price", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Unit_Price", System.Data.DataRowVersion.Current, null));
        //    this.sqlInsertCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Extension", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Extension", System.Data.DataRowVersion.Current, null));
        //    this.sqlInsertCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Num_Prim_Containers", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Num_Prim_Containers", System.Data.DataRowVersion.Current, null));
        //    this.sqlInsertCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Prim_Container_Code", System.Data.SqlDbType.VarChar, 10, "Prim_Container_Code"));
        //    this.sqlInsertCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Prim_Container_Desc", System.Data.SqlDbType.VarChar, 25, "Prim_Container_Desc"));
        //    this.sqlInsertCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Prim_Container_Weight", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Prim_Container_Weight", System.Data.DataRowVersion.Current, null));
        //    this.sqlInsertCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Num_Sec_Containers", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Num_Sec_Containers", System.Data.DataRowVersion.Current, null));
        //    this.sqlInsertCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Sec_Container_Code", System.Data.SqlDbType.VarChar, 10, "Sec_Container_Code"));
        //    this.sqlInsertCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Sec_Container_Desc", System.Data.SqlDbType.VarChar, 25, "Sec_Container_Desc"));
        //    this.sqlInsertCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Sec_Container_Weight", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Sec_Container_Weight", System.Data.DataRowVersion.Current, null));
        //    this.sqlInsertCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Uom", System.Data.SqlDbType.VarChar, 4, "Uom"));
        //    this.sqlInsertCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Unit_Cost", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Unit_Cost", System.Data.DataRowVersion.Current, null));
        //    this.sqlInsertCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Salesman_Comm", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Salesman_Comm", System.Data.DataRowVersion.Current, null));
        //    this.sqlInsertCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Sales_Rep", System.Data.SqlDbType.VarChar, 6, "Sales_Rep"));
        //    this.sqlInsertCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Heat_Number", System.Data.SqlDbType.VarChar, 16, "Heat_Number"));
        //    this.sqlInsertCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Lot_Number", System.Data.SqlDbType.VarChar, 16, "Lot_Number"));
        //    this.sqlInsertCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Warehouse_Code", System.Data.SqlDbType.VarChar, 6, "Warehouse_Code"));
        //    this.sqlInsertCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Deviation_Num", System.Data.SqlDbType.VarChar, 45, "Deviation_Num"));
        //    this.sqlInsertCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Invoice_Num", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Invoice_Num", System.Data.DataRowVersion.Current, null));
        //    this.sqlInsertCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Loose_Container", System.Data.SqlDbType.VarChar, 1, "Loose_Container"));
        //    this.sqlInsertCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Handling_Charge", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Handling_Charge", System.Data.DataRowVersion.Current, null));
        //    this.sqlInsertCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Setup_Charge", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Setup_Charge", System.Data.DataRowVersion.Current, null));
        //    this.sqlInsertCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Job_Code", System.Data.SqlDbType.VarChar, 1, "Job_Code"));
        //    this.sqlInsertCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Model_Year", System.Data.SqlDbType.VarChar, 2, "Model_Year"));
        //    this.sqlInsertCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Eng_Change", System.Data.SqlDbType.VarChar, 10, "Eng_Change"));
        //    this.sqlInsertCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Misc_Charges", System.Data.SqlDbType.VarChar, 1, "Misc_Charges"));
        //    this.sqlInsertCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Clause_No1", System.Data.SqlDbType.VarChar, 10, "Clause_No1"));
        //    this.sqlInsertCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Charge_Amt1", System.Data.SqlDbType.VarChar, 10, "Charge_Amt1"));
        //    this.sqlInsertCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Clause_No2", System.Data.SqlDbType.VarChar, 10, "Clause_No2"));
        //    this.sqlInsertCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Charge_Amt2", System.Data.SqlDbType.VarChar, 10, "Charge_Amt2"));
        //    this.sqlInsertCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Clause_No3", System.Data.SqlDbType.VarChar, 10, "Clause_No3"));
        //    this.sqlInsertCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Charge_Amt3", System.Data.SqlDbType.VarChar, 10, "Charge_Amt3"));
        //    // 
        //    // sqlSelectCommand4
        //    // 
        //    this.sqlSelectCommand4.CommandText = @"SELECT Actual_Ship_Date, Shipper_Num, Line_Num, Item_Code, Po_No, Part_Number, Part_Desc, Cum_Shipped, Gross_Weight, Qty_Shipped, Unit_Price, Extension, Num_Prim_Containers, Prim_Container_Code, Prim_Container_Desc, Prim_Container_Weight, Num_Sec_Containers, Sec_Container_Code, Sec_Container_Desc, Sec_Container_Weight, Uom, Unit_Cost, Salesman_Comm, Sales_Rep, Heat_Number, Lot_Number, Warehouse_Code, Deviation_Num, Invoice_Num, Loose_Container, Handling_Charge, Setup_Charge, Job_Code, Model_Year, Eng_Change, Misc_Charges, Clause_No1, Charge_Amt1, Clause_No2, Charge_Amt2, Clause_No3, Charge_Amt3 FROM EDI10011 WHERE (Shipper_Num = @Shipper_Num)";
        //    this.sqlSelectCommand4.Connection = this.conn;
        //    this.sqlSelectCommand4.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Shipper_Num", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Shipper_Num", System.Data.DataRowVersion.Current, null));
        //    // 
        //    // sqlUpdateCommand3
        //    // 
        //    this.sqlUpdateCommand3.CommandText = "UPDATE EDI10011 SET Actual_Ship_Date = @Actual_Ship_Date, Shipper_Num = @Shipper_" +
        //        "Num, Line_Num = @Line_Num, Item_Code = @Item_Code, Po_No = @Po_No, Part_Number =" +
        //        " @Part_Number, Part_Desc = @Part_Desc, Cum_Shipped = @Cum_Shipped, Gross_Weight " +
        //        "= @Gross_Weight, Qty_Shipped = @Qty_Shipped, Unit_Price = @Unit_Price, Extension" +
        //        " = @Extension, Num_Prim_Containers = @Num_Prim_Containers, Prim_Container_Code =" +
        //        " @Prim_Container_Code, Prim_Container_Desc = @Prim_Container_Desc, Prim_Containe" +
        //        "r_Weight = @Prim_Container_Weight, Num_Sec_Containers = @Num_Sec_Containers, Sec" +
        //        "_Container_Code = @Sec_Container_Code, Sec_Container_Desc = @Sec_Container_Desc," +
        //        " Sec_Container_Weight = @Sec_Container_Weight, Uom = @Uom, Unit_Cost = @Unit_Cos" +
        //        "t, Salesman_Comm = @Salesman_Comm, Sales_Rep = @Sales_Rep, Heat_Number = @Heat_N" +
        //        "umber, Lot_Number = @Lot_Number, Warehouse_Code = @Warehouse_Code, Deviation_Num" +
        //        " = @Deviation_Num, Invoice_Num = @Invoice_Num, Loose_Container = @Loose_Containe" +
        //        "r, Handling_Charge = @Handling_Charge, Setup_Charge = @Setup_Charge, Job_Code = " +
        //        "@Job_Code, Model_Year = @Model_Year, Eng_Change = @Eng_Change, Misc_Charges = @M" +
        //        "isc_Charges, Clause_No1 = @Clause_No1, Charge_Amt1 = @Charge_Amt1, Clause_No2 = " +
        //        "@Clause_No2, Charge_Amt2 = @Charge_Amt2, Clause_No3 = @Clause_No3, Charge_Amt3 =" +
        //        " @Charge_Amt3 WHERE (Actual_Ship_Date = @Original_Actual_Ship_Date) AND (Line_Nu" +
        //        "m = @Original_Line_Num) AND (Shipper_Num = @Original_Shipper_Num) AND (Charge_Am" +
        //        "t1 = @Original_Charge_Amt1 OR @Original_Charge_Amt1 IS NULL AND Charge_Amt1 IS N" +
        //        "ULL) AND (Charge_Amt2 = @Original_Charge_Amt2 OR @Original_Charge_Amt2 IS NULL A" +
        //        "ND Charge_Amt2 IS NULL) AND (Charge_Amt3 = @Original_Charge_Amt3 OR @Original_Ch" +
        //        "arge_Amt3 IS NULL AND Charge_Amt3 IS NULL) AND (Clause_No1 = @Original_Clause_No" +
        //        "1 OR @Original_Clause_No1 IS NULL AND Clause_No1 IS NULL) AND (Clause_No2 = @Ori" +
        //        "ginal_Clause_No2 OR @Original_Clause_No2 IS NULL AND Clause_No2 IS NULL) AND (Cl" +
        //        "ause_No3 = @Original_Clause_No3 OR @Original_Clause_No3 IS NULL AND Clause_No3 I" +
        //        "S NULL) AND (Cum_Shipped = @Original_Cum_Shipped OR @Original_Cum_Shipped IS NUL" +
        //        "L AND Cum_Shipped IS NULL) AND (Deviation_Num = @Original_Deviation_Num OR @Orig" +
        //        "inal_Deviation_Num IS NULL AND Deviation_Num IS NULL) AND (Eng_Change = @Origina" +
        //        "l_Eng_Change OR @Original_Eng_Change IS NULL AND Eng_Change IS NULL) AND (Extens" +
        //        "ion = @Original_Extension OR @Original_Extension IS NULL AND Extension IS NULL) " +
        //        "AND (Gross_Weight = @Original_Gross_Weight OR @Original_Gross_Weight IS NULL AND" +
        //        " Gross_Weight IS NULL) AND (Handling_Charge = @Original_Handling_Charge OR @Orig" +
        //        "inal_Handling_Charge IS NULL AND Handling_Charge IS NULL) AND (Heat_Number = @Or" +
        //        "iginal_Heat_Number OR @Original_Heat_Number IS NULL AND Heat_Number IS NULL) AND" +
        //        " (Invoice_Num = @Original_Invoice_Num OR @Original_Invoice_Num IS NULL AND Invoi" +
        //        "ce_Num IS NULL) AND (Item_Code = @Original_Item_Code OR @Original_Item_Code IS N" +
        //        "ULL AND Item_Code IS NULL) AND (Job_Code = @Original_Job_Code OR @Original_Job_C" +
        //        "ode IS NULL AND Job_Code IS NULL) AND (Loose_Container = @Original_Loose_Contain" +
        //        "er OR @Original_Loose_Container IS NULL AND Loose_Container IS NULL) AND (Lot_Nu" +
        //        "mber = @Original_Lot_Number OR @Original_Lot_Number IS NULL AND Lot_Number IS NU" +
        //        "LL) AND (Misc_Charges = @Original_Misc_Charges OR @Original_Misc_Charges IS NULL" +
        //        " AND Misc_Charges IS NULL) AND (Model_Year = @Original_Model_Year OR @Original_M" +
        //        "odel_Year IS NULL AND Model_Year IS NULL) AND (Num_Prim_Containers = @Original_N" +
        //        "um_Prim_Containers OR @Original_Num_Prim_Containers IS NULL AND Num_Prim_Contain" +
        //        "ers IS NULL) AND (Num_Sec_Containers = @Original_Num_Sec_Containers OR @Original" +
        //        "_Num_Sec_Containers IS NULL AND Num_Sec_Containers IS NULL) AND (Part_Desc = @Or" +
        //        "iginal_Part_Desc OR @Original_Part_Desc IS NULL AND Part_Desc IS NULL) AND (Part" +
        //        "_Number = @Original_Part_Number OR @Original_Part_Number IS NULL AND Part_Number" +
        //        " IS NULL) AND (Po_No = @Original_Po_No OR @Original_Po_No IS NULL AND Po_No IS N" +
        //        "ULL) AND (Prim_Container_Code = @Original_Prim_Container_Code OR @Original_Prim_" +
        //        "Container_Code IS NULL AND Prim_Container_Code IS NULL) AND (Prim_Container_Desc" +
        //        " = @Original_Prim_Container_Desc OR @Original_Prim_Container_Desc IS NULL AND Pr" +
        //        "im_Container_Desc IS NULL) AND (Prim_Container_Weight = @Original_Prim_Container" +
        //        "_Weight OR @Original_Prim_Container_Weight IS NULL AND Prim_Container_Weight IS " +
        //        "NULL) AND (Qty_Shipped = @Original_Qty_Shipped OR @Original_Qty_Shipped IS NULL " +
        //        "AND Qty_Shipped IS NULL) AND (Sales_Rep = @Original_Sales_Rep OR @Original_Sales" +
        //        "_Rep IS NULL AND Sales_Rep IS NULL) AND (Salesman_Comm = @Original_Salesman_Comm" +
        //        " OR @Original_Salesman_Comm IS NULL AND Salesman_Comm IS NULL) AND (Sec_Containe" +
        //        "r_Code = @Original_Sec_Container_Code OR @Original_Sec_Container_Code IS NULL AN" +
        //        "D Sec_Container_Code IS NULL) AND (Sec_Container_Desc = @Original_Sec_Container_" +
        //        "Desc OR @Original_Sec_Container_Desc IS NULL AND Sec_Container_Desc IS NULL) AND" +
        //        " (Sec_Container_Weight = @Original_Sec_Container_Weight OR @Original_Sec_Contain" +
        //        "er_Weight IS NULL AND Sec_Container_Weight IS NULL) AND (Setup_Charge = @Origina" +
        //        "l_Setup_Charge OR @Original_Setup_Charge IS NULL AND Setup_Charge IS NULL) AND (" +
        //        "Unit_Cost = @Original_Unit_Cost OR @Original_Unit_Cost IS NULL AND Unit_Cost IS " +
        //        "NULL) AND (Unit_Price = @Original_Unit_Price OR @Original_Unit_Price IS NULL AND" +
        //        " Unit_Price IS NULL) AND (Uom = @Original_Uom OR @Original_Uom IS NULL AND Uom I" +
        //        "S NULL) AND (Warehouse_Code = @Original_Warehouse_Code OR @Original_Warehouse_Co" +
        //        "de IS NULL AND Warehouse_Code IS NULL); SELECT Actual_Ship_Date, Shipper_Num, Li" +
        //        "ne_Num, Item_Code, Po_No, Part_Number, Part_Desc, Cum_Shipped, Gross_Weight, Qty" +
        //        "_Shipped, Unit_Price, Extension, Num_Prim_Containers, Prim_Container_Code, Prim_" +
        //        "Container_Desc, Prim_Container_Weight, Num_Sec_Containers, Sec_Container_Code, S" +
        //        "ec_Container_Desc, Sec_Container_Weight, Uom, Unit_Cost, Salesman_Comm, Sales_Re" +
        //        "p, Heat_Number, Lot_Number, Warehouse_Code, Deviation_Num, Invoice_Num, Loose_Co" +
        //        "ntainer, Handling_Charge, Setup_Charge, Job_Code, Model_Year, Eng_Change, Misc_C" +
        //        "harges, Clause_No1, Charge_Amt1, Clause_No2, Charge_Amt2, Clause_No3, Charge_Amt" +
        //        "3 FROM EDI10011 WHERE (Actual_Ship_Date = @Actual_Ship_Date) AND (Line_Num = @Li" +
        //        "ne_Num) AND (Shipper_Num = @Shipper_Num)";
        //    this.sqlUpdateCommand3.Connection = this.conn;
        //    this.sqlUpdateCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Actual_Ship_Date", System.Data.SqlDbType.DateTime, 8, "Actual_Ship_Date"));
        //    this.sqlUpdateCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Shipper_Num", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Shipper_Num", System.Data.DataRowVersion.Current, null));
        //    this.sqlUpdateCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Line_Num", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Line_Num", System.Data.DataRowVersion.Current, null));
        //    this.sqlUpdateCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Item_Code", System.Data.SqlDbType.VarChar, 22, "Item_Code"));
        //    this.sqlUpdateCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Po_No", System.Data.SqlDbType.VarChar, 20, "Po_No"));
        //    this.sqlUpdateCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Part_Number", System.Data.SqlDbType.VarChar, 22, "Part_Number"));
        //    this.sqlUpdateCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Part_Desc", System.Data.SqlDbType.VarChar, 35, "Part_Desc"));
        //    this.sqlUpdateCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Cum_Shipped", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Cum_Shipped", System.Data.DataRowVersion.Current, null));
        //    this.sqlUpdateCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Gross_Weight", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Gross_Weight", System.Data.DataRowVersion.Current, null));
        //    this.sqlUpdateCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Qty_Shipped", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Qty_Shipped", System.Data.DataRowVersion.Current, null));
        //    this.sqlUpdateCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Unit_Price", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Unit_Price", System.Data.DataRowVersion.Current, null));
        //    this.sqlUpdateCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Extension", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Extension", System.Data.DataRowVersion.Current, null));
        //    this.sqlUpdateCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Num_Prim_Containers", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Num_Prim_Containers", System.Data.DataRowVersion.Current, null));
        //    this.sqlUpdateCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Prim_Container_Code", System.Data.SqlDbType.VarChar, 10, "Prim_Container_Code"));
        //    this.sqlUpdateCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Prim_Container_Desc", System.Data.SqlDbType.VarChar, 25, "Prim_Container_Desc"));
        //    this.sqlUpdateCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Prim_Container_Weight", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Prim_Container_Weight", System.Data.DataRowVersion.Current, null));
        //    this.sqlUpdateCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Num_Sec_Containers", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Num_Sec_Containers", System.Data.DataRowVersion.Current, null));
        //    this.sqlUpdateCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Sec_Container_Code", System.Data.SqlDbType.VarChar, 10, "Sec_Container_Code"));
        //    this.sqlUpdateCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Sec_Container_Desc", System.Data.SqlDbType.VarChar, 25, "Sec_Container_Desc"));
        //    this.sqlUpdateCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Sec_Container_Weight", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Sec_Container_Weight", System.Data.DataRowVersion.Current, null));
        //    this.sqlUpdateCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Uom", System.Data.SqlDbType.VarChar, 4, "Uom"));
        //    this.sqlUpdateCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Unit_Cost", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Unit_Cost", System.Data.DataRowVersion.Current, null));
        //    this.sqlUpdateCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Salesman_Comm", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Salesman_Comm", System.Data.DataRowVersion.Current, null));
        //    this.sqlUpdateCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Sales_Rep", System.Data.SqlDbType.VarChar, 6, "Sales_Rep"));
        //    this.sqlUpdateCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Heat_Number", System.Data.SqlDbType.VarChar, 16, "Heat_Number"));
        //    this.sqlUpdateCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Lot_Number", System.Data.SqlDbType.VarChar, 16, "Lot_Number"));
        //    this.sqlUpdateCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Warehouse_Code", System.Data.SqlDbType.VarChar, 6, "Warehouse_Code"));
        //    this.sqlUpdateCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Deviation_Num", System.Data.SqlDbType.VarChar, 45, "Deviation_Num"));
        //    this.sqlUpdateCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Invoice_Num", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Invoice_Num", System.Data.DataRowVersion.Current, null));
        //    this.sqlUpdateCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Loose_Container", System.Data.SqlDbType.VarChar, 1, "Loose_Container"));
        //    this.sqlUpdateCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Handling_Charge", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Handling_Charge", System.Data.DataRowVersion.Current, null));
        //    this.sqlUpdateCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Setup_Charge", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Setup_Charge", System.Data.DataRowVersion.Current, null));
        //    this.sqlUpdateCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Job_Code", System.Data.SqlDbType.VarChar, 1, "Job_Code"));
        //    this.sqlUpdateCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Model_Year", System.Data.SqlDbType.VarChar, 2, "Model_Year"));
        //    this.sqlUpdateCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Eng_Change", System.Data.SqlDbType.VarChar, 10, "Eng_Change"));
        //    this.sqlUpdateCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Misc_Charges", System.Data.SqlDbType.VarChar, 1, "Misc_Charges"));
        //    this.sqlUpdateCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Clause_No1", System.Data.SqlDbType.VarChar, 10, "Clause_No1"));
        //    this.sqlUpdateCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Charge_Amt1", System.Data.SqlDbType.VarChar, 10, "Charge_Amt1"));
        //    this.sqlUpdateCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Clause_No2", System.Data.SqlDbType.VarChar, 10, "Clause_No2"));
        //    this.sqlUpdateCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Charge_Amt2", System.Data.SqlDbType.VarChar, 10, "Charge_Amt2"));
        //    this.sqlUpdateCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Clause_No3", System.Data.SqlDbType.VarChar, 10, "Clause_No3"));
        //    this.sqlUpdateCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Charge_Amt3", System.Data.SqlDbType.VarChar, 10, "Charge_Amt3"));
        //    this.sqlUpdateCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Actual_Ship_Date", System.Data.SqlDbType.DateTime, 8, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Actual_Ship_Date", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Line_Num", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Line_Num", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Shipper_Num", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Shipper_Num", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Charge_Amt1", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Charge_Amt1", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Charge_Amt2", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Charge_Amt2", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Charge_Amt3", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Charge_Amt3", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Clause_No1", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Clause_No1", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Clause_No2", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Clause_No2", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Clause_No3", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Clause_No3", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Cum_Shipped", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Cum_Shipped", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Deviation_Num", System.Data.SqlDbType.VarChar, 45, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Deviation_Num", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Eng_Change", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Eng_Change", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Extension", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Extension", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Gross_Weight", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Gross_Weight", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Handling_Charge", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Handling_Charge", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Heat_Number", System.Data.SqlDbType.VarChar, 16, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Heat_Number", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Invoice_Num", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Invoice_Num", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Item_Code", System.Data.SqlDbType.VarChar, 22, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Item_Code", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Job_Code", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Job_Code", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Loose_Container", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Loose_Container", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Lot_Number", System.Data.SqlDbType.VarChar, 16, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Lot_Number", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Misc_Charges", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Misc_Charges", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Model_Year", System.Data.SqlDbType.VarChar, 2, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Model_Year", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Num_Prim_Containers", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Num_Prim_Containers", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Num_Sec_Containers", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Num_Sec_Containers", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Part_Desc", System.Data.SqlDbType.VarChar, 35, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Part_Desc", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Part_Number", System.Data.SqlDbType.VarChar, 22, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Part_Number", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Po_No", System.Data.SqlDbType.VarChar, 20, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Po_No", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Prim_Container_Code", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Prim_Container_Code", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Prim_Container_Desc", System.Data.SqlDbType.VarChar, 25, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Prim_Container_Desc", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Prim_Container_Weight", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Prim_Container_Weight", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Qty_Shipped", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Qty_Shipped", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Sales_Rep", System.Data.SqlDbType.VarChar, 6, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Sales_Rep", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Salesman_Comm", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Salesman_Comm", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Sec_Container_Code", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Sec_Container_Code", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Sec_Container_Desc", System.Data.SqlDbType.VarChar, 25, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Sec_Container_Desc", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Sec_Container_Weight", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Sec_Container_Weight", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Setup_Charge", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Setup_Charge", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Unit_Cost", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Unit_Cost", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Unit_Price", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Unit_Price", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Uom", System.Data.SqlDbType.VarChar, 4, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Uom", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand3.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Warehouse_Code", System.Data.SqlDbType.VarChar, 6, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Warehouse_Code", System.Data.DataRowVersion.Original, null));
        //    // 
        //    // dsEdiComm1
        //    // 
        //    this.dsEdiComm1.DataSetName = "dsEdiComm";
        //    this.dsEdiComm1.Locale = new System.Globalization.CultureInfo("en-US");
        //    // 
        //    // sqlSelectCommand2
        //    // 
        //    this.sqlSelectCommand2.CommandText = @"SELECT Shipper_Num, Invoice_Num, Ship_Date, Supplier, Bol_Num, Cust_Code, Cust_Name, Cust_Addr1, Cust_Addr2, Cust_City, Cust_State, Cust_Zip_Code, Ship_To, Cust_Ship_To_Name, Cust_Ship_To_Addr1, Cust_Ship_To_Addr2, Cust_Ship_To_City, Cust_Ship_To_State, Cust_Ship_To_Zip_Code, Carrier_Addr1, Carrier_Addr2, Ship_Via_Code, Ship_Via_Desc, Term_Code, Term_Desc, Mfg_Source, Asn_Destination, Asn_Mode, Source, Container_Weight, Total_Containers, Total_Gross_Weight, Sales_Tax, Freight, Handling, Setup_Charge, Sub_Total, Other, Total, Lines, Ship_Code, Total_Prim_Containers, Total_Sec_Containers, Bol_Msg_Cd, Asn_Flag, Asn_Supplier, Asn_Pickup, Asn_Deliver, Abbr_Plt_Name, Consignee_Code, Consigned_To, Delvr_Name, Delvr_Addr1, Delvr_Addr2, Delvr_Addr3, Consolidate, Aiag_Asn_Flag, Ship_Method, Ship_Method_Desc, Asn_Plant, Prt_Shipper, Prt_Bol, Prt_Invoice, Prt_Export_Paper, Send_Asn, Export_Paper, Premium_Trans, Window_Time, Depart_Time, Pool_Point, Dealer_Direct, Dealer_Order_Num, Dealer_Code, Carrier_Pro_Num, Broker_Carrier, Broker_Scac_Code, Trailer_Num, Airbill_Tracking_Num, Dock_Code, Line_Feed, Kanban, Plant_Code, Final_Dest, Mixed_Master_Serial_Num, Aetc_Num, Aetc_Code, Payment_Method, Order_Num, Delivery_Arrival_Date, Delivery_Arrival_Time, File_Id, Ready_To_Send, Create_Trans_Set, Equipment_Code, Service_Plant, Sli_Number, Draw_Rev_Num, Tracking_Number FROM EDI10005 WHERE (Shipper_Num = @Shipper_Num)";
        //    this.sqlSelectCommand2.Connection = this.conn;
        //    this.sqlSelectCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Shipper_Num", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Shipper_Num", System.Data.DataRowVersion.Current, null));
        //    // 
        //    // sqlInsertCommand2
        //    // 
        //    this.sqlInsertCommand2.CommandText = "INSERT INTO EDI10005(Shipper_Num, Invoice_Num, Ship_Date, Supplier, Bol_Num, Cust" +
        //        "_Code, Cust_Name, Cust_Addr1, Cust_Addr2, Cust_City, Cust_State, Cust_Zip_Code, " +
        //        "Ship_To, Cust_Ship_To_Name, Cust_Ship_To_Addr1, Cust_Ship_To_Addr2, Cust_Ship_To" +
        //        "_City, Cust_Ship_To_State, Cust_Ship_To_Zip_Code, Carrier_Addr1, Carrier_Addr2, " +
        //        "Ship_Via_Code, Ship_Via_Desc, Term_Code, Term_Desc, Mfg_Source, Asn_Destination," +
        //        " Asn_Mode, Source, Container_Weight, Total_Containers, Total_Gross_Weight, Sales" +
        //        "_Tax, Freight, Handling, Setup_Charge, Sub_Total, Other, Total, Lines, Ship_Code" +
        //        ", Total_Prim_Containers, Total_Sec_Containers, Bol_Msg_Cd, Asn_Flag, Asn_Supplie" +
        //        "r, Asn_Pickup, Asn_Deliver, Abbr_Plt_Name, Consignee_Code, Consigned_To, Delvr_N" +
        //        "ame, Delvr_Addr1, Delvr_Addr2, Delvr_Addr3, Consolidate, Aiag_Asn_Flag, Ship_Met" +
        //        "hod, Ship_Method_Desc, Asn_Plant, Prt_Shipper, Prt_Bol, Prt_Invoice, Prt_Export_" +
        //        "Paper, Send_Asn, Export_Paper, Premium_Trans, Window_Time, Depart_Time, Pool_Poi" +
        //        "nt, Dealer_Direct, Dealer_Order_Num, Dealer_Code, Carrier_Pro_Num, Broker_Carrie" +
        //        "r, Broker_Scac_Code, Trailer_Num, Airbill_Tracking_Num, Dock_Code, Line_Feed, Ka" +
        //        "nban, Plant_Code, Final_Dest, Mixed_Master_Serial_Num, Aetc_Num, Aetc_Code, Paym" +
        //        "ent_Method, Order_Num, Delivery_Arrival_Date, Delivery_Arrival_Time, File_Id, Re" +
        //        "ady_To_Send, Create_Trans_Set, Equipment_Code, Service_Plant, Sli_Number, Draw_R" +
        //        "ev_Num, Tracking_Number) VALUES (@Shipper_Num, @Invoice_Num, @Ship_Date, @Supplier, @Bol_Num, @Cu" +
        //        "st_Code, @Cust_Name, @Cust_Addr1, @Cust_Addr2, @Cust_City, @Cust_State, @Cust_Zi" +
        //        "p_Code, @Ship_To, @Cust_Ship_To_Name, @Cust_Ship_To_Addr1, @Cust_Ship_To_Addr2, " +
        //        "@Cust_Ship_To_City, @Cust_Ship_To_State, @Cust_Ship_To_Zip_Code, @Carrier_Addr1," +
        //        " @Carrier_Addr2, @Ship_Via_Code, @Ship_Via_Desc, @Term_Code, @Term_Desc, @Mfg_So" +
        //        "urce, @Asn_Destination, @Asn_Mode, @Source, @Container_Weight, @Total_Containers" +
        //        ", @Total_Gross_Weight, @Sales_Tax, @Freight, @Handling, @Setup_Charge, @Sub_Tota" +
        //        "l, @Other, @Total, @Lines, @Ship_Code, @Total_Prim_Containers, @Total_Sec_Contai" +
        //        "ners, @Bol_Msg_Cd, @Asn_Flag, @Asn_Supplier, @Asn_Pickup, @Asn_Deliver, @Abbr_Pl" +
        //        "t_Name, @Consignee_Code, @Consigned_To, @Delvr_Name, @Delvr_Addr1, @Delvr_Addr2," +
        //        " @Delvr_Addr3, @Consolidate, @Aiag_Asn_Flag, @Ship_Method, @Ship_Method_Desc, @A" +
        //        "sn_Plant, @Prt_Shipper, @Prt_Bol, @Prt_Invoice, @Prt_Export_Paper, @Send_Asn, @E" +
        //        "xport_Paper, @Premium_Trans, @Window_Time, @Depart_Time, @Pool_Point, @Dealer_Di" +
        //        "rect, @Dealer_Order_Num, @Dealer_Code, @Carrier_Pro_Num, @Broker_Carrier, @Broke" +
        //        "r_Scac_Code, @Trailer_Num, @Airbill_Tracking_Num, @Dock_Code, @Line_Feed, @Kanba" +
        //        "n, @Plant_Code, @Final_Dest, @Mixed_Master_Serial_Num, @Aetc_Num, @Aetc_Code, @P" +
        //        "ayment_Method, @Order_Num, @Delivery_Arrival_Date, @Delivery_Arrival_Time, @File" +
        //        "_Id, @Ready_To_Send, @Create_Trans_Set, @Equipment_Code, @Service_Plant, @Sli_Nu" +
        //        "mber, @Draw_Rev_Num, @Tracking_Number); SELECT Shipper_Num, Invoice_Num, Ship_Date, Supplier, Bol_" +
        //        "Num, Cust_Code, Cust_Name, Cust_Addr1, Cust_Addr2, Cust_City, Cust_State, Cust_Z" +
        //        "ip_Code, Ship_To, Cust_Ship_To_Name, Cust_Ship_To_Addr1, Cust_Ship_To_Addr2, Cus" +
        //        "t_Ship_To_City, Cust_Ship_To_State, Cust_Ship_To_Zip_Code, Carrier_Addr1, Carrie" +
        //        "r_Addr2, Ship_Via_Code, Ship_Via_Desc, Term_Code, Term_Desc, Mfg_Source, Asn_Des" +
        //        "tination, Asn_Mode, Source, Container_Weight, Total_Containers, Total_Gross_Weig" +
        //        "ht, Sales_Tax, Freight, Handling, Setup_Charge, Sub_Total, Other, Total, Lines, " +
        //        "Ship_Code, Total_Prim_Containers, Total_Sec_Containers, Bol_Msg_Cd, Asn_Flag, As" +
        //        "n_Supplier, Asn_Pickup, Asn_Deliver, Abbr_Plt_Name, Consignee_Code, Consigned_To" +
        //        ", Delvr_Name, Delvr_Addr1, Delvr_Addr2, Delvr_Addr3, Consolidate, Aiag_Asn_Flag," +
        //        " Ship_Method, Ship_Method_Desc, Asn_Plant, Prt_Shipper, Prt_Bol, Prt_Invoice, Pr" +
        //        "t_Export_Paper, Send_Asn, Export_Paper, Premium_Trans, Window_Time, Depart_Time," +
        //        " Pool_Point, Dealer_Direct, Dealer_Order_Num, Dealer_Code, Carrier_Pro_Num, Brok" +
        //        "er_Carrier, Broker_Scac_Code, Trailer_Num, Airbill_Tracking_Num, Dock_Code, Line" +
        //        "_Feed, Kanban, Plant_Code, Final_Dest, Mixed_Master_Serial_Num, Aetc_Num, Aetc_C" +
        //        "ode, Payment_Method, Order_Num, Delivery_Arrival_Date, Delivery_Arrival_Time, Fi" +
        //        "le_Id, Ready_To_Send, Create_Trans_Set, Equipment_Code, Service_Plant, Sli_Numbe" +
        //        "r, Draw_Rev_Num, Tracking_Number FROM EDI10005 WHERE (Shipper_Num = @Shipper_Num)";
        //    this.sqlInsertCommand2.Connection = this.conn;
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Shipper_Num", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Shipper_Num", System.Data.DataRowVersion.Current, null));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Invoice_Num", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Invoice_Num", System.Data.DataRowVersion.Current, null));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Ship_Date", System.Data.SqlDbType.DateTime, 8, "Ship_Date"));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Supplier", System.Data.SqlDbType.VarChar, 15, "Supplier"));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Bol_Num", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Bol_Num", System.Data.DataRowVersion.Current, null));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Cust_Code", System.Data.SqlDbType.VarChar, 10, "Cust_Code"));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Cust_Name", System.Data.SqlDbType.VarChar, 35, "Cust_Name"));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Cust_Addr1", System.Data.SqlDbType.VarChar, 35, "Cust_Addr1"));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Cust_Addr2", System.Data.SqlDbType.VarChar, 35, "Cust_Addr2"));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Cust_City", System.Data.SqlDbType.VarChar, 25, "Cust_City"));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Cust_State", System.Data.SqlDbType.VarChar, 2, "Cust_State"));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Cust_Zip_Code", System.Data.SqlDbType.VarChar, 10, "Cust_Zip_Code"));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Ship_To", System.Data.SqlDbType.VarChar, 15, "Ship_To"));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Cust_Ship_To_Name", System.Data.SqlDbType.VarChar, 35, "Cust_Ship_To_Name"));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Cust_Ship_To_Addr1", System.Data.SqlDbType.VarChar, 35, "Cust_Ship_To_Addr1"));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Cust_Ship_To_Addr2", System.Data.SqlDbType.VarChar, 35, "Cust_Ship_To_Addr2"));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Cust_Ship_To_City", System.Data.SqlDbType.VarChar, 25, "Cust_Ship_To_City"));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Cust_Ship_To_State", System.Data.SqlDbType.VarChar, 6, "Cust_Ship_To_State"));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Cust_Ship_To_Zip_Code", System.Data.SqlDbType.VarChar, 10, "Cust_Ship_To_Zip_Code"));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Carrier_Addr1", System.Data.SqlDbType.VarChar, 30, "Carrier_Addr1"));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Carrier_Addr2", System.Data.SqlDbType.VarChar, 30, "Carrier_Addr2"));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Ship_Via_Code", System.Data.SqlDbType.VarChar, 2, "Ship_Via_Code"));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Ship_Via_Desc", System.Data.SqlDbType.VarChar, 15, "Ship_Via_Desc"));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Term_Code", System.Data.SqlDbType.VarChar, 2, "Term_Code"));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Term_Desc", System.Data.SqlDbType.VarChar, 15, "Term_Desc"));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Mfg_Source", System.Data.SqlDbType.VarChar, 15, "Mfg_Source"));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Asn_Destination", System.Data.SqlDbType.VarChar, 15, "Asn_Destination"));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Asn_Mode", System.Data.SqlDbType.VarChar, 3, "Asn_Mode"));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Source", System.Data.SqlDbType.VarChar, 12, "Source"));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Container_Weight", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Container_Weight", System.Data.DataRowVersion.Current, null));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Total_Containers", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Total_Containers", System.Data.DataRowVersion.Current, null));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Total_Gross_Weight", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Total_Gross_Weight", System.Data.DataRowVersion.Current, null));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Sales_Tax", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Sales_Tax", System.Data.DataRowVersion.Current, null));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Freight", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Freight", System.Data.DataRowVersion.Current, null));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Handling", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Handling", System.Data.DataRowVersion.Current, null));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Setup_Charge", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Setup_Charge", System.Data.DataRowVersion.Current, null));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Sub_Total", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Sub_Total", System.Data.DataRowVersion.Current, null));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Other", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Other", System.Data.DataRowVersion.Current, null));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Total", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Total", System.Data.DataRowVersion.Current, null));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Lines", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Lines", System.Data.DataRowVersion.Current, null));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Ship_Code", System.Data.SqlDbType.VarChar, 4, "Ship_Code"));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Total_Prim_Containers", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Total_Prim_Containers", System.Data.DataRowVersion.Current, null));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Total_Sec_Containers", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Total_Sec_Containers", System.Data.DataRowVersion.Current, null));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Bol_Msg_Cd", System.Data.SqlDbType.VarChar, 2, "Bol_Msg_Cd"));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Asn_Flag", System.Data.SqlDbType.VarChar, 1, "Asn_Flag"));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Asn_Supplier", System.Data.SqlDbType.VarChar, 15, "Asn_Supplier"));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Asn_Pickup", System.Data.SqlDbType.VarChar, 12, "Asn_Pickup"));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Asn_Deliver", System.Data.SqlDbType.VarChar, 12, "Asn_Deliver"));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Abbr_Plt_Name", System.Data.SqlDbType.VarChar, 15, "Abbr_Plt_Name"));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Consignee_Code", System.Data.SqlDbType.VarChar, 15, "Consignee_Code"));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Consigned_To", System.Data.SqlDbType.VarChar, 30, "Consigned_To"));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Delvr_Name", System.Data.SqlDbType.VarChar, 30, "Delvr_Name"));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Delvr_Addr1", System.Data.SqlDbType.VarChar, 30, "Delvr_Addr1"));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Delvr_Addr2", System.Data.SqlDbType.VarChar, 30, "Delvr_Addr2"));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Delvr_Addr3", System.Data.SqlDbType.VarChar, 30, "Delvr_Addr3"));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Consolidate", System.Data.SqlDbType.VarChar, 1, "Consolidate"));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Aiag_Asn_Flag", System.Data.SqlDbType.VarChar, 1, "Aiag_Asn_Flag"));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Ship_Method", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Ship_Method", System.Data.DataRowVersion.Current, null));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Ship_Method_Desc", System.Data.SqlDbType.VarChar, 10, "Ship_Method_Desc"));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Asn_Plant", System.Data.SqlDbType.VarChar, 15, "Asn_Plant"));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Prt_Shipper", System.Data.SqlDbType.VarChar, 1, "Prt_Shipper"));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Prt_Bol", System.Data.SqlDbType.VarChar, 1, "Prt_Bol"));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Prt_Invoice", System.Data.SqlDbType.VarChar, 1, "Prt_Invoice"));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Prt_Export_Paper", System.Data.SqlDbType.VarChar, 1, "Prt_Export_Paper"));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Send_Asn", System.Data.SqlDbType.VarChar, 1, "Send_Asn"));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Export_Paper", System.Data.SqlDbType.VarChar, 1, "Export_Paper"));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Premium_Trans", System.Data.SqlDbType.VarChar, 1, "Premium_Trans"));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Window_Time", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Window_Time", System.Data.DataRowVersion.Current, null));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Depart_Time", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Depart_Time", System.Data.DataRowVersion.Current, null));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Pool_Point", System.Data.SqlDbType.VarChar, 15, "Pool_Point"));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Dealer_Direct", System.Data.SqlDbType.VarChar, 1, "Dealer_Direct"));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Dealer_Order_Num", System.Data.SqlDbType.VarChar, 12, "Dealer_Order_Num"));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Dealer_Code", System.Data.SqlDbType.VarChar, 12, "Dealer_Code"));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Carrier_Pro_Num", System.Data.SqlDbType.VarChar, 12, "Carrier_Pro_Num"));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Broker_Carrier", System.Data.SqlDbType.VarChar, 1, "Broker_Carrier"));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Broker_Scac_Code", System.Data.SqlDbType.VarChar, 10, "Broker_Scac_Code"));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Trailer_Num", System.Data.SqlDbType.VarChar, 10, "Trailer_Num"));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Airbill_Tracking_Num", System.Data.SqlDbType.VarChar, 10, "Airbill_Tracking_Num"));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Dock_Code", System.Data.SqlDbType.VarChar, 10, "Dock_Code"));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Line_Feed", System.Data.SqlDbType.VarChar, 10, "Line_Feed"));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Kanban", System.Data.SqlDbType.VarChar, 12, "Kanban"));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Plant_Code", System.Data.SqlDbType.VarChar, 10, "Plant_Code"));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Final_Dest", System.Data.SqlDbType.VarChar, 12, "Final_Dest"));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Mixed_Master_Serial_Num", System.Data.SqlDbType.VarChar, 10, "Mixed_Master_Serial_Num"));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Aetc_Num", System.Data.SqlDbType.VarChar, 10, "Aetc_Num"));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Aetc_Code", System.Data.SqlDbType.VarChar, 10, "Aetc_Code"));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Payment_Method", System.Data.SqlDbType.VarChar, 10, "Payment_Method"));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Order_Num", System.Data.SqlDbType.VarChar, 16, "Order_Num"));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Delivery_Arrival_Date", System.Data.SqlDbType.DateTime, 8, "Delivery_Arrival_Date"));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Delivery_Arrival_Time", System.Data.SqlDbType.DateTime, 8, "Delivery_Arrival_Time"));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@File_Id", System.Data.SqlDbType.Int, 4, "File_Id"));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Ready_To_Send", System.Data.SqlDbType.VarChar, 5, "Ready_To_Send"));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Create_Trans_Set", System.Data.SqlDbType.VarChar, 3, "Create_Trans_Set"));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Equipment_Code", System.Data.SqlDbType.VarChar, 10, "Equipment_Code"));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Service_Plant", System.Data.SqlDbType.VarChar, 1, "Service_Plant"));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Sli_Number", System.Data.SqlDbType.VarChar, 10, "Sli_Number"));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Draw_Rev_Num", System.Data.SqlDbType.VarChar, 10, "Draw_Rev_Num"));
        //    this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Tracking_Number", System.Data.SqlDbType.VarChar, 16, "Tracking_Number"));
        //    // 
        //    // sqlUpdateCommand2
        //    // 
        //    this.sqlUpdateCommand2.CommandText = "UPDATE EDI10005 SET Shipper_Num = @Shipper_Num, Invoice_Num = @Invoice_Num, Ship_" +
        //        "Date = @Ship_Date, Supplier = @Supplier, Bol_Num = @Bol_Num, Cust_Code = @Cust_C" +
        //        "ode, Cust_Name = @Cust_Name, Cust_Addr1 = @Cust_Addr1, Cust_Addr2 = @Cust_Addr2," +
        //        " Cust_City = @Cust_City, Cust_State = @Cust_State, Cust_Zip_Code = @Cust_Zip_Cod" +
        //        "e, Ship_To = @Ship_To, Cust_Ship_To_Name = @Cust_Ship_To_Name, Cust_Ship_To_Addr" +
        //        "1 = @Cust_Ship_To_Addr1, Cust_Ship_To_Addr2 = @Cust_Ship_To_Addr2, Cust_Ship_To_" +
        //        "City = @Cust_Ship_To_City, Cust_Ship_To_State = @Cust_Ship_To_State, Cust_Ship_T" +
        //        "o_Zip_Code = @Cust_Ship_To_Zip_Code, Carrier_Addr1 = @Carrier_Addr1, Carrier_Add" +
        //        "r2 = @Carrier_Addr2, Ship_Via_Code = @Ship_Via_Code, Ship_Via_Desc = @Ship_Via_D" +
        //        "esc, Term_Code = @Term_Code, Term_Desc = @Term_Desc, Mfg_Source = @Mfg_Source, A" +
        //        "sn_Destination = @Asn_Destination, Asn_Mode = @Asn_Mode, Source = @Source, Conta" +
        //        "iner_Weight = @Container_Weight, Total_Containers = @Total_Containers, Total_Gro" +
        //        "ss_Weight = @Total_Gross_Weight, Sales_Tax = @Sales_Tax, Freight = @Freight, Han" +
        //        "dling = @Handling, Setup_Charge = @Setup_Charge, Sub_Total = @Sub_Total, Other =" +
        //        " @Other, Total = @Total, Lines = @Lines, Ship_Code = @Ship_Code, Total_Prim_Cont" +
        //        "ainers = @Total_Prim_Containers, Total_Sec_Containers = @Total_Sec_Containers, B" +
        //        "ol_Msg_Cd = @Bol_Msg_Cd, Asn_Flag = @Asn_Flag, Asn_Supplier = @Asn_Supplier, Asn" +
        //        "_Pickup = @Asn_Pickup, Asn_Deliver = @Asn_Deliver, Abbr_Plt_Name = @Abbr_Plt_Nam" +
        //        "e, Consignee_Code = @Consignee_Code, Consigned_To = @Consigned_To, Delvr_Name = " +
        //        "@Delvr_Name, Delvr_Addr1 = @Delvr_Addr1, Delvr_Addr2 = @Delvr_Addr2, Delvr_Addr3" +
        //        " = @Delvr_Addr3, Consolidate = @Consolidate, Aiag_Asn_Flag = @Aiag_Asn_Flag, Shi" +
        //        "p_Method = @Ship_Method, Ship_Method_Desc = @Ship_Method_Desc, Asn_Plant = @Asn_" +
        //        "Plant, Prt_Shipper = @Prt_Shipper, Prt_Bol = @Prt_Bol, Prt_Invoice = @Prt_Invoic" +
        //        "e, Prt_Export_Paper = @Prt_Export_Paper, Send_Asn = @Send_Asn, Export_Paper = @E" +
        //        "xport_Paper, Premium_Trans = @Premium_Trans, Window_Time = @Window_Time, Depart_" +
        //        "Time = @Depart_Time, Pool_Point = @Pool_Point, Dealer_Direct = @Dealer_Direct, D" +
        //        "ealer_Order_Num = @Dealer_Order_Num, Dealer_Code = @Dealer_Code, Carrier_Pro_Num" +
        //        " = @Carrier_Pro_Num, Broker_Carrier = @Broker_Carrier, Broker_Scac_Code = @Broke" +
        //        "r_Scac_Code, Trailer_Num = @Trailer_Num, Airbill_Tracking_Num = @Airbill_Trackin" +
        //        "g_Num, Dock_Code = @Dock_Code, Line_Feed = @Line_Feed, Kanban = @Kanban, Plant_C" +
        //        "ode = @Plant_Code, Final_Dest = @Final_Dest, Mixed_Master_Serial_Num = @Mixed_Ma" +
        //        "ster_Serial_Num, Aetc_Num = @Aetc_Num, Aetc_Code = @Aetc_Code, Payment_Method = " +
        //        "@Payment_Method, Order_Num = @Order_Num, Delivery_Arrival_Date = @Delivery_Arriv" +
        //        "al_Date, Delivery_Arrival_Time = @Delivery_Arrival_Time, File_Id = @File_Id, Rea" +
        //        "dy_To_Send = @Ready_To_Send, Create_Trans_Set = @Create_Trans_Set, Equipment_Cod" +
        //        "e = @Equipment_Code, Service_Plant = @Service_Plant, Sli_Number = @Sli_Number, D" +
        //        "raw_Rev_Num = @Draw_Rev_Num, Tracking_Number = @Tracking_Number WHERE (Shipper_Num = @Original_Shipper_Num) AND (Abb" +
        //        "r_Plt_Name = @Original_Abbr_Plt_Name OR @Original_Abbr_Plt_Name IS NULL AND Abbr" +
        //        "_Plt_Name IS NULL) AND (Aetc_Code = @Original_Aetc_Code OR @Original_Aetc_Code I" +
        //        "S NULL AND Aetc_Code IS NULL) AND (Aetc_Num = @Original_Aetc_Num OR @Original_Ae" +
        //        "tc_Num IS NULL AND Aetc_Num IS NULL) AND (Aiag_Asn_Flag = @Original_Aiag_Asn_Fla" +
        //        "g OR @Original_Aiag_Asn_Flag IS NULL AND Aiag_Asn_Flag IS NULL) AND (Airbill_Tra" +
        //        "cking_Num = @Original_Airbill_Tracking_Num OR @Original_Airbill_Tracking_Num IS " +
        //        "NULL AND Airbill_Tracking_Num IS NULL) AND (Asn_Deliver = @Original_Asn_Deliver " +
        //        "OR @Original_Asn_Deliver IS NULL AND Asn_Deliver IS NULL) AND (Asn_Destination =" +
        //        " @Original_Asn_Destination OR @Original_Asn_Destination IS NULL AND Asn_Destinat" +
        //        "ion IS NULL) AND (Asn_Flag = @Original_Asn_Flag OR @Original_Asn_Flag IS NULL AN" +
        //        "D Asn_Flag IS NULL) AND (Asn_Mode = @Original_Asn_Mode OR @Original_Asn_Mode IS " +
        //        "NULL AND Asn_Mode IS NULL) AND (Asn_Pickup = @Original_Asn_Pickup OR @Original_A" +
        //        "sn_Pickup IS NULL AND Asn_Pickup IS NULL) AND (Asn_Plant = @Original_Asn_Plant O" +
        //        "R @Original_Asn_Plant IS NULL AND Asn_Plant IS NULL) AND (Asn_Supplier = @Origin" +
        //        "al_Asn_Supplier OR @Original_Asn_Supplier IS NULL AND Asn_Supplier IS NULL) AND " +
        //        "(Bol_Msg_Cd = @Original_Bol_Msg_Cd OR @Original_Bol_Msg_Cd IS NULL AND Bol_Msg_C" +
        //        "d IS NULL) AND (Bol_Num = @Original_Bol_Num OR @Original_Bol_Num IS NULL AND Bol" +
        //        "_Num IS NULL) AND (Broker_Carrier = @Original_Broker_Carrier OR @Original_Broker" +
        //        "_Carrier IS NULL AND Broker_Carrier IS NULL) AND (Broker_Scac_Code = @Original_B" +
        //        "roker_Scac_Code OR @Original_Broker_Scac_Code IS NULL AND Broker_Scac_Code IS NU" +
        //        "LL) AND (Carrier_Addr1 = @Original_Carrier_Addr1 OR @Original_Carrier_Addr1 IS N" +
        //        "ULL AND Carrier_Addr1 IS NULL) AND (Carrier_Addr2 = @Original_Carrier_Addr2 OR @" +
        //        "Original_Carrier_Addr2 IS NULL AND Carrier_Addr2 IS NULL) AND (Carrier_Pro_Num =" +
        //        " @Original_Carrier_Pro_Num OR @Original_Carrier_Pro_Num IS NULL AND Carrier_Pro_" +
        //        "Num IS NULL) AND (Consigned_To = @Original_Consigned_To OR @Original_Consigned_T" +
        //        "o IS NULL AND Consigned_To IS NULL) AND (Consignee_Code = @Original_Consignee_Co" +
        //        "de OR @Original_Consignee_Code IS NULL AND Consignee_Code IS NULL) AND (Consolid" +
        //        "ate = @Original_Consolidate OR @Original_Consolidate IS NULL AND Consolidate IS " +
        //        "NULL) AND (Container_Weight = @Original_Container_Weight OR @Original_Container_" +
        //        "Weight IS NULL AND Container_Weight IS NULL) AND (Create_Trans_Set = @Original_C" +
        //        "reate_Trans_Set OR @Original_Create_Trans_Set IS NULL AND Create_Trans_Set IS NU" +
        //        "LL) AND (Cust_Addr1 = @Original_Cust_Addr1 OR @Original_Cust_Addr1 IS NULL AND C" +
        //        "ust_Addr1 IS NULL) AND (Cust_Addr2 = @Original_Cust_Addr2 OR @Original_Cust_Addr" +
        //        "2 IS NULL AND Cust_Addr2 IS NULL) AND (Cust_City = @Original_Cust_City OR @Origi" +
        //        "nal_Cust_City IS NULL AND Cust_City IS NULL) AND (Cust_Code = @Original_Cust_Cod" +
        //        "e OR @Original_Cust_Code IS NULL AND Cust_Code IS NULL) AND (Cust_Name = @Origin" +
        //        "al_Cust_Name OR @Original_Cust_Name IS NULL AND Cust_Name IS NULL) AND (Cust_Shi" +
        //        "p_To_Addr1 = @Original_Cust_Ship_To_Addr1 OR @Original_Cust_Ship_To_Addr1 IS NUL" +
        //        "L AND Cust_Ship_To_Addr1 IS NULL) AND (Cust_Ship_To_Addr2 = @Original_Cust_Ship_" +
        //        "To_Addr2 OR @Original_Cust_Ship_To_Addr2 IS NULL AND Cust_Ship_To_Addr2 IS NULL)" +
        //        " AND (Cust_Ship_To_City = @Original_Cust_Ship_To_City OR @Original_Cust_Ship_To_" +
        //        "City IS NULL AND Cust_Ship_To_City IS NULL) AND (Cust_Ship_To_Name = @Original_C" +
        //        "ust_Ship_To_Name OR @Original_Cust_Ship_To_Name IS NULL AND Cust_Ship_To_Name IS" +
        //        " NULL) AND (Cust_Ship_To_State = @Original_Cust_Ship_To_State OR @Original_Cust_" +
        //        "Ship_To_State IS NULL AND Cust_Ship_To_State IS NULL) AND (Cust_Ship_To_Zip_Code" +
        //        " = @Original_Cust_Ship_To_Zip_Code OR @Original_Cust_Ship_To_Zip_Code IS NULL AN" +
        //        "D Cust_Ship_To_Zip_Code IS NULL) AND (Cust_State = @Original_Cust_State OR @Orig" +
        //        "inal_Cust_State IS NULL AND Cust_State IS NULL) AND (Cust_Zip_Code = @Original_C" +
        //        "ust_Zip_Code OR @Original_Cust_Zip_Code IS NULL AND Cust_Zip_Code IS NULL) AND (" +
        //        "Dealer_Code = @Original_Dealer_Code OR @Original_Dealer_Code IS NULL AND Dealer_" +
        //        "Code IS NULL) AND (Dealer_Direct = @Original_Dealer_Direct OR @Original_Dealer_D" +
        //        "irect IS NULL AND Dealer_Direct IS NULL) AND (Dealer_Order_Num = @Original_Deale" +
        //        "r_Order_Num OR @Original_Dealer_Order_Num IS NULL AND Dealer_Order_Num IS NULL) " +
        //        "AND (Delivery_Arrival_Date = @Original_Delivery_Arrival_Date OR @Original_Delive" +
        //        "ry_Arrival_Date IS NULL AND Delivery_Arrival_Date IS NULL) AND (Delivery_Arrival" +
        //        "_Time = @Original_Delivery_Arrival_Time OR @Original_Delivery_Arrival_Time IS NU" +
        //        "LL AND Delivery_Arrival_Time IS NULL) AND (Delvr_Addr1 = @Original_Delvr_Addr1 O" +
        //        "R @Original_Delvr_Addr1 IS NULL AND Delvr_Addr1 IS NULL) AND (Delvr_Addr2 = @Ori" +
        //        "ginal_Delvr_Addr2 OR @Original_Delvr_Addr2 IS NULL AND Delvr_Addr2 IS NULL) AND " +
        //        "(Delvr_Addr3 = @Original_Delvr_Addr3 OR @Original_Delvr_Addr3 IS NULL AND Delvr_" +
        //        "Addr3 IS NULL) AND (Delvr_Name = @Original_Delvr_Name OR @Original_Delvr_Name IS" +
        //        " NULL AND Delvr_Name IS NULL) AND (Depart_Time = @Original_Depart_Time OR @Origi" +
        //        "nal_Depart_Time IS NULL AND Depart_Time IS NULL) AND (Dock_Code = @Original_Dock" +
        //        "_Code OR @Original_Dock_Code IS NULL AND Dock_Code IS NULL) AND (Draw_Rev_Num = " +
        //        "@Original_Draw_Rev_Num OR @Original_Draw_Rev_Num IS NULL AND Draw_Rev_Num IS NUL" +
        //        "L) AND (Equipment_Code = @Original_Equipment_Code OR @Original_Equipment_Code IS" +
        //        " NULL AND Equipment_Code IS NULL) AND (Export_Paper = @Original_Export_Paper OR " +
        //        "@Original_Export_Paper IS NULL AND Export_Paper IS NULL) AND (File_Id = @Origina" +
        //        "l_File_Id OR @Original_File_Id IS NULL AND File_Id IS NULL) AND (Final_Dest = @O" +
        //        "riginal_Final_Dest OR @Original_Final_Dest IS NULL AND Final_Dest IS NULL) AND (" +
        //        "Freight = @Original_Freight OR @Original_Freight IS NULL AND Freight IS NULL) AN" +
        //        "D (Handling = @Original_Handling OR @Original_Handling IS NULL AND Handling IS N" +
        //        "ULL) AND (Invoice_Num = @Original_Invoice_Num OR @Original_Invoice_Num IS NULL A" +
        //        "ND Invoice_Num IS NULL) AND (Kanban = @Original_Kanban OR @Original_Kanban IS NU" +
        //        "LL AND Kanban IS NULL) AND (Line_Feed = @Original_Line_Feed OR @Original_Line_Fe" +
        //        "ed IS NULL AND Line_Feed IS NULL) AND (Lines = @Original_Lines OR @Original_Line" +
        //        "s IS NULL AND Lines IS NULL) AND (Mfg_Source = @Original_Mfg_Source OR @Original" +
        //        "_Mfg_Source IS NULL AND Mfg_Source IS NULL) AND (Mixed_Master_Serial_Num = @Orig" +
        //        "inal_Mixed_Master_Serial_Num OR @Original_Mixed_Master_Serial_Num IS NULL AND Mi" +
        //        "xed_Master_Serial_Num IS NULL) AND (Order_Num = @Original_Order_Num OR @Original" +
        //        "_Order_Num IS NULL AND Order_Num IS NULL) AND (Other = @Original_Other OR @Origi" +
        //        "nal_Other IS NULL AND Other IS NULL) AND (Payment_Method = @Original_Payment_Met" +
        //        "hod OR @Original_Payment_Method IS NULL AND Payment_Method IS NULL) AND (Plant_C" +
        //        "ode = @Original_Plant_Code OR @Original_Plant_Code IS NULL AND Plant_Code IS NUL" +
        //        "L) AND (Pool_Point = @Original_Pool_Point OR @Original_Pool_Point IS NULL AND Po" +
        //        "ol_Point IS NULL) AND (Premium_Trans = @Original_Premium_Trans OR @Original_Prem" +
        //        "ium_Trans IS NULL AND Premium_Trans IS NULL) AND (Prt_Bol = @Original_Prt_Bol OR" +
        //        " @Original_Prt_Bol IS NULL AND Prt_Bol IS NULL) AND (Prt_Export_Paper = @Origina" +
        //        "l_Prt_Export_Paper OR @Original_Prt_Export_Paper IS NULL AND Prt_Export_Paper IS" +
        //        " NULL) AND (Prt_Invoice = @Original_Prt_Invoice OR @Original_Prt_Invoice IS NULL" +
        //        " AND Prt_Invoice IS NULL) AND (Prt_Shipper = @Original_Prt_Shipper OR @Original_" +
        //        "Prt_Shipper IS NULL AND Prt_Shipper IS NULL) AND (Ready_To_Send = @Original_Read" +
        //        "y_To_Send OR @Original_Ready_To_Send IS NULL AND Ready_To_Send IS NULL) AND (Sal" +
        //        "es_Tax = @Original_Sales_Tax OR @Original_Sales_Tax IS NULL AND Sales_Tax IS NUL" +
        //        "L) AND (Send_Asn = @Original_Send_Asn OR @Original_Send_Asn IS NULL AND Send_Asn" +
        //        " IS NULL) AND (Service_Plant = @Original_Service_Plant OR @Original_Service_Plan" +
        //        "t IS NULL AND Service_Plant IS NULL) AND (Setup_Charge = @Original_Setup_Charge " +
        //        "OR @Original_Setup_Charge IS NULL AND Setup_Charge IS NULL) AND (Ship_Code = @Or" +
        //        "iginal_Ship_Code OR @Original_Ship_Code IS NULL AND Ship_Code IS NULL) AND (Ship" +
        //        "_Date = @Original_Ship_Date OR @Original_Ship_Date IS NULL AND Ship_Date IS NULL" +
        //        ") AND (Ship_Method = @Original_Ship_Method OR @Original_Ship_Method IS NULL AND " +
        //        "Ship_Method IS NULL) AND (Ship_Method_Desc = @Original_Ship_Method_Desc OR @Orig" +
        //        "inal_Ship_Method_Desc IS NULL AND Ship_Method_Desc IS NULL) AND (Ship_To = @Orig" +
        //        "inal_Ship_To OR @Original_Ship_To IS NULL AND Ship_To IS NULL) AND (Ship_Via_Cod" +
        //        "e = @Original_Ship_Via_Code OR @Original_Ship_Via_Code IS NULL AND Ship_Via_Code" +
        //        " IS NULL) AND (Ship_Via_Desc = @Original_Ship_Via_Desc OR @Original_Ship_Via_Des" +
        //        "c IS NULL AND Ship_Via_Desc IS NULL) AND (Sli_Number = @Original_Sli_Number OR @" +
        //        "Original_Sli_Number IS NULL AND Sli_Number IS NULL) AND (Tracking_Number = @Orig" +
        //        "inal_Tracking_Number OR @Original_Tracking_Number IS NULL AND Tracking_Number IS" +
        //        " NULL) AND (Source = @Original_Sour" +
        //        "ce OR @Original_Source IS NULL AND Source IS NULL) AND (Sub_Total = @Original_Su" +
        //        "b_Total OR @Original_Sub_Total IS NULL AND Sub_Total IS NULL) AND (Supplier = @O" +
        //        "riginal_Supplier OR @Original_Supplier IS NULL AND Supplier IS NULL) AND (Term_C" +
        //        "ode = @Original_Term_Code OR @Original_Term_Code IS NULL AND Term_Code IS NULL) " +
        //        "AND (Term_Desc = @Original_Term_Desc OR @Original_Term_Desc IS NULL AND Term_Des" +
        //        "c IS NULL) AND (Total = @Original_Total OR @Original_Total IS NULL AND Total IS " +
        //        "NULL) AND (Total_Containers = @Original_Total_Containers OR @Original_Total_Cont" +
        //        "ainers IS NULL AND Total_Containers IS NULL) AND (Total_Gross_Weight = @Original" +
        //        "_Total_Gross_Weight OR @Original_Total_Gross_Weight IS NULL AND Total_Gross_Weig" +
        //        "ht IS NULL) AND (Total_Prim_Containers = @Original_Total_Prim_Containers OR @Ori" +
        //        "ginal_Total_Prim_Containers IS NULL AND Total_Prim_Containers IS NULL) AND (Tota" +
        //        "l_Sec_Containers = @Original_Total_Sec_Containers OR @Original_Total_Sec_Contain" +
        //        "ers IS NULL AND Total_Sec_Containers IS NULL) AND (Trailer_Num = @Original_Trail" +
        //        "er_Num OR @Original_Trailer_Num IS NULL AND Trailer_Num IS NULL) AND (Window_Tim" +
        //        "e = @Original_Window_Time OR @Original_Window_Time IS NULL AND Window_Time IS NU" +
        //        "LL); SELECT Shipper_Num, Invoice_Num, Ship_Date, Supplier, Bol_Num, Cust_Code, C" +
        //        "ust_Name, Cust_Addr1, Cust_Addr2, Cust_City, Cust_State, Cust_Zip_Code, Ship_To," +
        //        " Cust_Ship_To_Name, Cust_Ship_To_Addr1, Cust_Ship_To_Addr2, Cust_Ship_To_City, C" +
        //        "ust_Ship_To_State, Cust_Ship_To_Zip_Code, Carrier_Addr1, Carrier_Addr2, Ship_Via" +
        //        "_Code, Ship_Via_Desc, Term_Code, Term_Desc, Mfg_Source, Asn_Destination, Asn_Mod" +
        //        "e, Source, Container_Weight, Total_Containers, Total_Gross_Weight, Sales_Tax, Fr" +
        //        "eight, Handling, Setup_Charge, Sub_Total, Other, Total, Lines, Ship_Code, Total_" +
        //        "Prim_Containers, Total_Sec_Containers, Bol_Msg_Cd, Asn_Flag, Asn_Supplier, Asn_P" +
        //        "ickup, Asn_Deliver, Abbr_Plt_Name, Consignee_Code, Consigned_To, Delvr_Name, Del" +
        //        "vr_Addr1, Delvr_Addr2, Delvr_Addr3, Consolidate, Aiag_Asn_Flag, Ship_Method, Shi" +
        //        "p_Method_Desc, Asn_Plant, Prt_Shipper, Prt_Bol, Prt_Invoice, Prt_Export_Paper, S" +
        //        "end_Asn, Export_Paper, Premium_Trans, Window_Time, Depart_Time, Pool_Point, Deal" +
        //        "er_Direct, Dealer_Order_Num, Dealer_Code, Carrier_Pro_Num, Broker_Carrier, Broke" +
        //        "r_Scac_Code, Trailer_Num, Airbill_Tracking_Num, Dock_Code, Line_Feed, Kanban, Pl" +
        //        "ant_Code, Final_Dest, Mixed_Master_Serial_Num, Aetc_Num, Aetc_Code, Payment_Meth" +
        //        "od, Order_Num, Delivery_Arrival_Date, Delivery_Arrival_Time, File_Id, Ready_To_S" +
        //        "end, Create_Trans_Set, Equipment_Code, Service_Plant, Sli_Number, Draw_Rev_Num, " + 
        //        "Tracking_Number FROM EDI10005 WHERE (Shipper_Num = @Shipper_Num)";
        //    this.sqlUpdateCommand2.Connection = this.conn;
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Shipper_Num", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Shipper_Num", System.Data.DataRowVersion.Current, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Invoice_Num", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Invoice_Num", System.Data.DataRowVersion.Current, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Ship_Date", System.Data.SqlDbType.DateTime, 8, "Ship_Date"));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Supplier", System.Data.SqlDbType.VarChar, 15, "Supplier"));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Bol_Num", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Bol_Num", System.Data.DataRowVersion.Current, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Cust_Code", System.Data.SqlDbType.VarChar, 10, "Cust_Code"));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Cust_Name", System.Data.SqlDbType.VarChar, 35, "Cust_Name"));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Cust_Addr1", System.Data.SqlDbType.VarChar, 35, "Cust_Addr1"));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Cust_Addr2", System.Data.SqlDbType.VarChar, 35, "Cust_Addr2"));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Cust_City", System.Data.SqlDbType.VarChar, 25, "Cust_City"));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Cust_State", System.Data.SqlDbType.VarChar, 2, "Cust_State"));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Cust_Zip_Code", System.Data.SqlDbType.VarChar, 10, "Cust_Zip_Code"));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Ship_To", System.Data.SqlDbType.VarChar, 15, "Ship_To"));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Cust_Ship_To_Name", System.Data.SqlDbType.VarChar, 35, "Cust_Ship_To_Name"));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Cust_Ship_To_Addr1", System.Data.SqlDbType.VarChar, 35, "Cust_Ship_To_Addr1"));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Cust_Ship_To_Addr2", System.Data.SqlDbType.VarChar, 35, "Cust_Ship_To_Addr2"));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Cust_Ship_To_City", System.Data.SqlDbType.VarChar, 25, "Cust_Ship_To_City"));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Cust_Ship_To_State", System.Data.SqlDbType.VarChar, 6, "Cust_Ship_To_State"));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Cust_Ship_To_Zip_Code", System.Data.SqlDbType.VarChar, 10, "Cust_Ship_To_Zip_Code"));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Carrier_Addr1", System.Data.SqlDbType.VarChar, 30, "Carrier_Addr1"));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Carrier_Addr2", System.Data.SqlDbType.VarChar, 30, "Carrier_Addr2"));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Ship_Via_Code", System.Data.SqlDbType.VarChar, 2, "Ship_Via_Code"));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Ship_Via_Desc", System.Data.SqlDbType.VarChar, 15, "Ship_Via_Desc"));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Term_Code", System.Data.SqlDbType.VarChar, 2, "Term_Code"));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Term_Desc", System.Data.SqlDbType.VarChar, 15, "Term_Desc"));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Mfg_Source", System.Data.SqlDbType.VarChar, 15, "Mfg_Source"));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Asn_Destination", System.Data.SqlDbType.VarChar, 15, "Asn_Destination"));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Asn_Mode", System.Data.SqlDbType.VarChar, 3, "Asn_Mode"));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Source", System.Data.SqlDbType.VarChar, 12, "Source"));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Container_Weight", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Container_Weight", System.Data.DataRowVersion.Current, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Total_Containers", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Total_Containers", System.Data.DataRowVersion.Current, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Total_Gross_Weight", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Total_Gross_Weight", System.Data.DataRowVersion.Current, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Sales_Tax", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Sales_Tax", System.Data.DataRowVersion.Current, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Freight", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Freight", System.Data.DataRowVersion.Current, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Handling", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Handling", System.Data.DataRowVersion.Current, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Setup_Charge", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Setup_Charge", System.Data.DataRowVersion.Current, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Sub_Total", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Sub_Total", System.Data.DataRowVersion.Current, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Other", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Other", System.Data.DataRowVersion.Current, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Total", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Total", System.Data.DataRowVersion.Current, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Lines", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Lines", System.Data.DataRowVersion.Current, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Ship_Code", System.Data.SqlDbType.VarChar, 4, "Ship_Code"));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Total_Prim_Containers", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Total_Prim_Containers", System.Data.DataRowVersion.Current, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Total_Sec_Containers", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Total_Sec_Containers", System.Data.DataRowVersion.Current, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Bol_Msg_Cd", System.Data.SqlDbType.VarChar, 2, "Bol_Msg_Cd"));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Asn_Flag", System.Data.SqlDbType.VarChar, 1, "Asn_Flag"));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Asn_Supplier", System.Data.SqlDbType.VarChar, 15, "Asn_Supplier"));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Asn_Pickup", System.Data.SqlDbType.VarChar, 12, "Asn_Pickup"));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Asn_Deliver", System.Data.SqlDbType.VarChar, 12, "Asn_Deliver"));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Abbr_Plt_Name", System.Data.SqlDbType.VarChar, 15, "Abbr_Plt_Name"));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Consignee_Code", System.Data.SqlDbType.VarChar, 15, "Consignee_Code"));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Consigned_To", System.Data.SqlDbType.VarChar, 30, "Consigned_To"));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Delvr_Name", System.Data.SqlDbType.VarChar, 30, "Delvr_Name"));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Delvr_Addr1", System.Data.SqlDbType.VarChar, 30, "Delvr_Addr1"));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Delvr_Addr2", System.Data.SqlDbType.VarChar, 30, "Delvr_Addr2"));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Delvr_Addr3", System.Data.SqlDbType.VarChar, 30, "Delvr_Addr3"));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Consolidate", System.Data.SqlDbType.VarChar, 1, "Consolidate"));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Aiag_Asn_Flag", System.Data.SqlDbType.VarChar, 1, "Aiag_Asn_Flag"));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Ship_Method", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Ship_Method", System.Data.DataRowVersion.Current, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Ship_Method_Desc", System.Data.SqlDbType.VarChar, 10, "Ship_Method_Desc"));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Asn_Plant", System.Data.SqlDbType.VarChar, 15, "Asn_Plant"));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Prt_Shipper", System.Data.SqlDbType.VarChar, 1, "Prt_Shipper"));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Prt_Bol", System.Data.SqlDbType.VarChar, 1, "Prt_Bol"));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Prt_Invoice", System.Data.SqlDbType.VarChar, 1, "Prt_Invoice"));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Prt_Export_Paper", System.Data.SqlDbType.VarChar, 1, "Prt_Export_Paper"));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Send_Asn", System.Data.SqlDbType.VarChar, 1, "Send_Asn"));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Export_Paper", System.Data.SqlDbType.VarChar, 1, "Export_Paper"));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Premium_Trans", System.Data.SqlDbType.VarChar, 1, "Premium_Trans"));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Window_Time", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Window_Time", System.Data.DataRowVersion.Current, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Depart_Time", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Depart_Time", System.Data.DataRowVersion.Current, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Pool_Point", System.Data.SqlDbType.VarChar, 15, "Pool_Point"));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Dealer_Direct", System.Data.SqlDbType.VarChar, 1, "Dealer_Direct"));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Dealer_Order_Num", System.Data.SqlDbType.VarChar, 12, "Dealer_Order_Num"));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Dealer_Code", System.Data.SqlDbType.VarChar, 12, "Dealer_Code"));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Carrier_Pro_Num", System.Data.SqlDbType.VarChar, 12, "Carrier_Pro_Num"));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Broker_Carrier", System.Data.SqlDbType.VarChar, 1, "Broker_Carrier"));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Broker_Scac_Code", System.Data.SqlDbType.VarChar, 10, "Broker_Scac_Code"));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Trailer_Num", System.Data.SqlDbType.VarChar, 10, "Trailer_Num"));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Airbill_Tracking_Num", System.Data.SqlDbType.VarChar, 10, "Airbill_Tracking_Num"));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Dock_Code", System.Data.SqlDbType.VarChar, 10, "Dock_Code"));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Line_Feed", System.Data.SqlDbType.VarChar, 10, "Line_Feed"));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Kanban", System.Data.SqlDbType.VarChar, 12, "Kanban"));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Plant_Code", System.Data.SqlDbType.VarChar, 10, "Plant_Code"));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Final_Dest", System.Data.SqlDbType.VarChar, 12, "Final_Dest"));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Mixed_Master_Serial_Num", System.Data.SqlDbType.VarChar, 10, "Mixed_Master_Serial_Num"));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Aetc_Num", System.Data.SqlDbType.VarChar, 10, "Aetc_Num"));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Aetc_Code", System.Data.SqlDbType.VarChar, 10, "Aetc_Code"));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Payment_Method", System.Data.SqlDbType.VarChar, 10, "Payment_Method"));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Order_Num", System.Data.SqlDbType.VarChar, 16, "Order_Num"));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Delivery_Arrival_Date", System.Data.SqlDbType.DateTime, 8, "Delivery_Arrival_Date"));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Delivery_Arrival_Time", System.Data.SqlDbType.DateTime, 8, "Delivery_Arrival_Time"));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@File_Id", System.Data.SqlDbType.Int, 4, "File_Id"));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Ready_To_Send", System.Data.SqlDbType.VarChar, 5, "Ready_To_Send"));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Create_Trans_Set", System.Data.SqlDbType.VarChar, 3, "Create_Trans_Set"));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Equipment_Code", System.Data.SqlDbType.VarChar, 10, "Equipment_Code"));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Service_Plant", System.Data.SqlDbType.VarChar, 1, "Service_Plant"));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Sli_Number", System.Data.SqlDbType.VarChar, 10, "Sli_Number"));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Draw_Rev_Num", System.Data.SqlDbType.VarChar, 10, "Draw_Rev_Num"));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Tracking_Number", System.Data.SqlDbType.VarChar, 16, "Tracking_Number"));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Shipper_Num", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Shipper_Num", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Abbr_Plt_Name", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Abbr_Plt_Name", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Aetc_Code", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Aetc_Code", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Aetc_Num", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Aetc_Num", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Aiag_Asn_Flag", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Aiag_Asn_Flag", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Airbill_Tracking_Num", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Airbill_Tracking_Num", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Asn_Deliver", System.Data.SqlDbType.VarChar, 12, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Asn_Deliver", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Asn_Destination", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Asn_Destination", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Asn_Flag", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Asn_Flag", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Asn_Mode", System.Data.SqlDbType.VarChar, 3, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Asn_Mode", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Asn_Pickup", System.Data.SqlDbType.VarChar, 12, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Asn_Pickup", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Asn_Plant", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Asn_Plant", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Asn_Supplier", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Asn_Supplier", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Bol_Msg_Cd", System.Data.SqlDbType.VarChar, 2, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Bol_Msg_Cd", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Bol_Num", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Bol_Num", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Broker_Carrier", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Broker_Carrier", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Broker_Scac_Code", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Broker_Scac_Code", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Carrier_Addr1", System.Data.SqlDbType.VarChar, 30, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Carrier_Addr1", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Carrier_Addr2", System.Data.SqlDbType.VarChar, 30, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Carrier_Addr2", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Carrier_Pro_Num", System.Data.SqlDbType.VarChar, 12, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Carrier_Pro_Num", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Consigned_To", System.Data.SqlDbType.VarChar, 30, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Consigned_To", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Consignee_Code", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Consignee_Code", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Consolidate", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Consolidate", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Container_Weight", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Container_Weight", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Create_Trans_Set", System.Data.SqlDbType.VarChar, 3, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Create_Trans_Set", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Cust_Addr1", System.Data.SqlDbType.VarChar, 35, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Cust_Addr1", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Cust_Addr2", System.Data.SqlDbType.VarChar, 35, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Cust_Addr2", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Cust_City", System.Data.SqlDbType.VarChar, 25, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Cust_City", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Cust_Code", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Cust_Code", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Cust_Name", System.Data.SqlDbType.VarChar, 35, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Cust_Name", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Cust_Ship_To_Addr1", System.Data.SqlDbType.VarChar, 35, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Cust_Ship_To_Addr1", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Cust_Ship_To_Addr2", System.Data.SqlDbType.VarChar, 35, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Cust_Ship_To_Addr2", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Cust_Ship_To_City", System.Data.SqlDbType.VarChar, 25, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Cust_Ship_To_City", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Cust_Ship_To_Name", System.Data.SqlDbType.VarChar, 35, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Cust_Ship_To_Name", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Cust_Ship_To_State", System.Data.SqlDbType.VarChar, 6, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Cust_Ship_To_State", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Cust_Ship_To_Zip_Code", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Cust_Ship_To_Zip_Code", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Cust_State", System.Data.SqlDbType.VarChar, 2, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Cust_State", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Cust_Zip_Code", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Cust_Zip_Code", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Dealer_Code", System.Data.SqlDbType.VarChar, 12, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Dealer_Code", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Dealer_Direct", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Dealer_Direct", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Dealer_Order_Num", System.Data.SqlDbType.VarChar, 12, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Dealer_Order_Num", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Delivery_Arrival_Date", System.Data.SqlDbType.DateTime, 8, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Delivery_Arrival_Date", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Delivery_Arrival_Time", System.Data.SqlDbType.DateTime, 8, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Delivery_Arrival_Time", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Delvr_Addr1", System.Data.SqlDbType.VarChar, 30, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Delvr_Addr1", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Delvr_Addr2", System.Data.SqlDbType.VarChar, 30, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Delvr_Addr2", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Delvr_Addr3", System.Data.SqlDbType.VarChar, 30, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Delvr_Addr3", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Delvr_Name", System.Data.SqlDbType.VarChar, 30, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Delvr_Name", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Depart_Time", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Depart_Time", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Dock_Code", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Dock_Code", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Draw_Rev_Num", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Draw_Rev_Num", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Equipment_Code", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Equipment_Code", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Export_Paper", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Export_Paper", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_File_Id", System.Data.SqlDbType.Int, 4, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "File_Id", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Final_Dest", System.Data.SqlDbType.VarChar, 12, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Final_Dest", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Freight", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Freight", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Handling", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Handling", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Invoice_Num", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Invoice_Num", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Kanban", System.Data.SqlDbType.VarChar, 12, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Kanban", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Line_Feed", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Line_Feed", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Lines", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Lines", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Mfg_Source", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Mfg_Source", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Mixed_Master_Serial_Num", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Mixed_Master_Serial_Num", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Order_Num", System.Data.SqlDbType.VarChar, 16, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Order_Num", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Other", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Other", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Payment_Method", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Payment_Method", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Plant_Code", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Plant_Code", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Pool_Point", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Pool_Point", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Premium_Trans", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Premium_Trans", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Prt_Bol", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Prt_Bol", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Prt_Export_Paper", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Prt_Export_Paper", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Prt_Invoice", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Prt_Invoice", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Prt_Shipper", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Prt_Shipper", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Ready_To_Send", System.Data.SqlDbType.VarChar, 5, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Ready_To_Send", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Sales_Tax", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Sales_Tax", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Send_Asn", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Send_Asn", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Service_Plant", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Service_Plant", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Setup_Charge", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Setup_Charge", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Ship_Code", System.Data.SqlDbType.VarChar, 4, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Ship_Code", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Ship_Date", System.Data.SqlDbType.DateTime, 8, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Ship_Date", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Ship_Method", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Ship_Method", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Ship_Method_Desc", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Ship_Method_Desc", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Ship_To", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Ship_To", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Ship_Via_Code", System.Data.SqlDbType.VarChar, 2, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Ship_Via_Code", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Ship_Via_Desc", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Ship_Via_Desc", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Sli_Number", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Sli_Number", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Source", System.Data.SqlDbType.VarChar, 12, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Source", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Sub_Total", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Sub_Total", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Supplier", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Supplier", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Term_Code", System.Data.SqlDbType.VarChar, 2, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Term_Code", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Term_Desc", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Term_Desc", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Total", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Total", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Total_Containers", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Total_Containers", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Total_Gross_Weight", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Total_Gross_Weight", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Total_Prim_Containers", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Total_Prim_Containers", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Total_Sec_Containers", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Total_Sec_Containers", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Trailer_Num", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Trailer_Num", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Tracking_Number", System.Data.SqlDbType.VarChar, 16, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Tracking_Number", System.Data.DataRowVersion.Original, null));
        //    this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Window_Time", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Window_Time", System.Data.DataRowVersion.Original, null));
        //    // 
        //    // sqlDeleteCommand2
        //    // 
        //    this.sqlDeleteCommand2.CommandText = "DELETE FROM EDI10005 WHERE (Shipper_Num = @Original_Shipper_Num) AND (Abbr_Plt_Na" +
        //        "me = @Original_Abbr_Plt_Name OR @Original_Abbr_Plt_Name IS NULL AND Abbr_Plt_Nam" +
        //        "e IS NULL) AND (Aetc_Code = @Original_Aetc_Code OR @Original_Aetc_Code IS NULL A" +
        //        "ND Aetc_Code IS NULL) AND (Aetc_Num = @Original_Aetc_Num OR @Original_Aetc_Num I" +
        //        "S NULL AND Aetc_Num IS NULL) AND (Aiag_Asn_Flag = @Original_Aiag_Asn_Flag OR @Or" +
        //        "iginal_Aiag_Asn_Flag IS NULL AND Aiag_Asn_Flag IS NULL) AND (Airbill_Tracking_Nu" +
        //        "m = @Original_Airbill_Tracking_Num OR @Original_Airbill_Tracking_Num IS NULL AND" +
        //        " Airbill_Tracking_Num IS NULL) AND (Asn_Deliver = @Original_Asn_Deliver OR @Orig" +
        //        "inal_Asn_Deliver IS NULL AND Asn_Deliver IS NULL) AND (Asn_Destination = @Origin" +
        //        "al_Asn_Destination OR @Original_Asn_Destination IS NULL AND Asn_Destination IS N" +
        //        "ULL) AND (Asn_Flag = @Original_Asn_Flag OR @Original_Asn_Flag IS NULL AND Asn_Fl" +
        //        "ag IS NULL) AND (Asn_Mode = @Original_Asn_Mode OR @Original_Asn_Mode IS NULL AND" +
        //        " Asn_Mode IS NULL) AND (Asn_Pickup = @Original_Asn_Pickup OR @Original_Asn_Picku" +
        //        "p IS NULL AND Asn_Pickup IS NULL) AND (Asn_Plant = @Original_Asn_Plant OR @Origi" +
        //        "nal_Asn_Plant IS NULL AND Asn_Plant IS NULL) AND (Asn_Supplier = @Original_Asn_S" +
        //        "upplier OR @Original_Asn_Supplier IS NULL AND Asn_Supplier IS NULL) AND (Bol_Msg" +
        //        "_Cd = @Original_Bol_Msg_Cd OR @Original_Bol_Msg_Cd IS NULL AND Bol_Msg_Cd IS NUL" +
        //        "L) AND (Bol_Num = @Original_Bol_Num OR @Original_Bol_Num IS NULL AND Bol_Num IS " +
        //        "NULL) AND (Broker_Carrier = @Original_Broker_Carrier OR @Original_Broker_Carrier" +
        //        " IS NULL AND Broker_Carrier IS NULL) AND (Broker_Scac_Code = @Original_Broker_Sc" +
        //        "ac_Code OR @Original_Broker_Scac_Code IS NULL AND Broker_Scac_Code IS NULL) AND " +
        //        "(Carrier_Addr1 = @Original_Carrier_Addr1 OR @Original_Carrier_Addr1 IS NULL AND " +
        //        "Carrier_Addr1 IS NULL) AND (Carrier_Addr2 = @Original_Carrier_Addr2 OR @Original" +
        //        "_Carrier_Addr2 IS NULL AND Carrier_Addr2 IS NULL) AND (Carrier_Pro_Num = @Origin" +
        //        "al_Carrier_Pro_Num OR @Original_Carrier_Pro_Num IS NULL AND Carrier_Pro_Num IS N" +
        //        "ULL) AND (Consigned_To = @Original_Consigned_To OR @Original_Consigned_To IS NUL" +
        //        "L AND Consigned_To IS NULL) AND (Consignee_Code = @Original_Consignee_Code OR @O" +
        //        "riginal_Consignee_Code IS NULL AND Consignee_Code IS NULL) AND (Consolidate = @O" +
        //        "riginal_Consolidate OR @Original_Consolidate IS NULL AND Consolidate IS NULL) AN" +
        //        "D (Container_Weight = @Original_Container_Weight OR @Original_Container_Weight I" +
        //        "S NULL AND Container_Weight IS NULL) AND (Create_Trans_Set = @Original_Create_Tr" +
        //        "ans_Set OR @Original_Create_Trans_Set IS NULL AND Create_Trans_Set IS NULL) AND " +
        //        "(Cust_Addr1 = @Original_Cust_Addr1 OR @Original_Cust_Addr1 IS NULL AND Cust_Addr" +
        //        "1 IS NULL) AND (Cust_Addr2 = @Original_Cust_Addr2 OR @Original_Cust_Addr2 IS NUL" +
        //        "L AND Cust_Addr2 IS NULL) AND (Cust_City = @Original_Cust_City OR @Original_Cust" +
        //        "_City IS NULL AND Cust_City IS NULL) AND (Cust_Code = @Original_Cust_Code OR @Or" +
        //        "iginal_Cust_Code IS NULL AND Cust_Code IS NULL) AND (Cust_Name = @Original_Cust_" +
        //        "Name OR @Original_Cust_Name IS NULL AND Cust_Name IS NULL) AND (Cust_Ship_To_Add" +
        //        "r1 = @Original_Cust_Ship_To_Addr1 OR @Original_Cust_Ship_To_Addr1 IS NULL AND Cu" +
        //        "st_Ship_To_Addr1 IS NULL) AND (Cust_Ship_To_Addr2 = @Original_Cust_Ship_To_Addr2" +
        //        " OR @Original_Cust_Ship_To_Addr2 IS NULL AND Cust_Ship_To_Addr2 IS NULL) AND (Cu" +
        //        "st_Ship_To_City = @Original_Cust_Ship_To_City OR @Original_Cust_Ship_To_City IS " +
        //        "NULL AND Cust_Ship_To_City IS NULL) AND (Cust_Ship_To_Name = @Original_Cust_Ship" +
        //        "_To_Name OR @Original_Cust_Ship_To_Name IS NULL AND Cust_Ship_To_Name IS NULL) A" +
        //        "ND (Cust_Ship_To_State = @Original_Cust_Ship_To_State OR @Original_Cust_Ship_To_" +
        //        "State IS NULL AND Cust_Ship_To_State IS NULL) AND (Cust_Ship_To_Zip_Code = @Orig" +
        //        "inal_Cust_Ship_To_Zip_Code OR @Original_Cust_Ship_To_Zip_Code IS NULL AND Cust_S" +
        //        "hip_To_Zip_Code IS NULL) AND (Cust_State = @Original_Cust_State OR @Original_Cus" +
        //        "t_State IS NULL AND Cust_State IS NULL) AND (Cust_Zip_Code = @Original_Cust_Zip_" +
        //        "Code OR @Original_Cust_Zip_Code IS NULL AND Cust_Zip_Code IS NULL) AND (Dealer_C" +
        //        "ode = @Original_Dealer_Code OR @Original_Dealer_Code IS NULL AND Dealer_Code IS " +
        //        "NULL) AND (Dealer_Direct = @Original_Dealer_Direct OR @Original_Dealer_Direct IS" +
        //        " NULL AND Dealer_Direct IS NULL) AND (Dealer_Order_Num = @Original_Dealer_Order_" +
        //        "Num OR @Original_Dealer_Order_Num IS NULL AND Dealer_Order_Num IS NULL) AND (Del" +
        //        "ivery_Arrival_Date = @Original_Delivery_Arrival_Date OR @Original_Delivery_Arriv" +
        //        "al_Date IS NULL AND Delivery_Arrival_Date IS NULL) AND (Delivery_Arrival_Time = " +
        //        "@Original_Delivery_Arrival_Time OR @Original_Delivery_Arrival_Time IS NULL AND D" +
        //        "elivery_Arrival_Time IS NULL) AND (Delvr_Addr1 = @Original_Delvr_Addr1 OR @Origi" +
        //        "nal_Delvr_Addr1 IS NULL AND Delvr_Addr1 IS NULL) AND (Delvr_Addr2 = @Original_De" +
        //        "lvr_Addr2 OR @Original_Delvr_Addr2 IS NULL AND Delvr_Addr2 IS NULL) AND (Delvr_A" +
        //        "ddr3 = @Original_Delvr_Addr3 OR @Original_Delvr_Addr3 IS NULL AND Delvr_Addr3 IS" +
        //        " NULL) AND (Delvr_Name = @Original_Delvr_Name OR @Original_Delvr_Name IS NULL AN" +
        //        "D Delvr_Name IS NULL) AND (Depart_Time = @Original_Depart_Time OR @Original_Depa" +
        //        "rt_Time IS NULL AND Depart_Time IS NULL) AND (Dock_Code = @Original_Dock_Code OR" +
        //        " @Original_Dock_Code IS NULL AND Dock_Code IS NULL) AND (Draw_Rev_Num = @Origina" +
        //        "l_Draw_Rev_Num OR @Original_Draw_Rev_Num IS NULL AND Draw_Rev_Num IS NULL) AND (" +
        //        "Equipment_Code = @Original_Equipment_Code OR @Original_Equipment_Code IS NULL AN" +
        //        "D Equipment_Code IS NULL) AND (Export_Paper = @Original_Export_Paper OR @Origina" +
        //        "l_Export_Paper IS NULL AND Export_Paper IS NULL) AND (File_Id = @Original_File_I" +
        //        "d OR @Original_File_Id IS NULL AND File_Id IS NULL) AND (Final_Dest = @Original_" +
        //        "Final_Dest OR @Original_Final_Dest IS NULL AND Final_Dest IS NULL) AND (Freight " +
        //        "= @Original_Freight OR @Original_Freight IS NULL AND Freight IS NULL) AND (Handl" +
        //        "ing = @Original_Handling OR @Original_Handling IS NULL AND Handling IS NULL) AND" +
        //        " (Invoice_Num = @Original_Invoice_Num OR @Original_Invoice_Num IS NULL AND Invoi" +
        //        "ce_Num IS NULL) AND (Kanban = @Original_Kanban OR @Original_Kanban IS NULL AND K" +
        //        "anban IS NULL) AND (Line_Feed = @Original_Line_Feed OR @Original_Line_Feed IS NU" +
        //        "LL AND Line_Feed IS NULL) AND (Lines = @Original_Lines OR @Original_Lines IS NUL" +
        //        "L AND Lines IS NULL) AND (Mfg_Source = @Original_Mfg_Source OR @Original_Mfg_Sou" +
        //        "rce IS NULL AND Mfg_Source IS NULL) AND (Mixed_Master_Serial_Num = @Original_Mix" +
        //        "ed_Master_Serial_Num OR @Original_Mixed_Master_Serial_Num IS NULL AND Mixed_Mast" +
        //        "er_Serial_Num IS NULL) AND (Order_Num = @Original_Order_Num OR @Original_Order_N" +
        //        "um IS NULL AND Order_Num IS NULL) AND (Other = @Original_Other OR @Original_Othe" +
        //        "r IS NULL AND Other IS NULL) AND (Payment_Method = @Original_Payment_Method OR @" +
        //        "Original_Payment_Method IS NULL AND Payment_Method IS NULL) AND (Plant_Code = @O" +
        //        "riginal_Plant_Code OR @Original_Plant_Code IS NULL AND Plant_Code IS NULL) AND (" +
        //        "Pool_Point = @Original_Pool_Point OR @Original_Pool_Point IS NULL AND Pool_Point" +
        //        " IS NULL) AND (Premium_Trans = @Original_Premium_Trans OR @Original_Premium_Tran" +
        //        "s IS NULL AND Premium_Trans IS NULL) AND (Prt_Bol = @Original_Prt_Bol OR @Origin" +
        //        "al_Prt_Bol IS NULL AND Prt_Bol IS NULL) AND (Prt_Export_Paper = @Original_Prt_Ex" +
        //        "port_Paper OR @Original_Prt_Export_Paper IS NULL AND Prt_Export_Paper IS NULL) A" +
        //        "ND (Prt_Invoice = @Original_Prt_Invoice OR @Original_Prt_Invoice IS NULL AND Prt" +
        //        "_Invoice IS NULL) AND (Prt_Shipper = @Original_Prt_Shipper OR @Original_Prt_Ship" +
        //        "per IS NULL AND Prt_Shipper IS NULL) AND (Ready_To_Send = @Original_Ready_To_Sen" +
        //        "d OR @Original_Ready_To_Send IS NULL AND Ready_To_Send IS NULL) AND (Sales_Tax =" +
        //        " @Original_Sales_Tax OR @Original_Sales_Tax IS NULL AND Sales_Tax IS NULL) AND (" +
        //        "Send_Asn = @Original_Send_Asn OR @Original_Send_Asn IS NULL AND Send_Asn IS NULL" +
        //        ") AND (Service_Plant = @Original_Service_Plant OR @Original_Service_Plant IS NUL" +
        //        "L AND Service_Plant IS NULL) AND (Setup_Charge = @Original_Setup_Charge OR @Orig" +
        //        "inal_Setup_Charge IS NULL AND Setup_Charge IS NULL) AND (Ship_Code = @Original_S" +
        //        "hip_Code OR @Original_Ship_Code IS NULL AND Ship_Code IS NULL) AND (Ship_Date = " +
        //        "@Original_Ship_Date OR @Original_Ship_Date IS NULL AND Ship_Date IS NULL) AND (S" +
        //        "hip_Method = @Original_Ship_Method OR @Original_Ship_Method IS NULL AND Ship_Met" +
        //        "hod IS NULL) AND (Ship_Method_Desc = @Original_Ship_Method_Desc OR @Original_Shi" +
        //        "p_Method_Desc IS NULL AND Ship_Method_Desc IS NULL) AND (Ship_To = @Original_Shi" +
        //        "p_To OR @Original_Ship_To IS NULL AND Ship_To IS NULL) AND (Ship_Via_Code = @Ori" +
        //        "ginal_Ship_Via_Code OR @Original_Ship_Via_Code IS NULL AND Ship_Via_Code IS NULL" +
        //        ") AND (Ship_Via_Desc = @Original_Ship_Via_Desc OR @Original_Ship_Via_Desc IS NUL" +
        //        "L AND Ship_Via_Desc IS NULL) AND (Sli_Number = @Original_Sli_Number OR @Original" +
        //        "_Sli_Number IS NULL AND Sli_Number IS NULL) AND (Tracking_Number = @Original_Tra" +
        //        "cking_Number OR @Original_Tracking_Number IS NULL AND Tracking_Number IS NULL) A" +
        //        "ND (Source = @Original_Source OR @O" +
        //        "riginal_Source IS NULL AND Source IS NULL) AND (Sub_Total = @Original_Sub_Total " +
        //        "OR @Original_Sub_Total IS NULL AND Sub_Total IS NULL) AND (Supplier = @Original_" +
        //        "Supplier OR @Original_Supplier IS NULL AND Supplier IS NULL) AND (Term_Code = @O" +
        //        "riginal_Term_Code OR @Original_Term_Code IS NULL AND Term_Code IS NULL) AND (Ter" +
        //        "m_Desc = @Original_Term_Desc OR @Original_Term_Desc IS NULL AND Term_Desc IS NUL" +
        //        "L) AND (Total = @Original_Total OR @Original_Total IS NULL AND Total IS NULL) AN" +
        //        "D (Total_Containers = @Original_Total_Containers OR @Original_Total_Containers I" +
        //        "S NULL AND Total_Containers IS NULL) AND (Total_Gross_Weight = @Original_Total_G" +
        //        "ross_Weight OR @Original_Total_Gross_Weight IS NULL AND Total_Gross_Weight IS NU" +
        //        "LL) AND (Total_Prim_Containers = @Original_Total_Prim_Containers OR @Original_To" +
        //        "tal_Prim_Containers IS NULL AND Total_Prim_Containers IS NULL) AND (Total_Sec_Co" +
        //        "ntainers = @Original_Total_Sec_Containers OR @Original_Total_Sec_Containers IS N" +
        //        "ULL AND Total_Sec_Containers IS NULL) AND (Trailer_Num = @Original_Trailer_Num O" +
        //        "R @Original_Trailer_Num IS NULL AND Trailer_Num IS NULL) AND (Window_Time = @Ori" +
        //        "ginal_Window_Time OR @Original_Window_Time IS NULL AND Window_Time IS NULL)";
        //    this.sqlDeleteCommand2.Connection = this.conn;
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Shipper_Num", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Shipper_Num", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Abbr_Plt_Name", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Abbr_Plt_Name", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Aetc_Code", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Aetc_Code", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Aetc_Num", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Aetc_Num", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Aiag_Asn_Flag", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Aiag_Asn_Flag", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Airbill_Tracking_Num", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Airbill_Tracking_Num", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Asn_Deliver", System.Data.SqlDbType.VarChar, 12, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Asn_Deliver", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Asn_Destination", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Asn_Destination", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Asn_Flag", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Asn_Flag", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Asn_Mode", System.Data.SqlDbType.VarChar, 3, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Asn_Mode", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Asn_Pickup", System.Data.SqlDbType.VarChar, 12, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Asn_Pickup", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Asn_Plant", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Asn_Plant", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Asn_Supplier", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Asn_Supplier", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Bol_Msg_Cd", System.Data.SqlDbType.VarChar, 2, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Bol_Msg_Cd", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Bol_Num", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Bol_Num", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Broker_Carrier", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Broker_Carrier", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Broker_Scac_Code", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Broker_Scac_Code", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Carrier_Addr1", System.Data.SqlDbType.VarChar, 30, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Carrier_Addr1", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Carrier_Addr2", System.Data.SqlDbType.VarChar, 30, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Carrier_Addr2", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Carrier_Pro_Num", System.Data.SqlDbType.VarChar, 12, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Carrier_Pro_Num", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Consigned_To", System.Data.SqlDbType.VarChar, 30, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Consigned_To", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Consignee_Code", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Consignee_Code", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Consolidate", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Consolidate", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Container_Weight", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Container_Weight", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Create_Trans_Set", System.Data.SqlDbType.VarChar, 3, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Create_Trans_Set", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Cust_Addr1", System.Data.SqlDbType.VarChar, 35, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Cust_Addr1", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Cust_Addr2", System.Data.SqlDbType.VarChar, 35, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Cust_Addr2", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Cust_City", System.Data.SqlDbType.VarChar, 25, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Cust_City", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Cust_Code", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Cust_Code", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Cust_Name", System.Data.SqlDbType.VarChar, 35, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Cust_Name", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Cust_Ship_To_Addr1", System.Data.SqlDbType.VarChar, 35, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Cust_Ship_To_Addr1", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Cust_Ship_To_Addr2", System.Data.SqlDbType.VarChar, 35, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Cust_Ship_To_Addr2", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Cust_Ship_To_City", System.Data.SqlDbType.VarChar, 25, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Cust_Ship_To_City", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Cust_Ship_To_Name", System.Data.SqlDbType.VarChar, 35, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Cust_Ship_To_Name", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Cust_Ship_To_State", System.Data.SqlDbType.VarChar, 6, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Cust_Ship_To_State", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Cust_Ship_To_Zip_Code", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Cust_Ship_To_Zip_Code", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Cust_State", System.Data.SqlDbType.VarChar, 2, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Cust_State", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Cust_Zip_Code", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Cust_Zip_Code", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Dealer_Code", System.Data.SqlDbType.VarChar, 12, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Dealer_Code", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Dealer_Direct", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Dealer_Direct", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Dealer_Order_Num", System.Data.SqlDbType.VarChar, 12, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Dealer_Order_Num", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Delivery_Arrival_Date", System.Data.SqlDbType.DateTime, 8, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Delivery_Arrival_Date", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Delivery_Arrival_Time", System.Data.SqlDbType.DateTime, 8, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Delivery_Arrival_Time", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Delvr_Addr1", System.Data.SqlDbType.VarChar, 30, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Delvr_Addr1", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Delvr_Addr2", System.Data.SqlDbType.VarChar, 30, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Delvr_Addr2", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Delvr_Addr3", System.Data.SqlDbType.VarChar, 30, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Delvr_Addr3", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Delvr_Name", System.Data.SqlDbType.VarChar, 30, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Delvr_Name", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Depart_Time", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Depart_Time", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Dock_Code", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Dock_Code", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Draw_Rev_Num", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Draw_Rev_Num", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Equipment_Code", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Equipment_Code", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Export_Paper", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Export_Paper", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_File_Id", System.Data.SqlDbType.Int, 4, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "File_Id", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Final_Dest", System.Data.SqlDbType.VarChar, 12, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Final_Dest", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Freight", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Freight", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Handling", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Handling", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Invoice_Num", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Invoice_Num", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Kanban", System.Data.SqlDbType.VarChar, 12, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Kanban", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Line_Feed", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Line_Feed", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Lines", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Lines", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Mfg_Source", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Mfg_Source", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Mixed_Master_Serial_Num", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Mixed_Master_Serial_Num", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Order_Num", System.Data.SqlDbType.VarChar, 16, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Order_Num", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Other", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Other", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Payment_Method", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Payment_Method", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Plant_Code", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Plant_Code", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Pool_Point", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Pool_Point", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Premium_Trans", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Premium_Trans", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Prt_Bol", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Prt_Bol", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Prt_Export_Paper", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Prt_Export_Paper", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Prt_Invoice", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Prt_Invoice", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Prt_Shipper", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Prt_Shipper", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Ready_To_Send", System.Data.SqlDbType.VarChar, 5, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Ready_To_Send", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Sales_Tax", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Sales_Tax", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Send_Asn", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Send_Asn", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Service_Plant", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Service_Plant", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Setup_Charge", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Setup_Charge", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Ship_Code", System.Data.SqlDbType.VarChar, 4, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Ship_Code", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Ship_Date", System.Data.SqlDbType.DateTime, 8, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Ship_Date", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Ship_Method", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Ship_Method", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Ship_Method_Desc", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Ship_Method_Desc", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Ship_To", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Ship_To", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Ship_Via_Code", System.Data.SqlDbType.VarChar, 2, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Ship_Via_Code", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Ship_Via_Desc", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Ship_Via_Desc", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Sli_Number", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Sli_Number", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Source", System.Data.SqlDbType.VarChar, 12, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Source", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Sub_Total", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Sub_Total", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Supplier", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Supplier", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Term_Code", System.Data.SqlDbType.VarChar, 2, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Term_Code", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Term_Desc", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Term_Desc", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Total", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Total", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Total_Containers", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Total_Containers", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Total_Gross_Weight", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Total_Gross_Weight", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Total_Prim_Containers", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Total_Prim_Containers", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Total_Sec_Containers", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Total_Sec_Containers", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Trailer_Num", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Trailer_Num", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Tracking_Number", System.Data.SqlDbType.VarChar, 16, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Tracking_Number", System.Data.DataRowVersion.Original, null));
        //    this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Window_Time", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Window_Time", System.Data.DataRowVersion.Original, null));
        //    ((System.ComponentModel.ISupportInitialize)(this.dsEdiComm1)).EndInit();

        //}
        //#endregion


        //=================================================================================

        private void ReadShipper()
        {
            conn = new System.Data.SqlClient.SqlConnection();
            conn.ConnectionString = System.Configuration.ConfigurationSettings.AppSettings["cn.ConnectionString"];
            ShipperData = new DataSet();

            if (HdrName == "EDI10005")
            {
                daEDI10005 = new SqlDataAdapter("Select * from EDI10005 where Shipper_Num = '" + ShipperNum + "'", conn);            // (sql, conn);
                cmdBuilder = new SqlCommandBuilder(daEDI10005);
                daEDI10005.Fill(ShipperData, HdrName);  //(dt5);

                daEDI10010 = new SqlDataAdapter("Select * from EDI10010 where Shipper_Num = '" + ShipperNum + "'", conn);            // (sql, conn);
                cmdBuilder = new SqlCommandBuilder(daEDI10010);
                daEDI10010.Fill(ShipperData, DtlName);  //(dt10);
            }
            if (HdrName == "EDI10006")
            {
                daEDI10006 = new SqlDataAdapter("Select * from EDI10006 where Shipper_Num = '" + ShipperNum + "'", conn);            // (sql, conn);
                cmdBuilder = new SqlCommandBuilder(daEDI10006);
                daEDI10006.Fill(ShipperData, HdrName);  // (dt6);

                daEDI10011 = new SqlDataAdapter("Select * from EDI10011 where Shipper_Num = '" + ShipperNum + "'", conn);            // (sql, conn);
                cmdBuilder = new SqlCommandBuilder(daEDI10011);
                daEDI10011.Fill(ShipperData, DtlName);  // (dt11);
            }


            if (HdrName == "EDI10020")
            {
                daEDI10020 = new SqlDataAdapter("Select * from EDI10020 where Shipper_Num = '" + ShipperNum + "'", conn);            // (sql, conn);
                cmdBuilder = new SqlCommandBuilder(daEDI10020);
                daEDI10020.Fill(ShipperData, HdrName);

                daEDI10025 = new SqlDataAdapter("Select * from EDI10025 where Shipper_Num = '" + ShipperNum + "'", conn);            // (sql, conn);
                cmdBuilder = new SqlCommandBuilder(daEDI10025);
                daEDI10025.Fill(ShipperData, DtlName);
            }
            if (HdrName == "EDI10030")
            {
                daEDI10030 = new SqlDataAdapter("Select * from EDI10030 where Shipper_Num = '" + ShipperNum + "'", conn);            // (sql, conn);
                cmdBuilder = new SqlCommandBuilder(daEDI10030);
                daEDI10030.Fill(ShipperData, HdrName);

                daEDI10035 = new SqlDataAdapter("Select * from EDI10035 where Shipper_Num = '" + ShipperNum + "'", conn);            // (sql, conn);
                cmdBuilder = new SqlCommandBuilder(daEDI10035);
                daEDI10035.Fill(ShipperData, DtlName);
            }

        }


        private void BuildHeader()
        {
            InsertFirstRow();
            AddControlLabel("Trailer_Num", "text", 16, 100, 0, 1);                              // SAM 05/12/2023 Changed length from 10 to 16 for trailer number. Also changed in EDI10005/6
            AddControl("lbl" + "Create_Trans_Set", "label", "Create", -1, -1, 0, 4);
            AddControlToCell(BuildCreateTransSet(), 0, 5);

            foreach (DataRow dr in ColumnNames.Rows)
            {
                string name = Vit.GetFieldValue(dr, "Column_Name");
                string ctrl = Vit.GetFieldValue(dr, "Column_Control");
                int max = Vit.GetFieldValueInt(dr, "Column_Max_Length");
                int width = Vit.GetFieldValueInt(dr, "Column_Width");
                int row = Vit.GetFieldValueInt(dr, "Row_Id");
                int col = Vit.GetFieldValueInt(dr, "Column_Id");

                AddControlLabel(name, ctrl, max, width, row, col);

                if (name == "Delivery_Arrival_Date" || name == "Appointment_Date")
                    AddControl("lblExample" + name, "label", "(example " + DateTime.Now.ToShortDateString() + ") ", -1, -1, row, col + 1);

                if (name == "Delivery_Arrival_Time" || name == "Appointment_Time")
                    AddControl("lblExample" + name, "label", "(example " + DateTime.Now.ToString("HHmm") + ") ", -1, -1, row, col + 1);

                //if(name == "Orig_Asn_Date")
                //    AddControl("lblExample" + name, "label", "(" + "MMDDYY" + ")", -1, -1, row, col + 1);

            }
            FillFirstRow();
        }

        private void InsertFirstRow()
        {
            AddHdrTableRows(0);
            AddHdrTableCells(0, 5);
            //for (int i = 0; i < tblHdr.Rows[0].Cells.Count; i++)
            //  tblHdr.Rows[0].Cells[i].Width = Unit.Percentage(17);
        }

        private void FillFirstRow()
        {
            for (int i = 0; i < tblHdr.Rows[0].Cells.Count; i++)
            {
                if (tblHdr.Rows[0].Cells[i].Controls.Count == 0)
                    tblHdr.Rows[0].Cells[i].Text = "&nbsp;";
            }
        }



        private void GetColumnList()
        {
            try
            {
                string str = "SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME in('" + DtlName + "') AND DATA_TYPE in ('decimal', 'numeric', 'int')";
                DataTable objTable = Vit.GetDataReader(str);
                columnList.Clear();
                if (objTable != null && objTable.Rows.Count > 0)
                {
                    foreach(DataRow dr in objTable.Rows)
                    {
                        string columnName = dr["COLUMN_NAME"].ToString();
                        columnList.Add(columnName);
                    }
                }
            }
            catch (Exception ex)
            {
                //ObjMasterClass.WriteLogToFile(ex);
            }
        }


     //-------------------------------------------------------------------------

        private void BuildDetail()
        {
            dgDtl.DataSource = ShipperData;
            dgDtl.DataMember = DtlName;

            
            if (ShipperData.Tables.Contains("EDI10010") || ShipperData.Tables.Contains("EDI10011"))
            {
                if (ShipperData.Tables.Contains("EDI10010"))
                {
                    if (!ShipperData.Tables["EDI10010"].Columns.Contains("New_Dc_Part_Level"))          // SAM 07/23/2025 add temp field to enter new DC Part level for ICI Honda
                    {
                        ShipperData.Tables["EDI10010"].Columns.Add("New_Dc_Part_Level");
                    }
                }
                else
                {
                    if (!ShipperData.Tables["EDI10011"].Columns.Contains("New_Dc_Part_Level"))          // SAM 07/23/2025....
                    {
                        ShipperData.Tables["EDI10011"].Columns.Add("New_Dc_Part_Level");
                    }
                }

            }
            else
            {
                if (ShipperData.Tables.Contains("EDI10025") || ShipperData.Tables.Contains("EDI10035"))
                {
                    if (ShipperData.Tables.Contains("EDI10025"))
                    {
                        if (!ShipperData.Tables["EDI10025"].Columns.Contains("New_Dc_Part_Level"))          // SAM 07/23/2025....
                        {
                            ShipperData.Tables["EDI10025"].Columns.Add("New_Dc_Part_Level");
                        }
                    }
                    else
                    {
                        if (!ShipperData.Tables["EDI10035"].Columns.Contains("New_Dc_Part_Level"))          // SAM 07/23/2025....
                        {
                            ShipperData.Tables["EDI10035"].Columns.Add("New_Dc_Part_Level");
                        }
                    }
                }
            }
                       
            dgDtl.DataBind();
        }


                      
    //======================================================================================================

        private void AddControlLabel(string id, string type, int maxLength, int width, int rowIndex, int cellIndex)
        {
            string val = Vit.GetFieldValue(ShipperData.Tables[HdrName].Rows[0], id);
            AddControl("lbl" + id, "label", id.Replace("_", " "), -1, -1, rowIndex, cellIndex - 1);
            AddControl(id, type, val, maxLength, width, rowIndex, cellIndex);
        }


        private void AddControl(string id, string type, string val, int maxLength, int width, int rowIndex, int cellIndex)
        {
            WebControl c = BuildControl(id, type, val, maxLength, width);
            AddControlToCell(c, rowIndex, cellIndex);
        }


        private WebControl BuildControl(string id, string type, string val, int maxLength, int width)
        {
            if (type == "text")
            {
                TextBox tb = new TextBox();
                tb.ID = id;
                tb.Text = val;
                tb.CssClass = "form-control";
                // tb.Width = width;
               
                tb.MaxLength = maxLength;


                if (id == "Orig_Asn_Date")   // sam added 1/5/2011 for purp code
                    tb.Text = FormatDateTime(val, "date", id);          // sam....3/29/2012 add parm "id"

                if (id == "Delivery_Arrival_Date" || id == "Appointment_Date")
                    tb.Text = FormatDateTime(val, "date", id);
                if (id == "Delivery_Arrival_Time" || id == "Appointment_Time")
                    tb.Text = FormatDateTime(val, "time", id);

                if (id == "Sli_Number")
                {
                    if (TpId == "FORD" || TpId == "FORDFEB" || TpId == "FORDCRWN")
                    {
                        // if (MfgPlant != "AF52M")          // SAM 6/14/13     if (servPlt != "Y")
                        // Sam 9/11/14 - added service plants to list and remmed above line.   
                        if (MfgPlant.Trim() != "AF1JA" && MfgPlant.Trim() != "AF30A" &&
                            MfgPlant.Trim() != "AF30E" && MfgPlant.Trim() != "AF31A")
                        {
                            dimSli = "Y";
                            tb.Attributes.Add("onclick", "DisableSLI()");
                        }
                    }
                }

                return tb;
            }

            if (type == "label")
            {
                Label lbl = new Label();
                lbl.ID = id;

                if (val == "Orig Asn Date")             // sam 7/20/2012 - to display date format
                    lbl.Text = val + " (MMDDYY)";
                else
                {
                    if (val == "Orig Asn Time")         // sam 7/20/2012 - to display time format
                        lbl.Text = val + " (HHmm)";
                    else
                        lbl.Text = val;
                }

                lbl.CssClass = "control-label col-xs-12";

                return lbl;
            }

            if (type == "check")
            {
                CheckBox chk = new CheckBox();
                chk.ID = id;
                if (val == "true" || val == "Y")
                    chk.Checked = true;
                else
                    chk.Checked = false;
                //chk.CssClass = "labels";

                if (id == "Dealer_Direct" || id == "Broker_Carrier")
                    chk.Attributes.Add("onclick", "CheckBoxClick()");
                return chk;
            }

            if (type == "drop")                                 // Sam 1/5/2011 new for purpose code.
            {
                DropDownList drp = new DropDownList();          // 
                drp.ID = id;
                drp.CssClass = "dropdown";


                if (id == "Purp_Code")
                {
                    purpCd = val;

                    //if (val == "Original")
                    //{
                    //    TextBox tx1 = (TextBox)FindControl("Orig_Asn_Date");        // disable text box if 
                    //    tx1.Text = "";                                              // purp code is original
                    //    TextBox tx2 = (TextBox)FindControl("Orig_Asn_Time");
                    //    tx2.Text = "";
                    //}

                    if (val.Trim().Length == 0)
                    {
                        val = "Original";
                        drp.Items.Add(val);
                        drp.SelectedIndex = 0;
                    }
                    else
                        drp.Items.Add(val);

                    drp.Attributes.Add("onclick", "CheckPurpCode()");

                    //drp.Items.Add(val);                         // add value from EDI10005/6 if exists.
                    if (val != "Original")
                        drp.Items.Add("Original");              // build remaining values for DDL
                    if (val != "Cancel")
                        drp.Items.Add("Cancel");                //
                    if (val != "Replace")
                        drp.Items.Add("Replace");               //

                }
                return drp;                                     // Sam....
            }

            return null;
        }

        //---------------------------------- sam 3/29/2012 added "id" parameter to procedure -----------------

        private string FormatDateTime(string val, string type, string id)
        {
            if (val.Trim().Length == 0)
            {
                if (id == "Orig_Asn_Date")                  // sam added 3/29/2012
                    return "";
                else
                {
                    DateTime currDt = DateTime.Now;

                    if (type == "date")
                        return currDt.ToShortDateString();
                    else
                        return currDt.ToString("HHmm");
                }
            }

            DateTime dt = DateTime.Parse(val);
            if (type == "date")
                return dt.ToShortDateString();
            else
                return dt.ToString("HHmm");
        }



        private WebControl BuildCreateTransSet()
        {
            RadioButtonList rbl = new RadioButtonList();
            rbl.ID = "Create_Trans_Set";
            //rbl.CssClass = "labels";
            rbl.RepeatDirection = RepeatDirection.Horizontal;
            rbl.RepeatLayout = RepeatLayout.Flow;

            if (tset == "856")
            {
                rbl.Items.Add(new ListItem("Asn", "ASN"));
                //  rbl.Items.Add(new ListItem("MiscInv", "MIN"));      // Sam change to "MIN" (Misc Inv.) was "INV"
                //  rbl.Items.Add(new ListItem("ProdInv", "PIN"));      // SAM added new line for (Prod Invoice)
            }
            else
            {                                                    // if 810
                rbl.Items.Add(new ListItem("MiscInv", "MIN"));      // Sam change to "MIN" (Misc Inv.) was "INV"
                rbl.Items.Add(new ListItem("ProdInv", "PIN"));      // SAM added new line for (Prod Invoice)
            }

            string val = Vit.GetFieldValue(ShipperData.Tables[HdrName].Rows[0], "Create_Trans_Set");
            //if (val.Length == 0)
            //{
            if (tset == "856")
            {
                if (val != null && val.Trim() != "ASN")
                    val = "ASN";
                else
                    val = "ASN";
            }
            else
            {
                if (val != null && val.Trim() == "ASN")
                    val = "PIN";
                else
                {
                    if (val == null || val.Trim() == "")
                        val = "PIN";
                }
            }
            //}


            ListItem li = rbl.Items.FindByValue(val);
            if (li != null)
                li.Selected = true;

            return rbl;
        }
        private void AddControlToCell(WebControl c, int rowIndex, int cellIndex)
        {
            if (c != null && rowIndex >= 0 && cellIndex >= 0)
            {
                AddHdrTableRows(rowIndex);
                AddHdrTableCells(rowIndex, cellIndex);
                tblHdr.Rows[rowIndex].Cells[cellIndex].Controls.Add(c);
            }
        }
        private void AddHdrTableRows(int rowIndex)
        {
            while (tblHdr.Rows.Count <= rowIndex)
                tblHdr.Rows.Add(new TableRow());
        }
        private void AddHdrTableCells(int rowIndex, int cellIndex)
        {
            while (tblHdr.Rows[rowIndex].Cells.Count <= cellIndex)
            {
                TableCell tc = new TableCell();
                tc.Wrap = false;
                tc.CssClass = "col-lg-2 col-sm-2 form-group";
                tblHdr.Rows[rowIndex].Cells.Add(tc);
            }
        }

        //*************************************************************************************************


        private string GetHdrName()
        {
            if (tset == "856")
            {
                string sql = @"SELECT Shipper_Num FROM EDI10005 WHERE Shipper_Num = " + ShipperNum;
                string sn = Vit.GetScalar(sql);
                return (sn != null) ? "EDI10005" : "EDI10006";
            }
            else                         // sam 10/8/2014 added  else section new for 810 Invoice Tables
            {
                string sql = @"SELECT Shipper_Num FROM EDI10020 WHERE Shipper_Num = " + ShipperNum;
                string sn = Vit.GetScalar(sql);
                return (sn != null) ? "EDI10020" : "EDI10030";
            }
        }


        private string GetMfgSource()
        {
            string sql = @"SELECT Mfg_Source FROM " + HdrName + " WHERE Shipper_Num = " + ShipperNum;
            string mf = Vit.GetScalar(sql);
            return (mf != null) ? mf : "";
        }

        private string GetMfgPlant()
        {
            string sql = @"SELECT Asn_Destination FROM " + HdrName + " WHERE Shipper_Num = " + ShipperNum;
            string mp = Vit.GetScalar(sql);
            return (mp != null) ? mp : "";

        }

        private string GetAsnSupplier()             // sam new 4/8/2011
        {
            string sql = @"SELECT Asn_Supplier FROM " + HdrName + " WHERE Shipper_Num = " + ShipperNum;
            string asu = Vit.GetScalar(sql);
            return (asu != null) ? asu : "";

        }

        private string GetPlantCd()                 // sam new 4/8/2011
        {
            string sql = @"SELECT Plant_Code FROM " + HdrName + " WHERE Shipper_Num = " + ShipperNum;
            string pc = Vit.GetScalar(sql);
            return (pc != null) ? pc : "";

        }

        private string GetTpId()
        {
            string sql = @"SELECT Tp_Id FROM EDI80005 WHERE Asn_Supplier = '" + AsnSupplier + "' AND Mfg_Source = '" + MfgSource + @"'";
            string tp = Vit.GetScalar(sql);

            if (tp == null || tp.Length == 0)
            {
                sql = @"SELECT Tp_Id FROM EDI00100 WHERE Mfg_Source = '" + MfgSource + @"'";
                tp = Vit.GetScalar(sql);
            }

            return (tp != null) ? tp : "";
        }


        private DataTable GetColumnNames()
        {
            string sql = @"SELECT EDI00110.Column_Name,  EDI00105.Column_Control, EDI00105.Column_Max_Length, 
									    EDI00105.Column_Width, EDI00110.Row_Id,         EDI00110.Column_Id
								FROM EDI00110
								INNER JOIN EDI00105 ON EDI00110.Column_Name = EDI00105.Column_Name
								WHERE (EDI00110.Tp_Id = '" + TpId + @"')";

            return Vit.GetDataRecords(sql);
        }


        //*********************************************************************************************************


        public void dgDtl_ItemDataBound(object sender, System.Web.UI.WebControls.DataGridItemEventArgs e)
        {
            DataGridItem item = e.Item;
            ListItemType type = (ListItemType)item.ItemType;

            if (type == ListItemType.Item || type == ListItemType.AlternatingItem)
            {
                if (item.Cells.Count > 3)
                {
                    Control c = item.Cells[3].FindControl("Misc_Charges");
                    if (c != null)
                        ((CheckBox)c).Attributes.Add("onclick", "CheckBoxClick()");
                }


                DropDownList reasnCd1 = (DropDownList)item.FindControl("Ipp_Reason_Cd1");
                string reasnCd1Val = Vit.GetFieldValue(((DataRowView)item.DataItem).Row, "Ipp_Reason_Cd1");
                SelectDropDown(reasnCd1, reasnCd1Val);

                DropDownList reasnCd2 = (DropDownList)item.FindControl("Ipp_Reason_Cd2");
                string reasnCd2Val = Vit.GetFieldValue(((DataRowView)item.DataItem).Row, "Ipp_Reason_Cd2");
                SelectDropDown(reasnCd2, reasnCd2Val);

            }


        }

        private void SelectDropDown(DropDownList ddl, string val)
        {
            ddl.ClearSelection();
            foreach (ListItem li in ddl.Items)
            {
                if (li.Value.Trim() == val)
                    li.Selected = true;
            }
        }


        public void dgDtl_PageIndexChanged(object source, System.Web.UI.WebControls.DataGridPageChangedEventArgs e)
        {
            SaveChangesDtl();
            dgDtl.CurrentPageIndex = e.NewPageIndex;
            BuildDetail();
                      
        }


        //----------------------------------------------------------------------------------


        private void SaveChangesHdr()
        {
            DataRow dr = ShipperData.Tables[HdrName].Rows[0];
            dr["Ready_To_Send"] = "true";

            foreach (TableRow tr in tblHdr.Rows)
            {
                foreach (TableCell tc in tr.Cells)
                {
                    int count = tc.Controls.Count;
                    foreach (Control c in tc.Controls)
                        UpdateDataTableHdr(c);
                }
            }
        }


        public string GenerateUpdateQuery(string tableName, DataRow dataRow)            // new 12/20/2023
        {
            string updateQuery = "UPDATE " + tableName + " SET ";
            string strWhere = string.Empty;
            // Iterate through columns
            foreach (DataColumn column in dataRow.Table.Columns)
            {
                string strData = dataRow[column.ColumnName].ToString().Trim();
                if (HdrName == "EDI10006" || HdrName == "EDI10030")
                {
                    if (!string.IsNullOrEmpty(strData) && column.ColumnName != "Actual_Ship_Date" && column.ColumnName != "Shipper_Num")
                    {
                        if (column.DataType.Name.ToLower() == "string" || column.DataType.Name.ToLower() == "datetime")
                            updateQuery += column.ColumnName + " = '" + strData + "', ";
                        else if (column.DataType.Name.ToLower() == "decimal" || column.DataType.Name.ToLower() == "int" || column.DataType.Name.ToLower() == "numeric")
                            updateQuery += column.ColumnName + " = " + strData + ", ";
                        else
                            updateQuery += column.ColumnName + " = '" + strData + "', ";
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(strData) && column.ColumnName != "Actual_Ship_Date")
                        {
                            if (string.IsNullOrEmpty(strWhere))
                                strWhere = " WHERE " + column.ColumnName + " = '" + strData + "' ";
                            else
                            {
                                strWhere += " AND " + column.ColumnName + " = '" + strData + "'";
                            }
                        }
                    }
                }
                else
                {
                    if (!string.IsNullOrEmpty(strData) && column.ColumnName != "Shipper_Num")
                    {
                        if (column.DataType.Name.ToLower() == "string" || column.DataType.Name.ToLower() == "datetime")
                            updateQuery += column.ColumnName + " = '" + strData + "', ";
                        else if (column.DataType.Name.ToLower() == "decimal" || column.DataType.Name.ToLower() == "int" || column.DataType.Name.ToLower() == "numeric")
                            updateQuery += column.ColumnName + " = " + strData + ", ";
                        else
                            updateQuery += column.ColumnName + " = '" + strData + "', ";
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(strData))
                        {
                            if (string.IsNullOrEmpty(strWhere))
                                strWhere = " WHERE " + column.ColumnName + " = '" + strData + "' ";
                            else
                            {
                                strWhere += " AND " + column.ColumnName + " = '" + strData + "'";
                            }
                        }
                    }
                }

            }

            // Remove the trailing comma and space
            updateQuery = updateQuery.Remove(updateQuery.Length - 2);
            updateQuery += strWhere;
            return updateQuery;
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


        //================================== Update Invoice Header File ======================================   

        private void UpdateDataTableHdr(Control c)
        {
            DataRow dr = ShipperData.Tables[HdrName].Rows[0];
            if (c.GetType() == typeof(TextBox))
            {
                TextBox tb = (TextBox)c;
                if (tb.ID == "Delivery_Arrival_Date" || tb.ID == "Delivery_Arrival_Time" ||
                   tb.ID == "Appointment_Date" || tb.ID == "Appointment_Time" ||
                   tb.ID == "Orig_Asn_Date") // sam - added 1/11/2011 for purp code. 
                {
                    try
                    {
                        CultureInfo CI = new CultureInfo("en-US");
                        string[] expectedFormats = null;
                        if (tb.ID == "Delivery_Arrival_Date" || tb.ID == "Appointment_Date" ||
                           tb.ID == "Orig_Asn_Date")
                            expectedFormats = new string[] { "MMddyy", "MMddyyyy", "MM/dd/yyyy", "M/dd/yyyy", "MM/d/yyyy", "M/d/yyyy", "MM/dd/yy", "M/dd/yy", "MM/d/yy", "M/d/yy" };
                        else
                            expectedFormats = new string[] { "HHmm", "HH:mm", "H:mm", "HH:m", "H:m" };

                        DateTime dateTime = DateTime.ParseExact(tb.Text.Trim(), expectedFormats, CI, DateTimeStyles.NoCurrentDateDefault);

                        if (dateTime.Year < 1900)
                            dateTime = new DateTime(1900, 1, 1, dateTime.Hour, dateTime.Minute, dateTime.Second); // set default 1900
                        dr[tb.ID] = dateTime;
                    }
                    catch { }
                }
                else
                {
                    dr[tb.ID] = tb.Text.Trim();

                    // sam 9/18/2012 mods for SLI Number for Ford Service plants..............
                    if ((TpId == "FORD" || TpId == "FORDFEB" || TpId == "FORDCRWN") && tb.ID == "Sli_Number")
                    {
                        //string servPlt = "";
                        //string plt     = "";        
                        //string sql = @"SELECT Plant FROM OSI00100 WHERE Mfg_Plant = '" + MfgPlant + @"'";
                        //plt = Vit.GetScalar(sql);         // internal plant code

                        //if (plt != null && plt.Trim().Length > 0)
                        //{
                        //    sql = @"SELECT Service_Plt_Ind FROM OSI00120 WHERE Plant = '" + plt + @"'";
                        //    servPlt = Vit.GetScalar(sql);
                        //}

                        //if (servPlt == "Y" && tb.Text.Trim().Length == 0)  // if service plt must have SLI#
                        //    dr["Ready_To_Send"] = "false";

                        // SAM - 6/14/2013 if service must enter SLI#
                        // SAM - 9/11/2014 added Service plants to list below.   
                        // if (MfgPlant.Trim() == "AF52M" && tb.Text.Trim().Length == 0)  // if service plt must have SLI#
                        if ((MfgPlant.Trim() == "AF1JA" || MfgPlant.Trim() == "AF30A" ||
                             MfgPlant.Trim() == "AF30E" || MfgPlant.Trim() == "AF31A") &&
                             tb.Text.Trim().Length == 0)  // if service plt must have SLI#

                            dr["Ready_To_Send"] = "false";

                    }
                    // sam end of SLI # mods..................................................


                    if (tb.ID == "Trailer_Num" && tb.Text.Trim().Length == 0)
                        dr["Ready_To_Send"] = "false";
                }
            }
            if (c.GetType() == typeof(RadioButtonList))
            {
                RadioButtonList rbl = (RadioButtonList)c;
           
                dr[rbl.ID] = rbl.SelectedItem.Value.Trim();
            }
            if (c.GetType() == typeof(CheckBox))
            {
                CheckBox chb = (CheckBox)c;
                if (chb.Checked)
                    dr[chb.ID] = "Y";
                else
                    dr[chb.ID] = "N";
            }

            if (c.GetType() == typeof(DropDownList))            // Sam 1/5/2011 added for Purpose code mods.
            {                                                   //    
                DropDownList ddl = (DropDownList)c;            //    
                dr[ddl.ID] = ddl.SelectedItem.Value.Trim();     // Sam....
            }

        }


        //===================================================================================================

        private void SaveChangesDtl()
        {
            if (dgDtl.Columns.Count > 3)
            {
                foreach (DataGridItem dgItem in dgDtl.Items)
                {
                    ListItemType itemType = dgItem.ItemType;
                    if (itemType.Equals(ListItemType.Item) || itemType.Equals(ListItemType.AlternatingItem))
                    {
                        DataRow dr = ShipperData.Tables[DtlName].Rows[dgItem.DataSetIndex];

                        dr["Misc_Charges"] = GetControlStr(dgItem, 3, "Misc_Charges").ToString();
                        dr["Clause_No1"]   = GetControlStr(dgItem, 4, "Clause_No1").ToString();
                        dr["Charge_Amt1"]  = GetControlStr(dgItem, 5, "Charge_Amt1").ToString();
                        dr["Clause_No2"]   = GetControlStr(dgItem, 6, "Clause_No2").ToString();
                        dr["Charge_Amt2"]  = GetControlStr(dgItem, 7, "Charge_Amt2").ToString();
                        dr["Clause_No3"]   = GetControlStr(dgItem, 8, "Clause_No3").ToString();
                        dr["Charge_Amt3"]  = GetControlStr(dgItem, 9, "Charge_Amt3").ToString();

                        dr["Pallet_Serial_No"] = GetControlStr(dgItem, 10, "Pallet_Serial_No").ToString();
                        dr["Cntr_Serial_No"]   = GetControlStr(dgItem, 11, "Cntr_Serial_No").ToString();

                        string qty = GetControlStr(dgItem, 12, "Qty_Shipped").ToString();
                        if (qty != null && qty.Length > 0)
                            dr["Qty_Shipped"] = int.Parse(qty);               // SAM 11/09/2023 Added new column for Qty

                        //if (tset == "856" && (TpId == "HONDA" || TpId == "HONDATV"))               // SAM 07/23/2025 update Invoice detail with new DC Part Level if changed.
                        //{
                            string newDc = GetControlStr(dgItem, 14, "New_Dc_Part_Level").ToString().Trim();
                            if (newDc != null && newDc.Length > 1)
                                dr["Eng_Change"] = newDc;

                       // }

                        dr["Lot_Number"]     = GetControlStr(dgItem, 15, "Lot_Number").ToString();
                        dr["Sellers_Lot_No"] = GetControlStr(dgItem, 16, "Sellers_Lot_No").ToString();
                        dr["Ipp_Reason_Cd1"] = GetControlStr(dgItem, 17, "Ipp_Reason_Cd1").ToString();
                        dr["Ipp_Tag_No1"]    = GetControlStr(dgItem, 18, "Ipp_Tag_No1").ToString();
                        dr["Ipp_Reason_Cd2"] = GetControlStr(dgItem, 19, "Ipp_Reason_Cd2").ToString();
                        dr["Ipp_Tag_No2"]    = GetControlStr(dgItem, 20, "Ipp_Tag_No2").ToString();
                        dr["Pallet_Fixed_Asset_Tag"] = GetControlStr(dgItem, 21, "Pallet_Fixed_Asset_Tag").ToString();
                        dr["Cntnr_Fixed_Asset_Tag"]  = GetControlStr(dgItem, 22, "Cntnr_Fixed_Asset_Tag").ToString();

                        

                    }
                }
            }
        }


        //==================================================================================================

        private object GetControlStr(DataGridItem item, int cellIndex, string field)
        {
            Control c = item.Cells[cellIndex].FindControl(field);
            object o = Convert.DBNull;

            if (c != null)
            {
                if (c.GetType().Equals(typeof(Label)))
                    o = ((Label)c).Text.Trim();
                else if (c.GetType().Equals(typeof(TextBox)))
                    o = ((TextBox)c).Text.Trim();
                else if (c.GetType().Equals(typeof(DropDownList)) && ((DropDownList)c).SelectedIndex > 0)
                    o = ((DropDownList)c).SelectedItem.Value.Trim();
                else if (c.GetType().Equals(typeof(CheckBox)))
                    o = (((CheckBox)c).Checked) ? "Y" : "N";
            }

            return o;
            
        }


        private object GetControlNum(DataGridItem item, int cellIndex, string field)
        {
            object o = GetControlStr(item, cellIndex, field);
            return (o.Equals("") || o.Equals(Convert.DBNull) || !Vit.IsNumber(o.ToString())) ? Convert.DBNull : (object)int.Parse(o.ToString());
        }


        //****************************************************************************************************
        private StringBuilder ValidateData()
        {
            
            StringBuilder msg = new StringBuilder("Please select "); ;
           
            DataRow dr = ShipperData.Tables[HdrName].Rows[0];

            foreach (TableRow tr in tblHdr.Rows)
            {
                foreach (TableCell tc in tr.Cells)
                {
                    int count = tc.Controls.Count;
                    foreach (Control c in tc.Controls)
                    {
                        
                        if (c.GetType() == typeof(TextBox))
                        {
                            TextBox tb = (TextBox)c;
                            if (tb.ID != "Delivery_Arrival_Date" && tb.ID != "Delivery_Arrival_Time" &&
                               tb.ID != "Appointment_Date" && tb.ID != "Appointment_Time" &&
                               tb.ID != "Orig_Asn_Date") // sam - added 1/11/2011 for purp code. 
                            {
                                if (tb.ID == "Trailer_Num" && tb.Text.Trim().Length == 0)
                                {
                                    msg.Append("Trailer Number, ");
                                  
                                }
                            }
                        }
                        if (c.GetType() == typeof(RadioButtonList))
                        {
                            RadioButtonList rbl = (RadioButtonList)c;
                            if (rbl.SelectedIndex < 0)
                            {
                                msg.Append("create option ");


                            }
                        }
                    }
                }
            }
           
            return msg;
        }



    //============================================================================================================

        protected void btnSave_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            StringBuilder msg=ValidateData();
            string errorMessage = Convert.ToString(msg);
            if (errorMessage!="Please select ")
            {
                lblError.Text = errorMessage;
                lblError.Visible = true;
               
                return;
            }
            SaveChangesHdr();
            SaveChangesDtl();       // new 12/20/2023

            DataSet ds = ShipperData;

            if (ShipperData != null)        // new 12/20/2023
            {
                DataRow dr = ShipperData.Tables[HdrName].Rows[0];
                string sqlQuery = GenerateUpdateQuery(HdrName, dr);     // updates header table
                bool status = Vit.UpdateDB(sqlQuery);
            }

            if (HdrName == "EDI10005")
            {
                UpdateTable(daEDI10005, ds.Tables[HdrName]);
                UpdateTable(daEDI10010, ds.Tables[DtlName]);
            }
            if (HdrName == "EDI10006")
            {
                UpdateTable(daEDI10006, ds.Tables[HdrName]);
                UpdateTable(daEDI10011, ds.Tables[DtlName]);
            }

            if (HdrName == "EDI10020")
            {
                UpdateTable(daEDI10020, ds.Tables[HdrName]);
                UpdateTable(daEDI10025, ds.Tables[DtlName]);
            }
            if (HdrName == "EDI10030")
            {
                UpdateTable(daEDI10030, ds.Tables[HdrName]);
                UpdateTable(daEDI10035, ds.Tables[DtlName]);
            }


            //if(DtlName == "EDI10010")
            //    UpdateTable(daEDI10010, ds.Tables[DtlName]);
            //else
            //    UpdateTable(daEDI10011, ds.Tables[DtlName]);

   
            BuildDetail();
      //      Response.Write("<script language='javascript'>window.parent.opener.location.reload();top.window.close(); alert('Ready to Process!');</script>");
            Response.Write("<script language='javascript'>top.window.close(); alert('Ready to Process!');</script>");   // new 12/20/2023

          

        }

        //----------------------------------------------------------------------------------------------

        private void UpdateTable(SqlDataAdapter da, DataTable dt)
        {
            //DataTable dt = new DataTable();
            //daEDI10005 = new SqlDataAdapter(sql, conn);
            //cmdBuilder = new SqlCommandBuilder(daEDI10005);
            //daEDI10005.Fill(dt);

            try
            {
                da.Update(dt);
                dt.AcceptChanges();
            }
            catch (Exception e)
            {
                dt.RejectChanges();
            }
        }

        //----------------------------------------------------------------------------------------------

        private void VerifyAsnInfo()
        {
            // check if ship-to is valid. Validate against ordering document 830/862/850

            DataTable dts = Vit.GetDataRecords("SELECT * FROM EDI40040 WHERE Mfg_Plant = '" + MfgPlant + "'");
            if (dts.Rows.Count > 0)
                invalidFlag = "N";
            else
            {
                DataTable dtp = Vit.GetDataRecords("SELECT * FROM EDI850HD WHERE Ship_To = '" + MfgPlant + "'");
                if (dtp.Rows.Count > 0)
                    invalidFlag = "N";
                else
                    invalidFlag = "Y";
            }



            // check if part/qty/eng_Change are valid.

            DataTable dt = Vit.GetDataRecords("SELECT * FROM " + DtlName + " WHERE Shipper_Num = '" + ShipperNum + "'");
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    string prtNo = Vit.GetFieldValue(dr, "Part_Number");
                    string engCh = Vit.GetFieldValue(dr, "Eng_Change");
                    string valPart = Vit.GetFieldValue(dr, "Valid_Part_Number");
                    string valQty = Vit.GetFieldValue(dr, "Valid_Qty_Shipped");


                    // SAM 07/23/2025 remmed for ICI to not verify Eng changes....added to Ready to Send screen to update manually.

                    //string sql = @"SELECT Eng_Change FROM OSI40070 WHERE Mfg_Plant = '" + MfgPlant + "' AND Part_Number = '" + prtNo + "'";
                    //string newEc = Vit.GetScalar(sql);

                    //if (newEc != null && newEc.Length > 0)
                    //{
                    //    if (engCh.Trim() != newEc.Trim())
                    //        invalidFlag = "Y";
                    //}

                    if (valPart == "N" || valQty == "N")
                        invalidFlag = "Y";

                }
            }

        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {

        }
       
}
}