using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using FrontOffice.Components;

namespace FrontOffice.Edi
{
    public partial class frmshipto : System.Web.UI.Page
    {
        MasterClass ObjMasterClass = new MasterClass();

        protected System.Data.SqlClient.SqlDataAdapter daEDI40040;
        protected System.Data.SqlClient.SqlDataAdapter daEDI40050;
        protected FrontOffice.Edi.dsEdiComm dsEdiComm1;

        protected System.Data.SqlClient.SqlConnection sqlConnection1;
        protected System.Data.SqlClient.SqlCommand sqlSelectCommand1;
        protected System.Data.SqlClient.SqlCommand sqlInsertCommand1;
        protected System.Data.SqlClient.SqlCommand sqlUpdateCommand1;
        protected System.Data.SqlClient.SqlCommand sqlDeleteCommand1;

        protected System.Data.SqlClient.SqlConnection sqlConnection2;
        protected System.Data.SqlClient.SqlCommand sqlSelectCommand2;
        protected System.Data.SqlClient.SqlCommand sqlInsertCommand2;
        protected System.Data.SqlClient.SqlCommand sqlUpdateCommand2;
        protected System.Data.SqlClient.SqlCommand sqlDeleteCommand2;

        private DataTable DetailTable
        {
            set { ViewState["detailTable"] = value; }
            get
            {
                if (ViewState["detailTable"] == null)
                    ViewState["detailTable"] = new DataTable();

                return (DataTable)ViewState["detailTable"];
            }
        }

        protected void Page_Load(object sender, System.EventArgs e)
        {
            this.Form.Action = Request.RawUrl;
            headerTitle.InnerHtml = "FrontOffice - <a href='../Home.aspx' class='lnkhover'>Home</a> > <a href='frmasnmaintenance.aspx' class='lnkhover'>EDI- ASN Maintenance</a> > ASN Maintenance";
            //lnkEDI.Attributes.Add("style", "border-radius:5px;background-color:#0E469F;box-shadow:0 1px 2px 0 rgba(0, 0, 0, 0.7);font-weight:bold;font-size:13px;");
            //ulEDI.Attributes.Add("style", "display:block;");
            //EDI.Attributes.Add("class", "arrow-up active");
            string returnURL = System.Configuration.ConfigurationSettings.AppSettings["shopto"];
            HttpContext.Current.Session["returnURL"] = returnURL;
        }

        #region Web Form Designer generated code
        override protected void OnInit(EventArgs e)
        {
            // this.banner.TOCClick += new FrontOffice.UserControls.Banner.TOCClickHandler(this.banner_TOCClick);
            //
            // CODEGEN: This call is required by the ASP.NET Web Form Designer.
            //
            InitializeComponent();
            sqlConnection1.ConnectionString = System.Configuration.ConfigurationSettings.AppSettings["cn.ConnectionString"];
            sqlConnection2.ConnectionString = System.Configuration.ConfigurationSettings.AppSettings["cn.ConnectionString"];

            base.OnInit(e);
        }

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.daEDI40040 = new System.Data.SqlClient.SqlDataAdapter();
            this.sqlDeleteCommand1 = new System.Data.SqlClient.SqlCommand();
            this.sqlConnection2 = new System.Data.SqlClient.SqlConnection();
            this.sqlInsertCommand1 = new System.Data.SqlClient.SqlCommand();
            this.sqlSelectCommand1 = new System.Data.SqlClient.SqlCommand();
            this.sqlUpdateCommand1 = new System.Data.SqlClient.SqlCommand();
            this.sqlConnection1 = new System.Data.SqlClient.SqlConnection();
            this.daEDI40050 = new System.Data.SqlClient.SqlDataAdapter();
            this.sqlDeleteCommand2 = new System.Data.SqlClient.SqlCommand();
            this.sqlInsertCommand2 = new System.Data.SqlClient.SqlCommand();
            this.sqlSelectCommand2 = new System.Data.SqlClient.SqlCommand();
            this.sqlUpdateCommand2 = new System.Data.SqlClient.SqlCommand();
            this.dsEdiComm1 = new FrontOffice.Edi.dsEdiComm();
            ((System.ComponentModel.ISupportInitialize)(this.dsEdiComm1)).BeginInit();

