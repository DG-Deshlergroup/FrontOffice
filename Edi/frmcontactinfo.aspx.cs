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
    public partial class frmcontactinfo : System.Web.UI.Page
    {
        MasterClass ObjMasterClass = new MasterClass();

        protected System.Data.SqlClient.SqlConnection cn;

        protected void Page_Load(object sender, System.EventArgs e)
        {
            this.Form.Action = Request.RawUrl;

            if (!this.IsPostBack)
            {
                BindTpId();

                string tp = Request.QueryString["Tp"];
                if (tp != null && tp.Trim() != "")
                {
                    for (int i = 0; i < TpId.Items.Count; i++)
                    {
                        if (TpId.Items[i].Value.Trim().Equals(tp.Trim()))
                            TpId.SelectedIndex = i;
                    }
                    if (TpId.SelectedItem != null)
                    {
                        PullData();
                    }
                }
            }
            
            headerTitle.InnerHtml = "FrontOffice - <a href='../Home.aspx' class='lnkhover'>Home</a> > <a href='frmTradingPartnerList.aspx' class='lnkhover'>EDI Trading Partner</a> > Contact Information";
            //lnkEDI.Attributes.Add("Style", "border-radius:5px;background-color:#0E469F;box-shadow:0 1px 2px 0 rgba(0, 0, 0, 0.7);font-weight:bold;font-size:13px;");
            //ulEDI.Attributes.Add("Style", "display:block;");
            //EDI.Attributes.Add("class", "arrow-up active");
            string returnURL = System.Configuration.ConfigurationSettings.AppSettings["contactinfo"];
            HttpContext.Current.Session["returnURL"] = returnURL;
        }

        private void BindTpId()
        {
            try
            {
                string SQL = "select Tp_Id from EDI00100";
                TpId.DataSource = Vit.getArrayList(SQL);
                TpId.DataBind();
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        #region Web Form Designer generated code
        override protected void OnInit(EventArgs e)
        {
            //this.banner.TOCClick += new FrontOffice.UserControls.Banner.TOCClickHandler(this.banner_TOCClick);
            //
            // CODEGEN: This call is required by the ASP.NET Web Form Designer.
            //
            InitializeComponent();
            this.cn.ConnectionString = System.Configuration.ConfigurationSettings.AppSettings["cn.ConnectionString"];
            base.OnInit(e);
        }

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.cn = new System.Data.SqlClient.SqlConnection();
            this.btnContactSave.Click += new System.Web.UI.ImageClickEventHandler(this.btnContactSave_Click);
            this.btnContactClear.Click += new System.Web.UI.ImageClickEventHandler(this.btnContactClear_Click);

        }
        #endregion

        private void btnContactClear_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            try
            {
                Vit.changeTextBoxes(tblMain, "Clear");
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        private void btnContactSave_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            string SQL = @"UPDATE EDI00100 SET Contact_Name = '" + txtContactName.Text.Trim() +
                @"', Contact_Phone = '" + txtContactPhone.Text.Trim() +
                @"', Contact_Ext = '" + txtContactExt.Text.Trim() +
                @"', Contact_Fax = '" + txtContactFax.Text.Trim() +
                @"', Contact_Cellular = '" + txtContactCellular.Text.Trim() +
                @"', Contact_Email ='" + txtContactEmail.Text.Trim() +
                @"', Contact_Alt_Name = '" + txtContactAltName.Text.Trim() +
                @"', Contact_Alt_Phone = '" + txtContactAltPhone.Text.Trim() +
                @"', Contact_Alt_Ext = '" + txtContactAltExt.Text.Trim() +
                @"', Contact_Alt_Fax = '" + txtContactAltFax.Text.Trim() +
                @"', Contact_Alt_Cellular = '" + txtContactAltCellular.Text.Trim() +
                @"', Contact_Alt_Email = '" + txtContactAltEmail.Text.Trim() +
                @"' WHERE (Tp_Id = '" + TpId.SelectedItem.Value.Trim() + "')";

            try
            {
                cn.Open();
                SqlCommand cm = new SqlCommand();
                cm.Connection = cn;
                cm.CommandText = SQL;
                cm.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
            finally
            {
                cn.Close();
            }
        }
        protected void TpId_SelectedIndexChanged(object sender, System.EventArgs e)
        {
            if (TpId.SelectedItem != null)
            {
                PullData();
            }
        }
        private void PullData()
        {
            Vit.changeTextBoxes(tblMain, "Clear");
            string SQL = @" SELECT Contact_Name, Contact_Phone, Contact_Ext, Contact_Fax, Contact_Cellular, Contact_Email," +
                @" Contact_Alt_Name, Contact_Alt_Phone, Contact_Alt_Ext, Contact_Alt_Fax, Contact_Alt_Cellular, Contact_Alt_Email" +
                @" FROM EDI00100 " +
                @" WHERE (Tp_Id = '" + TpId.SelectedItem.Value.Trim() + @"')";

            try
            {
                cn.Open();
                SqlCommand cm = new SqlCommand();
                cm.Connection = cn;
                cm.CommandText = SQL;
                SqlDataReader dr;
                dr = cm.ExecuteReader();
                while (dr.Read())
                {
                    if (!dr.IsDBNull(0))
                        txtContactName.Text = dr.GetString(0).Trim();
                    if (!dr.IsDBNull(1))
                        txtContactPhone.Text = dr.GetString(1).Trim();
                    if (!dr.IsDBNull(2))
                        txtContactExt.Text = dr.GetString(2).Trim();
                    if (!dr.IsDBNull(3))
                        txtContactFax.Text = dr.GetString(3).Trim();
                    if (!dr.IsDBNull(4))
                        txtContactCellular.Text = dr.GetString(4).Trim();
                    if (!dr.IsDBNull(5))
                        txtContactEmail.Text = dr.GetString(5).Trim();
                    if (!dr.IsDBNull(6))
                        txtContactAltName.Text = dr.GetString(6).Trim();
                    if (!dr.IsDBNull(7))
                        txtContactAltPhone.Text = dr.GetString(7).Trim();
                    if (!dr.IsDBNull(8))
                        txtContactAltExt.Text = dr.GetString(8).Trim();
                    if (!dr.IsDBNull(9))
                        txtContactAltFax.Text = dr.GetString(9).Trim();
                    if (!dr.IsDBNull(10))
                        txtContactAltCellular.Text = dr.GetString(10).Trim();
                    if (!dr.IsDBNull(11))
                        txtContactAltEmail.Text = dr.GetString(11).Trim();
                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
            finally
            {
                cn.Close();

            }
        }
    }
}