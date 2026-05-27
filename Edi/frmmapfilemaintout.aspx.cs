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
    public partial class frmmapfilemaintout : System.Web.UI.Page
    {
        MasterClass ObjMasterClass = new MasterClass();

        protected System.Data.SqlClient.SqlConnection cn;
        protected System.Data.DataSet dsTs = new System.Data.DataSet("dsTs");
        protected System.Data.DataSet dsTb = new System.Data.DataSet("dsTb");
        protected System.Data.DataSet dsMap = new System.Data.DataSet("dsMap");
        protected System.String[] arrMap = null;
        protected System.Data.DataTable MapTable = new System.Data.DataTable();

        SqlDataAdapter da;
        DataSet ds;


        public string IntchgHdrType
        {
            set { ViewState["IntchgHdrType"] = value; }
            get
            {
                return (ViewState["IntchgHdrType"] == null) ? "ISA" : ViewState["IntchgHdrType"].ToString();
            }
        }

        protected void Page_Load(object sender, System.EventArgs e)
        {
            this.Form.Action = Request.RawUrl;

            if (!IsPostBack)
            {
                ViewState["dsTs"] = dsTs;
                ViewState["dsTb"] = dsTb;
                ViewState["dsMap"] = dsMap;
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
            else
            {
                dsTs = (DataSet)ViewState["dsTs"];
                dsTb = (DataSet)ViewState["dsTb"];
                dsMap = (DataSet)ViewState["dsMap"];
            }

            headerTitle.InnerHtml = "FrontOffice - <a href='../Home.aspx' class='lnkhover'>Home</a> > <a href='frmTradingPartnerList.aspx' class='lnkhover'>EDI Trading Partner</a> > Outbound Map";
            //lnkEDI.Attributes.Add("Style", "border-radius:5px;background-color:#0E469F;box-shadow:0 1px 2px 0 rgba(0, 0, 0, 0.7);font-weight:bold;font-size:13px;");
            //ulEDI.Attributes.Add("Style", "display:block;");
            //EDI.Attributes.Add("class", "arrow-up active");
            string returnURL = System.Configuration.ConfigurationSettings.AppSettings["outboundmap"];
            HttpContext.Current.Session["returnURL"] = returnURL;
        }

        //***************************************************************************************************************	

        private void BindTpId()
        {
            string SQL = "select Tp_Id from EDI00100";
            TpId.DataSource = Vit.getArrayList(SQL, "-Select One-");
            TpId.DataBind();

            BindMapLookup();        // Sam - new procedure 01/30/2012

        }

        private void BindMapLookup()
        {
            try
            {
                string hdrType = Vit.GetScalar(@"SELECT Intchg_Hdr_Type FROM EDI00100 WHERE Tp_Id = '" + TpId.SelectedItem.Value.Trim() + @"'");

                string sqcmd = "";
                if (hdrType == "ISA")
                    sqcmd = "SELECT DISTINCT Trans_Set_Id FROM EDI40015 WHERE Tp_Id = '" + TpId.SelectedItem.Value.Trim() + "'";
                else
                    sqcmd = "SELECT DISTINCT Trans_Set_Id FROM EDI40016 WHERE Tp_Id = '" + TpId.SelectedItem.Value.Trim() + "'";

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
            //this.btnCopyMap.Click += new System.Web.UI.ImageClickEventHandler(this.btnCopyMap_Click);

        }
        #endregion

        protected void btnCopyMap_Click(object sender, System.EventArgs e)
        {
            Response.Redirect("frmmapcopy.aspx?Bound=Out");
        }

        protected void TpId_SelectedIndexChanged(object sender, System.EventArgs e)
        {
            BindMapLookup();        // sam new 1/30/2012
            BindAll(0);
        }

        protected void VersionNo_SelectedIndexChanged(object sender, System.EventArgs e)
        {
            BindAll(1);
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
            tblTs.Controls.Clear();
            tblTb.Controls.Clear();
            tblMap.Controls.Clear();
            GroupVerId.Text = "";
            FuncIdCode.Text = "";
            maprowHdn.Value = "";

            try
            {
                if (TpId.SelectedIndex >= 0 && VersionNo.SelectedIndex > 0 && TransSetId.SelectedIndex > 0)
                {
                    IntchgHdrType = !Vit.IsNumber(TransSetId.SelectedItem.Text.Trim()) ? "UNB" : "ISA";
                    string[] Areas = new string[] { "Header", "Detail", "Summary" }; // Transaction Set
                    RebuildDataSet(dsTs, Areas);
                    BuildTrans(Areas);

                    RebuildDataSet(dsMap, Areas);
                    BuildMap(Areas);

                    string[] tableNames;
                    if (TransSetId.SelectedValue.Trim() == "830" || TransSetId.SelectedValue.Trim() == "862")
                        tableNames = new string[] { "EDI70001", "EDI70002" };    // Vendor Rlse Hdr/Dtl Tables
                    else if (TransSetId.SelectedValue.Trim() == "846")
                        tableNames = new string[] { "EDI60100", "EDI60105" };    // Honda Inventory Advice 
                    else if (TransSetId.SelectedValue.Trim() == "810")
                        tableNames = new string[] { "EDI10020", "EDI10025" };    // 810 Outbound Invoice
                    else
                        tableNames = new string[] { "EDI10005", "EDI10010" };    // Invoice Hdr/Dtl Tables

                    RebuildDataSet(dsTb, tableNames);
                    BuildTables();

                    string ver = Vit.GetScalar(@"SELECT Group_Ver_Id FROM EDI40017 " +
                      "WHERE (Tp_Id = '" + TpId.SelectedItem.Value
                            + @"') AND (Version_No = '" + VersionNo.SelectedItem.Value
                            + @"') AND (Trans_Set_Id = '" + TransSetId.SelectedItem.Value
                            + @"')");
                    if (ver != null)
                        GroupVerId.Text = ver.Trim();


                    string fun = Vit.GetScalar(@"SELECT Func_Id_Code FROM EDI40018 " +
                        "WHERE (Trans_Set_Id = '" + TransSetId.SelectedItem.Value
                        + @"')");
                    if (fun != null)
                        FuncIdCode.Text = fun.Trim();
                }
                else
                {
                    RebuildDataSet(dsTs, null); // Clear
                    RebuildDataSet(dsTb, null);
                    RebuildDataSet(dsMap, null);
                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }
        //***************************************************************************************************************
        private void RebuildDataSet(DataSet dataSet, string[] tableNames)
        {
            try
            {
                dataSet.Tables.Clear();
                if (tableNames != null) // if null just clear
                {
                    switch (dataSet.DataSetName)
                    {
                        case "dsTs":
                            SelectTransSet(tableNames);
                            break;
                        case "dsTb":
                            SelectTableColumns(tableNames);
                            break;
                        case "dsMap":
                            SelectMap(tableNames);
                            break;
                    }
                }
                ViewState[dataSet.DataSetName] = dataSet;
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }
        //***************************************************************************************************************
        private void SelectTransSet(string[] Areas)
        {
            try
            {
                foreach (string area in Areas)
                {
                    string SQL;
                    if (this.IntchgHdrType == "UNB")
                    {
                        SQL = @"SELECT DISTINCT EDI00130.Seg_Pos, EDI00130.Seg_Id, EDI00140.Elem_Num, EDI00140.Elem_Id, EDI00155.Elem_Name, EDI00155.Elem_Type, "
                            + @"EDI00141.Sub_Elem_No, EDI00141.Sub_Elem_Id, SUB_ELEM.Elem_Name AS Sub_Elem_Name, SUB_ELEM.Elem_Type AS Sub_Elem_Type "
                            + @"FROM EDI00130 INNER JOIN EDI00140 "
                            + @"ON EDI00130.Version_No = EDI00140.Version_No "
                            + @"AND EDI00130.Seg_Id = EDI00140.Seg_Id INNER JOIN EDI00155 "
                            + @"ON EDI00140.Elem_Id = EDI00155.Elem_Id LEFT OUTER JOIN EDI00141 "
                            + @"ON EDI00155.Elem_Id = EDI00141.Comp_Id LEFT OUTER JOIN EDI00155 SUB_ELEM "
                            + @"ON EDI00141.Sub_Elem_Id = SUB_ELEM.Elem_Id "
                            + @"WHERE (EDI00130.Trans_Set_Id = '" + TransSetId.SelectedItem.Value
                            + @"') AND (EDI00130.Version_No = '" + VersionNo.SelectedItem.Value
                            + @"') AND (EDI00130.Trans_Set_Area = '" + area.Substring(0, 1)
                            + @"') ORDER BY EDI00130.Seg_Pos, EDI00130.Seg_Id, EDI00140.Elem_Num, EDI00141.Sub_Elem_No";
                    }
                    else
                        SQL = @"SELECT DISTINCT EDI00130.Seg_Pos, EDI00130.Seg_Id, EDI00140.Elem_Num, EDI00140.Elem_Id, EDI00155.Elem_Name, EDI00155.Elem_Type "
                            + @"FROM EDI00130 INNER JOIN EDI00140 "
                            + @"ON EDI00130.Version_No = EDI00140.Version_No "
                            + @"AND EDI00130.Seg_Id = EDI00140.Seg_Id INNER JOIN EDI00155 "
                            + @"ON EDI00140.Elem_Id = EDI00155.Elem_Id "
                            + @"WHERE (EDI00130.Trans_Set_Id = '" + TransSetId.SelectedItem.Value
                            + @"') AND (EDI00130.Version_No = '" + VersionNo.SelectedItem.Value
                            + @"') AND (EDI00130.Trans_Set_Area = '" + area.Substring(0, 1)
                            + @"') ORDER BY EDI00130.Seg_Pos, EDI00130.Seg_Id, EDI00140.Elem_Num";
                    SqlDataAdapter cmd = new SqlDataAdapter(SQL, cn);
                    cmd.Fill(dsTs, area);
                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }
        //**************************************************************************************************************		
        private void SelectTableColumns(string[] tableNames)
        {
            try
            {
                foreach (string tableName in tableNames)
                {
                    // Get iformation about all columns inside table
                    DataTable infoTable = GetTableInfo(tableName);

                    if (infoTable != null && infoTable.Rows.Count > 0)
                        dsTb.Tables.Add(infoTable);
                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }
        //***************************************************************************************************************		
        private void SelectMap(string[] Areas)
        {
            try
            {
                foreach (string area in Areas)
                {
                    string SQL;
                    if (this.IntchgHdrType == "UNB")
                    {
                        SQL = @"SELECT Seq_No, Seg_Pos, Seg_Id, Elem_Num, Sub_Elem_No, Elem_Code, Table_Name, Column_Name "
                            + @"FROM EDI40016 "
                            + @"WHERE  (Tp_Id = '" + TpId.SelectedItem.Value
                            + @"') AND (Version_No = '" + VersionNo.SelectedItem.Value
                            + @"') AND (Trans_Set_Id = '" + TransSetId.SelectedItem.Value
                            + @"') AND (Trans_Set_Area = '" + area.Substring(0, 1)
                            + @"')";
                    }
                    else
                    {
                        SQL = @"SELECT Seq_No, Seg_Pos, Seg_Id, Elem_Num, Elem_Code, Table_Name, Column_Name "
                            + @"FROM EDI40015 "
                            + @"WHERE  (Tp_Id = '" + TpId.SelectedItem.Value
                            + @"') AND (Version_No = '" + VersionNo.SelectedItem.Value
                            + @"') AND (Trans_Set_Id = '" + TransSetId.SelectedItem.Value
                            + @"') AND (Trans_Set_Area = '" + area.Substring(0, 1)
                            + @"')";
                    }
                    SqlDataAdapter cmd = new SqlDataAdapter(SQL, cn);
                    cmd.Fill(dsMap, area);
                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }
        //***************************************************************************************************************
        private void BuildTrans(string[] Areas)
        {
            try
            {
                string[] excludeSeg = new string[] { "NTE", "ST", "SE" };
                foreach (string area in Areas)
                {
                    if (dsTs.Tables.Contains(area))
                    {
                        // Area Header
                        GroupHeader(tblTs, area, null, false);
                        string oldPos = null;
                        string oldElem = null;
                        foreach (DataRow dr in dsTs.Tables[area].Rows)
                        {
                            string pos = Vit.GetFieldValue(dr, "Seg_Pos");
                            string segment = Vit.GetFieldValue(dr, "Seg_Id");
                            string elem = Vit.GetFieldValue(dr, "Elem_Num");
                            string elemName = Vit.GetFieldValue(dr, "Elem_Name");
                            string elemType = Vit.GetFieldValue(dr, "Elem_Type");
                            string rowId = "tsrow_" + area.Substring(0, 1) + pos + "_" + segment;
                            string elemId = rowId + "_" + elem;
                            string[] values = null;
                            if (!IsExist(segment, excludeSeg))
                            {
                                if (oldPos == null || !oldPos.Equals(pos))
                                {
                                    GroupHeader(tblTs, segment, rowId, false);
                                    oldElem = null;
                                }
                                oldPos = pos;

                                if (this.IntchgHdrType == "UNB")
                                {
                                    if (oldElem == null || !oldElem.Equals(elem))
                                    {
                                        values = new string[] { elem, elemName, elemType };
                                        tblTs.Rows.Add(NewRow(tblTs.ID, elemId, values, "Line"));
                                    }
                                    oldElem = elem;

                                    string subElem = Vit.GetFieldValue(dr, "Sub_Elem_No");
                                    string subElemName = Vit.GetFieldValue(dr, "Sub_Elem_Name");
                                    string subElemType = Vit.GetFieldValue(dr, "Sub_Elem_Type");
                                    string subElemId = elemId + "_" + subElem;

                                    if (subElem != "")
                                    {
                                        values = new string[] { subElem, subElemName, subElemType };
                                        tblTs.Rows.Add(NewRow(tblTs.ID, subElemId, values, "SubLine"));
                                    }
                                }
                                else
                                {
                                    values = new string[] { elem, elemName, elemType };
                                    tblTs.Rows.Add(NewRow(tblTs.ID, elemId, values, "Line"));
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
        private void BuildMap(string[] Areas)
        {
            ArrayList al = new ArrayList();

            try
            {
                foreach (string area in Areas)
                {
                    if (dsMap.Tables.Contains(area))
                    {
                        al.Add("maprow_" + area.Substring(0, 1) + "|" + "");
                        string oldPos = null;
                        string oldElem = null;

                        int i = 0;
                        foreach (DataRow dr in dsMap.Tables[area].Rows)
                        {
                            string pos = Vit.GetFieldValue(dr, "Seg_Pos");
                            string segment = Vit.GetFieldValue(dr, "Seg_Id");
                            string elem = Vit.GetFieldValue(dr, "Elem_Num");
                            string subElem = Vit.GetFieldValue(dr, "Sub_Elem_No");
                            string code = Vit.GetFieldValue(dr, "Elem_Code");
                            string col = Vit.GetFieldValue(dr, "Column_Name");
                            string rowId = null;
                            string rowIdSeg = string.Format("_{0}{1}_{2}", area.Substring(0, 1), pos, segment);

                            if (oldPos == null || !oldPos.Equals(pos) || (Int32.Parse(oldElem) >= Int32.Parse(elem) && IntchgHdrType != "UNB")
                                                                      || (Int32.Parse(oldElem) > Int32.Parse(elem) && IntchgHdrType == "UNB")
                                                                      || (Int32.Parse(oldElem) == Int32.Parse(elem) && IntchgHdrType == "UNB" && subElem == ""))
                            {
                                al.Add(string.Format("maprow_{0}{1}|", i, rowIdSeg));
                                i++;
                            }

                            if (this.IntchgHdrType == "UNB" && subElem != "")
                                rowId = string.Format("maprow_{0}{1}_{2}_{3}|", new object[] { i, rowIdSeg, elem, subElem });
                            else
                                rowId = string.Format("maprow_{0}{1}_{2}|", i, rowIdSeg, elem);

                            oldPos = pos;
                            oldElem = elem;

                            string val = "";
                            if (code != "")
                                val = code;
                            else if (col != "")
                                val = col;

                            al.Add(rowId + val);
                            i++;
                        }
                    }
                }
                arrMap = (string[])al.ToArray(System.Type.GetType("System.String"));
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }
        private void BuildTables()
        {
            string[] excludeCol = new string[] { "Tp_Id", "Trans_Set_Id", "Rec_Date", "Control_No", "Sender_Id", "Rec_Id", "Trans_Date", "Trans_Time", "Version_No" };
            //string[]  excludeCol = new string[0];
            ArrayList addCol = new ArrayList();

            try
            {
                foreach (DataTable dt in dsTb.Tables)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        string columnName = dr[3].ToString().Trim();
                        if (!IsExist(columnName, excludeCol) && !addCol.Contains(columnName))
                            addCol.Add(columnName);
                    }
                }

                addCol.Sort();
                for (int i = 0; i < addCol.Count; i++)
                {
                    string columnName = addCol[i].ToString();
                    string[] values = new string[] { "&nbsp;", columnName };

                    TableRow tr = NewRow(tblTb.ID, "tbrow" + "_" + columnName, values, "Line");
                    if (ColumnSelected(columnName))
                    {
                        HtmlImage button = new HtmlImage();
                        button.Src = "../images/mapcheck.gif";
                        tr.Cells[0].Controls.Add(button);
                    }
                    tblTb.Rows.Add(tr);
                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }
        //**************************************************************************************************************		
        private bool IsExist(string val, string[] arr)
        {
            bool exist = false;
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i].Equals(val))
                    exist = true;
            }
            return exist;
        }
        //**************************************************************************************************************		
        private TableRow NewRow(string tableId, string rowId, string[] values, string type)
        {
            TableRow tr;
            if (type != "Header" || (rowId != null && rowId.Trim() != ""))
                tr = CreateRow(tableId, rowId, type);
            else
                tr = new TableRow();

            tr.Cells.AddRange(CreateCells(values));
            if (type == "Line" || type == "SubLine")
            {
                tr.CssClass = "alter";
                if (tableId == "tblTb")
                    tr.Cells[1].ColumnSpan = 2;
                if (tableId == "tblTs" && type == "SubLine")
                {
                    tr.Cells[0].Width = Unit.Pixel(25);
                    tr.Cells[0].HorizontalAlign = HorizontalAlign.Center;
                    //tr.BackColor				= Color.Yellow;
                }
            }
            return tr;
        }
        private TableRow CreateRow(string tableId, string rowId, string type)
        {
            TableRow tr = new TableRow();
            tr.ID = rowId;

            if (tableId != "tblTs" || (tableId == "tblTs" && type != "Line" && type != "SubLine"))
            {
                tr.Style.Add("Cursor", "pointer");
                tr.Attributes.Add("onclick", "OnClickElem()");
                tr.Attributes.Add("onmouseover", "OnMouseOver()");
                tr.Attributes.Add("onmouseout", "OnMouseOut()");
            }
            return tr;
        }
        private TableCell[] CreateCells(string[] values)
        {
            TableCell[] cells = new TableCell[values.Length];
            for (int i = 0; i < values.Length; i++)
            {
                cells[i] = new TableCell();
                cells[i].Text = values[i];
            }
            return cells;
        }
        private void GroupHeader(Table tb, string headerName, string rowId, bool delBtn)
        {
            string[] values;
            if (delBtn)
                values = new string[] { headerName, "" };
            else
                values = new string[] { headerName };

            TableRow tr = NewRow(tb.ID, rowId, values, "Header");
            tr.Style.Add("text-align", "center");

            if (delBtn)
            {
                tr.Cells[0].ColumnSpan = 2;
                tr.Cells[1].Controls.Add(HtmlInputButton("delete", "onclick", "DeleteRow()"));
                tr.Cells[1].Controls.Add(HtmlInputButton("down", "onclick", "MoveDown()"));
                tr.Cells[1].Controls.Add(HtmlInputButton("up", "onclick", "MoveUp()"));
            }
            else
                tr.Cells[0].ColumnSpan = 3;

            if (headerName != "Header" && headerName != "Detail" && headerName != "Summary")
                tr.CssClass = "head";
            else
                tr.CssClass = "menu";
            tb.Rows.Add(tr);
        }
        private HtmlInputText NewHtmlTextBox(string id, string val, string type)
        {
            HtmlInputText newTxt = new HtmlInputText();
            newTxt.Value = val;
            newTxt.ID = id;
            if (type == "INPUT")
            {
                newTxt.Attributes.Add("class", "textbox");
                newTxt.Style.Add("width", "120px");
                newTxt.Attributes.Add("onblur", "CheckSelectedColumns()");
            }
            else
            {
                newTxt.Style.Add("BORDER-TOP-STYLE", "none");
                newTxt.Style.Add("BORDER-RIGHT-STYLE", "none");
                newTxt.Style.Add("BORDER-LEFT-STYLE", "none");
                newTxt.Style.Add("BORDER-BOTTOM-STYLE", "none");
                newTxt.Style.Add("width", "100%");
                newTxt.Attributes.Add("readOnly", "true");
            }
            return newTxt;
        }
        private HtmlImage HtmlInputButton(string val, string method, string function)
        {
            HtmlImage button = new HtmlImage();
            button.Src = "../images/map" + val + ".gif";
            //button.Attributes.Add("class", "buttons");
            button.Attributes.Add(method, function);
            return button;
        }
        private bool ColumnSelected(string columnName)
        {
            foreach (DataTable dt in dsMap.Tables)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    string col = Vit.GetFieldValue(dr, "Column_Name");
                    string code = Vit.GetFieldValue(dr, "Elem_Code");
                    if (col.Equals(columnName) || (code.Length > 0 && code.Substring(0, 1) == "&" && code.IndexOf(columnName) >= 0))
                        return true;
                }
            }
            return false;
        }
        //***************************************************************************************************************		
        private DataTable GetTableInfo(string tableName)
        {
            SqlCommand command = new SqlCommand("sp_columns " + tableName, cn);
            command.CommandType = CommandType.Text;
            DataTable dt = GetDataRecords(command);
            if (dt != null)
                dt.TableName = tableName;
            return dt;
        }
        private DataTable GetDataRecords(SqlCommand command)
        {
            SqlDataAdapter da = new SqlDataAdapter(command);
            return GetDataRecords(da);
        }
        private static DataTable GetDataRecords(SqlDataAdapter da)
        {
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }
        //***************************************************************************************************************		
        private bool UpdateDB(string SQL)
        {
            bool status = true;
            try
            {
                cn.Open();
                SqlCommand command = new SqlCommand(SQL, cn);
                command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                status = false;
                ObjMasterClass.WriteLogToFile(ex);
            }
            finally
            {
                cn.Close();
            }
            return status;
        }
        //*************************************************************************************************************		
        private void GetSelection()
        {
            RebuildDataSet(dsMap, null);
            int index = 0;
            string prev_area = "";

            try
            {
                for (int i = 0; i < Request.Params.Count; i++)
                {
                    string[] key = Request.Params.GetKey(i).Split(new char[] { '_' });
                    if (key[0].Equals("maprow") && ((key.Length == 6 && key[5].Equals("0")) || (key.Length == 7 && key[6].Equals("0"))))
                    {
                        string[] vals = Request.Params.GetValues(i);
                        if (vals[0] != null)
                        {
                            string area = key[2].Substring(0, 1);
                            if (prev_area != area)
                            {
                                index = 0;
                                prev_area = area;
                            }
                            string pos = key[2].Substring(1);
                            string seg = key[3];
                            string elemNo = key[4];
                            string subElemNo = "";

                            if (key.Length == 7)
                                subElemNo = key[5];

                            SetMapRow(area, index, pos, seg, elemNo, subElemNo, vals[0].Trim());
                            index++;

                        }
                    }
                }
                SetGroupVersionRow();
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }
        private void SetMapRow(string area, int seq, string pos, string seg, string elemNo, string subElemNo, string val)
        {
            try
            {
                string tbl = FindTable(val);
                string col = ""; string code = "";

                if (tbl != null)
                    col = val;
                else
                {
                    tbl = FindFormulaTable(val);
                    code = val;
                }

                string QT = @"','";
                string SQL;

                if (IntchgHdrType == "UNB")
                    SQL = @"INSERT INTO EDI40016 VALUES ('" +
                     TpId.SelectedItem.Value + QT +
                     VersionNo.SelectedItem.Value + QT +
                     TransSetId.SelectedItem.Value + QT +
                     area + @"'," +
                     seq + @",'" +
                     pos + QT +
                     seg + QT +
                     elemNo + QT +
                     subElemNo + QT +
                     code + QT +
                     tbl + QT +
                     col + @"')";
                else
                    SQL = @"INSERT INTO EDI40015 VALUES ('" +
                    TpId.SelectedItem.Value + QT +
                    VersionNo.SelectedItem.Value + QT +
                    TransSetId.SelectedItem.Value + QT +
                    area + @"'," +
                    seq + @",'" +
                    pos + QT +
                    seg + QT +
                    elemNo + QT +
                    code + QT +
                    tbl + QT +
                    col + @"')";

                UpdateDB(SQL);
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }
        private void SetGroupVersionRow()
        {
            string tp = TpId.SelectedItem.Value;
            string ver = VersionNo.SelectedItem.Value;
            string ts = TransSetId.SelectedItem.Value;
            string grp = GroupVerId.Text.Trim();
            string fun = FuncIdCode.Text.Trim();

            try
            {
                string SQL = @"SELECT Group_Ver_Id FROM EDI40017 " +
                    "WHERE (Tp_Id = '" + tp + @"') AND (Version_No = '" + ver
                    + @"') AND (Trans_Set_Id = '" + ts + @"')";

                string scalar = Vit.GetScalar(SQL);
                if (scalar == null)
                {
                    SQL = @"INSERT INTO EDI40017 (Tp_Id, Version_No, Trans_Set_Id, Group_Ver_Id) "
                         + @"VALUES ('" + tp + @"', '" + ver + @"', '" + ts
                         + @"', '" + grp + @"')";
                }
                else
                {
                    SQL = @"UPDATE EDI40017 SET Group_Ver_Id = '" + grp
                            + "' WHERE (Tp_Id = '" + tp
                            + "') AND (Version_No = '" + ver
                           + "') AND (Trans_Set_Id = '" + ts + "')";
                }
                Vit.UpdateDB(SQL);
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }
        private string FindTable(string col)
        {
            foreach (DataTable table in dsTb.Tables)
            {
                foreach (DataRow row in table.Rows)
                {
                    string columnName = Vit.GetFieldValue(row, "COLUMN_NAME");
                    if (columnName.Equals(col))
                        return table.TableName;
                }
            }
            return null;
        }
        private string FindFormulaTable(string col)
        {
            if (col.Length == 0 || col.Substring(0, 1) != "&")
                return "";
            foreach (DataTable table in dsTb.Tables)
            {
                foreach (DataRow row in table.Rows)
                {
                    string columnName = Vit.GetFieldValue(row, "COLUMN_NAME");
                    if (col.IndexOf(columnName) >= 0)
                        return table.TableName;
                }
            }
            return null;
        }

        //***************************************************************************************************************		

        private void btnSave_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            try
            {
                DeleteMap();
                GetSelection();
                GetTransSet();
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }

        }
        private bool DeleteMap()
        {
            // delete old map
            string table = (IntchgHdrType == "UNB") ? "EDI40016" : "EDI40015";

            string SQL = @"DELETE FROM " + table + " WHERE (Tp_Id = '" + TpId.SelectedItem.Value +
                @"') AND (Version_No = '" + VersionNo.SelectedItem.Value +
                @"') AND (Trans_Set_Id = '" + TransSetId.SelectedItem.Value +
                @"')";
            return UpdateDB(SQL);
        }
        private void btnDelete_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            try
            {
                DeleteMap();
                DeleteGroupVersion();
                BindAll(0);
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }
        private void DeleteGroupVersion()
        {
            try
            {
                string SQL = @"DELETE FROM EDI40017 WHERE (Tp_Id = '"
                    + TpId.SelectedItem.Value + @"') AND (Version_No = '"
                    + VersionNo.SelectedItem.Value + @"') AND (Trans_Set_Id = '"
                    + TransSetId.SelectedItem.Value + @"')";
                Vit.UpdateDB(SQL);
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }
        private void btnClear_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            TpId.ClearSelection();
            VersionNo.ClearSelection();
            TransSetId.ClearSelection();
            BindAll(0);
        }

        //protected void btnLookup_Click(object sender, EventArgs e)
        //{
        //    GridView1.Visible = true;

        //    cn.Open();
        //    string tpid = TpId.SelectedItem.Value.Trim();

        //    string hdrType = Vit.GetScalar(@"SELECT Intchg_Hdr_Type FROM EDI00100 WHERE Tp_Id = '" + TpId.SelectedItem.Value.Trim() + @"'");
        //    string sqcmd = "";
        //    if (hdrType == "ISA")
        //        sqcmd = "SELECT DISTINCT Tp_Id, Version_No, Trans_Set_Id FROM EDI40015 WHERE Tp_Id = '" + tpid + "'";
        //    else
        //        sqcmd = "SELECT DISTINCT Tp_Id, Version_No, Trans_Set_Id FROM EDI40016 WHERE Tp_Id = '" + tpid + "'";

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
                        sqcmd = "SELECT DISTINCT Version_No FROM EDI40015 WHERE Tp_Id = '" + TpId.SelectedItem.Value.Trim() + "' AND Trans_Set_Id = '" + MapLookup.SelectedItem.Value + "'";
                    if (hdrType == "UNB")
                        sqcmd = "SELECT DISTINCT Version_No FROM EDI40016 WHERE Tp_Id = '" + TpId.SelectedItem.Value.Trim() + "' AND Trans_Set_Id = '" + MapLookup.SelectedItem.Value + "'";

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

        //---------------------------------------------- END ---------------------------------------------
    }
}