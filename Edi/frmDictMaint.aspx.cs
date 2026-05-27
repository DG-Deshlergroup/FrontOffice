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
    public partial class frmdictmaint : System.Web.UI.Page
    {
        MasterClass ObjMasterClass = new MasterClass();

        protected System.Web.UI.WebControls.Label lblSegName;
        protected System.Web.UI.WebControls.Label lblTransSetName;
        protected System.Web.UI.WebControls.TextBox SegName;

        protected System.Web.UI.WebControls.HyperLink HyperLink1;
        protected DataSet dsDetail = new DataSet();

        protected void Page_Load(object sender, System.EventArgs e)
        {
            this.Form.Action = Request.RawUrl;

            VersionNo.Text = VersionNo.Text.ToUpper();
            TransSetId.Text = TransSetId.Text.ToUpper();

            if (IsPostBack)
                RebindDataGridNewRow(dgDetail, dsDetail, "Detail", InsertRows);

            headerTitle.InnerHtml = "FrontOffice - <a href='../Home.aspx' class='lnkhover'>Home</a> > <a href='frmdictmaint.aspx' class='lnkhover'>EDI- Dictionary Maintenance</a> > Trans. Sets";
            //lnkEDI.Attributes.Add("Style", "border-radius:5px;background-color:#0E469F;box-shadow:0 1px 2px 0 rgba(0, 0, 0, 0.7);font-weight:bold;font-size:13px;");
            //ulEDI.Attributes.Add("Style", "display:block;");
            //EDI.Attributes.Add("class", "arrow-up active");
            string returnURL = System.Configuration.ConfigurationSettings.AppSettings["transset"];
            HttpContext.Current.Session["returnURL"] = returnURL;
        }

        #region DataGrid Insert New Row
        protected int numberEmptyRows = 1;
        protected int minRows = 6;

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
                
                dgNewRow.DataSource = dsNewRow;
                dgNewRow.DataBind();
                return true;
            }
            else
                return false;
        }

        #endregion

        //***********************************************************************************
        protected ArrayList BindSegId()
        {
            string SQL = @"SELECT Seg_Id FROM EDI00145";
            return Vit.getArrayList(SQL, "-Select One-");
        }
        //**********************************************************************************
        #region Web Form Designer generated code
        override protected void OnInit(EventArgs e)
        {
            //  this.banner.TOCClick += new FrontOffice.UserControls.Banner.TOCClickHandler(this.banner_TOCClick);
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
            this.dgDetail.ItemDataBound += new System.Web.UI.WebControls.DataGridItemEventHandler(this.dgDetail_ItemDataBound);

        }
        #endregion




        //**************************************************************************
        protected void ButtonAddRow_Click(object sender, EventArgs e)
        {
            DataTable dtDgDetail = GetDataGridAllRecords();

            DataRow dr = dtDgDetail.NewRow();
            dtDgDetail.Rows.Add(dr);

            dgDetail.DataSource = dtDgDetail;
            dgDetail.DataBind();

            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "scrolltobottom", "ScrollToBottom();", true);
        }

        protected void VersionNo_TextChanged(object sender, System.EventArgs e)
        {
            try
            {
                ClearFields(1);
                SetFocus("TransSetId");

                if (Lookup1.ReturnRow != null)
                {
                    TransSetId.Text = Lookup1.ReturnRow[2].ToString().Trim();
                    TransSetName.Text = Lookup1.ReturnRow[3].ToString().Trim();
                    SelectDropDown(TransSetArea, Lookup1.ReturnRow[4].ToString().Trim());
                    BindDetail();
                }
                else
                {
                    if (array_store.Value != "")
                    {
                        string[] ar = array_store.Value.Split('|');
                        TransSetId.Text = ar[1].ToString().Trim();
                        TransSetName.Text = ar[2].ToString().Trim();
                        SelectDropDown(TransSetArea, ar[3].ToString().Trim());
                        BindDetail();
                    }
                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }
        protected void TransSetId_TextChanged(object sender, System.EventArgs e)
        {
            ClearFields(2);
            SetFocus("TransSetName");

            TransSetName.Text = GetDescription(TransSetId.Text.Trim());
            BindDetail();

        }
        protected void TransSetArea_SelectedIndexChanged(object sender, System.EventArgs e)
        {
            RefreshDetail();
        }
        private void RefreshDetail()
        {
            ClearFields(4);
            BindDetail();
        }
        private void SelectDropDown(DropDownList ddl, string val)
        {
            ddl.ClearSelection();
            foreach (ListItem li in ddl.Items)
            {
                if (li.Text.Trim() == val)
                    li.Selected = true;
            }
        }
        private void SetFocus(string field)
        {
            if (!IsStartupScriptRegistered("Focus"))
                RegisterStartupScript("Focus", Vit.SetFocusSelect(field));
        }
        private string GetDescription(string id)
        {
            if (id != "")
            {
                string name = Vit.GetScalar(@"SELECT Trans_Set_Name FROM EDI00135 WHERE Trans_Set_Id = '" + id + @"'");
                if (name != null)
                    return name;
            }
            return "";
        }
        private void BindDetail()
        {
            try
            {
                string vers = VersionNo.Text.Trim();
                string id = TransSetId.Text.Trim();
                string area = TransSetArea.SelectedItem.Text.Trim();

                if (vers != "" && id != "" && area != "")
                {
                    string SQL = @"SELECT Seg_Pos, Seg_Id, Seg_Req, Seg_Max_Use, Seg_Loop_Id, Seg_Loop_Repeat FROM   EDI00130 " +
                        @"WHERE (Version_No = '" + vers +
                        @"') AND (Trans_Set_Id = '" + id +
                        @"') AND (Trans_Set_Area = '" + area +
                        @"')";

                    DataTable dt = Vit.GetDataRecords(SQL);
                    dt.TableName = "Detail";
                    DataView dv = new DataView(dt);
                    dsDetail.Tables.Add(dt);

                    dgDetail.DataSource = dsDetail;
                    dgDetail.DataBind();
                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        private void ClearFields(int index)
        {
            switch (index)
            {
                case 0:
                    VersionNo.Text = "";
                    goto case 1;
                case 1:
                    TransSetId.Text = "";
                    goto case 2;
                case 2:
                    TransSetName.Text = "";
                    goto case 3;
                case 3:
                    TransSetArea.ClearSelection();
                    goto case 4;
                case 4:
                    dgDetail.DataSource = null;
                    dgDetail.DataBind();

                    break;
            }
        }

        //****************************************************************************************

        private void btnSave_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            if (Page.IsValid)
            {
                try
                {
                    AddTransSetName();
                    DeleteTransSet();
                    AddTransSet();
                    RefreshDetail();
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
                if (Page.IsValid && DeleteTransSet())
                {
                    DeleteTransSetName();
                    RefreshDetail();
                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        private void btnClear_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            ClearFields(0);
        }

        private bool DeleteTransSet()
        {
            try
            {
                string SQL = @"DELETE FROM EDI00130 WHERE (Version_No = '" + VersionNo.Text.Trim() +
                        @"') AND (Trans_Set_Id = '" + TransSetId.Text.Trim() +
                        @"') AND (Trans_Set_Area = '" + TransSetArea.SelectedItem.Text.Trim() +
                        @"')";
                return Vit.UpdateDB(SQL);
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
                return false;
            }
        }

        private bool DeleteTransSetName()
        {
            string trans = Vit.GetScalar(@"SELECT Trans_Set_Id FROM EDI00130 WHERE (Trans_Set_Id = '" + TransSetId.Text.Trim() + @"')");
            if (trans == null)
            {
                string SQL = @"DELETE FROM EDI00135 WHERE (Trans_Set_Id = '" + TransSetId.Text.Trim() + @"')";
                return Vit.UpdateDB(SQL);
            }
            return false;
        }

        private void AddTransSetName()
        {
            try
            {
                if (TransSetId.Text.Trim() != "")
                {
                    string SQL;
                    string id = TransSetId.Text.Trim();
                    string name = TransSetName.Text.Trim();
                    string s = Vit.GetScalar(@"SELECT * FROM EDI00135 WHERE Trans_Set_Id = '" + id + @"'");

                    if (s == null)
                    {
                        SQL = @"INSERT INTO EDI00135 VALUES ('" +
                            id + @"','" +
                            name + @"')";
                    }
                    else
                    {
                        SQL = @"UPDATE EDI00135 SET Trans_Set_Name = '" + name +
                            @"'   WHERE Trans_Set_Id = '" + id +
                            @"'";
                    }
                    Vit.UpdateDB(SQL);
                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        private void AddTransSet()
        {
            //string QT = @"','";
            try
            {
                //Commented by Vishal for code optimisation 3rd March 2020
                //for (int i = 0; i < dgDetail.Items.Count; i++)
                //{
                //    string pos = ((TextBox)dgDetail.Items[i].FindControl("Seg_Pos")).Text.Trim();
                //    string seg = ((DropDownList)dgDetail.Items[i].FindControl("Seg_Id")).SelectedItem.Value.Trim();
                //    int index = ((DropDownList)dgDetail.Items[i].FindControl("Seg_Id")).SelectedIndex;
                //    string req = (((CheckBox)dgDetail.Items[i].FindControl("Seg_Req")).Checked) ? "M" : "O";
                //    string max = ((TextBox)dgDetail.Items[i].FindControl("Seg_Max_Use")).Text.Trim();
                //    string loop = ((TextBox)dgDetail.Items[i].FindControl("Seg_Loop_Id")).Text.Trim();
                //    string rep = ((TextBox)dgDetail.Items[i].FindControl("Seg_Loop_Repeat")).Text.Trim();

                //    if (pos != "" && seg != "" && index > 0)
                //    {
                //        string SQL = @"INSERT INTO EDI00130 VALUES ('" +
                //            VersionNo.Text.Trim() + QT +
                //            TransSetId.Text.Trim() + QT +
                //            TransSetArea.SelectedItem.Text.Trim() + QT +
                //            pos + QT +
                //            seg + QT +
                //            req + QT +
                //            max + QT +
                //            loop + QT +
                //            rep + @"')";
                //        Vit.UpdateDB(SQL);
                //    }
                //}
                //End

                DataTable dtDgDetail = GetDataGridAllRecords();

                if (dtDgDetail.Rows.Count > 0)
                {
                    Vit.BulkInsertionToTable(dtDgDetail, "EDI00130");
                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        private DataTable GetDataGridAllRecords()
        {
            DataTable dtDgDetail = new DataTable();

            string transSetArea = TransSetArea.SelectedItem.Text.Trim();
            string transSetId = TransSetId.Text.Trim();
            string versionNo = VersionNo.Text.Trim();

            dtDgDetail.Columns.Add("Version_No", typeof(string));
            dtDgDetail.Columns.Add("Trans_Set_Id", typeof(string));
            dtDgDetail.Columns.Add("Trans_Set_Area", typeof(string));
            dtDgDetail.Columns.Add("Seg_Pos", typeof(string));
            dtDgDetail.Columns.Add("Seg_Id", typeof(string));
            dtDgDetail.Columns.Add("Seg_Req", typeof(string));
            dtDgDetail.Columns.Add("Seg_Max_Use", typeof(string));
            dtDgDetail.Columns.Add("Seg_Loop_Id", typeof(string));
            dtDgDetail.Columns.Add("Seg_Loop_Repeat", typeof(string));

            for (int i = 0; i < dgDetail.Items.Count; i++)
            {
                string segPos = ((TextBox)dgDetail.Items[i].FindControl("Seg_Pos")).Text.Trim();
                string segId = ((DropDownList)dgDetail.Items[i].FindControl("Seg_Id")).SelectedItem.Value.Trim();
                int segIdIndex = ((DropDownList)dgDetail.Items[i].FindControl("Seg_Id")).SelectedIndex;
                string segReq = (((CheckBox)dgDetail.Items[i].FindControl("Seg_Req")).Checked) ? "M" : "O";
                string segMaxUse = ((TextBox)dgDetail.Items[i].FindControl("Seg_Max_Use")).Text.Trim();
                string segLoopId = ((TextBox)dgDetail.Items[i].FindControl("Seg_Loop_Id")).Text.Trim();
                string segLoopRepeat = ((TextBox)dgDetail.Items[i].FindControl("Seg_Loop_Repeat")).Text.Trim();

                if ((!string.IsNullOrEmpty(segPos)) && (!string.IsNullOrEmpty(segId)) && (segIdIndex > 0))
                {
                    dtDgDetail.Rows.Add(new string[] { versionNo, transSetId, transSetArea, segPos, segId, segReq, segMaxUse, segLoopId, segLoopRepeat });
                }
            }

            return dtDgDetail;
        }

        private void dgDetail_ItemDataBound(object sender, System.Web.UI.WebControls.DataGridItemEventArgs e)
        {
            DataGridItem dgi = (DataGridItem)e.Item;
            try
            {
                if (dgi.ItemType == ListItemType.Item ||
                    dgi.ItemType == ListItemType.AlternatingItem)
                {
                    DropDownList segId = (DropDownList)dgi.Cells[1].FindControl("Seg_Id");
                    string segIdVal = Vit.GetFieldValue(((DataRowView)dgi.DataItem).Row, "Seg_Id");
                    SelectDropDown(segId, segIdVal);

                    HyperLink segIdGo = (HyperLink)dgi.Cells[1].FindControl("Seg_Id_Go");
                    if (segIdVal.Length > 0 || segIdVal == "-Select One-")
                        segIdGo.NavigateUrl = string.Format("~/segments?ver={0}&seg={1}", VersionNo.Text.Trim(), segIdVal);
                    else
                        segIdGo.Enabled = false;

                    CheckBox segReq = (CheckBox)dgi.Cells[2].FindControl("Seg_Req");
                    string segReqVal = Vit.GetFieldValue(((DataRowView)dgi.DataItem).Row, "Seg_Req");
                    segReq.Checked = (segReqVal == "M") ? true : false;
                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        protected string setValue()
        {
            if (array_store.Value != "")
            {
                string[] ar = array_store.Value.Split('|');
                TransSetId.Text = ar[1].ToString().Trim();
                TransSetName.Text = ar[2].ToString().Trim();
                SelectDropDown(TransSetArea, ar[3].ToString().Trim());
                BindDetail();
            }
            return "0";
        }
    }
}