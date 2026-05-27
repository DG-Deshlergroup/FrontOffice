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
    public partial class frmsubelemmaint : System.Web.UI.Page
    {
        MasterClass ObjMasterClass = new MasterClass();

        protected DataSet dsDetail = new DataSet();

        protected void Page_Load(object sender, System.EventArgs e)
        {
            this.Form.Action = Request.RawUrl;

            if (!IsPostBack)
                BindCompId();
            else
                RebindDataGridNewRow(dgDetail, dsDetail, "Detail", InsertRows);

            headerTitle.InnerHtml = "FrontOffice - <a href='../Home.aspx' class='lnkhover'>Home</a> > <a href='frmdictmaint.aspx' class='lnkhover'>EDI- Dictionary Maintenance</a> > Sub Element Maintenance";
            //lnkEDI.Attributes.Add("Style", "border-radius:5px;background-color:#0E469F;box-shadow:0 1px 2px 0 rgba(0, 0, 0, 0.7);font-weight:bold;font-size:13px;");
            //ulEDI.Attributes.Add("Style", "display:block;");
            //EDI.Attributes.Add("class", "arrow-up active");
            string returnURL = System.Configuration.ConfigurationSettings.AppSettings["subelements"];
            HttpContext.Current.Session["returnURL"] = returnURL;
        }
        //*****************************************************************************
        private void BindCompId()
        {
            try
            {
                string SQL = @"SELECT Elem_Id FROM EDI00155 WHERE (Elem_Id LIKE '[A-Z]%')";
                CompId.DataSource = Vit.getArrayList(SQL, "-Select One-");
                CompId.DataBind();
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        protected ArrayList BindSubElemId()
        {
            string SQL = @"SELECT Elem_Id FROM EDI00155 WHERE (Elem_Id LIKE '[0-9]%')";
            return Vit.getArrayList(SQL, "-Select One-");
        }

        private void BindDetail()
        {
            ClearFields(1);
            if (CompId.SelectedIndex > 0)
            {
                string compId = CompId.SelectedItem.Text.Trim();
                CompIdGo.Enabled = true;
                CompIdGo.NavigateUrl = "../Edi/frmelemmaint.aspx?elem=" + compId;

                string SQL = @"SELECT Sub_Elem_No, Sub_Elem_Id, Sub_Elem_Req FROM EDI00141 " +
                    @"WHERE (Comp_Id = '" + compId + @"')";

                DataTable dt = Vit.GetDataRecords(SQL);
                dt.TableName = "Detail";
                dsDetail.Tables.Add(dt);

                dgDetail.DataSource = dsDetail;
                dgDetail.DataBind();
            }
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
            this.btnDelete.Click += new System.Web.UI.ImageClickEventHandler(this.btnDelete_Click);
            this.btnClear.Click += new System.Web.UI.ImageClickEventHandler(this.btnClear_Click);
            this.dgDetail.ItemDataBound += new System.Web.UI.WebControls.DataGridItemEventHandler(this.dgDetail_ItemDataBound);

        }
        #endregion


        protected void CompId_SelectedIndexChanged(object sender, System.EventArgs e)
        {
            BindDetail();
        }
        private void dgDetail_ItemDataBound(object sender, System.Web.UI.WebControls.DataGridItemEventArgs e)
        {
            DataGridItem dgi = (DataGridItem)e.Item;
            if (dgi.ItemType == ListItemType.Item ||
                dgi.ItemType == ListItemType.AlternatingItem)
            {
                DropDownList subElemId = (DropDownList)dgi.Cells[1].FindControl("Sub_Elem_Id");
                string subElemIdVal = Vit.GetFieldValue(((DataRowView)dgi.DataItem).Row, "Sub_Elem_Id");
                SelectDropDown(subElemId, subElemIdVal);

                HyperLink subElemIdGo = (HyperLink)dgi.Cells[1].FindControl("Sub_Elem_Id_Go");
                if (subElemIdVal.Length > 0 || subElemIdVal == "-Select One-")
                    subElemIdGo.NavigateUrl = string.Format("../Edi/frmelemmaint.aspx?elem={0}", subElemIdVal);
                else
                    subElemIdGo.Enabled = false;

                CheckBox subElemReq = (CheckBox)dgi.Cells[2].FindControl("Sub_Elem_Req");
                string subElemReqVal = Vit.GetFieldValue(((DataRowView)dgi.DataItem).Row, "Sub_Elem_Req");
                subElemReq.Checked = (subElemReqVal == "M") ? true : false;
            }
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

        private DataTable GetDataGridAllRecords()
        {
            DataTable dtDgDetail = new DataTable();

            string compId = CompId.SelectedValue.Trim();

            dtDgDetail.Columns.Add("Comp_Id", typeof(string));
            dtDgDetail.Columns.Add("Sub_Elem_No", typeof(string));
            dtDgDetail.Columns.Add("Sub_Elem_Id", typeof(string));
            dtDgDetail.Columns.Add("Sub_Elem_Req", typeof(string));

            for (int i = 0; i < dgDetail.Items.Count; i++)
            {
                DataRow dr = dtDgDetail.NewRow();

                string subElemNo = ((TextBox)dgDetail.Items[i].FindControl("Sub_Elem_No")).Text.Trim();
                string subElemId = ((DropDownList)dgDetail.Items[i].FindControl("Sub_Elem_Id")).SelectedItem.Value.Trim();
                int index = ((DropDownList)dgDetail.Items[i].FindControl("Sub_Elem_Id")).SelectedIndex;
                string subElemReq = (((CheckBox)dgDetail.Items[i].FindControl("Sub_Elem_Req")).Checked) ? "M" : "O";
                
                if ((index > 0) && (!string.IsNullOrEmpty(subElemNo)) && (!string.IsNullOrEmpty(subElemId)))
                {
                    dtDgDetail.Rows.Add(new string[] { compId, subElemNo, subElemId, subElemReq });
                }
            }

            return dtDgDetail;
        }

        protected void ButtonAddRow_Click(object sender, EventArgs e)
        {
            DataTable dtDgDetail = GetDataGridAllRecords();

            DataRow dr = dtDgDetail.NewRow();
            dtDgDetail.Rows.Add(dr);

            dgDetail.DataSource = dtDgDetail;
            dgDetail.DataBind();

            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "scrolltobottom", "ScrollToBottom();", true);
        }

        //***************************************************************************************
        private void btnSave_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            if (IsValid && CompId.SelectedIndex > 0 && CompId.SelectedValue.Trim().Length > 0 && DeleteCode())
            {
                try
                {
                    AddCode();
                    BindDetail();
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
                if (IsValid && CompId.SelectedIndex > 0 && DeleteCode())
                    ClearFields(0);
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
        private void AddCode()
        {
            //string compId = CompId.SelectedValue.Trim();
            //string QT = @"','";

            try
            {
                //Commented by Vishal for code optimisation on 4th March 2020
                //for (int i = 0; i < dgDetail.Items.Count; i++)
                //{
                //    string subElemNo = ((TextBox)dgDetail.Items[i].FindControl("Sub_Elem_No")).Text.Trim();
                //    string subElemId = ((DropDownList)dgDetail.Items[i].FindControl("Sub_Elem_Id")).SelectedItem.Value.Trim();
                //    int index = ((DropDownList)dgDetail.Items[i].FindControl("Sub_Elem_Id")).SelectedIndex;
                //    string subElemReq = (((CheckBox)dgDetail.Items[i].FindControl("Sub_Elem_Req")).Checked) ? "M" : "O";
                //    if (index > 0 && subElemNo.Length > 0 && subElemId.Length > 0)
                //    {
                //        string SQL = @"INSERT INTO EDI00141 VALUES ('" +
                //            compId + QT +
                //            subElemNo + QT +
                //            subElemId + QT +
                //            subElemReq + @"')";
                //        Vit.UpdateDB(SQL);
                //    }
                //}
                //End

                DataTable dtDgDetail = GetDataGridAllRecords();

                if (dtDgDetail.Rows.Count > 0)
                {
                    Vit.BulkInsertionToTable(dtDgDetail, "EDI00141");
                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }
        private bool DeleteCode()
        {
            string SQL = @"DELETE FROM EDI00141 WHERE (Comp_Id = '" + CompId.SelectedItem.Value.Trim() + @"')";
            return Vit.UpdateDB(SQL);
        }
        private void ClearFields(int index)
        {
            switch (index)
            {
                case 0:
                    CompId.ClearSelection();
                    goto case 1;
                case 1:
                    CompIdGo.NavigateUrl = string.Empty;
                    CompIdGo.Enabled = false;
                    dgDetail.DataSource = null;
                    dgDetail.DataBind();
                    break;
            }
        }
    }
}