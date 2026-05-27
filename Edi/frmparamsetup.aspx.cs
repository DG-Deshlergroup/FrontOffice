using System;
using System.Collections.Specialized;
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
using FrontOffice.Components;
using System.IO;
using System.Configuration;
using System.Web.Configuration;

namespace FrontOffice.Edi
{
    public partial class frmparamsetup : System.Web.UI.Page
    {
        MasterClass ObjMasterClass = new MasterClass();
        FrontOffice.UserControl.Setpasswords ObjSetpasswords = new FrontOffice.UserControl.Setpasswords();

        protected void Page_Load(object sender, System.EventArgs e)
        {
            this.Form.Action = Request.RawUrl;

            if (!IsPostBack)
            {
                string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Web.config");
                FileInfo file = new FileInfo(path);
                if ((file.Attributes & FileAttributes.ReadOnly) != 0)
                    file.Attributes = FileAttributes.Normal;

                GetApplicationSetting();
            }

            headerTitle.InnerHtml = "FrontOffice - <a href='../Home.aspx' class='lnkhover'>Home</a> > <a href='frmparamsetup.aspx' class='lnkhover'>EDI System Setup</a> > Parameters";
            //lnkEDI.Attributes.Add("Style", "border-radius:5px;background-color:#0E469F;box-shadow:0 1px 2px 0 rgba(0, 0, 0, 0.7);font-weight:bold;font-size:13px;");
            //ulEDI.Attributes.Add("Style", "display:block;");
            //EDI.Attributes.Add("class", "arrow-up active");
            string returnURL = System.Configuration.ConfigurationSettings.AppSettings["parameters"];
            HttpContext.Current.Session["returnURL"] = returnURL;
        }

