using System;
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
using FrontOffice.Components;


namespace FrontOffice.Edi
{
    /// <summary>
    /// Summary description for frmdocumentreports.
    /// </summary>

    public partial class frmdocumentreports : System.Web.UI.Page
    {
        protected void Page_Load(object sender, System.EventArgs e)
        {
            this.Form.Action = Request.RawUrl;
            Vit.AddTabAttributes(new Object[] { });

            if (!IsPostBack)
                BindFields();

            ShowHideTOC();
        }
        #region Table Of Contents
        public void banner_TOCClick(object sender, System.EventArgs e)
        {
            ShowHideTOC();
        }
        private void ShowHideTOC()
        {
            if (Session["TOC"] != null && ((string)Session["TOC"]).Equals("FALSE"))
                SetStyleTOC(false, "5px", "932px");
            else
                SetStyleTOC(true, "197px", "740px");
        }
        private void SetStyleTOC(bool hide, string left, string width)
        {
            nav.Visible = hide;
            tblMain.Style.Remove("LEFT");
            tblMain.Style.Add("LEFT", left);
            tblMain.Style.Remove("WIDTH");
            tblMain.Style.Add("WIDTH", width);
        }
        #endregion


        //***********************************************************************************

        private void BindFields()
        {
            string SQL1 = @"SELECT Tp_Id FROM EDI00100";
            TpId.DataSource = Vit.getArrayList(SQL1, "-Select One-");
            TpId.DataBind();

            string SQL2 = @"SELECT Trans_Set_Id FROM EDI00135";
            TransType.DataSource = Vit.getArrayList(SQL2, "-Select One-");
            TransType.DataBind();
        }

        //**********************************************************************************


        #region Web Form Designer generated code
        override protected void OnInit(EventArgs e)
        {
            this.banner.TOCClick += new FrontOffice.UserControls.Banner.TOCClickHandler(this.banner_TOCClick);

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
            this.btnProcess.Click += new System.Web.UI.ImageClickEventHandler(this.btnProcess_Click);
            this.btnClear.Click += new System.Web.UI.ImageClickEventHandler(this.btnClear_Click);
            this.btnBack.Click += new System.Web.UI.ImageClickEventHandler(this.btnBack_Click);

        }
        #endregion


        //********************************************************************************

        private void btnProcess_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            string ttp = TransType.SelectedItem.Text.Trim();
            //Response.Redirect("Reports/edi" + ttp + ".aspx?TpId=" + TpId.SelectedItem.Text.Trim());

            if (ttp == "830")
            {
                Response.Redirect("frmedireport.aspx");
            }
        }


        private void btnClear_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            TpId.ClearSelection();
            TransType.ClearSelection();
        }


        private void btnBack_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            Response.Redirect("frmdocumentmanager.aspx");
        }

        protected void TpId_SelectedIndexChanged(object sender, System.EventArgs e)
        {

        }
        //********************************************************************************
    }
}
