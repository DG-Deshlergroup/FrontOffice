using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Text.RegularExpressions;
using System.Configuration;

namespace ErrorLogHandling.ErrorHandler.ErrorPages
{
    #region Page functionality details description
    /// <summary>
    /// Summary description for errordetails.
    /// This page includes the functionality to dispaly the details of the particular error when clicked on any of the  
    /// displayed records from the errorlog page of the application.
    /// Once the user click on any of the record of displayed error list, its errorId is use to get the details and store it in the session
    /// The stored session value is then displayed on the page
    /// </summary>
    #endregion

    public partial class errordetails : System.Web.UI.Page
    {
        #region Member variable and global objects creation
        ErrorLog _objErrorLog = new ErrorLog();
        #endregion

        #region Page Control Events
        protected void Page_Load(object sender, EventArgs e)
        {
            this.Form.Action = Request.RawUrl;
            string applicationName = _objErrorLog.GetApplicationName();
            Page.Header.Title = applicationName + " " + "ErrorLogHandler";
            string returnURL = System.Configuration.ConfigurationSettings.AppSettings["errordetails"];
            HttpContext.Current.Session["returnURL"] = returnURL;
            if (Session["errorDetailsTable"] != null)
            {
                DataTable dt = (DataTable)Session["errorDetailsTable"];
                lblMessage.Text = Convert.ToString(dt.Rows[0]["Message"]);
                completeError.InnerHtml = Convert.ToString(dt.Rows[0]["Error"]);
            }
            Session.Remove("errorDetailsTable");
        }
        #endregion
    }
}
