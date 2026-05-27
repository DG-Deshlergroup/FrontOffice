using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using FrontOffice.Components;

namespace FrontOffice
{

    public partial class FormReport : System.Web.UI.Page
    {
        protected string tpId = "";

        protected DataTable ResultTable;

        protected ArrayList FirstDropDownList
        {
            get
            {
                return (ArrayList)ViewState["FirstDropDownList"];
            }
            set
            {
                ViewState["FirstDropDownList"] = value;
            }
        }

        protected DataTable ColumnInfo
        {
            get
            {
                return (DataTable)ViewState["ColumnInfo"];
            }
            set
            {
                ViewState["ColumnInfo"] = value;
            }
        }
        protected string SortColumn
        {
            get
            {
                object o = ViewState["SortColumn"];
                if (o != null)
                    return (string)o;
                else
                {
                    DataTable dt = ResultTable;
                    return (dt.Columns.Count > 0) ? dt.Columns[0].ColumnName : "";
                }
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
        public DataView ResultView
        {
            get
            {
                DataTable dt = ResultTable;
                DataView dv = null;
                if (dt != null)
                {
                    dv = new DataView(dt);
                    if (SortAscend)
                        dv.Sort = SortColumn;
                    else
                        dv.Sort = SortColumn + " DESC";
                    return dv;
                }
                return dv;
            }
        }
        protected ArrayList FilterFields
        {
            get
            {
                object o = ViewState["FilterFields"];
                if (o == null)
                    ViewState["FilterFields"] = new ArrayList();
                return (ArrayList)ViewState["FilterFields"];
            }
            set
            {
                ViewState["FilterFields"] = value;
            }
        }
        protected string SelectTableName
        {
            get
            {
                object o = ViewState["SelectTableName"];
                if (o == null)
                    ViewState["SelectTableName"] = "";
                return (string)ViewState["SelectTableName"];
            }
            set
            {
                ViewState["SelectTableName"] = value;
            }
        }
        protected string UrlRef
        {
            get
            {
                if (ViewState["UrlRef"] == null)
                    ViewState["UrlRef"] = "";
                return (string)ViewState["UrlRef"];
            }
            set
            {
                ViewState["UrlRef"] = value;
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
            this.ResultGrid.SortCommand += new System.Web.UI.WebControls.DataGridSortCommandEventHandler(this.ResultGrid_SortCommand);
            this.ResultGrid.ItemDataBound += new System.Web.UI.WebControls.DataGridItemEventHandler(this.ResultGrid_ItemDataBound);

        }
        #endregion

        protected void Page_Load(object sender, System.EventArgs e)
        {
            ResultTable = null;
            if (!IsPostBack)
            {
                UrlRef = Request.UrlReferrer.ToString();

                InitReport((string)Request.QueryString[0]);
                BuildSelTable();
                CreateReport();
                ResultGrid.DataBind();
            }
            else
                BuildSelTable();
        }
        private void InitReport(string reportId)
        {
            string tname = "";
            ArrayList filterFields = new ArrayList();
            switch (reportId)
            {
                case "Tp":
                    LabelReportName.Text = "TRADING PARTNER";
                    tname = "EDI00100";
                    break;
                case "Ts":
                    LabelReportName.Text = "TRANSACTION SET";
                    AddFields(filterFields, new string[] { "Version_No", "Trans_Set_Id" });
                    tname = "RptTransSet";
                    break;
                case "Sg":
                    LabelReportName.Text = "SEGMENT";
                    AddFields(filterFields, new string[] { "Version_No", "Seg_Id" });
                    tname = "RptSegment";
                    break;
                case "St":
                    LabelReportName.Text = "SHIP TO";
                    AddFields(filterFields, new string[] { "Ship_To" });
                    tname = "RptShipTo";
                    break;
                case "Sr":
                    LabelReportName.Text = "ASN SERIAL";
                    AddFields(filterFields, new string[] { "Invoice_Num" });
                    tname = "EDI20120";
                    break;
                case "El":
                    LabelReportName.Text = "ELEMENT";
                    AddFields(filterFields, new string[] { "Elem_Id" });
                    tname = "RptElement";
                    break;
                case "Im":
                    LabelReportName.Text = "INBOUND MAP";
                    AddFields(filterFields, new string[] { "Tp_Id", "Version_No", "Trans_Set_Id" });
                    tname = "EDI40000";    // "RptInMap";
                    break;
                case "Om":
                    LabelReportName.Text = "OUTBOUND MAP";
                    AddFields(filterFields, new string[] { "Tp_Id", "Version_No", "Trans_Set_Id" });
                    tname = "RptOutMap";
                    break;
                case "If":
                    LabelReportName.Text = "INBOUND FIELDS";
                    AddFields(filterFields, new string[] { "Trans_Set_Id" });
                    tname = "EDI60000";
                    break;
                case "As":
                    LabelReportName.Text = "ASN SHIPPERS";
                    AddFields(filterFields, new string[] { "Shipper_Num" });
                    tname = "RptAsn";
                    break;
                case "Ec":
                    LabelReportName.Text = "EDI COMMUNICATIONS";
                    tname = "EDI60010";
                    break;
                case "Ia":
                    LabelReportName.Text = "INVENTORY ADVICE";
                    tname = "RptIA";
                    break;
            }
            FilterFields = filterFields;
            SelectTableName = tname;
        }
        private void AddFields(ArrayList al, string[] fields)
        {
            foreach (string s in fields)
                al.Add(s);
        }
        //*****************************************************************************************************************
        private void CreateReport()
        {
            ResultTable = null;

            string sql = "SELECT Column_Index FROM EDI50090 WHERE Table_Name = '" + SelectTableName + "'";
            ArrayList selColumnsIndex = GetColumns(sql, 0);

            DataTable dt = ColumnInfo;
            ArrayList allColumns = new ArrayList();
            bool omit = true;
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                allColumns.Add(Vit.GetFieldValue(dt.Rows[i], "COLUMN_NAME"));
                if (selColumnsIndex.Contains(i.ToString()))
                {
                    string type = Vit.GetFieldValue(dt.Rows[i], "TYPE_NAME");
                    if (type == "text" || type == "ntext" || type == "image")
                        omit = false;
                }
            }

            sql = BuildSql(allColumns, selColumnsIndex, omit);

            if (sql != null && sql.Trim() != "")
                ResultTable = Vit.GetDataRecords(sql);
        }
        private void ClearCust()
        {
            AvailCol.Items.Clear();
            SelCol.Items.Clear();

            AvailColHdn.Value = "";
            SelColHdn.Value = "";
        }
        private ArrayList GetColumns(string sql, int columnIndex)
        {
            ArrayList al = new ArrayList();
            if (SelectTableName.Trim() != "")
                al = Vit.getArrayList(sql, columnIndex, "");
            return al;
        }
        private void BuildSelTable()
        {
            ColumnInfo = Vit.GetDataRecords("sp_columns " + SelectTableName);
            foreach (string s in FilterFields)
                BuildSelDropDown(s);
        }
        private void BuildSelDropDown(string columnName)
        {
            TableRow tr = new TableRow();
            tr.Cells.Add(new TableCell());
            tr.Cells.Add(new TableCell());

            Label lbl = new Label();
            lbl.ID = "Label" + columnName;
            lbl.Text = "Select " + columnName.Replace("_", " ") + ": ";
            lbl.Font.Bold = true;
            lbl.Font.Name = "Verdana";
            lbl.Font.Size = FontUnit.Point(8);
            tr.Cells[0].Controls.Add(lbl);

            DropDownList ddl = new DropDownList();
            ddl.ID = columnName;
            ddl.AutoPostBack = true;
            ddl.SelectedIndexChanged += new System.EventHandler(ddlSelection_SelectedIndexChanged);
            ddl.CssClass = "textbox dropdown dropdown_small";
            tr.Cells[1].Controls.Add(ddl);

            Label lblPrint = new Label();
            lblPrint.CssClass = "labels";
            lblPrint.Visible = false;
            tr.Cells[1].Controls.Add(lblPrint);

            string sql = "SELECT " + columnName + " FROM " + SelectTableName;
            if (TableSel.Rows.Count == 0) // first row
            {
                if (FirstDropDownList == null)
                    FirstDropDownList = Vit.getArrayList(sql);
                ddl.DataSource = FirstDropDownList;
            }
            else
            {
                string where = GetSelWhereCondition(0);
                if (where != null)
                {
                    sql += where;
                    ddl.DataSource = Vit.getArrayList(sql);
                }
            }
            ddl.DataBind();
            TableSel.Rows.Add(tr);
        }
        private string GetSelWhereCondition(int index)
        {
            StringBuilder sb = new StringBuilder();
            int toRowIndex = TableSel.Rows.Count;
            if (index != 0)
                toRowIndex = index;

            for (int i = 0; i < toRowIndex; i++)
            {
                DropDownList ddl = (DropDownList)TableSel.Rows[i].Cells[1].Controls[0];
                if (ddl.SelectedIndex >= 0)
                {
                    if (i == 0)
                        sb.Append(" WHERE ");
                    else
                        sb.Append(" AND ");

                    string val = GetSelValueString(ddl);
                    if (val != null)
                        sb.Append(string.Format("{0} = {1}", ddl.ID, val));
                    else
                        return null;
                }
                else
                    return null; ;
            }
            return sb.ToString();
        }
        private string GetSelValueString(DropDownList ddl)
        {
            if (ddl.SelectedIndex >= 0)
            {
                string val = ddl.SelectedItem.Text.Trim();
                DataTable dt = ColumnInfo;
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    string cname = Vit.GetFieldValue(dt.Rows[i], "COLUMN_NAME");
                    string type = Vit.GetFieldValue(dt.Rows[i], "TYPE_NAME");
                    if (cname == ddl.ID)
                    {
                        if (type == "char" || type == "text")
                            return string.Format("'{0}'", val);
                        else
                            return val;
                    }
                }
            }
            return null;
        }
        private void ddlSelection_SelectedIndexChanged(object sender, System.EventArgs e)
        {
            bool flag = false;
            DropDownList sender_ddl = (DropDownList)sender;
            for (int i = 0; i < TableSel.Rows.Count; i++)
            {
                DropDownList ddl = (DropDownList)TableSel.Rows[i].Cells[1].Controls[0];
                if (ddl == sender_ddl)
                    flag = true;
                else if (flag)
                {
                    ddl.DataSource = null;
                    string sql = "SELECT " + ddl.ID + " FROM " + SelectTableName;
                    string where = GetSelWhereCondition(i);
                    if (where != null)
                    {
                        sql += where;
                        ddl.DataSource = Vit.getArrayList(sql);
                    }
                    ddl.DataBind();
                }
            }
            CreateReport();
            ResultGrid.DataBind();
        }
        private string BuildSql(ArrayList allCol, ArrayList selColIndex, bool omit)
        {
            StringBuilder sb = new StringBuilder();
            if (allCol.Count > 0 && selColIndex.Count > 0)
            {
                sb.Append("SELECT ");
                if (CheckBoxOmit.Checked && omit)
                    sb.Append("DISTINCT ");

                bool firstCol = true;
                for (int i = 0; i < selColIndex.Count; i++)
                {
                    int index = Convert.ToInt32(selColIndex[i]);
                    if (index < allCol.Count)
                    {
                        if (firstCol)
                            firstCol = false;
                        else
                            sb.Append(", ");
                        sb.Append(allCol[index].ToString().Trim());
                    }
                }
                sb.Append(" FROM ");
                sb.Append(SelectTableName);

                string where = GetSelWhereCondition(0);
                if (where != null)
                    sb.Append(where);
                else
                    return null;
            }
            return sb.ToString();
        }
        //*****************************************************************************************************************
        private void ResultGrid_SortCommand(object source, System.Web.UI.WebControls.DataGridSortCommandEventArgs e)
        {
            CreateReport();
            string currentSortColumn = SortColumn;
            SortColumn = e.SortExpression;
            if (currentSortColumn == SortColumn)
                SortAscend = !SortAscend;
            else
                SortAscend = true;
            ResultGrid.DataBind();
        }

        private void ResultGrid_ItemDataBound(object sender, System.Web.UI.WebControls.DataGridItemEventArgs e)
        {
            ListItemType itemType = (ListItemType)e.Item.ItemType;
            if (itemType.Equals(ListItemType.Header))
            {
                Label sortSymbol = new Label();
                sortSymbol.Text = SortAscend ? "5" : "6";
                sortSymbol.Font.Name = "Webdings";
                for (int i = 0; i < e.Item.Cells.Count; i++)
                {
                    TableCell tc = e.Item.Cells[i];
                    if (tc.HasControls())
                    {
                        LinkButton lb = (LinkButton)tc.Controls[0];
                        if (lb.Text == SortColumn)
                            tc.Controls.Add(sortSymbol);
                        lb.Text = lb.Text.Replace("_", " ");
                    }
                    else
                    {
                        tc.Text = tc.Text.Replace("_", " ");
                        //if(tc.Text == SortColumn.Replace("_", " "))
                        //	tc.Controls.Add(sortSymbol);

                    }
                }
            }
        }

        protected void LinkButtonCust_Click(object sender, System.EventArgs e)
        {
            SwitchPanel();
            ArrayList allColumns = GetColumnNames();

            string sql = "SELECT Column_Index FROM EDI50090 WHERE Table_Name = '" + SelectTableName + "'";
            ArrayList selColumnsIndex = GetColumns(sql, 0);

            BuildCust(allColumns, selColumnsIndex);
        }
        private ArrayList GetColumnNames()
        {
            DataTable dt = ColumnInfo;
            ArrayList allColumns = new ArrayList();
            for (int i = 0; i < dt.Rows.Count; i++)
                allColumns.Add(Vit.GetFieldValue(dt.Rows[i], "COLUMN_NAME"));
            return allColumns;
        }
        private void SwitchPanel()
        {
            PanelHdr.Visible = !PanelHdr.Visible;
            PanelCust.Visible = !PanelCust.Visible;
            TableSel.Visible = !TableSel.Visible;
            ClearCust();
        }
        private void BuildCust(ArrayList allCol, ArrayList selColIndex)
        {
            for (int i = 0; i < selColIndex.Count; i++)
            {
                int index = Convert.ToInt32(selColIndex[i]);
                if (index < allCol.Count)
                {
                    SelCol.Items.Add(new ListItem(allCol[index].ToString().Trim(), index.ToString()));
                    SelColHdn.Value += index.ToString();
                    if (selColIndex.Count != (i + 1))
                        SelColHdn.Value += ",";
                }
            }

            bool firstCol = true;
            for (int i = 0; i < allCol.Count; i++)
            {
                if (!selColIndex.Contains(i.ToString()))
                {
                    AvailCol.Items.Add(new ListItem(allCol[i].ToString().Trim(), i.ToString()));
                    if (firstCol)
                        firstCol = false;
                    else
                        AvailColHdn.Value += ",";
                    AvailColHdn.Value += i.ToString();
                }
            }
        }
        protected void LinkButtonPrintView_Click(object sender, System.EventArgs e)
        {
            CreateReport();
            ResultGrid.CssClass = "grid-print";
            ResultGrid.GridLines = GridLines.None;
            ResultGrid.AllowSorting = false;
            ResultGrid.DataBind();

            if (ResultGrid.Items.Count > 0)
            {
                foreach (TableCell tc in ResultGrid.Items[0].Cells)
                    tc.CssClass = "first-item";
                foreach (TableCell tc in ResultGrid.Items[ResultGrid.Items.Count - 1].Cells)
                    tc.CssClass = "last-item";
            }

            PanelHdr.Visible = false;
            PanelPrint.Visible = true;
            LabelReportName.CssClass = "report-header-print";

            foreach (TableRow tr in TableSel.Rows)
            {
                Label lbl = (Label)tr.Cells[0].Controls[0];
                DropDownList ddl = (DropDownList)tr.Cells[1].Controls[0];
                Label lblPrint = (Label)tr.Cells[1].Controls[1];
                lbl.Text = lbl.Text.Replace("Select ", "");
                ddl.Visible = false;
                lblPrint.Visible = true;
                if (ddl.SelectedIndex >= 0)
                    lblPrint.Text = ddl.SelectedItem.Value;
                else
                    lblPrint.Text = "";
            }
        }

        protected void CheckBoxOmit_CheckedChanged(object sender, System.EventArgs e)
        {
            CreateReport();
            ResultGrid.DataBind();
        }

        protected void ButtonSave_Click(object sender, System.EventArgs e)
        {
            SaveSelection();
            SwitchPanel();
            CreateReport();
            ResultGrid.DataBind();
        }
        private void SaveSelection()
        {
            if (SelectTableName != "")
            {
                SortColumn = null;
                SortAscend = true;
                Vit.UpdateDB("DELETE FROM EDI50090 WHERE Table_Name = '" + SelectTableName + "'");
                if (SelColHdn.Value != null)
                {
                    string[] sel = SelColHdn.Value.Trim().Split(new char[] { ',' });
                    for (int i = 0; i < sel.Length; i++)
                    {
                        if (sel[i].Trim() != "")
                        {
                            string sql = string.Format("INSERT INTO EDI50090 VALUES('{0}',{1},{2})", SelectTableName, i, sel[i].Trim());
                            Vit.UpdateDB(sql);
                        }
                    }
                }

            }
        }
        protected void ButtonCancel_Click(object sender, System.EventArgs e)
        {
            SwitchPanel();
        }

        protected void LinkButtonBack_Click(object sender, System.EventArgs e)
        {
            Response.Redirect(this.UrlRef);
        }
    }
}