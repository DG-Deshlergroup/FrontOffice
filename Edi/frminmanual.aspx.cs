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
using System.IO;
using System.Xml;
using System.Diagnostics;
using System.Text;
using System.Globalization;
using System.Reflection;
using FrontOffice.Components;
using FrontOffice.Edi.Components;
using FrontOffice.Edi.Reports;
using System.Net;
using CrystalDecisions.ReportSource;
using CrystalDecisions.CrystalReports.Engine;

namespace FrontOffice.Edi
{
    public partial class frminmanual : System.Web.UI.Page
    {
        MasterClass ObjMasterClass = new MasterClass();
        FrontOffice.UserControl.Setpasswords ObjSetpasswords = new FrontOffice.UserControl.Setpasswords();

        protected System.Web.UI.WebControls.Button btnOutSchedule;
        protected System.Web.UI.WebControls.Button btnInSchedule;
        protected ArrayList selFileId;
        protected string getFileId = "";
        protected byte nextByte = 0;

        protected string SortColumn
        {
            get
            {
                object o = ViewState["SortColumn"];
                if (o != null)
                {
                    if ((string)o == "Rec_Date")
                    {
                        ViewState["SortColumn"] = "Rec_Date";
                        return "Rec_Date";
                    }

                    return (string)o;
                }
                else
                    return "Rec_Date";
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

        //================================ sam end of sorting mods===========================

        protected void Page_Load(object sender, System.EventArgs e)
        {
            this.Form.Action = Request.RawUrl;
            string Page = Request["Page"];
            if (Page != "in")
            {
                Session.Remove("rblSelection");
                Session.Remove("BackIsRefresh");
            }
            ImportExportFiles ieFiles = new ImportExportFiles(Server.MapPath(Request.ApplicationPath) + "\\EdiDocs");
            SetImport(ieFiles);
            if (Session["rblSelection"] != null && Session["BackIsRefresh"] != null)
            {
                if (rblSelection.SelectedValue == "")
                {
                    rblSelection.SelectedValue = Session["rblSelection"].ToString();
                }
                else if (rblSelection.SelectedValue == Session["rblSelection"].ToString())
                {
                    rblSelection.SelectedValue = Session["rblSelection"].ToString();
                }
            }
            if (rblSelection.SelectedIndex >= 0)
            {
                string sel = rblSelection.SelectedItem.Value;
                if (sel.ToUpper() == "YES")
                {
                    txtSearchByDate.Visible = true;
                    btnSeachByDate.Visible = true;
                    ImageButton1.Visible = true;
                }
                else
                {
                    txtSearchByDate.Visible = false;
                    btnSeachByDate.Visible = false;
                    ImageButton1.Visible = false;
                }
            }
            Session.Remove("RowsCnt");
            if (IsPostBack)
            {
                selFileId = (ViewState["selFileId"] != null) ? (ArrayList)ViewState["selFileId"] : new ArrayList();
                SaveSelection();
                BindDataGrid();
                responsiveDatagrid();

                // Added this by Vishal on 27-12-2017  TO-DO -> Records for Received files were not displaying
                if (hdfIspostBack.Value.ToLower() == "yes")
                {
                    if (Session["PageId"] != null)
                    {
                        Session.Remove("PageId");
                        Session.Remove("iMinLimit");
                        Session.Remove("iMaxLimit");
                    }
                    Session["PageId"] = 1;
                    hdfIspostBack.Value = "No";
                    GetSelection(false);
                }
            }
            else
            {
                string intgrComm = System.Configuration.ConfigurationSettings.AppSettings["IntegratedCommunication"];
                if (intgrComm == "N")
                {
                    btnReceive.Visible = false;      // if 3rd party then show Import, hide Receive button
                }
                else
                {
                    btnImport.Visible = false;      // if AutoAgent then show Receive, hide Import button
                    LabelCount.Visible = false;
                }

                btnReceive.Attributes.Add("onclick", "return EdiReceive()");                // EDI Receive
                selFileId = new ArrayList();
                ViewState["selFileId"] = selFileId;

                if (Request.QueryString.Count > 0)
                {
                    string flag = Request.QueryString[0];
                    if (flag != null && flag.Trim().Length > 0)
                    {
                        rblSelection.SelectedIndex = (flag == "r") ? 0 : 1;
                        if (Session["PageId"] != null)
                        {
                            Session.Remove("PageId");
                            Session.Remove("iMinLimit");
                            Session.Remove("iMaxLimit");
                        }
                        Session["PageId"] = 1;
                        GetSelection(false);
                    }
                }

                string ProcessInBoundPwd = ObjSetpasswords.GetSetPasswordValue(SetParamName());
                ViewState["ProcessInBoundPwd"] = ProcessInBoundPwd;
                if (!string.IsNullOrEmpty(ProcessInBoundPwd) && ProcessInBoundPwd != "")
                {
                    //Display popup for entering password only if password id available in the table SFD41000
                    txtPassword.Focus();
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Confirm", "DisplayPopup(1);", true);
                }
                else
                {
                    pnltblBtn.Visible = true;
                }
            }

            headerTitle.InnerHtml = "FrontOffice - <a href='../Home.aspx' class='lnkhover'>Home</a> > <a href='frminmanual.aspx' class='lnkhover'>EDI Processing</a> > Inbound";
            //lnkEDI.Attributes.Add("Style", "border-radius:5px;background-color:#0E469F;box-shadow:0 1px 2px 0 rgba(0, 0, 0, 0.7);font-weight:bold;font-size:13px;");
            //ulEDI.Attributes.Add("Style", "display:block;");
            //EDI.Attributes.Add("class", "arrow-up active");
            string returnURL = System.Configuration.ConfigurationSettings.AppSettings["inbound"];
            HttpContext.Current.Session["returnURL"] = returnURL;
            if (Session["BackIsRefresh"] == null)
                Session.Remove("rblSelection");
        }

        private void responsiveDatagrid()
        {
            try
            {
                if (dgFiles.Items.Count > 0)
                {
                    DataGridItem dataGridHeader = (DataGridItem)dgFiles.Controls[0].Controls[0];
                    dataGridHeader.TableSection = TableRowSection.TableHeader;
                    dgFiles.UseAccessibleHeader = true;
                }

                if (dgFiles.Items.Count >= 1)
                {
                    lblMessage.Visible = false;
                    PanelGrid.Visible = true;
                }
                else
                {
                    if (rblSelection.SelectedIndex > -1)
                    {
                        lblMessage.Visible = true;
                        PanelGrid.Visible = false;
                    }
                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }

        }
        protected void SetImport(ImportExportFiles ieFiles)
        {
            int count = ieFiles.ImportCount();
            LabelCount.Text = string.Format(" {0} file(s) received ", count);
            if (count > 0)
            {
                btnImport.Enabled = true;
                btnImport.Visible = true;
            }
        }

        protected void SaveSelection()
        {
            try
            {
                for (int i = 0; i < dgFiles.Items.Count; i++)
                {
                    ListItemType itemType = dgFiles.Items[i].ItemType;
                    if (itemType.Equals(ListItemType.Item) || itemType.Equals(ListItemType.AlternatingItem))
                    {
                        string fileId = DataGridItemFileId(dgFiles.Items[i]);
                        if (fileId != "")
                        {
                            CheckBox cb = (CheckBox)dgFiles.Items[i].Cells[0].FindControl("chbSelect");
                            int index = selFileId.IndexOf(fileId);
                            if (cb.Checked)
                            {
                                if (index < 0)
                                    selFileId.Add(fileId);
                            }
                            else
                            {

                                if (index >= 0 && hdnIsProcessClicked.Value == "0")
                                    selFileId.Remove(fileId);
                            }
                        }
                    }
                }
                ViewState["selFileId"] = selFileId;
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        //======================================= BIND DATA GRID ======================================

        protected void BindDataGrid()
        {
            //TODO: hiddenfield value condition is added since due to viewstate(BindDataGrid function), on postback even 
            //if radio button was not selected records were displaying.
            if (hdfIspostBack.Value.ToLower() == "no")
            {
                DataTable dt = (DataTable)ViewState["fileList"];
                dgFiles.DataSource = dt;
                dgFiles.DataBind();
                if (Convert.ToInt32(Session["PageId"]) > 1)
                    btnTopPrev.Visible = btnBottomPrevious.Visible = true;
                else
                    btnTopPrev.Visible = btnBottomPrevious.Visible = false;

                if (dgFiles.PageCount > 0)
                {
                    int RowsCount = Convert.ToInt32(Session["RowsCnt"] == null ? "0" : Session["RowsCnt"].ToString());

                    lblPageCount.Visible = true;
                    lblPageCount.Text = "Pages " + (dgFiles.CurrentPageIndex + 1) + " of " + dgFiles.PageCount;
                    lblTotalRecords.Visible = true;
                    lblTotalRecords.Text = "Total Records : " + RowsCount.ToString();
                    
                }
                else
                {
                    lblPageCount.Visible = false;
                    lblTotalRecords.Visible = false;
                }
            }
        }

        protected void SortDataGrid()
        {
            object o = ViewState["fileList"];

            try
            {
                if (o != null)
                {
                    DataView dv = new DataView((DataTable)o);       // sam 9/4/13 added section for sorting
                    if (!SortAscend)                                 // datagrid columns
                        dv.Sort = SortColumn;
                    else
                        dv.Sort = SortColumn + " DESC";

                    dgFiles.DataSource = dv;                       // sam.....
                    ViewState["fileList"] = dv.ToTable();   //To convert the dataview to datatable as viewstate is used in Binddatagrid
                    if (Convert.ToInt32(Session["PageId"]) > 1)
                        btnTopPrev.Visible = btnBottomPrevious.Visible = true;
                    else
                        btnTopPrev.Visible = btnBottomPrevious.Visible = false;
                }
                else
                    dgFiles.DataSource = null;

                dgFiles.DataBind();
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }

            responsiveDatagrid();
        }

        // SAM 9/4/13 Added code for sorting columns 
        #region Data Grid Item Values

        private int GetKeyIndex()
        {
            return 0;
        }

        private int GetTpIdIndex()
        {
            return 1;
        }


        #endregion

        #region Web Form Designer generated code
        override protected void OnInit(EventArgs e)
        {
            //this.banner.TOCClick += new FrontOffice.UserControls.Banner.TOCClickHandler(this.banner_TOCClick);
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
            this.btnClear.Click += new System.Web.UI.ImageClickEventHandler(this.btnClear_Click);
            this.btnDelete.Click += new System.Web.UI.ImageClickEventHandler(this.btnDelete_Click);
            //this.btnReceive.Click += new System.Web.UI.ImageClickEventHandler(this.btnReceive_Click);
            //this.btnImport.Click += new System.Web.UI.ImageClickEventHandler(this.btnImport_Click);
            this.dgFiles.PageIndexChanged += new System.Web.UI.WebControls.DataGridPageChangedEventHandler(this.dgFiles_PageIndexChanged);
            this.dgFiles.ItemDataBound += new System.Web.UI.WebControls.DataGridItemEventHandler(this.dgFiles_ItemDataBound);

        }
        #endregion

        protected void rblSelection_SelectedIndexChanged(object sender, System.EventArgs e)
        {
            dgFiles.Visible = true;
            Session.Remove("PageId");
            Session.Remove("iMinLimit");
            Session.Remove("iMaxLimit");
            ViewState.Remove("fileList");
            ViewState.Remove("isSearch");
            Session["PageId"] = 1;           
            Session.Remove("BackIsRefrresh");
            txtSearch.Text = string.Empty;
            if (rblSelection.SelectedIndex >= 0)
            {
                string sel = rblSelection.SelectedItem.Value;
                Session["rblSelection"] = sel;
                if (sel.ToUpper() == "YES")
                {
                    txtSearchByDate.Text = string.Empty;
                    txtSearchByDate.Visible = true;
                    btnSeachByDate.Visible = true;
                    ImageButton1.Visible = true;
                }
                else {
                    txtSearchByDate.Text = string.Empty;
                    txtSearchByDate.Visible = false;
                    btnSeachByDate.Visible = false;
                    ImageButton1.Visible = false;
                }
            }
            GetSelection(false);
            BindDataGrid();
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "hideLoader", "HideLoader();", true);
        }

        protected void GetSelection(bool isSearchByDate)
        {
            //DataTable dt_prev = (DataTable)ViewState["grid"];   // SAM 9/4/2013
            //ViewState.Remove("grid");                           // SAM 9/4/2013
            try
            {
                bool isSearch = false;
                string searchParameter = string.Empty;
                DataTable dt = new DataTable();

                if (ViewState["isSearch"] != null)
                    isSearch = Convert.ToBoolean(ViewState["isSearch"]);

                if (rblSelection.SelectedIndex >= 0)
                {
                    string sel = rblSelection.SelectedItem.Value;
                    string sql = "";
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
                        btnTopNext.Visible = btnBottomNext.Visible = true;
                        btnTopPrev.Visible = btnBottomPrevious.Visible = false;
                    }

                    if (isSearchByDate == true && sel.ToUpper() == "YES")
                    {
                        if (txtSearchByDate.Text.Trim() != "")
                            searchParameter = string.Format("AND Rec_Date >= '{0}'", txtSearchByDate.Text);
                        else
                            searchParameter = string.Empty;
                    }
                    else
                    {
                        //This parameter will be true only when user search for trading partner
                        if ((isSearch) && (sel != "All"))
                            searchParameter = string.Format("AND Tp_Id LIKE '%{0}%'", txtSearch.Text);
                        else if (isSearch)
                            searchParameter = string.Format("WHERE Tp_Id LIKE '%{0}%'", txtSearch.Text);
                    }
                    if (sel != "All")
                    {
                        //sql = "select * from EDI10000 WHERE Update_Flag = '" + sel + "' ORDER BY File_Id DESC";
                        
                        //sql = @"SELECT * FROM(SELECT File_Id,Tp_Id,File_Name,File_Size,Rec_Date,Log_Errors,ROW_NUMBER() OVER (ORDER BY " + SortColumn + " DESC) AS Row_Num,COUNT(*) OVER (PARTITION BY 1) AS RowsCnt FROM EDI10000 WHERE Update_Flag = '" + sel + "' " + searchParameter + ")AS TempTable WHERE Row_Num BETWEEN " + iMinLimit + " AND " + iMaxLimit;
                        sql = @"SELECT * FROM(SELECT File_Id,Tp_Id,File_Name,File_Size,Rec_Date,Log_Errors,ROW_NUMBER() OVER (ORDER BY " + SortColumn + " DESC) AS Row_Num,COUNT(*) OVER (PARTITION BY 1) AS RowsCnt FROM EDI10000 WHERE Update_Flag = '" + sel + "' " + searchParameter + ")AS TempTable";// WHERE Row_Num BETWEEN " + iMinLimit + " AND " + iMaxLimit;
                    }
                    else
                    {
                        //sql = "select * from EDI10000 ORDER BY File_Id DESC";
                        
                        //sql = "SELECT * FROM(SELECT File_Id,Tp_Id,File_Name,File_Size,Rec_Date,Log_Errors,ROW_NUMBER() OVER (ORDER BY " + SortColumn + "  DESC) AS Row_Num,COUNT(*) OVER (PARTITION BY 1) AS RowsCnt FROM EDI10000 " + searchParameter + ")AS TempTable WHERE Row_Num BETWEEN " + iMinLimit + " AND " + iMaxLimit;
                        sql = "SELECT * FROM(SELECT File_Id,Tp_Id,File_Name,File_Size,Rec_Date,Log_Errors,ROW_NUMBER() OVER (ORDER BY " + SortColumn + "  DESC) AS Row_Num,COUNT(*) OVER (PARTITION BY 1) AS RowsCnt FROM EDI10000 " + searchParameter + ")AS TempTable";// WHERE Row_Num BETWEEN " + iMinLimit + " AND " + iMaxLimit;
                    }

                    dt = Vit.GetDataRecords(sql);
                    int RowsCnt = 0;

                    if (dt.Rows.Count > 0)
                    {
                        RowsCnt = Convert.ToInt32(dt.Rows[0]["RowsCnt"]);
                    }
                    Session["RowsCnt"] = RowsCnt;
                    if (iMaxLimit >= RowsCnt)
                        btnTopNext.Visible = btnBottomNext.Visible = false;
                    else
                        btnTopNext.Visible = btnBottomNext.Visible = true;

                    ViewState["fileList"] = dt;

                    //dt.Columns.Remove("RowsCnt");
                    //dt.Columns.Remove("Row_Num");
                    

                    //  ViewState["grid"] = dt;                     // SAM 9/4/2013
                }


                if (selFileId != null)
                    selFileId.Clear();

                ViewState["selFileId"] = selFileId;
                BindDataGrid();
                //responsiveDatagrid();
                SortDataGrid();
                setPageNumber();
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        protected void btnSearch_click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
                return;
            Session.Remove("BackIsRefrresh");
            Session.Remove("PageId");
            Session.Remove("iMinLimit");
            Session.Remove("iMaxLimit");
            ViewState.Remove("fileList");
            Session["PageId"] = 1;
            ViewState["isSearch"] = true;
            GetSelection(false);
        }
        protected void btnSearchByDate_click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
                return;
            Session.Remove("BackIsRefrresh");
            Session.Remove("PageId");
            Session.Remove("iMinLimit");
            Session.Remove("iMaxLimit");
            ViewState.Remove("fileList");
            Session["PageId"] = 1;
            ViewState["isSearch"] = true;
            GetSelection(true);
        }
        

        protected void ImageButton1_Click(object sender, ImageClickEventArgs e)
        {
            txtSearchByDate.Text = string.Empty;
            Session.Remove("PageId");
            Session.Remove("iMinLimit");
            Session.Remove("iMaxLimit");
            ViewState.Remove("fileList");
            Session["PageId"] = 1;
            ViewState["isSearch"] = true;
            Session.Remove("BackIsRefrresh");
            GetSelection(true);
        }


        protected void dgFiles_PageIndexChanged(object source, System.Web.UI.WebControls.DataGridPageChangedEventArgs e)
        {
            dgFiles.CurrentPageIndex = e.NewPageIndex;
            BindDataGrid();
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "hideloader", "HideLoader();", true);
        }

        //=================================== Call Inbound Convert Program ===================================

        protected void btnProcess_Click(object sender, EventArgs e)
        {
            if (!IsValid)
                return;
            try
            {            

                int cnt = chkbl.Items.Count;
                for (int i = 0; i < cnt; i++)
                {
                    chkbl.Items.RemoveAt(0);
                }
                ListItem li = new ListItem();
                li.Text = "Override EDI Data";
                li.Value = "O";

                string sel = rblSelection.SelectedItem.Value;
                if (rblSelection.SelectedIndex >= 0)
                {
                    if (sel == "Yes")
                        chkbl.Items.Add(li);
                    else
                    {
                        chkbl.Items.Add(li);
                        chkbl.Items[0].Selected = true;
                        chkbl.Items[0].Enabled = false;
                    }
                }

                btnContinue.Attributes.Remove("disabled");

                if (rblSelection.SelectedIndex >= 0)
                {                    
                    if (sel != "No")
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "showconfirmpopup", "DisplayConfirmModalPopup('1');", true);
                    else if (sel == "No")
                    {
                        hdnIsProcessClicked.Value = "1";
                        btnContinue_Click(null, new EventArgs());
                    }
                }
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "hideloader", "HideLoader();", true);       
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "hideloader", "HideLoader();", true);
                string displayMsg = "File Processed Failed.";
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Confirm", "showSuccessModal(\"" + displayMsg + "\"," + "\"" + false + "\");", true);
            }
        }

