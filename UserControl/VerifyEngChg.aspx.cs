using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Web.SessionState;
using System.Globalization;
using System.ComponentModel;
using FrontOffice.Components;


namespace FrontOffice.UserControl
{


    public partial class VerifyEngChg : System.Web.UI.Page
    {

        protected DataTable hdrTable;
        protected DataTable dtlTable;

        protected System.Data.SqlClient.SqlConnection conn;
        protected System.Data.SqlClient.SqlDataAdapter daEDI10010;
        protected System.Data.SqlClient.SqlDataAdapter daEDI10005;
        protected System.Data.SqlClient.SqlDataAdapter daEDI10006;
        protected System.Data.SqlClient.SqlDataAdapter daEDI10011;

        protected System.Data.SqlClient.SqlDataAdapter daOSI40070;        // (BRFL1) Eng. Change File

        SqlCommandBuilder cmdBuilder;                 // sam


//--------------------------------------------------------------------------------

        private string ShipperNum;
        //{
        //    get { return lblShipperNum.Text; }
        //    set
        //    {
        //        if (value != null)
        //            lblShipperNum.Text = value.Trim();
        //        else
        //            lblShipperNum.Text = "";
        //    }
        //}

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
            get { return (HdrName == "EDI10005") ? "EDI10010" : "EDI10011"; }
        }

