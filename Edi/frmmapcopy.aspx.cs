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
    public partial class frmmapcopy : System.Web.UI.Page
    {
        protected void Page_Load(object sender, System.EventArgs e)
        {
            this.Form.Action = Request.RawUrl;

            if (!IsPostBack)
            {
                Bound = Request["Bound"];

                BindTpId();
                BindToTpId();
            }

            headerTitle.InnerHtml = "FrontOffice - <a href='../Home.aspx' class='lnkhover'>Home</a> > <a href='frmTradingPartnerList.aspx' class='lnkhover'>EDI Trading Partner</a> > EDI-Copy Inbound Map";
            //lnkEDI.Attributes.Add("Style", "border-radius:5px;background-color:#0E469F;box-shadow:0 1px 2px 0 rgba(0, 0, 0, 0.7);font-weight:bold;font-size:13px;");
            //ulEDI.Attributes.Add("Style", "display:block;");
            //EDI.Attributes.Add("class", "arrow-up active");
            string returnURL = System.Configuration.ConfigurationSettings.AppSettings["copymap"];
            HttpContext.Current.Session["returnURL"] = returnURL;
        }
        public string Bound
        {
            set { ViewState["Bound"] = value; }
            get
            {
                object b = ViewState["Bound"];
                if (b == null)
                    ViewState["Bound"] = "In";
                return ViewState["Bound"].ToString();
            }
        }
        public string Table
        {
            get
            {
                return (Bound == "In") ? "EDI40000,EDI40001" : "EDI40015,EDI40016";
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
            this.btnSave.Click += new System.Web.UI.ImageClickEventHandler(this.btnSave_Click);
            this.btnClear.Click += new System.Web.UI.ImageClickEventHandler(this.btnClear_Click);
            this.btnDone.Click += new System.Web.UI.ImageClickEventHandler(this.btnDone_Click);
            this.CustomValidator1.ServerValidate += new System.Web.UI.WebControls.ServerValidateEventHandler(this.CustomValidator1_ServerValidate);

        }
        #endregion


        //***************************************************************************************************************	
        private void BindTpId()
        {
            string SQL = "";
            if (Table.IndexOf(",") >= 0)
                SQL = string.Format("select Tp_Id from {0} UNION select Tp_Id from {1}", Table.Split(new Char[] { ',' }));
            else
                SQL = string.Format("select DISTINCT Tp_Id from {0}", Table);
            TpId.DataSource = Vit.getArrayList(SQL, "-Select One-");
            TpId.DataBind();
        }

        private void BindVersionNo()
        {
            if (TpId.SelectedIndex > 0)
            {
                string SQL = "";
                if (Table.IndexOf(",") >= 0)
                {
                    string[] tbl = Table.Split(new Char[] { ',' });
                    SQL = string.Format("select Version_No from {0} WHERE (Tp_Id = '{1}') UNION select Version_No from {2} WHERE (Tp_Id = '{1}')", tbl[0], TpId.SelectedItem.Text.Trim(), tbl[1]);
                }
                else
                    SQL = string.Format("select Version_No from {0} WHERE (Tp_Id = '{1}')", Table, TpId.SelectedItem.Text.Trim());
                VersionNo.DataSource = Vit.getArrayList(SQL, "-Select One-");
                VersionNo.DataBind();
            }
            else
                VersionNo.Items.Clear();
        }

        private void BindTransSetId()
        {
            if (TpId.SelectedIndex > 0 && VersionNo.SelectedIndex > 0)
            {
                string SQL = "";
                if (Table.IndexOf(",") >= 0)
                {
                    string[] tbl = Table.Split(new Char[] { ',' });
                    SQL = string.Format("select Trans_Set_Id from {0} where (Tp_Id = '{2}') AND (Version_No = '{3}') UNION select Trans_Set_Id from {1} where (Tp_Id = '{2}') AND (Version_No = '{3}')", new string[] { tbl[0], tbl[1], TpId.SelectedItem.Text.Trim(), VersionNo.SelectedItem.Text.Trim() });
                }
                else
                    SQL = string.Format("select Trans_Set_Id from {0} where (Tp_Id = '{1}') AND (Version_No = '{2}')", Table, TpId.SelectedItem.Text.Trim(), VersionNo.SelectedItem.Text.Trim());
                TransSetId.DataSource = Vit.getArrayList(SQL, "-Select One-");
                TransSetId.DataBind();
            }
            else
            {
                TransSetId.Items.Clear();
            }
        }

        //***************************************************************************************************************	

        private void BindToTpId()
        {
            string SQL = "select Tp_Id from EDI00100";
            ToTpId.DataSource = Vit.getArrayList(SQL, "-Select One-");
            ToTpId.DataBind();
        }

        private void BindToVersionNo()
        {
            if (ToTpId.SelectedIndex > 0)
            {
                string SQL = "select Version_No from EDI00130";
                ToVersionNo.DataSource = Vit.getArrayList(SQL, "-Select One-");
                ToVersionNo.DataBind();
            }
            else
                ToVersionNo.Items.Clear();
        }

        private void BindToTransSetId()
        {
            if (ToTpId.SelectedIndex > 0 && ToVersionNo.SelectedIndex > 0)
            {
                string SQL = @"select Trans_Set_Id from EDI00130 where Version_No = '" + ToVersionNo.SelectedItem.Value + @"'";
                ToTransSetId.DataSource = Vit.getArrayList(SQL, "-Select One-");
                ToTransSetId.DataBind();
            }
            else
            {
                ToTransSetId.Items.Clear();
            }
        }

        protected void TpId_SelectedIndexChanged(object sender, System.EventArgs e)
        {
            BindFrom(0);
        }

        protected void VersionNo_SelectedIndexChanged(object sender, System.EventArgs e)
        {
            BindFrom(1);
        }
        protected void ToTpId_SelectedIndexChanged(object sender, System.EventArgs e)
        {
            BindTo(0);
        }
        protected void ToVersionNo_SelectedIndexChanged(object sender, System.EventArgs e)
        {
            BindTo(1);
        }
        private void BindFrom(int level)
        {
            switch (level)
            {
                case 0:
                    BindVersionNo();
                    goto case 1;
                case 1:
                    BindTransSetId();
                    break;
            }
        }

        private void BindTo(int level)
        {
            switch (level)
            {
                case 0:
                    BindToVersionNo();
                    goto case 1;
                case 1:
                    BindToTransSetId();
                    break;
            }
        }

        private void btnDone_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            string url;
            if (Bound == "In")
                url = "inboundmap";
            else
                url = "outboundmap";
            Response.Redirect(url);
        }

        private void btnClear_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            TpId.ClearSelection();
            BindFrom(0);
            ToTpId.ClearSelection();
            BindTo(0);
        }

        private void btnSave_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            if (IsValid)
            {
                DeleteMap();
                CopyMap();
            }
            BindTpId();
            BindFrom(0);
            ToTpId.ClearSelection();
            BindTo(0);
        }
        private string GetTable()
        {
            string tbl;
            if (Table.IndexOf(",") >= 0)
            {
                if (Vit.IsNumber(ToTransSetId.SelectedItem.Value.Trim()))
                    tbl = Table.Split(new char[] { ',' })[0];
                else
                    tbl = Table.Split(new char[] { ',' })[1];
            }
            else
                tbl = Table;
            return tbl;
        }
        private bool DeleteMap()
        {
            string SQL = @"DELETE FROM " + GetTable() + @" WHERE (Tp_Id = '" + ToTpId.SelectedItem.Value.Trim() +
                    @"') AND (Version_No = '" + ToVersionNo.SelectedItem.Value.Trim() +
                    @"') AND (Trans_Set_Id = '" + ToTransSetId.SelectedItem.Value.Trim() +
                    @"')";
            return Vit.UpdateDB(SQL);
        }
        private void CopyMap()
        {
            string QT = @"','";
            string tbl = GetTable();
            string SQL = @"SELECT * FROM " + tbl +
                @" WHERE (Tp_Id = '" + TpId.SelectedItem.Value.Trim() +
                @"') AND (Version_No = '" + VersionNo.SelectedItem.Value.Trim() +
                @"') AND (Trans_Set_Id = '" + TransSetId.SelectedItem.Value.Trim() +
                @"')";
            DataTable dt = Vit.GetDataRecords(SQL);

            foreach (DataRow dr in dt.Rows)
            {
                SQL = @"INSERT INTO " + tbl + " VALUES ('" +
                        ToTpId.SelectedItem.Value.Trim() + QT +
                        ToVersionNo.SelectedItem.Value.Trim() + QT +
                        ToTransSetId.SelectedItem.Value.Trim() + QT;

                if (tbl == "EDI40000" || tbl == "EDI40001")
                {
                    SQL +=
                        Vit.GetFieldValue(dr, "Seg_Id") + QT +
                        Vit.GetFieldValue(dr, "Elem_Num") + QT;

                    if (tbl == "EDI40001")
                        SQL += Vit.GetFieldValue(dr, "Sub_Elem_No") + QT;

                    SQL +=
                       Vit.GetFieldValue(dr, "Elem_Code") + @"'," +
                        Vit.GetFieldValue(dr, "Seq_No") + @",'" +
                        Vit.GetFieldValue(dr, "Column_Name") + QT +
                        Vit.GetFieldValue(dr, "Column_Name_Desc") + QT +
                        Vit.GetFieldValue(dr, "Column_Name_Ref") + QT +
                        Vit.GetFieldValue(dr, "Elem_Num_Ref") + QT;

                    if (tbl == "EDI40001")
                        SQL += Vit.GetFieldValue(dr, "Sub_Elem_No_Ref") + QT;

                    SQL += Vit.GetFieldValue(dr, "Add_Qlf") + @"')";
                }
                else if (tbl == "EDI40015" || tbl == "EDI40016")
                {
                    SQL +=
                        Vit.GetFieldValue(dr, "Trans_Set_Area") + @"'," +
                        Vit.GetFieldValue(dr, "Seq_No") + @",'" +
                        Vit.GetFieldValue(dr, "Seg_Pos") + QT +
                        Vit.GetFieldValue(dr, "Seg_Id") + QT +
                        Vit.GetFieldValue(dr, "Elem_Num") + QT;

                    if (tbl == "EDI40016")
                        SQL += Vit.GetFieldValue(dr, "Sub_Elem_No") + QT;

                    SQL +=
                        Vit.GetFieldValue(dr, "Elem_Code") + QT +
                        Vit.GetFieldValue(dr, "Table_Name") + QT +
                        Vit.GetFieldValue(dr, "Column_Name") + @"')";
                }
                Vit.UpdateDB(SQL);
            }
        }

        private void CustomValidator1_ServerValidate(object source, System.Web.UI.WebControls.ServerValidateEventArgs args)
        {
            if (Vit.IsNumber(args.Value) == Vit.IsNumber(ToTransSetId.SelectedItem.Value) || TransSetId.SelectedIndex == 0 || ToTransSetId.SelectedIndex == 0)
                args.IsValid = true;
            else
                args.IsValid = false;
        }
    }
}