        private void InboundConvertXmlEDIConvert()
        {

            if (selFileId.Count > 0)
            {
                //				string updateOsi = System.Configuration.ConfigurationSettings.AppSettings["Integrated"];
                //				if(updateOsi == "Y")
                //					InboundConvertXmlOsi.EDIConvert(selFileId, Server.MapPath(Request.ApplicationPath));
                //				else
                string sel = rblSelection.SelectedItem.Value;                
                InboundConvertXml.EDIConvert(selFileId, Server.MapPath(Request.ApplicationPath), sel);
                
                // sam added section to write to text file for Feblo Nexteer & GM 3/23/2012
                string tp1 = "";
                bool nxtFlg = false;            // Nexteer for Feblo
                bool gmFlg = false;            // GM for Feblo
                bool satFlg = false;            // Saturn for Feblo
                foreach (string fid in selFileId)           // search thru all selected TPs for NEXTEER
                {
                    string sql = "SELECT Tp_Id FROM EDI10000 WHERE File_Id = " + fid;
                    tp1 = Vit.GetScalar(sql);

                    if (tp1 == "NEXTEER")
                        nxtFlg = true;

                    if (tp1 == "GM")
                        gmFlg = true;

                    if (tp1 == "SATURN")
                        satFlg = true;
                }

                if (nxtFlg)
                    //ConvertNexteerXmlToText.XmlFileToText(Server.MapPath(Request.ApplicationPath));
                    ConvertNxtrX12XmlToText.ConvertXmlToTextFile(Server.MapPath(Request.ApplicationPath));

                if (gmFlg)
                    ConvertGmXmlToText.XmlFileToText(Server.MapPath(Request.ApplicationPath));

                //if (satFlg)
                //ConvertSaturnXmlToText.XmlFileToText(Server.MapPath(Request.ApplicationPath));

                ////  sam...end of section
            }
        }