        private void GetApplicationSetting()
        {
            ConfigFile config = new ConfigFile(Server.MapPath(Request.ApplicationPath) + "\\Web.config");

            try
            {
                string con = config.GetAppSetting("cn.ConnectionString");
                if (con != null)
                {
                    string[] conItems = con.Split(new char[] { ';' });
                    foreach (string item in conItems)
                    {
                        string[] itemPair = item.Split(new char[] { '=' });

                        SetForm(itemPair[0].Trim(), itemPair[1].Trim());
                    }
                }

                SetTextBoxValue(config, TextBoxContactUsEmail, "ContactUsEmail");
                SetTextBoxValue(config, ReceiveEdiEmail, "ReceiveEdiEmail");
                SetTextBoxValue(config, OutgoingEmailDomain, "OutgoingEmailDomain");

                SetCheckBoxValue(config, Integrated, "Integrated");
                SetCheckBoxValue(config, GpIntegration, "GpIntegration");           // sam for SOP 
                SetCheckBoxValue(config, AsnValidation, "AsnEntryValidation");
                SetRadioListValue(config, IntegratedComm, "IntegratedCommunication");

                ShowHideIntegratedCommunication();

                config = null;
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }
        private void SetTextBoxValue(ConfigFile config, TextBox tb, string settingName)
        {
            string val = config.GetAppSetting(settingName);
            if (val != null)
            {
                tb.Text = val.Trim();
            }
        }
        private void SetDropDownListValue(ConfigFile config, DropDownList ddl, string settingName)
        {
            try
            {
                string val = config.GetAppSetting(settingName);
                if (val != null)
                {
                    ListItem li = ddl.Items.FindByValue(val);
                    if (li != null)
                    {
                        ddl.ClearSelection();
                        li.Selected = true;
                    }
                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }
        private void SetCheckBoxValue(ConfigFile config, CheckBox cbx, string settingName)
        {
            string val = config.GetAppSetting(settingName);
            if (val != null)
                cbx.Checked = (val == "Y") ? true : false;
        }
        private void SetRadioListValue(ConfigFile config, RadioButtonList rbl, string settingName)
        {
            string val = config.GetAppSetting(settingName);
            if (val != null)
            {
                rbl.ClearSelection();
                rbl.SelectedIndex = (val == "Y") ? 0 : 1;
            }
        }
        private void ShowHideIntegratedCommunication()
        {
            if (IntegratedComm.SelectedIndex == 0)
            {
                lblReceiveEdiEmail.Enabled = true;
                ReceiveEdiEmail.Enabled = true;
                revReceiveEdiEmail.Enabled = true;
                lblOutgoingEmailDomain.Enabled = true;
                OutgoingEmailDomain.Enabled = true;
                revOutgoingEmailDomain.Enabled = true;
                //  lblEdiNot.Enabled = true;
            }
            else
            {
                lblReceiveEdiEmail.Enabled = false;
                ReceiveEdiEmail.Enabled = false;
                revReceiveEdiEmail.Enabled = false;
                lblOutgoingEmailDomain.Enabled = false;
                OutgoingEmailDomain.Enabled = false;
                revOutgoingEmailDomain.Enabled = false;
                //   lblEdiNot.Enabled = false;
            }
        }

        private void SetForm(string key, string val)
        {
            try
            {
                switch (key)
                {
                    case "data source":
                        this.TextBoxServer.Text = val;
                        break;
                    case "initial catalog":
                        this.TextBoxDatabase.Text = val;
                        break;
                    case "user id":
                        this.TextBoxLogin.Text = val;
                        break;
                    case "password":
                        this.TextBoxPassword.Attributes.Add("Value", val);
                        this.TextBoxConfirmPassword.Attributes.Add("Value", val);
                        break;
                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }
        //*********************************************************************************



        #region Web Form Designer generated code
        override protected void OnInit(EventArgs e)
        {
            InitializeComponent();
            base.OnInit(e);
        }
        private void InitializeComponent()
        {
            this.btnSave.Click += new System.Web.UI.ImageClickEventHandler(this.btnSave_Click);
            this.btnClear.Click += new System.Web.UI.ImageClickEventHandler(this.btnClear_Click);

        }

        #endregion


        //*********************************************************************************	

        protected void ButtonTest_Click(object sender, System.EventArgs e)
        {
            string[] param = new string[4];
            param[0] = this.TextBoxServer.Text.Trim();
            param[1] = this.TextBoxDatabase.Text.Trim();
            param[2] = this.TextBoxPassword.Text.Trim();
            param[3] = this.TextBoxLogin.Text.Trim();

            this.TextBoxPassword.Attributes.Remove("Value");
            this.TextBoxConfirmPassword.Attributes.Remove("Value");
            this.TextBoxPassword.Attributes.Add("Value", param[2]);
            this.TextBoxConfirmPassword.Attributes.Add("Value", param[2]);

            SqlConnection con = new SqlConnection();
            con.ConnectionString = string.Format("data source={0};initial catalog={1};password={2};persist security info=True;user id={3}", param);
            bool status = true;
            try
            {
                con.Open();
            }
            catch (Exception ex)
            {
                status = false;
                ObjMasterClass.WriteLogToFile(ex);
            }
            finally
            {
                if (con.State != ConnectionState.Closed || con.State != ConnectionState.Broken)
                    con.Close();
            }
            string statusMsg = "";
            if (status)
                statusMsg = "Connected Successfully!";
            else
                statusMsg = "Connection Failed!";

            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "showmsg", "showMsg(\"" + statusMsg + "\"," + "\"" + status + "\");", true);
            //this.Page.RegisterStartupScript("ConnectionStatus", "<script language=javascript>window.alert('" + statusMsg + "')</script>");
        }

        private void btnSave_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            if (IsValid)
            {
                string DataBaseSavePwd = ObjSetpasswords.GetSetPasswordValue(SetParamName());
                ViewState["DataBaseSavePwd"] = DataBaseSavePwd;
                if (!string.IsNullOrEmpty(DataBaseSavePwd) && DataBaseSavePwd != "")
                {
                    //Display popup for entering password only if password id available in the table SFD41000
                    ViewPassword.Focus();
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Confirm", "DisplayPopup(1);", true);
                }
                else
                    SaveDatabaseDetails(); // If password not available in table EDI41000 then save
            }
        }

        private void btnClear_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            TextBoxServer.Text = "";
            TextBoxDatabase.Text = "";
            TextBoxLogin.Text = "";
            TextBoxPassword.Attributes.Remove("Value");
            TextBoxConfirmPassword.Attributes.Remove("Value");
            TextBoxContactUsEmail.Text = "";
            ReceiveEdiEmail.Text = "";
            OutgoingEmailDomain.Text = "";

            Integrated.Checked = false;
            GpIntegration.Checked = false;           // sam added new 5/28/2009 for SALES ORDER PROCESSING.
            AsnValidation.Checked = false;
            IntegratedComm.ClearSelection();

            ShowHideIntegratedCommunication();
        }

        protected void IntegratedComm_SelectedIndexChanged(object sender, System.EventArgs e)
        {
            ShowHideIntegratedCommunication();
        }


        // sam added next two procedures 5/28/2009 can only have one box checked not both.

        protected void GpIntegration_CheckedChanged(object sender, EventArgs e)
        {
            if (GpIntegration.Checked == true)
                Integrated.Checked = false;
            //else
            //    Integrated.Checked = true;

        }

        protected void Integrated_CheckedChanged(object sender, EventArgs e)
        {
            if (Integrated.Checked == true)
                GpIntegration.Checked = false;
            //else
            //    GpIntegration.Checked = true;
        }

        // ----START----- Changes made by Sayali S on 03-10-2016 for password protection
        protected void ViewOk_Click(object sender, EventArgs e)
        {
            string DataBaseSavePwd = string.Empty;

            if (ViewState["DataBaseSavePwd"] != null)
                DataBaseSavePwd = ViewState["DataBaseSavePwd"].ToString();

            if (ViewPassword.Text.Equals(DataBaseSavePwd))
                SaveDatabaseDetails();  //This part is for saving if 'Setup_DB_Save' parameter is available in table(EDI41000)
            else
            {
                ViewPassword.Focus();
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Confirm", "DisplayPopup(2);", true);
            }
        }

        private void SaveDatabaseDetails()
        {
            try
            {
                string[] param = new string[4];
                param[0] = this.TextBoxServer.Text.Trim();
                param[1] = this.TextBoxDatabase.Text.Trim();
                param[2] = this.TextBoxPassword.Text.Trim();
                param[3] = this.TextBoxLogin.Text.Trim();
                string con = string.Format("data source={0};initial catalog={1};password={2};persist security info=True;user id={3}", param);

                ConfigFile config = new ConfigFile(Server.MapPath(Request.ApplicationPath) + "\\Web.config");
                config.SetAppSetting("cn.ConnectionString", con);
                config.SetAppSetting("Integrated", (Integrated.Checked) ? "Y" : "N");
                config.SetAppSetting("GpIntegration", (GpIntegration.Checked) ? "Y" : "N");   // sam 
                config.SetAppSetting("AsnEntryValidation", (AsnValidation.Checked) ? "Y" : "N");
                config.SetAppSetting("ContactUsEmail", TextBoxContactUsEmail.Text.Trim());
                config.SetAppSetting("ReceiveEdiEmail", ReceiveEdiEmail.Text.Trim());
                config.SetAppSetting("OutgoingEmailDomain", OutgoingEmailDomain.Text.Trim());
                config.SetAppSetting("IntegratedCommunication", IntegratedComm.SelectedItem.Value.Trim());
                config = null;

                Configuration cnfg = WebConfigurationManager.OpenWebConfiguration("~");//Request.ApplicationPath
                ConnectionStringsSection connectionStringsSection = (ConnectionStringsSection)cnfg.GetSection("connectionStrings");
                ConnectionStringSettings conSet = connectionStringsSection.ConnectionStrings["RMIConnectionString"];
                if (conSet != null)
                {
                    conSet.ConnectionString = con;
                    cnfg.Save();
                }

                GetApplicationSetting();
                ViewPassword.Text = "";
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        //EDI41000 column name
        private string SetParamName()
        {
            return "Setup_DB_Save";
        }
    }
}
