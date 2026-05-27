using System.Data;
using System.Drawing;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using FrontOffice.Components;
using System.Collections;
using System;

namespace FrontOffice.Edi
{
    public partial class frmasnserial : System.Web.UI.Page
    {
        MasterClass ObjMasterClass = new MasterClass();

        protected DataSet dsDetail = new DataSet();

        protected void Page_Load(object sender, System.EventArgs e)
        {
            // Vit.AddTabAttributes(new Object[] { btnAsn, btnShipTo, btnSerial });


            //     BindLookupData();

            this.Form.Action = Request.RawUrl;
            Invoice_Num.Text = Invoice_Num.Text.ToUpper();
            Part_Number.Text = Part_Number.Text.ToUpper();

            if (IsPostBack)
                RebindDataGridNewRow(dgDetail, dsDetail, "Detail", InsertRows);

            headerTitle.InnerHtml = "FrontOffice - <a href='../Home.aspx' class='lnkhover'>Home</a> > <a href='frmasnmaintenance.aspx' class='lnkhover'>EDI- ASN Maintenance</a> > ASN Serial";
            //lnkEDI.Attributes.Add("Style", "border-radius:5px;background-color:#0E469F;box-shadow:0 1px 2px 0 rgba(0, 0, 0, 0.7);font-weight:bold;font-size:13px;");
            //ulEDI.Attributes.Add("Style", "display:block;");
            //EDI.Attributes.Add("class", "arrow-up active");
            string returnURL = System.Configuration.ConfigurationSettings.AppSettings["serial"];
            HttpContext.Current.Session["returnURL"] = returnURL;
        }

