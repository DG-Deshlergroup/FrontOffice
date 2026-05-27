using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using FrontOffice.Components;

public partial class Edi_frminventoryadvicemaintenance : System.Web.UI.Page
{
    MasterClass ObjMasterClass = new MasterClass();

    public ArrayList PartNumberArray
    {
        set { ViewState["PartNumberArray"] = value; }
        get { return (ArrayList)ViewState["PartNumberArray"]; }
    }

    private DataTable GetDataGridTable()
    {
        DataTable dt;
        object o = ViewState["ia"];
        if (o != null)
            dt = (DataTable)o;
        else
            dt = null;
        return dt;
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        this.Form.Action = Request.RawUrl;
        // Master.HeaderName = "EDI - Inventory Advice Maintenance";
        //  Master.MenuSelection = "ASN Maintenance";
        if (!IsPostBack)
        {
            //  Vit.AddTabAttributes(new Object[] { btnAsn, btnIa, btnShipTo, btnSerial });
            BindShipTo();

            if (Request.QueryString.Count > 0)
            {
                string ia = Request.QueryString[0];
                if (ia != null && ia.Trim().Length > 0)
                {
                    this.InvAdviceNo.Text = ia.Trim();
                    Session.Remove("PageId");
                    Session.Remove("iMinLimit");
                    Session.Remove("iMaxLimit");

                    BindInvAdviceNo();
                }
            }
        }

        headerTitle.InnerHtml = "FrontOffice - <a href='../Home.aspx' class='lnkhover'>Home</a> > <a href='frmasnmaintenance.aspx' class='lnkhover'>EDI- ASN Maintenance</a> > Inventory Advice Maintenance";
        //lnkEDI.Attributes.Add("Style", "border-radius:5px;background-color:#0E469F;box-shadow:0 1px 2px 0 rgba(0, 0, 0, 0.7);font-weight:bold;font-size:13px;");
        //ulEDI.Attributes.Add("Style", "display:block;");
        //EDI.Attributes.Add("class", "arrow-up active");
        string returnURL = System.Configuration.ConfigurationSettings.AppSettings["inventoryadvice"];
        HttpContext.Current.Session["returnURL"] = returnURL;
    }

    private void BindShipTo()
    {
        PlantId.DataSource = Vit.getArrayList(@"SELECT Mfg_Plant FROM EDI40040", "-Select One-");
        PlantId.DataBind();
    }

    protected void InvAdviceNo_TextChanged(object sender, EventArgs e)
    {
        try
        {
            string ia = InvAdviceNo.Text;
            ClearForm();
            InvAdviceNo.Text = ia;
            BindInvAdviceNo();
            PurposeCd.Focus();
        }
        catch (Exception ex)
        {
            ObjMasterClass.WriteLogToFile(ex);
        }
    }

    private void BindInvAdviceNo()
    {
        string ia = InvAdviceNo.Text.Trim();

        try
        {
            string sql = "select * from EDI60100 where Inv_Advice_No = '" + ia + "'";
            DataTable dt = Vit.getTable(sql);
            if (dt.Rows.Count > 0)
            {
                SetForm(dt);
                BuildPartNumber();
            }

            InvAdviceNum(ia);
        }
        catch (Exception ex)
        {
            ObjMasterClass.WriteLogToFile(ex);
        }

    }

