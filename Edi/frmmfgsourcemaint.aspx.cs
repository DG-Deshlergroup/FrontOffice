using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.IO;
using FrontOffice.Components;

namespace FrontOffice.Edi
{
    public partial class frmmfgsourcemaint : System.Web.UI.Page
    {
        MasterClass ObjMasterClass = new MasterClass();

        protected System.Data.SqlClient.SqlConnection conn;
        SqlCommandBuilder cmdBuilder;                               // sam

        private DataSet ds;                                         // sam    

        protected void Page_Load(object sender, EventArgs e)
        {
            this.Form.Action = Request.RawUrl;

            if (!IsPostBack)        // first time is false.
            {
                ddlTpId.DataSource = Vit.getArrayList("SELECT Tp_Id FROM EDI00100", "-Select One-");
                ddlTpId.DataBind();

                this.lkpAsnSupplier.LkSql = "Select * from EDI80005";

            }
            else
                CheckIfKeyChanged();

            headerTitle.InnerHtml = "FrontOffice - <a href='../Home.aspx' class='lnkhover'>Home</a> > <a href='frmasnmaintenance.aspx' class='lnkhover'>EDI- ASN Maintenance</a> > MFG Source Maintenance";
            //lnkEDI.Attributes.Add("Style", "border-radius:5px;background-color:#0E469F;box-shadow:0 1px 2px 0 rgba(0, 0, 0, 0.7);font-weight:bold;font-size:13px;");
            //ulEDI.Attributes.Add("Style", "display:block;");
            //EDI.Attributes.Add("class", "arrow-up active");
            string returnURL = System.Configuration.ConfigurationSettings.AppSettings["tpsources"];
            HttpContext.Current.Session["returnURL"] = returnURL;
        }





        //**************************************************************************************************


        protected void btnSave_Click(object sender, ImageClickEventArgs e)
        {
            if (Page.IsValid)
            {
                UpdateRecord();
                ClearForm();
            }
        }


        private void UpdateRecord()
        {

            string supl = txtAsnSupl.Text.Trim();
            string msrc = txtMfgSrc.Text.Trim();
            string divc = txtDivCd.Text.Trim();
            string comcd = txtCommCd.Text.Trim();
            string tpid = ddlTpId.SelectedItem.Text.Trim();

            try
            {
                string scalar = Vit.GetScalar(@"SELECT * FROM EDI80005 WHERE (Asn_Supplier = '" + supl + "' AND Mfg_Source = '" + msrc + "')");
                string sql = string.Empty;

                if (scalar == null)
                {
                    sql = string.Format("INSERT INTO EDI80005 " + "(Asn_Supplier, Mfg_Source, Division_Code, Comm_Code, Tp_Id) " +
                               "VALUES " + "('{0}', '{1}', '{2}', '{3}', '{4}')", supl, msrc, divc, comcd, tpid);
                }
                else
                {
                    sql = string.Format("UPDATE EDI80005 SET " + "Division_Code = '{0}', Comm_Code = '{1}', Tp_Id = '{2}' WHERE (Asn_Supplier = '{3}' AND Mfg_Source = '{4}')",
                                divc, comcd, tpid, supl, msrc);
                }

                Vit.UpdateDB(sql);
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }


            //try
            //{
            //    string sup = txtAsnSupl.Text.Trim();
            //    string src = txtMfgSrc.Text.Trim();

            //    ds = new DataSet();                             // instantiate new dataset
            //    DataTable dtTbl = new DataTable("EDI80005");    // create new datatable EDI80005
            //    ds.Tables.Add(dtTbl);                           // add datatable to dataset

            //    SqlDataAdapter da1 = new SqlDataAdapter("SELECT * FROM EDI80005" + " WHERE Asn_Supplier = '" + sup + "' AND Mfg_Source = '" + src + "'", conn);
            //    cmdBuilder = new SqlCommandBuilder(da1);
            //    da1.Fill(ds, "EDI80005");

            //    DataRow dr;
            //    if (ds.Tables["EDI80005"].Rows.Count > 0)
            //        dr = ds.Tables["EDI80005"].Rows[0];
            //    else
            //    {
            //        dr = ds.Tables["EDI80005"].NewRow();
            //        ds.Tables["EDI80005"].Rows.Add(dr);
            //    }

            //    dr["Asn_Supplier"]  = sup;
            //    dr["Mfg_Source"]    = src;
            //    dr["Division_Code"] = txtDivCd.Text.Trim();
            //    dr["Comm_Code"]     = txtCommCd.Text.Trim();
            //    dr["Tp_Id"]         = ddlTpId.SelectedValue;

            //    da1.Update(ds, "EDI80005");

            //}
            //catch (Exception e)
            //{
            //    string m = e.Message;

            //}

        }


        protected void btnClear_Click(object sender, ImageClickEventArgs e)
        {
            ClearForm();
        }

        protected void btnDelete_Click(object sender, ImageClickEventArgs e)
        {
            string asu = txtAsnSupl.Text.Trim();
            string mfs = txtMfgSrc.Text.Trim();

            if (asu.Length > 0 && mfs.Length > 0)
            {
                Vit.UpdateDB("DELETE FROM EDI80005 WHERE (Asn_Supplier = '" + asu + "' AND Mfg_Source = '" + mfs + "')");
                ClearForm();
                SetFocus(txtAsnSupl);
            }
        }


