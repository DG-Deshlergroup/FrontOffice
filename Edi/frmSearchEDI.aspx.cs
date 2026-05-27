 

using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using FrontOffice.Edi;
using System.Data;
using System.Data.SqlClient;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Text;
using System.Web.SessionState;
using System.Web.UI.HtmlControls;
using FrontOffice.Components;
using FrontOffice.Edi.Components;
using System.Text.RegularExpressions;
using FrontOffice.Edi.Reports;

    public partial class Edi_frmSearchEDI : System.Web.UI.Page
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
        public string sql;
        byte nextByte = 0;
        StringBuilder fileData = new StringBuilder();
        private string _path;
        private string _fileName;
        private string _tpId;
        DataTable dt = new DataTable();

        string trading_Partner = "";
        string plant = "";
        string part = "";
        MatchCollection match;
        string regexExpr = "";
        List<string> fileArray = new List<string>();

        protected ArrayList selFileId = new ArrayList();

        protected DataTable TpColumns
        {
            set
            {
                ViewState["_tpColumns"] = value;
            }
            get
            {
                return (DataTable)ViewState["_tpColumns"];
            }
        }
        protected DataTable ColumnNames
        {
            set
            {
                ViewState["_columnNames"] = value;
            }
            get
            {
                return (DataTable)ViewState["_columnNames"];
            }
        }
        protected ArrayList ColumnNamesList
        {
            set
            {
                ViewState["_columnNamesList"] = value;
            }
            get
            {
                return (ArrayList)ViewState["_columnNamesList"];
            }
        }
        protected ArrayList TradingPartnersList
        {
            set
            {
                ViewState["_tradingPartnersList"] = value;
            }
            get
            {
                return (ArrayList)ViewState["_tradingPartnersList"];
            }
        }

        protected string Mode
        {
            set
            {
                ViewState["_mode"] = value;
            }
            get
            {
                return (string)ViewState["_mode"];
            }
        }

        private string buildSql()
        {
            trading_Partner = TpId.SelectedValue;

            DateTime fromDate = Convert.ToDateTime(txtFromDate.Text);
            DateTime toDate = Convert.ToDateTime(txtToDate.Text);

            if (trading_Partner == "-Select One-")
            {
                sql = "SELECT File_Id,Tp_Id,File_Name,File_Data,Rec_Date FROM EDI10000 WHERE Rec_Date Between '" + fromDate + "' and '" + toDate + "'";
            }
            else
            {
                sql = "SELECT File_Id,Tp_Id,File_Name,File_Data,Rec_Date FROM EDI10000 WHERE Tp_Id='" + trading_Partner + "' and Rec_Date Between '" + fromDate + "' and '" + toDate + "'";
            }

            return sql;
        }

        protected string DataGridItemFileId(DataGridItem dgItem)
        {
            //HyperLink hl = (HyperLink) dgItem.Cells[2].Controls[0];
            //HyperLink hl = (HyperLink)dgItem.Cells[3].FindControl("File Link");
            //if (hl != null)
            //{
            //    string[] s = hl.NavigateUrl.Split(new Char[] { '=' });
            //    if (s.Length > 1)
            //        return s[1].Trim();
            //}

            string fileId = dgItem.Cells[1].Text;
            if (fileId != null)
                return fileId;
            else
            return "";
        }

        protected void SaveSelection()
        {
            try
            {
                for (int i = 0; i < dgSearchEDI.Items.Count; i++)
                {
                    ListItemType itemType = dgSearchEDI.Items[i].ItemType;
                    if (itemType.Equals(ListItemType.Item) || itemType.Equals(ListItemType.AlternatingItem))
                    {
                        string fileId = DataGridItemFileId(dgSearchEDI.Items[i]);
                        if (fileId != "")
                        {
                            CheckBox cb = (CheckBox)dgSearchEDI.Items[i].Cells[0].FindControl("chbSelect");
                           // int index = selFileId.IndexOf(fileId);
                            if (cb.Checked)
                            {
                             //   if (index < 0)
                                    selFileId.Add(fileId);
                            }
                            //else
                            //{
                            //    if (index >= 0)
                            //        selFileId.Remove(fileId);
                            //}
                        }
                    }
                }
                if (selFileId!=null)
                ViewState["selFileId"] = selFileId;
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        private void InboundConvertXmlEDIConvert()
        {
            //get selected fileId from dgSearchEDI
            SaveSelection();

            if (selFileId.Count > 0)
            {
                //				string updateOsi = System.Configuration.ConfigurationSettings.AppSettings["Integrated"];
                //				if(updateOsi == "Y")
                //					InboundConvertXmlOsi.EDIConvert(selFileId, Server.MapPath(Request.ApplicationPath));
                //				else

                InboundConvertXml.EDIConvert(selFileId, Server.MapPath(Request.ApplicationPath),string.Empty);


                // sam added section to write to text file for Feblo Nexteer & GM 3/23/2012
                string tp1 = "";
                bool nxtFlg = false;            // Nexteer for Feblo
                bool gmFlg = false;            // GM for Feblo
                bool satFlg = false;            // Saturn for Feblo

                foreach (string fid in selFileId)           // search thru all selected TPs for NEXTEER
                {
                    string sql = "SELECT Tp_Id FROM EDI10000 WHERE File_Id = " + fid;
                    tp1 = Vit.GetScalar(sql);

                    if (tp1 == "NEXTEER")
                        nxtFlg = true;

                    if (tp1 == "GM")
                        gmFlg = true;

                    if (tp1 == "SATURN")
                        satFlg = true;
                }

                if (nxtFlg)
                    //ConvertNexteerXmlToText.XmlFileToText(Server.MapPath(Request.ApplicationPath));
                    ConvertNxtrX12XmlToText.ConvertXmlToTextFile(Server.MapPath(Request.ApplicationPath));

                if (gmFlg)
                    ConvertGmXmlToText.XmlFileToText(Server.MapPath(Request.ApplicationPath));

                //if (satFlg)
                //ConvertSaturnXmlToText.XmlFileToText(Server.MapPath(Request.ApplicationPath));

                ////  sam...end of section
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {

            this.Form.Action = Request.RawUrl;

            if (!IsPostBack)
            {
                selFileId = (ViewState["selFileId"] != null) ? (ArrayList)ViewState["selFileId"] : new ArrayList();

                Mode = "SAVE";
                try
                {
                    ColumnNames = Vit.GetDataRecords("SELECT * FROM EDI00105");
                    ColumnNamesList = new ArrayList();

                    foreach (DataRow dr in ColumnNames.Rows)
                    {
                        if (ColumnNamesList.Count == 0)
                            ColumnNamesList.Add("-Select One-");
                        ColumnNamesList.Add(Vit.GetFieldValue(dr, "Column_Name"));
                    }

                    TradingPartnersList = Vit.getArrayList("SELECT Tp_Id FROM EDI00100", "-Select One-");
                    TpId.DataBind();
                }
                catch (Exception ex)
                {
                    ObjMasterClass.WriteLogToFile(ex);
                }
            }
            headerTitle.InnerHtml = "FrontOffice - <a href='../Home.aspx' class='lnkhover'>Home</a> > <a href='frminmanual.aspx' class='lnkhover'>EDI Processing</a> > Search";
            string returnURL = System.Configuration.ConfigurationSettings.AppSettings["frmSearchEDI"];
            HttpContext.Current.Session["returnURL"] = returnURL;
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            dt.Clear();
            lblRecordCount.Visible = false;
            dgSearchEDI.PagerStyle.Visible = true;
            if (txtFromDate.Text != "" && txtToDate.Text != "")
            {
                lblError.Text = "";
                lblError.Visible = false;
            }
            if (txtFromDate.Text == "" || txtToDate.Text == "")
            {
                lblError.Text = "Invalid Date range!";
                lblError.Visible = true;
                //return;
            }
            else
            {
                lblNoRecord.Text = "";
                lblNoRecord.Visible = false;
                //System.Threading.Thread.Sleep(3000);
                sql = buildSql();
                SqlDataReader dr;
                SqlConnection con = new SqlConnection(System.Configuration.ConfigurationSettings.AppSettings["cn.ConnectionString"]);
                SqlCommand cmd = new SqlCommand(sql, con);
                con.Open();
                dr = cmd.ExecuteReader();

                plant = txtPlant.Text;
                string plantExpr1 = "N1~ST~~92~";
                string plantExpr2 = "NAD\\+ST\\+";
                part = txtPart.Text;
                string partExpr = "LIN~~BP~";
                int count = 0;
               
                dt.Columns.Add("File Id");
                dt.Columns.Add("File Name");
                dt.Columns.Add("File Link");
                dt.Columns.Add("Rec Date");
                dt.Columns.Add("Plant");
                dt.Columns.Add("Part");
               

                if (plant == "" && part == "")
                {
                    while (dr.Read())
                    {
                        
                        string fileName = Convert.ToString(dr["File_Name"]);
                        string fileid = Convert.ToString(dr["File_Id"]);
                        string RecDate = Convert.ToString(dr["Rec_Date"]);

                        DataRow row = dt.NewRow();

                        byte[] b = (byte[])dr["File_Data"];
                        ASCIIEncoding AE = new ASCIIEncoding();
                        string fileData = AE.GetString(b);

                        count++;

                        dt.Rows.Add(fileid, fileName, fileName, RecDate);         
                        
                    }
                    
                    DataView dv = dt.DefaultView;
                    dv.Sort = "File Id";
                    dt = dv.ToTable();
                    ViewState["data"] = dt;
                        dgSearchEDI.DataSource = dt;

                        dgSearchEDI.DataBind();

                        if (count == 0)
                        {
                            lblNoRecord.Text = "No record found !";
                            lblNoRecord.Visible = true;
                            dgSearchEDI.PagerStyle.Visible = false;                          

                        }
                        else 
                        {
                            lblRecordCount.Text = "Total number of records : " + count;
                            lblRecordCount.Font.Bold = true;
                           lblRecordCount.Visible = true;
                        }
                }

                else if (plant != "" && part == "")
                {
                     while (dr.Read())
                    {

                        byte[] b = (byte[])dr["File_Data"];
                        ASCIIEncoding AE = new ASCIIEncoding();
                        string fileData = AE.GetString(b);

                        string fileid = Convert.ToString(dr["File_Id"]);
                        string RecDate = Convert.ToString(dr["Rec_Date"]);

                        Regex objRegex1 = new Regex(plantExpr1 + plant);
                        Regex objRegex2 = new Regex(plantExpr2 + plant);    //For NAD segment

                        Match objMatch1 = objRegex1.Match(fileData);
                        Match objMatch2 = objRegex2.Match(fileData);


                        if (objMatch1.Success||objMatch2.Success)
                        {
                            
                            string fileName = Convert.ToString(dr["File_Name"]);
                         
                             count++;
                             DataRow row = dt.NewRow();
                             dt.Rows.Add(fileid, fileName, fileName, RecDate, plant);
                        }

                    }
                     DataView dv = dt.DefaultView;
                     dv.Sort = "File Id";
                     dt = dv.ToTable();
                     ViewState["data"] = dt;
                     dgSearchEDI.DataSource = dt;
                    dgSearchEDI.DataBind();
                    if (count == 0)
                    {
                        lblNoRecord.Text = "No record found..";
                        lblNoRecord.Visible = true;
                        dgSearchEDI.PagerStyle.Visible = false;
                    }
                    else
                    {
                        lblRecordCount.Text = "Total number of records : " + count;
                        lblRecordCount.Font.Bold = true;
                        lblRecordCount.Visible = true;
                    }

                }


                else if (plant == "" && part != "")
                {
                    while (dr.Read())
                    {
        
                        byte[] b = (byte[])dr["File_Data"];
                        ASCIIEncoding AE = new ASCIIEncoding();
                        string fileData = AE.GetString(b);

                        string fileid = Convert.ToString(dr["File_Id"]);
                        string RecDate = Convert.ToString(dr["Rec_Date"]);

                        Regex objRegex = new Regex(partExpr + part);
                        Match objMatch = objRegex.Match(fileData);

                        if (objMatch.Success)
                        {
                           
                            string fileName = Convert.ToString(dr["File_Name"]);
  
                            count++;
                            DataRow row = dt.NewRow();
                            dt.Rows.Add(fileid, fileName, fileName, RecDate, "", part);
                        }

                    }
                    DataView dv = dt.DefaultView;
                    dv.Sort = "File Id";
                    dt = dv.ToTable();
                    ViewState["data"] = dt;
                    dgSearchEDI.DataSource = dt;
                    dgSearchEDI.DataBind();
                  
                    if (count == 0)
                    {
                        lblNoRecord.Text = "No record found..";
                        lblNoRecord.Visible = true;
                        dgSearchEDI.PagerStyle.Visible = false;
                    }
                    else
                    {
                        lblRecordCount.Text = "Total number of records : " + count;
                        lblRecordCount.Font.Bold = true;
                        lblRecordCount.Visible = true;
                    }
                }


                else if (plant != "" && part != "")
                {
                    while (dr.Read())
                    {

                        byte[] b = (byte[])dr["File_Data"];
                        ASCIIEncoding AE = new ASCIIEncoding();
                        string fileData = AE.GetString(b);

                        string fileid = Convert.ToString(dr["File_Id"]);
                        string RecDate = Convert.ToString(dr["Rec_Date"]);

                        Regex objRegexPlant1 = new Regex(plantExpr1 + plant);
                        Match objMatchPlant1 = objRegexPlant1.Match(fileData);
                        Regex objRegexPlant2 = new Regex(plantExpr2 + plant);   //For NAD Segment
                        Match objMatchPlant2 = objRegexPlant2.Match(fileData);

                        Regex objRegexPart = new Regex(partExpr + part);
                        Match objMatchPart = objRegexPart.Match(fileData);

                        if ((objMatchPlant1.Success||objMatchPlant2.Success) && objMatchPart.Success)
                        {
                          
                            string fileName = Convert.ToString(dr["File_Name"]);
                  
                            count++;
                            DataRow row = dt.NewRow();
                            dt.Rows.Add(fileid, fileName, fileName, RecDate, plant, part);
                        }

                    }
                    DataView dv = dt.DefaultView;
                    dv.Sort = "File Id";
                    dt = dv.ToTable();
                    ViewState["data"] = dt;
                    dgSearchEDI.DataSource = dt;
                    dgSearchEDI.DataBind();
                
                    if (count == 0)
                    {
                        lblNoRecord.Text = "No record found..";
                        lblNoRecord.Visible = true;
                        dgSearchEDI.PagerStyle.Visible = false;
                    }
                    else
                    {
                        lblRecordCount.Text = "Total number of records : " + count;
                        lblRecordCount.Font.Bold = true;
                        lblRecordCount.Visible = true;
                    }
                }

            }
        }
       
        protected void ImageButton1_Click(object sender, ImageClickEventArgs e)
        {
            lblError.Text = "";
           
            lblNoRecord.Text = "";
           
            txtFromDate.Text = "";
            txtToDate.Text = "";
            txtPlant.Text = "";
            txtPart.Text = "";
            this.TpId.ClearSelection();

            lblRecordCount.Text = "";
            lblRecordCount.Visible = false;

            dt.Clear();
            dgSearchEDI.DataSource = dt;
            dgSearchEDI.CurrentPageIndex = 0;
            dgSearchEDI.DataBind();

            dgSearchEDI.PagerStyle.Visible = false;
        }

        protected void dgSearchEDI_PageIndexChanged(object source, DataGridPageChangedEventArgs e)
        {
            
                dgSearchEDI.CurrentPageIndex = e.NewPageIndex;
            
               
                dt = (DataTable)ViewState["data"];
                dgSearchEDI.DataSource = dt;
                dgSearchEDI.DataBind();

        }
        protected void btnProcess_Click(object sender, EventArgs e)
        {
            if (!IsValid)
                return;

            try
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "showloader", "ShowLoader();", true);

                //TODO:Remove the 'Reports Only' item from checkboxList control
                for (int i = 0; i < chkbl.Items.Count; i++)
                {
                    if (chkbl.Items[i].Value.ToLower() == "r")
                    {
                        chkbl.Items.RemoveAt(i);

                    }
                }
                btnContinue.Attributes.Remove("disabled");
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "showconfirmpopup", "DisplayConfirmModalPopup('1');", true);
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
          
            //FrontOffice.Edi.frminmanual objform = new frminmanual();
            //objform.btnProcess_Click(null, new EventArgs());
        }
        protected void btnContinue_Click(object sender, EventArgs e)
        {
            btnContinue.Attributes["disabled"] = "disabled";
            string updateOsi = System.Configuration.ConfigurationSettings.AppSettings["Integrated"];
            string updateSop = System.Configuration.ConfigurationSettings.AppSettings["GpIntegration"];
            ConfigFile config = new ConfigFile(Server.MapPath(Request.ApplicationPath) + "\\Web.config");
            bool isToOverrideEDI = false;

            //TODO: To check the condition whether to update OSI tables by Vishal 13/08/2018
            foreach (ListItem item in chkbl.Items)
            {
                if (item.Value.ToLower() == "o" && item.Selected == true)
                {
                    isToOverrideEDI = true;
                    item.Selected = false;
                }
            }

            //TODO:This condition is added to confirm whether EDI data needs override
            if (isToOverrideEDI)
            {
                config.SetAppSetting("Integrated", "Y");
                config.SetAppSetting("GpIntegration", "Y");
                config = null;
            }
            else
            {
                config.SetAppSetting("Integrated", "N");
                config.SetAppSetting("GpIntegration", "N");
                config = null;
            }

            //TODO:This condition is added to check whether 'Process' button is clicked or 'Process & Generate Reports' 
            //button is clicked and added its respective functionality. 
            if (hdnIsProcessClicked.Value == "1")
            {
                InboundConvertXmlEDIConvert();
                //GetSelection();    
                    
              // Page_Load(null, new EventArgs());
                clearDataGridSelection();
                hdnIsProcessClicked.Value = "0";
            }
            else
            {
                if (!string.IsNullOrEmpty(hdnGetFileId.Value) && hdnGetFileId.Value != "0")
                {
                    selFileId.Add(hdnGetFileId.Value);
                    InboundConvertXmlEDIConvert();
                    //GetSelection();
                    Page_Load(null, new EventArgs());
                    hdnTransSetList.Value = FrontOfficeTransactionSetList.GetTransactioSetList(hdnGetFileId.Value); //List of Transaction Set
                    hdnGetFileId.Value = "0";
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "hideLoader", "HideLoader();", true);
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "displayModal", "DisplayModal();", true);
                }
            }
            ConfigFile configNew = new ConfigFile(Server.MapPath(Request.ApplicationPath) + "\\Web.config");
            configNew.SetAppSetting("Integrated", updateOsi);
            configNew.SetAppSetting("GpIntegration", updateSop);
            configNew = null;
        
        }

        private void clearDataGridSelection()
        {
            for (int i = 0; i < dgSearchEDI.Items.Count; i++)
            {
                ListItemType itemType = dgSearchEDI.Items[i].ItemType;
                if (itemType.Equals(ListItemType.Item) || itemType.Equals(ListItemType.AlternatingItem))
                {

                    CheckBox cb = (CheckBox)dgSearchEDI.Items[i].Cells[0].FindControl("chbSelect");

                    if (cb.Checked)
                    {
                        cb.Checked = false;
                    }

                }
            }
        }
}

