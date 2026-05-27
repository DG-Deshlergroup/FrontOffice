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
using System.Configuration;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.IO;
using FrontOffice.Components;
using FrontOffice.Edi.Components;
using CrystalDecisions.Shared;
using CrystalDecisions.CrystalReports.Engine;

public partial class Edi_frmedireport : System.Web.UI.Page
{
    MasterClass ObjMasterClass = new MasterClass();

    protected string schemaNS = "http://www.w3.org/2001/XMLSchema";
    protected DataTable fieldsTable;
    protected bool printView = false;

    string trans = "";
    int lineCnt = 0;            // sam 11/5/15 to LIN counter to add page break after every part for GM DLFR
    string Sub824 = "";         // SAM 8/26/2026 to flag when 824 is in the SUB (TED) section to add spaces after each set.
    
    int num824Hdrs = 0;         // SAM 9/2/2025 number of header (ST) records.
    int recCnt824 = 0;

    int num997Hdrs = 0;         // SAM 9/2/2025 number of header (ST) records.
    int recCnt997 = 0;


    // Centralized print settings for this request.  SAM 8/31/2025 new fields for report orientation printing.
    private int _splitCols = 12;     // default
    private bool _portrait = false;  // default


    protected void Page_Load(object sender, EventArgs e)
    {
        this.Form.Action = Request.RawUrl;

        if (!IsPostBack)
            BindTpId();

        lnkbtnExportToExcel.Visible = false;
        //headerTitle.InnerHtml = "FrontOffice - <a href='../Home.aspx' class='lnkhover'>Home</a> > <a href='frmdocumentcleanup.aspx' class='lnkhover'>EDI- Document Manager</a> > EDI Report";
        string returnURL = System.Configuration.ConfigurationSettings.AppSettings["reports"];
        HttpContext.Current.Session["returnURL"] = returnURL;
    }

    //******************************************************************************************

    private void BindTpId()
    {
        try
        {
            string SQL1 = @"SELECT Tp_Id FROM EDI10002";
            TpId.DataSource = Vit.getArrayList(SQL1, "-Select One-");
            TpId.DataBind();
        }
        catch (Exception ex)
        {
            ObjMasterClass.WriteLogToFile(ex);
        }
    }

    protected void TpId_SelectedIndexChanged(object sender, System.EventArgs e)
    {
        string tpid = TpId.SelectedItem.Text.Trim();
        if (TpId.SelectedIndex > 0)
        {
            string SQL2 = @"SELECT Trans_Set_Id FROM EDI10002 " +
                @"WHERE (Tp_Id = '" + tpid + @"')";

            TransSet.DataSource = Vit.getArrayList(SQL2, "-Select One-");
            TransSet.DataBind();
        }
        else
        {
            TransSet.Items.Clear();
        }
        SetFocus("TransSet");
    }

    private void SetFocus(string field)
    {
        if (!IsStartupScriptRegistered("Focus"))
            RegisterStartupScript("Focus", Vit.SetFocusSelect(field));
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

    //===============================================================================================

    private void ProcessDataGrid(DataView dv, string css, string type)              // ***********************///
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

            dt.Columns["Ship_Date"].SetOrdinal(0);              // sam 7/24/2015 move last two fields to first two fields.
            dt.Columns["Ship_Quantity"].SetOrdinal(1);          // sam 7/24/2015
        }

        //ArrayList[] cols;
        //if (trans == "824" || trans == "997")               // SAM 8/26/2025 added if statement to format 824/997 to only 8 colums wide to print portrait
        //    cols = SplitColumns(dv, 8);                     // SAM - 8 columns will print portrait
        //else
        //    cols = SplitColumns(dv, 12);                    // Original - 12 columns will print landscape

        ArrayList[] cols = SplitColumns(dv, _splitCols);      // SAM 8/31/2025 replaces above remmed code.

        foreach (ArrayList al in cols)
            CreateDataGrid(dv, css, al, type);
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

    //===================================================================================================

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
        //   dg.Font.Bold = true;

        dg.DataSource = dv;

