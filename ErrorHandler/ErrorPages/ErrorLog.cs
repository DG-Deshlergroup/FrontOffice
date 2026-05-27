using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using System.Data;
using System.Text.RegularExpressions;

namespace ErrorLogHandling.ErrorHandler.ErrorPages
{
    public class ErrorLog
    {
        public DataSet ConvertXmlToDataset(string appPath)
        {
            DataSet _objDataset = new DataSet();
            _objDataset.ReadXml(appPath);
            return _objDataset;
        }

        //TODO: To get the domain name
        public string GetApplicationName()
        {
            string appName = HttpContext.Current.Request.ApplicationPath;
            if (!string.IsNullOrEmpty(appName))
            {
                if (appName.Contains("/"))
                {
                    appName = appName.Replace("/", "");
                    appName = Regex.Replace(appName, @"[\d-]", string.Empty); //TODO:- To remove the integer if present
                }
            }
            return appName;
        }

        //TODO: Get the count of the errors list present in the .xml file
        public int GetErrorCount(string appPath)
        {
            DataSet dsError = ConvertXmlToDataset(appPath);
            int errorCount = ErrorCount(dsError);
            return errorCount;
        }

        private int ErrorCount(DataSet dsError)
        {
            int errorCount = 0;
            if (dsError.Tables.Contains("ErrorLog"))
            {
                DataTable errorLogDataTable = dsError.Tables["ErrorLog"];
                if (errorLogDataTable.Rows.Count > 0)
                {
                    errorCount = errorLogDataTable.Rows.Count;
                }
            }
            return errorCount;
        }
    }
}