    private void InvAdviceNum(string IA)
    {
        int iMinLimit = 0;
        int iMaxLimit = 0;

        if (Session["iMinLimit"] != null && Session["iMaxLimit"] != null)
        {
            iMinLimit = Convert.ToInt32(Session["iMinLimit"]);
            iMaxLimit = Convert.ToInt32(Session["iMaxLimit"]);
            if (iMinLimit != 1)
                btnTopPrev.Visible = btnBottomPrevious.Visible = true;
            else
                btnTopPrev.Visible = btnBottomPrevious.Visible = false;
        }
        else
        {
            iMinLimit = 1;
            iMaxLimit = 50;
            Session["PageId"] = 1;
            btnTopNext.Visible = btnBottomNext.Visible = true;
            btnTopPrev.Visible = btnBottomPrevious.Visible = false;
        }

        try
        {
            //sql = "select * from EDI60105 where Inv_Advice_No = '" + ia + "'";
            string sql = @"SELECT * FROM(SELECT *,Row_Number() OVER (ORDER BY Inv_Advice_No DESC) AS Row_Num,COUNT(*) OVER (PARTITION BY 1) AS RowsCnt from                          EDI60105 WHERE Inv_Advice_No='" + IA + "') AS TempTable WHERE Row_Num BETWEEN " + iMinLimit + " AND " + iMaxLimit + @"";

            DataTable dt = Vit.getTable(sql);
            int RowsCnt = 0;

            if (dt.Rows.Count > 0)
                RowsCnt = Convert.ToInt32(dt.Rows[0]["RowsCnt"]);

            if (iMaxLimit >= RowsCnt)
                btnTopNext.Visible = btnBottomNext.Visible = false;
            else
                btnTopNext.Visible = btnBottomNext.Visible = true;

            dt.Columns.Remove("RowsCnt");

            dt.PrimaryKey = new DataColumn[] { dt.Columns["Line_Num"] };
            dt.Columns.Remove("Row_Num");
            ViewState["ia"] = dt;
            FunctionCdGridColumns();
            BindDataGrid();
        }
        catch (Exception ex)
        {
            ObjMasterClass.WriteLogToFile(ex);
        }
    }

    private void SetForm(DataTable dt)
    {
        DataRow dr = dt.Rows[0];
        InvAdviceNo.Text = Vit.GetFieldValue(dr, "Inv_Advice_No");
        ListItem pc = PurposeCd.Items.FindByValue(Vit.GetFieldValue(dr, "Purpose_Cd"));
        if (pc != null)
            pc.Selected = true;
        ListItem fc = FunctionCd.Items.FindByValue(Vit.GetFieldValue(dr, "Function_Cd"));
        if (fc != null)
            fc.Selected = true;
        SelectDropDown(PlantId, Vit.GetFieldValue(dr, "Plant_Id"));
        //Supplier.Text = Vit.GetFieldValue(dr, "Supplier_Cd");        
    }

    private void BuildPartNumber()
    {
        if (PlantId.SelectedIndex > 0)
        {
            string plant = PlantId.SelectedItem.Text.Trim();
            string sql = "select Part_Number from EDI40050 where Mfg_Plant = '" + plant + "'";
            PartNumberArray = Vit.getArrayList(sql, " ");

            string sc = Vit.GetScalar(@"SELECT Supplier_Code FROM EDI40040 WHERE Mfg_Plant = '" + plant + "'");
            if (sc != null)
                Supplier.Text = sc.Trim();
            else
                Supplier.Text = "";
        }
        else
        {
            PartNumberArray = null;
            Supplier.Text = "";
        }
    }

    protected void PlantId_SelectedIndexChanged(object sender, EventArgs e)
    {
        BuildPartNumber();
        if (InvAdviceNo.Text.Trim() != "")
        {
            SaveDetailChanges();
            FunctionCdGridColumns();
            BindDataGrid();
        }
        Supplier.Focus();
    }

    private void ClearForm()
    {
        Vit.changeTextBoxes(tblMain, "Clear");
        InvAdviceNo.Text = "";
        PurposeCd.SelectedIndex = 0;
        FunctionCd.SelectedIndex = 0;
        PlantId.ClearSelection();
        Supplier.Text = "";
        FunctionCdGridColumns();
        ViewState.Remove("ia");
        Session.Remove("PageId");
        Session.Remove("iMinLimit");
        Session.Remove("iMaxLimit");
        PartNumberArray = null;
        BindDataGrid();
    }