        if (columns.Count > 0)
        {
            dg.AutoGenerateColumns = false;

            foreach (string s in columns)                                                 //// ******************************////
            {
                BoundColumn bc = new BoundColumn();

                bc.DataField = s;
                bc.HeaderText = s;

                dg.Columns.Add(bc);
            }
        }

        if (this.printView)
        {
            dg.CssClass = "grid-print grid-report";
            //dg.GridLines = GridLines.None;
            if (type == "SUB")
                dg.Width = Unit.Empty;
        }
        else
        {
            dg.CssClass = css;
            dg.HeaderStyle.Font.Underline = true;
        }

        this.Panel1.Controls.Add(dg);


        // SAM 8/26/2025 - added section to add a few spaces after each 824/997 set.
        if (trans == "824")
        {
            if (Sub824 == "Y" && type == "SUB")
            {
                if (num824Hdrs > 2 && (recCnt824 == 2 || recCnt824 == 4 || recCnt824 == 6 || recCnt824 == 8))
                    this.Panel1.Controls.Add(new LiteralControl("<br style='page-break-after:always;' />")); 
                else
                    this.Panel1.Controls.Add(new LiteralControl("<br /><br />"));       // if TED exists (has errors) then add breaks after TED

            }

            if (Sub824 != "Y" && type == "DTL")                                     // if no TED segment (no errors) then add breaks after DTL
                this.Panel1.Controls.Add(new LiteralControl("<br /><br />"));                   
                        
           
        }

        if (trans == "997" && type == "DTL")
        {
            if (num997Hdrs > 3 && recCnt997 == 3)
                this.Panel1.Controls.Add(new LiteralControl("<br style='page-break-after:always;' />")); 
            else
                this.Panel1.Controls.Add(new LiteralControl("<br /><br />"));
        }

        // SAM - End of mods -----------------------------------------------------------------



        // sam 6/19/2013 added line below to print page break after each part/plant combo.

        //if (type == "DTL" && trans == "DLFR" && lineCnt > 1)
        //    this.Panel1.Controls.Add(new LiteralControl("<br style='page-break-before:always;' />"));
        //else
        //{

        if (type == "SUB" && trans != "DLFR" && trans != "824" && trans != "997")                           // SAM 8/26/2025 - added 824/997 so not to page-break after each set.
            this.Panel1.Controls.Add(new LiteralControl("<br style='page-break-after:always;' />"));        //                 for Feblo to save on paper.

        //}

