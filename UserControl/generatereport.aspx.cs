using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.IO;
using System.Globalization;
using FrontOffice.Edi.Components;
using CrystalDecisions.ReportSource;
using CrystalDecisions.CrystalReports.Engine;

namespace FrontOffice.UserControl
{
    public partial class generatereport : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.QueryString.Count > 0)
            {
                FrontOfficeGenerateReport objGenerateReport = new FrontOfficeGenerateReport();

                string GetQueryString = Request.QueryString[0];
                string[] ArrayQueryString = GetQueryString.Split(':');
                string tradingPartnerId = ArrayQueryString[0];
                string transactionSetNumber = ArrayQueryString[1];

                objGenerateReport.GenerateReport(tradingPartnerId, transactionSetNumber);
            }
        }
    }
}