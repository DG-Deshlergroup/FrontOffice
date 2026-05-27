using System;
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
using FrontOffice.Components;

namespace FrontOffice.Edi
{
    public partial class frmmapfilemaintxml : System.Web.UI.Page
    {
        MasterClass ObjMasterClass = new MasterClass();

        protected System.Data.SqlClient.SqlConnection cn;
        protected System.Data.DataSet dsTs = new System.Data.DataSet();
        protected System.Data.DataTable MapTable = new System.Data.DataTable();
        protected System.Web.UI.WebControls.Label lblSegId;


        SqlDataAdapter da;
        DataSet ds;

        //***************************************************************************************************************

        public string IntchgHdrType
        {
            set { ViewState["IntchgHdrType"] = value; }
            get
            {
                return (ViewState["IntchgHdrType"] == null) ? "ISA" : ViewState["IntchgHdrType"].ToString();
            }
        }

        public DataSet DsTb
        {
            set { ViewState["DsTb"] = value; }
            get
            {
                if (ViewState["DsTb"] == null)
                    ViewState["DsTb"] = new DataSet();
                return (DataSet)ViewState["DsTb"];
            }
        }

        protected void Page_Load(object sender, System.EventArgs e)
        {
            this.Form.Action = Request.RawUrl;

            if (!IsPostBack)                    // first time is false..
            {
                BindTpId();

                string tp = Request.QueryString["Tp"];
                if (tp != null && tp.Trim() != "")
                {
                    for (int i = 1; i < TpId.Items.Count; i++)
                    {
                        if (TpId.Items[i].Value.Trim().Equals(tp.Trim()))
                        {
                            TpId.SelectedIndex = i;

                            BindMapLookup();        // sam new 12/21/2016 to bind Trans Set

                            BindAll(0);
                        }
                    }
                }
            }
            
            headerTitle.InnerHtml = "FrontOffice - <a href='../Home.aspx' class='lnkhover'>Home</a> > <a href='frmTradingPartnerList.aspx' class='lnkhover'>EDI Trading Partner</a> > Inbound Map";
            //lnkEDI.Attributes.Add("Style", "border-radius:5px;background-color:#0E469F;box-shadow:0 1px 2px 0 rgba(0, 0, 0, 0.7);font-weight:bold;font-size:13px;");
            //ulEDI.Attributes.Add("Style", "display:block;");
            //EDI.Attributes.Add("class", "arrow-up active");
            string returnURL = System.Configuration.ConfigurationSettings.AppSettings["inboundmap"];
            HttpContext.Current.Session["returnURL"] = returnURL;
        }



        //***************************************************************************************************************	

        private void BindTpId()
        {
            string SQL = "select Tp_Id from EDI00100";
            TpId.DataSource = Vit.getArrayList(SQL, "-Select One-");
            TpId.DataBind();

            BindMapLookup();

        }

        private void BindMapLookup()
        {
            try
            {
                string hdrType = Vit.GetScalar(@"SELECT Intchg_Hdr_Type FROM EDI00100 WHERE Tp_Id = '" + TpId.SelectedItem.Value.Trim() + @"'");

                string sqcmd = "";
                if (hdrType == "ISA")
                    sqcmd = "SELECT DISTINCT Trans_Set_Id FROM EDI40000 WHERE Tp_Id = '" + TpId.SelectedItem.Value.Trim() + "'";
                else
                    sqcmd = "SELECT DISTINCT Trans_Set_Id FROM EDI40001 WHERE Tp_Id = '" + TpId.SelectedItem.Value.Trim() + "'";

                MapLookup.DataSource = Vit.getArrayList(sqcmd, "-Select One-");
                MapLookup.DataBind();
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }

        }

