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
    public partial class frmsegmaint : System.Web.UI.Page
    {
        MasterClass ObjMasterClass = new MasterClass();

        protected DataSet dsDetail = new DataSet();

        //****************************** PAGE LOAD *****************************************

        protected void Page_Load(object sender, System.EventArgs e)
        {
            this.Form.Action = Request.RawUrl;

            VersionNo.Text = VersionNo.Text.ToUpper();
            SegId.Text = SegId.Text.ToUpper();

            if (IsPostBack)
                RebindDataGridNewRow(dgDetail, dsDetail, "Detail", InsertRows);
            else
            {
                if (Request.QueryString.Count > 0)
                {
                    string ver = Request.QueryString["ver"];
                    string seg = Request.QueryString["seg"];

                    if (ver != null && ver.Length > 0 && seg != null && seg.Length > 0)
                    {
                        VersionNo.Text = ver;
                        SegId.Text = seg;
                        SegName.Text = GetDescription(seg);
                        BindDetail();
                    }
                }
            }

            headerTitle.InnerHtml = "FrontOffice - <a href='../Home.aspx' class='lnkhover'>Home</a> > <a href='frmdictmaint.aspx' class='lnkhover'>EDI- Dictionary Maintenance</a> > Segment Maintenance";
            //lnkEDI.Attributes.Add("Style", "border-radius:5px;background-color:#0E469F;box-shadow:0 1px 2px 0 rgba(0, 0, 0, 0.7);font-weight:bold;font-size:13px;");
            //ulEDI.Attributes.Add("Style", "display:block;");
            //EDI.Attributes.Add("class", "arrow-up active");
            string returnURL = System.Configuration.ConfigurationSettings.AppSettings["segments"];
            HttpContext.Current.Session["returnURL"] = returnURL;
        }



        //***********************************************************************************
        protected ArrayList BindElemId()
        {
            string SQL = @"SELECT Elem_Id FROM EDI00155";
            return Vit.getArrayList(SQL, "-Select One-");
        }
        //**********************************************************************************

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
            this.dgDetail.ItemDataBound += new System.Web.UI.WebControls.DataGridItemEventHandler(this.dgDetail_ItemDataBound);

        }
        #endregion

        //**********************************************************************************
        protected void VersionNo_TextChanged(object sender, System.EventArgs e)
        {
            ClearFields(1);
            SetFocus("SegId");

            try
            {
                if (Lookup1.ReturnRow != null)
                {
                    SegId.Text = Lookup1.ReturnRow[2].ToString().Trim();
                    SegName.Text = Lookup1.ReturnRow[3].ToString().Trim();
                    BindDetail();
                }
                else
                {
                    if (array_store.Value != "")
                    {
                        string[] ar = array_store.Value.Split('|');
                        SegId.Text = ar[1].ToString().Trim();
                        SegName.Text = ar[2].ToString().Trim();
                        BindDetail();
                    }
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
            
            string segId = SegId.Text.Trim();
            string versionNo = VersionNo.Text.Trim();

            dtDgDetail.Columns.Add("Version_No", typeof(string));
            dtDgDetail.Columns.Add("Seg_Id", typeof(string));
            dtDgDetail.Columns.Add("Elem_Num", typeof(string));
            dtDgDetail.Columns.Add("Elem_Id", typeof(string));
            dtDgDetail.Columns.Add("Elem_Req", typeof(string));

            for (int i = 0; i < dgDetail.Items.Count; i++)
            {
                string elemNum = ((TextBox)dgDetail.Items[i].FindControl("Elem_Num")).Text.Trim();
                string elemId = ((DropDownList)dgDetail.Items[i].FindControl("Elem_Id")).SelectedItem.Value.Trim();
                int elemIdIndex = ((DropDownList)dgDetail.Items[i].FindControl("Elem_Id")).SelectedIndex;
                string elemReq = (((CheckBox)dgDetail.Items[i].FindControl("Elem_Req")).Checked) ? "M" : "O";

                if ((!string.IsNullOrEmpty(elemNum)) && (!string.IsNullOrEmpty(elemId)) && (elemIdIndex > 0))
                {
                    dtDgDetail.Rows.Add(new string[] { versionNo, segId, elemNum, elemId, elemReq });
                }
            }

            return dtDgDetail;
        }

        protected void ButtonAddRow_Click(object sender, EventArgs e)
        {
            DataTable dtDgCode = GetDataGridAllRecords();

            DataRow dr = dtDgCode.NewRow();
            dtDgCode.Rows.Add(dr);

            dgDetail.DataSource = dtDgCode;
            dgDetail.DataBind();

            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "scrolltobottom", "ScrollToBottom();", true);
        }

        protected void SegId_TextChanged(object sender, System.EventArgs e)
        {
            SegId.Text = SegId.Text.ToUpper();
            ClearFields(2);
            SetFocus("SegName");

            SegName.Text = GetDescription(SegId.Text.Trim());
            BindDetail();
        }
        private void RefreshDetail()
        {
            ClearFields(3);
            BindDetail();
        }
        private void SelectDropDown(DropDownList ddl, string val)
        {
            ddl.ClearSelection();
            try
            {
                foreach (ListItem li in ddl.Items)
                {
                    if (li.Text.Trim() == val)
                        li.Selected = true;
                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }
        private void SetFocus(string field)
        {
            if (!IsStartupScriptRegistered("Focus"))
                RegisterStartupScript("Focus", Vit.SetFocusSelect(field));
        }

        private string GetDescription(string id)//
        {
            if (id != "")
            {
                string name = Vit.GetScalar(@"SELECT Seg_Name FROM EDI00145 WHERE Seg_Id = '" + id + @"'");
                if (name != null)
                    return name;
            }
            return "";
        }

        private void BindDetail()//
        {
            string vers = VersionNo.Text.Trim();
            string id = SegId.Text.Trim();

            try
            {
                if (vers != "" && id != "")
                {
                    string SQL = @"SELECT Elem_Num, Elem_Id, Elem_Req FROM EDI00140 " +
                        @"WHERE (Version_No = '" + vers +
                        @"') AND (Seg_Id = '" + id +
                        @"')";

                    DataTable dt = Vit.GetDataRecords(SQL);
                    dt.TableName = "Detail";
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

        private void ClearFields(int index)//
        {
            switch (index)
            {
                case 0:
                    VersionNo.Text = "";
                    goto case 1;
                case 1:
                    SegId.Text = "";
                    goto case 2;
                case 2:
                    SegName.Text = "";
                    goto case 3;
                case 3:
                    dgDetail.DataSource = null;
                    dgDetail.DataBind();
                    break;
            }
        }

        private void AddSegmentName()
        {
            try
            {
                if (SegId.Text.Trim() != "")
                {
                    string SQL;
                    string segId = SegId.Text.Trim();
                    string segName = SegName.Text.Trim();
                    string s = Vit.GetScalar(@"SELECT * FROM EDI00145 WHERE Seg_Id = '" + segId + @"'");

                    if (s == null)
                    {
                        SQL = @"INSERT INTO EDI00145 VALUES ('" +
                            segId + @"','" +
                            segName + @"')";
                    }
                    else
                    {
                        SQL = @"UPDATE EDI00145 SET Seg_Name = '" + segName +
                                @"'   WHERE Seg_Id = '" + segId +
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
        private void AddSegment()
        {
            //string QT = @"','";
            try
            {
                //Commented by Vishal for code optimisation on 4th march 2020
                //for (int i = 0; i < dgDetail.Items.Count; i++)
                //{
                //    string num = ((TextBox)dgDetail.Items[i].FindControl("Elem_Num")).Text.Trim();
                //    string elem = ((DropDownList)dgDetail.Items[i].FindControl("Elem_Id")).SelectedItem.Value.Trim();
                //    int index = ((DropDownList)dgDetail.Items[i].FindControl("Elem_Id")).SelectedIndex;
                //    string req = (((CheckBox)dgDetail.Items[i].FindControl("Elem_Req")).Checked) ? "M" : "O";

                //    if (num != "" && elem != "" && index > 0)
                //    {
                //        string SQL = @"INSERT INTO EDI00140 VALUES ('" +
                //            VersionNo.Text.Trim() + QT +
                //            SegId.Text.Trim() + QT +
                //            num + QT +
                //            elem + QT +
                //            req + @"')";
                //        Vit.UpdateDB(SQL);
                //    }
                //}
                //End

                DataTable dtDgDetail = GetDataGridAllRecords();

                if (dtDgDetail.Rows.Count > 0)
                {
                    Vit.BulkInsertionToTable(dtDgDetail, "EDI00140");
                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        private void btnSave_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            if (Page.IsValid)
            {
                try
                {
                    AddSegmentName();
                    DeleteSegment();
                    AddSegment();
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
            if (Page.IsValid && DeleteSegment())
            {
                try
                {
                    DeleteSegmentName();
                    RefreshDetail();
                }
                catch (Exception ex)
                {
                    ObjMasterClass.WriteLogToFile(ex);
                }
            }
        }

        private bool DeleteSegment()
        {
            string SQL = @"DELETE FROM EDI00140 WHERE (Version_No = '" + VersionNo.Text.Trim() +
                         @"') AND (Seg_Id = '" + SegId.Text.Trim() +
                         @"')";
            return Vit.UpdateDB(SQL);
        }

        private bool DeleteSegmentName()
        {
            string seg = Vit.GetScalar(@"SELECT Seg_Id FROM EDI00140 WHERE (Seg_Id = '" + SegId.Text.Trim() + @"')");
            if (seg == null)
            {
                string SQL = @"DELETE FROM EDI00145 WHERE (Seg_Id = '" + SegId.Text.Trim() + @"')";
                return Vit.UpdateDB(SQL);
            }
            return false;
        }

        private void btnClear_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            ClearFields(0);
        }

        private void dgDetail_ItemDataBound(object sender, System.Web.UI.WebControls.DataGridItemEventArgs e)
        {
            DataGridItem dgi = (DataGridItem)e.Item;
            if (dgi.ItemType == ListItemType.Item ||
                dgi.ItemType == ListItemType.AlternatingItem)
            {
                DropDownList elemId = (DropDownList)dgi.Cells[1].FindControl("Elem_Id");
                string elemIdVal = Vit.GetFieldValue(((DataRowView)dgi.DataItem).Row, "Elem_Id");
                SelectDropDown(elemId, elemIdVal);

                HyperLink elemIdGo = (HyperLink)dgi.Cells[1].FindControl("Elem_Id_Go");
                if (elemIdVal.Length > 0 || elemIdVal == "-Select One-")
                    elemIdGo.NavigateUrl = string.Format("~/elements?elem={0}", elemIdVal);
                else
                    elemIdGo.Enabled = false;

                CheckBox elemReq = (CheckBox)dgi.Cells[2].FindControl("Elem_Req");
                string elemReqVal = Vit.GetFieldValue(((DataRowView)dgi.DataItem).Row, "Elem_Req");
                elemReq.Checked = (elemReqVal == "M") ? true : false;
            }
        }
    }
}