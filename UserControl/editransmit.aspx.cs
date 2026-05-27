 using System;
using System.IO;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Diagnostics;
using FrontOffice.Components;

namespace FrontOffice.UserControl
{

    public partial class UserControl_editransmit : System.Web.UI.Page
    {

        protected DataTable TableTpId
        {
            get
            {
                object o = ViewState["_TableTpId"];
                if (o != null)
                    return (DataTable)o;
                else
                    return null;
            }
            set { ViewState["_TableTpId"] = value; }
        }

        protected void Page_Load(object sender, System.EventArgs e)
        {
            
            this.Form.Action = Request.RawUrl;
            if (!IsPostBack)
            {
                if (Request.QueryString["msg"] != null)
                {
                    string displayMsg = "File Transmitted successfully.";
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Confirm", "showSuccessModal(\"" + displayMsg + "\"," + "\"" + true + "\");", true);
                }
                TableTpId = Vit.getTable(@"SELECT EDI00100.Tp_Id, EDI00100.Tp_Name, EDI60010.Connection_Type " +
                    @"FROM EDI00100 LEFT OUTER JOIN EDI60010 ON EDI00100.Tp_Id = EDI60010.Tp_Id");
                dgTpId.DataBind();
            }
        }

        #region Web Form Designer generated code
        override protected void OnInit(EventArgs e)
        {
            //
            // CODEGEN: This call is required by the ASP.NET Web Form Designer.
            //
            InitializeComponent();
            base.OnInit(e);
        }

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.dgTpId.ItemCommand += new System.Web.UI.WebControls.DataGridCommandEventHandler(this.dgTpId_ItemCommand);
            this.dgTpId.ItemDataBound += new System.Web.UI.WebControls.DataGridItemEventHandler(this.dgTpId_ItemDataBound);

        }
        #endregion

        private void dgTpId_ItemCommand(object source, System.Web.UI.WebControls.DataGridCommandEventArgs e)
        {
            string TpId = GetTpId(e.Item);
            string path = "EdiTransmitProcess.aspx?tp=" + TpId + "&m1=Transmitting";
          
            Response.Redirect("~/UserControl/ProgressIndicator.aspx?Page=" + path, false);
            
           

           
        }

        private void dgTpId_ItemDataBound(object sender, System.Web.UI.WebControls.DataGridItemEventArgs e)
        {
            DataGridItem item = e.Item;
            ListItemType type = (ListItemType)item.ItemType;

            if (type == ListItemType.Item || type == ListItemType.AlternatingItem)
            {
                ImageButton btnConnect = (ImageButton)item.Cells[2].FindControl("btnConnect");
                string ca = btnConnect.CommandArgument.Trim();

                if (ca.ToUpper() == "DIAL-UP")
                {
                    btnConnect.ImageUrl = "../images/btnModem.gif";
                    btnConnect.ToolTip = "Dial-Up";
                }
                else if (ca.ToUpper() == "ANX")
                {
                    btnConnect.ImageUrl = "../images/btnNetwork.gif";
                    btnConnect.ToolTip = "Anx";
                }
                else
                {
                    btnConnect.ImageUrl = "../images/btnNoConnection.gif";
                    btnConnect.ToolTip = "No Connection";
                    btnConnect.Enabled = false;
                }

                SetCount(item);
            }
        }
        private string GetTpId(DataGridItem item)
        {
            Label lblTpId = (Label)item.Cells[0].FindControl("lblTpId");
            return lblTpId.Text.Trim();
        }
        private void SetCount(DataGridItem item)
        {
            int count = 0;

            string TpId = GetTpId(item);
            if (TpId.Length > 0)
            {
                ImportExportFiles ieFiles = new ImportExportFiles(Server.MapPath(Request.ApplicationPath) + "\\EdiDocs");
                count = ieFiles.ExportCount(TpId);
            }

            Label lblStatus = (Label)item.Cells[1].FindControl("lblStatus");
            lblStatus.Text = (count > 0) ? count.ToString().Trim() : "";
        }

        protected void btnSetSession_Click(object sender, System.EventArgs e)
        {            
        }
    }
}