        //==================================== sam for sorting ==================================================

        protected void dgFiles_SortCommand(object source, DataGridSortCommandEventArgs e)
        {
            SortDataGrid(e.SortExpression);
        }

        private void SortDataGrid(string sort)
        {
            try
            {
                string currentSortColumn = SortColumn;
                SortColumn = sort;
                if (currentSortColumn == SortColumn)
                    SortAscend = !SortAscend;
                else
                    SortAscend = true;

                SortDataGrid();
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        private void dgFiles_ItemCreated(object sender, System.Web.UI.WebControls.DataGridItemEventArgs e)
        {
            ItemCreatedDataGrid(e.Item, "Rec_Date");
        }

        private void ItemCreatedDataGrid(DataGridItem dgi, string sort)
        {
            try
            {
                if (dgi.ItemType == ListItemType.Header)
                {
                    Label sortSymbol = new Label();
                    sortSymbol.Text = "3";                        // SortAscend ? "1" : "3";
                    sortSymbol.Font.Name = "Webdings";

                    TableCell theCell = null;
                    if (SortColumn == sort)
                        theCell = dgi.Cells[GetKeyIndex()];
                    else
                        theCell = dgi.Cells[GetTpIdIndex()];

                    if (theCell != null)
                        theCell.Controls.Add(sortSymbol);
                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        //================================== sam end of sorting =================================================

        #region For debug purposes only
        /*private void DisplayPrintTables(DataSet ds)
		{
			foreach(DataRelation r in ds.Relations)
			{
				Label l1 = new Label();
				l1.Text += r.RelationName;
				l1.Text += "~";
				l1.Text += r.ParentTable.TableName;
				l1.Text += "~";
				l1.Text += r.ChildTable.TableName;
				tblMain.Rows[3].Cells[0].Controls.Add(l1);
			}
			foreach(DataTable dt in ds.Tables)
			{
				DataGrid dg = new DataGrid();
				dg.DataSource = dt;
				dg.DataBind();
				tblMain.Rows[3].Cells[0].Controls.Add(dg);
						
				DataGrid dg1 = new DataGrid();
				dg1.DataSource = dt.Constraints;
				dg1.DataBind();
				tblMain.Rows[3].Cells[0].Controls.Add(dg1);
				
				foreach(Constraint c in dt.Constraints)
				{
					Label l = new Label();
					l.Text = c.ConstraintName;
					l.Text += "~";
					l.Text += c.Table;
					foreach(Object o in c.ExtendedProperties)
					{
						l.Text += "~";
						l.Text += o.ToString();
					}
					tblMain.Rows[3].Cells[0].Controls.Add(l);
				}
				
			}
		}*/
        /*foreach(DataTable dt in ds.Tables)
                {
                    foreach(DataRow dr in dt.Rows)
                    {
                        string SQL = @"INSERT INTO " + dt.TableName + " VALUES (";
                        for(int i = 0; i < dr.ItemArray.Length; i++)
                        {
                            object o = dr[i];
                            if(i > 0)
                                SQL += ",";
													
                            if(dr[i].GetType().ToString().Equals(Type.GetType("System.Int32").ToString()))
                                SQL += o.ToString();
                            else
                            {
                                if(dr[i].GetType().ToString().Equals(Type.GetType("System.DateTime").ToString()))
                                {
                                    if (dt.Columns[i].ColumnName.IndexOf("Time") >= 0)
                                        SQL += @"'" + ((DateTime) o).ToString("hh:mm:ss") + @"'";
                                    else
                                        SQL += @"'" + ((DateTime) o).ToString("yyyy/MM/dd hh:mm:ss") + @"'";
                                }
                                else
                                    SQL += @"'" + o.ToString() + @"'";
                            }
                        }
                        SQL +=  @")";
                        Vit.UpdateDB(SQL);
                    }
        }*/
        #endregion

        protected string DataGridItemFileId(DataGridItem dgItem)
        {
            //HyperLink hl = (HyperLink) dgItem.Cells[2].Controls[0];
            HyperLink hl = (HyperLink)dgItem.Cells[2].FindControl("FileSize");
            if (hl != null)
            {
                string[] s = hl.NavigateUrl.Split(new Char[] { '=' });
                if (s.Length > 1)
                {
                    string[] s1 = s[1].Split(new char[] { '&' });
                    return s1[0].Trim();
                }
            }
            return "";
        }
        protected void dgFiles_ItemDataBound(object sender, System.Web.UI.WebControls.DataGridItemEventArgs e)
        {
            DataGridItem dgi = (DataGridItem)e.Item;

            if (dgi.ItemType == ListItemType.Header)
            {
                foreach (TableCell objTableCell in e.Item.Cells)
                {
                    if (objTableCell.HasControls())
                    {
                        LinkButton objLnkBtn = (LinkButton)objTableCell.Controls[0];
                        if (objLnkBtn != null)
                        {
                            System.Web.UI.WebControls.Image icon = new System.Web.UI.WebControls.Image();
                            icon.ImageUrl = (SortAscend) ? "~/images/sort-asc.png" : "~/images/sort-desc.png";
                            icon.ToolTip = (SortAscend) ? "sorted by ascending order" : "sorted by descending order";

                            if (SortColumn == objLnkBtn.CommandArgument)
                            {
                                objTableCell.Controls.Add(new LiteralControl("&nbsp;"));
                                objTableCell.Controls.Add(icon);
                            }
                        }
                    }
                }
            }


            if (dgi.ItemType == ListItemType.Footer || dgi.ItemType == ListItemType.Separator || dgi.ItemType == ListItemType.Pager)
                return;


            if (dgi.ItemType == ListItemType.Item || dgi.ItemType == ListItemType.AlternatingItem)
            {
                try
                {
                    getFileId = DataGridItemFileId(dgi);
                    if (getFileId != "" && selFileId.IndexOf(getFileId) >= 0)
                        ((CheckBox)dgi.Cells[0].FindControl("chbSelect")).Checked = true;

                    HyperLink hl = (HyperLink)dgi.Cells[4].Controls[0];
                    DataRowView drv = (DataRowView)dgi.DataItem;

                    if (drv == null)
                        return;

                    object o = drv["Log_Errors"];
                    if (o != null && o.ToString().Trim() != "")
                    {
                        int err = int.Parse(o.ToString().Trim());
                        if (err > 0)
                            hl.ForeColor = Color.Red;
                    }
                }
                catch (Exception ex)
                {
                    ObjMasterClass.WriteLogToFile(ex);
                }
            }
        }

        protected void btnClear_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            rblSelection.ClearSelection();
            Session.Remove("PageId");
            Session.Remove("iMinLimit");
            Session.Remove("iMaxLimit");
            ViewState.Remove("fileList");
            ViewState.Remove("isSearch");
            Session.Remove("BackIsRefrresh");
            Session.Remove("rblSelection");
            GetSelection(false);
        }

        // 'Ok' button for entering in password     (NEW mp 9/30/14)
        protected void btnPassword_Click(object sender, EventArgs e)
        {
            ConfirmAuthentication();
        }

        protected void btnDelete_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            if (!IsValid)
                return;

            string ProcessInBoundPwd = string.Empty;
            if (ViewState["ProcessInBoundPwd"] != null)
                ProcessInBoundPwd = ViewState["ProcessInBoundPwd"].ToString();

            if (!string.IsNullOrEmpty(ProcessInBoundPwd) && ProcessInBoundPwd != "")
            {
                //Display popup for entering password only if password respective column id available in the table EDI41000
                hdfIsDelete.Value = "1";
                txtPassword.Focus();
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Confirm", "DisplayPopup(1);", true);
            }
            else
                deleteProcedure(); // If respective column id password not available in table EDI41000 then delete
        }

        private void deleteProcedure()
        {
            try
            {
                foreach (DataGridItem dgItem in dgFiles.Items)
                {
                    ListItemType itemType = dgItem.ItemType;
                    if (itemType.Equals(ListItemType.Item) || itemType.Equals(ListItemType.AlternatingItem))
                    {
                        CheckBox cb = (CheckBox)dgItem.Cells[0].FindControl("chbSelect");
                        if (cb.Checked)
                        {
                            string sql = "DELETE FROM EDI10000 WHERE File_Id = " + DataGridItemFileId(dgItem);
                            Vit.UpdateDB(sql);
                        }
                    }
                }
                GetSelection(false);
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        protected void btnImport_Click(object sender, System.EventArgs e)
        {
            ImportExportFiles ieFiles = new ImportExportFiles(Server.MapPath(Request.ApplicationPath) + "\\EdiDocs");
            ieFiles.Import();
            SetImport(ieFiles);
            GetSelection(false);

            //Response.Redirect(Request.Url.ToString());
        }

        protected void btnReceive_Click(object sender, System.EventArgs e)
        {
            GetSelection(false);
        }       
        protected void lnkbtnProcessReport_Click(Object sender, CommandEventArgs e)
        {            
            int cnt=chkbl.Items.Count;
            for (int i = 0; i < cnt; i++)
            {
                chkbl.Items.RemoveAt(0);
            }
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "showloader", "ShowLoader();", true);
            FrontOfficeGenerateReport objGenerateReport = new FrontOfficeGenerateReport();

            try
            {
                if (!string.IsNullOrEmpty(e.CommandName))
                {
                    hdnTradingPartner.Value = e.CommandName.ToString();  //Trading Partner                    
                }

                string getFileId = e.CommandArgument.ToString();
                                
                if (!string.IsNullOrEmpty(getFileId))
                    hdnGetFileId.Value = getFileId;

                //TODO:Add the 'Reports Only' item to checkboxList control
                ListItem li1 = new ListItem();
                li1.Text = "Override EDI Data";
                li1.Value = "O";

                ListItem li2 = new ListItem();
                li2.Text = "Reports Only";
                li2.Value = "R";

                if (rblSelection.SelectedIndex >= 0)
                {
                    string sel = rblSelection.SelectedItem.Value;
                    if (sel == "No")
                    {
                        chkbl.Items.Add(li2);
                        chkbl.Items[0].Selected = true;
                        chkbl.Items[0].Enabled = false;
                    }
                    else
                    {

                        chkbl.Items.Add(li1);
                        chkbl.Items.Add(li2);
                        chkbl.Items[1].Selected = true;
                        chkbl.Items[1].Enabled = false;

                    }
                }

                btnContinue.Attributes.Remove("disabled");
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "showconfirmpopup", "DisplayConfirmModalPopup('0');", true);
                
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
                string displayMsg = "File Processed Failed.";
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Confirm", "showSuccessModal(\"" + displayMsg + "\"," + "\"" + false + "\");", true);
            }
        }

        protected void FileDownload_Click(Object sender, CommandEventArgs e)
        {
            string sql = "SELECT * FROM EDI10000 WHERE File_Id = " + e.CommandArgument.ToString();
            CreateFileFromImage file = new CreateFileFromImage(sql, "File_Name", "File_Size", "File_Data", Server.MapPath(Request.ApplicationPath));

            if (file != null && file.Path != null && File.Exists(file.Path))
            {
                Response.ContentType = "text/plain";
                Response.AddHeader("content-disposition", "attachment; filename=" + file.FileName);

                FileStream sourceFile = new FileStream(file.Path, FileMode.Open);
                long FileSize = sourceFile.Length;
                byte[] getContent = new byte[(int)FileSize];
                sourceFile.Read(getContent, 0, (int)sourceFile.Length);
                sourceFile.Close();
                if (File.Exists(file.Path))
                    File.Delete(file.Path);

                Response.BinaryWrite(getContent);
                //HttpContext.Current.ApplicationInstance.CompleteRequest();
                Response.End();
            }
        }

        //====================================================================================================

        //This functionality is for the delete opearation after Authentication
        private void ConfirmAuthentication()
        {
            string ProcessInBoundPwd = string.Empty;

            if (ViewState["ProcessInBoundPwd"] != null)
                ProcessInBoundPwd = ViewState["ProcessInBoundPwd"].ToString();

            try
            {
                if (txtPassword.Text.Equals(ProcessInBoundPwd))    //Previous static Password was 4321
                {
                    if (hdfIsDelete.Value != "1")
                        pnltblBtn.Visible = true;
                    else
                    {
                        deleteProcedure();
                        hdfIsDelete.Value = "0";
                    }
                }
                else
                {
                    txtPassword.Focus();
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Confirm", "DisplayPopup(2);", true);
                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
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
            try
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

                GetSelection(false);
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        //To check-Uncheck all the checkboxes
        private void SetCheckUnCheck(bool IsCheckUnCheck)
        {
            foreach (DataGridItem items in dgFiles.Items)
            {
                CheckBox chkcheck = (CheckBox)items.FindControl("chbSelect");
                chkcheck.Checked = IsCheckUnCheck;
            }
        }

        //EDI41000 column name
        private string SetParamName()
        {
            return "Processing_Inbound";
        }

        protected void btnContinue_Click(object sender, EventArgs e)
        {
            try
            {
                btnContinue.Attributes["disabled"] = "disabled";
                string updateOsi = System.Configuration.ConfigurationSettings.AppSettings["Integrated"];
                string updateSop = System.Configuration.ConfigurationSettings.AppSettings["GpIntegration"];
                ConfigFile config = new ConfigFile(Server.MapPath(Request.ApplicationPath) + "\\Web.config");
                bool isToOverrideEDI = false;
                //TODO: To check the condition whether to update OSI tables by Vishal 13/08/2018
                foreach (ListItem item in chkbl.Items)
                {
                    if (item.Value.ToLower() == "o" && item.Selected == true)
                    {
                        isToOverrideEDI = true;
                        item.Selected = false;
                    }
                }
                //TODO:This condition is added to confirm whether EDI data needs override
                if (isToOverrideEDI)
                {
                    config.SetAppSetting("Integrated", "Y");
                    config.SetAppSetting("GpIntegration", "Y");
                    config = null;
                }
                else
                {
                    config.SetAppSetting("Integrated", "N");
                    config.SetAppSetting("GpIntegration", "N");
                    config = null;
                }

                //TODO:This condition is added to check whether 'Process' button is clicked or 'Process & Generate Reports' 
                //button is clicked and added its respective functionality. 
                if (hdnIsProcessClicked.Value == "1")
                {
                    InboundConvertXmlEDIConvert();
                    GetSelection(false);
                    hdnIsProcessClicked.Value = "0";

                    string displayMsg = "File Processed successfully.";
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Confirm", "showSuccessModal(\"" + displayMsg + "\"," + "\"" + true + "\");", true);
                }
                else
                {
                    if (!string.IsNullOrEmpty(hdnGetFileId.Value) && hdnGetFileId.Value != "0")
                    {
                        selFileId.Add(hdnGetFileId.Value);
                        InboundConvertXmlEDIConvert();
                        GetSelection(false);

                        hdnTransSetList.Value = FrontOfficeTransactionSetList.GetTransactioSetList(hdnGetFileId.Value); //List of Transaction Set
                        hdnGetFileId.Value = "0";
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "hideLoader", "HideLoader();", true);
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "displayModal", "DisplayModal();", true);
                    }
                }
                ConfigFile configNew = new ConfigFile(Server.MapPath(Request.ApplicationPath) + "\\Web.config");
                configNew.SetAppSetting("Integrated", updateOsi);
                configNew.SetAppSetting("GpIntegration", updateSop);
                configNew = null;

                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "hideLoader", "HideLoader();", true);               
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void setPageNumber()
        {
            int PageId = Convert.ToInt32(Session["PageId"]);
            int RowsCount = Convert.ToInt32(Session["RowsCnt"] == null ? "0" : Session["RowsCnt"].ToString());
            if (RowsCount > 1)
            {
                int PageCount = ((RowsCount / 50) < 1 ? 1 : (int)Math.Ceiling((double)RowsCount / 50)); 
                string message = string.Format("Page {0} of {1}", PageId, PageCount);
                lblBottomRowCount.Text = message;
                lblTopRowCount.Text = message;
            }
            else {
                lblBottomRowCount.Text = "";
                lblTopRowCount.Text = "";
            }
        }
    }
}