using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using FrontOffice.Edi;
using CrystalDecisions.Shared;
using CrystalDecisions.CrystalReports.Engine;
using System.IO;

public partial class Edi_frmreleasedifference : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        PrintRelDiff();
    }

    private void PrintRelDiff()
    {
        ReportDocument relDiffRpt = new ReportDocument();

        string reportPath = Server.MapPath("ReleaseDiff.rpt");
        relDiffRpt.Load(reportPath);
        RelDiff dsRd = new RelDiff();
        String conn = ConfigurationManager.ConnectionStrings["RMIConnectionString"].ConnectionString;

        SqlDataAdapter da = new SqlDataAdapter("select * from EDI40056", conn);
        da.Fill(dsRd.EDI40056);
        relDiffRpt.SetDataSource(dsRd);

        MemoryStream oStream = (MemoryStream)relDiffRpt.ExportToStream(
            CrystalDecisions.Shared.ExportFormatType.PortableDocFormat);

        Response.Clear();
        Response.Buffer = true;
        Response.ContentType = "application/pdf";
        Response.BinaryWrite(oStream.ToArray());
        Response.End();
    }
}
