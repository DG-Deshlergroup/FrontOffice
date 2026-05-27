using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Data.SqlTypes;
using System.Drawing;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using FrontOffice.Components;

namespace FrontOffice.Edi
{
    public partial class frmelemmaint : System.Web.UI.Page
    {
        MasterClass ObjMasterClass = new MasterClass();

        protected System.Data.SqlClient.SqlConnection cn;
        protected System.Web.UI.WebControls.DataGrid dgDetail;
        protected DataSet dsCode = new DataSet();

        protected void Page_Load(object sender, System.EventArgs e)
        {
            this.Form.Action = Request.RawUrl;

            if (Page.IsPostBack)
                RebindDataGridNewRow(dgCode, dsCode, "Code", InsertRows);
            else
            {
                if (Request.QueryString.Count > 0)
                {
                    string elem = Request.QueryString["elem"];
                    if (elem != null && elem.Length > 0)
                    {
                        ElemId.Text = elem;
                        GetElemId();
                    }
                }
            }

            ElemId.Text = ElemId.Text.ToUpper();
            
            headerTitle.InnerHtml = "FrontOffice - <a href='../Home.aspx' class='lnkhover'>Home</a> > <a href='frmdictmaint.aspx' class='lnkhover'>EDI- Dictionary Maintenance</a> > Element Maintenance";
            //lnkEDI.Attributes.Add("Style", "border-radius:5px;background-color:#0E469F;box-shadow:0 1px 2px 0 rgba(0, 0, 0, 0.7);font-weight:bold;font-size:13px;");
            //ulEDI.Attributes.Add("Style", "display:block;");
            //EDI.Attributes.Add("class", "arrow-up active");
            string returnURL = System.Configuration.ConfigurationSettings.AppSettings["elements"];
            HttpContext.Current.Session["returnURL"] = returnURL;
        }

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
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
                return false;
            }
        }

        private DataTable GetDataGridAllRecords()
        {
            DataTable dtDgCode = new DataTable();
            string elemId = ElemId.Text.Trim();

            dtDgCode.Columns.Add("Elem_Id", typeof(string));
            dtDgCode.Columns.Add("Elem_Code", typeof(string));
            dtDgCode.Columns.Add("Elem_Code_Desc", typeof(string));

            for (int i = 0; i < dgCode.Items.Count; i++)
            {
                DataRow dr = dtDgCode.NewRow();

                TextBox elemCode = (TextBox)dgCode.Items[i].Cells[0].FindControl("Elem_Code");
                TextBox elemCodeDesc = (TextBox)dgCode.Items[i].Cells[1].FindControl("Elem_Code_Desc");

                if (!string.IsNullOrEmpty(elemCode.Text.Trim()))
                {
                    dr["Elem_Id"] = elemId;
                    dr["Elem_Code"] = elemCode.Text.Trim();
                    dr["Elem_Code_Desc"] = elemCodeDesc.Text.Trim();
                    dtDgCode.Rows.Add(dr);
                }
            }

            return dtDgCode;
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
        //-------------------------------------------------------------------	

        protected void ButtonAddRow_Click(object sender, EventArgs e)
        {
            DataTable dtDgCode = GetDataGridAllRecords();

            DataRow dr = dtDgCode.NewRow();
            dtDgCode.Rows.Add(dr);

            dgCode.DataSource = dtDgCode;
            dgCode.DataBind();

            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "scrolltobottom", "ScrollToBottom();", true);
        }

        protected void ElemId_TextChanged(object sender, System.EventArgs e)
        {
            GetElemId();
        }
        private void GetElemId()
        {
            ClearFields(1);
            GetHdr();
            GetDtl();
            SetFocus("ElemName");
        }
        protected void ElemType_SelectedIndexChanged(object sender, System.EventArgs e)
        {
            ClearFields(3);
            GetDtl();
            SetFocus("ElemLenMin");
        }
        private void GetHdr()
        {
            try
            {
                string elemId = ElemId.Text.Trim();
                if (elemId.Length > 0)
                {
                    string sql = @"SELECT * FROM   EDI00155 " +
                        @"WHERE (EDI00155.Elem_Id = '" + elemId + @"')";
                    DataTable dt = Vit.GetDataRecords(sql);

                    if (dt.Rows.Count > 0)
                    {
                        DataRow dr = dt.Rows[0];
                        ElemName.Text = Vit.GetFieldValue(dr, "Elem_Name");
                        SelectDropDown(ElemType, Vit.GetFieldValue(dr, "Elem_Type"));
                        ElemLenMin.Text = Vit.GetFieldValue(dr, "Elem_Len_Min");
                        ElemLenMax.Text = Vit.GetFieldValue(dr, "Elem_Len_Max");
                    }
                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }
        private void GetDtl()
        {
            try
            {
                string elemId = ElemId.Text.Trim();
                if (elemId.Length > 0)
                {
                    if (ElemType.SelectedItem.Value == "ID")
                    {
                        string sql = @"SELECT EDI00150.Elem_Code, EDI00150.Elem_Code_Desc " +
                            @"FROM   EDI00155 LEFT OUTER JOIN " +
                            @"EDI00150 ON EDI00150.Elem_Id = EDI00155.Elem_Id " +
                            @"WHERE (EDI00155.Elem_Id = '" + elemId + @"')";
                        DataTable dt = Vit.GetDataRecords(sql);

                        dt.TableName = "Code";
                        dsCode.Tables.Add(dt);

                        dgCode.DataSource = dsCode;
                        dgCode.DataBind();
                    }
                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }
        //*********************************************************************************************
        private void ClearFields(int index)
        {
            switch (index)
            {
                case 0:
                    this.ElemId.Text = "";
                    goto case 1;
                case 1:
                    this.ElemName.Text = "";
                    this.ElemLenMin.Text = "";
                    this.ElemLenMax.Text = "";
                    goto case 2;
                case 2:
                    this.ElemType.ClearSelection();
                    goto case 3;
                case 3:
                    dgCode.DataSource = null;
                    dgCode.DataBind();
                    break;
            }
        }
        private void SetFocus(string field)
        {
            if (!IsStartupScriptRegistered("Focus"))
                RegisterStartupScript("Focus", Vit.SetFocus(field));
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
        private bool DeleteCode()
        {
            string elemId = ElemId.Text.Trim();
            string sqlSeg = string.Format(@"select Seg_Id  from EDI00140 where Elem_Id     = '{0}'", elemId);
            string sqlSubElem = string.Format(@"select Comp_Id from EDI00141 where Sub_Elem_Id = '{0}'", elemId);
            string sqlComp = string.Format(@"select Comp_Id from EDI00141 where Comp_Id     = '{0}'", elemId);
            if (!IsRecordExist(sqlSeg) && !IsRecordExist(sqlSubElem) && !IsRecordExist(sqlComp))
                return DeleteCodeSql();
            else
                return false;
        }
        private bool DeleteCodeSql()
        {
            string elemId = ElemId.Text.Trim();
            string SQL = string.Format(@"DELETE FROM EDI00150 WHERE Elem_Id = '{0}'", elemId);
            return Vit.UpdateDB(SQL);
        }
        private bool DeleteElem()
        {
            string SQL = string.Format(@"DELETE FROM EDI00155 WHERE Elem_Id = '{0}'", ElemId.Text.Trim());
            return Vit.UpdateDB(SQL);
        }

        private bool IsRecordExist(string sql)
        {
            return (Vit.GetScalar(sql) != null) ? true : false;
        }
        private bool AddElem()
        {
            string SQL;
            string elemId = ElemId.Text.Trim();
            string elemName = ElemName.Text.Trim();
            string elemType = ElemType.SelectedItem.Text.Trim();
            string elemLenMin = ElemLenMin.Text.Trim();
            string elemLenMax = ElemLenMax.Text.Trim();
            string s = Vit.GetScalar(@"SELECT * FROM EDI00155 WHERE Elem_Id = '" + elemId + @"'");
            string QT = @"','";

            if (s == null)
            {
                SQL = @"INSERT INTO EDI00155 VALUES ('" +
                    elemId + QT +
                    elemName + QT +
                    elemType + @"'," +
                    elemLenMin + @"," +
                    elemLenMax + @")";
            }
            else
            {
                SQL = @"UPDATE EDI00155 SET Elem_Name = '" + elemName +
                    @"', Elem_Type     = '" + elemType +
                    @"', Elem_Len_Min  = " + elemLenMin +
                    @",  Elem_Len_Max  = " + elemLenMax +
                    @"   WHERE Elem_Id = '" + elemId +
                    @"'";
            }
            return Vit.UpdateDB(SQL);
        }

        private void AddCode()
        {
            if (ElemType.SelectedItem.Value.Trim() == "ID" && DeleteCodeSql())
            {
                //Commented by Vishal for code optimization
                //string elemId = ElemId.Text.Trim();
                //string QT = @"','";
                //for (int i = 0; i < dgCode.Items.Count; i++)
                //{
                //    string elemCode = ((TextBox)dgCode.Items[i].FindControl("Elem_Code")).Text.Trim();
                //    string elemCodeDesc = ((TextBox)dgCode.Items[i].FindControl("Elem_Code_Desc")).Text.Trim();
                //    if (elemCode != "")
                //    {
                //        string SQL = @"INSERT INTO EDI00150 VALUES ('" +
                //            elemId + QT +
                //            elemCode + QT +
                //            elemCodeDesc + @"')";
                //        Vit.UpdateDB(SQL);
                //    }
                //}
                //end

                DataTable dtDgCode = GetDataGridAllRecords();

                if (dtDgCode.Rows.Count > 0)
                {
                    Vit.BulkInsertionToTable(dtDgCode, "EDI00150");
                }
            }
        }
        //************************************************************************************		
        private void btnSave_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            if (IsValid && AddElem())
                AddCode();
        }
        private void btnDelete_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            if (IsValid && DeleteCode())
            {
                DeleteElem();
                ClearFields(0);
            }
        }
        private void btnClear_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            ClearFields(0);
        }
        //**************************************************************************************
    }
}