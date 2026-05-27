using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using System.Data;
using System.Xml;
using System.Configuration;

namespace ErrorLogHandling.ErrorHandler.ErrorPages
{
    #region Page functionality details description
    /// <summary>
    /// Summary description for errorlogpage.
    /// This page includes the functionality for displaying the list of errors from the .xml file on the page 
    /// The page access the .xml file from the application Folder 'ErrorHandler' and read it and convert it into dataset. 
    /// Once converted to dataset it uses the datatable to store the list of errors which are binded to the datagrid control.
    /// The page includes one bootstrap popup for authentication purpose. So based on the password entered by user,
    /// it is differentiated as 'admin' or 'development'.
    /// The page include functionality to remove the error node from .xml file which are resolved from developer.
    /// </summary>
    #endregion

    public partial class errorlogpage : System.Web.UI.Page
    {
        #region Member variable and global objects creation
        ErrorLog _objErrorLog = new ErrorLog();
        #endregion

        #region Page Functions
        private void BindDataGrid()
        {
            if (ViewState["errorLogDataTable"] != null)
            {
                DataTable errorLogDataTable = (DataTable)ViewState["errorLogDataTable"];
                if (errorLogDataTable.Rows.Count > 0)
                {
                    dgLogError.DataSource = errorLogDataTable;
                    dgLogError.DataBind();

                    if (ViewState["loggedInPwd"] != null && ViewState["DevPwd"] != null)
                    {
                        string loggedInPwd = Convert.ToString(ViewState["loggedInPwd"]);
                        string devPwd = Convert.ToString(ViewState["DevPwd"]);

                        //TODO: To display the first column of Datagrid control when looged using development pwd
                        if (loggedInPwd.Trim() == devPwd.Trim())
                            this.dgLogError.Columns[0].Visible = true;
                        else
                            this.dgLogError.Columns[0].Visible = false;
                    }
                }
            }
        }

        private void GetErrorLogList(DataSet objErrorList)
        {
            if (objErrorList.Tables.Contains("ErrorLog"))
            {
                DataTable errorLogDataTable = objErrorList.Tables["ErrorLog"];
                if (errorLogDataTable.Rows.Count > 0)
                {
                    ViewState.Remove("errorLogDataTable");
                    ViewState["errorLogDataTable"] = errorLogDataTable;
                }
            }
        }

        private void OpenLoginPopup(DataSet objErrorList)
        {
            DataTable devDataTable = new DataTable();
            DataTable adminLoginDataTable = new DataTable();
            bool isPwdAvailable = false;

            if (objErrorList.Tables.Contains("Login"))
            {
                //TODO: Store the admin password in the viewstate
                if (objErrorList.Tables.Contains("Login"))
                {
                    adminLoginDataTable = objErrorList.Tables["Login"];
                    if (adminLoginDataTable.Rows.Count > 0)
                    {
                        DataRow dr = adminLoginDataTable.Rows[0];
                        ViewState["AdminPwd"] = dr["Password"];
                        isPwdAvailable = true;
                    }
                }
            }

            if (objErrorList.Tables.Contains("Development"))
            {
                //TODO: Store the development password in the viewstate
                devDataTable = objErrorList.Tables["Development"];

                if (devDataTable.Rows.Count > 0)
                {
                    DataRow dr = devDataTable.Rows[0];
                    ViewState["DevPwd"] = dr["Password"];
                    isPwdAvailable = true;
                }
            }

            if (isPwdAvailable)
            {
                isPwdAvailable = false;
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "showModalPopup", "DisplayModalPopup(1);", true);
            }

            GetErrorLogList(objErrorList);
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

        protected string SortColumn
        {
            get
            {
                object o = ViewState["SortColumn"];
                if (o != null)
                {
                    if ((string)o == "Date")
                    {
                        ViewState["SortColumn"] = "Date";
                        return "Date";
                    }
                    return (string)o;
                }
                else
                    return "Date";
            }
            set
            {
                ViewState["SortColumn"] = value;
            }
        }

