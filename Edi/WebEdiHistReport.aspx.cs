using System;
using System.Xml;
using System.Xml.Schema;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.IO;
using FrontOffice.Components;
using FrontOffice.Edi.Components;
using FrontOffice.Edi.Reports;
using System.Net;

namespace FrontOffice.Edi
{
    public partial class WebEdiHistReport : System.Web.UI.Page
    {
        MasterClass ObjMasterClass = new MasterClass();

        protected string schemaNS = "http://www.w3.org/2001/XMLSchema";
        protected DataTable fieldsTable;
        protected bool printView = false;
        protected DataTable ediTable;

        protected ArrayList selFileId;

        string trans = "";
        int lineCnt = 0;            // sam 11/5/15 to LIN counter to add page break after every part for GM DLFR

        protected void Page_Load(object sender, System.EventArgs e)
        {
            //  txtFromDate.Attributes.Add("onBlur", "onBlurDate(this,false)");


            if (!IsPostBack)
            {
                SetFocus("TpId");
                TransSet.Visible = false;           // hide text box
                btnDisplay.Visible = false;

                selFileId = new ArrayList();
                BindTpId();

            }
            else
            {
                btnDisplay.Visible = false;
                selFileId = new ArrayList();
            }
        }

        //******************************************************************************************

        private void BindTpId()
        {
            try
            {
                string SQL1 = @"SELECT DISTINCT Tp_Id FROM EDI10000 ORDER BY Tp_Id";
                TpId.DataSource = Vit.getArrayList(SQL1, "-Select One-");
                TpId.DataBind();
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile("Document Manager > WebEdiHistReport > BindTpId error :" + ex.ToString());
            }
            // SetFocus("txtFromDate");
        }

        protected void TpId_SelectedIndexChanged(object sender, System.EventArgs e)
        {
            SetFocus("txtFromDate");
        }

        private void SetFocus(string field)
        {
            if (!IsStartupScriptRegistered("Focus"))
                RegisterStartupScript("Focus", Vit.SetFocusSelect(field));
        }


        #region Web Form Designer generated code
        override protected void OnInit(EventArgs e)
        {
            //
            // CODEGEN: This call is required by the ASP.NET Web Form Designer.
            //
            InitializeComponent();
            base.OnInit(e);
        }

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>

        private void InitializeComponent()
        {

        }

        #endregion

        //**************************************************************************************

        private void ProceedProcess(int iMinLimit, int iMaxLimit)
        {
            TransSet.Visible = false;
            btnDisplay.Visible = false;

            try
            {
                DateTime fromDt = Convert.ToDateTime(txtFromDate.Text);
                DateTime toDt = Convert.ToDateTime(txtToDate.Text);
                string tp = TpId.SelectedItem.Text.Trim();

                // string sql = "SELECT File_Id AS 'FILE ID', Tp_Id AS 'TP ID', File_Name AS 'FILE NAME', File_Size AS 'SIZE', Rec_Date AS 'RECEIVE DATE', Update_Flag AS 'UPDATE FLAG' FROM EDI10000 WHERE Tp_Id = '" + tp + "' and CONVERT(varchar(10),Rec_Date, 101) >= '" + fromDt.ToString("MM/dd/yyyy") + "' and CONVERT(varchar(10),Rec_Date, 101) <= '" + toDt.ToString("MM/dd/yyyy") + "'";
                string sql = "SELECT * FROM(SELECT File_Id AS 'FILE ID', Tp_Id AS 'TP ID', File_Name AS 'FILE NAME', File_Size AS 'SIZE', Rec_Date AS 'RECEIVE DATE', Update_Flag AS 'UPDATE FLAG',ROW_NUMBER() OVER (ORDER BY Rec_Date) AS Row_Num,COUNT(*) OVER (PARTITION BY 1) AS RowsCnt FROM EDI10000 WHERE Tp_Id = '" + tp + "' and CONVERT(varchar(10),Rec_Date, 102) >= CONVERT(DATETIME, '" + fromDt.ToString("yyyy-MM-dd") + "', 102) and CONVERT(varchar(10), Rec_Date, 102) <= CONVERT(DATETIME, '" + toDt.ToString("yyyy-MM-dd") + "', 102)) AS TempTable WHERE TempTable.Row_Num BETWEEN " + iMinLimit + " AND " + iMaxLimit;

                ediTable = Vit.GetDataRecords(sql);

                ViewState["DataTable"] = ediTable;

                int RowsCnt = Convert.ToInt32(ediTable.Rows[0]["RowsCnt"]);

                if (iMaxLimit >= RowsCnt)
                    btnTopNext.Visible = btnNext.Visible = false;
                else
                    btnTopNext.Visible = btnNext.Visible = true;

                ediTable.Columns.Remove("RowsCnt");
                ediTable.Columns.Remove("Row_Num");

                if (Convert.ToInt32(Session["PageId"]) > 1)
                    btnPrevious.Visible = btnTopPrev.Visible = true;
                else
                    btnPrevious.Visible = btnTopPrev.Visible = false;

                GridView1.DataSource = ediTable;           // Vit.GetDataRecords(sql);
                GridView1.DataBind();
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile("Document Manager > WebEdiHistReport > ProceedProcess error :" + ex.ToString());
            }
        }