        protected void BindLookupData()
        {
            try
            {
                if (lkpInvoice_Num.ReturnRow != null)
                {
                    Part_Number.Text = lkpInvoice_Num.ReturnRow[2].ToString().Trim();
                    BindDetail();
                }
                else
                    //netwin code
                    if (array_store.Value != "")
                    {
                        string[] ar = array_store.Value.Split('|');
                        Part_Number.Text = ar[1].ToString().Trim();
                        BindDetail();

                    }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }


        #region DataGrid Insert New Row
        protected int numberEmptyRows = 1;
        protected int minRows = 6;

        private void BindDataGridNewRow(DataGrid dgNewRow, DataSet dsNewRow, string tableName)
        {
            try
            {
                ArrayList columnNames = new ArrayList();
                for (int i = 0; i < dsNewRow.Tables[tableName].Columns.Count; i++)
                    columnNames.Add(dsNewRow.Tables[tableName].Columns[i].ColumnName);
                ViewState[tableName] = columnNames;

                AddEmptyRows(dsNewRow.Tables[tableName], columnNames.Count);
                dgNewRow.DataSource = dsNewRow;
                dgNewRow.DataBind();
                AddOnChangeEvent(0, dgNewRow, columnNames);
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        private bool RebindDataGridNewRow(DataGrid dgNewRow, DataSet dsNewRow, string tableName, HtmlInputHidden hiddenField)
        {
            if (hiddenField != null && !hiddenField.Value.Equals("0") && !hiddenField.Value.Trim().Equals(""))
            {
                ArrayList columnNames = (ArrayList)ViewState[tableName];

                int nextField = Int32.Parse(hiddenField.Value) + 1;
                hiddenField.Value = "0";
                int countColumns = dgNewRow.Columns.Count;

                dsNewRow.Tables.Add(tableName);
                for (int j = 0; j < columnNames.Count; j++)
                    dsNewRow.Tables[tableName].Columns.Add(columnNames[j].ToString());

                for (int i = 0; i < dgNewRow.Items.Count; i++)
                {
                    String[] column = new String[columnNames.Count];
                    bool empty = true;
                    for (int j = 0; j < columnNames.Count; j++)
                    {
                        Control cntl = dgNewRow.Items[i].FindControl(columnNames[j].ToString());
                        string type = cntl.GetType().Name;

                        if (type == "TextBox")
                            column[j] = ((TextBox)cntl).Text;

                        if (type == "DropDownList")
                            column[j] = ((DropDownList)cntl).SelectedItem.Value;

                        if (type == "CheckBox")
                            column[j] = (((CheckBox)cntl).Checked) ? "M" : "O";

                        if (type == "TextBox" && column[j] != null && !column[j].Trim().Equals(""))
                            empty = false;
                    }

                    if (!empty)
                        dsNewRow.Tables[tableName].Rows.Add(column);
                    else
                    {
                        if ((i + 1) * countColumns < nextField)
                            nextField -= countColumns;
                    }
                }
                AddEmptyRows(dsNewRow.Tables[tableName], columnNames.Count);
                dgNewRow.DataSource = dsNewRow;
                dgNewRow.DataBind();
                AddOnChangeEvent(nextField, dgNewRow, columnNames);
                return true;
            }
            else
                return false;
        }

        private void AddEmptyRows(DataTable dataTable, int numberColumns)
        {
            try
            {
                int rowsCount = dataTable.Rows.Count;
                int rowsToAdd = (rowsCount >= minRows) ? numberEmptyRows : (minRows - rowsCount);
                for (int i = 0; i < rowsToAdd; i++)
                    dataTable.Rows.Add(new String[numberColumns]);
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        private void AddOnChangeEvent(int focusCell, DataGrid dgNewRow, ArrayList columnNames)
        {
            int count = 0;
            for (int i = 0; i < dgNewRow.Items.Count; i++)
            {
                for (int j = 0; j < columnNames.Count; j++)
                    AddSetFocus((WebControl)dgNewRow.Items[i].FindControl(columnNames[j].ToString()), focusCell, ref count, dgNewRow.ID);
            }
        }

        //private void AddSetFocus(TextBox tb, int focusCell, ref int count, string DataGridId)
        private void AddSetFocus(WebControl tb, int focusCell, ref int count, string DataGridId)
        {
            tb.Attributes.Add("onfocus", "OnFocusGrid(this.name)");
            tb.Attributes.Add("onblur", "OnBlurGrid(this.name," + minRows + ")");
            count++;
            if (focusCell > 1 && focusCell == count)
                RegisterStartupScript("FocusSelect", Vit.SetFocusSelect(tb.ClientID));
        }
        #endregion

        #region Web Form Designer generated code
        override protected void OnInit(EventArgs e)
        {
            // this.banner.TOCClick += new FrontOffice.UserControls.Banner.TOCClickHandler(this.banner_TOCClick);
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
            this.btnSave.Click += new System.Web.UI.ImageClickEventHandler(this.btnSave_Click);
            this.btnClear.Click += new System.Web.UI.ImageClickEventHandler(this.btnClear_Click);
            this.btnDelete.Click += new System.Web.UI.ImageClickEventHandler(this.btnDelete_Click);

        }
        #endregion

        private void btnClear_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            ClearFields(0);
        }

        private void btnSave_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            if (Page.IsValid && DeleteDetail())
            {
                try
                {
                    SaveDetail();
                    ClearFields(0);
                }
                catch (Exception ex)
                {
                    ObjMasterClass.WriteLogToFile(ex);
                }
            }
        }
        private void btnDelete_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            if (Page.IsValid && DeleteDetail())
                ClearFields(0);
        }
        private bool DeleteDetail()
        {
            string inv = Invoice_Num.Text.Trim();
            string part = Part_Number.Text.Trim();
            string sql = @"DELETE FROM EDI20120 WHERE Invoice_Num = " + inv + @" AND Part_Number = '" + part + @"'";
            return Vit.UpdateDB(sql);
        }
        private void SaveDetail()
        {
            string inv = Invoice_Num.Text.Trim();
            string part = Part_Number.Text.Trim();
            ArrayList serialArray = new ArrayList();
            ArrayList qtyArray = new ArrayList();
            try
            {
                for (int i = 0; i < dgDetail.Items.Count; i++)
                {
                    string serial = ((TextBox)dgDetail.Items[i].FindControl("Serial_Num")).Text.Trim();
                    string qty = ((TextBox)dgDetail.Items[i].FindControl("Ship_Quantity")).Text.Trim();
                    if (serial.Length > 0 && Vit.IsNumber(serial) && qty.Length > 0 && Vit.IsNumber(qty))
                    {
                        if (!serialArray.Contains(serial))
                        {
                            serialArray.Add(serial);
                            qtyArray.Add(qty);
                        }
                    }
                }
                for (int i = 0; i < serialArray.Count; i++)
                {
                    string SQL = @"INSERT INTO EDI20120 VALUES (" +
                        inv + @",'" +
                        part + @"'," +
                        serialArray[i].ToString() + @"," +
                        qtyArray[i].ToString() + @")";
                    Vit.UpdateDB(SQL);
                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }


        protected void Invoice_Num_TextChanged(object sender, System.EventArgs e)
        {
            ClearFields(1);
            SetFocus("Part_Number");
            BindLookupData();
        }
        protected void Part_Number_TextChanged(object sender, System.EventArgs e)
        {
            ClearFields(2);
            SetFocus("Part_Number");
            BindDetail();
        }
        private void BindDetail()
        {
            string inv = Invoice_Num.Text.Trim();
            string part = Part_Number.Text.Trim();

            try
            {
                if (inv.Length > 0 && part.Length > 0)
                {
                    string SQL = @"SELECT Serial_Num, Ship_Quantity FROM EDI20120 " +
                        @"WHERE (Invoice_Num = '" + inv +
                        @"') AND (Part_Number LIKE '" + part.Replace(' ', '%') +          // sam 
                        @"')";

                    DataTable dt = Vit.GetDataRecords(SQL);
                    dt.TableName = "Detail";
                    if (dsDetail.Tables.IndexOf("Detail") >= 0)
                        dsDetail.Tables.Remove("Detail");
                    dsDetail.Tables.Add(dt);
                    BindDataGridNewRow(dgDetail, dsDetail, "Detail");
                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }
        private new void SetFocus(string field)
        {
            if (!IsStartupScriptRegistered("Focus"))
                RegisterStartupScript("Focus", Vit.SetFocusSelect(field));
        }
        private void ClearFields(int index)
        {
            switch (index)
            {
                case 0:
                    Invoice_Num.Text = "";
                    goto case 1;
                case 1:
                    Part_Number.Text = "";
                    goto case 2;
                case 2:
                    dgDetail.DataSource = null;
                    dgDetail.DataBind();
                    break;
            }
        }
    }
}