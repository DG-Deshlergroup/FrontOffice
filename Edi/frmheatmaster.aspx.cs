using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Globalization;
using FrontOffice.Components;
using FrontOffice.Edi.Components;

public partial class Edi_frmheatmaster : System.Web.UI.Page
{
    #region Page functionality details description
    /// <summary>
    /// Summary description for Heat Master for table EDI40029.
    /// This page includes the functionality for displaying the list of Customer Heat Num along with Mill Heat Num & Date
    /// After entering the mill heat num and leaving the text box then date will automatically filled in the date text box field
    /// Added the sorting and pagination functionality.
    /// Added the functionality for displaying All, Assigned and Unassigned Mill_Heat_Num records based on drop-down selection.
    /// Added the search functionality based on the filtering value selection from the drop-down
    /// </summary>
    #endregion

    #region Member Variable and Global Objects Creation
    MasterClass ObjMasterClass = new MasterClass();

    protected string SortColumn
    {
        get
        {
            object o = ViewState["SortColumn"];
            if (o != null)
            {
                if ((string)o == "Cust_Heat_Num")
                {
                    ViewState["SortColumn"] = "Cust_Heat_Num";
                    return "Cust_Heat_Num";
                }
                return (string)o;
            }
            else
                return "Cust_Heat_Num";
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
    #endregion

    #region Page Functions
    private void BindDataGrid(int MinLimit, int MaxLimit, string condition)
    {
        Session["MinLimit"] = MinLimit;
        Session["MaxLimit"] = MaxLimit;
        string appendQuery = string.Empty;
        int Total_RowsCnt = 0;

        if (ddlAssignUnAssignHeatCode.SelectedIndex == 1)
            appendQuery = " WHERE Mill_Heat_Num IS NOT NULL AND Mill_Heat_Date IS NOT NULL";
        else if (ddlAssignUnAssignHeatCode.SelectedIndex == 2)
            appendQuery = " WHERE Mill_Heat_Num IS NULL AND Mill_Heat_Date IS NULL";

        if (condition == "searchall")
            appendQuery = " WHERE Cust_Heat_Num LIKE '" + txtsearch.Text.Trim() + "%' OR Mill_Heat_Num LIKE '" + txtsearch.Text.Trim() + "%'";
        else if (condition == "searchassign")
            appendQuery = appendQuery + " AND Cust_Heat_Num LIKE '" + txtsearch.Text.Trim() + "%'";
        else if (condition == "searchunassign")
            appendQuery = appendQuery + " AND Cust_Heat_Num LIKE '" + txtsearch.Text.Trim() + "%'";

        string sqlQuery = @"SELECT * FROM(SELECT *,ROW_NUMBER() OVER(ORDER BY Cust_Heat_Num) AS Row_Num," +
                           "COUNT(*) OVER(PARTITION BY 1) AS Total_Rows FROM EDI40029 AS TempTable" + appendQuery + ") " +
                           "TempTable WHERE TempTable.Row_Num BETWEEN " + MinLimit + " AND " + MaxLimit;

        DataTable dt = Vit.GetDataRecords(sqlQuery);
        dgHeatMaster.DataSource = dt;
        ViewState["dtHeatMaster"] = dt;
        dgHeatMaster.DataBind();

        if (dt.Rows.Count == 0)
        {
            lblNoRecordMsg.Text = "No Records available";
            dgHeatMaster.Visible = false;
        }
        else
        {
            Total_RowsCnt = Convert.ToInt32(dt.Rows[0]["Total_Rows"]);
            lblNoRecordMsg.Text = string.Empty;
            dgHeatMaster.Visible = true;
        }
        Session["RowsCnt"] = Total_RowsCnt;
        if (MinLimit == 1 && dt.Rows.Count >= 9 && MaxLimit < Total_RowsCnt)
        {
            btnTopPrev.Visible = btnBottomPrevious.Visible = false;
            btnTopNext.Visible = btnBottomNext.Visible = true;
        }
        else
        {

            if (MaxLimit > Total_RowsCnt && dt.Rows.Count >= 9)
            {
                btnTopPrev.Visible = btnBottomPrevious.Visible = true;
                btnTopNext.Visible = btnBottomNext.Visible = false;
            }
            else
            {
                if (dt.Rows.Count < 9)
                {
                    btnTopPrev.Visible = btnBottomPrevious.Visible = false;
                    btnTopNext.Visible = btnBottomNext.Visible = false;
                }
                else
                {
                    btnTopPrev.Visible = btnBottomPrevious.Visible = true;
                    btnTopNext.Visible = btnBottomNext.Visible = true;
                }
            }
        }
        setPageNumber();
    }

    private void ClearForm()
    {
        txtsearch.Text = string.Empty;
        hdnIsSearch.Value = string.Empty;
        ddlAssignUnAssignHeatCode.SelectedIndex = 0;
        InitialValues("all");

    }

    private void GetMinAndMax_Limit(int PrevNext)
    {
        try
        {
            int MaxLimit = 0;
            int MinLimit = 0;
            string condition = string.Empty;
            int PageId = Convert.ToInt32(Session["PageId"]);

            if (PrevNext == 1)
                Session["PageId"] = Convert.ToInt32(Session["PageId"]) + 1;
            else if (PrevNext == 0 && PageId > 1)
            {
                Session["PageId"] = Convert.ToInt32(Session["PageId"]) - 1;
                PageId = PageId - 1;
            }
            //if (PrevNext == 0 && PageId > 1)
            //{
            //    PageId = PageId - 1;

            //}
            MinLimit = PageId * 9;
            MaxLimit = MinLimit + 9;

            if (PageId >= 1 && PrevNext == 0)
            {
                MinLimit = MinLimit - 9;
                MaxLimit = MaxLimit - 9;
            }

            //if (PrevNext == 1)
            //    Session["PageId"] = Convert.ToInt32(Session["PageId"]) + 1;
            //else if (PrevNext == 0 && PageId > 1)
            //    Session["PageId"] = Convert.ToInt32(Session["PageId"]) - 1;

            MinLimit = MinLimit + 1;

            if (ddlAssignUnAssignHeatCode.SelectedIndex == 0 && hdnIsSearch.Value == "1")
                condition = "searchall";
            else if (ddlAssignUnAssignHeatCode.SelectedIndex == 1 && hdnIsSearch.Value == "1")
                condition = "searchassign";
            else if (ddlAssignUnAssignHeatCode.SelectedIndex == 2 && hdnIsSearch.Value == "1")
                condition = "searchunassign";

            BindDataGrid(MinLimit, MaxLimit, condition);
        }
        catch (Exception ex)
        {
            ObjMasterClass.WriteLogToFile(ex);
        }
    }

    private void InitialValues(string condition)
    {
        Session.Remove("MinLimit");
        Session.Remove("MaxLimit");
        Session.Remove("PageId");
        Session["PageId"] = 1;
        Session.Remove("RowsCnt");
        BindDataGrid(1, 9, condition);
    }

    private void SortDataGrid(string sort)
    {
        string currentSortColumn = SortColumn;
        SortColumn = sort;
        if (currentSortColumn == SortColumn)
            SortAscend = !SortAscend;
        else
            SortAscend = true;

        object o = ViewState["dtHeatMaster"];
        if (o != null)
        {
            DataView dv = new DataView((DataTable)o);
            if (SortAscend)
                dv.Sort = SortColumn;
            else
                dv.Sort = SortColumn + " DESC";

            dgHeatMaster.DataSource = dv;

            if (dv.Count > 0)
            {
                lblNoRecordMsg.Text = string.Empty;
                dgHeatMaster.Visible = true;
            }
            else
            {
                lblNoRecordMsg.Text = "No Records available";
                dgHeatMaster.Visible = false;
            }
        }
        else
        {
            dgHeatMaster.DataSource = null;

        }
        dgHeatMaster.DataBind();
    }
    #endregion

    #region Page Control Events
    protected void btnClear_Click(object sender, EventArgs e)
    {
        ClearForm();
    }

    protected void btnNext_Click(object sender, EventArgs e)
    {
        hdfUpdateCustHeatNum.Value = string.Empty;
        GetMinAndMax_Limit(1);
    }

    protected void btnPrevious_Click(object sender, EventArgs e)
    {
        hdfUpdateCustHeatNum.Value = string.Empty;
        GetMinAndMax_Limit(0);
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        string condition = string.Empty;
        if (!string.IsNullOrEmpty(hdfUpdateCustHeatNum.Value))
        {
            CultureInfo MyCultureInfo = new CultureInfo("en-US");
            string[] HeatMasterColumn = hdfUpdateCustHeatNum.Value.Split(',');
            if (HeatMasterColumn != null && HeatMasterColumn.Length > 0)
            {
                for (int i = 0; i < HeatMasterColumn.Length; i++)
                {
                    string[] splitColumnsVal = HeatMasterColumn[i].Split('-');
                    for (int j = 0; j < splitColumnsVal.Length; j++)
                    {
                        string CustHeatNum = splitColumnsVal[0] == "" ? "" : splitColumnsVal[0].ToString();
                        string MillHeatNum = splitColumnsVal[1] == "" ? null : splitColumnsVal[1].ToString();
                        string MillHeat = splitColumnsVal[2] == "" ? Convert.ToString(DateTime.Now.ToString()) : splitColumnsVal[2].ToString();
                        DateTime MillHeatDate = DateTime.Parse(MillHeat, MyCultureInfo);
                        object[] Obj = new object[] { CustHeatNum, MillHeatNum, MillHeatDate };
                        string sqlQuery = string.Format("UPDATE EDI40029 SET Mill_Heat_Num = '{1}' , Mill_Heat_Date = '{2}' WHERE Cust_Heat_Num = '{0}' AND Mill_Heat_Num IS NULL", Obj);
                        Vit.UpdateDB(sqlQuery);
                    }
                }
            }
            if (ddlAssignUnAssignHeatCode.SelectedIndex == 0 && hdnIsSearch.Value == "1")
                condition = "searchall";
            else if (ddlAssignUnAssignHeatCode.SelectedIndex == 1 && hdnIsSearch.Value == "1")
                condition = "searchassign";
            else if (ddlAssignUnAssignHeatCode.SelectedIndex == 2 && hdnIsSearch.Value == "1")
                condition = "searchunassign";
            BindDataGrid(Convert.ToInt32(Session["MinLimit"]), Convert.ToInt32(Session["MaxLimit"]), condition);
        }
        hdfUpdateCustHeatNum.Value = "";
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        hdnIsSearch.Value = "1";
        if (ddlAssignUnAssignHeatCode.SelectedIndex == 0)
            InitialValues("searchall");
        else if (ddlAssignUnAssignHeatCode.SelectedIndex == 1)
            InitialValues("searchassign");
        else if (ddlAssignUnAssignHeatCode.SelectedIndex == 2)
            InitialValues("searchunassign");
    }

    protected void ddlAssignUnAssignHeatCode_SelectedIndexChanged(object sender, EventArgs eArgs)
    {
        hdfUpdateCustHeatNum.Value = string.Empty;
        InitialValues("all");
    }

    protected void dgHeatMaster_ItemDataBound(object sender, System.Web.UI.WebControls.DataGridItemEventArgs e)
    {
        try
        {
            DataGridItem dgi = e.Item;

            if (dgi.ItemType == ListItemType.Header)
            {
                foreach (TableCell objTableCell in e.Item.Cells)
                {
                    if (objTableCell.HasControls())
                    {
                        LinkButton objLnkBtn = (LinkButton)objTableCell.Controls[0];
                        if (objLnkBtn != null)
                        {
                            Image sortSymbol = new Image();
                            sortSymbol.ImageUrl = (SortAscend) ? "~/images/sort-asc.png" : "~/images/sort-desc.png";
                            sortSymbol.ToolTip = (SortAscend) ? "sorted by ascending order" : "sorted by descending order";

                            if (SortColumn == objLnkBtn.CommandArgument)
                            {
                                objTableCell.Controls.Add(new LiteralControl("&nbsp;"));
                                objTableCell.Controls.Add(sortSymbol);
                            }
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        { 
        
        }
    }

    private void dgHeatMaster_SortCommand(object source, System.Web.UI.WebControls.DataGridSortCommandEventArgs e)
    {
        SortDataGrid(e.SortExpression);
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        this.Form.Action = Request.RawUrl;
        Session.Remove("RowsCnt");
        if (!IsPostBack)
        {
            InitialValues("all");
        }

        headerTitle.InnerHtml = "FrontOffice - <a href='../Home.aspx' class='lnkhover'>Home</a> > <a href='frmasnmaintenance.aspx' class='lnkhover'>EDI- ASN Maintenance</a> > Heat Master";
        //lnkEDI.Attributes.Add("Style", "border-radius:5px;background-color:#0E469F;box-shadow:0 1px 2px 0 rgba(0, 0, 0, 0.7);font-weight:bold;font-size:13px;");
        //ulEDI.Attributes.Add("Style", "display:block;");
        //EDI.Attributes.Add("class", "arrow-up active");
        string returnURL = System.Configuration.ConfigurationSettings.AppSettings["heatmaster"];
        HttpContext.Current.Session["returnURL"] = returnURL;
        
    }
    private void setPageNumber()
    {
        int PageId = Convert.ToInt32(Session["PageId"]);
        int RowsCount = Convert.ToInt32(Session["RowsCnt"] == null ? "0" : Session["RowsCnt"].ToString());
        if (RowsCount > 1)
        {
            int PageCount = ((RowsCount / 9) < 1 ? 1 : (int)Math.Ceiling((double)RowsCount / 9));
            string message = string.Format("Page {0} of {1}", PageId, PageCount);
            lblTopPageCount.Text = message;
            lblBottomPageCount.Text = message;
        }
        else
        {
            lblBottomPageCount.Text = "";
            lblTopPageCount.Text = "";
        }
    }
    #endregion

    #region Web Form Designer generated code
    override protected void OnInit(EventArgs e)
    {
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
        this.dgHeatMaster.SortCommand += new System.Web.UI.WebControls.DataGridSortCommandEventHandler(this.dgHeatMaster_SortCommand);
    }
    #endregion
}