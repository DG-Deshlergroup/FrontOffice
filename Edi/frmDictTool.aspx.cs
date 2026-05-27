using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using FrontOffice.Components;

namespace FrontOffice.Edi
{
    public partial class frmdicttool : System.Web.UI.Page
    {
        MasterClass ObjMasterClass = new MasterClass();
        protected void Page_Load(object sender, System.EventArgs e)
        {
            this.Form.Action = Request.RawUrl;

            headerTitle.InnerHtml = "FrontOffice - <a href='../Home.aspx' class='lnkhover'>Home</a> > <a href='frmdictmaint.aspx' class='lnkhover'>EDI- Dictionary Maintenance</a> > Dictionary Tools";
            //lnkEDI.Attributes.Add("Style", "border-radius:5px;background-color:#0E469F;box-shadow:0 1px 2px 0 rgba(0, 0, 0, 0.7);font-weight:bold;font-size:13px;");
            //ulEDI.Attributes.Add("Style", "display:block;");
            //EDI.Attributes.Add("class", "arrow-up active");
            string returnURL = System.Configuration.ConfigurationSettings.AppSettings["tools"];
            HttpContext.Current.Session["returnURL"] = returnURL;
        }
        #region Web Form Designer generated code
        override protected void OnInit(EventArgs e)
        {
            //    this.banner.TOCClick += new FrontOffice.UserControls.Banner.TOCClickHandler(this.banner_TOCClick);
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
            this.btnSave.Click += new System.Web.UI.ImageClickEventHandler(this.btnSave_Click);
            this.btnClear.Click += new System.Web.UI.ImageClickEventHandler(this.btnClear_Click);

        }
        #endregion

        protected void rblAction_SelectedIndexChanged(object sender, System.EventArgs e)
        {
            HideAll();
            switch (rblAction.SelectedItem.Value)
            {
                case "CV":
                    ShowVersion();
                    ShowToVersion();
                    break;
                case "CT":
                    ShowVersion();
                    ShowToVersion();
                    ShowTransSet();
                    ShowToTransSet();
                    break;
                case "DV":
                    ShowVersion();
                    break;
                case "DT":
                    ShowVersion();
                    ShowTransSet();
                    break;
            }
        }

        protected void VersionNo_SelectedIndexChanged(object sender, System.EventArgs e)
        {
            if (this.TransSetId.Visible)
            {
                if (VersionNo.SelectedIndex > 0)
                    BindTransSetId();
                else
                    TransSetId.Items.Clear();
            }
        }

        private void HideAll()
        {
            ShowHideField(lblVersionNo, VersionNo, rfvVersionNo, false);
            ShowHideField(lblToVersion, NewVersionNo, rfvToVersionNo, false);
            ShowHideField(lblTransSetId, TransSetId, rfvTransSetId, false);
            ShowHideField(lblToTransSetId, NewTransSetId, rfvToTransSetId, false);
            ClearAll();
        }

        private void ClearAll()
        {
            VersionNo.Items.Clear();
            TransSetId.Items.Clear();
            NewVersionNo.Text = "";
            NewTransSetId.Text = "";
        }

        private void ClearForm()
        {
            rblAction.ClearSelection();
            HideAll();
        }

        private void ShowVersion()
        {
            ShowHideField(lblVersionNo, VersionNo, rfvVersionNo, true);
            BindVersion();
        }

        private void ShowToVersion()
        {
            ShowHideField(lblToVersion, NewVersionNo, rfvToVersionNo, true);
        }

        private void ShowTransSet()
        {
            ShowHideField(lblTransSetId, TransSetId, rfvTransSetId, true);
        }

        private void ShowToTransSet()
        {
            ShowHideField(lblToTransSetId, NewTransSetId, rfvToTransSetId, true);
        }

        private void ShowHideField(Label l, Control c, RequiredFieldValidator r, bool b)
        {
            l.Visible = b;
            c.Visible = b;
            r.Enabled = b;
        }

