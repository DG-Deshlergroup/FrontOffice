using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Data.SqlClient;
using FrontOffice.Components;
using System.IO;
using FrontOffice.Edi;
using System.Linq;

namespace FrontOffice.Edi
{
    public partial class frmtradingpartners : System.Web.UI.Page
    {
        MasterClass ObjMasterClass = new MasterClass();

        protected System.Data.SqlClient.SqlDataAdapter daTp;

        protected System.Data.SqlClient.SqlConnection sqlCon;
        protected FrontOffice.Edi.dsTp dsTp1;
        protected System.Data.SqlClient.SqlCommand sqlSelectCommand1;
        protected System.Data.SqlClient.SqlCommand sqlInsertCommand1;
        protected System.Data.SqlClient.SqlCommand sqlUpdateCommand1;
        protected System.Data.SqlClient.SqlCommand sqlDeleteCommand1;
        public int PagePosition;

        protected void Page_Load(object sender, System.EventArgs e)
        {
            this.Form.Action = Request.RawUrl;

            string tpId = string.Empty;

            if (this.IsPostBack == true)
            {
                this.dsTp1 = (dsTp)ViewState["dsTp"];
                this.PagePosition = (int)ViewState["pagePosition"];
            }
            else
            {
                WebControl[] wc = new WebControl[]{IntchgCtlNoLen, txtIntchgCtlNo, 
																 DataIntchgCtlNo, txtFuncGrpCtlNo,
																 TsetCtlNoLen, TsetCtlNo};
                for (int i = 0; i < wc.Length; i++)
                    wc[i].Attributes.Add("onchange", "FormatValue(this)");


                daTp.Fill(dsTp1.EDI00100);
                ViewState["dsTp"] = this.dsTp1;
                ViewState["pagePosition"] = 0;


                if (this.dsTp1.EDI00100.Count > 0)
                {
                    tpId = Request.QueryString["Tp"];
                    if (tpId != null && tpId.Trim() != "" && tpId.Trim().Substring(0, 1) != "-")
                    {
                        DataTable dt = this.dsTp1.EDI00100;
                        for (int i = 0; i < this.dsTp1.EDI00100.Count; i++)
                        {                           
                            //bool exists = dt.Select().ToList().Exists(row => row["Tp_Id"].ToString().ToUpper() == tpId);
                            bool exists = dt.Rows[i]["Tp_Id"].ToString().ToUpper().Contains(tpId);
                            if (exists)
                            {
                                if (dsTp1.Tables["EDI00100"].Rows.Find(tpId).Equals(this.dsTp1.Tables["EDI00100"].DefaultView[i].Row))
                                {
                                    this.PagePosition = i;
                                    ViewState["pagePosition"] = this.PagePosition;
                                }
                            }
                        }
                    }
                }

                //bind on edit mode
                if (!string.IsNullOrEmpty(tpId))
                {
                    BindPage();
                }
            }

            headerTitle.InnerHtml = "FrontOffice - <a href='../Home.aspx' class='lnkhover'>Home</a> > <a href='Edi/frmTradingPartnerList.aspx' class='lnkhover'>EDI Trading Partner</a> > General";
            //lnkEDI.Attributes.Add("Style", "border-radius:5px;background-color:#0E469F;box-shadow:0 1px 2px 0 rgba(0, 0, 0, 0.7);font-weight:bold;font-size:13px;");
            //ulEDI.Attributes.Add("Style", "display:block;");
            //EDI.Attributes.Add("class", "arrow-up active");
            string returnURL = System.Configuration.ConfigurationSettings.AppSettings["tradingpartners"];
            HttpContext.Current.Session["returnURL"] = returnURL;
        }


        private void BindPage()
        {
            if (this.dsTp1.EDI00100.Count < 1)
                return;

            try
            {
                DataRow dr;
                dr = this.dsTp1.EDI00100.DefaultView[PagePosition].Row;
                this.txtTp.Text = dr["Tp_Id"].ToString().Trim();
                this.txtType.Text = dr["Intchg_Hdr_Type"].ToString().Trim();
                this.txtVan.Text = dr["Van_Netwrk_Id"].ToString().Trim();
                this.txtName.Text = dr["Tp_Name"].ToString().Trim();
                this.txtAuthQual.Text = dr["Auth_Qual"].ToString().Trim();
                this.txtAuthInfo.Text = dr["Auth_Info"].ToString().Trim();
                this.txtAddr1.Text = dr["Tp_Addr1"].ToString().Trim();
                this.txtSecQual.Text = dr["Sec_Qual"].ToString().Trim();
                this.txtSecInfo.Text = dr["Sec_Info"].ToString().Trim();
                this.txtAddr2.Text = dr["Tp_Addr2"].ToString().Trim();
                this.txtAddr3.Text = dr["Tp_Addr3"].ToString().Trim();
                this.txtCity.Text = dr["Tp_City"].ToString().Trim();
                this.txtState.Text = dr["Tp_State"].ToString().Trim();
                this.txtZip.Text = dr["Tp_Zip"].ToString().Trim();
                this.txtIntchgStdId.Text = dr["Intchg_Std_Id"].ToString().Trim();
                this.txtIntchgVersion.Text = dr["Intchg_Version"].ToString().Trim();
                this.txtAckReq.Text = dr["Ack_Req"].ToString().Trim();
                this.txtStatusInd.Text = dr["Status_Ind"].ToString().Trim();
                this.txtRespAgencyCode.Text = dr["Resp_Agency_Code"].ToString().Trim();
                this.txtElemSep.Text = dr["Elem_Sep"].ToString().Trim();
                this.txtSegTerm.Text = dr["Seg_Term"].ToString().Trim();
                this.txtSubElemSep.Text = dr["Sub_Elem_Sep"].ToString().Trim();
                this.txtOurIntchgIdQual.Text = dr["Our_Intchg_Id_Qual"].ToString().Trim();
                this.txtTheirIntchgIdQual.Text = dr["Their_Intchg_Id_Qual"].ToString().Trim();
                this.txtOurIntchgId.Text = dr["Our_Intchg_Id"].ToString().Trim();
                this.txtTheirIntchgId.Text = dr["Their_Intchg_Id"].ToString().Trim();
                this.txtOurApplId.Text = dr["Our_Appl_Id"].ToString().Trim();
                this.txtTheirApplId.Text = dr["Their_Appl_Id"].ToString().Trim();
                this.OutboundFileName.Text = dr["Outbound_File_Name"].ToString().Trim();
                this.txtMfgSource.Text = Vit.GetFieldValue(dr, "Mfg_Source");

                SetCntrlNumber(IntchgCtlNoLen, Vit.GetFieldValue(dr, "Intchg_Ctl_No_Len"), txtIntchgCtlNo, Vit.GetFieldValue(dr, "Intchg_Ctl_No"));
                SetCntrlNumber(DataIntchgCtlNo, Vit.GetFieldValue(dr, "Data_Intchg_Ctl_No"), txtFuncGrpCtlNo, Vit.GetFieldValue(dr, "Func_Grp_Ctl_No"));
                SetCntrlNumber(TsetCtlNoLen, Vit.GetFieldValue(dr, "Tset_Ctl_No_Len"), TsetCtlNo, Vit.GetFieldValue(dr, "Tset_Ctl_No"));

                this.NoOfIncGrps.Text = Vit.GetFieldValue(dr, "No_Of_Inc_Grps");
                this.DataIntchgDate.Text = Vit.GetFieldValue(dr, "Data_Intchg_Date");

                CatInFiles.ClearSelection();
                ListItem li = CatInFiles.Items.FindByValue(Vit.GetFieldValue(dr, "Cat_In_Files"));
                if (li != null)
                    li.Selected = true;
                else
                    CatInFiles.SelectedIndex = 1;
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }

        }

