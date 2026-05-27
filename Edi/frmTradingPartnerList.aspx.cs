using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using FrontOffice.Components;
using FrontOffice.Edi.Components;

public partial class Edi_frmTradingPartnerList : System.Web.UI.Page
{
    #region global object creation
    MasterClass _objMasterClass = new MasterClass();
    #endregion

    #region page functions
    protected string SortColumn
    {
        get
        {
            object o = ViewState["SortColumn"];
            if (o != null)
            {
                if ((string)o == "Tp_Id")
                {
                    ViewState["SortColumn"] = "Tp_Id";
                    return "Tp_Id";
                }

                return (string)o;
            }
            else
                return "Tp_Id";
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

    //TODO: Bind the gridview control
    private void BindGridView()
    {
        DataTable dtTradingPartner = new DataTable();

        try
        {
            string sqlQuery = @"SELECT * FROM EDI00100";

            dtTradingPartner = Vit.GetDataRecords(sqlQuery);
            if (dtTradingPartner.Rows.Count > 0)
            {
                gvTradingPartner.Visible = true;
                gvTradingPartner.DataSource = dtTradingPartner;
                gvTradingPartner.DataBind();
                lblNoRecord.Visible = false;
                ViewState["tpList"] = dtTradingPartner;
            }
            else
            {
                gvTradingPartner.Visible = false;
                gvTradingPartner.DataSource = null;
                lblNoRecord.Visible = true;
            }
        }
        catch (Exception ex)
        {
            _objMasterClass.WriteLogToFile(ex);
        }
    }

    //TODO: Delete trading partner
    private void DeleteTradingPartner(string tpId, string tpName)
    {

        string customMsg = string.Empty;
        string sqlQuery = @"DELETE FROM EDI00100 WHERE Tp_Id = @Tp_Id";

        SqlCommand objSqlCmd = new SqlCommand();

        objSqlCmd.CommandText = sqlQuery;
        objSqlCmd.CommandType = CommandType.Text;
        objSqlCmd.Parameters.Add("@Tp_Id", tpId.Trim());

        try
        {
            if (Vit.UpdateDB(objSqlCmd))
            {
                customMsg = tpName + " deleted successfully!";
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "showmsg", "showSuccessModal(\"" + customMsg + "\"," + "\"" + true + "\");", true);

            }
            else
            {
                customMsg = "Something went wrong!";
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "showmsg", "showSuccessModal(\"" + customMsg + "\"," + "\"" + false + "\");", true);
            }
        }
        catch (Exception ex)
        {
            _objMasterClass.WriteLogToFile(ex);
        }
    }

    protected void SortGridView()
    {
        object o = ViewState["tpList"]; //assigned on BindGridview function

        try
        {
            if (o != null)
            {
                DataView dv = new DataView((DataTable)o);
                if (SortAscend)
                    dv.Sort = SortColumn;
                else
                    dv.Sort = SortColumn + " DESC";

                gvTradingPartner.DataSource = dv;
            }
            else
                gvTradingPartner.DataSource = null;

            gvTradingPartner.DataBind();
        }
        catch (Exception ex)
        {
            _objMasterClass.WriteLogToFile(ex);
        }
    }

    //TODO: custom sorting
    private void SortGridView(string sort)
    {
        try
        {
            string currentSortColumn = SortColumn;
            SortColumn = sort;
            if (currentSortColumn == SortColumn)
                SortAscend = !SortAscend;
            else
                SortAscend = true;

            SortGridView();
        }
        catch (Exception ex)
        {
            _objMasterClass.WriteLogToFile(ex);
        }
    }
    #endregion

    #region page control events
    protected void Page_Load(object sender, EventArgs e)
    {
        this.Form.Action = Request.RawUrl;

        if (!IsPostBack)
        {
            BindGridView();
        }

        headerTitle.InnerHtml = "FrontOffice - <a href='../Home.aspx' class='lnkhover'>Home</a> > <a href='frmTradingPartnerList.aspx' class='lnkhover'>EDI Trading Partner</a> > General";
        //lnkEDI.Attributes.Add("Style", "border-radius:5px;background-color:#0E469F;box-shadow:0 1px 2px 0 rgba(0, 0, 0, 0.7);font-weight:bold;font-size:13px;");
        //ulEDI.Attributes.Add("Style", "display:block;");
        //EDI.Attributes.Add("class", "arrow-up active");
        string returnURL = System.Configuration.ConfigurationSettings.AppSettings["tplist"];
        HttpContext.Current.Session["returnURL"] = returnURL;
    }

    protected void btnCreateTrdPartnr_Click(object sender, EventArgs e)
    {
        Response.Redirect("frmtradingpartners.aspx");
    }

    protected void gvTradingPartners_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        GridViewRow row = (GridViewRow)gvTradingPartner.Rows[e.RowIndex];

        if (row != null)
        {
            string tpId = row.Cells[0].Text;

            Label lblTpName = row.FindControl("lblTpName") as Label;
            string tpName = lblTpName.Text;

            DeleteTradingPartner(tpId, tpName);
        }

        BindGridView();
    }

    protected void gvTradingPartners_RowEditing(object sender, GridViewEditEventArgs e)
    {
        GridViewRow row = (GridViewRow)gvTradingPartner.Rows[e.NewEditIndex];

        if (row != null)
        {
            string tradingPartnerId = row.Cells[0].Text;
            Response.Redirect("frmtradingpartners.aspx?Tp=" + tradingPartnerId.Trim());
        }
    }

    protected void gvTradingPartners_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gvTradingPartner.PageIndex = e.NewPageIndex;
        BindGridView();
    }

    protected void gvTradingPartners_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
    {
        gvTradingPartner.EditIndex = -1;
        BindGridView();
    }

    protected void gvTradingPartners_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.Header)
        {
            foreach (TableCell objTableCell in e.Row.Cells)
            {
                if (objTableCell.HasControls())
                {
                    LinkButton objLnkBtn = (LinkButton)objTableCell.Controls[0];
                    if (objLnkBtn != null)
                    {
                        Image icon = new Image();
                        icon.ImageUrl = (SortAscend) ? "~/images/sort-asc.png" : "~/Images/sort-desc.png";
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
    }

    protected void gvTradingPartners_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            //Find the Label control.
            Label lblTpName = (e.Row.FindControl("lblTpName") as Label);

            //ImageButton imgBtnDelete = (e.Row.FindControl("imgBtnDelete") as ImageButton);

            //imgBtnDelete.OnClientClick = "return confirm('Are you sure you want to delete Trading partner: " + lblTpName.Text.Trim() + " ?')";
        }
    }

    protected void gvTradingPartners_Sorting(object sender, GridViewSortEventArgs e)
    {
        SortGridView(e.SortExpression);
    }
    #endregion
}
