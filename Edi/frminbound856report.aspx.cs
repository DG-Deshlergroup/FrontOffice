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
using CrystalDecisions.Shared;
using CrystalDecisions.CrystalReports.Engine;
using System.IO;

public partial class Edi_frminbound856report : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        LoadReport();
    }

    private void LoadReport()
    {
        string sqlHdr = @"SELECT EDI40020.*, IV00101.ITMGEDSC FROM EDI40020 LEFT OUTER JOIN
                      IV00101 ON EDI40020.Cust_Part_Num = IV00101.ITEMNMBR WHERE (ISNULL(EDI40020.{0}, 'N') <> 'Y')";
        string sqlDtl = @"SELECT EDI40025.*, ISNULL(EDI40029.Cust_Heat_Num, '') AS Cust_Heat_Num FROM EDI40025 LEFT OUTER JOIN
                      EDI40029 ON EDI40025.Mill_Heat_Num = EDI40029.Mill_Heat_Num INNER JOIN
                      EDI40020 ON EDI40025.Vendor_Order = EDI40020.Vendor_Order AND EDI40025.BOL_Num = EDI40020.BOL_Num AND 
                      EDI40025.Cust_Part_Num = EDI40020.Cust_Part_Num WHERE (ISNULL(EDI40020.{0}, 'N') <> 'Y')
                      ORDER BY EDI40025.Vendor_Order, EDI40025.BOL_Num, EDI40025.Cust_Part_Num, EDI40025.Bundle_Serial_Num, EDI40025.Mill_Heat_Num";

        string pname;
        ReportDocument rpt856 = new ReportDocument();
        if (Request.QueryString.ToString() == "S")
        {
            rpt856.Load(Server.MapPath("Inbound856Receiving.rpt"));
            pname = "Print_Steel_Rcv";
        }
        else
        {
            rpt856.Load(Server.MapPath("Inbound856.rpt"));
            pname = "Print_In_856";
        }

        Inbound856 ds856 = new Inbound856();
        String conn = ConfigurationManager.ConnectionStrings["RMIConnectionString"].ConnectionString;

        SqlDataAdapter da1 = new SqlDataAdapter(string.Format(sqlHdr, pname), conn);
        SqlDataAdapter da2 = new SqlDataAdapter(string.Format(sqlDtl, pname), conn);

        da1.Fill(ds856.EDI40020);
        da2.Fill(ds856.EDI40025);

        if (Request.QueryString.ToString() == "S")
        {
            ArrayList al = new ArrayList();
            Inbound856.EDI40025Row prev = null;
            foreach (Inbound856.EDI40025Row dr in ds856.EDI40025.Rows)
            {
                if (prev == null ||
                    prev.Vendor_Order.Trim() != dr.Vendor_Order.Trim() ||
                    prev.BOL_Num.Trim() != dr.BOL_Num.Trim() ||
                    prev.Cust_Part_Num.Trim() != dr.Cust_Part_Num.Trim())
                    al.Clear();

                if (al.Contains(dr.Cust_Heat_Num.Trim()))
                    dr.Cust_Heat_Num = "";
                else
                    al.Add(dr.Cust_Heat_Num.Trim());
                prev = dr;
            }
        }

        rpt856.SetDataSource(ds856);

        FrontOffice.Components.Vit.UpdateDB(string.Format("UPDATE EDI40020 SET {0} = 'Y'", pname));

        MemoryStream oStream = (MemoryStream)rpt856.ExportToStream(
            CrystalDecisions.Shared.ExportFormatType.PortableDocFormat);

        Response.Clear();
        Response.Buffer = true;
        Response.ContentType = "application/pdf";
        Response.BinaryWrite(oStream.ToArray());
        Response.End();
    }
}