        private void SetCntrlNumber(TextBox tbLen, string valLen, TextBox tbNum, string valNum)
        {
            try
            {
                tbLen.Text = valLen;
                tbNum.Text = valNum;
                if (Vit.IsNumber(valLen))
                    tbNum.Text = AddLeadZeros(valNum, int.Parse(valLen));
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        private string AddLeadZeros(string s, int size)
        {
            if (size > s.Trim().Length && Vit.IsNumber(s))
            {
                string format = "{0:d" + size + "}";
                return string.Format(format, long.Parse(s.Trim()));
            }
            return s;
        }
        #region Web Form Designer generated code
        override protected void OnInit(EventArgs e)
        {

            InitializeComponent();
            this.sqlCon.ConnectionString = System.Configuration.ConfigurationSettings.AppSettings["cn.ConnectionString"];
            base.OnInit(e);
        }

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.daTp = new System.Data.SqlClient.SqlDataAdapter();
            this.sqlDeleteCommand1 = new System.Data.SqlClient.SqlCommand();
            this.sqlCon = new System.Data.SqlClient.SqlConnection();
            this.sqlInsertCommand1 = new System.Data.SqlClient.SqlCommand();
            this.sqlSelectCommand1 = new System.Data.SqlClient.SqlCommand();
            this.sqlUpdateCommand1 = new System.Data.SqlClient.SqlCommand();
            this.dsTp1 = new FrontOffice.Edi.dsTp();
            ((System.ComponentModel.ISupportInitialize)(this.dsTp1)).BeginInit();
            this.btnSave.Click += new System.Web.UI.ImageClickEventHandler(this.btnSave_Click);
            this.btnClear.Click += new System.Web.UI.ImageClickEventHandler(this.btnClear_Click);
            this.btnDelete.Click += new System.Web.UI.ImageClickEventHandler(this.btnDelete_Click);
            this.btnFirst.Click += new System.Web.UI.ImageClickEventHandler(this.btnFirst_Click);
            this.btnPrevious.Click += new System.Web.UI.ImageClickEventHandler(this.btnPrevious_Click);
            this.btnNext.Click += new System.Web.UI.ImageClickEventHandler(this.btnNext_Click);
            this.btnLast.Click += new System.Web.UI.ImageClickEventHandler(this.btnLast_Click);
            // 
            // daTp
            // 
            this.daTp.DeleteCommand = this.sqlDeleteCommand1;
            this.daTp.InsertCommand = this.sqlInsertCommand1;
            this.daTp.SelectCommand = this.sqlSelectCommand1;
            this.daTp.TableMappings.AddRange(new System.Data.Common.DataTableMapping[] {
																									   new System.Data.Common.DataTableMapping("Table", "EDI00100", new System.Data.Common.DataColumnMapping[] {
																																																				   new System.Data.Common.DataColumnMapping("Tp_Id", "Tp_Id"),
																																																				   new System.Data.Common.DataColumnMapping("Tp_Name", "Tp_Name"),
																																																				   new System.Data.Common.DataColumnMapping("Tp_Addr1", "Tp_Addr1"),
																																																				   new System.Data.Common.DataColumnMapping("Tp_Addr2", "Tp_Addr2"),
																																																				   new System.Data.Common.DataColumnMapping("Tp_Addr3", "Tp_Addr3"),
																																																				   new System.Data.Common.DataColumnMapping("Tp_City", "Tp_City"),
																																																				   new System.Data.Common.DataColumnMapping("Tp_State", "Tp_State"),
																																																				   new System.Data.Common.DataColumnMapping("Tp_Zip", "Tp_Zip"),
																																																				   new System.Data.Common.DataColumnMapping("Van_Netwrk_Id", "Van_Netwrk_Id"),
																																																				   new System.Data.Common.DataColumnMapping("Intchg_Hdr_Type", "Intchg_Hdr_Type"),
																																																				   new System.Data.Common.DataColumnMapping("Auth_Qual", "Auth_Qual"),
																																																				   new System.Data.Common.DataColumnMapping("Auth_Info", "Auth_Info"),
																																																				   new System.Data.Common.DataColumnMapping("Sec_Qual", "Sec_Qual"),
																																																				   new System.Data.Common.DataColumnMapping("Sec_Info", "Sec_Info"),
																																																				   new System.Data.Common.DataColumnMapping("Our_Intchg_Id_Qual", "Our_Intchg_Id_Qual"),
																																																				   new System.Data.Common.DataColumnMapping("Our_Intchg_Id", "Our_Intchg_Id"),
																																																				   new System.Data.Common.DataColumnMapping("Their_Intchg_Id_Qual", "Their_Intchg_Id_Qual"),
																																																				   new System.Data.Common.DataColumnMapping("Their_Intchg_Id", "Their_Intchg_Id"),
																																																				   new System.Data.Common.DataColumnMapping("Intchg_Std_Id", "Intchg_Std_Id"),
																																																				   new System.Data.Common.DataColumnMapping("Intchg_Version", "Intchg_Version"),
																																																				   new System.Data.Common.DataColumnMapping("Stds_Version", "Stds_Version"),
																																																				   new System.Data.Common.DataColumnMapping("Ack_Req", "Ack_Req"),
																																																				   new System.Data.Common.DataColumnMapping("Status_Ind", "Status_Ind"),
																																																				   new System.Data.Common.DataColumnMapping("Our_Appl_Id", "Our_Appl_Id"),
																																																				   new System.Data.Common.DataColumnMapping("Their_Appl_Id", "Their_Appl_Id"),
																																																				   new System.Data.Common.DataColumnMapping("Func_Id_Code", "Func_Id_Code"),
																																																				   new System.Data.Common.DataColumnMapping("Group_Ver_Id", "Group_Ver_Id"),
																																																				   new System.Data.Common.DataColumnMapping("Resp_Agency_Code", "Resp_Agency_Code"),
																																																				   new System.Data.Common.DataColumnMapping("Elem_Sep", "Elem_Sep"),
																																																				   new System.Data.Common.DataColumnMapping("Seg_Term", "Seg_Term"),
																																																				   new System.Data.Common.DataColumnMapping("Sub_Elem_Sep", "Sub_Elem_Sep"),
																																																				   new System.Data.Common.DataColumnMapping("Intchg_Ctl_No", "Intchg_Ctl_No"),
																																																				   new System.Data.Common.DataColumnMapping("Func_Grp_Ctl_No", "Func_Grp_Ctl_No"),
																																																				   new System.Data.Common.DataColumnMapping("Tset_Ctl_No", "Tset_Ctl_No"),
																																																				   new System.Data.Common.DataColumnMapping("Contact_Name", "Contact_Name"),
																																																				   new System.Data.Common.DataColumnMapping("Contact_Phone", "Contact_Phone"),
																																																				   new System.Data.Common.DataColumnMapping("Contact_Ext", "Contact_Ext"),
																																																				   new System.Data.Common.DataColumnMapping("Contact_Fax", "Contact_Fax"),
																																																				   new System.Data.Common.DataColumnMapping("Contact_Cellular", "Contact_Cellular"),
																																																				   new System.Data.Common.DataColumnMapping("Contact_Email", "Contact_Email"),
																																																				   new System.Data.Common.DataColumnMapping("Contact_Alt_Name", "Contact_Alt_Name"),
																																																				   new System.Data.Common.DataColumnMapping("Contact_Alt_Phone", "Contact_Alt_Phone"),
																																																				   new System.Data.Common.DataColumnMapping("Contact_Alt_Ext", "Contact_Alt_Ext"),
																																																				   new System.Data.Common.DataColumnMapping("Contact_Alt_Fax", "Contact_Alt_Fax"),
																																																				   new System.Data.Common.DataColumnMapping("Contact_Alt_Cellular", "Contact_Alt_Cellular"),
																																																				   new System.Data.Common.DataColumnMapping("Contact_Alt_Email", "Contact_Alt_Email"),
																																																				   new System.Data.Common.DataColumnMapping("Outbound_File_Name", "Outbound_File_Name"),
																																																				   new System.Data.Common.DataColumnMapping("Mfg_Source", "Mfg_Source"),
																																																				   new System.Data.Common.DataColumnMapping("Tset_Ctl_No_Len", "Tset_Ctl_No_Len"),
																																																				   new System.Data.Common.DataColumnMapping("Intchg_Ctl_No_Len", "Intchg_Ctl_No_Len"),
																																																				   new System.Data.Common.DataColumnMapping("No_Of_Inc_Grps", "No_Of_Inc_Grps"),
																																																				   new System.Data.Common.DataColumnMapping("Data_Intchg_Ctl_No", "Data_Intchg_Ctl_No"),
																																																				   new System.Data.Common.DataColumnMapping("Data_Intchg_Date", "Data_Intchg_Date"),
																																																				   new System.Data.Common.DataColumnMapping("Cat_In_Files", "Cat_In_Files")})});
            this.daTp.UpdateCommand = this.sqlUpdateCommand1;
            // 
            // sqlDeleteCommand1
            // 
            this.sqlDeleteCommand1.CommandText = "DELETE FROM EDI00100 WHERE (Tp_Id = @Original_Tp_Id) AND (Ack_Req = @Original_Ack" +
                "_Req OR @Original_Ack_Req IS NULL AND Ack_Req IS NULL) AND (Auth_Info = @Origina" +
                "l_Auth_Info OR @Original_Auth_Info IS NULL AND Auth_Info IS NULL) AND (Auth_Qual" +
                " = @Original_Auth_Qual OR @Original_Auth_Qual IS NULL AND Auth_Qual IS NULL) AND" +
                " (Cat_In_Files = @Original_Cat_In_Files OR @Original_Cat_In_Files IS NULL AND Ca" +
                "t_In_Files IS NULL) AND (Contact_Alt_Cellular = @Original_Contact_Alt_Cellular O" +
                "R @Original_Contact_Alt_Cellular IS NULL AND Contact_Alt_Cellular IS NULL) AND (" +
                "Contact_Alt_Email = @Original_Contact_Alt_Email OR @Original_Contact_Alt_Email I" +
                "S NULL AND Contact_Alt_Email IS NULL) AND (Contact_Alt_Ext = @Original_Contact_A" +
                "lt_Ext OR @Original_Contact_Alt_Ext IS NULL AND Contact_Alt_Ext IS NULL) AND (Co" +
                "ntact_Alt_Fax = @Original_Contact_Alt_Fax OR @Original_Contact_Alt_Fax IS NULL A" +
                "ND Contact_Alt_Fax IS NULL) AND (Contact_Alt_Name = @Original_Contact_Alt_Name O" +
                "R @Original_Contact_Alt_Name IS NULL AND Contact_Alt_Name IS NULL) AND (Contact_" +
                "Alt_Phone = @Original_Contact_Alt_Phone OR @Original_Contact_Alt_Phone IS NULL A" +
                "ND Contact_Alt_Phone IS NULL) AND (Contact_Cellular = @Original_Contact_Cellular" +
                " OR @Original_Contact_Cellular IS NULL AND Contact_Cellular IS NULL) AND (Contac" +
                "t_Email = @Original_Contact_Email OR @Original_Contact_Email IS NULL AND Contact" +
                "_Email IS NULL) AND (Contact_Ext = @Original_Contact_Ext OR @Original_Contact_Ex" +
                "t IS NULL AND Contact_Ext IS NULL) AND (Contact_Fax = @Original_Contact_Fax OR @" +
                "Original_Contact_Fax IS NULL AND Contact_Fax IS NULL) AND (Contact_Name = @Origi" +
                "nal_Contact_Name OR @Original_Contact_Name IS NULL AND Contact_Name IS NULL) AND" +
                " (Contact_Phone = @Original_Contact_Phone OR @Original_Contact_Phone IS NULL AND" +
                " Contact_Phone IS NULL) AND (Data_Intchg_Ctl_No = @Original_Data_Intchg_Ctl_No O" +
                "R @Original_Data_Intchg_Ctl_No IS NULL AND Data_Intchg_Ctl_No IS NULL) AND (Func" +
                "_Grp_Ctl_No = @Original_Func_Grp_Ctl_No OR @Original_Func_Grp_Ctl_No IS NULL AND" +
                " Func_Grp_Ctl_No IS NULL) AND (Func_Id_Code = @Original_Func_Id_Code OR @Origina" +
                "l_Func_Id_Code IS NULL AND Func_Id_Code IS NULL) AND (Group_Ver_Id = @Original_G" +
                "roup_Ver_Id OR @Original_Group_Ver_Id IS NULL AND Group_Ver_Id IS NULL) AND (Int" +
                "chg_Ctl_No = @Original_Intchg_Ctl_No OR @Original_Intchg_Ctl_No IS NULL AND Intc" +
                "hg_Ctl_No IS NULL) AND (Intchg_Ctl_No_Len = @Original_Intchg_Ctl_No_Len OR @Orig" +
                "inal_Intchg_Ctl_No_Len IS NULL AND Intchg_Ctl_No_Len IS NULL) AND (Intchg_Hdr_Ty" +
                "pe = @Original_Intchg_Hdr_Type OR @Original_Intchg_Hdr_Type IS NULL AND Intchg_H" +
                "dr_Type IS NULL) AND (Intchg_Std_Id = @Original_Intchg_Std_Id OR @Original_Intch" +
                "g_Std_Id IS NULL AND Intchg_Std_Id IS NULL) AND (Intchg_Version = @Original_Intc" +
                "hg_Version OR @Original_Intchg_Version IS NULL AND Intchg_Version IS NULL) AND (" +
                "Mfg_Source = @Original_Mfg_Source OR @Original_Mfg_Source IS NULL AND Mfg_Source" +
                " IS NULL) AND (No_Of_Inc_Grps = @Original_No_Of_Inc_Grps OR @Original_No_Of_Inc_" +
                "Grps IS NULL AND No_Of_Inc_Grps IS NULL) AND (Our_Appl_Id = @Original_Our_Appl_I" +
                "d OR @Original_Our_Appl_Id IS NULL AND Our_Appl_Id IS NULL) AND (Our_Intchg_Id =" +
                " @Original_Our_Intchg_Id OR @Original_Our_Intchg_Id IS NULL AND Our_Intchg_Id IS" +
                " NULL) AND (Our_Intchg_Id_Qual = @Original_Our_Intchg_Id_Qual OR @Original_Our_I" +
                "ntchg_Id_Qual IS NULL AND Our_Intchg_Id_Qual IS NULL) AND (Outbound_File_Name = " +
                "@Original_Outbound_File_Name) AND (Resp_Agency_Code = @Original_Resp_Agency_Code" +
                " OR @Original_Resp_Agency_Code IS NULL AND Resp_Agency_Code IS NULL) AND (Sec_In" +
                "fo = @Original_Sec_Info OR @Original_Sec_Info IS NULL AND Sec_Info IS NULL) AND " +
                "(Sec_Qual = @Original_Sec_Qual OR @Original_Sec_Qual IS NULL AND Sec_Qual IS NUL" +
                "L) AND (Status_Ind = @Original_Status_Ind OR @Original_Status_Ind IS NULL AND St" +
                "atus_Ind IS NULL) AND (Stds_Version = @Original_Stds_Version OR @Original_Stds_V" +
                "ersion IS NULL AND Stds_Version IS NULL) AND (Their_Appl_Id = @Original_Their_Ap" +
                "pl_Id OR @Original_Their_Appl_Id IS NULL AND Their_Appl_Id IS NULL) AND (Their_I" +
                "ntchg_Id = @Original_Their_Intchg_Id OR @Original_Their_Intchg_Id IS NULL AND Th" +
                "eir_Intchg_Id IS NULL) AND (Their_Intchg_Id_Qual = @Original_Their_Intchg_Id_Qua" +
                "l OR @Original_Their_Intchg_Id_Qual IS NULL AND Their_Intchg_Id_Qual IS NULL) AN" +
                "D (Tp_Addr1 = @Original_Tp_Addr1 OR @Original_Tp_Addr1 IS NULL AND Tp_Addr1 IS N" +
                "ULL) AND (Tp_Addr2 = @Original_Tp_Addr2 OR @Original_Tp_Addr2 IS NULL AND Tp_Add" +
                "r2 IS NULL) AND (Tp_Addr3 = @Original_Tp_Addr3 OR @Original_Tp_Addr3 IS NULL AND" +
                " Tp_Addr3 IS NULL) AND (Tp_City = @Original_Tp_City OR @Original_Tp_City IS NULL" +
                " AND Tp_City IS NULL) AND (Tp_Name = @Original_Tp_Name OR @Original_Tp_Name IS N" +
                "ULL AND Tp_Name IS NULL) AND (Tp_State = @Original_Tp_State OR @Original_Tp_Stat" +
                "e IS NULL AND Tp_State IS NULL) AND (Tp_Zip = @Original_Tp_Zip OR @Original_Tp_Z" +
                "ip IS NULL AND Tp_Zip IS NULL) AND (Tset_Ctl_No = @Original_Tset_Ctl_No OR @Orig" +
                "inal_Tset_Ctl_No IS NULL AND Tset_Ctl_No IS NULL) AND (Tset_Ctl_No_Len = @Origin" +
                "al_Tset_Ctl_No_Len OR @Original_Tset_Ctl_No_Len IS NULL AND Tset_Ctl_No_Len IS N" +
                "ULL) AND (Van_Netwrk_Id = @Original_Van_Netwrk_Id OR @Original_Van_Netwrk_Id IS " +
                "NULL AND Van_Netwrk_Id IS NULL)";
            this.sqlDeleteCommand1.Connection = this.sqlCon;
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Tp_Id", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Tp_Id", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Ack_Req", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Ack_Req", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Auth_Info", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Auth_Info", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Auth_Qual", System.Data.SqlDbType.VarChar, 2, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Auth_Qual", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Cat_In_Files", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Cat_In_Files", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Contact_Alt_Cellular", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Contact_Alt_Cellular", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Contact_Alt_Email", System.Data.SqlDbType.VarChar, 30, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Contact_Alt_Email", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Contact_Alt_Ext", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Contact_Alt_Ext", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Contact_Alt_Fax", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Contact_Alt_Fax", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Contact_Alt_Name", System.Data.SqlDbType.VarChar, 30, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Contact_Alt_Name", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Contact_Alt_Phone", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Contact_Alt_Phone", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Contact_Cellular", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Contact_Cellular", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Contact_Email", System.Data.SqlDbType.VarChar, 30, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Contact_Email", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Contact_Ext", System.Data.SqlDbType.VarChar, 5, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Contact_Ext", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Contact_Fax", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Contact_Fax", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Contact_Name", System.Data.SqlDbType.VarChar, 30, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Contact_Name", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Contact_Phone", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Contact_Phone", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Data_Intchg_Ctl_No", System.Data.SqlDbType.Int, 4, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Data_Intchg_Ctl_No", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Func_Grp_Ctl_No", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Func_Grp_Ctl_No", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Func_Id_Code", System.Data.SqlDbType.VarChar, 2, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Func_Id_Code", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Group_Ver_Id", System.Data.SqlDbType.VarChar, 12, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Group_Ver_Id", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Intchg_Ctl_No", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Intchg_Ctl_No", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Intchg_Ctl_No_Len", System.Data.SqlDbType.Int, 4, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Intchg_Ctl_No_Len", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Intchg_Hdr_Type", System.Data.SqlDbType.VarChar, 5, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Intchg_Hdr_Type", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Intchg_Std_Id", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Intchg_Std_Id", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Intchg_Version", System.Data.SqlDbType.VarChar, 5, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Intchg_Version", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Mfg_Source", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Mfg_Source", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_No_Of_Inc_Grps", System.Data.SqlDbType.Int, 4, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "No_Of_Inc_Grps", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Our_Appl_Id", System.Data.SqlDbType.VarChar, 12, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Our_Appl_Id", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Our_Intchg_Id", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Our_Intchg_Id", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Our_Intchg_Id_Qual", System.Data.SqlDbType.VarChar, 2, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Our_Intchg_Id_Qual", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Outbound_File_Name", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Outbound_File_Name", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Resp_Agency_Code", System.Data.SqlDbType.VarChar, 2, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Resp_Agency_Code", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Sec_Info", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Sec_Info", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Sec_Qual", System.Data.SqlDbType.VarChar, 2, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Sec_Qual", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Status_Ind", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Status_Ind", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Stds_Version", System.Data.SqlDbType.VarChar, 6, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Stds_Version", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Their_Appl_Id", System.Data.SqlDbType.VarChar, 12, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Their_Appl_Id", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Their_Intchg_Id", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Their_Intchg_Id", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Their_Intchg_Id_Qual", System.Data.SqlDbType.VarChar, 2, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Their_Intchg_Id_Qual", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Tp_Addr1", System.Data.SqlDbType.VarChar, 30, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Tp_Addr1", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Tp_Addr2", System.Data.SqlDbType.VarChar, 30, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Tp_Addr2", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Tp_Addr3", System.Data.SqlDbType.VarChar, 30, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Tp_Addr3", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Tp_City", System.Data.SqlDbType.VarChar, 20, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Tp_City", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Tp_Name", System.Data.SqlDbType.VarChar, 35, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Tp_Name", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Tp_State", System.Data.SqlDbType.VarChar, 2, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Tp_State", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Tp_Zip", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Tp_Zip", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Tset_Ctl_No", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Tset_Ctl_No", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Tset_Ctl_No_Len", System.Data.SqlDbType.Int, 4, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Tset_Ctl_No_Len", System.Data.DataRowVersion.Original, null));
            this.sqlDeleteCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Van_Netwrk_Id", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Van_Netwrk_Id", System.Data.DataRowVersion.Original, null));
            // 
            // sqlCon
            // 
            this.sqlCon.ConnectionString = "data source=PARTSDEV;initial catalog=RMI;password=vit;persist security info=True;" +
                "user id=vit";
            // 
            // sqlInsertCommand1
            // 
            this.sqlInsertCommand1.CommandText = "INSERT INTO EDI00100(Tp_Id, Tp_Name, Tp_Addr1, Tp_Addr2, Tp_Addr3, Tp_City, Tp_St" +
                "ate, Tp_Zip, Van_Netwrk_Id, Intchg_Hdr_Type, Auth_Qual, Auth_Info, Sec_Qual, Sec" +
                "_Info, Our_Intchg_Id_Qual, Our_Intchg_Id, Their_Intchg_Id_Qual, Their_Intchg_Id," +
                " Intchg_Std_Id, Intchg_Version, Stds_Version, Ack_Req, Status_Ind, Our_Appl_Id, " +
                "Their_Appl_Id, Func_Id_Code, Group_Ver_Id, Resp_Agency_Code, Elem_Sep, Seg_Term," +
                " Sub_Elem_Sep, Intchg_Ctl_No, Func_Grp_Ctl_No, Tset_Ctl_No, Contact_Name, Contac" +
                "t_Phone, Contact_Ext, Contact_Fax, Contact_Cellular, Contact_Email, Contact_Alt_" +
                "Name, Contact_Alt_Phone, Contact_Alt_Ext, Contact_Alt_Fax, Contact_Alt_Cellular," +
                " Contact_Alt_Email, Outbound_File_Name, Mfg_Source, Tset_Ctl_No_Len, Intchg_Ctl_" +
                "No_Len, No_Of_Inc_Grps, Data_Intchg_Ctl_No, Data_Intchg_Date, Cat_In_Files) VALU" +
                "ES (@Tp_Id, @Tp_Name, @Tp_Addr1, @Tp_Addr2, @Tp_Addr3, @Tp_City, @Tp_State, @Tp_" +
                "Zip, @Van_Netwrk_Id, @Intchg_Hdr_Type, @Auth_Qual, @Auth_Info, @Sec_Qual, @Sec_I" +
                "nfo, @Our_Intchg_Id_Qual, @Our_Intchg_Id, @Their_Intchg_Id_Qual, @Their_Intchg_I" +
                "d, @Intchg_Std_Id, @Intchg_Version, @Stds_Version, @Ack_Req, @Status_Ind, @Our_A" +
                "ppl_Id, @Their_Appl_Id, @Func_Id_Code, @Group_Ver_Id, @Resp_Agency_Code, @Elem_S" +
                "ep, @Seg_Term, @Sub_Elem_Sep, @Intchg_Ctl_No, @Func_Grp_Ctl_No, @Tset_Ctl_No, @C" +
                "ontact_Name, @Contact_Phone, @Contact_Ext, @Contact_Fax, @Contact_Cellular, @Con" +
                "tact_Email, @Contact_Alt_Name, @Contact_Alt_Phone, @Contact_Alt_Ext, @Contact_Al" +
                "t_Fax, @Contact_Alt_Cellular, @Contact_Alt_Email, @Outbound_File_Name, @Mfg_Sour" +
                "ce, @Tset_Ctl_No_Len, @Intchg_Ctl_No_Len, @No_Of_Inc_Grps, @Data_Intchg_Ctl_No, " +
                "@Data_Intchg_Date, @Cat_In_Files); SELECT Tp_Id, Tp_Name, Tp_Addr1, Tp_Addr2, Tp" +
                "_Addr3, Tp_City, Tp_State, Tp_Zip, Van_Netwrk_Id, Intchg_Hdr_Type, Auth_Qual, Au" +
                "th_Info, Sec_Qual, Sec_Info, Our_Intchg_Id_Qual, Our_Intchg_Id, Their_Intchg_Id_" +
                "Qual, Their_Intchg_Id, Intchg_Std_Id, Intchg_Version, Stds_Version, Ack_Req, Sta" +
                "tus_Ind, Our_Appl_Id, Their_Appl_Id, Func_Id_Code, Group_Ver_Id, Resp_Agency_Cod" +
                "e, Elem_Sep, Seg_Term, Sub_Elem_Sep, Intchg_Ctl_No, Func_Grp_Ctl_No, Tset_Ctl_No" +
                ", Contact_Name, Contact_Phone, Contact_Ext, Contact_Fax, Contact_Cellular, Conta" +
                "ct_Email, Contact_Alt_Name, Contact_Alt_Phone, Contact_Alt_Ext, Contact_Alt_Fax," +
                " Contact_Alt_Cellular, Contact_Alt_Email, Outbound_File_Name, Mfg_Source, Tset_C" +
                "tl_No_Len, Intchg_Ctl_No_Len, No_Of_Inc_Grps, Data_Intchg_Ctl_No, Data_Intchg_Da" +
                "te, Cat_In_Files FROM EDI00100 WHERE (Tp_Id = @Tp_Id)";
            this.sqlInsertCommand1.Connection = this.sqlCon;
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Tp_Id", System.Data.SqlDbType.VarChar, 10, "Tp_Id"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Tp_Name", System.Data.SqlDbType.VarChar, 35, "Tp_Name"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Tp_Addr1", System.Data.SqlDbType.VarChar, 30, "Tp_Addr1"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Tp_Addr2", System.Data.SqlDbType.VarChar, 30, "Tp_Addr2"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Tp_Addr3", System.Data.SqlDbType.VarChar, 30, "Tp_Addr3"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Tp_City", System.Data.SqlDbType.VarChar, 20, "Tp_City"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Tp_State", System.Data.SqlDbType.VarChar, 2, "Tp_State"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Tp_Zip", System.Data.SqlDbType.VarChar, 10, "Tp_Zip"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Van_Netwrk_Id", System.Data.SqlDbType.VarChar, 10, "Van_Netwrk_Id"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Intchg_Hdr_Type", System.Data.SqlDbType.VarChar, 5, "Intchg_Hdr_Type"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Auth_Qual", System.Data.SqlDbType.VarChar, 2, "Auth_Qual"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Auth_Info", System.Data.SqlDbType.VarChar, 10, "Auth_Info"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Sec_Qual", System.Data.SqlDbType.VarChar, 2, "Sec_Qual"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Sec_Info", System.Data.SqlDbType.VarChar, 10, "Sec_Info"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Our_Intchg_Id_Qual", System.Data.SqlDbType.VarChar, 2, "Our_Intchg_Id_Qual"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Our_Intchg_Id", System.Data.SqlDbType.VarChar, 15, "Our_Intchg_Id"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Their_Intchg_Id_Qual", System.Data.SqlDbType.VarChar, 2, "Their_Intchg_Id_Qual"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Their_Intchg_Id", System.Data.SqlDbType.VarChar, 15, "Their_Intchg_Id"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Intchg_Std_Id", System.Data.SqlDbType.VarChar, 1, "Intchg_Std_Id"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Intchg_Version", System.Data.SqlDbType.VarChar, 5, "Intchg_Version"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Stds_Version", System.Data.SqlDbType.VarChar, 6, "Stds_Version"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Ack_Req", System.Data.SqlDbType.VarChar, 1, "Ack_Req"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Status_Ind", System.Data.SqlDbType.VarChar, 1, "Status_Ind"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Our_Appl_Id", System.Data.SqlDbType.VarChar, 12, "Our_Appl_Id"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Their_Appl_Id", System.Data.SqlDbType.VarChar, 12, "Their_Appl_Id"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Func_Id_Code", System.Data.SqlDbType.VarChar, 2, "Func_Id_Code"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Group_Ver_Id", System.Data.SqlDbType.VarChar, 12, "Group_Ver_Id"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Resp_Agency_Code", System.Data.SqlDbType.VarChar, 2, "Resp_Agency_Code"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Elem_Sep", System.Data.SqlDbType.VarChar, 2147483647, "Elem_Sep"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Seg_Term", System.Data.SqlDbType.VarChar, 2147483647, "Seg_Term"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Sub_Elem_Sep", System.Data.SqlDbType.VarChar, 2147483647, "Sub_Elem_Sep"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Intchg_Ctl_No", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Intchg_Ctl_No", System.Data.DataRowVersion.Current, null));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Func_Grp_Ctl_No", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Func_Grp_Ctl_No", System.Data.DataRowVersion.Current, null));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Tset_Ctl_No", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Tset_Ctl_No", System.Data.DataRowVersion.Current, null));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Contact_Name", System.Data.SqlDbType.VarChar, 30, "Contact_Name"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Contact_Phone", System.Data.SqlDbType.VarChar, 10, "Contact_Phone"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Contact_Ext", System.Data.SqlDbType.VarChar, 5, "Contact_Ext"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Contact_Fax", System.Data.SqlDbType.VarChar, 10, "Contact_Fax"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Contact_Cellular", System.Data.SqlDbType.VarChar, 10, "Contact_Cellular"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Contact_Email", System.Data.SqlDbType.VarChar, 30, "Contact_Email"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Contact_Alt_Name", System.Data.SqlDbType.VarChar, 30, "Contact_Alt_Name"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Contact_Alt_Phone", System.Data.SqlDbType.VarChar, 10, "Contact_Alt_Phone"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Contact_Alt_Ext", System.Data.SqlDbType.VarChar, 10, "Contact_Alt_Ext"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Contact_Alt_Fax", System.Data.SqlDbType.VarChar, 10, "Contact_Alt_Fax"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Contact_Alt_Cellular", System.Data.SqlDbType.VarChar, 10, "Contact_Alt_Cellular"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Contact_Alt_Email", System.Data.SqlDbType.VarChar, 30, "Contact_Alt_Email"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Outbound_File_Name", System.Data.SqlDbType.VarChar, 10, "Outbound_File_Name"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Mfg_Source", System.Data.SqlDbType.VarChar, 15, "Mfg_Source"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Tset_Ctl_No_Len", System.Data.SqlDbType.Int, 4, "Tset_Ctl_No_Len"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Intchg_Ctl_No_Len", System.Data.SqlDbType.Int, 4, "Intchg_Ctl_No_Len"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@No_Of_Inc_Grps", System.Data.SqlDbType.Int, 4, "No_Of_Inc_Grps"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Data_Intchg_Ctl_No", System.Data.SqlDbType.Int, 4, "Data_Intchg_Ctl_No"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Data_Intchg_Date", System.Data.SqlDbType.VarChar, 2147483647, "Data_Intchg_Date"));
            this.sqlInsertCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Cat_In_Files", System.Data.SqlDbType.VarChar, 1, "Cat_In_Files"));
            // 
            // sqlSelectCommand1
            // 
            this.sqlSelectCommand1.CommandText = @"SELECT Tp_Id, Tp_Name, Tp_Addr1, Tp_Addr2, Tp_Addr3, Tp_City, Tp_State, Tp_Zip, Van_Netwrk_Id, Intchg_Hdr_Type, Auth_Qual, Auth_Info, Sec_Qual, Sec_Info, Our_Intchg_Id_Qual, Our_Intchg_Id, Their_Intchg_Id_Qual, Their_Intchg_Id, Intchg_Std_Id, Intchg_Version, Stds_Version, Ack_Req, Status_Ind, Our_Appl_Id, Their_Appl_Id, Func_Id_Code, Group_Ver_Id, Resp_Agency_Code, Elem_Sep, Seg_Term, Sub_Elem_Sep, Intchg_Ctl_No, Func_Grp_Ctl_No, Tset_Ctl_No, Contact_Name, Contact_Phone, Contact_Ext, Contact_Fax, Contact_Cellular, Contact_Email, Contact_Alt_Name, Contact_Alt_Phone, Contact_Alt_Ext, Contact_Alt_Fax, Contact_Alt_Cellular, Contact_Alt_Email, Outbound_File_Name, Mfg_Source, Tset_Ctl_No_Len, Intchg_Ctl_No_Len, No_Of_Inc_Grps, Data_Intchg_Ctl_No, Data_Intchg_Date, Cat_In_Files FROM EDI00100";
            this.sqlSelectCommand1.Connection = this.sqlCon;
            // 
            // sqlUpdateCommand1
            // 
            this.sqlUpdateCommand1.CommandText = "UPDATE EDI00100 SET Tp_Id = @Tp_Id, Tp_Name = @Tp_Name, Tp_Addr1 = @Tp_Addr1, Tp_" +
                "Addr2 = @Tp_Addr2, Tp_Addr3 = @Tp_Addr3, Tp_City = @Tp_City, Tp_State = @Tp_Stat" +
                "e, Tp_Zip = @Tp_Zip, Van_Netwrk_Id = @Van_Netwrk_Id, Intchg_Hdr_Type = @Intchg_H" +
                "dr_Type, Auth_Qual = @Auth_Qual, Auth_Info = @Auth_Info, Sec_Qual = @Sec_Qual, S" +
                "ec_Info = @Sec_Info, Our_Intchg_Id_Qual = @Our_Intchg_Id_Qual, Our_Intchg_Id = @" +
                "Our_Intchg_Id, Their_Intchg_Id_Qual = @Their_Intchg_Id_Qual, Their_Intchg_Id = @" +
                "Their_Intchg_Id, Intchg_Std_Id = @Intchg_Std_Id, Intchg_Version = @Intchg_Versio" +
                "n, Stds_Version = @Stds_Version, Ack_Req = @Ack_Req, Status_Ind = @Status_Ind, O" +
                "ur_Appl_Id = @Our_Appl_Id, Their_Appl_Id = @Their_Appl_Id, Func_Id_Code = @Func_" +
                "Id_Code, Group_Ver_Id = @Group_Ver_Id, Resp_Agency_Code = @Resp_Agency_Code, Ele" +
                "m_Sep = @Elem_Sep, Seg_Term = @Seg_Term, Sub_Elem_Sep = @Sub_Elem_Sep, Intchg_Ct" +
                "l_No = @Intchg_Ctl_No, Func_Grp_Ctl_No = @Func_Grp_Ctl_No, Tset_Ctl_No = @Tset_C" +
                "tl_No, Contact_Name = @Contact_Name, Contact_Phone = @Contact_Phone, Contact_Ext" +
                " = @Contact_Ext, Contact_Fax = @Contact_Fax, Contact_Cellular = @Contact_Cellula" +
                "r, Contact_Email = @Contact_Email, Contact_Alt_Name = @Contact_Alt_Name, Contact" +
                "_Alt_Phone = @Contact_Alt_Phone, Contact_Alt_Ext = @Contact_Alt_Ext, Contact_Alt" +
                "_Fax = @Contact_Alt_Fax, Contact_Alt_Cellular = @Contact_Alt_Cellular, Contact_A" +
                "lt_Email = @Contact_Alt_Email, Outbound_File_Name = @Outbound_File_Name, Mfg_Sou" +
                "rce = @Mfg_Source, Tset_Ctl_No_Len = @Tset_Ctl_No_Len, Intchg_Ctl_No_Len = @Intc" +
                "hg_Ctl_No_Len, No_Of_Inc_Grps = @No_Of_Inc_Grps, Data_Intchg_Ctl_No = @Data_Intc" +
                "hg_Ctl_No, Data_Intchg_Date = @Data_Intchg_Date, Cat_In_Files = @Cat_In_Files WH" +
                "ERE (Tp_Id = @Original_Tp_Id) AND (Ack_Req = @Original_Ack_Req OR @Original_Ack_" +
                "Req IS NULL AND Ack_Req IS NULL) AND (Auth_Info = @Original_Auth_Info OR @Origin" +
                "al_Auth_Info IS NULL AND Auth_Info IS NULL) AND (Auth_Qual = @Original_Auth_Qual" +
                " OR @Original_Auth_Qual IS NULL AND Auth_Qual IS NULL) AND (Cat_In_Files = @Orig" +
                "inal_Cat_In_Files OR @Original_Cat_In_Files IS NULL AND Cat_In_Files IS NULL) AN" +
                "D (Contact_Alt_Cellular = @Original_Contact_Alt_Cellular OR @Original_Contact_Al" +
                "t_Cellular IS NULL AND Contact_Alt_Cellular IS NULL) AND (Contact_Alt_Email = @O" +
                "riginal_Contact_Alt_Email OR @Original_Contact_Alt_Email IS NULL AND Contact_Alt" +
                "_Email IS NULL) AND (Contact_Alt_Ext = @Original_Contact_Alt_Ext OR @Original_Co" +
                "ntact_Alt_Ext IS NULL AND Contact_Alt_Ext IS NULL) AND (Contact_Alt_Fax = @Origi" +
                "nal_Contact_Alt_Fax OR @Original_Contact_Alt_Fax IS NULL AND Contact_Alt_Fax IS " +
                "NULL) AND (Contact_Alt_Name = @Original_Contact_Alt_Name OR @Original_Contact_Al" +
                "t_Name IS NULL AND Contact_Alt_Name IS NULL) AND (Contact_Alt_Phone = @Original_" +
                "Contact_Alt_Phone OR @Original_Contact_Alt_Phone IS NULL AND Contact_Alt_Phone I" +
                "S NULL) AND (Contact_Cellular = @Original_Contact_Cellular OR @Original_Contact_" +
                "Cellular IS NULL AND Contact_Cellular IS NULL) AND (Contact_Email = @Original_Co" +
                "ntact_Email OR @Original_Contact_Email IS NULL AND Contact_Email IS NULL) AND (C" +
                "ontact_Ext = @Original_Contact_Ext OR @Original_Contact_Ext IS NULL AND Contact_" +
                "Ext IS NULL) AND (Contact_Fax = @Original_Contact_Fax OR @Original_Contact_Fax I" +
                "S NULL AND Contact_Fax IS NULL) AND (Contact_Name = @Original_Contact_Name OR @O" +
                "riginal_Contact_Name IS NULL AND Contact_Name IS NULL) AND (Contact_Phone = @Ori" +
                "ginal_Contact_Phone OR @Original_Contact_Phone IS NULL AND Contact_Phone IS NULL" +
                ") AND (Data_Intchg_Ctl_No = @Original_Data_Intchg_Ctl_No OR @Original_Data_Intch" +
                "g_Ctl_No IS NULL AND Data_Intchg_Ctl_No IS NULL) AND (Func_Grp_Ctl_No = @Origina" +
                "l_Func_Grp_Ctl_No OR @Original_Func_Grp_Ctl_No IS NULL AND Func_Grp_Ctl_No IS NU" +
                "LL) AND (Func_Id_Code = @Original_Func_Id_Code OR @Original_Func_Id_Code IS NULL" +
                " AND Func_Id_Code IS NULL) AND (Group_Ver_Id = @Original_Group_Ver_Id OR @Origin" +
                "al_Group_Ver_Id IS NULL AND Group_Ver_Id IS NULL) AND (Intchg_Ctl_No = @Original" +
                "_Intchg_Ctl_No OR @Original_Intchg_Ctl_No IS NULL AND Intchg_Ctl_No IS NULL) AND" +
                " (Intchg_Ctl_No_Len = @Original_Intchg_Ctl_No_Len OR @Original_Intchg_Ctl_No_Len" +
                " IS NULL AND Intchg_Ctl_No_Len IS NULL) AND (Intchg_Hdr_Type = @Original_Intchg_" +
                "Hdr_Type OR @Original_Intchg_Hdr_Type IS NULL AND Intchg_Hdr_Type IS NULL) AND (" +
                "Intchg_Std_Id = @Original_Intchg_Std_Id OR @Original_Intchg_Std_Id IS NULL AND I" +
                "ntchg_Std_Id IS NULL) AND (Intchg_Version = @Original_Intchg_Version OR @Origina" +
                "l_Intchg_Version IS NULL AND Intchg_Version IS NULL) AND (Mfg_Source = @Original" +
                "_Mfg_Source OR @Original_Mfg_Source IS NULL AND Mfg_Source IS NULL) AND (No_Of_I" +
                "nc_Grps = @Original_No_Of_Inc_Grps OR @Original_No_Of_Inc_Grps IS NULL AND No_Of" +
                "_Inc_Grps IS NULL) AND (Our_Appl_Id = @Original_Our_Appl_Id OR @Original_Our_App" +
                "l_Id IS NULL AND Our_Appl_Id IS NULL) AND (Our_Intchg_Id = @Original_Our_Intchg_" +
                "Id OR @Original_Our_Intchg_Id IS NULL AND Our_Intchg_Id IS NULL) AND (Our_Intchg" +
                "_Id_Qual = @Original_Our_Intchg_Id_Qual OR @Original_Our_Intchg_Id_Qual IS NULL " +
                "AND Our_Intchg_Id_Qual IS NULL) AND (Outbound_File_Name = @Original_Outbound_Fil" +
                "e_Name) AND (Resp_Agency_Code = @Original_Resp_Agency_Code OR @Original_Resp_Age" +
                "ncy_Code IS NULL AND Resp_Agency_Code IS NULL) AND (Sec_Info = @Original_Sec_Inf" +
                "o OR @Original_Sec_Info IS NULL AND Sec_Info IS NULL) AND (Sec_Qual = @Original_" +
                "Sec_Qual OR @Original_Sec_Qual IS NULL AND Sec_Qual IS NULL) AND (Status_Ind = @" +
                "Original_Status_Ind OR @Original_Status_Ind IS NULL AND Status_Ind IS NULL) AND " +
                "(Stds_Version = @Original_Stds_Version OR @Original_Stds_Version IS NULL AND Std" +
                "s_Version IS NULL) AND (Their_Appl_Id = @Original_Their_Appl_Id OR @Original_The" +
                "ir_Appl_Id IS NULL AND Their_Appl_Id IS NULL) AND (Their_Intchg_Id = @Original_T" +
                "heir_Intchg_Id OR @Original_Their_Intchg_Id IS NULL AND Their_Intchg_Id IS NULL)" +
                " AND (Their_Intchg_Id_Qual = @Original_Their_Intchg_Id_Qual OR @Original_Their_I" +
                "ntchg_Id_Qual IS NULL AND Their_Intchg_Id_Qual IS NULL) AND (Tp_Addr1 = @Origina" +
                "l_Tp_Addr1 OR @Original_Tp_Addr1 IS NULL AND Tp_Addr1 IS NULL) AND (Tp_Addr2 = @" +
                "Original_Tp_Addr2 OR @Original_Tp_Addr2 IS NULL AND Tp_Addr2 IS NULL) AND (Tp_Ad" +
                "dr3 = @Original_Tp_Addr3 OR @Original_Tp_Addr3 IS NULL AND Tp_Addr3 IS NULL) AND" +
                " (Tp_City = @Original_Tp_City OR @Original_Tp_City IS NULL AND Tp_City IS NULL) " +
                "AND (Tp_Name = @Original_Tp_Name OR @Original_Tp_Name IS NULL AND Tp_Name IS NUL" +
                "L) AND (Tp_State = @Original_Tp_State OR @Original_Tp_State IS NULL AND Tp_State" +
                " IS NULL) AND (Tp_Zip = @Original_Tp_Zip OR @Original_Tp_Zip IS NULL AND Tp_Zip " +
                "IS NULL) AND (Tset_Ctl_No = @Original_Tset_Ctl_No OR @Original_Tset_Ctl_No IS NU" +
                "LL AND Tset_Ctl_No IS NULL) AND (Tset_Ctl_No_Len = @Original_Tset_Ctl_No_Len OR " +
                "@Original_Tset_Ctl_No_Len IS NULL AND Tset_Ctl_No_Len IS NULL) AND (Van_Netwrk_I" +
                "d = @Original_Van_Netwrk_Id OR @Original_Van_Netwrk_Id IS NULL AND Van_Netwrk_Id" +
                " IS NULL); SELECT Tp_Id, Tp_Name, Tp_Addr1, Tp_Addr2, Tp_Addr3, Tp_City, Tp_Stat" +
                "e, Tp_Zip, Van_Netwrk_Id, Intchg_Hdr_Type, Auth_Qual, Auth_Info, Sec_Qual, Sec_I" +
                "nfo, Our_Intchg_Id_Qual, Our_Intchg_Id, Their_Intchg_Id_Qual, Their_Intchg_Id, I" +
                "ntchg_Std_Id, Intchg_Version, Stds_Version, Ack_Req, Status_Ind, Our_Appl_Id, Th" +
                "eir_Appl_Id, Func_Id_Code, Group_Ver_Id, Resp_Agency_Code, Elem_Sep, Seg_Term, S" +
                "ub_Elem_Sep, Intchg_Ctl_No, Func_Grp_Ctl_No, Tset_Ctl_No, Contact_Name, Contact_" +
                "Phone, Contact_Ext, Contact_Fax, Contact_Cellular, Contact_Email, Contact_Alt_Na" +
                "me, Contact_Alt_Phone, Contact_Alt_Ext, Contact_Alt_Fax, Contact_Alt_Cellular, C" +
                "ontact_Alt_Email, Outbound_File_Name, Mfg_Source, Tset_Ctl_No_Len, Intchg_Ctl_No" +
                "_Len, No_Of_Inc_Grps, Data_Intchg_Ctl_No, Data_Intchg_Date, Cat_In_Files FROM ED" +
                "I00100 WHERE (Tp_Id = @Tp_Id)";
            this.sqlUpdateCommand1.Connection = this.sqlCon;
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Tp_Id", System.Data.SqlDbType.VarChar, 10, "Tp_Id"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Tp_Name", System.Data.SqlDbType.VarChar, 35, "Tp_Name"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Tp_Addr1", System.Data.SqlDbType.VarChar, 30, "Tp_Addr1"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Tp_Addr2", System.Data.SqlDbType.VarChar, 30, "Tp_Addr2"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Tp_Addr3", System.Data.SqlDbType.VarChar, 30, "Tp_Addr3"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Tp_City", System.Data.SqlDbType.VarChar, 20, "Tp_City"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Tp_State", System.Data.SqlDbType.VarChar, 2, "Tp_State"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Tp_Zip", System.Data.SqlDbType.VarChar, 10, "Tp_Zip"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Van_Netwrk_Id", System.Data.SqlDbType.VarChar, 10, "Van_Netwrk_Id"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Intchg_Hdr_Type", System.Data.SqlDbType.VarChar, 5, "Intchg_Hdr_Type"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Auth_Qual", System.Data.SqlDbType.VarChar, 2, "Auth_Qual"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Auth_Info", System.Data.SqlDbType.VarChar, 10, "Auth_Info"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Sec_Qual", System.Data.SqlDbType.VarChar, 2, "Sec_Qual"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Sec_Info", System.Data.SqlDbType.VarChar, 10, "Sec_Info"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Our_Intchg_Id_Qual", System.Data.SqlDbType.VarChar, 2, "Our_Intchg_Id_Qual"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Our_Intchg_Id", System.Data.SqlDbType.VarChar, 15, "Our_Intchg_Id"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Their_Intchg_Id_Qual", System.Data.SqlDbType.VarChar, 2, "Their_Intchg_Id_Qual"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Their_Intchg_Id", System.Data.SqlDbType.VarChar, 15, "Their_Intchg_Id"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Intchg_Std_Id", System.Data.SqlDbType.VarChar, 1, "Intchg_Std_Id"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Intchg_Version", System.Data.SqlDbType.VarChar, 5, "Intchg_Version"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Stds_Version", System.Data.SqlDbType.VarChar, 6, "Stds_Version"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Ack_Req", System.Data.SqlDbType.VarChar, 1, "Ack_Req"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Status_Ind", System.Data.SqlDbType.VarChar, 1, "Status_Ind"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Our_Appl_Id", System.Data.SqlDbType.VarChar, 12, "Our_Appl_Id"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Their_Appl_Id", System.Data.SqlDbType.VarChar, 12, "Their_Appl_Id"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Func_Id_Code", System.Data.SqlDbType.VarChar, 2, "Func_Id_Code"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Group_Ver_Id", System.Data.SqlDbType.VarChar, 12, "Group_Ver_Id"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Resp_Agency_Code", System.Data.SqlDbType.VarChar, 2, "Resp_Agency_Code"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Elem_Sep", System.Data.SqlDbType.VarChar, 2147483647, "Elem_Sep"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Seg_Term", System.Data.SqlDbType.VarChar, 2147483647, "Seg_Term"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Sub_Elem_Sep", System.Data.SqlDbType.VarChar, 2147483647, "Sub_Elem_Sep"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Intchg_Ctl_No", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Intchg_Ctl_No", System.Data.DataRowVersion.Current, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Func_Grp_Ctl_No", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Func_Grp_Ctl_No", System.Data.DataRowVersion.Current, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Tset_Ctl_No", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Tset_Ctl_No", System.Data.DataRowVersion.Current, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Contact_Name", System.Data.SqlDbType.VarChar, 30, "Contact_Name"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Contact_Phone", System.Data.SqlDbType.VarChar, 10, "Contact_Phone"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Contact_Ext", System.Data.SqlDbType.VarChar, 5, "Contact_Ext"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Contact_Fax", System.Data.SqlDbType.VarChar, 10, "Contact_Fax"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Contact_Cellular", System.Data.SqlDbType.VarChar, 10, "Contact_Cellular"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Contact_Email", System.Data.SqlDbType.VarChar, 30, "Contact_Email"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Contact_Alt_Name", System.Data.SqlDbType.VarChar, 30, "Contact_Alt_Name"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Contact_Alt_Phone", System.Data.SqlDbType.VarChar, 10, "Contact_Alt_Phone"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Contact_Alt_Ext", System.Data.SqlDbType.VarChar, 10, "Contact_Alt_Ext"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Contact_Alt_Fax", System.Data.SqlDbType.VarChar, 10, "Contact_Alt_Fax"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Contact_Alt_Cellular", System.Data.SqlDbType.VarChar, 10, "Contact_Alt_Cellular"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Contact_Alt_Email", System.Data.SqlDbType.VarChar, 30, "Contact_Alt_Email"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Outbound_File_Name", System.Data.SqlDbType.VarChar, 10, "Outbound_File_Name"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Mfg_Source", System.Data.SqlDbType.VarChar, 15, "Mfg_Source"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Tset_Ctl_No_Len", System.Data.SqlDbType.Int, 4, "Tset_Ctl_No_Len"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Intchg_Ctl_No_Len", System.Data.SqlDbType.Int, 4, "Intchg_Ctl_No_Len"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@No_Of_Inc_Grps", System.Data.SqlDbType.Int, 4, "No_Of_Inc_Grps"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Data_Intchg_Ctl_No", System.Data.SqlDbType.Int, 4, "Data_Intchg_Ctl_No"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Data_Intchg_Date", System.Data.SqlDbType.VarChar, 2147483647, "Data_Intchg_Date"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Cat_In_Files", System.Data.SqlDbType.VarChar, 1, "Cat_In_Files"));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Tp_Id", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Tp_Id", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Ack_Req", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Ack_Req", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Auth_Info", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Auth_Info", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Auth_Qual", System.Data.SqlDbType.VarChar, 2, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Auth_Qual", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Cat_In_Files", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Cat_In_Files", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Contact_Alt_Cellular", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Contact_Alt_Cellular", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Contact_Alt_Email", System.Data.SqlDbType.VarChar, 30, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Contact_Alt_Email", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Contact_Alt_Ext", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Contact_Alt_Ext", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Contact_Alt_Fax", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Contact_Alt_Fax", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Contact_Alt_Name", System.Data.SqlDbType.VarChar, 30, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Contact_Alt_Name", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Contact_Alt_Phone", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Contact_Alt_Phone", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Contact_Cellular", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Contact_Cellular", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Contact_Email", System.Data.SqlDbType.VarChar, 30, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Contact_Email", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Contact_Ext", System.Data.SqlDbType.VarChar, 5, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Contact_Ext", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Contact_Fax", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Contact_Fax", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Contact_Name", System.Data.SqlDbType.VarChar, 30, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Contact_Name", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Contact_Phone", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Contact_Phone", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Data_Intchg_Ctl_No", System.Data.SqlDbType.Int, 4, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Data_Intchg_Ctl_No", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Func_Grp_Ctl_No", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Func_Grp_Ctl_No", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Func_Id_Code", System.Data.SqlDbType.VarChar, 2, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Func_Id_Code", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Group_Ver_Id", System.Data.SqlDbType.VarChar, 12, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Group_Ver_Id", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Intchg_Ctl_No", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Intchg_Ctl_No", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Intchg_Ctl_No_Len", System.Data.SqlDbType.Int, 4, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Intchg_Ctl_No_Len", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Intchg_Hdr_Type", System.Data.SqlDbType.VarChar, 5, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Intchg_Hdr_Type", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Intchg_Std_Id", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Intchg_Std_Id", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Intchg_Version", System.Data.SqlDbType.VarChar, 5, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Intchg_Version", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Mfg_Source", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Mfg_Source", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_No_Of_Inc_Grps", System.Data.SqlDbType.Int, 4, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "No_Of_Inc_Grps", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Our_Appl_Id", System.Data.SqlDbType.VarChar, 12, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Our_Appl_Id", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Our_Intchg_Id", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Our_Intchg_Id", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Our_Intchg_Id_Qual", System.Data.SqlDbType.VarChar, 2, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Our_Intchg_Id_Qual", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Outbound_File_Name", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Outbound_File_Name", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Resp_Agency_Code", System.Data.SqlDbType.VarChar, 2, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Resp_Agency_Code", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Sec_Info", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Sec_Info", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Sec_Qual", System.Data.SqlDbType.VarChar, 2, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Sec_Qual", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Status_Ind", System.Data.SqlDbType.VarChar, 1, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Status_Ind", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Stds_Version", System.Data.SqlDbType.VarChar, 6, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Stds_Version", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Their_Appl_Id", System.Data.SqlDbType.VarChar, 12, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Their_Appl_Id", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Their_Intchg_Id", System.Data.SqlDbType.VarChar, 15, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Their_Intchg_Id", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Their_Intchg_Id_Qual", System.Data.SqlDbType.VarChar, 2, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Their_Intchg_Id_Qual", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Tp_Addr1", System.Data.SqlDbType.VarChar, 30, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Tp_Addr1", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Tp_Addr2", System.Data.SqlDbType.VarChar, 30, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Tp_Addr2", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Tp_Addr3", System.Data.SqlDbType.VarChar, 30, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Tp_Addr3", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Tp_City", System.Data.SqlDbType.VarChar, 20, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Tp_City", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Tp_Name", System.Data.SqlDbType.VarChar, 35, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Tp_Name", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Tp_State", System.Data.SqlDbType.VarChar, 2, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Tp_State", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Tp_Zip", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Tp_Zip", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Tset_Ctl_No", System.Data.SqlDbType.Decimal, 9, System.Data.ParameterDirection.Input, false, ((System.Byte)(18)), ((System.Byte)(0)), "Tset_Ctl_No", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Tset_Ctl_No_Len", System.Data.SqlDbType.Int, 4, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Tset_Ctl_No_Len", System.Data.DataRowVersion.Original, null));
            this.sqlUpdateCommand1.Parameters.Add(new System.Data.SqlClient.SqlParameter("@Original_Van_Netwrk_Id", System.Data.SqlDbType.VarChar, 10, System.Data.ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), "Van_Netwrk_Id", System.Data.DataRowVersion.Original, null));
            // 
            // dsTp1
            // 
            this.dsTp1.DataSetName = "dsTp";
            this.dsTp1.Locale = new System.Globalization.CultureInfo("en-US");
            ((System.ComponentModel.ISupportInitialize)(this.dsTp1)).EndInit();

        }
        #endregion


        private void btnLast_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            try
            {
                if (this.dsTp1.EDI00100.Count > 0)
                {
                    this.PagePosition = this.dsTp1.EDI00100.Count - 1;
                    ViewState["pagePosition"] = this.PagePosition;
                    BindPage();
                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }


        private void btnPrevious_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            try
            {
                if (this.dsTp1.EDI00100.Count > 0)
                {
                    if (this.PagePosition > 0)
                    {
                        this.PagePosition--;
                        ViewState["pagePosition"] = this.PagePosition;
                        BindPage();
                    }
                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }


        private void btnNext_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            try
            {
                if (this.dsTp1.EDI00100.Count > 0)
                {
                    if (this.PagePosition < this.dsTp1.EDI00100.Count - 2)
                        this.PagePosition++;
                    else
                        this.PagePosition = this.dsTp1.EDI00100.Count - 1;

                    ViewState["pagePosition"] = this.PagePosition;
                    BindPage();
                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }


        private void btnFirst_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            try
            {
                if (this.dsTp1.EDI00100.Count > 0)
                {
                    this.PagePosition = 0;
                    ViewState["pagePosition"] = this.PagePosition;
                    BindPage();
                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }


        private void btnClear_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            changeTextBoxes(tblMain, "Clear");
        }


        private void changeTextBoxes(Control control, String parm)
        {
            try
            {
                foreach (Control cnt in control.Controls)
                {
                    if (cnt.GetType().ToString().Equals("System.Web.UI.WebControls.TextBox"))
                    {
                        TextBox tb = (TextBox)cnt;
                        if (parm.Equals("Clear"))
                            tb.Text = "";
                        if (parm.Equals("ReadOnlyFalse"))
                            tb.ReadOnly = false;
                        if (parm.Equals("ReadOnlyTrue"))
                            tb.ReadOnly = true;
                    }
                    else
                    {
                        changeTextBoxes(cnt, parm);
                    }
                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }


        private void btnSave_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            if (!Page.IsValid)
                return;

            try
            {
                DataRow dr = dsTp1.Tables["EDI00100"].Rows.Find(txtTp.Text);
                if (dr != null)
                {
                    dr.BeginEdit();
                    setDataRow(dr);
                    dr.EndEdit();
                    DataSet dataSetChanged = dsTp1.GetChanges(DataRowState.Modified);

                    if (!dataSetChanged.HasErrors)
                    {
                        daTp.Update(dataSetChanged, "EDI00100");
                        dsTp1.AcceptChanges();
                        ViewState["dsTp"] = this.dsTp1;
                        CreateEdiDirectory();
                    }
                    else
                    {
                        dsTp1.RejectChanges();
                        lblError.Text = "Unable process your request!";
                    }
                }
                else
                {
                    dr = dsTp1.Tables["EDI00100"].NewRow();
                    setDataRow(dr);
                    try
                    {
                        dsTp1.Tables["EDI00100"].Rows.Add(dr);
                        daTp.Update(dsTp1, "EDI00100");
                        dsTp1.AcceptChanges();
                        ViewState["dsTp"] = this.dsTp1;
                        CreateEdiDirectory();
                    }
                    catch
                    {
                        dsTp1.RejectChanges();
                        lblError.Text = "Unable process your request!";
                    }
                }

                // UpdateOsi20160();       // sam 9/3/2013 added to update OSI20160 from OSI20120 if HONDA/PLEX
                // serial numbers were not scanned or missing from OSI20160.
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        private void CreateEdiDirectory()
        {
            try
            {
                string path = GetTpPath(txtTp.Text.Trim());
                if (path.Length != 0)
                {
                    string inPath = string.Format(@"{0}\Inbox", path);
                    string outPath = string.Format(@"{0}\Outbox", path);

                    if (!Directory.Exists(inPath))
                        Directory.CreateDirectory(inPath);
                    if (!Directory.Exists(outPath))
                        Directory.CreateDirectory(outPath);
                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }
        private void DeleteEdiDirectory()
        {
            try
            {
                string path = GetTpPath(txtTp.Text.Trim());
                if (path.Length != 0 && Directory.Exists(path))
                    Directory.Delete(path, true);
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }
        private string GetTpPath(string tp)
        {
            if (tp.Length > 0)
            {
                tp = tp.Substring(0, 1).ToUpper() + tp.Substring(1).ToLower();
                return string.Format(@"{0}\EdiDocs\{1}Docs", Server.MapPath("~"), tp);
            }
            return string.Empty;
        }
        private void setDataRow(DataRow dr)
        {
            try
            {
                dr["Tp_Id"] = txtTp.Text;
                dr["Intchg_Hdr_Type"] = txtType.Text;
                dr["Van_Netwrk_Id"] = txtVan.Text;
                dr["Tp_Name"] = txtName.Text;
                dr["Auth_Qual"] = txtAuthQual.Text;
                dr["Auth_Info"] = txtAuthInfo.Text;
                dr["Tp_Addr1"] = txtAddr1.Text;
                dr["Sec_Qual"] = txtSecQual.Text;
                dr["Sec_Info"] = txtSecInfo.Text;
                dr["Tp_Addr2"] = txtAddr2.Text;
                dr["Tp_Addr3"] = txtAddr3.Text;
                dr["Tp_City"] = txtCity.Text;
                dr["Tp_State"] = txtState.Text;
                dr["Tp_Zip"] = txtZip.Text;
                dr["Intchg_Std_Id"] = txtIntchgStdId.Text;
                dr["Intchg_Version"] = txtIntchgVersion.Text;
                dr["Ack_Req"] = txtAckReq.Text;
                dr["Status_Ind"] = txtStatusInd.Text;
                dr["Resp_Agency_Code"] = txtRespAgencyCode.Text;
                dr["Elem_Sep"] = txtElemSep.Text;
                dr["Seg_Term"] = txtSegTerm.Text;
                dr["Sub_Elem_Sep"] = txtSubElemSep.Text;
                dr["Our_Intchg_Id_Qual"] = txtOurIntchgIdQual.Text;
                dr["Their_Intchg_Id_Qual"] = txtTheirIntchgIdQual.Text;
                dr["Our_Intchg_Id"] = txtOurIntchgId.Text;
                dr["Their_Intchg_Id"] = txtTheirIntchgId.Text;
                dr["Our_Appl_Id"] = txtOurApplId.Text;
                dr["Their_Appl_Id"] = txtTheirApplId.Text;
                dr["Outbound_File_Name"] = OutboundFileName.Text;
                dr["Mfg_Source"] = txtMfgSource.Text.Trim();
                dr["Data_Intchg_Date"] = DataIntchgDate.Text;
                dr["Cat_In_Files"] = CatInFiles.SelectedValue.Trim();

                SetNumericField(dr, "Intchg_Ctl_No", txtIntchgCtlNo.Text.Trim(), "decimal");
                SetNumericField(dr, "Func_Grp_Ctl_No", txtFuncGrpCtlNo.Text.Trim(), "decimal");
                SetNumericField(dr, "Tset_Ctl_No", TsetCtlNo.Text.Trim(), "decimal");
                SetNumericField(dr, "Tset_Ctl_No_Len", TsetCtlNoLen.Text.Trim(), "int");
                SetNumericField(dr, "Intchg_Ctl_No_Len", IntchgCtlNoLen.Text.Trim(), "int");
                SetNumericField(dr, "No_Of_Inc_Grps", NoOfIncGrps.Text.Trim(), "int");
                SetNumericField(dr, "Data_Intchg_Ctl_No", DataIntchgCtlNo.Text.Trim(), "int");
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        private void SetNumericField(DataRow dr, string field, string val, string type)
        {
            try
            {
                if (IsNumber(val))
                {
                    if (type == "decimal")
                    {
                        decimal d = decimal.Parse(val);
                        if (d >= 0)
                            dr[field] = d;
                    }
                    else
                    {
                        int i = int.Parse(val);
                        if (i >= -1)
                            dr[field] = i;
                    }
                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        public bool IsNumber(string s)
        {
            if (s != null && s.Trim() != "")
            {
                char[] arr = s.ToCharArray();
                for (int i = 0; i < arr.Length; i++)
                {
                    if (!char.IsNumber(arr[i]) && (i != 0 || arr[i] != '-'))
                        return false;
                }
            }
            else
                return false;
            return true;
        }

        private void btnDelete_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            if (this.dsTp1.EDI00100.Count < 1)
                return;

            dsTp1.Tables["EDI00100"].Rows.Find(txtTp.Text).Delete();
            try
            {
                daTp.Update(dsTp1, "EDI00100");
                dsTp1.AcceptChanges();
                ViewState["dsTp"] = this.dsTp1;

                DeleteEdiDirectory();
                changeTextBoxes(tblMain, "Clear");

                if (this.dsTp1.EDI00100.Count > 0)
                {
                    if (this.PagePosition > this.dsTp1.EDI00100.Count - 1)
                        this.PagePosition = this.dsTp1.EDI00100.Count - 1;

                }
                else
                {
                    this.PagePosition = 0;
                }
                ViewState["pagePosition"] = this.PagePosition;
                BindPage();
            }
            catch (Exception ex)
            {
                dsTp1.RejectChanges();
                lblError.Text = "Unable process your request!";
                ObjMasterClass.WriteLogToFile(ex);

            }
        }

        //***************************************************************************************************************	

        protected void txtTp_TextChanged(object sender, System.EventArgs e)
        {
            try
            {
                string saveTp = txtTp.Text;
                changeTextBoxes(tblMain, "Clear");
                txtTp.Text = saveTp;

                if (this.dsTp1.EDI00100.Count > 0)
                {
                    if (txtTp.Text != null && txtTp.Text != "")
                    {
                        for (int i = 0; i < this.dsTp1.EDI00100.Count; i++)
                        {
                            DataRow dr = dsTp1.Tables["EDI00100"].Rows.Find(txtTp.Text);
                            if (dr != null && dr.Equals(this.dsTp1.Tables["EDI00100"].DefaultView[i].Row) && i != this.PagePosition)
                            {
                                this.PagePosition = i;
                                ViewState["pagePosition"] = this.PagePosition;
                                BindPage();
                            }
                        }
                    }
                }
                if (!IsStartupScriptRegistered("Focus"))
                    RegisterStartupScript("Focus", Vit.SetFocus("txtType"));
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }
    }
}