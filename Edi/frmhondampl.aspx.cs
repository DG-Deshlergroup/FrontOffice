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
    public partial class frmhondampl : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            PrintHondaMPL();
        }

        private void PrintHondaMPL()
        {
            ReportDocument hondaMplReport = new ReportDocument();

            string reportPath = Server.MapPath("HondaMPLRept.rpt");
            hondaMplReport.Load(reportPath);

            HondaMPL.HondaMPL dsMpl = new HondaMPL.HondaMPL();
            String connStr = ConfigurationManager.ConnectionStrings["RMIConnectionString"].ConnectionString;

            SqlDataAdapter da1 = new SqlDataAdapter("select * from EDI60050", connStr);
            SqlDataAdapter da2 = new SqlDataAdapter("select * from EDI60055", connStr);
            SqlDataAdapter da3 = new SqlDataAdapter("select * from EDI60060", connStr);
            SqlDataAdapter da4 = new SqlDataAdapter("select * from EDI60065", connStr);

            da1.Fill(dsMpl.EDI60050);
            da2.Fill(dsMpl.EDI60055);
            da3.Fill(dsMpl.EDI60060);
            da4.Fill(dsMpl.EDI60065);

            MemoryStream oStream = null;
            try
            {
                hondaMplReport.SetDataSource(dsMpl);
                //hondaMplReport.Subreports["MplCntrs"].SetDataSource(dsMpl);
                //hondaMplReport.Subreports["MplLotNumbers"].SetDataSource(dsMpl);

                hondaMplReport.OpenSubreport("MplCntrs").SetDataSource(dsMpl);
                hondaMplReport.OpenSubreport("MplLotNumbers").SetDataSource(dsMpl);

                oStream = (MemoryStream)hondaMplReport.ExportToStream(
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