    private void SaveDetailChanges()
    {
        DataTable dt = GetDataGridTable();
        try
        {
            foreach (DataGridItem dgItem in dgDetail.Items)
            {
                ListItemType itemType = dgItem.ItemType;
                if (itemType.Equals(ListItemType.Item) || itemType.Equals(ListItemType.AlternatingItem))
                {
                    string ln = GetLineNo(dgItem);
                    DataRow dr = dt.Rows.Find(ln);

                    dr["Inv_Advice_No"] = InvAdviceNo.Text.Trim();
                    dr["Line_Num"] = GetControlNum(dgItem, 1, "LineNum");
                    dr["Part_Number"] = GetControlStr(dgItem, 2, "PartNumber");
                    dr["Eng_Change"] = GetControlStr(dgItem, 3, "EngChange");
                    dr["Project_No"] = GetControlStr(dgItem, 4, "ProjectNo");
                    dr["DSPS_ASN_Number"] = GetControlStr(dgItem, 5, "DSPSASNNumber");
                    dr["DSPS_Supplier_No"] = GetControlStr(dgItem, 6, "DSPSSupplierNo");
                    dr["DSPS_Po_No"] = GetControlStr(dgItem, 7, "DSPSPoNo");
                    dr["DSPS_Ship_Sched_No"] = GetControlStr(dgItem, 8, "DSPSShipSchedNo");
                    dr["Orig_Doc_Id_No"] = GetControlStr(dgItem, 9, "OrigDocIdNo");
                    dr["Contract_No"] = GetControlStr(dgItem, 10, "ContractNo");
                    dr["Cycle_Count_Date"] = GetControlDate(dgItem, 11, "CycleCountDate", 12, "CycleCountTimeHour", "CycleCountTimeMin", "CycleCountTimeAMPM");
                    dr["Last_Shipment_Rcvd"] = GetControlDate(dgItem, 13, "LastShipmentRcvd", 14, "LastShipmentRcvdTimeHour", "LastShipmentRcvdTimeMin", "LastShipmentRcvdTimeAMPM");
                    dr["Qty_Reason"] = GetControlStr(dgItem, 15, "QtyReason");
                    dr["Quantity"] = GetControlNum(dgItem, 16, "Quantity");
                    dr["Uom"] = GetControlStr(dgItem, 17, "Uom");
                    dr["Parent_Part_No"] = GetControlStr(dgItem, 18, "ParentPartNo");
                    dr["Last_Shipment_Sent"] = GetControlDate(dgItem, 19, "LastShipmentSent", 20, "LastShipmentSentTimeHour", "LastShipmentSentTimeMin", "LastShipmentSentTimeAMPM");
                    dr["Parent_Plant_Id"] = GetControlStr(dgItem, 21, "ParentPlantId");
                }
            }
            AcceptChanges(dt);
            ViewState["ia"] = dt;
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

    private void AcceptChanges(DataTable dt)
    {
        if (dt.HasErrors)
        {
            foreach (DataRow errRow in dt.GetErrors())
                errRow.RejectChanges();
        }
        dt.AcceptChanges();
    }

    private object GetControlStr(DataGridItem item, int cellIndex, string field)
    {
        Control c = item.Cells[cellIndex].FindControl(field);
        string s = string.Empty;
        if (c.GetType().Equals(typeof(Label)))
            s = ((Label)c).Text.Trim();
        else if (c.GetType().Equals(typeof(TextBox)))
            s = ((TextBox)c).Text.Trim();
        else if (c.GetType().Equals(typeof(DropDownList)) && ((DropDownList)c).SelectedIndex > 0)
            s = ((DropDownList)c).SelectedItem.Text.Trim();

        return (s.Length > 0) ? s : Convert.DBNull;
    }

    private object GetControlNum(DataGridItem item, int cellIndex, string field)
    {
        object o = GetControlStr(item, cellIndex, field);
        return (o.Equals("") || o.Equals(Convert.DBNull) || !Vit.IsNumber(o.ToString())) ? Convert.DBNull : (object)int.Parse(o.ToString());
    }

    private object GetControlDate(DataGridItem item, int cellIndexDate, string fieldDate, int cellIndexTime, string fieldHour, string fieldMin, string fieldAMPM)
    {
        object date = GetControlStr(item, cellIndexDate, fieldDate);
        if (date != Convert.DBNull)
        {
            string d = string.Format("{0} {1}:{2}:00 {3}", date.ToString().Trim(),
                GetControlStr(item, cellIndexTime, fieldHour),
                GetControlStr(item, cellIndexTime, fieldMin),
                GetControlStr(item, cellIndexTime, fieldAMPM));
            return DateTime.Parse(d);
        }
        else
            return Convert.DBNull;
    }

    private void BindDataGrid()
    {
        dgDetail.DataSource = GetDataGridTable();
        dgDetail.DataBind();
    }

    private void SelectDropDown(DropDownList ddl, string val)
    {
        if (ddl.Items.Count > 0)
            ddl.SelectedIndex = 0;
        foreach (ListItem li in ddl.Items)
        {
            if (li.Text.Trim() == val)
            {
                ddl.ClearSelection();
                li.Selected = true;
            }
        }
    }
    protected void dgDetail_ItemDataBound(object sender, DataGridItemEventArgs e)
    {
        DataGridItem item = e.Item;
        ListItemType type = (ListItemType)item.ItemType;

        try
        {
            if (type == ListItemType.Item || type == ListItemType.AlternatingItem)
            {
                //TextBox textbox = (TextBox)item.Cells[7].FindControl("SecContainerCode");
                //Lookup lookup = (Lookup)item.Cells[7].FindControl("lkpSecContainerCode");
                //lookup.ControlId = textbox.ClientID;
                //textbox = (TextBox)item.Cells[5].FindControl("PrimContainerCode");
                //lookup = (Lookup)item.Cells[5].FindControl("lkpPrimContainerCode");
                //lookup.ControlId = textbox.ClientID;

                ArrayList alHour = new ArrayList();
                for (int i = 1; i < 13; i++)
                    alHour.Add(i.ToString().PadLeft(2, '0'));
                ArrayList alMin = new ArrayList();
                for (int i = 0; i < 60; i++)
                    alMin.Add(i.ToString().PadLeft(2, '0'));

                SelectDropDownGrid(item, 2, "PartNumber", PartNumberArray);
                AddOnBlurDate(item, 11, "CycleCountDate");
                SelectDropDownGrid(item, 12, "CycleCountTimeHour", alHour);
                SelectDropDownGrid(item, 12, "CycleCountTimeMin", alMin);
                SelectDropDownGrid(item, 12, "CycleCountTimeAMPM", null);
                AddOnBlurDate(item, 13, "LastShipmentRcvd");
                SelectDropDownGrid(item, 14, "LastShipmentRcvdTimeHour", alHour);
                SelectDropDownGrid(item, 14, "LastShipmentRcvdTimeMin", alMin);
                SelectDropDownGrid(item, 14, "LastShipmentRcvdTimeAMPM", null);
                AddOnBlurDate(item, 19, "LastShipmentSent");
                SelectDropDownGrid(item, 20, "LastShipmentSentTimeHour", alHour);
                SelectDropDownGrid(item, 20, "LastShipmentSentTimeMin", alMin);
                SelectDropDownGrid(item, 20, "LastShipmentSentTimeAMPM", null);
            }
        }
        catch (Exception ex)
        {
            ObjMasterClass.WriteLogToFile(ex);
        }
    }

    private void SelectDropDownGrid(DataGridItem item, int cell, string name, ArrayList al)
    {
        DropDownList ddl = (DropDownList)item.Cells[cell].FindControl(name);
        if (ddl != null)
        {
            HtmlInputHidden hdn = (HtmlInputHidden)item.Cells[cell].FindControl("hdn" + name);
            if (al != null)
            {
                ddl.DataSource = al;
                ddl.DataBind();
            }
            SelectDropDown(ddl, hdn.Value.Trim());
        }
    }

    private void AddOnBlurDate(DataGridItem item, int cell, string name)
    {
        TextBox tb = (TextBox)item.Cells[cell].FindControl(name);
        if (tb != null)
            tb.Attributes.Add("onBlur", "onBlurDate(this,false)");
    }

    //*************************************************************************
    private void btnNew_Click(object sender, System.EventArgs e)
    {
        SaveDetailChanges();
        AddDataGridRow();
        //dgDetail.CurrentPageIndex = GetLastPageIndex();
        BindDataGrid();
    }
    //*************************************************************************
    private void btnCheckDelete_Click(object sender, System.EventArgs e)
    {
        try
        {
            SaveDetailChanges();
            DataTable dt = GetDataGridTable();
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
                        dt.Rows.Remove(dr);
                    }
                }
            }
            if (delFlag)
            {
                RebuildLineNum(dt);
                ViewState["ia"] = dt;
                //int lastPageIndex = GetLastPageIndex();
                //if (dgDetail.CurrentPageIndex > lastPageIndex)
                //{
                //    if (lastPageIndex == -1)
                //        dgDetail.CurrentPageIndex = 0;
                //    else
                //        dgDetail.CurrentPageIndex = lastPageIndex;
                //}
            }
            BindDataGrid();
        }
        catch (Exception ex)
        {
            ObjMasterClass.WriteLogToFile(ex);
        }
    }

    private void RebuildLineNum(DataTable dt)
    {
        for (int i = 0; i < dt.Rows.Count; i++)
            dt.Rows[i]["Line_Num"] = i + 1;
    }

    private void AddDataGridRow()
    {
        DataTable dt = GetDataGridTable();
        if (dt != null)
        {
            DataRow dr = dt.NewRow();
            dr["Line_Num"] = dt.Rows.Count + 1;
            dt.Rows.Add(dr);
            ViewState["ia"] = dt;
        }
    }

    //private int GetLastPageIndex()
    //{
    //    int rowCount = GetDataGridTable().Rows.Count;
    //    int pageSize = dgDetail.PageSize;
    //    int lastPageIndex = rowCount / pageSize;
    //    if (rowCount % pageSize == 0)
    //        lastPageIndex--;
    //    return lastPageIndex;
    //}
    protected void dgDetail_ItemCreated1(object sender, DataGridItemEventArgs e)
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
            c3.Width = Unit.Percentage(100);
            c3.HorizontalAlign = HorizontalAlign.Right;

            while (item.Cells.Count > 0)
                item.Cells.RemoveAt(0);
            item.Cells.Add(new TableCell());
            //item.Cells.AddRange(new TableCell[] { c1, c2, c3 });

            Table tbl = new Table();
            tbl.Width = Unit.Percentage(100);
            tbl.Rows.Add(new TableRow());
            tbl.Rows[0].Cells.AddRange(new TableCell[] { c1, c2, c3 });
            item.Cells[0].Controls.Add(tbl);

        }
    }
    protected void FunctionCd_SelectedIndexChanged(object sender, EventArgs e)
    {
        FunctionCdGridColumns();
        if (InvAdviceNo.Text.Trim() != "")
        {
            SaveDetailChanges();
            BindDataGrid();
        }
        PlantId.Focus();
    }

    protected void FunctionCdGridColumns()
    {
        string[] raCol = { "Eng Change", "Project No", "DSPS ASN Num", "DSPS Supplier No", "DSPS Po No", "DSPS Ship Sched No", "Contract No" };
        string[] ccCol = { "Orig Doc Id No", "Cycle Count Date", "Cycle Count Time", "Last Shipment Rcvd", "Last Shipment Rcvd Time", "Parent Part No", "Last Shipment Sent", "Last Shipment Sent Time", "Parent Plant Id" };

        foreach (DataGridColumn dgc in dgDetail.Columns)
        {
            dgc.Visible = true;
            if (FunctionCd.SelectedValue == "IA" ||
                FunctionCd.SelectedValue == "RA")
            {
                foreach (string col in ccCol)
                {
                    if (col == dgc.HeaderText)
                        dgc.Visible = false;
                }
            }
            if (FunctionCd.SelectedValue == "IA" ||
                FunctionCd.SelectedValue == "CC")
            {
                foreach (string col in raCol)
                {
                    if (col == dgc.HeaderText)
                        dgc.Visible = false;
                }
            }
        }
    }

    protected void btnSave_Click(object sender, ImageClickEventArgs e)
    {
        SaveDetailChanges();
        if (Page.IsValid)
        {
            if (SaveHeader())
                SaveDetail();
            ClearForm();
        }
    }
    protected void btnClear_Click(object sender, ImageClickEventArgs e)
    {
        ClearForm();
        Session.Remove("PageId");
        Session.Remove("iMinLimit");
        Session.Remove("iMaxLimit");
    }
    protected void btnDelete_Click(object sender, ImageClickEventArgs e)
    {
        string ia = InvAdviceNo.Text;
        ClearForm();
        if (ia != "")
        {
            DeleteDetail(ia);
            DeleteHeader(ia);
        }
    }

    private bool SaveHeader()
    {
        try
        {
            string ia = InvAdviceNo.Text.Trim();
            SqlCommand command = new SqlCommand();
            string s = Vit.GetScalar(@"SELECT * FROM EDI60100 WHERE Inv_Advice_No = '" + ia + @"'");

            if (s == null)
            {
                command.CommandText = @"INSERT INTO EDI60100 (Inv_Advice_No, Purpose_Cd, Function_Cd, Plant_Id, Supplier_Cd) VALUES (" +
                    "@Inv_Advice_No, " +
                    "@Purpose_Cd, " +
                    "@Function_Cd, " +
                    "@Plant_Id, " +
                    "@Supplier_Cd)";
            }
            else
            {
                command.CommandText = "UPDATE EDI60100 SET Purpose_Cd = @Purpose_Cd, " +
                    "Function_Cd = @Function_Cd, " +
                    "Plant_Id = @Plant_Id, " +
                    "Supplier_Cd = @Supplier_Cd " +
                    "WHERE Inv_Advice_No = @Inv_Advice_No";
            }

            command.CommandType = CommandType.Text;
            command.CommandTimeout = 30;
            command.Parameters.Add("@Inv_Advice_No", SqlDbType.Char, 8, "Inv_Advice_No");
            command.Parameters.Add("@Purpose_Cd", SqlDbType.Char, 14, "Purpose_Cd");
            command.Parameters.Add("@Function_Cd", SqlDbType.Char, 2, "Function_Cd");
            command.Parameters.Add("@Plant_Id", SqlDbType.Char, 10, "Plant_Id");
            command.Parameters.Add("@Supplier_Cd", SqlDbType.Char, 15, "Supplier_Cd");

            command.Parameters["@Inv_Advice_No"].Value = ia;
            command.Parameters["@Purpose_Cd"].Value = PurposeCd.SelectedValue;
            command.Parameters["@Function_Cd"].Value = FunctionCd.SelectedValue;
            command.Parameters["@Plant_Id"].Value = PlantId.Text.Trim();
            command.Parameters["@Supplier_Cd"].Value = Supplier.Text.Trim();
            Vit.UpdateDB(command);
        }
        catch (Exception e)
        {
            string m = e.Message;
            return false;
        }
        return true;
    }

    private void SaveDetail()
    {
        string ia = InvAdviceNo.Text.Trim();
        DeleteDetail(ia);
        DataTable dt = GetDataGridTable();
        if (dt != null)
        {
            try
            {
                SqlCommand command = new SqlCommand();
                command.CommandText = @"INSERT INTO EDI60105 (Inv_Advice_No, Line_Num, Part_Number, Eng_Change, Project_No, DSPS_ASN_Number, DSPS_Supplier_No, DSPS_Po_No, DSPS_Ship_Sched_No, Orig_Doc_Id_No, Contract_No, Cycle_Count_Date, Last_Shipment_Rcvd, Qty_Reason, Quantity, Uom, Parent_Part_No, Last_Shipment_Sent, Parent_Plant_Id) VALUES (" +
                    "@Inv_Advice_No, " +
                    "@Line_Num, " +
                    "@Part_Number, " +
                    "@Eng_Change, " +
                    "@Project_No, " +
                    "@DSPS_ASN_Number, " +
                    "@DSPS_Supplier_No, " +
                    "@DSPS_Po_No, " +
                    "@DSPS_Ship_Sched_No, " +
                    "@Orig_Doc_Id_No, " +
                    "@Contract_No, " +
                    "@Cycle_Count_Date, " +
                    "@Last_Shipment_Rcvd, " +
                    "@Qty_Reason, " +
                    "@Quantity, " +
                    "@Uom, " +
                    "@Parent_Part_No, " +
                    "@Last_Shipment_Sent, " +
                    "@Parent_Plant_Id )";

                command.CommandType = CommandType.Text;
                command.CommandTimeout = 30;

                command.Parameters.Add("@Inv_Advice_No", SqlDbType.Char, 8, "Inv_Advice_No");
                command.Parameters.Add("@Line_Num", SqlDbType.Decimal, 9, "Line_Num");
                command.Parameters.Add("@Part_Number", SqlDbType.Char, 30, "Part_Number");
                command.Parameters.Add("@Eng_Change", SqlDbType.Char, 8, "Eng_Change");
                command.Parameters.Add("@Project_No", SqlDbType.Char, 6, "Project_No");
                command.Parameters.Add("@DSPS_ASN_Number", SqlDbType.Char, 8, "DSPS_ASN_Number");
                command.Parameters.Add("@DSPS_Supplier_No", SqlDbType.Char, 8, "DSPS_Supplier_No");
                command.Parameters.Add("@DSPS_Po_No", SqlDbType.Char, 10, "DSPS_Po_No");
                command.Parameters.Add("@DSPS_Ship_Sched_No", SqlDbType.Char, 10, "DSPS_Ship_Sched_No");
                command.Parameters.Add("@Orig_Doc_Id_No", SqlDbType.Char, 8, "Orig_Doc_Id_No");
                command.Parameters.Add("@Contract_No", SqlDbType.Char, 12, "Contract_No");
                command.Parameters.Add("@Cycle_Count_Date", SqlDbType.DateTime, 8, "Cycle_Count_Date");
                command.Parameters.Add("@Last_Shipment_Rcvd", SqlDbType.DateTime, 8, "Last_Shipment_Rcvd");
                command.Parameters.Add("@Qty_Reason", SqlDbType.Char, 2, "Qty_Reason");
                command.Parameters.Add("@Quantity", SqlDbType.Decimal, 9, "Quantity");
                command.Parameters.Add("@Uom", SqlDbType.Char, 4, "Uom");
                command.Parameters.Add("@Parent_Part_No", SqlDbType.Char, 30, "Parent_Part_No");
                command.Parameters.Add("@Last_Shipment_Sent", SqlDbType.DateTime, 8, "Last_Shipment_Sent");
                command.Parameters.Add("@Parent_Plant_Id", SqlDbType.Char, 10, "Parent_Plant_Id");

                int i = 0;
                foreach (DataRow dr in dt.Rows)
                {
                    if (!RowIsEmpty(dr))
                    {
                        i++;
                        command.Parameters["@Inv_Advice_No"].Value = dr["Inv_Advice_No"];
                        command.Parameters["@Line_Num"].Value = i;
                        command.Parameters["@Part_Number"].Value = dr["Part_Number"];
                        command.Parameters["@Eng_Change"].Value = dr["Eng_Change"];
                        command.Parameters["@Project_No"].Value = dr["Project_No"];
                        command.Parameters["@DSPS_ASN_Number"].Value = dr["DSPS_ASN_Number"];
                        command.Parameters["@DSPS_Supplier_No"].Value = dr["DSPS_Supplier_No"];
                        command.Parameters["@DSPS_Po_No"].Value = dr["DSPS_Po_No"];
                        command.Parameters["@DSPS_Ship_Sched_No"].Value = dr["DSPS_Ship_Sched_No"];
                        command.Parameters["@Orig_Doc_Id_No"].Value = dr["Orig_Doc_Id_No"];
                        command.Parameters["@Contract_No"].Value = dr["Contract_No"];
                        command.Parameters["@Cycle_Count_Date"].Value = dr["Cycle_Count_Date"];
                        command.Parameters["@Last_Shipment_Rcvd"].Value = dr["Last_Shipment_Rcvd"];
                        command.Parameters["@Qty_Reason"].Value = dr["Qty_Reason"];
                        command.Parameters["@Quantity"].Value = dr["Quantity"];
                        command.Parameters["@Uom"].Value = dr["Uom"];
                        command.Parameters["@Parent_Part_No"].Value = dr["Parent_Part_No"];
                        command.Parameters["@Last_Shipment_Sent"].Value = dr["Last_Shipment_Sent"];
                        command.Parameters["@Parent_Plant_Id"].Value = dr["Parent_Plant_Id"];
                        Vit.UpdateDB(command);
                    }
                }
            }
            catch (Exception ex)
            {
                string m = ex.Message;
                ObjMasterClass.WriteLogToFile(ex);
            }
        }
    }

    private bool RowIsEmpty(DataRow dr)
    {
        string[] fields = new string[] { "Part_Number", "Qty_Reason", "Quantity", "Uom" };
        foreach (string s in fields)
        {
            if (dr[s].Equals(null) || dr[s].Equals(Convert.DBNull) || dr[s].ToString().Trim().Equals(""))
                return true;
        }
        return false;
    }

    private void DeleteHeader(string ia)
    {
        string sql = "DELETE FROM EDI60100 WHERE Inv_Advice_No = " + ia;
        Vit.UpdateDB(sql);
    }
    private void DeleteDetail(string ia)
    {
        string sql = "DELETE FROM EDI60105 WHERE Inv_Advice_No = " + ia;
        Vit.UpdateDB(sql);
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

        int PageId = Convert.ToInt32(Session["PageId"]);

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

        Session["iMinLimit"] = iMinLimit;
        Session["iMaxLimit"] = iMaxLimit;

        string ia = InvAdviceNo.Text.Trim();
        InvAdviceNum(ia);
    }
}
