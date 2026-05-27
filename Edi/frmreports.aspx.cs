using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


public partial class Edi_frmreports : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        headerTitle.InnerHtml = "FrontOffice - <a href='../Home.aspx' class='lnkhover'>Home</a> > <a href='frmdocumentcleanup.aspx' class='lnkhover'>EDI- Document Manager</a> > Custom Reports";
        //lnkEDI.Attributes.Add("Style", "border-radius:5px;background-color:#0E469F;box-shadow:0 1px 2px 0 rgba(0, 0, 0, 0.7);font-weight:bold;font-size:13px;");
        //ulEDI.Attributes.Add("Style", "display:block;");
        //EDI.Attributes.Add("class", "arrow-up active");
        string returnURL = System.Configuration.ConfigurationSettings.AppSettings["customreports"];
        HttpContext.Current.Session["returnURL"] = returnURL;
    }
}