        private void SortDataGrid(string sort)
        {
            string currentSortColumn = SortColumn;
            SortColumn = sort;

            if (currentSortColumn == SortColumn)
                SortAscend = !SortAscend;
            else
                SortAscend = true;

            object o = ViewState["errorLogDataTable"];
            if (o != null)
            {
                DataView dv = new DataView((DataTable)o);        // (DataSetSF.Tables["SFD10000"]);

                if (SortAscend)
                    dv.Sort = SortColumn;                        // ASCENDING ORDER
                else
                    dv.Sort = SortColumn + " " + "DESC";         // DESCENDING ORDER

                dgLogError.DataSource = dv;
            }
            else
                dgLogError.DataSource = null;

            dgLogError.DataBind();
        }

        private DataSet XmlDataToDataset()
        {
            DataSet objErrorList = new DataSet();
            bool isRecordsUnAvailable = false;

            string appPath = AppDomain.CurrentDomain.BaseDirectory;
            appPath = appPath + @"\ErrorHandler";

            if (!Directory.Exists(appPath))
                isRecordsUnAvailable = true;
            else
                appPath = appPath + @"\ErrorLog.xml";


            if (!File.Exists(appPath))
                isRecordsUnAvailable = true;
            else
            {
                lblNoRecord.Visible = false;
                objErrorList = _objErrorLog.ConvertXmlToDataset(appPath);
            }

            if (isRecordsUnAvailable)
            {
                isRecordsUnAvailable = false;
                lblNoRecord.Visible = true;
                maindiv.Visible = topDiv.Visible = true;
                lblNoRecord.Text = "No Errors available to display";
            }

            return objErrorList;
        }
        #endregion

        #region Page Control Events
        protected void btnExportExcel_click(object sender, EventArgs e)
        {
            if (ViewState["errorLogDataTable"] != null)
            {
                DataTable searchRecords = (DataTable)ViewState["errorLogDataTable"];
                searchRecords.TableName = "ErrorLog";
                searchRecords.Columns.Remove("ErrorId");
                string sfilname = "ErrorLogFile" + DateTime.Now.ToString("dd-MM-yyyy-HH-mm-ss-tt");
                Response.Clear();
                Response.ClearContent();
                Response.ContentType = "application/octet-stream";
                Response.AddHeader("content-disposition", "attachment;filename=" + sfilname + ".xls");

                // Create a dynamic control, populate and render it
                GridView excel = new GridView();
                excel.DataSource = searchRecords;
                excel.DataBind();
                excel.RenderControl(new HtmlTextWriter(Response.Output));

                Response.Flush();
                Response.End();
            }
        }

        protected void btnReset_click(object sender, EventArgs e)
        {
            DataSet objErrorList = XmlDataToDataset();
            btnExportExcel.Visible = false;
            GetErrorLogList(objErrorList);
            dgLogError.CurrentPageIndex = 0;
            BindDataGrid();
            txtFromDate.Text = txtToDate.Text = txtSearch.Text = string.Empty;
            ddlErrorType.SelectedValue = "Error";
        }

        protected void btnSearch_click(object sender, EventArgs e)
        {
            DataTable searchedTable = new DataTable();
            bool isRecordUnAvailable = false;
            DateTime dtFromDate = Convert.ToDateTime(txtFromDate.Text.Trim());
            string fromDate = dtFromDate.ToString("M/d/yyyy");
            DateTime dtToDate = Convert.ToDateTime(txtToDate.Text.Trim());
            string toDate = dtToDate.ToString("M/d/yyyy");
            string selectedErrorType = ddlErrorType.SelectedValue;
            string expression = string.Format(@"{0} LIKE '%{1}%' AND Date >= '{2}' AND Date <= '{3}'", selectedErrorType, txtSearch.Text.Trim(), fromDate.Trim(), toDate.Trim());

            if (ViewState["errorLogDataTable"] != null)
            {
                DataTable errorLogDataTable = (DataTable)ViewState["errorLogDataTable"];
                DataRow[] dataRow = errorLogDataTable.Select(expression);

                if (dataRow.Length > 0)
                {
                    lblNoRecord.Visible = false;
                    dgLogError.Visible = btnExportExcel.Visible = true;
                    lblNoRecord.Text = string.Empty;
                    searchedTable = dataRow.CopyToDataTable();
                    ViewState.Remove("errorLogDataTable");
                    ViewState["errorLogDataTable"] = searchedTable;
                    dgLogError.CurrentPageIndex = 0;
                    dgLogError.DataSource = searchedTable;
                    dgLogError.DataBind();
                    isRecordUnAvailable = false;
                }
                else
                {
                    isRecordUnAvailable = true;
                }
            }
            else
            {
                isRecordUnAvailable = true;
            }

            if (isRecordUnAvailable)
            {
                lblNoRecord.Visible = true;
                lblNoRecord.Text = "No Errors available to display";
                dgLogError.Visible = btnExportExcel.Visible = false;
                isRecordUnAvailable = false;
            }
        }