        private string ShipTo
        {
            get
            {
                object o = ViewState["_ShipTo"];
                return (o != null) ? o.ToString().Trim() : "";
            }
            set
            {
                if (value != null)
                    ViewState["_ShipTo"] = value.Trim();
                else
                    ViewState["_ShipTo"] = "";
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

        
//--------------------------------------- PAGE LOAD -------------------------------------------------

        protected void Page_Load(object sender, EventArgs e)
        {
          
            if (!IsPostBack)                         // first time IsPostBack = false
            {
                ShipperNum = Request.QueryString["Sn"];


                HdrName   = GetHdrName();
                ShipTo    = GetShipTo();
                MfgSource = GetMfgSource();
                MfgPlant  = GetMfgPlant();
                PlantCd   = GetPlantCd();           // sam new 4/8/2011
                AsnSupplier = GetAsnSupplier();     // sam new 4/8/2011
                TpId        = GetTpId();


                DataTable dtHdr = new DataTable(HdrName);
                ShipperData.Tables.Add(dtHdr);
                DataTable dtDtl = new DataTable(DtlName);
                ShipperData.Tables.Add(dtDtl);

                txtShipTo.Text = ShipTo;
                
                ReadShipper();
             // ReadEngChgFile();
                
                BuildDetail();

                MarkInvalidFields();
            }
           
        }

                       
       
//==================================================================================================


        private void ReadShipper()
		{

            conn = new System.Data.SqlClient.SqlConnection();
            conn.ConnectionString = System.Configuration.ConfigurationSettings.AppSettings["cn.ConnectionString"];
                        
            if(HdrName == "EDI10005")
			{
                                
                //daEDI10005 = new SqlDataAdapter("Select * from EDI10005 where Shipper_Num = '" + ShipperNum + "'", conn);           
                //cmdBuilder = new SqlCommandBuilder(daEDI10005);
                //daEDI10005.Fill(ShipperData, HdrName);  
                                
                //daEDI10010 = new SqlDataAdapter("Select * from EDI10010 where Shipper_Num = '" + ShipperNum + "'", conn);

                String sql1 = "SELECT EDI10010.Shipper_Num, EDI10010.Line_Num, EDI10010.Part_Number, EDI10010.Qty_Shipped, EDI10010.Valid_Part_Number, EDI10010.Valid_Qty_Shipped, EDI10010.Eng_Change, OSI40070.Eng_Change AS New_Eng_Chg " +
                              "FROM EDI10010 INNER JOIN EDI10005 ON EDI10010.Shipper_Num = EDI10005.Shipper_Num LEFT OUTER JOIN " +
                              "OSI40070 ON EDI10005.Ship_To = OSI40070.Mfg_Plant AND EDI10010.Part_Number = OSI40070.Part_Number " +
                // sam rem    "WHERE     (EDI10010.Shipper_Num = " + ShipperNum + " AND (EDI10010.Eng_Change != OSI40070.Eng_Change OR (EDI10010.Eng_Change IS NULL AND OSI40070.Eng_Change IS NOT NULL)) OR (EDI10010.Valid_Part_Number = 'N' OR EDI10010.Valid_Qty_Shipped = 'N') ) " +
                // 3/23/2011
                              "WHERE     ((EDI10010.Shipper_Num = " + ShipperNum + " AND (EDI10010.Eng_Change != OSI40070.Eng_Change OR (EDI10010.Eng_Change IS NULL AND OSI40070.Eng_Change IS NOT NULL))) OR (EDI10010.Shipper_Num = " + ShipperNum + " AND (EDI10010.Valid_Part_Number = 'N' OR EDI10010.Valid_Qty_Shipped = 'N'))) " +
                              "GROUP BY EDI10010.Shipper_Num, EDI10010.Line_Num, EDI10010.Part_Number, EDI10010.Qty_Shipped, EDI10010.Valid_Part_Number, EDI10010.Valid_Qty_Shipped, EDI10010.Eng_Change, OSI40070.Eng_Change";

                daEDI10010 = new SqlDataAdapter(sql1, conn);
                cmdBuilder = new SqlCommandBuilder(daEDI10010);
                daEDI10010.Fill(ShipperData, DtlName);  
                              
			}
			else
			{
                //daEDI10006 = new SqlDataAdapter("Select * from EDI10006 where Shipper_Num = '" + ShipperNum + "'", conn);            
                //cmdBuilder = new SqlCommandBuilder(daEDI10006);
                //daEDI10006.Fill(ShipperData, HdrName);  

                // daEDI10011 = new SqlDataAdapter("Select * from EDI10011 where Shipper_Num = '" + ShipperNum + "'", conn);

                String sql2 = "SELECT EDI10011.Shipper_Num, EDI10011.Line_Num, EDI10011.Part_Number, EDI10011.Qty_Shipped, EDI10011.Valid_Part_Number, EDI10011.Valid_Qty_Shipped, EDI10011.Eng_Change, OSI40070.Eng_Change AS New_Eng_Chg " +
                              "FROM EDI10011 INNER JOIN EDI10006 ON EDI10011.Shipper_Num = EDI10006.Shipper_Num LEFT OUTER JOIN " +
                              "OSI40070 ON EDI10006.Ship_To = OSI40070.Mfg_Plant AND EDI10011.Part_Number = OSI40070.Part_Number " +
                // sam rem    "WHERE     (EDI10011.Shipper_Num = " + ShipperNum + " AND (EDI10011.Eng_Change != OSI40070.Eng_Change OR (EDI10011.Eng_Change IS NULL AND OSI40070.Eng_Change IS NOT NULL)) OR (EDI10011.Valid_Part_Number = 'N' OR EDI10011.Valid_Qty_Shipped = 'N') ) " +
                // 3/23/2011
                              "WHERE     ((EDI10011.Shipper_Num = " + ShipperNum + " AND (EDI10011.Eng_Change != OSI40070.Eng_Change OR (EDI10011.Eng_Change IS NULL AND OSI40070.Eng_Change IS NOT NULL))) OR (EDI10011.Shipper_Num = " + ShipperNum + " AND (EDI10011.Valid_Part_Number = 'N' OR EDI10011.Valid_Qty_Shipped = 'N'))) " +
                              "GROUP BY EDI10011.Shipper_Num, EDI10011.Line_Num, EDI10011.Part_Number, EDI10011.Qty_Shipped, EDI10011.Valid_Part_Number, EDI10011.Valid_Qty_Shipped, EDI10011.Eng_Change, OSI40070.Eng_Change";

                daEDI10011 = new SqlDataAdapter(sql2, conn);        
                cmdBuilder = new SqlCommandBuilder(daEDI10011);
                daEDI10011.Fill(ShipperData, DtlName);  

			}


            // sam made mod below on 4/8/2011 to check EDI850HD file also.

            DataTable dts = Vit.GetDataRecords("SELECT * FROM EDI40040 WHERE Mfg_Plant = '" + ShipTo + "'");
            if (dts.Rows.Count > 0)
                lblValidShipTo.Visible = false;         // dont display error message if record exists
            else
            {
                DataTable dtp = Vit.GetDataRecords("SELECT * FROM EDI850HD WHERE Ship_To = '" + ShipTo + "'");
                if (dtp.Rows.Count > 0)
                    lblValidShipTo.Visible = false;     // hide error msg if ship to found     
                else
                    lblValidShipTo.Visible = true;      // display error msg if no valid ship to
            }
		}

//--------------------------------------------------------------------------------------------------

        //private void ReadEngChgFile()
        //{
        //    string dtlFile = "";
        //    if (HdrName == "EDI10005")
        //        dtlFile = "EDI10010";
        //    else
        //        dtlFile = "EDI10011";

        //    DataTable dt = Vit.GetDataRecords("SELECT * FROM " + dtlFile + " WHERE Shipper_Num = '" + ShipperNum + "'");
        //    if (dt.Rows.Count > 0)
        //    {
        //        foreach (DataRow dr in dt.Rows)
        //        {
        //            string partN = Vit.GetFieldValue(dr, "Part_Number");
                    
        //            daOSI40070 = new SqlDataAdapter("Select * from OSI40070 where Mfg_Plant = '" + MfgPlant + "' AND Part_Number = '" + partN + "'", conn);
        //            cmdBuilder = new SqlCommandBuilder(daOSI40070);
        //            daOSI40070.Fill(ShipperData, dtlFile);

        //        }
        //    }
            
        //}

        
//---------------------------------------------------------------------------------------------------

        private void BuildDetail()
        {
            GridView1.DataSource = ShipperData;
            GridView1.DataMember = DtlName;

            if (ShipperData.Tables.Contains("EDI10010"))
            {
                if (!ShipperData.Tables["EDI10010"].Columns.Contains("New_Dc_Part_Level"))
                {
                    ShipperData.Tables["EDI10010"].Columns.Add("New_Dc_Part_Level");
                    ShipperData.Tables["EDI10010"].Columns.Add("chbAccept");
                }
            }
            else
            {
                if (!ShipperData.Tables["EDI10011"].Columns.Contains("New_Dc_Part_Level"))
                {
                    ShipperData.Tables["EDI10011"].Columns.Add("New_Dc_Part_Level");
                    ShipperData.Tables["EDI10011"].Columns.Add("chbAccept");
                }
            }

            GridView1.DataBind();
        }

//-----------------------------------------------------------------------------------------------

        private void MarkInvalidFields()
        {
            string partn = "";
            string qtysh = "";

            if (GridView1.Columns.Count > 3)
            {
                foreach (GridViewRow gvRow in GridView1.Rows)
                {                        
                    if (gvRow.RowType.Equals(DataControlRowType.DataRow))
                    {
                        string vpart = ((TextBox)gvRow.FindControl("txtValidPart")).Text.Trim();
                        string vqty  = ((TextBox)gvRow.FindControl("txtValidQty")).Text.Trim();
                        string EngCh = ((TextBox)gvRow.FindControl("Eng_Change")).Text.Trim();
                        string newEc = ((TextBox)gvRow.FindControl("New_Dc_Part_Level")).Text.Trim();


                        if (vpart == "N")
                        {
                            ((TextBox)gvRow.FindControl("Part_Number")).ForeColor = Color.Red;
                            ((TextBox)gvRow.FindControl("Part_Number")).ToolTip = "Part Doesn't Match Ordering Document";
                        }

                        if (vqty == "N")
                        {
                            ((TextBox)gvRow.FindControl("txtQuantity")).ForeColor = Color.Red;
                            ((TextBox)gvRow.FindControl("txtQuantity")).ToolTip = "Quantity Mismatch";
                        }

                        if (EngCh != newEc)
                        {
                            ((TextBox)gvRow.FindControl("Eng_Change")).ForeColor = Color.Red;
                            ((TextBox)gvRow.FindControl("Eng_Change")).ToolTip = "Check Box to Accept New DC";

                        }
                        else
                            ((CheckBox)gvRow.FindControl("chbAccept")).Enabled = false;
                        
                    }
                }
            }
        }
        

//----------------------------------------------------------------------------------------------------

        private string GetHdrName()
        {
            string sql = @"SELECT Shipper_Num FROM EDI10005 WHERE Shipper_Num = " + ShipperNum;
            string sn = Vit.GetScalar(sql);
            return (sn != null) ? "EDI10005" : "EDI10006";
        }

        private string GetShipTo()
        {
            string sql = @"SELECT Ship_To FROM " + HdrName + " WHERE Shipper_Num = " + ShipperNum;
            string st = Vit.GetScalar(sql);
            return (st != null) ? st : "";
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

        private string GetPlantCd()                     // sam new 4/8/2011
        {
            string sql = @"SELECT Plant_Code FROM " + HdrName + " WHERE Shipper_Num = " + ShipperNum;
            string pc = Vit.GetScalar(sql);
            return (pc != null) ? pc : "";

        }

        private string GetAsnSupplier()                     // sam new 4/8/2011
        {
            string sql = @"SELECT Asn_Supplier FROM " + HdrName + " WHERE Shipper_Num = " + ShipperNum;
            string asu = Vit.GetScalar(sql);
            return (asu != null) ? asu : "";

        }

        private string GetTpId()            // SAM - CHANGED BELOW 4/8/2011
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

//------------------------------------------------------------------------------------------------------
      
        protected void btnCancel_Click(object sender, ImageClickEventArgs e)
        {
            Response.Write("<script language='javascript'>window.close()</script>"); 
        }

        

        protected void btnSave_Click(object sender, ImageClickEventArgs e)
        {
            ShipperNum = Request.QueryString["Sn"];

			SaveChangesDtl();

            //DataSet ds = ShipperData;
            //if(HdrName == "EDI10005")
            //{
                              
            //    UpdateTable(daEDI10005, ds.Tables[HdrName]);
            //}
            //else
            //{
            //    UpdateTable(daEDI10006, ds.Tables[HdrName]);
            //}
			
            //if(DtlName == "EDI10010")
            //{
            //    UpdateTable(daEDI10010, ds.Tables[DtlName]);
            //}
            //else
            //{
            //    UpdateTable(daEDI10011, ds.Tables[DtlName]);
            //}
		
            // BuildDetail();
			Response.Write("<script language='javascript'>window.close()</script>"); 

		}

//----------------------------------------------------------------------------------------------
        	

        private void SaveChangesDtl()
        {
            if (GridView1.Columns.Count > 3)
            {
                foreach (GridViewRow gvRow in GridView1.Rows)
                {
                    
                    if (gvRow.RowType.Equals(DataControlRowType.DataRow))
                    {
                        if (((CheckBox)gvRow.FindControl("chbAccept")).Checked)
                        {

                            string partn = ((TextBox)gvRow.FindControl("Part_Number")).Text.Trim();
                            string sql = "UPDATE  EDI10010 " + 
                                         "SET     Eng_Change = OSI40070.Eng_Change " +
                                         "FROM    EDI10010 INNER JOIN EDI10005 ON " + 
                                         "        EDI10010.Shipper_Num = EDI10005.Shipper_Num LEFT OUTER JOIN OSI40070 ON " + 
                                         "        EDI10005.Ship_To = OSI40070.Mfg_Plant AND EDI10010.Part_Number = OSI40070.Part_Number " +
                                         "WHERE  (EDI10010.Shipper_Num = '" + ShipperNum + "' AND EDI10010.Part_Number = '" + partn + "')";

                            Vit.UpdateDB(sql);
            
                            string newEngCh = ((TextBox)gvRow.FindControl("New_Dc_Part_Level")).Text.Trim();
                            string sql50 = "UPDATE EDI40050 " +
                                           "SET Eng_Change = '" + newEngCh + "'" +
                                           " WHERE (EDI40050.Mfg_Plant = '" + MfgPlant + "' AND EDI40050.Part_Number = '" + partn + "')";

                            Vit.UpdateDB(sql50);
                       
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
                o = ((DropDownList)c).SelectedItem.Value.Trim();
            else if (c.GetType().Equals(typeof(CheckBox)))
                o = (((CheckBox)c).Checked) ? "Y" : "N";
            return o;
        }


//===============================================================================================

        private void UpdateTable(SqlDataAdapter da, DataTable dt)
        {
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

        private void AcceptChanges(DataTable dt)
        {
            if (dt.HasErrors)
            {
                foreach (DataRow errRow in dt.GetErrors())
                    errRow.RejectChanges();
            }
            dt.AcceptChanges();
        }



//------------------------------------------- E N D -------------------------------------------------              

        
        
}

}