        protected void btnProcess_Click(object sender, System.EventArgs e)
        {
            if (Page.IsValid)
            {
                ProceedProcess(1, 50);
                Session["PageId"] = 1;

            }
        }


        //===================================== DISPLAY REPORT ========================================

        private void CreateReport()
        {
            try
            {
                string tp = TpId.SelectedItem.Text.Trim();

                trans = TransSet.SelectedItem.Text.Trim();

                lblRptHdr.Text = tp + " " + trans + " EDI HISTORY";

                fieldsTable = GetFieldsTable(trans);
                DataSet ds = GetDataSet(tp, trans);

                switch (trans)
                {
                    case "810":
                        PrintHdrDtl(ds, "ST", "IT1");
                        break;
                    case "820":
                        PrintHdrDtl2(ds, "ST", "ADX", "RMR");
                        break;
                    case "824":
                        PrintHdrDtlSub(ds, "ST", "OTI", "TED"); //
                        break;
                    case "830":
                        PrintHdrDtlSub(ds, "ST", "LIN", "FST");
                        string ctrl830 = IsComments864(ds, "ST");
                        if (ctrl830 != null)
                        {
                            ds = GetDataSet(tp, "864");
                            if (ctrl830 == GetSeq864(ds, "MIT"))
                            {
                                fieldsTable = GetFieldsTable("864");
                                goto case "864";
                            }
                        }
                        break;
                    case "832":
                        PrintHdrDtl(ds, "ST", "LIN");
                        break;
                    case "846":
                        PrintHdrDtl(ds, "ST", "LIN");
                        break;
                    case "850":
                        PrintHdrDtl(ds, "ST", "PO1");
                        string ctrl850 = IsComments864(ds, "ST");
                        if (ctrl850 != null)
                        {
                            ds = GetDataSet(tp, "864");
                            if (ctrl850 == GetSeq864(ds, "MIT"))
                            {
                                fieldsTable = GetFieldsTable("864");
                                goto case "864";
                            }
                        }
                        break;
                    case "853":
                        PrintHdrDtl(ds, "ST", "TD5");
                        break;
                    case "856":
                        PrintHdrDtl(ds, "ST", "LIN");
                        break;
                    case "860":
                        PrintHdrDtl(ds, "ST", "POC");
                        break;
                    case "861":
                        PrintHdrDtl(ds, "ST", "RCD");
                        break;
                    case "862":
                        goto case "830";
                    case "864":
                        PrintHdrDtlSub(ds, "ST", "MIT", "MSG");    //
                        break;
                    case "997":
                        PrintHdrDtl(ds, "ST", "AK2");
                        break;
                    case "DLFR":
                        PrintHdrDtlSub(ds, "UNH", "LIN", "SCC");   //
                        break;
                    case "DLJT":
                        // PrintHdrDtlSub(ds, "UNH", "SEQ", "LIN");   //  sam - was this..
                        PrintHdrDtlSub(ds, "UNH", "SEQ", "QTY");   //  sam - changed to this..5/3/2012
                        break;
                    case "DSAD":
                        PrintHdrDtl(ds, "UNH", "CPS");
                        break;
                    case "GNRL":
                        PrintHdrDtl(ds, "UNH", "FTX");
                        break;
                    case "CNTL":
                        PrintHdr(ds, "UNH");//997
                        break;
                    case "APRK":
                        goto case "CNTL";//824
                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile("Document Manager > WebEdiHistReport > CreateReport error :" + ex.ToString());
            }
        }

        //*************************************************************************************

        private DataSet GetDataSet(string tp, string ts)
        {
            string sql = "select * from EDI10003 WHERE Tp_Id = '" + tp + "' and Trans_Set_Id = '" + ts + "'";
            CreateFileFromImage file = new CreateFileFromImage(sql, "File_Name", "File_Size", "File_Data", Server.MapPath(Request.ApplicationPath), "_Rpt.xml");

            DataSet ds = new DataSet();
            if (file.Path != null)
            {
                ds.ReadXml(file.Path);

                if (File.Exists(file.Path))
                    File.Delete(file.Path);
            }
            return ds;
        }

        private string IsComments864(DataSet ds, string tname)
        {
            DataTable dt = ds.Tables[tname];
            string ctrlNo = null;
            bool isComm = false;
            if (dt != null && dt.Rows.Count > 0)
            {
                foreach (DataColumn dc in dt.Columns)
                {
                    if (dc.ColumnName.ToUpper().Contains("CONTROL_NO"))
                    {
                        foreach (DataRow dr in dt.Rows)
                        {
                            //ctrlNo = (string)dt.Rows[0][dc];
                            ctrlNo = (string)dr[dc];
                            if (ctrlNo != null)
                                ctrlNo = ctrlNo.Trim();
                        }
                    }
                    else if (dc.ColumnName.ToUpper().Contains("COMM"))
                    {
                        foreach (DataRow dr in dt.Rows)
                        {
                            Object o = dr[dc];
                            //Object o = dt.Rows[0][dc];
                            if (o != null && o.ToString().IndexOf("864") >= 0)
                                isComm = true;
                        }
                    }
                }
            }
            return (isComm) ? ctrlNo : null;
        }

        private string GetSeq864(DataSet ds, string tname)
        {
            DataTable dt = ds.Tables[tname];
            if (dt != null && dt.Rows.Count > 0)
            {
                foreach (DataColumn dc in dt.Columns)
                {
                    if (dc.ColumnName.ToUpper().Contains("SEQUENCE_NO") ||
                        dc.ColumnName.ToUpper().Contains("CONTROL_NO"))
                    {
                        string seq = (string)dt.Rows[0][dc];
                        return (seq != null) ? seq.Trim() : null;
                    }
                }
            }
            return null;
        }

        private void PrintHdr(DataSet ds, string hdr)
        {
            PrintAllTables(ds, hdr, "HDR", string.Empty);
        }


        private void PrintHdrDtl(DataSet ds, string hdr, string dtl)
        {
            try
            {
                if (ds.Tables[hdr].Columns.Contains(hdr + "_Id"))           // sam added line 12/8/2011
                {

                    foreach (DataRow dr in ds.Tables[hdr].Rows)
                    {
                        string filter = string.Format(hdr + "_Id = {0}", dr[hdr + "_Id"]);
                        PrintAllTables(ds, hdr, "HDR", filter);
                        PrintAllTables(ds, dtl, "DTL", filter);
                    }
                }
                else
                    PrintHdr(ds, hdr);
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile("Document Manager > WebEdiHistReport > PrintHdrDtl error :" + ex.ToString());
            }
        }


        private void PrintHdrDtl2(DataSet ds, string hdr, string dtl1, string dtl2)
        {
            try
            {
                foreach (DataRow dr in ds.Tables[hdr].Rows)
                {
                    string filter = string.Format(hdr + "_Id = {0}", dr[hdr + "_Id"]);
                    PrintAllTables(ds, hdr, "HDR", filter);
                    PrintAllTables(ds, dtl1, "DTL", filter);
                    PrintAllTables(ds, dtl2, "DTL", filter);
                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile("Document Manager > WebEdiHistReport > PrintHdrDtl2 error :" + ex.ToString());
            }
        }


        //=======================================================================================================

        private void PrintHdrDtlSub(DataSet ds, string hdr, string dtl, string sub)
        {
            string tp = TpId.SelectedItem.Text.Trim();           // sam 10/25/2012
            trans = TransSet.SelectedItem.Text.Trim();       // sam 10/25/2012

            try
            {
                if (ds.Tables[dtl].Columns.Contains(dtl + "_Id"))
                {
                    foreach (DataRow dr in ds.Tables[hdr].Rows)      // (ST) rows
                    {
                        string filter = BuildFilter(hdr, dr);

                        if (trans != "830" && trans != "862" && trans != "DLFR")           // sam 12/16/13
                            PrintAllTables(ds, hdr, "HDR", filter);     // sam 12/16/13 skip 830/862 do below

                        DataRow[] rows = ds.Tables[dtl].Select(filter);       // (LIN) rows for ST-header

                        //......... SAM 10/25/2012...mods to calc Net Quantities for FORD 830 Releases......

                        if ((trans == "830" || trans == "862") && (tp == "FORD" || tp == "FORDCRWN" || tp == "FORDFEB" || tp == "FORDHEARN"))
                        {
                            string qQlf = "";

                            if (trans == "830")
                                qQlf = dr["Forecast_Qty_Qlf"].ToString();        // SAM 10/25/12
                            else
                                qQlf = dr["Schedule_Qty_Qlf"].ToString();

                            if (qQlf != null && qQlf == "Cum Quantities")
                            {
                                if (!ds.Tables[sub].Columns.Contains("Net_Quantity"))   // SAM 10/25/12
                                {
                                    ds.Tables[sub].Columns.Add("Net_Quantity");         // SAM 10/25/12 add new column
                                    ds.Tables[sub].Columns["Net_Quantity"].SetOrdinal(1);
                                }

                                foreach (DataRow LinRw in rows)             // for each LIN line item
                                {
                                    int cumShp = 0;

                                    if (ds.Tables[dtl].Columns.Contains("Last_Cum_Shipped"))
                                    {
                                        string cum = LinRw["Last_Cum_Shipped"].ToString();
                                        if (cum != null && cum.Length > 0)
                                        {
                                            if (cum.Contains("+"))
                                                cum = cum.Substring(1);     // remove the "+" in front of qty
                                        }
                                        else
                                            cum = "0";

                                        cumShp = int.Parse(cum);

                                        //cumShp = int.Parse(LinRw["Last_Cum_Shipped"].ToString());
                                    }
                                    int indx = 0;
                                    int prev_qty = 0;

                                    string subfilter = BuildFilter(dtl, LinRw);
                                    DataRow[] subRws = ds.Tables[sub].Select(subfilter);    // (FST) rows per LIN
                                    foreach (DataRow drSub in subRws)
                                    {
                                        int qty = int.Parse(drSub["Ship_Quantity"].ToString());

                                        if (indx == 0)                 // if first FST then subtract CUM
                                            drSub["Net_Quantity"] = (qty - cumShp).ToString();
                                        else
                                            drSub["Net_Quantity"] = (qty - prev_qty).ToString();

                                        prev_qty = qty;
                                        indx += 1;
                                    }
                                }
                            }
                        }
                        //............. SAM 10/25/2012 End of FORD Net Quantity mods....

                        if (trans == "830" || trans == "862" || trans == "DLFR")                   // sam 12/16/13 added if/else
                        {
                            lineCnt = 0;

                            foreach (DataRow dr1 in rows)                   // original code
                            {                                               // ""
                                lineCnt = lineCnt + 1;                         // sam 11/5/15 counter for number of LIN's for DLFR to add page break after every part

                                string filter1 = BuildFilter(dtl, dr1);     // ""

                                PrintAllTables(ds, dtl, "DTL", filter1);    // "" 
                                PrintAllTables(ds, hdr, "HDR", filter);         // sam 12/16/13 added "HDR"..
                                PrintAllTables(ds, sub, "SUB", filter1);    // ""

                                // SAM 11/5/15 print page break after all SUB details (SCC) have been printed for each part.
                                //             GM Delfors have many SCC details and was printing page break after each one...need to print all SCC details then page break.
                                if (trans == "DLFR")
                                    this.Panel1.Controls.Add(new LiteralControl("<br style='page-break-after:always;' />"));
                            }                                               // original code
                        }
                        else
                        {
                            foreach (DataRow dr1 in rows)
                            {
                                string filter1 = BuildFilter(dtl, dr1);

                                PrintAllTables(ds, dtl, "DTL", filter1);
                                PrintAllTables(ds, sub, "SUB", filter1);
                            }

                        }                                                       // sam 12/16/13 end of mod.
                    }
                }
                else // subdetail table is empty
                    PrintHdrDtl(ds, hdr, dtl);
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile("Document Manager > WebEdiHistReport > PrintHdrDtlSub error :" + ex.ToString());
            }
        }

        //-------------------------------------------------------------------------------------------

        private string BuildFilter(string tname, DataRow dr)
        {
            string cid = tname + "_Id";
            return string.Format(cid + " = {0}", dr[cid]);
        }


        private void PrintAllTables(DataSet ds, string tname, string type, string filter)
        {
            if (ds.Tables.IndexOf(tname + "_1") >= 0 && ds.Tables[tname].Columns.Contains(tname + "_Id"))
            {
                string statCd = "";
                int fcstCnt = 0;

                DataRow[] rows = ds.Tables[tname].Select(filter);
                foreach (DataRow dr in rows)
                {
                    if (tname == "SCC")
                    {
                        statCd = Vit.GetFieldValue(dr, "Delv_Status_Code");

                        if (statCd == "Planning/forecast")
                            fcstCnt++;
                    }

                    string filter1 = BuildFilter(tname, dr);

                    if (tname == "SCC" && fcstCnt > 1)             // sam 11/11/2015 if more than 1 SCC "Planning/Forecast" headings then skip heading 
                    {                                              // and group together the "Planning Weekly and Planning Monthly".

                    }
                    else
                        PrintTable(ds, tname, type, filter1);                       // print SCC Heading for "Delv Status Code" row..


                    int count = 1;
                    while (ds.Tables.IndexOf(tname + "_" + count) >= 0)
                    {
                        PrintTable(ds, tname + "_" + count, type, filter1);
                        count++;
                    }
                }
            }
            else
                PrintTable(ds, tname, type, filter);
        }


        private void PrintTable(DataSet ds, string tname, string type, string filter)
        {
            DataView dv = new DataView(ds.Tables[tname]);

            if (filter != string.Empty)
                dv.RowFilter = filter;

            if (dv.Count > 0)
                PrintTable(dv, type);
        }

        private void PrintTable(DataView dv, string type)
        {
            trans = TransSet.SelectedItem.Text.Trim();       // sam 12/17/13 new

            if (type == "HDR")
            {
                AddSpacer(0, 10);                                   // sam 12/17/13 was (0,15)
                ProcessDataGrid(dv, "grid-header-rpt", type);
                AddSpacer(0, 5);                                    // SAM 12/17/13 added new
            }

            if (type == "DTL")
            {
                if (trans == "830" || trans == "862")               // sam 12/17/13 new
                    AddSpacer(0, 15);                               // sam 12/17/13 new

                ProcessDataGrid(dv, "grid-detail-rpt", type);
            }

            if (type == "SUB")
            {
                ProcessDataGrid(dv, "grid", type);
                AddSpacer(0, 10);                                   // sam 12/17/13 was (0,20);
            }
        }

        //-------------------------------------------------------------------------------------------------

        private void ProcessDataGrid(DataView dv, string css, string type)
        {
            RemoveColumns(dv);

            if (TpId.SelectedItem.Text.Trim() == "NEXTEER" && trans == "DLFR" && type == "SUB")         // sam 7/24/2015 format fields on report
            {
                DataTable dt = dv.Table;

                if (dt.Columns.Contains("Process_Indicator"))
                    dt.Columns.Remove("Process_Indicator");

                if (dt.Columns.Contains("Ship_To"))
                    dt.Columns.Remove("Ship_To");

                if (dt.Columns.Contains("Ship_To_Name"))
                    dt.Columns.Remove("Ship_To_Name");

                if (dt.Columns.Contains("Delv_Status_Code"))
                    dt.Columns.Remove("Delv_Status_Code");

                if (dt.Columns.Contains("Frequency_Code"))
                    dt.Columns.Remove("Frequency_Code");

                dt.Columns["Ship_Date"].SetOrdinal(0);              // sam 7/24/2015 move last to fields to first two fields.
                dt.Columns["Ship_Quantity"].SetOrdinal(1);          // sam 7/24/2015
            }

            ArrayList[] cols = SplitColumns(dv, 12);
            foreach (ArrayList al in cols)
                CreateDataGrid(dv, css, al, type);
        }

        private void RemoveColumns(DataView dv)
        {
            DataTable dt = dv.Table;

            if (dt.Columns.Contains("Tp_Id"))
                dt.Columns.Remove("Tp_Id");
            if (dt.Columns.Contains("Trans_Set_Id"))
                dt.Columns.Remove("Trans_Set_Id");

            if (this.printView)
            {
                if (dt.Columns.Contains("Printer_Ctrl_Cd"))
                    dt.Columns.Remove("Printer_Ctrl_Cd");
            }
        }

        private ArrayList[] SplitColumns(DataView dv, int splitCol)
        {
            DataTable dt = dv.Table;

            ArrayList tempCol = new ArrayList();
            ArrayList remCol = new ArrayList();
            if (this.printView)
            {
                remCol.Add("ST_Id");
                remCol.Add("LIN_Id");
                remCol.Add("OTI_Id");
                remCol.Add("MIT_Id");
                remCol.Add("UNH_Id");
                remCol.Add("SEQ_Id");
                remCol.Add("SCC_Id");
            }

            for (int i = 0; i < dt.Columns.Count; i++)
            {
                string cname = dt.Columns[i].ColumnName;
                if (!remCol.Contains(cname))
                    tempCol.Add(cname);
            }

            int count = tempCol.Count / splitCol;
            if (tempCol.Count % splitCol > 0)
                count++;

            ArrayList[] cols = new ArrayList[count];
            for (int i = 0; i < cols.Length; i++)
                cols[i] = new ArrayList();

            for (int i = 0; i < tempCol.Count; i++)
                cols[i / splitCol].Add(tempCol[i].ToString());

            return cols;
        }

        private DataGrid CreateDataGrid(DataView dv, string css, ArrayList columns, string type)
        {
            DataGrid dg = new DataGrid();
            dg.ItemDataBound += new System.Web.UI.WebControls.DataGridItemEventHandler(this.dg_ItemDataBound);

            dg.Font.Size = FontUnit.Point(8);
            dg.CellSpacing = 0;
            dg.CellPadding = 3;
            dg.Width = Unit.Percentage(100);
            dg.AlternatingItemStyle.CssClass = "alter";
            dg.ItemStyle.CssClass = "item";
            dg.HeaderStyle.CssClass = "head";
            dg.DataSource = dv;

            if (columns.Count > 0)
            {
                dg.AutoGenerateColumns = false;
                foreach (string s in columns)
                {
                    BoundColumn bc = new BoundColumn();
                    bc.DataField = s;
                    bc.HeaderText = s;
                    dg.Columns.Add(bc);
                }
            }
            if (this.printView)
            {
                dg.CssClass = "grid-print";
                dg.GridLines = GridLines.None;
                if (type == "SUB")
                    dg.Width = Unit.Empty;
            }
            else
            {
                dg.CssClass = css;
                dg.HeaderStyle.Font.Underline = true;
            }

            this.Panel1.Controls.Add(dg);

            // sam 12/17/13 add line below to print page break after each part/plant combo.
            if (type == "SUB" && trans != "DLFR")
                this.Panel1.Controls.Add(new LiteralControl("<br style='page-break-after:always;' />"));

            dg.DataBind();
            return dg;
        }

        private void AddSpacer(int width, int height)
        {
            HtmlImage hl = new HtmlImage();
            hl.Src = "/FrontOffice/images/spacer.gif";
            hl.Width = width;
            hl.Height = height;
            this.Panel1.Controls.Add(hl);
        }

        //**************************************************************************************************

        private void dg_ItemDataBound(object sender, System.Web.UI.WebControls.DataGridItemEventArgs e)
        {
            ListItemType itemType = (ListItemType)e.Item.ItemType;

            if (itemType.Equals(ListItemType.Header))
            {
                for (int i = 0; i < e.Item.Cells.Count; i++)
                {
                    e.Item.Cells[i].Text = e.Item.Cells[i].Text.Replace("_", " ");
                    if (this.printView)
                        e.Item.Cells[i].CssClass = "last-item";
                }
            }

            if (itemType.Equals(ListItemType.Item) || itemType.Equals(ListItemType.AlternatingItem))
            {
                for (int i = 0; i < e.Item.Cells.Count; i++)
                {
                    string cname = ((DataGrid)sender).Columns[i].HeaderText;
                    string ctype = getColumnType(cname);

                    string val = e.Item.Cells[i].Text.Trim();
                    if (val != string.Empty && val != "&nbsp;" && val.Length >= 4)
                    {
                        CultureInfo CI = new CultureInfo("en-US");
                        if (ctype == "Date")
                        {
                            if (val.Length > 12)
                                e.Item.Cells[i].Text = DateTime.Parse(val).ToString("MM/dd/yy HH:mm tt");
                            else
                            {
                                string[] expectedFormats = new string[] { "yyMMdd", "HHmm", "yyyyMMdd", "yyyyMMddHHmm" };
                                DateTime dateTime = DateTime.ParseExact(val, expectedFormats, CI, DateTimeStyles.NoCurrentDateDefault);
                                if (dateTime.Year < 1900)
                                    dateTime = new DateTime(1900, 1, 1, dateTime.Hour, dateTime.Minute, dateTime.Second); // set default 1900
                                e.Item.Cells[i].Text = dateTime.ToShortDateString();
                            }
                        }
                        if (ctype == "Time" && val.Length <= 12)
                        {
                            string[] expectedFormats = new string[] { "HHmmss", "HHmm", "yyyyMMdd", "yyyyMMddHHmm" };
                            e.Item.Cells[i].Text = DateTime.ParseExact(val, expectedFormats, CI, DateTimeStyles.NoCurrentDateDefault).ToShortTimeString();
                        }
                    }
                }
            }
        }



        //*************************************************************************************

        private DataTable GetFieldsTable(string ts)
        {
            string sql = "SELECT DISTINCT Column_Name, Data_Type " +
            "FROM EDI60000 " +
            "WHERE (Trans_Set_Id = '" + ts + "') AND (Data_Type <> 'Text') " +
            "ORDER BY Column_Name";
            return Vit.getTable(sql);
        }

        private string getColumnType(string cname)
        {
            string ctype = "Text";
            if (fieldsTable != null)
            {
                DataRow[] dr = fieldsTable.Select(string.Format("Column_Name = '{0}'", cname));
                if (dr.Length > 0)
                    ctype = dr[0]["Data_Type"].ToString().Trim();
                if (cname == "Rec_Date" || cname == "Trans_Date")
                    ctype = "Date";
                if (cname == "Trans_Time")
                    ctype = "Time";
            }
            return ctype;
        }

        private void CheckElements(XmlSchemaObjectCollection xmlCol)
        {
            try
            {
                foreach (XmlSchemaElement xse in xmlCol)
                {
                    if (xse.SchemaType is XmlSchemaComplexType)
                    {
                        XmlSchemaComplexType complexType = (XmlSchemaComplexType)xse.SchemaType;
                        if (complexType.Particle is XmlSchemaSequence)
                        {
                            XmlSchemaSequence seq = (XmlSchemaSequence)complexType.Particle;
                            CheckElements(seq.Items);
                        }
                        if (complexType.Particle is XmlSchemaChoice)
                        {
                            XmlSchemaChoice chs = (XmlSchemaChoice)complexType.Particle;
                            CheckElements(chs.Items);
                        }
                    }
                    else
                    {
                        if (xse.Name == "Ship_Date")
                            xse.SchemaTypeName = new XmlQualifiedName("date", schemaNS);
                    }
                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile("Document Manager > WebEdiHistReport > CheckElements error :" + ex.ToString());
            }
        }

        protected void LinkButtonBack_Click(object sender, System.EventArgs e)
        {
            Response.Redirect("DocumentCleanup.aspx");
        }


        //-------------------------------- PRINT VIEW ----------------------------------------------------

        protected void LinkButtonPrintView_Click(object sender, System.EventArgs e)
        {
            if (!Page.IsValid)
                return;

            if (TransSet.Visible == false)
                return;

            printView = true;

            CreateReport();
            lblRptHdr.CssClass = "report-header-print";
            btnProcess.Visible = false;

            lblTpId.ForeColor = Color.Black;
            lblTpIdPrint.Visible = true;
            lblTpIdPrint.Text = TpId.SelectedItem.Text.Trim();
            TpId.Visible = false;

            //   lblTransSet.ForeColor  = Color.Black;
            lblTransSetPrint.Visible = true;
            lblTransSetPrint.Text = TransSet.SelectedItem.Text.Trim();
            TransSet.Visible = false;

            LinkButtonPrintView.Visible = false;
            LinkButtonBack.Visible = false;


            lblFromDate.Visible = false;
            lblToDate.Visible = false;
            txtFromDate.Visible = false;
            txtToDate.Visible = false;
            GridView1.Visible = false;



            Table2.Style.Clear();

            PanelPrint.Visible = true;
        }


        //==================================== MY GRID VIEW FOR EDI FILES ==============================

        protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridViewRow row = GridView1.SelectedRow;
            string fId = row.Cells[1].Text;

            if (fId != "")
            {
                int index = selFileId.IndexOf(fId);

                if (index < 0)
                    selFileId.Add(fId);
                else
                {
                    if (index >= 0)
                        selFileId.Remove(fId);
                }

                InboundHistConvert.EDIConvert(selFileId, Server.MapPath(Request.ApplicationPath));

                selFileId.Clear();

                BindTransSet();
                TransSet.Visible = true;
                btnDisplay.Visible = true;

            }
        }

        private void BindTransSet()
        {
            string tpid = TpId.SelectedItem.Text.Trim();

            try
            {
                if (TpId.SelectedIndex > 0)
                {
                    //  string SQL2 = @"SELECT Trans_Set_Id FROM EDI10002 " +
                    //      @"WHERE (Tp_Id = '" + tpid + "' AND CAST(Rec_Date AS date) = '" + DateTime.Today + @"')";

                    //   string SQL2 = @"SELECT Trans_Set_Id FROM EDI10002 " +
                    //      "WHERE (Tp_Id = '" + tpid + "' AND CONVERT(varchar(10),Rec_Date, 101) = '" + CONVERT(varchar(10), DateTime.Now.ToShortDateString(), 101) + "')";

                    string SQL2 = "SELECT Trans_Set_Id FROM EDI10003 WHERE (Tp_Id = '" + tpid + "' AND CONVERT(varchar(10),Rec_Date, 101) = CONVERT(varchar(10), getdate(), 101))";

                    TransSet.DataSource = Vit.getArrayList(SQL2, "-Select One-");
                    TransSet.DataBind();
                }
                else
                {
                    TransSet.Items.Clear();
                }
                SetFocus("TransSet");
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile("Document Manager > WebEdiHistReport > BindTransSet error :" + ex.ToString());
            }
        }

        protected void btnDisplay_Click(object sender, EventArgs e)
        {
            if (TransSet.SelectedIndex > 0)
            {
                CreateReport();
                btnDisplay.Visible = true;
            }
            else
            {
                SetFocus("TransSet");
                btnDisplay.Visible = true;
            }

        }


        protected void txtFromDate_TextChanged(object sender, EventArgs e)
        {
            if (txtFromDate.Text.Trim() == "")
                return;

            string fromDate = txtFromDate.Text.Trim();

            if (fromDate.Length < 6)
                fromDate = "0" + fromDate;

            if (fromDate.Contains("/"))
            {
            }
            else
            {
                if (fromDate != null && fromDate.Length > 0)
                {
                    if (fromDate.Length > 6)
                        txtFromDate.Text = fromDate.Substring(0, 2) + "/" + fromDate.Substring(2, 2) + "/" + fromDate.Substring(4, 4);
                    else
                        txtFromDate.Text = fromDate.Substring(0, 2) + "/" + fromDate.Substring(2, 2) + "/" + "20" + fromDate.Substring(4, 2);
                }
            }

            SetFocus("txtToDate");
        }


        protected void txtToDate_TextChanged(object sender, EventArgs e)
        {
            if (txtToDate.Text.Trim() == "")
                return;

            string toDate = txtToDate.Text.Trim();

            if (toDate.Length < 6)
                toDate = "0" + toDate;

            if (toDate.Contains("/"))
            {
            }
            else
            {
                if (toDate != null && toDate.Length > 0)
                {
                    if (toDate.Length > 6)
                        txtToDate.Text = toDate.Substring(0, 2) + "/" + toDate.Substring(2, 2) + "/" + toDate.Substring(4, 4);
                    else
                        txtToDate.Text = toDate.Substring(0, 2) + "/" + toDate.Substring(2, 2) + "/" + "20" + toDate.Substring(4, 2);
                }
            }

            SetFocus("btnProcess");
        }


        protected void GridView1_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            //GridView1.DataSource = (DataTable)(ViewState["DataTable"]);

            //GridView1.PageIndex = e.NewPageIndex;

            //GridView1.DataBind();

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

            PageId = Convert.ToInt32(Session["PageId"]);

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
                Session["PageId"] = Convert.ToInt32(Session["PageId"]) + 1;
            else
                Session["PageId"] = Convert.ToInt32(Session["PageId"]) - 1;

            iMinLimit = iMinLimit + 1;

            ProceedProcess(iMinLimit, iMaxLimit);
        }
    }
}