using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Configuration;
using System.Collections;
using System.ComponentModel;
using System.Web;
using System.Web.SessionState;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.IO;
using System.Text;
using FrontOffice.Components;
using FrontOffice;
using CrystalDecisions.Shared;
using CrystalDecisions.CrystalReports.Engine;


namespace FrontOffice.Edi
{
    public partial class frminvoice810report : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            PrintOutbound810();
        }

        private void PrintOutbound810()
        {
            ReportDocument outbound810Report = new ReportDocument();

            string reportPath = Server.MapPath("Outbound810Rept.rpt");
            outbound810Report.Load(reportPath);

            Invoice810 ds810 = new Invoice810();
            String connStr = ConfigurationManager.ConnectionStrings["RMIConnectionString"].ConnectionString;

            SqlDataAdapter da1 = new SqlDataAdapter("select * from EDI10800", connStr);
            SqlDataAdapter da2 = new SqlDataAdapter("select * from EDI10810", connStr);

            da1.Fill(ds810.EDI10800);
            da2.Fill(ds810.EDI10810);

            MemoryStream oStream = null;
            try
            {
                outbound810Report.SetDataSource(ds810);

                oStream = (MemoryStream)outbound810Report.ExportToStream(
                    CrystalDecisions.Shared.ExportFormatType.PortableDocFormat);
            }
            catch (Exception e)
            {

            }
            finally
            {
                Response.Clear();
                Response.Buffer = true;
                Response.ContentType = "application/pdf";
                if (oStream != null)
                    Response.BinaryWrite(oStream.ToArray());
                Response.End();
            }
        }
    }
}