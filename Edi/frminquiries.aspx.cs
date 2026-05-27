using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using FrontOffice.Components;


public partial class Edi_frminquiries : System.Web.UI.Page
{
    protected DataTable source = new DataTable();
    protected void Page_Load(object sender, EventArgs e)
    {
        this.Form.Action = Request.RawUrl;
        if (!IsPostBack)
        {

            source = Vit.GetDataRecords("SELECT * FROM EDI60085");
            Reports.DataBind();
        }

        headerTitle.InnerHtml = "FrontOffice - <a href='../Home.aspx' class='lnkhover'>Home</a> > <a href='frmdocumentcleanup.aspx' class='lnkhover'>EDI- Document Manager</a> > Inquiries";
        //lnkEDI.Attributes.Add("Style", "border-radius:5px;background-color:#0E469F;box-shadow:0 1px 2px 0 rgba(0, 0, 0, 0.7);font-weight:bold;font-size:13px;");
        //ulEDI.Attributes.Add("Style", "display:block;");
        //EDI.Attributes.Add("class", "arrow-up active");
        string returnURL = System.Configuration.ConfigurationSettings.AppSettings["inquiries"];
        HttpContext.Current.Session["returnURL"] = returnURL;
    }

    protected void Reports_ItemDataBound(object sender, System.Web.UI.WebControls.RepeaterItemEventArgs e)
    {
        Label desc = (Label)e.Item.FindControl("ReportDesc");

        if (source.Rows.Count == 1)
            desc.CssClass = "tabwc-one";
        else if (e.Item.ItemIndex == 0)
            desc.CssClass = "tabwc-first";
        else if (e.Item.ItemIndex == source.Rows.Count - 1)
            desc.CssClass = "tabwc-last";
        desc.Attributes.Add("onmouseout", "javascript:this.style.color='midnightblue'");
        desc.Attributes.Add("onmouseover", "javascript:this.style.color='#E62018'");
    }
}