            this.btnSave.Click += new System.Web.UI.ImageClickEventHandler(this.btnSave_Click);
            this.btnClear.Click += new System.Web.UI.ImageClickEventHandler(this.btnClear_Click);
            this.btnDelete.Click += new System.Web.UI.ImageClickEventHandler(this.btnDelete_Click);
            this.dgDetail.ItemCreated += new System.Web.UI.WebControls.DataGridItemEventHandler(this.dgDetail_ItemCreated);
            this.dgDetail.PageIndexChanged += new System.Web.UI.WebControls.DataGridPageChangedEventHandler(this.dgDetail_PageIndexChanged);
            // 
            // daEDI40040
            // 
            this.daEDI40040.DeleteCommand = this.sqlDeleteCommand1;
            this.daEDI40040.InsertCommand = this.sqlInsertCommand1;
            this.daEDI40040.SelectCommand = this.sqlSelectCommand1;
            this.daEDI40040.TableMappings.AddRange(new System.Data.Common.DataTableMapping[] {
																								 new System.Data.Common.DataTableMapping("Table", "EDI40040", new System.Data.Common.DataColumnMapping[] {
																																																			 new System.Data.Common.DataColumnMapping("Mfg_Plant", "Mfg_Plant"),
																																																			 new System.Data.Common.DataColumnMapping("Supplier_Code", "Supplier_Code"),
																																																			 new System.Data.Common.DataColumnMapping("Int_Consignee", "Int_Consignee"),
																																																			 new System.Data.Common.DataColumnMapping("Ship_From", "Ship_From"),
																																																			 new System.Data.Common.DataColumnMapping("Rlse_Issuer", "Rlse_Issuer"),
																																																			 new System.Data.Common.DataColumnMapping("Bill_To", "Bill_To"),
																																																			 new System.Data.Common.DataColumnMapping("Ordered_By", "Ordered_By"),
																																																			 new System.Data.Common.DataColumnMapping("Ultimate_Dest", "Ultimate_Dest")})});
            this.daEDI40040.UpdateCommand = this.sqlUpdateCommand1;
            // 
            // sqlDeleteCommand1
            // 
            this.sqlDeleteCommand1.CommandText = @"DELETE FROM EDI40040 WHERE (Mfg_Plant = @Original_Mfg_Plant) AND (Bill_To = @Original_Bill_To OR @Original_Bill_To IS NULL AND Bill_To IS NULL) AND (Int_Consignee = @Original_Int_Consignee OR @Original_Int_Consignee IS NULL AND Int_Consignee IS NULL) AND (Ordered_By = @Original_Ordered_By OR @Original_Ordered_By IS NULL AND Ordered_By IS NULL) AND (Rlse_Issuer = @Original_Rlse_Issuer OR @Original_Rlse_Issuer IS NULL AND Rlse_Issuer IS NULL) AND (Ship_From = @Original_Ship_From OR @Original_Ship_From IS NULL AND Ship_From IS NULL) AND (Supplier_Code = @Original_Supplier_Code OR @Original_Supplier_Code IS NULL AND Supplier_Code IS NULL) AND (Ultimate_Dest = @Original_Ultimate_Dest OR @Original_Ultimate_Dest IS NULL AND Ultimate_Dest IS NULL)";
            this.sqlDeleteCommand1.Connection = this.sqlConnection2;
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Mfg_Plant", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Mfg_Plant", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Bill_To", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Bill_To", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Int_Consignee", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Int_Consignee", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Ordered_By", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Ordered_By", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Rlse_Issuer", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Rlse_Issuer", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Ship_From", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Ship_From", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Supplier_Code", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Supplier_Code", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Ultimate_Dest", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Ultimate_Dest", System.Data.DataRowVersion.Original, null));
            // 
            // sqlConnection2
            // 
            this.sqlConnection2.ConnectionString = "workstation id=SAM;packet size=4096;user id=sam;data source=PARTSDEV;persist secu" +
                "rity info=False;initial catalog=RMI";
            // 
            // sqlInsertCommand1
            // 
            this.sqlInsertCommand1.CommandText = @"INSERT INTO EDI40040(Mfg_Plant, Supplier_Code, Int_Consignee, Ship_From, Rlse_Issuer, Bill_To, Ordered_By, Ultimate_Dest) VALUES (@Mfg_Plant, @Supplier_Code, @Int_Consignee, @Ship_From, @Rlse_Issuer, @Bill_To, @Ordered_By, @Ultimate_Dest); SELECT Mfg_Plant, Supplier_Code, Int_Consignee, Ship_From, Rlse_Issuer, Bill_To, Ordered_By, Ultimate_Dest FROM EDI40040 WHERE (Mfg_Plant = @Mfg_Plant)";
            this.sqlInsertCommand1.Connection = this.sqlConnection2;
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Mfg_Plant", System.Data.SqlDbType.VarChar, 15, "Mfg_Plant"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Supplier_Code", System.Data.SqlDbType.VarChar, 15, "Supplier_Code"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Int_Consignee", System.Data.SqlDbType.VarChar, 15, "Int_Consignee"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Ship_From", System.Data.SqlDbType.VarChar, 15, "Ship_From"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Rlse_Issuer", System.Data.SqlDbType.VarChar, 15, "Rlse_Issuer"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Bill_To", System.Data.SqlDbType.VarChar, 15, "Bill_To"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Ordered_By", System.Data.SqlDbType.VarChar, 15, "Ordered_By"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Ultimate_Dest", System.Data.SqlDbType.VarChar, 15, "Ultimate_Dest"));
            // 
            // sqlSelectCommand1
            // 
            this.sqlSelectCommand1.CommandText = "SELECT Mfg_Plant, Supplier_Code, Int_Consignee, Ship_From, Rlse_Issuer, Bill_To, " +
                "Ordered_By, Ultimate_Dest FROM EDI40040 WHERE (Mfg_Plant = @Mfg_Plant)";
            this.sqlSelectCommand1.Connection = this.sqlConnection2;
            this.sqlSelectCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Mfg_Plant", System.Data.SqlDbType.VarChar, 15, "Mfg_Plant"));
            // 
            // sqlUpdateCommand1
            // 
            this.sqlUpdateCommand1.CommandText = @"UPDATE EDI40040 SET Mfg_Plant = @Mfg_Plant, Supplier_Code = @Supplier_Code, Int_Consignee = @Int_Consignee, Ship_From = @Ship_From, Rlse_Issuer = @Rlse_Issuer, Bill_To = @Bill_To, Ordered_By = @Ordered_By, Ultimate_Dest = @Ultimate_Dest WHERE (Mfg_Plant = @Original_Mfg_Plant) AND (Bill_To = @Original_Bill_To OR @Original_Bill_To IS NULL AND Bill_To IS NULL) AND (Int_Consignee = @Original_Int_Consignee OR @Original_Int_Consignee IS NULL AND Int_Consignee IS NULL) AND (Ordered_By = @Original_Ordered_By OR @Original_Ordered_By IS NULL AND Ordered_By IS NULL) AND (Rlse_Issuer = @Original_Rlse_Issuer OR @Original_Rlse_Issuer IS NULL AND Rlse_Issuer IS NULL) AND (Ship_From = @Original_Ship_From OR @Original_Ship_From IS NULL AND Ship_From IS NULL) AND (Supplier_Code = @Original_Supplier_Code OR @Original_Supplier_Code IS NULL AND Supplier_Code IS NULL) AND (Ultimate_Dest = @Original_Ultimate_Dest OR @Original_Ultimate_Dest IS NULL AND Ultimate_Dest IS NULL); SELECT Mfg_Plant, Supplier_Code, Int_Consignee, Ship_From, Rlse_Issuer, Bill_To, Ordered_By, Ultimate_Dest FROM EDI40040 WHERE (Mfg_Plant = @Mfg_Plant)";
            this.sqlUpdateCommand1.Connection = this.sqlConnection2;
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Mfg_Plant", System.Data.SqlDbType.VarChar, 15, "Mfg_Plant"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Supplier_Code", System.Data.SqlDbType.VarChar, 15, "Supplier_Code"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Int_Consignee", System.Data.SqlDbType.VarChar, 15, "Int_Consignee"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Ship_From", System.Data.SqlDbType.VarChar, 15, "Ship_From"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Rlse_Issuer", System.Data.SqlDbType.VarChar, 15, "Rlse_Issuer"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Bill_To", System.Data.SqlDbType.VarChar, 15, "Bill_To"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Ordered_By", System.Data.SqlDbType.VarChar, 15, "Ordered_By"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Ultimate_Dest", System.Data.SqlDbType.VarChar, 15, "Ultimate_Dest"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Mfg_Plant", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Mfg_Plant", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Bill_To", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Bill_To", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Int_Consignee", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Int_Consignee", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Ordered_By", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Ordered_By", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Rlse_Issuer", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Rlse_Issuer", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Ship_From", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Ship_From", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Supplier_Code", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Supplier_Code", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Ultimate_Dest", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Ultimate_Dest", System.Data.DataRowVersion.Original, null));
            // 
            // sqlConnection1
            // 
            this.sqlConnection1.ConnectionString = "workstation id=VITALIYO;packet size=4096;user id=vit;data source=PARTSDEV;persist" +
                " security info=False;initial catalog=RMI";
            // 
            // daEDI40050
            // 
            this.daEDI40050.DeleteCommand = this.sqlDeleteCommand2;
            this.daEDI40050.InsertCommand = this.sqlInsertCommand2;
            this.daEDI40050.SelectCommand = this.sqlSelectCommand2;
            this.daEDI40050.TableMappings.AddRange(new System.Data.Common.DataTableMapping[] {
																								 new System.Data.Common.DataTableMapping("Table", "EDI40050", new System.Data.Common.DataColumnMapping[] {
																																																			 new System.Data.Common.DataColumnMapping("Mfg_Plant", "Mfg_Plant"),
																																																			 new System.Data.Common.DataColumnMapping("Part_Number", "Part_Number"),
																																																			 new System.Data.Common.DataColumnMapping("Line_No", "Line_No"),
																																																			 new System.Data.Common.DataColumnMapping("Po_No", "Po_No"),
																																																			 new System.Data.Common.DataColumnMapping("Eng_Change", "Eng_Change"),
																																																			 new System.Data.Common.DataColumnMapping("Uom", "Uom"),
																																																			 new System.Data.Common.DataColumnMapping("Dock_Code", "Dock_Code"),
																																																			 new System.Data.Common.DataColumnMapping("Line_Feed", "Line_Feed"),
																																																			 new System.Data.Common.DataColumnMapping("Reserve_Line", "Reserve_Line"),
																																																			 new System.Data.Common.DataColumnMapping("Plant_Code", "Plant_Code"),
																																																			 new System.Data.Common.DataColumnMapping("Delivery_Schedule_No", "Delivery_Schedule_No"),
																																																			 new System.Data.Common.DataColumnMapping("Delivery_Order_No", "Delivery_Order_No"),
																																																			 new System.Data.Common.DataColumnMapping("Storage_Location", "Storage_Location"),
																																																			 new System.Data.Common.DataColumnMapping("Line_Supply_Location", "Line_Supply_Location"),
																																																			 new System.Data.Common.DataColumnMapping("Returnable_Cntr", "Returnable_Cntr"),
																																																			 new System.Data.Common.DataColumnMapping("Ref_No", "Ref_No"),
																																																			 new System.Data.Common.DataColumnMapping("Release_No", "Release_No"),
																																																			 new System.Data.Common.DataColumnMapping("Po_Line_No", "Po_Line_No"),
																																																			 new System.Data.Common.DataColumnMapping("Model_Year", "Model_Year"),
																																																			 new System.Data.Common.DataColumnMapping("Revision_Level", "Revision_Level"),
																																																			 new System.Data.Common.DataColumnMapping("Transport_Route", "Transport_Route"),
																																																			 new System.Data.Common.DataColumnMapping("Beg_Kb_No", "Beg_Kb_No"),
																																																			 new System.Data.Common.DataColumnMapping("End_Kb_No", "End_Kb_No"),
																																																			 new System.Data.Common.DataColumnMapping("Pci_11z", "Pci_11z"),
																																																			 new System.Data.Common.DataColumnMapping("Pci_12z", "Pci_12z"),
																																																			 new System.Data.Common.DataColumnMapping("Pci_13z", "Pci_13z"),
																																																			 new System.Data.Common.DataColumnMapping("Pci_14z", "Pci_14z"),
																																																			 new System.Data.Common.DataColumnMapping("Pci_15z", "Pci_15z"),
																																																			 new System.Data.Common.DataColumnMapping("Pci_16z", "Pci_16z"),
																																																			 new System.Data.Common.DataColumnMapping("Pci_17z", "Pci_17z"),
																																																			 new System.Data.Common.DataColumnMapping("Part_Descr", "Part_Descr"),
																																																			 new System.Data.Common.DataColumnMapping("Qty_Per_Pack", "Qty_Per_Pack"),
																																																			 new System.Data.Common.DataColumnMapping("Container_Style", "Container_Style"),
																																																			 new System.Data.Common.DataColumnMapping("Sub_Route_No", "Sub_Route_No"),
																																																			 new System.Data.Common.DataColumnMapping("Main_Route_No", "Main_Route_No"),
																																																			 new System.Data.Common.DataColumnMapping("Manifest_No", "Manifest_No"),
																																																			 new System.Data.Common.DataColumnMapping("Ship_Date", "Ship_Date"),
																																																			 new System.Data.Common.DataColumnMapping("Ship_Time", "Ship_Time"),
																																																			 new System.Data.Common.DataColumnMapping("Location_No", "Location_No"),
																																																			 new System.Data.Common.DataColumnMapping("Cell_No", "Cell_No"),
																																																			 new System.Data.Common.DataColumnMapping("Safety_Item", "Safety_Item"),
																																																			 new System.Data.Common.DataColumnMapping("Lot_No", "Lot_No"),
																																																			 new System.Data.Common.DataColumnMapping("Heat_No", "Heat_No"),
																																																			 new System.Data.Common.DataColumnMapping("Plant_Id", "Plant_Id"),
																																																			 new System.Data.Common.DataColumnMapping("Plant_Id_Desc", "Plant_Id_Desc"),
																																																			 new System.Data.Common.DataColumnMapping("Certificate_Status", "Certificate_Status"),
																																																			 new System.Data.Common.DataColumnMapping("Packing_Slip", "Packing_Slip"),
																																																			 new System.Data.Common.DataColumnMapping("Upc_Code", "Upc_Code"),
																																																			 new System.Data.Common.DataColumnMapping("Pull_Signal", "Pull_Signal"),
																																																			 new System.Data.Common.DataColumnMapping("Comcode", "Comcode"),
																																																			 new System.Data.Common.DataColumnMapping("Spec", "Spec"),
																																																			 new System.Data.Common.DataColumnMapping("Count_Ami", "Count_Ami"),
																																																			 new System.Data.Common.DataColumnMapping("SID_Num", "SID_Num"),
																																																			 new System.Data.Common.DataColumnMapping("Drop_Zone", "Drop_Zone"),
																																																			 new System.Data.Common.DataColumnMapping("AR_Num", "AR_Num"),
																																																			 new System.Data.Common.DataColumnMapping("GBM_Code", "GBM_Code"),
																																																			 new System.Data.Common.DataColumnMapping("Free_Text", "Free_Text"),
																																																			 new System.Data.Common.DataColumnMapping("DEX_ROW_ID", "DEX_ROW_ID")})});
            this.daEDI40050.UpdateCommand = this.sqlUpdateCommand2;
            // 
            // sqlDeleteCommand2
            // 
            this.sqlDeleteCommand2.CommandText = "DELETE FROM EDI40050 WHERE (Mfg_Plant = @Original_Mfg_Plant) AND (Part_Number = @" +
                "Original_Part_Number) AND (AR_Num = @Original_AR_Num OR @Original_AR_Num IS NULL" +
                " AND AR_Num IS NULL) AND (Beg_Kb_No = @Original_Beg_Kb_No OR @Original_Beg_Kb_No" +
                " IS NULL AND Beg_Kb_No IS NULL) AND (Cell_No = @Original_Cell_No OR @Original_Ce" +
                "ll_No IS NULL AND Cell_No IS NULL) AND (Certificate_Status = @Original_Certifica" +
                "te_Status OR @Original_Certificate_Status IS NULL AND Certificate_Status IS NULL" +
                ") AND (Comcode = @Original_Comcode OR @Original_Comcode IS NULL AND Comcode IS N" +
                "ULL) AND (Container_Style = @Original_Container_Style OR @Original_Container_Sty" +
                "le IS NULL AND Container_Style IS NULL) AND (Count_Ami = @Original_Count_Ami OR " +
                "@Original_Count_Ami IS NULL AND Count_Ami IS NULL) AND (DEX_ROW_ID = @Original_D" +
                "EX_ROW_ID) AND (Delivery_Order_No = @Original_Delivery_Order_No OR @Original_Del" +
                "ivery_Order_No IS NULL AND Delivery_Order_No IS NULL) AND (Delivery_Schedule_No " +
                "= @Original_Delivery_Schedule_No OR @Original_Delivery_Schedule_No IS NULL AND D" +
                "elivery_Schedule_No IS NULL) AND (Dock_Code = @Original_Dock_Code OR @Original_D" +
                "ock_Code IS NULL AND Dock_Code IS NULL) AND (Drop_Zone = @Original_Drop_Zone OR " +
                "@Original_Drop_Zone IS NULL AND Drop_Zone IS NULL) AND (End_Kb_No = @Original_En" +
                "d_Kb_No OR @Original_End_Kb_No IS NULL AND End_Kb_No IS NULL) AND (Eng_Change = " +
                "@Original_Eng_Change OR @Original_Eng_Change IS NULL AND Eng_Change IS NULL) AND" +
                " (Free_Text = @Original_Free_Text OR @Original_Free_Text IS NULL AND Free_Text I" +
                "S NULL) AND (GBM_Code = @Original_GBM_Code OR @Original_GBM_Code IS NULL AND GBM" +
                "_Code IS NULL) AND (Heat_No = @Original_Heat_No OR @Original_Heat_No IS NULL AND" +
                " Heat_No IS NULL) AND (Line_Feed = @Original_Line_Feed OR @Original_Line_Feed IS" +
                " NULL AND Line_Feed IS NULL) AND (Line_No = @Original_Line_No OR @Original_Line_" +
                "No IS NULL AND Line_No IS NULL) AND (Line_Supply_Location = @Original_Line_Suppl" +
                "y_Location OR @Original_Line_Supply_Location IS NULL AND Line_Supply_Location IS" +
                " NULL) AND (Location_No = @Original_Location_No OR @Original_Location_No IS NULL" +
                " AND Location_No IS NULL) AND (Lot_No = @Original_Lot_No OR @Original_Lot_No IS " +
                "NULL AND Lot_No IS NULL) AND (Main_Route_No = @Original_Main_Route_No OR @Origin" +
                "al_Main_Route_No IS NULL AND Main_Route_No IS NULL) AND (Manifest_No = @Original" +
                "_Manifest_No OR @Original_Manifest_No IS NULL AND Manifest_No IS NULL) AND (Mode" +
                "l_Year = @Original_Model_Year OR @Original_Model_Year IS NULL AND Model_Year IS " +
                "NULL) AND (Packing_Slip = @Original_Packing_Slip OR @Original_Packing_Slip IS NU" +
                "LL AND Packing_Slip IS NULL) AND (Part_Descr = @Original_Part_Descr OR @Original" +
                "_Part_Descr IS NULL AND Part_Descr IS NULL) AND (Pci_11z = @Original_Pci_11z OR " +
                "@Original_Pci_11z IS NULL AND Pci_11z IS NULL) AND (Pci_12z = @Original_Pci_12z " +
                "OR @Original_Pci_12z IS NULL AND Pci_12z IS NULL) AND (Pci_13z = @Original_Pci_1" +
                "3z OR @Original_Pci_13z IS NULL AND Pci_13z IS NULL) AND (Pci_14z = @Original_Pc" +
                "i_14z OR @Original_Pci_14z IS NULL AND Pci_14z IS NULL) AND (Pci_15z = @Original" +
                "_Pci_15z OR @Original_Pci_15z IS NULL AND Pci_15z IS NULL) AND (Pci_16z = @Origi" +
                "nal_Pci_16z OR @Original_Pci_16z IS NULL AND Pci_16z IS NULL) AND (Pci_17z = @Or" +
                "iginal_Pci_17z OR @Original_Pci_17z IS NULL AND Pci_17z IS NULL) AND (Plant_Code" +
                " = @Original_Plant_Code OR @Original_Plant_Code IS NULL AND Plant_Code IS NULL) " +
                "AND (Plant_Id = @Original_Plant_Id OR @Original_Plant_Id IS NULL AND Plant_Id IS" +
                " NULL) AND (Plant_Id_Desc = @Original_Plant_Id_Desc OR @Original_Plant_Id_Desc I" +
                "S NULL AND Plant_Id_Desc IS NULL) AND (Po_Line_No = @Original_Po_Line_No OR @Ori" +
                "ginal_Po_Line_No IS NULL AND Po_Line_No IS NULL) AND (Po_No = @Original_Po_No OR" +
                " @Original_Po_No IS NULL AND Po_No IS NULL) AND (Pull_Signal = @Original_Pull_Si" +
                "gnal OR @Original_Pull_Signal IS NULL AND Pull_Signal IS NULL) AND (Qty_Per_Pack" +
                " = @Original_Qty_Per_Pack OR @Original_Qty_Per_Pack IS NULL AND Qty_Per_Pack IS " +
                "NULL) AND (Ref_No = @Original_Ref_No OR @Original_Ref_No IS NULL AND Ref_No IS N" +
                "ULL) AND (Release_No = @Original_Release_No OR @Original_Release_No IS NULL AND " +
                "Release_No IS NULL) AND (Reserve_Line = @Original_Reserve_Line OR @Original_Rese" +
                "rve_Line IS NULL AND Reserve_Line IS NULL) AND (Returnable_Cntr = @Original_Retu" +
                "rnable_Cntr OR @Original_Returnable_Cntr IS NULL AND Returnable_Cntr IS NULL) AN" +
                "D (Revision_Level = @Original_Revision_Level OR @Original_Revision_Level IS NULL" +
                " AND Revision_Level IS NULL) AND (SID_Num = @Original_SID_Num OR @Original_SID_N" +
                "um IS NULL AND SID_Num IS NULL) AND (Safety_Item = @Original_Safety_Item OR @Ori" +
                "ginal_Safety_Item IS NULL AND Safety_Item IS NULL) AND (Ship_Date = @Original_Sh" +
                "ip_Date OR @Original_Ship_Date IS NULL AND Ship_Date IS NULL) AND (Ship_Time = @" +
                "Original_Ship_Time OR @Original_Ship_Time IS NULL AND Ship_Time IS NULL) AND (Sp" +
                "ec = @Original_Spec OR @Original_Spec IS NULL AND Spec IS NULL) AND (Storage_Loc" +
                "ation = @Original_Storage_Location OR @Original_Storage_Location IS NULL AND Sto" +
                "rage_Location IS NULL) AND (Sub_Route_No = @Original_Sub_Route_No OR @Original_S" +
                "ub_Route_No IS NULL AND Sub_Route_No IS NULL) AND (Transport_Route = @Original_T" +
                "ransport_Route OR @Original_Transport_Route IS NULL AND Transport_Route IS NULL)" +
                " AND (Uom = @Original_Uom OR @Original_Uom IS NULL AND Uom IS NULL) AND (Upc_Cod" +
                "e = @Original_Upc_Code OR @Original_Upc_Code IS NULL AND Upc_Code IS NULL)";
            this.sqlDeleteCommand2.Connection = this.sqlConnection1;
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Mfg_Plant", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Mfg_Plant", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Part_Number", System.Data.SqlDbType.VarChar, 30, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Part_Number", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_AR_Num", System.Data.SqlDbType.VarChar, 7, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "AR_Num", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Beg_Kb_No", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Beg_Kb_No", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Cell_No", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Cell_No", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Certificate_Status", System.Data.SqlDbType.VarChar, 11, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Certificate_Status", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Comcode", System.Data.SqlDbType.VarChar, 21, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Comcode", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Container_Style", System.Data.SqlDbType.VarChar, 21, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Container_Style", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Count_Ami", System.Data.SqlDbType.SmallInt, 2, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Count_Ami", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_DEX_ROW_ID", System.Data.SqlDbType.Int, 4, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "DEX_ROW_ID", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Delivery_Order_No", System.Data.SqlDbType.VarChar, 11, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Delivery_Order_No", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Delivery_Schedule_No", System.Data.SqlDbType.VarChar, 11, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Delivery_Schedule_No", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Dock_Code", System.Data.SqlDbType.VarChar, 7, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Dock_Code", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Drop_Zone", System.Data.SqlDbType.VarChar, 11, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Drop_Zone", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_End_Kb_No", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "End_Kb_No", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Eng_Change", System.Data.SqlDbType.VarChar, 11, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Eng_Change", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Free_Text", System.Data.SqlDbType.VarChar, 21, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Free_Text", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_GBM_Code", System.Data.SqlDbType.VarChar, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "GBM_Code", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Heat_No", System.Data.SqlDbType.VarChar, 17, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Heat_No", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Line_Feed", System.Data.SqlDbType.VarChar, 11, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Line_Feed", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Line_No", System.Data.SqlDbType.VarChar, 11, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Line_No", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Line_Supply_Location", System.Data.SqlDbType.VarChar, 11, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Line_Supply_Location", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Location_No", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Location_No", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Lot_No", System.Data.SqlDbType.VarChar, 17, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Lot_No", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Main_Route_No", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Main_Route_No", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Manifest_No", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Manifest_No", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Model_Year", System.Data.SqlDbType.VarChar, 5, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Model_Year", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Packing_Slip", System.Data.SqlDbType.VarChar, 11, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Packing_Slip", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Part_Descr", System.Data.SqlDbType.VarChar, 31, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Part_Descr", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Pci_11z", System.Data.SqlDbType.VarChar, 25, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Pci_11z", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Pci_12z", System.Data.SqlDbType.VarChar, 25, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Pci_12z", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Pci_13z", System.Data.SqlDbType.VarChar, 25, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Pci_13z", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Pci_14z", System.Data.SqlDbType.VarChar, 25, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Pci_14z", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Pci_15z", System.Data.SqlDbType.VarChar, 25, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Pci_15z", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Pci_16z", System.Data.SqlDbType.VarChar, 25, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Pci_16z", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Pci_17z", System.Data.SqlDbType.VarChar, 25, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Pci_17z", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Plant_Code", System.Data.SqlDbType.VarChar, 11, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Plant_Code", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Plant_Id", System.Data.SqlDbType.VarChar, 5, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Plant_Id", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Plant_Id_Desc", System.Data.SqlDbType.VarChar, 11, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Plant_Id_Desc", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Po_Line_No", System.Data.SqlDbType.VarChar, 11, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Po_Line_No", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Po_No", System.Data.SqlDbType.VarChar, 21, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Po_No", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Pull_Signal", System.Data.SqlDbType.VarChar, 11, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Pull_Signal", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Qty_Per_Pack", System.Data.SqlDbType.VarChar, 11, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Qty_Per_Pack", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Ref_No", System.Data.SqlDbType.VarChar, 21, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Ref_No", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Release_No", System.Data.SqlDbType.VarChar, 21, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Release_No", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Reserve_Line", System.Data.SqlDbType.VarChar, 11, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Reserve_Line", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Returnable_Cntr", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Returnable_Cntr", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Revision_Level", System.Data.SqlDbType.VarChar, 11, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Revision_Level", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_SID_Num", System.Data.SqlDbType.VarChar, 11, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "SID_Num", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Safety_Item", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Safety_Item", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Ship_Date", System.Data.SqlDbType.DateTime, 8, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Ship_Date", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Ship_Time", System.Data.SqlDbType.VarChar, 7, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Ship_Time", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Spec", System.Data.SqlDbType.VarChar, 11, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Spec", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Storage_Location", System.Data.SqlDbType.VarChar, 11, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Storage_Location", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Sub_Route_No", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Sub_Route_No", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Transport_Route", System.Data.SqlDbType.VarChar, 11, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Transport_Route", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Uom", System.Data.SqlDbType.VarChar, 7, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Uom", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Upc_Code", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Upc_Code", System.Data.DataRowVersion.Original, null));
            // 
            // sqlInsertCommand2
            // 
            this.sqlInsertCommand2.CommandText = "INSERT INTO EDI40050(Mfg_Plant, Part_Number, Line_No, Po_No, Eng_Change, Uom, Doc" +
                "k_Code, Line_Feed, Reserve_Line, Plant_Code, Delivery_Schedule_No, Delivery_Orde" +
                "r_No, Storage_Location, Line_Supply_Location, Returnable_Cntr, Ref_No, Release_N" +
                "o, Po_Line_No, Model_Year, Revision_Level, Transport_Route, Beg_Kb_No, End_Kb_No" +
                ", Pci_11z, Pci_12z, Pci_13z, Pci_14z, Pci_15z, Pci_16z, Pci_17z, Part_Descr, Qty" +
                "_Per_Pack, Container_Style, Sub_Route_No, Main_Route_No, Manifest_No, Ship_Date," +
                " Ship_Time, Location_No, Cell_No, Safety_Item, Lot_No, Heat_No, Plant_Id, Plant_" +
                "Id_Desc, Certificate_Status, Packing_Slip, Upc_Code, Pull_Signal, Comcode, Spec," +
                " Count_Ami, SID_Num, Drop_Zone, AR_Num, GBM_Code, Free_Text) VALUES (@Mfg_Plant," +
                " @Part_Number, @Line_No, @Po_No, @Eng_Change, @Uom, @Dock_Code, @Line_Feed, @Res" +
                "erve_Line, @Plant_Code, @Delivery_Schedule_No, @Delivery_Order_No, @Storage_Loca" +
                "tion, @Line_Supply_Location, @Returnable_Cntr, @Ref_No, @Release_No, @Po_Line_No" +
                ", @Model_Year, @Revision_Level, @Transport_Route, @Beg_Kb_No, @End_Kb_No, @Pci_1" +
                "1z, @Pci_12z, @Pci_13z, @Pci_14z, @Pci_15z, @Pci_16z, @Pci_17z, @Part_Descr, @Qt" +
                "y_Per_Pack, @Container_Style, @Sub_Route_No, @Main_Route_No, @Manifest_No, @Ship" +
                "_Date, @Ship_Time, @Location_No, @Cell_No, @Safety_Item, @Lot_No, @Heat_No, @Pla" +
                "nt_Id, @Plant_Id_Desc, @Certificate_Status, @Packing_Slip, @Upc_Code, @Pull_Sign" +
                "al, @Comcode, @Spec, @Count_Ami, @SID_Num, @Drop_Zone, @AR_Num, @GBM_Code, @Free" +
                "_Text); SELECT Mfg_Plant, Part_Number, Line_No, Po_No, Eng_Change, Uom, Dock_Cod" +
                "e, Line_Feed, Reserve_Line, Plant_Code, Delivery_Schedule_No, Delivery_Order_No," +
                " Storage_Location, Line_Supply_Location, Returnable_Cntr, Ref_No, Release_No, Po" +
                "_Line_No, Model_Year, Revision_Level, Transport_Route, Beg_Kb_No, End_Kb_No, Pci" +
                "_11z, Pci_12z, Pci_13z, Pci_14z, Pci_15z, Pci_16z, Pci_17z, Part_Descr, Qty_Per_" +
                "Pack, Container_Style, Sub_Route_No, Main_Route_No, Manifest_No, Ship_Date, Ship" +
                "_Time, Location_No, Cell_No, Safety_Item, Lot_No, Heat_No, Plant_Id, Plant_Id_De" +
                "sc, Certificate_Status, Packing_Slip, Upc_Code, Pull_Signal, Comcode, Spec, Coun" +
                "t_Ami, SID_Num, Drop_Zone, AR_Num, GBM_Code, Free_Text, DEX_ROW_ID FROM EDI40050" +
                " WHERE (Mfg_Plant = @Mfg_Plant) AND (Part_Number = @Part_Number)";
            this.sqlInsertCommand2.Connection = this.sqlConnection1;
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Mfg_Plant", System.Data.SqlDbType.VarChar, 15, "Mfg_Plant"));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Part_Number", System.Data.SqlDbType.VarChar, 30, "Part_Number"));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Line_No", System.Data.SqlDbType.VarChar, 11, "Line_No"));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Po_No", System.Data.SqlDbType.VarChar, 21, "Po_No"));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Eng_Change", System.Data.SqlDbType.VarChar, 11, "Eng_Change"));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Uom", System.Data.SqlDbType.VarChar, 7, "Uom"));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Dock_Code", System.Data.SqlDbType.VarChar, 7, "Dock_Code"));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Line_Feed", System.Data.SqlDbType.VarChar, 11, "Line_Feed"));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Reserve_Line", System.Data.SqlDbType.VarChar, 11, "Reserve_Line"));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Plant_Code", System.Data.SqlDbType.VarChar, 11, "Plant_Code"));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Delivery_Schedule_No", System.Data.SqlDbType.VarChar, 11, "Delivery_Schedule_No"));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Delivery_Order_No", System.Data.SqlDbType.VarChar, 11, "Delivery_Order_No"));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Storage_Location", System.Data.SqlDbType.VarChar, 11, "Storage_Location"));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Line_Supply_Location", System.Data.SqlDbType.VarChar, 11, "Line_Supply_Location"));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Returnable_Cntr", System.Data.SqlDbType.VarChar, 1, "Returnable_Cntr"));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Ref_No", System.Data.SqlDbType.VarChar, 21, "Ref_No"));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Release_No", System.Data.SqlDbType.VarChar, 21, "Release_No"));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Po_Line_No", System.Data.SqlDbType.VarChar, 11, "Po_Line_No"));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Model_Year", System.Data.SqlDbType.VarChar, 5, "Model_Year"));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Revision_Level", System.Data.SqlDbType.VarChar, 11, "Revision_Level"));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Transport_Route", System.Data.SqlDbType.VarChar, 11, "Transport_Route"));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Beg_Kb_No", System.Data.SqlDbType.VarChar, 15, "Beg_Kb_No"));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@End_Kb_No", System.Data.SqlDbType.VarChar, 15, "End_Kb_No"));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Pci_11z", System.Data.SqlDbType.VarChar, 25, "Pci_11z"));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Pci_12z", System.Data.SqlDbType.VarChar, 25, "Pci_12z"));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Pci_13z", System.Data.SqlDbType.VarChar, 25, "Pci_13z"));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Pci_14z", System.Data.SqlDbType.VarChar, 25, "Pci_14z"));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Pci_15z", System.Data.SqlDbType.VarChar, 25, "Pci_15z"));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Pci_16z", System.Data.SqlDbType.VarChar, 25, "Pci_16z"));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Pci_17z", System.Data.SqlDbType.VarChar, 25, "Pci_17z"));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Part_Descr", System.Data.SqlDbType.VarChar, 31, "Part_Descr"));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Qty_Per_Pack", System.Data.SqlDbType.VarChar, 11, "Qty_Per_Pack"));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Container_Style", System.Data.SqlDbType.VarChar, 21, "Container_Style"));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Sub_Route_No", System.Data.SqlDbType.VarChar, 15, "Sub_Route_No"));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Main_Route_No", System.Data.SqlDbType.VarChar, 15, "Main_Route_No"));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Manifest_No", System.Data.SqlDbType.VarChar, 15, "Manifest_No"));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Ship_Date", System.Data.SqlDbType.DateTime, 8, "Ship_Date"));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Ship_Time", System.Data.SqlDbType.VarChar, 7, "Ship_Time"));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Location_No", System.Data.SqlDbType.VarChar, 15, "Location_No"));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Cell_No", System.Data.SqlDbType.VarChar, 15, "Cell_No"));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Safety_Item", System.Data.SqlDbType.VarChar, 1, "Safety_Item"));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Lot_No", System.Data.SqlDbType.VarChar, 17, "Lot_No"));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Heat_No", System.Data.SqlDbType.VarChar, 17, "Heat_No"));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Plant_Id", System.Data.SqlDbType.VarChar, 5, "Plant_Id"));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Plant_Id_Desc", System.Data.SqlDbType.VarChar, 11, "Plant_Id_Desc"));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Certificate_Status", System.Data.SqlDbType.VarChar, 11, "Certificate_Status"));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Packing_Slip", System.Data.SqlDbType.VarChar, 11, "Packing_Slip"));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Upc_Code", System.Data.SqlDbType.VarChar, 15, "Upc_Code"));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Pull_Signal", System.Data.SqlDbType.VarChar, 11, "Pull_Signal"));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Comcode", System.Data.SqlDbType.VarChar, 21, "Comcode"));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Spec", System.Data.SqlDbType.VarChar, 11, "Spec"));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Count_Ami", System.Data.SqlDbType.SmallInt, 2, "Count_Ami"));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@SID_Num", System.Data.SqlDbType.VarChar, 11, "SID_Num"));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Drop_Zone", System.Data.SqlDbType.VarChar, 11, "Drop_Zone"));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@AR_Num", System.Data.SqlDbType.VarChar, 7, "AR_Num"));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@GBM_Code", System.Data.SqlDbType.VarChar, 9, "GBM_Code"));
            this.sqlInsertCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Free_Text", System.Data.SqlDbType.VarChar, 21, "Free_Text"));
            // 
            // sqlSelectCommand2
            // 
            this.sqlSelectCommand2.CommandText = @"SELECT Mfg_Plant, Part_Number, Line_No, Po_No, Eng_Change, Uom, Dock_Code, Line_Feed, Reserve_Line, Plant_Code, Delivery_Schedule_No, Delivery_Order_No, Storage_Location, Line_Supply_Location, Returnable_Cntr, Ref_No, Release_No, Po_Line_No, Model_Year, Revision_Level, Transport_Route, Beg_Kb_No, End_Kb_No, Pci_11z, Pci_12z, Pci_13z, Pci_14z, Pci_15z, Pci_16z, Pci_17z, Part_Descr, Qty_Per_Pack, Container_Style, Sub_Route_No, Main_Route_No, Manifest_No, Ship_Date, Ship_Time, Location_No, Cell_No, Safety_Item, Lot_No, Heat_No, Plant_Id, Plant_Id_Desc, Certificate_Status, Packing_Slip, Upc_Code, Pull_Signal, Comcode, Spec, Count_Ami, SID_Num, Drop_Zone, AR_Num, GBM_Code, Free_Text, DEX_ROW_ID FROM EDI40050 WHERE (Mfg_Plant = @Mfg_Plant)";
            this.sqlSelectCommand2.Connection = this.sqlConnection1;
            this.sqlSelectCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Mfg_Plant", System.Data.SqlDbType.VarChar, 15, "Mfg_Plant"));
            // 
            // sqlUpdateCommand2
            // 
            this.sqlUpdateCommand2.CommandText = "UPDATE EDI40050 SET Mfg_Plant = @Mfg_Plant, Part_Number = @Part_Number, Line_No =" +
                " @Line_No, Po_No = @Po_No, Eng_Change = @Eng_Change, Uom = @Uom, Dock_Code = @Do" +
                "ck_Code, Line_Feed = @Line_Feed, Reserve_Line = @Reserve_Line, Plant_Code = @Pla" +
                "nt_Code, Delivery_Schedule_No = @Delivery_Schedule_No, Delivery_Order_No = @Deli" +
                "very_Order_No, Storage_Location = @Storage_Location, Line_Supply_Location = @Lin" +
                "e_Supply_Location, Returnable_Cntr = @Returnable_Cntr, Ref_No = @Ref_No, Release" +
                "_No = @Release_No, Po_Line_No = @Po_Line_No, Model_Year = @Model_Year, Revision_" +
                "Level = @Revision_Level, Transport_Route = @Transport_Route, Beg_Kb_No = @Beg_Kb" +
                "_No, End_Kb_No = @End_Kb_No, Pci_11z = @Pci_11z, Pci_12z = @Pci_12z, Pci_13z = @" +
                "Pci_13z, Pci_14z = @Pci_14z, Pci_15z = @Pci_15z, Pci_16z = @Pci_16z, Pci_17z = @" +
                "Pci_17z, Part_Descr = @Part_Descr, Qty_Per_Pack = @Qty_Per_Pack, Container_Style" +
                " = @Container_Style, Sub_Route_No = @Sub_Route_No, Main_Route_No = @Main_Route_N" +
                "o, Manifest_No = @Manifest_No, Ship_Date = @Ship_Date, Ship_Time = @Ship_Time, L" +
                "ocation_No = @Location_No, Cell_No = @Cell_No, Safety_Item = @Safety_Item, Lot_N" +
                "o = @Lot_No, Heat_No = @Heat_No, Plant_Id = @Plant_Id, Plant_Id_Desc = @Plant_Id" +
                "_Desc, Certificate_Status = @Certificate_Status, Packing_Slip = @Packing_Slip, U" +
                "pc_Code = @Upc_Code, Pull_Signal = @Pull_Signal, Comcode = @Comcode, Spec = @Spe" +
                "c, Count_Ami = @Count_Ami, SID_Num = @SID_Num, Drop_Zone = @Drop_Zone, AR_Num = " +
                "@AR_Num, GBM_Code = @GBM_Code, Free_Text = @Free_Text WHERE (Mfg_Plant = @Origin" +
                "al_Mfg_Plant) AND (Part_Number = @Original_Part_Number) AND (AR_Num = @Original_" +
                "AR_Num OR @Original_AR_Num IS NULL AND AR_Num IS NULL) AND (Beg_Kb_No = @Origina" +
                "l_Beg_Kb_No OR @Original_Beg_Kb_No IS NULL AND Beg_Kb_No IS NULL) AND (Cell_No =" +
                " @Original_Cell_No OR @Original_Cell_No IS NULL AND Cell_No IS NULL) AND (Certif" +
                "icate_Status = @Original_Certificate_Status OR @Original_Certificate_Status IS N" +
                "ULL AND Certificate_Status IS NULL) AND (Comcode = @Original_Comcode OR @Origina" +
                "l_Comcode IS NULL AND Comcode IS NULL) AND (Container_Style = @Original_Containe" +
                "r_Style OR @Original_Container_Style IS NULL AND Container_Style IS NULL) AND (C" +
                "ount_Ami = @Original_Count_Ami OR @Original_Count_Ami IS NULL AND Count_Ami IS N" +
                "ULL) AND (Delivery_Order_No = @Original_Delivery_Order_No OR @Original_Delivery_" +
                "Order_No IS NULL AND Delivery_Order_No IS NULL) AND (Delivery_Schedule_No = @Ori" +
                "ginal_Delivery_Schedule_No OR @Original_Delivery_Schedule_No IS NULL AND Deliver" +
                "y_Schedule_No IS NULL) AND (Dock_Code = @Original_Dock_Code OR @Original_Dock_Co" +
                "de IS NULL AND Dock_Code IS NULL) AND (Drop_Zone = @Original_Drop_Zone OR @Origi" +
                "nal_Drop_Zone IS NULL AND Drop_Zone IS NULL) AND (End_Kb_No = @Original_End_Kb_N" +
                "o OR @Original_End_Kb_No IS NULL AND End_Kb_No IS NULL) AND (Eng_Change = @Origi" +
                "nal_Eng_Change OR @Original_Eng_Change IS NULL AND Eng_Change IS NULL) AND (Free" +
                "_Text = @Original_Free_Text OR @Original_Free_Text IS NULL AND Free_Text IS NULL" +
                ") AND (GBM_Code = @Original_GBM_Code OR @Original_GBM_Code IS NULL AND GBM_Code " +
                "IS NULL) AND (Heat_No = @Original_Heat_No OR @Original_Heat_No IS NULL AND Heat_" +
                "No IS NULL) AND (Line_Feed = @Original_Line_Feed OR @Original_Line_Feed IS NULL " +
                "AND Line_Feed IS NULL) AND (Line_No = @Original_Line_No OR @Original_Line_No IS " +
                "NULL AND Line_No IS NULL) AND (Line_Supply_Location = @Original_Line_Supply_Loca" +
                "tion OR @Original_Line_Supply_Location IS NULL AND Line_Supply_Location IS NULL)" +
                " AND (Location_No = @Original_Location_No OR @Original_Location_No IS NULL AND L" +
                "ocation_No IS NULL) AND (Lot_No = @Original_Lot_No OR @Original_Lot_No IS NULL A" +
                "ND Lot_No IS NULL) AND (Main_Route_No = @Original_Main_Route_No OR @Original_Mai" +
                "n_Route_No IS NULL AND Main_Route_No IS NULL) AND (Manifest_No = @Original_Manif" +
                "est_No OR @Original_Manifest_No IS NULL AND Manifest_No IS NULL) AND (Model_Year" +
                " = @Original_Model_Year OR @Original_Model_Year IS NULL AND Model_Year IS NULL) " +
                "AND (Packing_Slip = @Original_Packing_Slip OR @Original_Packing_Slip IS NULL AND" +
                " Packing_Slip IS NULL) AND (Part_Descr = @Original_Part_Descr OR @Original_Part_" +
                "Descr IS NULL AND Part_Descr IS NULL) AND (Pci_11z = @Original_Pci_11z OR @Origi" +
                "nal_Pci_11z IS NULL AND Pci_11z IS NULL) AND (Pci_12z = @Original_Pci_12z OR @Or" +
                "iginal_Pci_12z IS NULL AND Pci_12z IS NULL) AND (Pci_13z = @Original_Pci_13z OR " +
                "@Original_Pci_13z IS NULL AND Pci_13z IS NULL) AND (Pci_14z = @Original_Pci_14z " +
                "OR @Original_Pci_14z IS NULL AND Pci_14z IS NULL) AND (Pci_15z = @Original_Pci_1" +
                "5z OR @Original_Pci_15z IS NULL AND Pci_15z IS NULL) AND (Pci_16z = @Original_Pc" +
                "i_16z OR @Original_Pci_16z IS NULL AND Pci_16z IS NULL) AND (Pci_17z = @Original" +
                "_Pci_17z OR @Original_Pci_17z IS NULL AND Pci_17z IS NULL) AND (Plant_Code = @Or" +
                "iginal_Plant_Code OR @Original_Plant_Code IS NULL AND Plant_Code IS NULL) AND (P" +
                "lant_Id = @Original_Plant_Id OR @Original_Plant_Id IS NULL AND Plant_Id IS NULL)" +
                " AND (Plant_Id_Desc = @Original_Plant_Id_Desc OR @Original_Plant_Id_Desc IS NULL" +
                " AND Plant_Id_Desc IS NULL) AND (Po_Line_No = @Original_Po_Line_No OR @Original_" +
                "Po_Line_No IS NULL AND Po_Line_No IS NULL) AND (Po_No = @Original_Po_No OR @Orig" +
                "inal_Po_No IS NULL AND Po_No IS NULL) AND (Pull_Signal = @Original_Pull_Signal O" +
                "R @Original_Pull_Signal IS NULL AND Pull_Signal IS NULL) AND (Qty_Per_Pack = @Or" +
                "iginal_Qty_Per_Pack OR @Original_Qty_Per_Pack IS NULL AND Qty_Per_Pack IS NULL) " +
                "AND (Ref_No = @Original_Ref_No OR @Original_Ref_No IS NULL AND Ref_No IS NULL) A" +
                "ND (Release_No = @Original_Release_No OR @Original_Release_No IS NULL AND Releas" +
                "e_No IS NULL) AND (Reserve_Line = @Original_Reserve_Line OR @Original_Reserve_Li" +
                "ne IS NULL AND Reserve_Line IS NULL) AND (Returnable_Cntr = @Original_Returnable" +
                "_Cntr OR @Original_Returnable_Cntr IS NULL AND Returnable_Cntr IS NULL) AND (Rev" +
                "ision_Level = @Original_Revision_Level OR @Original_Revision_Level IS NULL AND R" +
                "evision_Level IS NULL) AND (SID_Num = @Original_SID_Num OR @Original_SID_Num IS " +
                "NULL AND SID_Num IS NULL) AND (Safety_Item = @Original_Safety_Item OR @Original_" +
                "Safety_Item IS NULL AND Safety_Item IS NULL) AND (Ship_Date = @Original_Ship_Dat" +
                "e OR @Original_Ship_Date IS NULL AND Ship_Date IS NULL) AND (Ship_Time = @Origin" +
                "al_Ship_Time OR @Original_Ship_Time IS NULL AND Ship_Time IS NULL) AND (Spec = @" +
                "Original_Spec OR @Original_Spec IS NULL AND Spec IS NULL) AND (Storage_Location " +
                "= @Original_Storage_Location OR @Original_Storage_Location IS NULL AND Storage_L" +
                "ocation IS NULL) AND (Sub_Route_No = @Original_Sub_Route_No OR @Original_Sub_Rou" +
                "te_No IS NULL AND Sub_Route_No IS NULL) AND (Transport_Route = @Original_Transpo" +
                "rt_Route OR @Original_Transport_Route IS NULL AND Transport_Route IS NULL) AND (" +
                "Uom = @Original_Uom OR @Original_Uom IS NULL AND Uom IS NULL) AND (Upc_Code = @O" +
                "riginal_Upc_Code OR @Original_Upc_Code IS NULL AND Upc_Code IS NULL); SELECT Mfg" +
                "_Plant, Part_Number, Line_No, Po_No, Eng_Change, Uom, Dock_Code, Line_Feed, Rese" +
                "rve_Line, Plant_Code, Delivery_Schedule_No, Delivery_Order_No, Storage_Location," +
                " Line_Supply_Location, Returnable_Cntr, Ref_No, Release_No, Po_Line_No, Model_Ye" +
                "ar, Revision_Level, Transport_Route, Beg_Kb_No, End_Kb_No, Pci_11z, Pci_12z, Pci" +
                "_13z, Pci_14z, Pci_15z, Pci_16z, Pci_17z, Part_Descr, Qty_Per_Pack, Container_St" +
                "yle, Sub_Route_No, Main_Route_No, Manifest_No, Ship_Date, Ship_Time, Location_No" +
                ", Cell_No, Safety_Item, Lot_No, Heat_No, Plant_Id, Plant_Id_Desc, Certificate_St" +
                "atus, Packing_Slip, Upc_Code, Pull_Signal, Comcode, Spec, Count_Ami, SID_Num, Dr" +
                "op_Zone, AR_Num, GBM_Code, Free_Text, DEX_ROW_ID FROM EDI40050 WHERE (Mfg_Plant " +
                "= @Mfg_Plant) AND (Part_Number = @Part_Number)";
            this.sqlUpdateCommand2.Connection = this.sqlConnection1;
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Mfg_Plant", System.Data.SqlDbType.VarChar, 15, "Mfg_Plant"));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Part_Number", System.Data.SqlDbType.VarChar, 30, "Part_Number"));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Line_No", System.Data.SqlDbType.VarChar, 11, "Line_No"));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Po_No", System.Data.SqlDbType.VarChar, 21, "Po_No"));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Eng_Change", System.Data.SqlDbType.VarChar, 11, "Eng_Change"));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Uom", System.Data.SqlDbType.VarChar, 7, "Uom"));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Dock_Code", System.Data.SqlDbType.VarChar, 7, "Dock_Code"));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Line_Feed", System.Data.SqlDbType.VarChar, 11, "Line_Feed"));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Reserve_Line", System.Data.SqlDbType.VarChar, 11, "Reserve_Line"));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Plant_Code", System.Data.SqlDbType.VarChar, 11, "Plant_Code"));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Delivery_Schedule_No", System.Data.SqlDbType.VarChar, 11, "Delivery_Schedule_No"));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Delivery_Order_No", System.Data.SqlDbType.VarChar, 11, "Delivery_Order_No"));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Storage_Location", System.Data.SqlDbType.VarChar, 11, "Storage_Location"));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Line_Supply_Location", System.Data.SqlDbType.VarChar, 11, "Line_Supply_Location"));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Returnable_Cntr", System.Data.SqlDbType.VarChar, 1, "Returnable_Cntr"));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Ref_No", System.Data.SqlDbType.VarChar, 21, "Ref_No"));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Release_No", System.Data.SqlDbType.VarChar, 21, "Release_No"));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Po_Line_No", System.Data.SqlDbType.VarChar, 11, "Po_Line_No"));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Model_Year", System.Data.SqlDbType.VarChar, 5, "Model_Year"));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Revision_Level", System.Data.SqlDbType.VarChar, 11, "Revision_Level"));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Transport_Route", System.Data.SqlDbType.VarChar, 11, "Transport_Route"));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Beg_Kb_No", System.Data.SqlDbType.VarChar, 15, "Beg_Kb_No"));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@End_Kb_No", System.Data.SqlDbType.VarChar, 15, "End_Kb_No"));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Pci_11z", System.Data.SqlDbType.VarChar, 25, "Pci_11z"));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Pci_12z", System.Data.SqlDbType.VarChar, 25, "Pci_12z"));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Pci_13z", System.Data.SqlDbType.VarChar, 25, "Pci_13z"));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Pci_14z", System.Data.SqlDbType.VarChar, 25, "Pci_14z"));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Pci_15z", System.Data.SqlDbType.VarChar, 25, "Pci_15z"));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Pci_16z", System.Data.SqlDbType.VarChar, 25, "Pci_16z"));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Pci_17z", System.Data.SqlDbType.VarChar, 25, "Pci_17z"));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Part_Descr", System.Data.SqlDbType.VarChar, 31, "Part_Descr"));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Qty_Per_Pack", System.Data.SqlDbType.VarChar, 11, "Qty_Per_Pack"));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Container_Style", System.Data.SqlDbType.VarChar, 21, "Container_Style"));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Sub_Route_No", System.Data.SqlDbType.VarChar, 15, "Sub_Route_No"));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Main_Route_No", System.Data.SqlDbType.VarChar, 15, "Main_Route_No"));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Manifest_No", System.Data.SqlDbType.VarChar, 15, "Manifest_No"));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Ship_Date", System.Data.SqlDbType.DateTime, 8, "Ship_Date"));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Ship_Time", System.Data.SqlDbType.VarChar, 7, "Ship_Time"));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Location_No", System.Data.SqlDbType.VarChar, 15, "Location_No"));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Cell_No", System.Data.SqlDbType.VarChar, 15, "Cell_No"));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Safety_Item", System.Data.SqlDbType.VarChar, 1, "Safety_Item"));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Lot_No", System.Data.SqlDbType.VarChar, 17, "Lot_No"));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Heat_No", System.Data.SqlDbType.VarChar, 17, "Heat_No"));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Plant_Id", System.Data.SqlDbType.VarChar, 5, "Plant_Id"));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Plant_Id_Desc", System.Data.SqlDbType.VarChar, 11, "Plant_Id_Desc"));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Certificate_Status", System.Data.SqlDbType.VarChar, 11, "Certificate_Status"));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Packing_Slip", System.Data.SqlDbType.VarChar, 11, "Packing_Slip"));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Upc_Code", System.Data.SqlDbType.VarChar, 15, "Upc_Code"));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Pull_Signal", System.Data.SqlDbType.VarChar, 11, "Pull_Signal"));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Comcode", System.Data.SqlDbType.VarChar, 21, "Comcode"));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Spec", System.Data.SqlDbType.VarChar, 11, "Spec"));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Count_Ami", System.Data.SqlDbType.SmallInt, 2, "Count_Ami"));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@SID_Num", System.Data.SqlDbType.VarChar, 11, "SID_Num"));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Drop_Zone", System.Data.SqlDbType.VarChar, 11, "Drop_Zone"));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@AR_Num", System.Data.SqlDbType.VarChar, 7, "AR_Num"));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@GBM_Code", System.Data.SqlDbType.VarChar, 9, "GBM_Code"));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Free_Text", System.Data.SqlDbType.VarChar, 21, "Free_Text"));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Mfg_Plant", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Mfg_Plant", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Part_Number", System.Data.SqlDbType.VarChar, 30, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Part_Number", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_AR_Num", System.Data.SqlDbType.VarChar, 7, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "AR_Num", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Beg_Kb_No", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Beg_Kb_No", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Cell_No", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Cell_No", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Certificate_Status", System.Data.SqlDbType.VarChar, 11, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Certificate_Status", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Comcode", System.Data.SqlDbType.VarChar, 21, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Comcode", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Container_Style", System.Data.SqlDbType.VarChar, 21, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Container_Style", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Count_Ami", System.Data.SqlDbType.SmallInt, 2, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Count_Ami", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Delivery_Order_No", System.Data.SqlDbType.VarChar, 11, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Delivery_Order_No", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Delivery_Schedule_No", System.Data.SqlDbType.VarChar, 11, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Delivery_Schedule_No", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Dock_Code", System.Data.SqlDbType.VarChar, 7, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Dock_Code", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Drop_Zone", System.Data.SqlDbType.VarChar, 11, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Drop_Zone", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_End_Kb_No", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "End_Kb_No", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Eng_Change", System.Data.SqlDbType.VarChar, 11, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Eng_Change", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Free_Text", System.Data.SqlDbType.VarChar, 21, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Free_Text", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_GBM_Code", System.Data.SqlDbType.VarChar, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "GBM_Code", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Heat_No", System.Data.SqlDbType.VarChar, 17, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Heat_No", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Line_Feed", System.Data.SqlDbType.VarChar, 11, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Line_Feed", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Line_No", System.Data.SqlDbType.VarChar, 11, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Line_No", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Line_Supply_Location", System.Data.SqlDbType.VarChar, 11, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Line_Supply_Location", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Location_No", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Location_No", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Lot_No", System.Data.SqlDbType.VarChar, 17, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Lot_No", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Main_Route_No", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Main_Route_No", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Manifest_No", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Manifest_No", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Model_Year", System.Data.SqlDbType.VarChar, 5, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Model_Year", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Packing_Slip", System.Data.SqlDbType.VarChar, 11, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Packing_Slip", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Part_Descr", System.Data.SqlDbType.VarChar, 31, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Part_Descr", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Pci_11z", System.Data.SqlDbType.VarChar, 25, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Pci_11z", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Pci_12z", System.Data.SqlDbType.VarChar, 25, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Pci_12z", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Pci_13z", System.Data.SqlDbType.VarChar, 25, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Pci_13z", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Pci_14z", System.Data.SqlDbType.VarChar, 25, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Pci_14z", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Pci_15z", System.Data.SqlDbType.VarChar, 25, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Pci_15z", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Pci_16z", System.Data.SqlDbType.VarChar, 25, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Pci_16z", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Pci_17z", System.Data.SqlDbType.VarChar, 25, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Pci_17z", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Plant_Code", System.Data.SqlDbType.VarChar, 11, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Plant_Code", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Plant_Id", System.Data.SqlDbType.VarChar, 5, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Plant_Id", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Plant_Id_Desc", System.Data.SqlDbType.VarChar, 11, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Plant_Id_Desc", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Po_Line_No", System.Data.SqlDbType.VarChar, 11, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Po_Line_No", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Po_No", System.Data.SqlDbType.VarChar, 21, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Po_No", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Pull_Signal", System.Data.SqlDbType.VarChar, 11, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Pull_Signal", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Qty_Per_Pack", System.Data.SqlDbType.VarChar, 11, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Qty_Per_Pack", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Ref_No", System.Data.SqlDbType.VarChar, 21, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Ref_No", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Release_No", System.Data.SqlDbType.VarChar, 21, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Release_No", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Reserve_Line", System.Data.SqlDbType.VarChar, 11, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Reserve_Line", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Returnable_Cntr", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Returnable_Cntr", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Revision_Level", System.Data.SqlDbType.VarChar, 11, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Revision_Level", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_SID_Num", System.Data.SqlDbType.VarChar, 11, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "SID_Num", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Safety_Item", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Safety_Item", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Ship_Date", System.Data.SqlDbType.DateTime, 8, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Ship_Date", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Ship_Time", System.Data.SqlDbType.VarChar, 7, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Ship_Time", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Spec", System.Data.SqlDbType.VarChar, 11, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Spec", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Storage_Location", System.Data.SqlDbType.VarChar, 11, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Storage_Location", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Sub_Route_No", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Sub_Route_No", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Transport_Route", System.Data.SqlDbType.VarChar, 11, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Transport_Route", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Uom", System.Data.SqlDbType.VarChar, 7, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Uom", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand2.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Upc_Code", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Upc_Code", System.Data.DataRowVersion.Original, null));
            // 
            // dsEdiComm1
            // 
            this.dsEdiComm1.DataSetName = "dsEdiComm";
            this.dsEdiComm1.Locale = new System.Globalization.CultureInfo("en-US");
            ((System.ComponentModel.ISupportInitialize)(this.dsEdiComm1)).EndInit();

        }
        #endregion

        protected void Ship_To_TextChanged(object sender, System.EventArgs e)
        {
            string st = Ship_To.Text.Trim();

            try
            {
                string sht = Vit.GetScalar("select Mfg_Plant from EDI40040 WHERE Mfg_Plant LIKE '" + st.Replace(' ', '%') + "'");
                if (sht != null && sht.Length > 0)   // used for correcting spaces in plant name such as hondas "HMA1 01"
                    st = sht;

                ClearForm();

                Ship_To.Text = st;
                if (st.Length > 0)
                {
                    BindHeader(st);
                    BindDetail(st);

                    Supplier_Code.Focus();
                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        private void ClearForm()
        {
            Vit.changeTextBoxes(tblMain, "Clear");
            DetailTable = null;
            dgDetail.CurrentPageIndex = 0;
            dgDetail.DataBind();
        }

        private void BindHeader(string st)
        {
            DataTable dt = new DataTable();
            this.daEDI40040.SelectCommand.Parameters["@Mfg_Plant"].Value = st;
            this.daEDI40040.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                this.Supplier_Code.Text = Vit.GetFieldValue(dr, "Supplier_Code");
                this.Int_Consignee.Text = Vit.GetFieldValue(dr, "Int_Consignee");
            }
        }
        private void BindDetail(string st)
        {
            DataTable dt = new DataTable();
            this.daEDI40050.SelectCommand.Parameters["@Mfg_Plant"].Value = st;
            this.daEDI40050.Fill(dt);
            this.DetailTable = dt;
            BindDataGrid();
        }
        private void BindDataGrid()
        {
            dgDetail.DataSource = this.DetailTable;
            dgDetail.DataBind();
        }


        private void dgDetail_ItemCreated(object sender, System.Web.UI.WebControls.DataGridItemEventArgs e)
        {
            DataGridItem item = e.Item;
            ListItemType type = (ListItemType)item.ItemType;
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
        private void btnNew_Click(object sender, System.EventArgs e)
        {
            SaveDetailChanges();
            AddDataGridRow();
            dgDetail.CurrentPageIndex = GetLastPageIndex();
            BindDataGrid();
        }
        private void btnCheckDelete_Click(object sender, System.EventArgs e)
        {
            try
            {
                SaveDetailChanges();
                DataTable dt = DetailTable;
                bool delFlag = false;
                int getItemIndex = -1;
                foreach (DataGridItem dgItem in dgDetail.Items)
                {
                    ListItemType itemType = dgItem.ItemType;
                    if (itemType.Equals(ListItemType.Item) || itemType.Equals(ListItemType.AlternatingItem))
                    {
                        CheckBox cb = (CheckBox)dgItem.Cells[0].FindControl("CheckDelete");
                        if (cb.Checked)
                        {
                            if (delFlag)
                                getItemIndex = dgItem.ItemIndex - 1;
                            else
                                getItemIndex = dgItem.ItemIndex;

                            DataRow dr = dt.Rows[getItemIndex + dgDetail.CurrentPageIndex * dgDetail.PageSize];
                            dt.Rows.Remove(dr);
                            delFlag = true;
                        }
                    }
                }
                if (delFlag)
                {
                    DetailTable = dt;
                    int lastPageIndex = GetLastPageIndex();
                    if (dgDetail.CurrentPageIndex > lastPageIndex)
                    {
                        if (lastPageIndex == -1)
                            dgDetail.CurrentPageIndex = 0;
                        else
                            dgDetail.CurrentPageIndex = lastPageIndex;
                    }
                }
                BindDataGrid();
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }
        private void dgDetail_PageIndexChanged(object source, System.Web.UI.WebControls.DataGridPageChangedEventArgs e)
        {
            SaveDetailChanges();
            dgDetail.CurrentPageIndex = e.NewPageIndex;
            BindDataGrid();
        }
        private void SaveDetailChanges()
        {
            DataTable dt = DetailTable;
            RemoveNulls(dt);                    // sam added 8/03/2009 to remove nulls from dtl file 

            try
            {
                foreach (DataGridItem dgItem in dgDetail.Items)
                {
                    ListItemType itemType = dgItem.ItemType;
                    if (itemType.Equals(ListItemType.Item) || itemType.Equals(ListItemType.AlternatingItem))
                    {
                        DataRow dr = dt.Rows[dgItem.ItemIndex + dgDetail.CurrentPageIndex * dgDetail.PageSize];
                        dr["Part_Number"] = GetControlStr(dgItem, 1, "Part_Number");
                        dr["Line_No"] = GetControlStr(dgItem, 2, "Line_No");
                        dr["Po_No"] = GetControlStr(dgItem, 3, "Po_No");
                        dr["Eng_Change"] = GetControlStr(dgItem, 4, "Eng_Change");
                        dr["Uom"] = GetControlStr(dgItem, 5, "Uom");
                        dr["Dock_Code"] = GetControlStr(dgItem, 6, "Dock_Code");
                        dr["Line_Feed"] = GetControlStr(dgItem, 7, "Line_Feed");
                        dr["Reserve_Line"] = GetControlStr(dgItem, 8, "Reserve_Line");
                        dr["Plant_Code"] = GetControlStr(dgItem, 9, "Plant_Code");
                        dr["Delivery_Order_No"] = GetControlStr(dgItem, 10, "Delivery_Order_No");
                        dr["Storage_Location"] = GetControlStr(dgItem, 11, "Storage_Location");
                        dr["Pci_11z"] = GetControlStr(dgItem, 11, "Storage_Location");  // sam 5/10/2010 
                        dr["Line_Supply_Location"] = GetControlStr(dgItem, 12, "Line_Supply_Location");
                        dr["Returnable_Cntr"] = GetControlStr(dgItem, 13, "Returnable_Cntr");
                    }
                }
                AcceptChanges(dt);
                DetailTable = dt;
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }


        private void RemoveNulls(DataTable dt)
        {
            foreach (DataRow dr in dt.Rows)
            {
                foreach (DataColumn dc in dt.Columns)
                {
                    if (dc.ColumnName != "DEX_ROW_ID")
                    {

                        if (Convert.IsDBNull(dr[dc]) || dr[dc] == null ||
                            dr[dc].ToString().Trim().Length == 0)
                        {
                            if (dc.DataType == typeof(string))
                                dr[dc] = " ";
                            else if (dc.DataType == typeof(DateTime))
                                dr[dc] = new DateTime(1900, 1, 1);
                            else if (dc.DataType == typeof(int) ||
                                dc.DataType == typeof(short) ||
                                dc.DataType == typeof(long) ||
                                dc.DataType == typeof(float) ||
                                dc.DataType == typeof(double) ||
                                dc.DataType == typeof(decimal))
                                dr[dc] = 0;
                            else
                            {
                                Type t = dc.DataType;
                            }
                        }
                    }
                }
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
            else if (c.GetType().Equals(typeof(CheckBox)))
                o = (((CheckBox)c).Checked) ? "Y" : "N";
            return o;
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
        private void AddDataGridRow()
        {
            DataTable dt = DetailTable;
            if (dt != null)
            {
                DataRow dr = dt.NewRow();
                dt.Rows.Add(dr);
                DetailTable = dt;
            }
        }
        private int GetLastPageIndex()
        {
            int rowCount = DetailTable.Rows.Count;
            int pageSize = dgDetail.PageSize;
            int lastPageIndex = rowCount / pageSize;
            if (rowCount % pageSize == 0)
                lastPageIndex--;
            return lastPageIndex;
        }

        private void btnClear_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            ClearForm();
        }

        private void btnSave_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            try
            {
                SaveDetailChanges();
                if (Page.IsValid)
                {
                    if (SaveHeader())
                        SaveDetail();
                    ClearForm();
                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        private void btnDelete_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            string st = Ship_To.Text;
            if (st.Length > 0)
            {
                try
                {
                    ClearForm();
                    DeleteDetail(st);
                    DeleteHeader(st);
                }
                catch (Exception ex)
                {
                    ObjMasterClass.WriteLogToFile(ex);
                }
            }
        }

        private void DeleteHeader(string st)
        {
            string sql = "DELETE FROM EDI40040 WHERE Mfg_Plant = '" + st + "'";
            Vit.UpdateDB(sql);
        }

        private void DeleteDetail(string st)
        {
            string sql = "DELETE FROM EDI40050 WHERE Mfg_Plant = '" + st + "'";
            Vit.UpdateDB(sql);
        }

        private bool SaveHeader()
        {
            bool status = false;
            try
            {
                string st = Ship_To.Text.Trim();
                DataTable dt = new DataTable();
                this.daEDI40040.SelectCommand.Parameters["@Mfg_Plant"].Value = st;
                this.daEDI40040.Fill(dt);

                if (dt.Rows.Count == 0)
                {
                    DataRow row = dt.NewRow();
                    row["Mfg_Plant"] = st;
                    dt.Rows.Add(row);
                }

                DataRow dr = dt.Rows[0];
                dr["Supplier_Code"] = Supplier_Code.Text.Trim();
                dr["Int_Consignee"] = Int_Consignee.Text.Trim();

                if (daEDI40040.Update(dt) > 0)
                    status = true;
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
            return status;
        }



        private void SaveDetail()
        {
            string st = Ship_To.Text.Trim();

            DataTable dt = new DataTable();
            daEDI40050.SelectCommand.Parameters["@Mfg_Plant"].Value = st;
            daEDI40050.Fill(dt);

            DataTable dtlTable = DetailTable;
            for (int i = 0; i < dtlTable.Rows.Count; i++)
            {
                DataRow dtlRow = dtlTable.Rows[i];
                string pn = Vit.GetFieldValue(dtlRow, "Part_Number");
                if (pn.Length > 0)
                {
                    DataRow[] rows = dt.Select("Part_Number = '" + pn + "'");
                    if (rows.Length > 0)
                    {
                        DataRow dr = rows[0];
                        for (int j = 2; j < dtlTable.Columns.Count; j++)
                            dr[j] = dtlRow[j];
                    }
                    else
                    {
                        DataRow dr = dt.NewRow();
                        dr[0] = st;
                        for (int j = 1; j < dtlTable.Columns.Count; j++)
                            dr[j] = dtlRow[j];
                        dt.Rows.Add(dr);
                    }
                }
            }

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                if (dt.Rows[i].RowState == DataRowState.Unchanged)
                {
                    dt.Rows[i].Delete();
                    i--;
                }
            }

            try
            {
                daEDI40050.Update(dt);
            }
            catch (Exception ex)
            {
                string m = ex.Message;
                ObjMasterClass.WriteLogToFile(ex);
            }
        }
    }
}