        protected void btnTestPwd_Click(object sender, EventArgs e)
        {
            if (ViewState["AdminPwd"] != null)
            {
                string adminPwd = string.Empty;
                string devPwd = string.Empty;

                if (ViewState["AdminPwd"] != null)
                {
                    adminPwd = Convert.ToString(ViewState["AdminPwd"]);
                }

                if (ViewState["DevPwd"] != null)
                {
                    devPwd = Convert.ToString(ViewState["DevPwd"]);
                }

                if (txtPwd.Text.Trim() != adminPwd && txtPwd.Text.Trim() != devPwd)
                {
                    maindiv.Visible = topDiv.Visible = false;
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "showModalPopup", "DisplayModalPopup(0);", true);
                }
                else
                {
                    ViewState["loggedInPwd"] = txtPwd.Text.Trim();
                    maindiv.Visible = topDiv.Visible = true;
                    BindDataGrid();
                }
            }
        }

        protected void dgLogError_PageIndexChanged(object source, System.Web.UI.WebControls.DataGridPageChangedEventArgs e)
        {
            dgLogError.CurrentPageIndex = e.NewPageIndex;
            BindDataGrid();
        }

        protected void dgLogError_SortCommand(object source, System.Web.UI.WebControls.DataGridSortCommandEventArgs e)
        {
            SortDataGrid(e.SortExpression);
        }

        protected void lnkbtnResolved_Click(Object sender, CommandEventArgs e)
        {
            LinkButton lnkbtnShowFullError = (LinkButton)(sender);
            string errorId = lnkbtnShowFullError.CommandArgument;

            string appPath = AppDomain.CurrentDomain.BaseDirectory;
            string fileName = appPath + @"\ErrorHandler\ErrorLog.xml";

            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.Load(fileName);
            XmlNode node = xmlDoc.SelectSingleNode("/ErrorLogHandling/ErrorLog[ErrorId='" + errorId.Trim() + "']");
            node.ParentNode.RemoveChild(node);
            xmlDoc.Save(fileName);

            //TODO: Call the function to get the updated data(error list) from .xml file after removal
            DataSet objErrorList = _objErrorLog.ConvertXmlToDataset(fileName);
            GetErrorLogList(objErrorList);
            BindDataGrid();
        }

        protected void lnkbtnShowFullError_Click(Object sender, CommandEventArgs e)
        {
            string isUrlReWriterUsed = ConfigurationManager.AppSettings["IsUrlReWriterUsed"];
            LinkButton lnkbtnShowFullError = (LinkButton)(sender);
            string errorId = lnkbtnShowFullError.CommandArgument;
            DataTable errorLogDataTable = (DataTable)ViewState["errorLogDataTable"];
            if (errorLogDataTable.Rows.Count > 0)
            {
                string expression = string.Format(@"ErrorId = '{0}'", errorId);
                DataTable dt = errorLogDataTable.Select(expression).CopyToDataTable();
                if (dt.Rows.Count > 0)
                {
                    Session["errorDetailsTable"] = dt;

                    if (isUrlReWriterUsed != null && isUrlReWriterUsed.ToLower() == "y")
                        Response.Redirect("~/ErrorHandler/ErrorPages/errordetails.aspx");
                    else
                        Response.Redirect("~/Errorhandler/ErrorPages/errordetails.aspx");
                }
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            this.Form.Action = Request.RawUrl;
            string applicationName = _objErrorLog.GetApplicationName();
            if (!string.IsNullOrEmpty(applicationName))
                Page.Header.Title = applicationName + " - " + "ErrorLogHandler";
            else
                Page.Header.Title = "ErrorLogHandler";

            if (!Page.IsPostBack)
            {
                DataSet objErrorList = XmlDataToDataset();
                OpenLoginPopup(objErrorList);
            }
            string returnURL = System.Configuration.ConfigurationSettings.AppSettings["errorlog"];
            HttpContext.Current.Session["returnURL"] = returnURL;
        }
        #endregion
    }
}