        private void BindVersionNo()
        {
            try
            {
                if (TpId.SelectedIndex > 0)
                {
                    string hdrType = Vit.GetScalar(@"SELECT Intchg_Hdr_Type FROM EDI00100 WHERE Tp_Id = '" + TpId.SelectedItem.Value.Trim() + @"'");

                    string SQL = "SELECT DISTINCT Version_No FROM EDI00130";
                    if (hdrType == "ISA")
                        SQL += @" WHERE (EDI00130.Version_No LIKE '[0-9]%')";
                    if (hdrType == "UNB")
                        SQL += @" WHERE (EDI00130.Version_No LIKE '[a-z]%')";

                    VersionNo.DataSource = Vit.getArrayList(SQL, "-Select One-");
                    VersionNo.DataBind();
                }
                else
                    VersionNo.Items.Clear();
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        private void BindTransSetId()
        {
            try
            {
                if (TpId.SelectedIndex > 0 && VersionNo.SelectedIndex > 0)
                {
                    string SQL = @"select Trans_Set_Id from EDI00130 where Version_No = '" + VersionNo.SelectedItem.Value + @"'";
                    TransSetId.DataSource = Vit.getArrayList(SQL, "-Select One-");
                    TransSetId.DataBind();
                }
                else
                {
                    TransSetId.Items.Clear();
                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        //***************************************************************************************************************


        #region Web Form Designer generated code
        override protected void OnInit(EventArgs e)
        {
            //this.banner.TOCClick += new FrontOffice.UserControls.Banner.TOCClickHandler(this.banner_TOCClick);
            //
            // CODEGEN: This call is required by the ASP.NET Web Form Designer.
            //
            InitializeComponent();
            this.cn.ConnectionString = System.Configuration.ConfigurationSettings.AppSettings["cn.ConnectionString"];
            base.OnInit(e);
        }

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.cn = new System.Data.SqlClient.SqlConnection();
            this.btnSave.Click += new System.Web.UI.ImageClickEventHandler(this.btnSave_Click);
            this.btnClear.Click += new System.Web.UI.ImageClickEventHandler(this.btnClear_Click);
            this.btnDelete.Click += new System.Web.UI.ImageClickEventHandler(this.btnDelete_Click);
            // this.btnCopyMap.Click += new System.Web.UI.ImageClickEventHandler(this.btnCopyMap_Click);

        }
        #endregion

        protected void TpId_SelectedIndexChanged(object sender, System.EventArgs e)
        {
            BindMapLookup();                // sam added new 1/27/2011
            BindAll(0); //Version No
        }

        protected void VersionNo_SelectedIndexChanged(object sender, System.EventArgs e)
        {
            BindAll(1); //transactionSetId
        }

        protected void TransSetId_SelectedIndexChanged(object sender, System.EventArgs e)
        {
            BindAll(2);
        }

        private void BindAll(int level)
        {
            switch (level)
            {
                case 0:
                    BindVersionNo();
                    goto case 1;
                case 1:
                    BindTransSetId();
                    goto case 2;
                case 2:
                    GetTransSet();
                    break;
            }
        }


        private void GetTransSet()
        {
            try
            {
                tblEdit.Controls.Clear();
                tblTables.Controls.Clear();

                tsrowHdn.Value = "";
                tbrowHdn.Value = "";

                IntchgHdrType = "";

                dsTs.Tables.Clear();
                DsTb.Tables.Clear();

                if (TpId.SelectedIndex >= 0 && VersionNo.SelectedIndex > 0 && TransSetId.SelectedIndex > 0)
                {
                    IntchgHdrType = !CheckElemType(TransSetId.SelectedItem.Text.Trim()) ? "UNB" : "ISA";

                    SelectTransSet();
                    SelectMap();
                    BuildTrans();
                    GetTableColumns();
                    BuildTables();
                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        //***************************************************************************************************************

        private void SelectTransSet()
        {
            try
            {
                string SQL;
                if (this.IntchgHdrType == "UNB")
                    SQL = @"SELECT DISTINCT EDI00130.Seg_Id, EDI00140.Elem_Num, EDI00140.Elem_Id, EDI00155.Elem_Name, EDI00155.Elem_Type, "
                        + @"EDI00141.Sub_Elem_No, EDI00141.Sub_Elem_Id, SUB_ELEM.Elem_Name AS Sub_Elem_Name, SUB_ELEM.Elem_Type AS Sub_Elem_Type "
                        + @"FROM EDI00130 INNER JOIN EDI00140 "
                        + @"ON EDI00130.Version_No = EDI00140.Version_No "
                        + @"AND EDI00130.Seg_Id = EDI00140.Seg_Id INNER JOIN EDI00155 "
                        + @"ON EDI00140.Elem_Id = EDI00155.Elem_Id LEFT OUTER JOIN EDI00141 "
                        + @"ON EDI00155.Elem_Id = dbo.EDI00141.Comp_Id LEFT OUTER JOIN EDI00155 SUB_ELEM "
                        + @"ON dbo.EDI00141.Sub_Elem_Id = SUB_ELEM.Elem_Id "
                        + @"WHERE (EDI00130.Trans_Set_Id = '" + TransSetId.SelectedItem.Value
                        + @"') AND (EDI00130.Version_No = '" + VersionNo.SelectedItem.Value
                        + @"') ORDER BY dbo.EDI00130.Seg_Id, dbo.EDI00140.Elem_Num, dbo.EDI00141.Sub_Elem_No";
                else
                    SQL = @"SELECT DISTINCT EDI00130.Seg_Id, EDI00140.Elem_Num, EDI00140.Elem_Id, EDI00155.Elem_Name, EDI00155.Elem_Type "
                        + @"FROM EDI00130 INNER JOIN EDI00140 "
                        + @"ON EDI00130.Version_No = EDI00140.Version_No "
                        + @"AND EDI00130.Seg_Id = EDI00140.Seg_Id INNER JOIN EDI00155 "
                        + @"ON EDI00140.Elem_Id = EDI00155.Elem_Id "
                        + @"WHERE (EDI00130.Trans_Set_Id = '" + TransSetId.SelectedItem.Value
                        + @"') AND (EDI00130.Version_No = '" + VersionNo.SelectedItem.Value
                        + @"') ORDER BY EDI00130.Seg_Id, EDI00140.Elem_Num";


                SqlDataAdapter cmd = new SqlDataAdapter(SQL, cn);
                cmd.Fill(dsTs, "Dict");
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        //***************************************************************************************************************

        private void BuildTrans()
        {
            string segment = null;
            string element = null;
            string elemName = null;
            string elemType = null;
            Table subTbl = null;

            try
            {
                foreach (DataRow dr in dsTs.Tables["Dict"].Rows)
                {
                    string[] excludeSeg = new string[] { "GS", "ST", "ISA", "UNB", "UNH" };
                    bool exclude = false;
                    for (int i = 0; i < excludeSeg.Length; i++)
                    {
                        if (excludeSeg[i].Equals(Vit.GetFieldValue(dr, "Seg_Id")))
                            exclude = true;
                    }
                    if (exclude)
                        continue;

                    if (segment == null || !segment.Equals(Vit.GetFieldValue(dr, "Seg_Id")))
                    {
                        segment = Vit.GetFieldValue(dr, "Seg_Id");
                        GroupHeader(tblEdit, segment);
                        element = null;
                    }

                    if (element == null || !element.Equals(Vit.GetFieldValue(dr, "Elem_Num")))
                    {
                        element = Vit.GetFieldValue(dr, "Elem_Num");
                        elemName = Vit.GetFieldValue(dr, "Elem_Name");
                        elemType = Vit.GetFieldValue(dr, "Elem_Type");
                        TableCell[] cells = BuildCells(new string[] { element, elemName, elemType });
                        cells[1].Width = Unit.Percentage(100);
                        AddRow(tblEdit, CreateRow("tsrow_D_" + segment + "_" + element), cells);
                        MapInfo(segment, element, "", elemType);
                    }

                    if (this.IntchgHdrType == "UNB" && Vit.GetFieldValue(dr, "Sub_Elem_No") != "")
                    {
                        string subElem = Vit.GetFieldValue(dr, "Sub_Elem_No");
                        string subElemName = Vit.GetFieldValue(dr, "Sub_Elem_Name");
                        string subElemType = Vit.GetFieldValue(dr, "Sub_Elem_Type");
                        subTbl = BuildSubTable();
                        TableCell[] subCells = BuildCells(new string[] { subElem, subElemName, subElemType });
                        subCells[1].Width = Unit.Percentage(100);
                        AddRow(subTbl, CreateRow("tsrow_D_" + segment + "_" + element + "_" + subElem), subCells);
                        MapInfo(segment, element, subElem, subElemType);
                    }
                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        //**************************************************************************************************************		

        private TableCell[] BuildCells(string[] values)
        {
            TableCell[] cells = new TableCell[values.Length];
            for (int i = 0; i < values.Length; i++)
            {
                TableCell tc = new TableCell();
                tc.Text = values[i];
                cells[i] = tc;
            }
            return cells;
        }

        private TableRow CreateRow(string rowId)
        {
            TableRow tr = CreateRowId(rowId);
            AddOnMouseAttr(tr);
            return tr;
        }
        private TableRow CreateRowId(string rowId)
        {
            TableRow tr = new TableRow();
            tr.ID = rowId;
            return tr;
        }

        private TableRow AddOnMouseAttr(TableRow tr)
        {
            tr.Style.Add("Cursor", "pointer");
            tr.Attributes.Add("onclick", "OnClickElem()");
            tr.Attributes.Add("onmouseover", "OnMouseOver()");
            tr.Attributes.Add("onmouseout", "OnMouseOut()");
            return tr;
        }

        private TableRow AddRow(Table tbl, TableRow tr, TableCell[] cells)
        {
            tr.Font.Underline = true;
            tr.Cells.AddRange(cells);
            tbl.Rows.Add(tr);
            return tr;
        }

        private Table BuildSubTable()
        {
            Table tbl = new Table();
            tbl.Width = Unit.Percentage(100);
            tbl.CssClass = "map";
            tbl.CellSpacing = 1;
            tbl.CellPadding = 1;
            tbl.BorderWidth = 0;

            TableCell[] cells = BuildCells(new string[] { "", "" });
            cells[1].ColumnSpan = 2;
            cells[1].Controls.Add(tbl);

            AddRow(tblEdit, new TableRow(), cells);
            return tbl;
        }

        private void SelectMap()
        {
            try
            {
                string SQL;
                if (this.IntchgHdrType == "UNB")
                {
                    SQL = @"SELECT Seg_Id, Elem_Num, Sub_Elem_No, Elem_Code, Seq_No, Column_Name, Column_Name_Desc, Column_Name_Ref, Elem_Num_Ref,  Sub_Elem_No_Ref, Add_Qlf "
                        + @"FROM EDI40001 "
                        + @"WHERE (Tp_Id = '" + TpId.SelectedItem.Value
                        + @"') AND (Trans_Set_Id = '" + TransSetId.SelectedItem.Value
                        + @"') AND (Version_No = '" + VersionNo.SelectedItem.Value
                        + @"')";
                }
                else
                {
                    SQL = @"SELECT Seg_Id, Elem_Num, Elem_Code, Seq_No, Column_Name, Column_Name_Desc, Elem_Num_Ref, Column_Name_Ref, Add_Qlf "
                        + @"FROM EDI40000 "
                        + @"WHERE (Tp_Id = '" + TpId.SelectedItem.Value
                        + @"') AND (Trans_Set_Id = '" + TransSetId.SelectedItem.Value
                        + @"') AND (Version_No = '" + VersionNo.SelectedItem.Value
                        + @"')";
                }
                SqlDataAdapter cmd = new SqlDataAdapter(SQL, cn);
                MapTable = Vit.GetDataRecords(cmd);
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        private void MapInfo(string segment, string element, string subElem, string elemType)
        {
            try
            {
                Table mt = BuildSubTable();
                string newId = "tsrow_" + segment + "_" + element;

                if (subElem != null && subElem != "")
                    newId = newId + "_" + subElem;

                BuildMapInfo(mt, newId, segment, element, subElem, "", "", elemType);
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        //==========================================================================================================

        private void BuildMapInfo(Table mt, string newId, string seg, string elem, string sub, string elemRef, string subRef, string type)
        {
            try
            {
                string filter = @"Seg_Id = '" + seg + @"' AND Elem_Num = '" + elem + @"'";
                if (this.IntchgHdrType == "UNB")
                {
                    filter += @" AND Sub_Elem_No = '" + sub + @"'";
                    if (type == "REF")
                        filter += @" AND Elem_Num_Ref = '" + elemRef + @"' AND Sub_Elem_No_Ref = '" + subRef + @"'";
                }
                else if (type == "REF")
                    filter += @" AND Elem_Num_Ref = '" + elemRef + @"'";

                DataRow[] mapdrs = MapTable.Select(filter);
                foreach (DataRow mapdr in mapdrs)
                {
                    string ecode = Vit.GetFieldValue(mapdr, "Elem_Code");
                    string cname = Vit.GetFieldValue(mapdr, "Column_Name");
                    string cnameRef = Vit.GetFieldValue(mapdr, "Column_Name_Ref");
                    string cnameDesc = Vit.GetFieldValue(mapdr, "Column_Name_Desc");
                    string qlf = Vit.GetFieldValue(mapdr, "Add_Qlf");
                    string eref = Vit.GetFieldValue(mapdr, "Elem_Num_Ref");
                    string seref = "";

                    if (this.IntchgHdrType == "UNB")
                        seref = Vit.GetFieldValue(mapdr, "Sub_Elem_No_Ref");

                    switch (type)
                    {
                        case "REF":
                            if (cnameRef != string.Empty)
                                AddMapRow(mt, newId, cnameRef, ecode, elem, sub, qlf);
                            break;
                        case "ID":
                            if (cnameDesc != string.Empty && ecode != string.Empty)
                                AddMapRow(mt, newId, cnameDesc, ecode, "", "", qlf);
                            break;
                        default:
                            if (cname != string.Empty)
                                AddMapRow(mt, newId, cname, "", "", "", qlf);

                            if (eref != string.Empty)
                            {
                                if (this.IntchgHdrType == "UNB")
                                    BuildMapInfo(mt, newId, seg, eref, seref, elem, sub, "REF");
                                else
                                    BuildMapInfo(mt, newId, seg, eref, "", elem, "", "REF");
                            }
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        private bool CheckElemType(string elemType)
        {
            try
            {
                Int32.Parse(elemType);
            }
            catch
            {
                return false;
            }
            return true;
        }

        private bool RowExist(Table mt, string columnName, string elemCode, string elemRef, string subRef, string qlf)
        {
            foreach (TableRow tr in mt.Rows)
            {
                bool[] flags = new Boolean[5];
                for (int i = 0; i < flags.Length; i++)
                    flags[i] = false;

                foreach (TableCell tc in tr.Cells)
                {
                    foreach (Control c in tc.Controls)
                    {
                        if (c != null && c.ID != null)
                        {
                            string[] id = c.ID.Split(new char[] { '_' });
                            if (id.Length > 1 && id[0] == "tsrow")
                            {
                                switch (id[id.Length - 1])
                                {
                                    case "0":
                                        if (((HtmlInputText)c).Value == columnName)
                                            flags[0] = true;
                                        break;
                                    case "1":
                                        if (((HtmlInputText)c).Value == elemCode)
                                            flags[1] = true;
                                        break;
                                    case "2":
                                        if (((HtmlInputText)c).Value == elemRef)
                                            flags[2] = true;
                                        break;
                                    case "3":
                                        if (((HtmlInputText)c).Value == subRef)
                                            flags[3] = true;
                                        break;
                                    case "4":
                                        if (((HtmlInputText)c).Value == qlf)
                                            flags[4] = true;
                                        break;
                                }
                            }

                        }
                    }
                }
                if (flags[0] && flags[1] && flags[2] && flags[3] && flags[4])
                    return true;
            }
            return false;
        }

        private void AddMapRow(Table mt, string newId, string columnName, string elemCode, string elemRef, string subRef, string qlf)
        {
            try
            {
                if (RowExist(mt, columnName, elemCode, elemRef, subRef, qlf))
                    return;
                TableRow trmap = new TableRow();
                string trmapId = newId + "_" + mt.Rows.Count;

                TableCell tcmapb = new TableCell();
                HtmlImage DeleteButton = new HtmlImage();
                DeleteButton.Src = "../images/mapdelete.gif";
                DeleteButton.Attributes.Add("class", "buttons");
                DeleteButton.Attributes.Add("onclick", "DeleteRow(this)");
                tcmapb.Controls.Add(DeleteButton);
                trmap.Cells.Add(tcmapb);

                string[] val = new String[] { columnName, elemCode, elemRef, subRef, qlf };
                TableCell[] tcmap = new TableCell[5];
                for (int i = 0; i < tcmap.Length; i++)
                {
                    tcmap[i] = new TableCell();
                    tcmap[i].Controls.Add(NewHtmlTextBox(string.Format("{0}_{1}", trmapId, i), val[i]));
                }

                trmap.Cells.AddRange(tcmap);
                mt.Rows.Add(trmap);
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        private HtmlInputText NewHtmlTextBox(string id, string val)
        {
            HtmlInputText newTxt = new HtmlInputText();
            newTxt.Value = val;
            newTxt.ID = id;
            newTxt.Style.Add("width", "100%");
            newTxt.Style.Add("BORDER-TOP-STYLE", "none");
            newTxt.Style.Add("BORDER-RIGHT-STYLE", "none");
            newTxt.Style.Add("BORDER-LEFT-STYLE", "none");
            newTxt.Style.Add("BORDER-BOTTOM-STYLE", "none");
            newTxt.Style.Add("background-color", "#E4E6F3");
            newTxt.Style.Add("font-size", "9pt");
            newTxt.Style.Add("font-family", "Arial");
            newTxt.Attributes.Add("readOnly", "true");
            return newTxt;
        }

        private void GetTableColumns()
        {
            try
            {
                string SQL = @"SELECT Seg_Id, Column_Name FROM EDI60000 "
                    + @"WHERE (Trans_Set_Id = '" + TransSetId.SelectedItem.Value
                    + @"') ORDER BY Seg_Id";
                DataTable tbl = Vit.GetDataRecords(SQL);
                if (tbl != null && tbl.Rows.Count > 0)
                    DsTb.Tables.Add(tbl);
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        //*********************************************************************************	

        private void BuildTables()
        {
            string[] excludeCol = new string[] { "" };

            string prev_seg = "";
            try
            {
                foreach (DataTable dt in DsTb.Tables)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        string seg = Vit.GetFieldValue(dr, "Seg_Id");
                        string columnName = Vit.GetFieldValue(dr, "Column_Name");

                        bool exclude = false;
                        for (int i = 0; i < excludeCol.Length; i++)
                        {
                            if (excludeCol[i].Equals(columnName))
                                exclude = true;
                        }
                        if (!exclude)
                        {
                            if (seg != "" && prev_seg != seg)
                            {
                                TableRow r = CreateRowId("tbrow_H" + "_" + seg);

                                TableCell c = new TableCell();
                                c.Text = seg;
                                c.ColumnSpan = 3;
                                c.HorizontalAlign = HorizontalAlign.Center;

                                r.Cells.Add(c);
                                r.CssClass = "head";
                                tblTables.Rows.Add(r);
                            }

                            TableRow tr = CreateRow("tbrow" + "_" + columnName);

                            TableCell tc0 = new TableCell();
                            tc0.ColumnSpan = 1;
                            tc0.Text = "&nbsp;";

                            if (ColumnSelected(columnName))
                            {
                                HtmlImage button = new HtmlImage();
                                button.Src = "../images/mapcheck.gif";
                                tc0.Controls.Add(button);
                            }

                            TableCell tc1 = new TableCell();
                            tc1.Font.Underline = true;
                            tc1.Text = columnName;
                            tc1.ColumnSpan = 2;

                            tr.Cells.AddRange(new TableCell[] { tc0, tc1 });
                            tblTables.Rows.Add(tr);

                            prev_seg = seg;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        private bool ColumnSelected(string columnName)
        {
            string filter = @"Column_Name = '" + columnName +
                @"' OR Column_Name_Desc = '" + columnName +
                @"' OR Column_Name_Ref = '" + columnName +
                @"'";

            DataRow[] rows = MapTable.Select(filter);
            if (rows != null && rows.Length > 0)
                return true;
            return false;
        }

        private void GroupHeader(Table tb, string headerName)
        {
            TableCell tc = new TableCell();
            tc.Text = headerName;
            tc.ColumnSpan = 4;
            tc.HorizontalAlign = HorizontalAlign.Center;

            TableRow tr = new TableRow();
            tr.Cells.Add(tc);
            tr.CssClass = "head";
            tr.ID = "tsrow_D_" + headerName;
            tb.Rows.Add(tr);
        }

        //****************************************************************************************************************		

        private void btnSave_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            try
            {
                DataTable dt = GetSelection();
                if (DeleteMap())
                {
                    // Create Table That will hold last seq. number
                    DataTable map = CreateMapTable();
                    foreach (DataRow dr in dt.Rows)
                    {
                        string seg = Vit.GetFieldValue(dr, "Seg_Id");
                        string enumb = Vit.GetFieldValue(dr, "Elem_Num");
                        string senumb = Vit.GetFieldValue(dr, "Sub_Elem_No");
                        string ecode = Vit.GetFieldValue(dr, "Elem_Code");
                        string cname = Vit.GetFieldValue(dr, "Column_Name");
                        string nref = Vit.GetFieldValue(dr, "Elem_Num_Ref");
                        string sref = Vit.GetFieldValue(dr, "Sub_Elem_No_Ref");
                        string qlf = Vit.GetFieldValue(dr, "Add_Qlf");

                        foreach (DataTable tab in DsTb.Tables)
                        {
                            foreach (DataRow row in tab.Rows)
                            {
                                string columnName = Vit.GetFieldValue(row, "Column_Name");
                                if (columnName.Equals(cname))
                                {
                                    switch (GetCase(ecode, cname, nref))
                                    {
                                        case "RF":
                                            InsertMap(seg, nref, sref, ecode, map, "", "", cname, enumb, senumb, qlf);
                                            InsertMap(seg, enumb, senumb, "", map, "", "", "", nref, sref, "");
                                            break;
                                        case "ID":
                                            InsertMap(seg, enumb, senumb, ecode, map, "", cname, "", "", "", qlf);
                                            break;
                                        case "RG":
                                            InsertMap(seg, enumb, senumb, "", map, cname, "", "", "", "", qlf);
                                            break;
                                    }
                                }
                            }
                        }
                    }
                    GetTransSet();
                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        //***************************************************************************************************************		

        private bool DeleteMap()
        {
            try
            {
                // delete old map
                string table = "EDI40000";
                if (this.IntchgHdrType == "UNB")
                    table = "EDI40001";

                string SQL = @"DELETE FROM " + table + " WHERE (Tp_Id = '" + TpId.SelectedItem.Value +
                    @"') AND (Version_No = '" + VersionNo.SelectedItem.Value +
                    @"') AND (Trans_Set_Id = '" + TransSetId.SelectedItem.Value +
                    @"')";
                return Vit.UpdateDB(SQL);
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
                return false;
            }
        }

        //***************************************************************************************************************

        private bool InsertMap(string seg, string enumb, string senumb, string ecode, DataTable map, string cname, string cdesc, string cref, string eref, string sref, string qlf)
        {
            try
            {
                int seq = FindNextSeq(seg, enumb, senumb, ecode, map, cname, cdesc, cref, eref, sref, qlf);
                if (seq > 0)
                {
                    string QT = @"','";
                    string SQL;
                    if (this.IntchgHdrType == "UNB")
                        SQL = @"INSERT INTO EDI40001 VALUES ('" +
                            TpId.SelectedItem.Value + QT +
                            VersionNo.SelectedItem.Value + QT +
                            TransSetId.SelectedItem.Value + QT +
                            seg + QT + enumb + QT + senumb + QT + ecode + @"'," +
                            seq + @",'" + cname + QT +
                            cdesc + QT + cref + QT + eref + QT + sref + QT + qlf + @"')";
                    else
                        SQL = @"INSERT INTO EDI40000 VALUES ('" +
                            TpId.SelectedItem.Value + QT +
                            VersionNo.SelectedItem.Value + QT +
                            TransSetId.SelectedItem.Value + QT +
                            seg + QT + enumb + QT + ecode + @"'," +
                            seq + @",'" + cname + QT +
                            cdesc + QT + cref + QT + eref + QT + qlf + @"')";

                    return Vit.UpdateDB(SQL);
                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
                return false;
            }
            return false;
        }

        //*************************************************************************************************************		

        private DataTable GetSelection()
        {
            DataTable dtTempMap = new DataTable("TempMap");
            CreateCommonColumns(dtTempMap);

            for (int i = 0; i < Request.Params.Count; i++)
            {
                string[] key = Request.Params.GetKey(i).Split(new char[] { '_' });

                if (key[0].Equals("tsrow") && key.Length >= 5)
                {
                    string seg = key[1];
                    string elemNo = key[2];
                    string subElemNo = "";
                    int seq = 0;
                    string field = "";
                    if (key.Length == 6)
                    {
                        subElemNo = key[3];
                        seq = Int32.Parse(key[4]);
                        field = key[5];
                    }
                    else
                    {
                        seq = Int32.Parse(key[3]);
                        field = key[4];
                    }

                    string[] vals = Request.Params.GetValues(i);
                    if (vals[0] != null && vals[0].Trim() != "")
                    {
                        DataRow dr = FindRow(dtTempMap, seg, elemNo, subElemNo, seq);
                        switch (field)
                        {
                            case "0":
                                dr["Column_Name"] = vals[0];
                                break;
                            case "1":
                                dr["Elem_Code"] = vals[0];
                                break;
                            case "2":
                                dr["Elem_Num_Ref"] = vals[0];
                                break;
                            case "3":
                                dr["Sub_Elem_No_Ref"] = vals[0];
                                break;
                            case "4":
                                dr["Add_Qlf"] = vals[0];
                                break;
                        }
                    }
                }
            }
            return dtTempMap;
        }

        //***************************************************************************************************************		

        private DataTable CreateMapTable()
        {
            DataTable dtMap = new DataTable("dtMap");
            CreateCommonColumns(dtMap);
            CreateColumn(dtMap, "Column_Name_Desc", "System.String", 30);
            CreateColumn(dtMap, "Column_Name_Ref", "System.String", 30);
            return dtMap;
        }

        private void CreateCommonColumns(DataTable dt)
        {
            CreateColumn(dt, "Seg_Id", "System.String", 4);
            CreateColumn(dt, "Elem_Num", "System.String", 4);
            CreateColumn(dt, "Sub_Elem_No", "System.String", 2);
            CreateColumn(dt, "Elem_Code", "System.String", 4);
            CreateColumn(dt, "Seq_No", "System.Int32", 0);
            CreateColumn(dt, "Column_Name", "System.String", 30);
            CreateColumn(dt, "Elem_Num_Ref", "System.String", 4);
            CreateColumn(dt, "Sub_Elem_No_Ref", "System.String", 2);
            CreateColumn(dt, "Add_Qlf", "System.String", 4);
        }

        private void CreateColumn(DataTable dt, string columnName, string type, int maxLen)
        {
            DataColumn dc = dt.Columns.Add(columnName, Type.GetType(type));
            if (maxLen != 0)
                dc.MaxLength = maxLen;
        }

        private string GetCase(string ecode, string cname, string nref)
        {
            if (ecode != "" && cname != "" && nref != "")
                return "RF";
            if (ecode != "" && cname != "")
                return "ID";
            if (cname != "")
                return "RG";
            return "NA";
        }


        private DataRow FindRow(DataTable dt, string seg, string elemNo, string subElemNo, int seq)
        {
            string filter = @"Seg_Id            = '" + seg +
                @"' AND Elem_Num    = '" + elemNo +
                @"' AND Sub_Elem_No = '" + subElemNo +
                @"' AND Seq_No      = " + seq;

            DataRow[] mapdrs = dt.Select(filter);
            if (mapdrs != null && mapdrs.Length > 0)
            {
                return mapdrs[0];
            }
            else
            {
                DataRow dr = dt.NewRow();
                dr["Seg_Id"] = seg;
                dr["Elem_Num"] = elemNo;
                dr["Sub_Elem_No"] = subElemNo;
                dr["Seq_No"] = seq;
                dt.Rows.Add(dr);
                return dr;
            }
        }

        private int FindNextSeq(string seg, string enumb, string senumb, string ecode, DataTable map, string cname, string cdesc, string cref, string eref, string sref, string qlf)
        {
            string filter = @"Seg_Id = '" + seg +
                @"' AND Elem_Num  = '" + enumb +
                @"' AND Sub_Elem_No  = '" + senumb +
                @"' AND Elem_Code = '" + ecode +
                @"'";

            DataRow[] drs = map.Select(filter);
            if (drs != null && drs.Length > 0)
            {
                int index = -1;
                foreach (DataRow dr in drs)
                {
                    int seqnoRow = Int32.Parse(Vit.GetFieldValue(dr, "Seq_No"));
                    if (seqnoRow > index)
                        index = seqnoRow;

                    string cnameRow = Vit.GetFieldValue(dr, "Column_Name");
                    string cdescRow = Vit.GetFieldValue(dr, "Column_Name_Desc");
                    string crefRow = Vit.GetFieldValue(dr, "Column_Name_Ref");
                    string erefRow = Vit.GetFieldValue(dr, "Elem_Num_Ref");
                    string srefRow = Vit.GetFieldValue(dr, "Sub_Elem_No_Ref");
                    string qlfRow = Vit.GetFieldValue(dr, "Add_Qlf");
                    if (cname == cnameRow && cdesc == cdescRow && cref == crefRow && eref == erefRow && sref == srefRow && qlf == qlfRow)
                        return -1;
                }
                if (index > 0)
                {
                    index++;
                    CreateNextSeqRow(map, seg, enumb, senumb, ecode, index, cname, cdesc, cref, eref, sref, qlf);
                }
                return index;
            }
            else
            {
                CreateNextSeqRow(map, seg, enumb, senumb, ecode, 1, cname, cdesc, cref, eref, sref, qlf);
                return 1;
            }
        }


        private void CreateNextSeqRow(DataTable dt, string seg, string enumb, string senumb, string ecode, int seq, string cname, string cdesc, string cref, string eref, string sref, string qlf)
        {
            DataRow dr = dt.NewRow();
            dr["Seg_Id"] = seg;
            dr["Elem_Num"] = enumb;
            dr["Sub_Elem_No"] = senumb;
            dr["Elem_Code"] = ecode;
            dr["Seq_No"] = seq;
            dr["Column_Name"] = cname;
            dr["Column_Name_Desc"] = cdesc;
            dr["Column_Name_Ref"] = cref;
            dr["Elem_Num_Ref"] = eref;
            dr["Sub_Elem_No_Ref"] = sref;
            dr["Add_Qlf"] = qlf;
            dt.Rows.Add(dr);
        }

        private void btnDelete_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            try
            {
                DeleteMap();
                GetTransSet();
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        private void btnClear_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {

        }

        protected void btnCopyMap_Click(object sender, System.EventArgs e)
        {
            Response.Redirect("frmmapcopy.aspx?Bound=In");
        }

        protected void btnSpecialFields_Click(object sender, System.EventArgs e)
        {
            Response.Redirect("frmspecialfields.aspx?Tp=" + TpId.SelectedItem.Value.Trim());
        }


        //protected void btnLookup_Click(object sender, EventArgs e)
        //{
        //    GridView1.Visible = true;

        //    cn.Open();
        //    string tpid = TpId.SelectedItem.Value.Trim();

        //    string hdrType = Vit.GetScalar(@"SELECT Intchg_Hdr_Type FROM EDI00100 WHERE Tp_Id = '" + TpId.SelectedItem.Value.Trim() + @"'");
        //    string sqcmd = "";
        //    if (hdrType == "ISA")
        //        sqcmd = "SELECT DISTINCT Tp_Id, Version_No, Trans_Set_Id FROM EDI40000 WHERE Tp_Id = '" + tpid + "'";
        //    else
        //        sqcmd = "SELECT DISTINCT Tp_Id, Version_No, Trans_Set_Id FROM EDI40001 WHERE Tp_Id = '" + tpid + "'";

        //    SqlCommand sqlCommand = new SqlCommand(sqcmd, cn);

        //    da = new SqlDataAdapter(sqlCommand);
        //    ds = new DataSet();
        //    da.Fill(ds);

        //    GridView1.DataSource = ds;
        //    GridView1.DataBind();
        //    cn.Close();

        //}


        //protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    GridViewRow currRow = GridView1.SelectedRow;
        //    string tpn = currRow.Cells[1].Text;
        //    string vers = currRow.Cells[2].Text;
        //    string tset = currRow.Cells[3].Text;

        //    BindVersionNo();
        //    VersionNo.Text = vers;
        //    VersionNo.SelectedIndex = VersionNo.Items.IndexOf(VersionNo.Items.FindByText(vers));


        //    BindTransSetId();
        //    TransSetId.Text = tset;
        //    GetTransSet();

        //    GridView1.Visible = false;

        //}

        protected void MapLookup_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (TpId.SelectedIndex > 0 && MapLookup.SelectedIndex > 0)
                {
                    string hdrType = Vit.GetScalar(@"SELECT Intchg_Hdr_Type FROM EDI00100 WHERE Tp_Id = '" + TpId.SelectedItem.Value.Trim() + @"'");
                    string sqcmd = "";

                    BindVersionNo();

                    if (hdrType == "ISA")
                        sqcmd = "SELECT DISTINCT Version_No FROM EDI40000 WHERE Tp_Id = '" + TpId.SelectedItem.Value.Trim() + "' AND Trans_Set_Id = '" + MapLookup.SelectedItem.Value + "'";
                    if (hdrType == "UNB")
                        sqcmd = "SELECT DISTINCT Version_No FROM EDI40001 WHERE Tp_Id = '" + TpId.SelectedItem.Value.Trim() + "' AND Trans_Set_Id = '" + MapLookup.SelectedItem.Value + "'";

                    string vers = Vit.GetScalar(sqcmd);
                    vers = vers.PadRight(12);
                    VersionNo.Text = vers;
                    VersionNo.SelectedIndex = VersionNo.Items.IndexOf(VersionNo.Items.FindByText(vers));


                    string SQL = @"select Trans_Set_Id from EDI00130 where Version_No = '" + VersionNo.SelectedItem.Value + @"'";
                    TransSetId.DataSource = Vit.getArrayList(SQL, "-Select One-");
                    TransSetId.DataBind();

                    string tset = MapLookup.SelectedItem.Value;
                    TransSetId.Text = tset;
                    TransSetId.SelectedIndex = TransSetId.Items.IndexOf(TransSetId.Items.FindByText(tset));

                    GetTransSet();

                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }
    }
}