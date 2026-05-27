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
using System.Text;

namespace FrontOffice.UserControl
{
    public partial class UserControl_frmedireceive : System.Web.UI.Page
    {
        protected ArrayList _tp = new ArrayList();
        protected ArrayList _count = new ArrayList();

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
            if (!IsPostBack)
            {
                if (Request.QueryString.Count > 0)
                {
                    string qs = Request.QueryString[0];
                    if (qs != null && qs.Trim().Length > 0)
                    {
                        _tp.AddRange(Request.QueryString.AllKeys[0].Trim().Split('|'));
                        _count.AddRange(qs.Trim().Split('|'));
                    }
                }

                TableTpId = Vit.getTable(@"SELECT EDI00100.Van_Netwrk_Id, EDI00100.Tp_Id, EDI00100.Tp_Name, EDI60010.Connection_Type FROM EDI00100 LEFT OUTER JOIN EDI60010 ON EDI00100.Tp_Id = EDI60010.Tp_Id ORDER BY EDI00100.Van_Netwrk_Id");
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
            this.dgTpId.ItemCommand += new System.Web.UI.WebControls.DataGridCommandEventHandler(this.DataGrid1_ItemCommand);
            this.dgTpId.ItemDataBound += new System.Web.UI.WebControls.DataGridItemEventHandler(this.dgTpId_ItemDataBound);

        }
        #endregion

        private void SetReturnUrlToConfigFile()
        {
            string domainName = HttpContext.Current.Request.Url.GetLeftPart(UriPartial.Authority);
            string appPath = HttpContext.Current.Request.ApplicationPath;

            string returnUrl = domainName + @"" + appPath;

            ConfigFile config = new ConfigFile(Server.MapPath(Request.ApplicationPath) + "\\Web.config");
            config.SetAppSetting("ReturnUrl", returnUrl);
        }

        private void DataGrid1_ItemCommand(object source, System.Web.UI.WebControls.DataGridCommandEventArgs e)
        {
            //SetReturnUrlToConfigFile();
            
            string TpId = GetTpId(e.Item);
            string path = "EdiReceiveProcess.aspx?tp=" + TpId + "&m1=Receiving";
            Response.Redirect("ProgressIndicator.aspx?Page=" + path);
        }

        //DataGridItem itemPrev = null;

        private void dgTpId_ItemDataBound(object sender, System.Web.UI.WebControls.DataGridItemEventArgs e)
        {
            DataGridItem item = e.Item;
            ListItemType type = (ListItemType)item.ItemType;

            if (type == ListItemType.Item || type == ListItemType.AlternatingItem)
            {
                //LinkButton btn = (LinkButton)item.FindControl("btnVanNetworkId");
                //if (itemPrev == null)
                //{
                //    itemPrev = e.Item;
                //    item.Cells[2].RowSpan++;
                //    item.Cells[2].BackColor = Color.FromName("#E4E6F3");
                //}
                //else
                //{
                //    LinkButton btnPrev = (LinkButton)itemPrev.FindControl("btnVanNetworkId");

                //    if (btnPrev != null &&
                //        btn != null &&
                //        btnPrev.Text.Trim().ToUpper() == btn.Text.Trim().ToUpper())
                //    {
                //        item.Cells.RemoveAt(2);
                //        itemPrev.Cells[2].RowSpan++;
                //    }
                //    else
                //    {
                //        itemPrev = e.Item;
                //        item.Cells[2].RowSpan++;
                //        item.Cells[2].BackColor = Color.FromName("#E4E6F3");
                //    }
                //}

                ImageButton btnConnect = (ImageButton)item.FindControl("btnConnect");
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
                    //btn.Enabled = false;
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
                count = ieFiles.ImportCount(TpId);
            }

            Label lblStatus = (Label)item.Cells[1].FindControl("lblStatus");
            lblStatus.Text = (count > 0) ? count.ToString().Trim() : "";

            int index = _tp.IndexOf(TpId);
            if (index >= 0 && lblStatus.Text.Trim().Length == 0)
                lblStatus.Text = (string)_count[index];
        }

        //***********************************************************************************************

        //protected void btnProcess_Click(object sender, ImageClickEventArgs e)
        //{
        //    StringBuilder sb = new StringBuilder();

        //    for (int i = 0; i < dgTpId.Items.Count; i++)
        //    {
        //        ListItemType itemType = dgTpId.Items[i].ItemType;
        //        if (itemType.Equals(ListItemType.Item) || itemType.Equals(ListItemType.AlternatingItem))
        //        {
        //            CheckBox cb = (CheckBox)dgTpId.Items[i].FindControl("cbSelect");
        //            if (cb.Checked)
        //            {
        //                string TpId = GetTpId(dgTpId.Items[i]);
        //                if (sb.Length > 0) sb.Append("|");
        //                sb.Append(TpId);                        // append all selected TP's to receive
        //            }
        //        }
        //    }

        //    if (sb.Length > 0)
        //    {
        //        string path = "EdiReceiveProcess.aspx?tp=" + sb.ToString() + "&m1=Receiving";
        //        Response.Redirect("ProgressIndicator.aspx?Page=" + path);
        //    }
        //}


        //protected void btnClear_Click(object sender, ImageClickEventArgs e)
        //{
        //    for (int i = 0; i < dgTpId.Items.Count; i++)
        //    {
        //        ListItemType itemType = dgTpId.Items[i].ItemType;
        //        if (itemType.Equals(ListItemType.Item) || itemType.Equals(ListItemType.AlternatingItem))
        //        {
        //            CheckBox cb = (CheckBox)dgTpId.Items[i].FindControl("cbSelect");
        //            cb.Checked = false;
        //        }
        //    }
        //}
    }
}