        dg.DataBind();
        return dg;
    }


    //===============================================================================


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

                string crossddt = "";       // SAM 8/8/2022 for Toyota
                string crossdtm = "";       // SAM 8/8/2022

                if (val != string.Empty && val != "&nbsp;" && val.Length >= 4)
                {

                    // SAM 8/8/2022 start of mods....... for TOYOTA ====================================================================================

                    if ((cname == "Cross_Dock1_Date" || cname == "Cross_Dock2_Date") && TpId.SelectedValue.Trim() == "TOYOTA")      // (REF*UL and REF*60) - SAM 8/8/2022 added to strip out characters from date - was causing errors
                    {
                        if (val.Length > 18)
                            crossddt = val.Substring(3, 8) + val.Substring(15, 4);
                        else
                            crossddt = val.Substring(3, 8);

                        val = crossddt;
                    }

                    if ((cname == "Cross_Dock1_Time" || cname == "Cross_Dock2_Time") && TpId.SelectedValue.Trim() == "TOYOTA")      // (REF*UL and REF*60) - SAM 8/8/2022 added to strip out characters from date - was causing errors
                    {
                        if (val.Length > 18)
                            crossdtm = val.Substring(15, 4);

                        val = crossdtm;
                    }


                    if (cname == "Delivery_Order_No" && TpId.SelectedValue.Trim() == "TOYOTA")              // (REF*MK) - SAM 8/8/2022 added to strip out characters from date - was causing errors
                    {
                        string delvon = "";
                        int ndx1 = val.IndexOf("ZZ");

                        if (ndx1 > 4)
                            delvon = val.Substring(2, ndx1 - 2);

                        val = delvon;
                        e.Item.Cells[i].Text = val;
                    }

                    if (cname == "Order_Number" && TpId.SelectedValue.Trim() == "TOYOTA")                   // (REF*MK) - SAM 8/8/2022 added to strip out characters from date - was causing errors
                    {
                        string ordno = "";
                        string chr = "ZZ";

                        int freq = System.Text.RegularExpressions.Regex.Matches(val, chr).Count;
                        int ndx1 = val.IndexOf(chr);

                        if (freq == 1)                  // if only one "ZZ" occurrance 
                        {
                            ordno = val.Substring(ndx1 + 3);
                        }

                        if (freq > 1)
                        {
                            int ndx2 = val.LastIndexOf(chr);
                            ordno = val.Substring(ndx1 + 3, ndx2 - (ndx1 + 4));
                        }

                        val = ordno;
                        e.Item.Cells[i].Text = val;
                    }

                    if (cname == "Num_Of_Cntrs" && TpId.SelectedValue.Trim() == "TOYOTA")                   // (REF*MK) - SAM 8/8/2022 added to strip out characters from date - was causing errors
                    {
                        string nocntr = "";
                        string chr = "ZZ";

                        int freq = System.Text.RegularExpressions.Regex.Matches(val, chr).Count;

                        if (freq > 1)
                        {
                            int ndx1 = val.LastIndexOf(chr);

                            if (val.Length > ndx1 + 3)
                                nocntr = val.Substring(ndx1 + 3);
                        }

                        val = nocntr;
                        e.Item.Cells[i].Text = val;
                    }




                    if (cname == "Routing_Seq_No" && TpId.SelectedValue.Trim() == "TOYOTA")                   // (REF*ZZ) - SAM 8/8/2022 added to strip out characters from date - was causing errors
                    {
                        string seq = "";
                        int ndx1 = val.IndexOf("ZZ");           // get 1st occurrance
                        int ndx2 = val.IndexOf("ZZ", 3);        // get 2nd occurrance

                        if (ndx2 > 4)
                            seq = val.Substring(3, ndx2 - (ndx1 + 4));

                        val = seq;
                        e.Item.Cells[i].Text = val;
                    }

                    if (cname == "Routing_Unload_Date" && TpId.SelectedValue.Trim() == "TOYOTA")              // (REF*ZZ) - SAM 8/8/2022 added to strip out characters from date - was causing errors
                    {
                        string rtdt = "";
                        int ndx2 = 0;
                        int ndx3 = 0;

                        int freq = System.Text.RegularExpressions.Regex.Matches(val, "ZZ").Count;

                        if (freq > 2)
                        {
                            ndx2 = val.IndexOf("ZZ", 3);        // get 2nd occurrance
                            ndx3 = val.LastIndexOf("ZZ");       // get last occ.

                            rtdt = val.Substring(ndx2 + 3, ndx3 - (ndx2 + 4));
                        }
                        else if (freq > 1)
                        {
                            rtdt = val.Substring(ndx2 + 3);
                        }

                        val = rtdt;
                        e.Item.Cells[i].Text = val;
                    }

                    if (cname == "Routing_Unload_Time" && TpId.SelectedValue.Trim() == "TOYOTA")              // (REF*ZZ) - SAM 8/8/2022 added to strip out characters from date - was causing errors
                    {
                        string rttm = "";
                        int ndx3 = 0;

                        int freq = System.Text.RegularExpressions.Regex.Matches(val, "ZZ").Count;

                        if (freq > 2)
                        {
                            ndx3 = val.LastIndexOf("ZZ");

                            if (val.Length > ndx3 + 3)
                                rttm = val.Substring(ndx3 + 3);
                        }

                        val = rttm;
                        e.Item.Cells[i].Text = val;
                    }


                    // SAM....end of mods=============================================================================================================================
                        
                                        
                    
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

    protected void btnProcess_Click(object sender, System.EventArgs e)
    {
        if (Page.IsValid)
        {
            printView = false;                                          // SAM 8/31/2025 new for printer orientation
            ApplyPrintSettings(TransSet.SelectedItem.Text.Trim());      // SAM 8/31/2025 ......
            CreateReport();
        }
    }

    protected void lnkBtnGenReport_Click(object sender, System.EventArgs e)
    {
        if (Page.IsValid)
        {
            string GetTpId = TpId.SelectedItem.Text.Trim();
            string GetTransSet = TransSet.SelectedItem.Text.Trim();
            string QueryString = GetTpId + ":" + GetTransSet;
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "genReport", "genReport('" + QueryString + "');", true);
        }
    }

    //=========================================================================================

    private void CreateReport()
    {
        Sub824 = "";                            // SAM 8/26/2025

        recCnt824 = 0;                          // SAM 9/2/2025
        recCnt997 = 0;                          // SAM 9/2/2025

        string tp = TpId.SelectedItem.Text.Trim();
        trans = TransSet.SelectedItem.Text.Trim();

        lblRptHdr.Text = tp + " " + trans + " EDI REPORT";

        fieldsTable = GetFieldsTable(trans);
        DataSet ds = GetDataSet(tp, trans);

        if (trans == "824")                     // SAM 8/26/2025 added "if" statement
        {
            num824Hdrs = ds.Tables["ST"].Rows.Count;

            if (ds.Tables.Contains("TED"))      // SAM 8/26/2025 to flag if 824 has TED Sub section.
                Sub824 = "Y";
        }

        if (trans == "997")                     // SAM 9/2/2025
            num997Hdrs = ds.Tables["ST"].Rows.Count;


        if (ds.Tables[0].Rows.Count > 0)
            lnkbtnExportToExcel.Visible = true;
        else
            lnkbtnExportToExcel.Visible = false;

        switch (trans)
        {
            case "810":
                PrintHdrDtl(ds, "ST", "IT1");
                break;
            case "820":
                PrintHdrDtl2(ds, "ST", "ADX", "RMR");       // Original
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
                if (tp == "TOYOTA")                                    // SAM 8/5/2022 Toyota doesn't send FST, used SHP for shipping
                    PrintHdrDtlSub(ds, "ST", "LIN", "SHP");
                else
                    PrintHdrDtlSub(ds, "ST", "LIN", "FST");

                string ctrl862 = IsComments864(ds, "ST");
                if (ctrl862 != null)
                {
                    ds = GetDataSet(tp, "864");
                    if (ctrl862 == GetSeq864(ds, "MIT"))
                    {
                        fieldsTable = GetFieldsTable("864");
                        goto case "864";
                    }
                }
                break;
            case "864":
                PrintHdrDtlSub(ds, "ST", "MIT", "MSG");    //
                break;
            case "997":
                PrintHdrDtl(ds, "ST", "AK2");
                break;
            case "DLFR":
                PrintHdrDtlSub(ds, "UNH", "LIN", "SCC");   //
            //  PrintHdrDtlSub(ds, "UNH", "GIS", "SCC");   //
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

    //*************************************************************************************

    private DataSet GetDataSet(string tp, string ts)
    {
        string sql = "select * from EDI10002 WHERE Tp_Id = '" + tp + "' and Trans_Set_Id = '" + ts + "'";
        CreateFileFromImage file = new CreateFileFromImage(sql, "File_Name", "File_Size", "File_Data", Server.MapPath(Request.ApplicationPath), "_Rpt.xml");

        DataSet ds = new DataSet();
        if (file.Path != null)
        {
            ds.ReadXml(file.Path);

            /*XmlSchema xs = XmlSchema.Read(new StringReader(ds.GetXmlSchema()), null);
            TextBox1.Text += xs.ToString();
            CheckElements(xs.Items);
            StringWriter sw = new StringWriter();
            xs.Write(sw);
            TextBox1.Text += sw.ToString();*/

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


//=============================================================================================

    private void PrintHdrDtl(DataSet ds, string hdr, string dtl)
    {
        try
        {
            if (ds.Tables[hdr].Columns.Contains(hdr + "_Id"))           // sam added line 12/8/2011
            {

                foreach (DataRow dr in ds.Tables[hdr].Rows)
                {
                    if (trans == "997")
                        recCnt997 += 1;

                    if (trans == "824")
                        recCnt824 += 1;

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
            ObjMasterClass.WriteLogToFile(ex);
        }
    }

    private void PrintHdrDtl2(DataSet ds, string hdr, string dtl1, string dtl2)
    {
        foreach (DataRow dr in ds.Tables[hdr].Rows)
        {
            string filter = string.Format(hdr + "_Id = {0}", dr[hdr + "_Id"]);

            PrintAllTables(ds, hdr, "HDR", filter);         // ST
            PrintAllTables(ds, dtl1, "DTL", filter);        // ADX
            PrintAllTables(ds, dtl2, "DTL", filter);        // RMR
        }
    }
        

    //=================================================================================================

    private void PrintHdrDtlSub(DataSet ds, string hdr, string dtl, string sub)
    {
        string tp = TpId.SelectedItem.Text.Trim();           // sam 10/25/2012
        trans = TransSet.SelectedItem.Text.Trim();           // sam 10/25/2012

        try
        {
            if (ds.Tables[dtl].Columns.Contains(dtl + "_Id"))
            {
                foreach (DataRow dr in ds.Tables[hdr].Rows)      // (ST) rows
                {
                    if (trans == "824")
                        recCnt824 += 1;

                    string filter = BuildFilter(hdr, dr);

                    if (trans != "830" && trans != "862" && trans != "DLFR")
                        PrintAllTables(ds, hdr, "HDR", filter);  // sam 6/18/2013 skip if 830/862 and do below

                    DataRow[] rows = ds.Tables[dtl].Select(filter);       // (LIN) or (OTI) rows for ST-header

                    //......... SAM 10/25/2012...mods to calc Net Quantities for FORD 830 Releases......

                    if ((trans == "830" || trans == "862") && (tp == "FORD" || tp == "FORDCRWN" || tp == "FORDFEB"))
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
                                DataRow[] subRws = ds.Tables[sub].Select(subfilter);    // (FST) or (TED) rows per LIN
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


                    if (trans == "830" || trans == "862" || trans == "DLFR")
                    {
                        lineCnt = 0;

                        foreach (DataRow dr1 in rows)                   // for each detail row 'LIN'
                        {
                            lineCnt = lineCnt + 1;                         // sam 11/5/15 counter for number of LIN's for DLFR to add page break after every part

                            string filter1 = BuildFilter(dtl, dr1);

                            PrintAllTables(ds, dtl, "DTL", filter1);    // print part no first then plant.
                            PrintAllTables(ds, hdr, "HDR", filter);     // sam 6/18/2013 remmed above and added here
                            PrintAllTables(ds, sub, "SUB", filter1);

                            // SAM 11/5/15 print page break after all SUB details (SCC) have been printed for each part.
                            //             GM Delfors have many SCC details and was printing page break after each one...need to print all SCC details then page break.
                            if (trans == "DLFR")
                                this.Panel1.Controls.Add(new LiteralControl("<br style='page-break-after:always;' />"));

                        }
                    }
                    else
                    {
                        foreach (DataRow dr1 in rows)
                        {
                            string filter1 = BuildFilter(dtl, dr1);

                            PrintAllTables(ds, dtl, "DTL", filter1);
                            PrintAllTables(ds, sub, "SUB", filter1);
                        }

                    }
                }
            }
            else        // subdetail table is empty
                PrintHdrDtl(ds, hdr, dtl);
        }
        catch (Exception ex)
        {
            ObjMasterClass.WriteLogToFile(ex);
        }
    }

    private string BuildFilter(string tname, DataRow dr)
    {
        string cid = tname + "_Id";
        return string.Format(cid + " = {0}", dr[cid]);
    }

    //=====================================================================================================

    private void PrintTable(DataSet ds, string tname, string type, string filter)
    {
        DataView dv = new DataView(ds.Tables[tname]);

        if (filter != string.Empty)
            dv.RowFilter = filter;

        if (dv.Count > 0)
            PrintTable(dv, type);
    }

    //-------------------------------------------------------------------------------------------

    private void PrintTable(DataView dv, string type)
    {
        if (type == "HDR")
        {
            AddSpacer(0, 10);
            //ProcessDataGrid(dv, "grid-header-rpt", type);
            ProcessDataGrid(dv, "table", type);
            AddSpacer(0, 5);
        }

        if (type == "DTL")
        {
            if (trans == "830" || trans == "862")               // sam 6/18/13 add for 830/862 reports
                AddSpacer(0, 15);                               // to print DTL first then Hdr

            //ProcessDataGrid(dv, "grid-detail-rpt", type);
            ProcessDataGrid(dv, "table", type);
        }

        if (type == "SUB")
        {
            //ProcessDataGrid(dv, "grid", type);

            ProcessDataGrid(dv, "table", type);
            AddSpacer(0, 10);
        }
    }

    private void PrintAllTables(DataSet ds, string tname, string type, string filter)
    {
        if (ds.Tables.IndexOf(tname + "_1") >= 0 && ds.Tables[tname].Columns.Contains(tname + "_Id"))
        {
            string statCd = "";
            int fcstCnt = 0;

            DataRow[] rows = ds.Tables[tname].Select(filter);       // get SCC rows for each LIN part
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
                    PrintTable(ds, tname + "_" + count, type, filter1);     // print SCC_1 Dates & Qtys for each SCC heading printed above.
                    count++;
                }
            }
        }
        else
            PrintTable(ds, tname, type, filter);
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
            ObjMasterClass.WriteLogToFile(ex);
        }
    }



    //============ SAM 8/31/2025 Added the two below methods to determine report orientation =================================


    // Decide orientation + column split once, then (if printing) inject the CSS.
    private void ApplyPrintSettings(string trans)
    {
        // Portrait for 824/997, landscape for everything else
        _portrait  = (trans == "824" || trans == "997");
        _splitCols = _portrait ? 8 : 12;

        // Only inject print CSS when rendering Print View
        if (printView)
            InjectPrintCssForTrans(trans);
    }


        
    private void InjectPrintCssForTrans(string trans)
    {
        // CSS for portrait (US Letter)
        string portraitCss =
            @"@media print {
          @page { size: 8.5in 11in; margin: 12mm; }                          /* Portrait US Letter */
          html, body { width: 8.5in; }
          .grid-report, .table, .grid-print { max-width: 7.7in; }            /* keep inside printable width */
        }";

        // CSS for landscape (US Letter)
        string landscapeCss =
            @"@media print {
          @page { size: 11in 8.5in; margin: 12mm; }                          /* Landscape US Letter */
          html, body { width: 11in; }
          .grid-report, .table, .grid-print { max-width: 10.2in; }
        }";

        // Choose the CSS to inject
        string cssToInject = (trans == "824" || trans == "997") ? portraitCss : landscapeCss;

        // Inject into the placeholder (must exist in <head runat="server">)
        // <asp:PlaceHolder ID="HeadCssInjection" runat="server"></asp:PlaceHolder>
        if (HeadCssInjection != null)
        {
            HeadCssInjection.Controls.Add(new LiteralControl("<style>" + cssToInject + "</style>"));
        }
              
      
        //// Prefer putting it in <head> if you have <head runat="server">
        //if (Page.Header != null)
        //{
        //    Page.Header.Controls.Add(new LiteralControl("<style>" + cssToInject + "</style>"));
        //}
        //else
        //{
        //    // Fallback: inject with JS. Encode minimal quotes/newlines for safety.
        //    string jsCss = cssToInject
        //        .Replace("\\", "\\\\")
        //        .Replace("'", "\\'")
        //        .Replace("\r", "")
        //        .Replace("\n", "\\n");

        //    string js =
        //        "(function(){var s=document.createElement('style');" +
        //        "s.type='text/css';" +
        //        "s.appendChild(document.createTextNode('" + jsCss + "'));" +
        //        "document.head.appendChild(s);" +
        //        "})();";

        //    ScriptManager.RegisterStartupScript(this, GetType(), "print-css", js, true);
        //}
    }



    //=========================================================================================================

    protected void LinkButtonBack_Click(object sender, System.EventArgs e)
    {
        Response.Redirect("frmdocumentcleanup.aspx");
        //Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "RedirectScript", "window.parent.location ='purgeedi'", true);
    }

    protected void LinkButtonPrintView_Click(object sender, System.EventArgs e)
    {
        if (!Page.IsValid)
            return;

        printView = true;

        ApplyPrintSettings(TransSet.SelectedItem.Text.Trim());  // SAM 8/31/2025 to determine report orientation when printing.

        CreateReport();


        //lblRptHdr.CssClass = "report-header-print";
        btnProcess.Visible = lnkBtnGenReport.Visible = false;

        lblTpId.ForeColor = Color.Black;
        lblTpIdPrint.Visible = true;
        lblTpIdPrint.Text = TpId.SelectedItem.Text.Trim();
        TpId.Visible = false;

        lblTransSet.ForeColor = Color.Black;
        lblTransSetPrint.Visible = true;
        lblTransSetPrint.Text = TransSet.SelectedItem.Text.Trim();
        TransSet.Visible = false;

        LinkButtonPrintView.Visible = false;
        lnkbtnExportToExcel.Visible = false;
        LinkButtonBack.Visible = false;

        Table2.Style.Clear();

        PanelPrint.Visible = true;
    }

    //To export the pane1 control details to excel.
    protected void lnkbtnExportToExcel_Click(object sender, System.EventArgs e)
    {
        if (!Page.IsValid)
            return;

        printView = true;
        CreateReport();

        string sfilname = lblRptHdr.Text;
        sfilname = sfilname.Replace(" ", "-") + "_" + DateTime.Now.ToString("dd-MM-yyyy-HH-mm-ss-tt");
        Response.Clear();
        Response.Buffer = true;
        Response.ContentType = "application/vnd.ms-excel";
        Response.AddHeader("content-disposition", "attachment;filename=" + sfilname + ".xls");
        System.IO.StringWriter stringWrite = new System.IO.StringWriter();

        System.Web.UI.HtmlTextWriter htmlWrite = new HtmlTextWriter(stringWrite);
        Panel1.RenderControl(htmlWrite);
        Response.Write(stringWrite.ToString());
        Response.End();
    }

    //To export the Custom Reports to(EDI Reports) excel
    [System.Web.Services.WebMethod]
    public static string ExportToExcel(string reportname)
    {
        MasterClass ObjMasterClass = new MasterClass();
        try
        {
            String connStr = ConfigurationManager.ConnectionStrings["RMIConnectionString"].ConnectionString;
            ReportDocument objreport = new ReportDocument();
            SqlDataAdapter da1;
            SqlDataAdapter da2;
            SqlDataAdapter da3;
            SqlDataAdapter da4;
            Invoice810 ds810 = new Invoice810();
            HondaMPL.HondaMPL dsMpl = new HondaMPL.HondaMPL();
            RelDiff dsRd = new RelDiff();
            Inbound856 ds856 = new Inbound856();
            MemoryStream oStream = null;

            if (reportname.ToLower() == "outbound810")
            {
                string reportPath = HttpContext.Current.Server.MapPath("Outbound810Rept.rpt");
                objreport.Load(reportPath);

                da1 = new SqlDataAdapter("select * from EDI10800", connStr);
                da2 = new SqlDataAdapter("select * from EDI10810", connStr);

                da1.Fill(ds810.EDI10800);
                da2.Fill(ds810.EDI10810);
            }
            else if (reportname.ToLower() == "hondampl")
            {
                string reportPath = HttpContext.Current.Server.MapPath("HondaMPLRept.rpt");
                objreport.Load(reportPath);

                da1 = new SqlDataAdapter("select * from EDI60050", connStr);
                da2 = new SqlDataAdapter("select * from EDI60055", connStr);
                da3 = new SqlDataAdapter("select * from EDI60060", connStr);
                da4 = new SqlDataAdapter("select * from EDI60065", connStr);

                da1.Fill(dsMpl.EDI60050);
                da2.Fill(dsMpl.EDI60055);
                da3.Fill(dsMpl.EDI60060);
                da4.Fill(dsMpl.EDI60065);
            }
            else if (reportname.ToLower() == "inbound856" || reportname.ToLower() == "steelreceiving")
            {
                //sql query for the Inbound856
                string sqlHdr = @"SELECT EDI40020.*, IV00101.ITMGEDSC FROM EDI40020 LEFT OUTER JOIN
                      IV00101 ON EDI40020.Cust_Part_Num = IV00101.ITEMNMBR WHERE (ISNULL(EDI40020.{0}, 'N') <> 'Y')";
                string sqlDtl = @"SELECT EDI40025.*, ISNULL(EDI40029.Cust_Heat_Num, '') AS Cust_Heat_Num FROM EDI40025 LEFT OUTER JOIN
                      EDI40029 ON EDI40025.Mill_Heat_Num = EDI40029.Mill_Heat_Num INNER JOIN
                      EDI40020 ON EDI40025.Vendor_Order = EDI40020.Vendor_Order AND EDI40025.BOL_Num = EDI40020.BOL_Num AND 
                      EDI40025.Cust_Part_Num = EDI40020.Cust_Part_Num WHERE (ISNULL(EDI40020.{0}, 'N') <> 'Y')
                      ORDER BY EDI40025.Vendor_Order, EDI40025.BOL_Num, EDI40025.Cust_Part_Num, EDI40025.Bundle_Serial_Num, EDI40025.Mill_Heat_Num";
                string pname = string.Empty;
                if (reportname.ToLower() == "inbound856")
                {
                    string reportPath = HttpContext.Current.Server.MapPath("Inbound856.rpt");
                    pname = "Print_In_856";
                    objreport.Load(reportPath);
                }
                else
                {
                    string reportPath = HttpContext.Current.Server.MapPath("Inbound856Receiving.rpt");
                    pname = "Print_Steel_Rcv";
                    objreport.Load(reportPath);

                    ArrayList al = new ArrayList();
                    Inbound856.EDI40025Row prev = null;
                    foreach (Inbound856.EDI40025Row dr in ds856.EDI40025.Rows)
                    {
                        if (prev == null ||
                            prev.Vendor_Order.Trim() != dr.Vendor_Order.Trim() ||
                            prev.BOL_Num.Trim() != dr.BOL_Num.Trim() ||
                            prev.Cust_Part_Num.Trim() != dr.Cust_Part_Num.Trim())
                            al.Clear();

                        if (al.Contains(dr.Cust_Heat_Num.Trim()))
                            dr.Cust_Heat_Num = "";
                        else
                            al.Add(dr.Cust_Heat_Num.Trim());
                        prev = dr;
                    }
                }
                da1 = new SqlDataAdapter(string.Format(sqlHdr, pname), connStr);
                da2 = new SqlDataAdapter(string.Format(sqlDtl, pname), connStr);

                da1.Fill(ds856.EDI40020);
                da2.Fill(ds856.EDI40025);
            }

            else if (reportname.ToLower() == "releasedifference")
            {
                string reportPath = HttpContext.Current.Server.MapPath("ReleaseDiff.rpt");
                objreport.Load(reportPath);

                da1 = new SqlDataAdapter("select * from EDI40056", connStr);
                da1.Fill(dsRd.EDI40056);
            }

            try
            {
                if (reportname.ToLower() == "outbound810")
                {
                    objreport.SetDataSource(ds810);
                }

                else if (reportname.ToLower() == "hondampl")
                {
                    objreport.SetDataSource(dsMpl);

                    objreport.OpenSubreport("MplCntrs").SetDataSource(dsMpl);
                    objreport.OpenSubreport("MplLotNumbers").SetDataSource(dsMpl);
                }

                else if (reportname.ToLower() == "inbound856" || reportname.ToLower() == "steelreceiving")
                {
                    objreport.SetDataSource(ds856);
                }
                else if (reportname.ToLower() == "releasedifference")
                {
                    objreport.SetDataSource(dsRd);
                }

                //Export to excel
                string dirPath = HttpContext.Current.Server.MapPath("~/ReportsToExcel");
                // Check for Directory, If not exist, then create it  
                if (!Directory.Exists(dirPath))
                {
                    Directory.CreateDirectory(dirPath);
                }
                string sfilname = reportname.ToLower() + "_" + DateTime.Now.ToString("dd-MM-yyyy-HH-mm-ss-tt");
                sfilname = dirPath + "/" + sfilname;
                objreport.ExportToDisk(ExportFormatType.Excel, sfilname + ".xls");

                oStream = (MemoryStream)objreport.ExportToStream(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat);

                return sfilname;
            }
            catch (Exception ex)
            {

                ObjMasterClass.WriteLogToFile(ex);
                return "error";
            }
        }
        catch (Exception ex)
        {
            ObjMasterClass.WriteLogToFile(ex);
            return "error";
        }
    }
}
