using System;
using System.Xml;
using System.Xml.Schema;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.IO;
using FrontOffice.Components;
using FrontOffice.Edi.Components;
using FrontOffice.Edi.Reports;
using System.Net;

namespace FrontOffice.Edi
{

    public partial class frmcustheatnumreport : System.Web.UI.Page
    {
        protected string schemaNS = "http://www.w3.org/2001/XMLSchema";
        
        protected bool printView = false;
        protected DataTable heatNumTable;


        protected void Page_Load(object sender, EventArgs e)
        {
            this.Form.Action = Request.RawUrl;

            if (!IsPostBack)
            {
                SetFocus("FromHeat");
                BindHeatNumbers();
            }
            string returnURL = System.Configuration.ConfigurationSettings.AppSettings["custheatreport"];
            HttpContext.Current.Session["returnURL"] = returnURL;
        }

//************************************************************************************************

        private void BindHeatNumbers()
        {
            string SQL1 = @"SELECT Cust_Heat_Num FROM EDI40029";
            FromHeat.DataSource = Vit.getArrayList(SQL1, "-Select One-");
            FromHeat.DataBind();

            string SQL2 = @"SELECT Cust_Heat_Num FROM EDI40029";
            ToHeat.DataSource = Vit.getArrayList(SQL2, "-Select One-");
            ToHeat.DataBind();

        }

        protected void FromHeat_SelectedIndexChanged(object sender, System.EventArgs e)
        {
            if (ToHeat.SelectedIndex > 0)
            {
                if (FromHeat.SelectedIndex <= ToHeat.SelectedIndex)
                    CreateReport();
            }
            else
                SetFocus("ToHeat");
        }

        private void SetFocus(string field)
        {
            if (!IsStartupScriptRegistered("Focus"))
                RegisterStartupScript("Focus", Vit.SetFocusSelect(field));
        }
                
        protected void ToHeat_SelectedIndexChanged(object sender, EventArgs e)
        {
            int fromIndex = FromHeat.SelectedIndex;
            int toIndex = ToHeat.SelectedIndex;

            if (toIndex >= fromIndex)
                CreateReport();
        }

//************************************* CREATE REPORT **********************************************

        private void CreateReport()
        {
            //if (Page.IsValid)
            //{               
                
                string fheat = FromHeat.SelectedItem.Text.Trim();
                string theat = ToHeat.SelectedItem.Text.Trim();

              //  string sql = "SELECT PDC.PONO,PDC.Customer,Customer.Zone From (PDC INNER JOIN Customer ON PDC.Customer=Customer.Customer)";
            
              //  string sql = "SELECT * FROM EDI40029 WHERE Cust_Heat_Num >= '" + fheat + "' and Cust_Heat_Num <= '" + theat + "'";

                string sql = "SELECT DISTINCT EDI40029.Cust_Heat_Num, EDI40029.Mill_Heat_Num, EDI40029.Mill_Heat_Date, EDI40026.Cust_Part_Num FROM (EDI40029 LEFT OUTER JOIN EDI40026 ON EDI40029.Mill_Heat_Num = EDI40026.Mill_Heat_Num) WHERE EDI40029.Cust_Heat_Num >= '" + fheat + "' and EDI40029.Cust_Heat_Num <= '" + theat + "'";
            

                heatNumTable = Vit.GetDataRecords(sql);

                ViewState["DataTable"] = heatNumTable;

                GridView1.DataSource = heatNumTable;           // Vit.GetDataRecords(sql);
                GridView1.DataBind();

           // }

        }


        protected void LinkButtonBack_Click(object sender, EventArgs e)
        {
            Response.Redirect("frminquiries.aspx");          //  ("DocumentCleanup.aspx");
        }

        protected void LinkButtonPrintView_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
                return;

            printView = true;

            CreateReport();
            lblRptHdr.CssClass = "report-header-print";

            lblFromHeat.Visible = false;
            lblToHeat.Visible = false;

            lblFromHdr.Visible = true;
            lblToHdr.Visible = true;
            
            lblFromHeatPrint.Visible = true;
            lblFromHeatPrint.Text = FromHeat.SelectedItem.Text.Trim();
            FromHeat.Visible = false;
                        
            lblToHeatPrint.Visible = true;
            lblToHeatPrint.Text = ToHeat.SelectedItem.Text.Trim();
            ToHeat.Visible = false;

            LinkButtonPrintView.Visible = false;
            LinkButtonBack.Visible = false;

            Table2.Style.Clear();
            PanelPrint.Visible = true;
        }


        protected void GridView1_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            GridView1.DataSource = (DataTable)(ViewState["DataTable"]);

            GridView1.PageIndex = e.NewPageIndex;

            GridView1.DataBind();
        }
}

}