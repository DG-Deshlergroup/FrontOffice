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
    public partial class frmspecialfields : System.Web.UI.Page
    {
        MasterClass ObjMasterClass = new MasterClass();

        protected const int _maxRows = 5;            // Sam - 01/19/2011 was 4 changed to 5 for new row
        protected const int _maxCols = 6;

        protected DataTable TpColumns
        {
            set
            {
                ViewState["_tpColumns"] = value;
            }
            get
            {
                return (DataTable)ViewState["_tpColumns"];
            }
        }
        protected DataTable ColumnNames
        {
            set
            {
                ViewState["_columnNames"] = value;
            }
            get
            {
                return (DataTable)ViewState["_columnNames"];
            }
        }
        protected ArrayList ColumnNamesList
        {
            set
            {
                ViewState["_columnNamesList"] = value;
            }
            get
            {
                return (ArrayList)ViewState["_columnNamesList"];
            }
        }
        protected ArrayList TradingPartnersList
        {
            set
            {
                ViewState["_tradingPartnersList"] = value;
            }
            get
            {
                return (ArrayList)ViewState["_tradingPartnersList"];
            }
        }

        protected string Mode
        {
            set
            {
                ViewState["_mode"] = value;
            }
            get
            {
                return (string)ViewState["_mode"];
            }
        }


        protected void Page_Load(object sender, System.EventArgs e)
        {
            this.Form.Action = Request.RawUrl;

            if (!IsPostBack)
            {
                Mode = "SAVE";
                try
                {
                    ColumnNames = Vit.GetDataRecords("SELECT * FROM EDI00105");
                    ColumnNamesList = new ArrayList();

                    foreach (DataRow dr in ColumnNames.Rows)
                    {
                        if (ColumnNamesList.Count == 0)
                            ColumnNamesList.Add("-Select One-");
                        ColumnNamesList.Add(Vit.GetFieldValue(dr, "Column_Name"));
                    }

                    TradingPartnersList = Vit.getArrayList("SELECT Tp_Id FROM EDI00100", "-Select One-");
                    TpId.DataBind();
                }
                catch (Exception ex)
                {
                    ObjMasterClass.WriteLogToFile(ex);
                }

                string tp = Request.QueryString["Tp"];
                if (tp != null && tp.Trim() != "")
                {
                    for (int i = 1; i < TpId.Items.Count; i++)
                    {
                        ListItem li = TpId.Items[i];
                        if (li.Value.Trim().Equals(tp.Trim()))
                        {
                            li.Selected = true;
                            GetTpColumns();
                            BuildHeader();
                        }
                    }
                }
            }
            else
            {
                BuildHeader();
            }
            
            headerTitle.InnerHtml = "FrontOffice - <a href='../Home.aspx' class='lnkhover'>Home</a> > <a href='frmTradingPartnerList.aspx' class='lnkhover'>EDI Trading Partner</a> > Special Fields";
            //lnkEDI.Attributes.Add("Style", "border-radius:5px;background-color:#0E469F;box-shadow:0 1px 2px 0 rgba(0, 0, 0, 0.7);font-weight:bold;font-size:13px;");
            //ulEDI.Attributes.Add("Style", "display:block;");
            //EDI.Attributes.Add("class", "arrow-up active");
            string returnURL = System.Configuration.ConfigurationSettings.AppSettings["specialfields"];
            HttpContext.Current.Session["returnURL"] = returnURL;
        }

        //****************************************************************************************************************		




        private void GetTpColumns()
        {
            if (Mode == "SAVE" && TpId.SelectedIndex > 0)
            {
                string tp = TpId.SelectedValue.Trim();
                TpColumns = Vit.GetDataRecords("SELECT Tp_Id, Column_Name, Row_Id, Column_Id FROM EDI00110 WHERE Tp_Id = '" + tp + "'");
            }
        }
        private void InsertFirstRow()
        {
            AddHdrTableRows(0);
            AddHdrTableCells(0, 5);
            //for (int i = 0; i < tblHdr.Rows[0].Cells.Count; i++)
            //    tblHdr.Rows[0].Cells[i].Width = Unit.Percentage(17);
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
                tc.CssClass = "col-sm-2";
                tblHdr.Rows[rowIndex].Cells.Add(tc);
            }
        }

        private void FillFirstRow()
        {
            for (int i = 0; i < tblHdr.Rows[0].Cells.Count; i++)
            {
                if (tblHdr.Rows[0].Cells[i].Controls.Count == 0)
                    tblHdr.Rows[0].Cells[i].Text = "&nbsp;";
            }
        }

        private void AddControlLabel(string id, string type, int width, int rowIndex, int cellIndex)
        {
            AddControl(id, "label", -1, rowIndex, cellIndex - 1);
            AddControl(id, type, width, rowIndex, cellIndex);
        }

        private void AddControl(string id, string type, int width, int rowIndex, int cellIndex)
        {
            WebControl c = BuildControl(id, type, width);
            AddControlToCell(c, rowIndex, cellIndex);
        }

        private WebControl BuildControl(string id, string type, int width)
        {
            if (type == "text")
            {
                TextBox tb = new TextBox();
                tb.ID = id;
                tb.CssClass = "form-control";
                //tb.Width = width;
                tb.Enabled = false;
                //tb.BackColor = Color.FromName("#C6D7EC");
                return tb;
            }
            if (type == "label")
            {
                Label lbl = new Label();
                lbl.ID = "lbl" + id;
                lbl.Text = id.Replace("_", " ");
                lbl.CssClass = "control-label";
                return lbl;
            }
            if (type == "check")
            {
                CheckBox chk = new CheckBox();
                chk.ID = id;
                //chk.CssClass = "control__indicator";
                chk.Enabled = false;

                return chk;
            }
            return null;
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

        private WebControl BuildCreateTransSet()
        {
            RadioButtonList rbl = new RadioButtonList();
            rbl.ID = "Create_Trans_Set";
            //rbl.CssClass = "radio_btn_erp";
            rbl.RepeatDirection = RepeatDirection.Horizontal;
            rbl.Items.Add(new ListItem("Asn", "ASN"));
            rbl.Items.Add(new ListItem("Invoice", "INV"));
            rbl.Enabled = false;
            rbl.RepeatLayout = RepeatLayout.Flow;

            return rbl;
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
            this.btnEdit.Click += new System.Web.UI.ImageClickEventHandler(this.btnEdit_Click);
            this.btnSave.Click += new System.Web.UI.ImageClickEventHandler(this.btnSave_Click);
            this.btnClear.Click += new System.Web.UI.ImageClickEventHandler(this.btnClear_Click);
            this.btnDelete.Click += new System.Web.UI.ImageClickEventHandler(this.btnDelete_Click);
            this.CustomValidator1.ServerValidate += new System.Web.UI.WebControls.ServerValidateEventHandler(this.CustomValidator1_ServerValidate);

        }
        #endregion



        private void btnEdit_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            if (IsValid)
            {
                Mode = "EDIT";
                ChangeButtonVisible();
                BuildHeader();
            }
        }

        //===================================================================================================

        private void btnSave_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            if (IsValid)
            {
                try
                {
                    DeleteTp();
                    string tp = TpId.SelectedValue.Trim();
                    for (int i = 0; i < tblHdr.Rows.Count; i++)
                    {
                        for (int j = 1; j < tblHdr.Rows[i].Cells.Count; j += 2)
                        {
                            if ((i != 0) || (i == 0 && j != 1 && j != 5))
                            {
                                TableCell tc = tblHdr.Rows[i].Cells[j];
                                foreach (Control c in tc.Controls)
                                {
                                    if (c is DropDownList)
                                    {
                                        DropDownList ddl = (DropDownList)c;
                                        if (ddl.SelectedIndex > 0)
                                        {
                                            string name = ddl.SelectedValue.Trim();
                                            string sql = string.Format(@"INSERT INTO EDI00110 (Tp_Id, Column_Name, Row_Id, Column_Id) 
																			  VALUES ('{0}', '{1}', {2}, {3})", tp, name, i, j);
                                            Vit.UpdateDB(sql);
                                        }
                                    }
                                }
                            }
                        }
                    }
                    ResetTp();
                }
                catch (Exception ex)
                {
                    ObjMasterClass.WriteLogToFile(ex);
                }
            }
        }

        private bool DeleteTp()
        {
            try
            {
                if (TpId.SelectedIndex > 0)
                {
                    string tp = TpId.SelectedValue.Trim();
                    return Vit.UpdateDB("DELETE FROM EDI00110 WHERE Tp_Id = '" + tp + "'");
                }
                return false;
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
                return false;
            }
        }

        //====================================================================================================

        private void BuildHeader()
        {
            try
            {
                tblHdr.Rows.Clear();
                if (TpId.SelectedIndex == 0 || TpColumns == null)
                    return;

                string tp = TpId.SelectedValue.Trim();

                InsertFirstRow();
                AddControlLabel("Trailer_Num", "text", 100, 0, 1);          // row 0, column 1
                AddControl("Create", "label", -1, 0, 4);                    // row 0, column 4
                AddControlToCell(BuildCreateTransSet(), 0, 5);              // row 0, column 5

                if (Mode == "EDIT")
                {
                    for (int i = 0; i < _maxRows; i++)                   // sam max = 4
                    {
                        for (int j = 1; j < _maxCols; j += 2)            // sam max = 6
                        {
                            if ((i != 0) || (i == 0 && j != 1 && j != 5))
                            {
                                int selectedIndex = GetSelectedIndex(i, j);
                                string id = string.Format("ddl_{0}_{1}", i, j);
                                DropDownList ddl = BuildDropDown(id, selectedIndex);
                                ddl.CssClass = "dropdown";
                                AddControlToCell(ddl, i, j);
                            }
                        }
                    }
                }

                if (Mode == "SAVE")
                {
                    foreach (DataRow dr in TpColumns.Rows)
                    {
                        string name = Vit.GetFieldValue(dr, "Column_Name");
                        int row = Vit.GetFieldValueInt(dr, "Row_Id");
                        int col = Vit.GetFieldValueInt(dr, "Column_Id");

                        DataRow[] rows = ColumnNames.Select("Column_Name = '" + name + "'");
                        if (rows.Length > 0)
                        {
                            string ctrl = Vit.GetFieldValue(rows[0], "Column_Control");
                            int max = Vit.GetFieldValueInt(rows[0], "Column_Max_Length");
                            int width = Vit.GetFieldValueInt(rows[0], "Column_Width");

                            AddControlLabel(name, ctrl, width, row, col);

                            if (name == "Delivery_Arrival_Date" || name == "Delivery_Arrival_Time")
                            {
                                Label lbl = BuildExampleLabel(name);
                                AddControlToCell(lbl, row, col + 1);
                            }
                        }
                    }
                }

                FillFirstRow();
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        private int GetSelectedIndex(int row, int column)
        {
            DataRow[] rows = TpColumns.Select(string.Format("Row_Id = {0} AND Column_Id = {1}", row, column));
            if (rows.Length > 0)
            {
                string name = Vit.GetFieldValue(rows[0], "Column_Name");
                return ColumnNamesList.IndexOf(name);
            }
            return -1;
        }

        private DropDownList BuildDropDown(string id, int selectedIndex)
        {
            DropDownList ddl = new DropDownList();
            ddl.ID = id;
            ddl.CssClass = "dropdown";
            ddl.DataSource = ColumnNamesList;
            ddl.DataBind();
            if (selectedIndex >= 0)
                ddl.SelectedIndex = selectedIndex;
            return ddl;
        }

        private Label BuildExampleLabel(string id)
        {
            Label lbl = new Label();
            lbl.ID = "lblExample" + id;
            lbl.CssClass = "control-label";

            if (id == "Delivery_Arrival_Date")
                lbl.Text = "(example " + DateTime.Now.ToShortDateString() + ") ";
            if (id == "Delivery_Arrival_Time")
                lbl.Text = "(example " + DateTime.Now.ToString("HH:mm") + ") ";

            return lbl;
        }

        protected void TpId_SelectedIndexChanged(object sender, System.EventArgs e)
        {
            ResetTp();
        }

        private void btnClear_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            TpId.ClearSelection();
            ResetTp();
        }

        private void ResetTp()
        {
            Mode = "SAVE";
            TpColumns = null;
            ChangeButtonVisible();
            GetTpColumns();
            BuildHeader();
        }

        private void ChangeButtonVisible()
        {
            if (Mode == "EDIT")
            {
                btnEdit.Visible = false;
                btnSave.Visible = true;
                CustomValidator1.Enabled = true;
                btnDelete.CausesValidation = false;
            }
            else
            {
                btnEdit.Visible = true;
                btnSave.Visible = false;
                CustomValidator1.Enabled = false;
                btnDelete.CausesValidation = true;
            }
        }

        private void btnDelete_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            try
            {
                DeleteTp();
                TpId.ClearSelection();
                ResetTp();
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        private void CustomValidator1_ServerValidate(object source, System.Web.UI.WebControls.ServerValidateEventArgs args)
        {
            ArrayList names = new ArrayList();
            ArrayList count = new ArrayList();

            for (int i = 0; i < tblHdr.Rows.Count; i++)
            {
                for (int j = 1; j < tblHdr.Rows[i].Cells.Count; j += 2)
                {
                    if ((i != 0) || (i == 0 && j != 1 && j != 5))
                    {
                        TableCell tc = tblHdr.Rows[i].Cells[j];
                        foreach (Control c in tc.Controls)
                        {
                            if (c is DropDownList)
                            {
                                DropDownList ddl = (DropDownList)c;
                                if (ddl.SelectedIndex > 0)
                                {
                                    string name = ddl.SelectedValue.Trim();
                                    int index = names.IndexOf(name);
                                    if (index >= 0)
                                        count[index] = ((int)count[index]) + 1;
                                    else
                                    {
                                        names.Add(name);
                                        count.Add(1);
                                    }
                                }
                            }
                        }
                    }
                }
            }

            for (int i = 0; i < names.Count; i++)
            {
                if ((int)count[i] < 2)
                {
                    names.RemoveAt(i);
                    count.RemoveAt(i);
                    i--;
                }
            }

            if (names.Count > 0)
            {
                args.IsValid = false;
                CustomValidator1.ErrorMessage = "";

                for (int i = 0; i < names.Count; i++)
                {
                    CustomValidator1.ErrorMessage += (string)names[i];
                    if (i < names.Count - 1)
                        CustomValidator1.ErrorMessage += ", ";
                }
                CustomValidator1.ErrorMessage += " Exists more than once";
            }
            else
                args.IsValid = true;
        }
    }
}