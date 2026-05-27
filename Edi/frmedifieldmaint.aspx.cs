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

    public partial class frmedifieldmaint : System.Web.UI.Page
    {
        MasterClass ObjMasterClass = new MasterClass();
        protected System.Data.SqlClient.SqlConnection cn;
        protected DataSet dsCode = new DataSet();

        protected void Page_Load(object sender, System.EventArgs e)
        {
            this.Form.Action = Request.RawUrl;
            if (!this.Page.IsPostBack)
            {
                BindTransSet();
            }
            else
                RebindDataGridNewRow(dgCode, dsCode, "Code", InsertRows);

            headerTitle.InnerHtml = "FrontOffice - <a href='../Home.aspx' class='lnkhover'>Home</a> > <a href='frmparamsetup.aspx' class='lnkhover'>EDI System Setup</a> > Application File";
            //lnkEDI.Attributes.Add("Style", "border-radius:5px;background-color:#0E469F;box-shadow:0 1px 2px 0 rgba(0, 0, 0, 0.7);font-weight:bold;font-size:13px;");
            //ulEDI.Attributes.Add("Style", "display:block;");
            //EDI.Attributes.Add("class", "arrow-up active");
            string returnURL = System.Configuration.ConfigurationSettings.AppSettings["applicationfile"];
            HttpContext.Current.Session["returnURL"] = returnURL;
        }

        //*******************************************************************************************

        #region Web Form Designer generated code
        override protected void OnInit(EventArgs e)
        {
            //
            // CODEGEN: This call is required by the ASP.NET Web Form Designer.
            //
            InitializeComponent();
            cn = new System.Data.SqlClient.SqlConnection(System.Configuration.ConfigurationSettings.AppSettings["cn.ConnectionString"]);
            base.OnInit(e);
        }

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.cvName.ServerValidate += new System.Web.UI.WebControls.ServerValidateEventHandler(this.cvName_ServerValidate);
            this.dgCode.ItemDataBound += new System.Web.UI.WebControls.DataGridItemEventHandler(this.dgCode_ItemDataBound);
            this.btnSave.Click += new System.Web.UI.ImageClickEventHandler(this.btnSave_Click);
            this.btnClear.Click += new System.Web.UI.ImageClickEventHandler(this.btnClear_Click);
            this.btnDelete.Click += new System.Web.UI.ImageClickEventHandler(this.btnDelete_Click);
        }
        #endregion


        #region DataGrid Insert New Row
        protected int numberEmptyRows = 1;
        protected int minRows = 6;

        private bool RebindDataGridNewRow(DataGrid dgNewRow, DataSet dsNewRow, string tableName, HtmlInputHidden hiddenField)
        {
            try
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
                    dgNewRow.DataSource = dsNewRow;
                    dgNewRow.DataBind();
                    return true;
                }
                else
                    return false;
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
                return false;
            }
        }

        #endregion

        //*******************************************************************************************

        private void BindTransSet()
        {
            try
            {
                string SQL = @"SELECT Trans_Set_Id FROM EDI00135";
                TransSet.DataSource = Vit.getArrayList(SQL, "-Select One-");
                TransSet.DataBind();
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        //***************************************************************************		

        //*******************************************************************************************		

        protected void TransSet_SelectedIndexChanged(object sender, System.EventArgs e)
        {
            SelectedIndexChanged();
        }

        //********************************************************************************************

        private void btnSave_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            if (Page.IsValid)
            {
                try
                {
                    DeleteCode();
                    AddCode();
                    SelectedIndexChanged();
                }
                catch (Exception ex)
                {
                    ObjMasterClass.WriteLogToFile(ex);
                }
            }
        }

        private void btnDelete_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            try
            {
                DeleteCode();
                SelectedIndexChanged();
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        private void btnClear_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            SelectedIndexChanged();
        }

        protected void ButtonAddRow_Click(object sender, EventArgs e)
        {
            DataTable dtDgCode = GetDataGridAllRecords();

            DataRow dr = dtDgCode.NewRow();
            dtDgCode.Rows.Add(dr);

            dgCode.DataSource = dtDgCode;
            dgCode.DataBind();

            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "scrolltobottom", "ScrollToBottom();", true);
        }

        //*******************************************************************************************

        private void SelectedIndexChanged()
        {
            try
            {
                if (TransSet.SelectedIndex > 0)
                {
                    string SQL = @"SELECT  Seg_Id, Column_Name, Data_Type " +
                        @"FROM   EDI60000 " +
                        @"WHERE (Trans_Set_Id = '" + TransSet.SelectedItem.Value + @"') ORDER BY Seg_Id";

                    DataTable dt = Vit.GetDataRecords(SQL);
                    dt.TableName = "Code";
                    dsCode.Tables.Add(dt);

                    dgCode.DataSource = dsCode;
                    dgCode.DataBind();
                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        private bool DeleteCode()
        {
            string SQL = @"DELETE FROM EDI60000 WHERE (Trans_Set_Id = '" + TransSet.SelectedItem.Value + @"')";
            return Vit.UpdateDB(SQL);
        }

        private void AddCode()
        {
            try
            {
                DataTable dtDgCode = GetDataGridAllRecords();

                if (dtDgCode.Rows.Count > 0)
                {
                    DataView dv = dtDgCode.DefaultView;
                    dv.Sort = "Seg_Id, Column_Name";

                    DataTable dtSortedTable = dv.ToTable();

                    DataColumn dcLineNum = new DataColumn();
                    dcLineNum.ColumnName = "Line_No";
                    dcLineNum.DataType = System.Type.GetType("System.Int32");
                    dcLineNum.AutoIncrement = true;
                    dcLineNum.AutoIncrementSeed = 0;
                    dcLineNum.AutoIncrementStep = 1;
                    dtSortedTable.Columns.Add(dcLineNum);

                    dtSortedTable.Columns["Line_No"].SetOrdinal(1);

                    for (int i = 0; i < dtSortedTable.Rows.Count; i++)
                    {
                        dtSortedTable.Rows[i]["Line_No"] = i;
                    }

                    Vit.BulkInsertionToTable(dtSortedTable, "EDI60000");
                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        private DataTable GetDataGridAllRecords()
        {
            DataTable dtDgCode = new DataTable();

            string transSetId = TransSet.SelectedItem.Value.Trim();

            dtDgCode.Columns.Add("Trans_Set_Id", typeof(string));
            dtDgCode.Columns.Add("Column_Name", typeof(string));
            dtDgCode.Columns.Add("Seg_Id", typeof(string));
            dtDgCode.Columns.Add("Data_Type", typeof(string));

            for (int i = 0; i < dgCode.Items.Count; i++)
            {
                string segId = ((TextBox)dgCode.Items[i].FindControl("Seg_Id")).Text.Trim();
                string columnName = ((TextBox)dgCode.Items[i].FindControl("Column_Name")).Text.Trim();
                string dataType = ((DropDownList)dgCode.Items[i].FindControl("Data_Type")).SelectedItem.Value;
                if (segId.Length > 0 && columnName.Length > 0 && dataType.Length > 0)
                    dtDgCode.Rows.Add(new string[] { transSetId, columnName, segId, dataType });
            }

            return dtDgCode;
        }

        private void cvName_ServerValidate(object source, System.Web.UI.WebControls.ServerValidateEventArgs args)
        {
            ArrayList al = new ArrayList();
            foreach (DataGridItem dgi in dgCode.Items)
            {
                object o = dgi.Cells[1].FindControl("Column_Name");
                if (o != null)
                {
                    string col = ((TextBox)o).Text.Trim();

                    if (col != "")
                    {

                        if (Count(col) > 1 && al.IndexOf(col) < 0)
                            al.Add(col);
                    }
                }
            }

            if (al.Count > 0)
            {
                args.IsValid = false;
                cvName.ErrorMessage = "";

                for (int i = 0; i < al.Count; i++)
                {
                    cvName.ErrorMessage += (string)al[i];
                    if (i < al.Count - 1)
                        cvName.ErrorMessage += ", ";
                }
                cvName.ErrorMessage += " Exists more than once";
            }
            else
                args.IsValid = true;
        }

        private int Count(string col)
        {
            int count = 0;

            try
            {
                foreach (DataGridItem dgi in dgCode.Items)
                {
                    object o = dgi.Cells[1].FindControl("Column_Name");
                    if (o != null)
                    {
                        string colm = ((TextBox)o).Text.Trim();
                        if (colm != "")
                        {
                            if (colm == col)
                                count++;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
            return count;
        }

        private void dgCode_ItemDataBound(object sender, System.Web.UI.WebControls.DataGridItemEventArgs e)
        {
            try
            {
                DataGridItem dgi = (DataGridItem)e.Item;
                if (dgi.ItemType == ListItemType.Item ||
                    dgi.ItemType == ListItemType.AlternatingItem)
                {
                    DropDownList dataType = (DropDownList)dgi.Cells[2].FindControl("Data_Type");
                    string dataTypeVal = Vit.GetFieldValue(((DataRowView)dgi.DataItem).Row, "Data_Type");

                    ListItem listItem = dataType.Items.FindByValue(dataTypeVal);
                    if (listItem != null)
                        listItem.Selected = true;
                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }
    }
}