        private void ClearForm()
        {
            txtAsnSupl.Text = "";
            txtMfgSrc.Text = "";
            txtDivCd.Text = "";
            txtCommCd.Text = "";
            ddlTpId.ClearSelection();
        }

        private void ClearSubFields()
        {
            txtDivCd.Text = "";
            txtCommCd.Text = "";
            ddlTpId.ClearSelection();
        }

        private void CheckIfKeyChanged()
        {
            string spl = "", src = "", tp = "";

            if (txtAsnSupl.Text.Length > 0 && txtMfgSrc.Text.Length > 0)
            {
                if (lkpAsnSupplier.ReturnRow != null && lkpAsnSupplier.ReturnRow.Count > 3)
                {
                    spl = lkpAsnSupplier.ReturnRow[1].ToString().Trim();
                    src = lkpAsnSupplier.ReturnRow[2].ToString().Trim();    // ReturnRow[2] = Mfg_Source
                    tp = lkpAsnSupplier.ReturnRow[5].ToString().Trim();

                    if (src != txtMfgSrc.Text)
                    {
                        txtAsnSupl.Text = spl;
                        if (tp == "HONDA")
                            txtMfgSrc.Text = src.Substring(0, 4) + "   " + src.Substring(5);
                        else
                            txtMfgSrc.Text = src;

                        BindSuplData();
                    }
                }
                else
                    //netwin code
                    if (lkpAsnSupplier.ReturnRow == null && array_store.Value != "")
                    {
                        string[] ar = array_store.Value.Split('|');
                        if (ar.Length > 3)
                        {
                            spl = ar[0].ToString().Trim();
                            src = ar[1].ToString().Trim();    // ReturnRow[2] = Mfg_Source
                            tp = ar[4].ToString().Trim();

                            if (src != txtMfgSrc.Text)
                            {
                                txtAsnSupl.Text = spl;
                                if (tp == "HONDA")
                                    txtMfgSrc.Text = src.Substring(0, 4) + "   " + src.Substring(5);
                                else
                                    txtMfgSrc.Text = src;

                                BindSuplData();
                            }
                        }
                    }
            }
        }

        protected void txtAsnSupl_TextChanged(object sender, EventArgs e)
        {
            string asu = txtAsnSupl.Text;
            string mfs = "";
            string tp = "";

            ClearForm();
            txtAsnSupl.Text = asu;

            if (lkpAsnSupplier.ReturnRow != null && lkpAsnSupplier.ReturnRow.Count > 3)
            {
                mfs = lkpAsnSupplier.ReturnRow[2].ToString().Trim();    // ReturnRow[1] = Asn_Supplier
                tp = lkpAsnSupplier.ReturnRow[5].ToString().Trim();

                if (mfs.Length > 0)                                     // ReturnRow[2] = Mfg_Source
                {
                    if (tp == "HONDA")
                        txtMfgSrc.Text = mfs.Substring(0, 4) + "   " + mfs.Substring(5);
                    else
                        txtMfgSrc.Text = mfs;

                    BindSuplData();
                    txtAsnSupl.Focus();
                }
            }
            else
                //netwin code
                if (lkpAsnSupplier.ReturnRow == null && array_store.Value != "")
                {
                    string[] ar = array_store.Value.Split('|');
                    if (ar.Length > 3)
                    {
                        mfs = ar[1].ToString().Trim();    // ReturnRow[1] = Asn_Supplier
                        tp = ar[4].ToString().Trim();

                        if (mfs.Length > 0)                                     // ReturnRow[2] = Mfg_Source
                        {
                            if (tp == "HONDA")
                                txtMfgSrc.Text = mfs.Substring(0, 4) + "   " + mfs.Substring(5);
                            else
                                txtMfgSrc.Text = mfs;

                            BindSuplData();
                            txtAsnSupl.Focus();
                        }
                    }
                }
                else
                    txtMfgSrc.Focus();
        }

        protected void txtMfgSrc_TextChanged(object sender, EventArgs e)
        {
            if (txtAsnSupl.Text != "" && txtMfgSrc.Text != "")
                BindSuplData();
        }


        private void BindSuplData()
        {
            try
            {
                string sql = "select * from EDI80005 " + " where Asn_Supplier = '" + txtAsnSupl.Text + "' AND Mfg_Source = '" + txtMfgSrc.Text + "'";
                DataTable dt = Vit.getTable(sql);

                if (dt.Rows.Count > 0)
                    SetForm(dt.Rows[0]);
                else
                {
                    ClearSubFields();
                    txtDivCd.Focus();
                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        private void SetForm(DataRow dr)
        {
            ClearSubFields();

            txtDivCd.Text = Vit.GetFieldValue(dr, "Division_Code");
            txtCommCd.Text = Vit.GetFieldValue(dr, "Comm_Code");

            SelectDropDown(ddlTpId, Vit.GetFieldValue(dr, "Tp_Id"));
        }

        private bool SelectDropDown(DropDownList ddl, string val)
        {
            ddl.ClearSelection();
            foreach (ListItem li in ddl.Items)
            {
                if (li.Text.Trim() == val)
                {
                    li.Selected = true;
                    return true;
                }
            }
            return false;
        }
    }
}