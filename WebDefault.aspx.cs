using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Text;
using System.IO;
using FrontOffice.Components;
using FrontOffice.Edi.Components;
using ErrorLogHandling;

public partial class WebDefault : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (HttpContext.Current.Session["ActiveMenuId"] != null)
        {
            //if (HttpContext.Current.Session["ActiveMenuId"].ToString().ToUpper() == "EDI")
            //{
            //    lnkEDI.Attributes.Add("Style", "border-radius:5px;background-color:#0E469F;box-shadow:0 1px 2px 0 rgba(0, 0, 0, 0.7);font-weight:bold;font-size:13px;");
            //    ulEDI.Attributes.Add("Style", "display:block;");
            //    EDI.Attributes.Add("class", "arrow-up active");
            //}
            //else if (HttpContext.Current.Session["ActiveMenuId"].ToString().ToUpper() == "VR")
            //{
            //    lnkEDIVR.Attributes.Add("Style", "border-radius:5px;background-color:#0E469F;box-shadow:0 1px 2px 0 rgba(0, 0, 0, 0.7);font-weight:bold;font-size:13px;");
            //    ulEDIVR.Attributes.Add("Style", "display:block;");
            //    VR.Attributes.Add("class", "arrow-up active");
            //}
           
        }
    }
    #region To set the section part expanded when traversed from one section dropdown control to another
    [System.Web.Services.WebMethod]
    public static void setActiveMenu(string id)
    {
        HttpContext.Current.Session["ActiveMenuId"] = id;
    }
    #endregion

    #region GetSetPasswords from table EDI41000
    /// <summary>
    ///Added by Vishal(26-02-2018) for displaying the passwords
    ///To display the existing passwords in respective textboxes from database table(EDI41000)
    /// </summary>
    /// <returns></returns>
    [System.Web.Services.WebMethod]
    public static FrontOffice.UserControl.Setpasswords GetSetPasswords()
    {
        MasterClass ObjMasterClass = new MasterClass();
        FrontOffice.UserControl.Setpasswords objSetpasswords = new FrontOffice.UserControl.Setpasswords();

        try
        {
            DataTable dt = FrontOffice.UserControl.Setpasswords.GetSetPwdsEDI41000();
            if (dt != null && dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                objSetpasswords.Setup_DB_Save = Vit.GetFieldValue(dr, "Setup_DB_Save");
                objSetpasswords.Processing_Inbound = Vit.GetFieldValue(dr, "Processing_Inbound");
                objSetpasswords.Processing_Outbound = Vit.GetFieldValue(dr, "Processing_Outbound");
                objSetpasswords.DocMgr_Purge_Process = Vit.GetFieldValue(dr, "DocMgr_Purge_Process");
                objSetpasswords.Comm_Save = Vit.GetFieldValue(dr, "Comm_Save");
                objSetpasswords.Extra = Vit.GetFieldValue(dr, "Extra");
            }
            return objSetpasswords;
        }
        catch (Exception ex)
        {
            ObjMasterClass.WriteLogToFile(ex);
            return objSetpasswords;
        }
    }
    #endregion

    #region Validate Admin password
    /// <summary>
    /// This method will validate the admin password entered by the user
    /// </summary>
    /// <returns></returns>
    [System.Web.Services.WebMethod]
    public static bool ValidateAdminPassword(string ViewPwdVal)
    {
        string CheckPassword = "AdminP@ssw0rd1";
        if (ViewPwdVal.Trim().Equals(CheckPassword.Trim()))
            return true;
        else
            return false;
    }
    #endregion

    #region Keep the session alive on the InManual.aspx page
    [System.Web.Services.WebMethod]
    ///Call this function to keep session alive just one minute before SessionTimeOut
    public static void SessionAlive()
    {
        HttpContext.Current.Session.Timeout = 20;
    }
    #endregion

    #region Get the list of Transaction set on hover of FileSize column of datagrid on the InManual.aspx page
    /// <summary>
    /// Get the list of Transaction set on hover of FileSize column of datagrid
    /// </summary>
    /// <param name="fileId"></param>
    /// <returns></returns>
    [System.Web.Services.WebMethod]
    public static string GetTransactioSetList(string fileId)
    {
        return FrontOfficeTransactionSetList.GetTransactioSetList(fileId);
    }
    #endregion

    #region Set session to use on the Lookup Page
    /// <summary>
    /// To set the session for the sql query & control id for lookup page
    /// </summary>
    /// <param name="sqlQuery"></param>
    /// <param name="controlId"></param>
    [System.Web.Services.WebMethod]
    public static void SetSessionForLookUp(string sqlQuery, string controlId)
    {
        HttpContext.Current.Session["lookUpSql"] = sqlQuery;
        HttpContext.Current.Session["lookupcntID"] = controlId;
    }
    #endregion

    #region Get ErrorLog count
    /// <summary>
    /// To get the count of exception(error) occurred in the application.
    /// </summary>
    /// <returns></returns>
    [System.Web.Services.WebMethod]
    public static string GetErrorCount()
    {
        string errorCount = string.Empty;
        ErrorLogHandling.ErrorHandler.ErrorPages.ErrorLog _objErrorLog = new ErrorLogHandling.ErrorHandler.ErrorPages.ErrorLog();
        string appPath = AppDomain.CurrentDomain.BaseDirectory;

        appPath = appPath + @"\ErrorHandler";

        if (!Directory.Exists(appPath))
            errorCount = "(0)";
        else
            appPath = appPath + @"\ErrorLog.xml";

        if (!File.Exists(appPath))
            errorCount = "(0)";
        else
        {
            errorCount = "(" + Convert.ToString(_objErrorLog.GetErrorCount(appPath)) + ")";
        }
        return errorCount;
    }
    #endregion

    #region return redirect url
    [System.Web.Services.WebMethod]
    public static string getReturnUrl(string key)
    {
        try
        {
            string returnURL = System.Configuration.ConfigurationSettings.AppSettings[key];
            HttpContext.Current.Session["returnURL"] = returnURL;
            if (key.ToUpper() == "HOME" || key.ToUpper() == "ERRORLOG")
            {
                HttpContext.Current.Session["ActiveMenuId"] = "NA";
            }
            HttpContext.Current.Session["ActiveSubMenu"] = key;
            return returnURL;
        }
        catch (Exception ex)
        {
            return "";
        }

    }
    #endregion
}