        private void BindVersion()
        {
            try
            {
                string SQL = @"SELECT Version_No FROM EDI00130";
                VersionNo.DataSource = Vit.getArrayList(SQL, "-Select One-");
                VersionNo.DataBind();
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        private void BindTransSetId()
        {
            try
            {
                string SQL = @"SELECT Trans_Set_Id FROM EDI00130 WHERE Version_No = '" + VersionNo.SelectedItem.Text.Trim() + @"'";
                TransSetId.DataSource = Vit.getArrayList(SQL, "-Select One-");
                TransSetId.DataBind();
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        private void btnSave_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            if (!IsValid)
                return;
            try
            {
                switch (rblAction.SelectedItem.Value)
                {
                    case "CV":
                        if (VersionNo.SelectedItem.Text.Trim() != NewVersionNo.Text.Trim())
                        {
                            DeleteVersion(NewVersionNo.Text.Trim());
                            CopyVersion();
                            DeleteSegment(NewVersionNo.Text.Trim());
                            CopySegment();
                        }
                        ClearForm();
                        break;
                    case "CT":
                        if (VersionNo.SelectedItem.Text.Trim() != NewVersionNo.Text.Trim() || TransSetId.SelectedItem.Text.Trim() != NewTransSetId.Text.Trim())
                        {
                            DeleteTransSet(NewVersionNo.Text.Trim(), NewTransSetId.Text.Trim());
                            CopyTransSet();
                        }
                        if (VersionNo.SelectedItem.Text.Trim() != NewVersionNo.Text.Trim())
                        {
                            DeleteSegment(NewVersionNo.Text.Trim());
                            CopySegment();
                        }
                        ClearForm();
                        break;
                    case "DV":
                        DeleteVersion(VersionNo.SelectedItem.Text.Trim());
                        DeleteSegment(VersionNo.SelectedItem.Text.Trim());
                        ClearForm();
                        break;
                    case "DT":
                        DeleteTransSet(VersionNo.SelectedItem.Text.Trim(), TransSetId.SelectedItem.Text.Trim());
                        ClearForm();
                        break;
                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        private void btnClear_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            ClearForm();
        }

        private bool DeleteVersion(string version)
        {
            string SQL = @"DELETE FROM EDI00130 WHERE (Version_No = '" + version + @"')";
            return Vit.UpdateDB(SQL);
        }

        private bool DeleteTransSet(string version, string trans)
        {
            string SQL = @"DELETE FROM EDI00130 WHERE (Version_No = '" + version +
                @"') AND (Trans_Set_Id = '" + trans +
                @"')";
            return Vit.UpdateDB(SQL);
        }

        private bool DeleteSegment(string version)
        {
            string SQL = @"DELETE FROM EDI00140 WHERE (Version_No = '" + version + @"')";
            return Vit.UpdateDB(SQL);
        }

        private void CopyVersion()
        {
            try
            {
                string SQL = @"SELECT * FROM   EDI00130 " +
                    @"WHERE (Version_No = '" + VersionNo.SelectedItem.Text.Trim() + @"')";
                DataTable dt = Vit.GetDataRecords(SQL);
                string QT = @"','";
                foreach (DataRow dr in dt.Rows)
                {
                    SQL = @"INSERT INTO EDI00130 VALUES ('" +
                            NewVersionNo.Text.Trim() + QT +
                            Vit.GetFieldValue(dr, "Trans_Set_Id") + QT +
                            Vit.GetFieldValue(dr, "Trans_Set_Area") + QT +
                            Vit.GetFieldValue(dr, "Seg_Pos") + QT +
                            Vit.GetFieldValue(dr, "Seg_Id") + QT +
                            Vit.GetFieldValue(dr, "Seg_Req") + QT +
                            Vit.GetFieldValue(dr, "Seg_Max_Use") + QT +
                            Vit.GetFieldValue(dr, "Seg_Loop_Id") + QT +
                            Vit.GetFieldValue(dr, "Seg_Loop_Repeat") + @"')";
                    Vit.UpdateDB(SQL);
                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }
        private void CopyTransSet()
        {
            string QT = @"','";

            try
            {
                string SQL = @"INSERT INTO EDI00135 VALUES ('" +
                       NewTransSetId.Text.Trim() + QT +
                       "" + @"')";
                Vit.UpdateDB(SQL);

                SQL = @"SELECT * FROM   EDI00130 " +
                    @"WHERE (Version_No = '" + VersionNo.SelectedItem.Text.Trim() +
                    @"') AND (Trans_Set_Id = '" + TransSetId.SelectedItem.Text.Trim() +
                    @"')";
                DataTable dt = Vit.GetDataRecords(SQL);

                foreach (DataRow dr in dt.Rows)
                {
                    SQL = @"INSERT INTO EDI00130 VALUES ('" +
                        NewVersionNo.Text.Trim() + QT +
                        NewTransSetId.Text.Trim() + QT +
                        Vit.GetFieldValue(dr, "Trans_Set_Area") + QT +
                        Vit.GetFieldValue(dr, "Seg_Pos") + QT +
                        Vit.GetFieldValue(dr, "Seg_Id") + QT +
                        Vit.GetFieldValue(dr, "Seg_Req") + QT +
                        Vit.GetFieldValue(dr, "Seg_Max_Use") + QT +
                        Vit.GetFieldValue(dr, "Seg_Loop_Id") + QT +
                        Vit.GetFieldValue(dr, "Seg_Loop_Repeat") + @"')";
                    Vit.UpdateDB(SQL);
                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }
        private void CopySegment()
        {
            try
            {
                string SQL = @"SELECT * FROM EDI00140 " +
                    @"WHERE (Version_No = '" + VersionNo.SelectedItem.Text.Trim() + @"')";
                DataTable dt = Vit.GetDataRecords(SQL);
                string QT = @"','";
                foreach (DataRow dr in dt.Rows)
                {
                    SQL = @"INSERT INTO EDI00140 VALUES ('" +
                        NewVersionNo.Text.Trim() + QT +
                        Vit.GetFieldValue(dr, "Seg_Id") + QT +
                        Vit.GetFieldValue(dr, "Elem_Num") + QT +
                        Vit.GetFieldValue(dr, "Elem_Id") + QT +
                        Vit.GetFieldValue(dr, "Elem_Req") + @"')";
                    Vit.UpdateDB(SQL);
                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }
    }
}