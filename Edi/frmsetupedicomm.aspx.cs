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
    public partial class frmsetupedicomm : System.Web.UI.Page
    {
        MasterClass ObjMasterClass = new MasterClass();
        FrontOffice.UserControl.Setpasswords ObjSetpasswords = new FrontOffice.UserControl.Setpasswords();

        protected System.Data.DataSet dsTp1;
        public int PagePosition;

        //**************************************************************************************

        protected void Page_Load(object sender, System.EventArgs e)
        {
            //Vit.AddTabAttributes(new Object[]{btnSetup, btnAutomate});
            this.Form.Action = Request.RawUrl;

            if (!IsPostBack)
            {
                ddlTp.DataSource = Vit.getArrayList("SELECT Tp_Id FROM EDI00100", "-Select One-");
                ddlTp.DataBind();

                if (Request.QueryString.Count > 0)
                {
                    string tp = Request.QueryString[0];
                    if (tp != null && tp.Trim().Length > 0)
                    {
                        if (GetTpData(tp.Trim()))
                            SetFocus("txtUserName");
                        else
                            SetFocus("ddlTp");
                    }
                }
            }

            headerTitle.InnerHtml = "FrontOffice - <a href='../Home.aspx' class='lnkhover'>Home</a> > <a href='frmsetupedicomm.aspx' class='lnkhover'>EDI- Communications</a> > Communication Setup";
            //lnkEDI.Attributes.Add("Style", "border-radius:5px;background-color:#0E469F;box-shadow:0 1px 2px 0 rgba(0, 0, 0, 0.7);font-weight:bold;font-size:13px;");
            //ulEDI.Attributes.Add("Style", "display:block;");
            //EDI.Attributes.Add("class", "arrow-up active");
            string returnURL = System.Configuration.ConfigurationSettings.AppSettings["setupcomm"];
            HttpContext.Current.Session["returnURL"] = returnURL;
        }



        #region Web Form Designer generated code
        override protected void OnInit(EventArgs e)
        {
            //this.banner.TOCClick += new FrontOffice.UserControls.Banner.TOCClickHandler(this.banner_TOCClick);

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
            this.btnDelete.Click += new System.Web.UI.ImageClickEventHandler(this.btnDelete_Click);

        }
        #endregion

        protected void ddlTp_SelectedIndexChanged(object sender, System.EventArgs e)
        {
            string tp = ddlTp.SelectedValue.Trim();
            if (GetTpData(tp))
                SetFocus("txtUserName");
            else
                SetFocus("ddlTp");
        }

        private void btnClear_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            ClearForm();
        }

        private void btnDelete_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            string tp = ddlTp.SelectedValue.Trim();

            try
            {
                if (tp.Length > 0 && tp != "-Select One-")
                {
                    Vit.UpdateDB("DELETE FROM EDI60010 WHERE (Tp_Id = '" + tp + "')");
                    GetTpData(tp);
                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        private void SetFocus(string field)
        {
            if (!IsStartupScriptRegistered("Focus"))
                RegisterStartupScript("Focus", Vit.SetFocusSelect(field));
        }

        private bool GetTpData(string tp)
        {
            ClearForm();
            if (tp.Length > 0 && tp != "-Select One-" && SelectDropDown(ddlTp, tp))
            {
                DataTable dt = Vit.GetDataRecords("SELECT * FROM EDI60010 WHERE (Tp_Id = '" + tp + "')");
                if (dt.Rows.Count > 0)
                {
                    SetForm(dt.Rows[0]);
                    return true;
                }
            }
            return false;
        }

        private void SetForm(DataRow dr)
        {
            txtUserName.Text = Vit.GetFieldValue(dr, "User_Name");
            txtPassword.Text = Vit.GetFieldValue(dr, "Password");
            txtAccount.Text = Vit.GetFieldValue(dr, "Account");
            txtServerAddr.Text = Vit.GetFieldValue(dr, "Server_Address");
            txtPort.Text = Vit.GetFieldValue(dr, "Port_No");

            SelectDropDown(ddlConnType, Vit.GetFieldValue(dr, "Connection_Type"));
            txtPhoneNo.Text = Vit.GetFieldValue(dr, "Phone_No");

            SelectDropDown(ddlNetworkType, Vit.GetFieldValue(dr, "Network_Type"));
            txtDivisionCode.Text = Vit.GetFieldValue(dr, "Division_Code");

            CheckDropDown(cbManualCommCmnd, Vit.GetFieldValue(dr, "Manual_Comm_Cmnd"));
            txtManualReceive.Text = Vit.GetFieldValue(dr, "Manual_Receive");
            txtManualSend.Text = Vit.GetFieldValue(dr, "Manual_Send");

            EnableControls();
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

        private void CheckDropDown(CheckBox cb, string val)
        {
            cb.Checked = (val == "Y") ? true : false;
        }

        private void ClearForm()
        {
            ddlTp.ClearSelection();
            txtUserName.Text = "";
            txtPassword.Text = "";
            txtAccount.Text = "";
            txtServerAddr.Text = "";
            txtPort.Text = "";

            ddlConnType.ClearSelection();
            ddlNetworkType.ClearSelection();

            txtPhoneNo.Text = "";
            txtDivisionCode.Text = "";

            txtManualReceive.Text = "";
            txtManualSend.Text = "";
            cbManualCommCmnd.Checked = false;

            EnableControls();
        }

        //****************************************************************************************


        private void EnableControls()
        {
            EnableConnType();
            EnableNetworkType();
            EnableManualCommCmnd();
        }

        protected void ddlConnType_SelectedIndexChanged(object sender, System.EventArgs e)
        {
            txtPhoneNo.Text = "";
            EnableConnType();

            if (ddlConnType.SelectedIndex == 2)
                SetFocus("txtPhoneNo");
            else
                SetFocus("ddlNetworkType");
        }
        private void EnableConnType()
        {
            bool show = false;
            if (ddlConnType.SelectedIndex == 2)
                show = true;

            lblPhoneNo.Visible = show;
            txtPhoneNo.Visible = show;
            rfvPhoneNo.Enabled = show;
            revPhoneNo.Enabled = show;
        }
        protected void ddlNetworkType_SelectedIndexChanged(object sender, System.EventArgs e)
        {
            txtDivisionCode.Text = "";
            EnableNetworkType();

            if (ddlNetworkType.SelectedValue == "FORD" ||
                ddlNetworkType.SelectedValue == "EDS ELITE")
                SetFocus("txtDivisionCode");
            else
                SetFocus("cbManualCommCmnd");
        }

        private void EnableNetworkType()
        {
            lblDivisionCode.Visible = false;
            txtDivisionCode.Visible = false;
            rfvDivisionCode.Enabled = false;

            if (ddlNetworkType.SelectedValue == "FORD" ||
                ddlNetworkType.SelectedValue == "EDS ELITE")
            {
                lblDivisionCode.Visible = true;
                txtDivisionCode.Visible = true;
                rfvDivisionCode.Enabled = true;
            }
        }

        protected void cbManualCommCmnd_CheckedChanged(object sender, System.EventArgs e)
        {
            txtManualReceive.Text = "";
            txtManualSend.Text = "";

            EnableManualCommCmnd();

            if (cbManualCommCmnd.Checked)
            {
                ArrayList rcv = new ArrayList();
                ArrayList snd = new ArrayList();
                BuildBatchBody(rcv, snd);

                SetText(txtManualReceive, rcv);
                SetText(txtManualSend, snd);

                SetFocus("txtManualReceive");
            }
            else
                SetFocus("cbManualCommCmnd");
        }

        private void EnableManualCommCmnd()
        {
            bool show = false;
            if (cbManualCommCmnd.Checked)
                show = true;

            rfvManualReceive.Enabled = show;
            txtManualReceive.Visible = show;
            rfvManualSend.Enabled = show;
            txtManualSend.Visible = show;
            //tblManual.Style["VISIBILITY"] = (show)?"visible":"hidden";

            tblManual.Visible = show;

            EnableCommandBuildControls(!show);
        }

        private void EnableCommandBuildControls(bool enable)
        {
            lblConnType.Enabled = enable;
            ddlConnType.Enabled = enable;
            rfvConnType.Enabled = enable;

            if (txtPhoneNo.Visible)
            {
                lblPhoneNo.Enabled = enable;
                txtPhoneNo.Enabled = enable;
                revPhoneNo.Enabled = enable;
                rfvPhoneNo.Enabled = enable;
            }

            lblNetworkType.Enabled = enable;
            ddlNetworkType.Enabled = enable;
            rfvNetworkType.Enabled = enable;

            if (txtDivisionCode.Visible)
            {
                lblDivisionCode.Enabled = enable;
                txtDivisionCode.Enabled = enable;
                rfvDivisionCode.Enabled = enable;
            }
        }

        private void SetText(TextBox tb, ArrayList al)
        {
            for (int i = 0; i < al.Count; i++)
            {
                tb.Text += (string)al[i];
                if (i < al.Count - 1)
                    tb.Text += "\n";
            }
        }

        private void btnSave_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            if (Page.IsValid)
            {
                try
                {
                    string CommSavePwd = ObjSetpasswords.GetSetPasswordValue(SetParamName());
                    ViewState["CommSavePwd"] = CommSavePwd;

                    if (!string.IsNullOrEmpty(CommSavePwd) && CommSavePwd != "")
                    {
                        //Display popup for entering password only if password for respective column id available in the table EDI41000
                        ViewPassword.Focus();
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "popupDisplay", "DisplayPopup(1);", true);
                    }
                    else
                    {
                        SaveRecords(); // If respective column id password not available in table EDI41000 then save Records
                    }
                }
                catch (Exception ex)
                {
                    ObjMasterClass.WriteLogToFile(ex);
                }
            }
        }

        private void SaveRecords()
        {
            string tp = ddlTp.SelectedValue.Trim();
            string user = txtUserName.Text.Trim();
            string pass = txtPassword.Text.Trim();
            string acct = txtAccount.Text.Trim();
            string serv = txtServerAddr.Text.Trim();
            string port = txtPort.Text.Trim();
            string conn = ddlConnType.SelectedItem.Text.Trim();
            string phone = txtPhoneNo.Text.Trim();
            string ntwrk = ddlNetworkType.SelectedItem.Text.Trim();
            string divCode = txtDivisionCode.Text.Trim();
            string mnlCmnd = (cbManualCommCmnd.Checked) ? "Y" : "N";
            string mnlRcv = txtManualReceive.Text.Trim();
            string mnlSnd = txtManualSend.Text.Trim();

            try
            {
                string scalar = Vit.GetScalar(@"SELECT Tp_Id FROM EDI60010 WHERE (Tp_Id = '" + tp + "')");
                string sql = string.Empty;

                if (scalar == null)
                {
                    sql = string.Format(
                                "INSERT INTO EDI60010 " +
                                     "(Tp_Id, User_Name, Password, Account, Server_Address, Port_No, Connection_Type, Phone_No, Network_Type, Division_Code, Manual_Comm_Cmnd, Manual_Receive, Manual_Send) " +
                               "VALUES " +
                                     "('{0}',     '{1}',    '{2}',   '{3}',          '{4}',   '{5}',           '{6}',    '{7}',        '{8}',         '{9}',           '{10}',         '{11}',      '{12}')",
                                       tp, user, pass, acct, serv, port, conn, phone, ntwrk, divCode, mnlCmnd, mnlRcv, mnlSnd);
                }
                else
                {
                    sql = string.Format(
                                "UPDATE EDI60010 SET " +
                                    "User_Name = '{0}', Password = '{1}', Account = '{2}', Server_Address = '{3}', Port_No = '{4}', Connection_Type = '{5}', Phone_No = '{6}', Network_Type = '{7}', Division_Code = '{8}', Manual_Comm_Cmnd = '{9}', Manual_Receive = '{10}', Manual_Send = '{11}' WHERE (Tp_Id = '{12}')",
                                                  user, pass, acct, serv, port, conn, phone, ntwrk, divCode, mnlCmnd, mnlRcv, mnlSnd, tp);
                }

                if (Vit.UpdateDB(sql))
                {
                    string tpPath = GetTpPath(tp);
                    if (tpPath.Length > 0)
                    {
                        Pair rs = BuildBatch();

                        if (ddlNetworkType.SelectedValue == "FORD")                             // sam 1/20/2017 for new FORD FTP using WinSCP PROTOCOL 
                        {
                            WriteToFile(tpPath + @"\RcvEdi.txt", (ArrayList)rs.First);          // FORD batch file
                            WriteToFile(tpPath + @"\SendEdi.txt", (ArrayList)rs.Second);        // FORD batch file
                        }
                        else
                        {
                            WriteToFile(tpPath + @"\RcvEdi", (ArrayList)rs.First);
                            WriteToFile(tpPath + @"\SendEdi", (ArrayList)rs.Second);
                        }
                    }
                }
                GetTpData(tp);
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        protected void btnPassword_Click(object sender, EventArgs e)
        {
            string CommSavePwd = string.Empty;

            try
            {
                if (ViewState["CommSavePwd"] != null)
                    CommSavePwd = ViewState["CommSavePwd"].ToString();

                if (ViewPassword.Text.Trim().Equals(CommSavePwd))
                {
                    SaveRecords();
                }
                else
                {
                    ViewPassword.Focus();
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "popupDisplay", "DisplayPopup(2);", true);
                }
            }
            catch (SqlException ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        private void WriteToFile(string path, ArrayList lines)
        {
            StreamWriter stream = new StreamWriter(path, false);
            foreach (string line in lines)
                stream.WriteLine(line.Trim());
            stream.Close();
        }

        private Pair BuildBatch()
        {
            ArrayList rcv = BuildBatchStart("Inbox");
            ArrayList snd = BuildBatchStart("Outbox");

            if (cbManualCommCmnd.Checked)
                GetManualText(rcv, snd);
            else
                BuildBatchBody(rcv, snd);


            if (ddlNetworkType.SelectedValue == "FORD")                 // sam 1/20/2017 new FORD FTP WinSCP
            {
                rcv.Add("exit");
                snd.Add("exit");
            }
            else
            {
                rcv.Add("quit");
                snd.Add("quit");
            }

            return new Pair(rcv, snd);
        }



        //-------------------------- SETUP THE BATCH FILE WITH THE T.P. IP ADDRESS/LOGIN/PASSWORD ---------

        private ArrayList BuildBatchStart(string box)
        {
            string user = txtUserName.Text.Trim();
            string pass = txtPassword.Text.Trim();
            string serv = txtServerAddr.Text.Trim();
            string port = txtPort.Text.Trim();                   // SAM ADDED 04/15/2008 expanded field in file to 5

            string tp = ddlTp.SelectedValue.Trim();

            ArrayList al = new ArrayList();

            if (tp == "HONDA" || tp == "HONDATV")
                al.Add("open " + serv + " " + port);                // sam changed - added port.... " 30244");
            else
            {
                if (ddlNetworkType.SelectedValue == "FORD")         // sam 1/20/2017 new for FORD FTP WinSCP 
                {
                    al.Add("option batch on");
                    al.Add("open ftp://" + user + ":" + pass + "@" + serv);     // + ":" + port);
                    al.Add("lcd " + box);

                    if (box == "Inbox")
                    {
                        al.Add("cd out");
                    }
                }
                else
                    al.Add("open " + serv);
            }

            if (ddlNetworkType.SelectedValue != "FORD")             // sam 1/20/2017 skip if FORD...added above
            {
                al.Add(user);
                al.Add(pass);
                al.Add("lcd " + box);
            }

            return al;
        }

        private void GetManualText(ArrayList rcv, ArrayList snd)
        {
            AddManualText(rcv, txtManualReceive);
            AddManualText(snd, txtManualSend);
        }

        private void AddManualText(ArrayList al, TextBox tb)
        {
            string[] lines = tb.Text.Trim().Split('\n');
            foreach (string line in lines)
            {
                if (line.Trim().Length > 0)
                    al.Add(line);
            }
        }


        //------------------------------- SETUP THE BATCH FILE WITH THE DETAIL INFORMATION ----------------

        private void BuildBatchBody(ArrayList rcv, ArrayList snd)
        {
            string tp = ddlTp.SelectedValue.Trim();
            string user = txtUserName.Text.Trim();
            string pass = txtPassword.Text.Trim();
            string ntwrk = ddlNetworkType.SelectedItem.Text.Trim();
            string divCode = txtDivisionCode.Text.Trim();

            string thrId = "";
            string thrQlf = "";
            string outfile = "";

            try
            {
                DataTable dtTp = Vit.GetDataRecords(@"SELECT * FROM EDI00100 WHERE (Tp_Id = '" + tp + @"')");

                if (dtTp.Rows.Count > 0)
                {
                    thrId = Vit.GetFieldValue(dtTp.Rows[0], "Their_Intchg_Id");
                    thrQlf = Vit.GetFieldValue(dtTp.Rows[0], "Their_Intchg_Id_Qual");
                    outfile = Vit.GetFieldValue(dtTp.Rows[0], "Outbound_File_Name");
                    if (outfile.Length == 0)
                        outfile = tp;
                }

                if (ntwrk == "FORD")
                {
                    //rcv.Add(string.Format("get %{0}% {1}", divCode, tp));
                    //snd.Add(string.Format("put {0} %{1}%%%b", outfile, divCode));

                    //rcv.Add(string.Format("mget * {0}", tp));                                            // sam new 1/20/2017 new FORD FTP WinSCP Protocol
                    
                    string docsDir  = AppDomain.CurrentDomain.BaseDirectory;
                    rcv.Add(string.Format(@"synchronize local {0}EdiDocs\{1}Docs\Inbox /out", docsDir, tp.Substring(0, 1).ToUpper() + tp.Substring(1).ToLower()));

                    snd.Add(string.Format("put {0} %{1}%%%b", outfile, divCode));       // sam new ......
                }

                if (ntwrk == "CHRY")
                {
                    rcv.Add("quote dcxmboxlist");
                    rcv.Add("quote dcxmboxcreate");
                    rcv.Add("cd MAILBOX");
                    rcv.Add("mget *");
                    rcv.Add("mdelete *");

                    snd.Add("put " + outfile);
                    snd.Add(string.Format("quote dcxsubmit -se {0} -pw {1} -re CHASE -fn {2} -ft EDIX12", user, pass, outfile));
                }

                if (ntwrk == "COVISINT")
                {
                    rcv.Add("cd receive");
                    rcv.Add("dir");
                    rcv.Add("mget %");
                    rcv.Add("pwd");

                    snd.Add("cd send");
                    snd.Add("put " + outfile);
                    snd.Add("pwd");
                    snd.Add("dir");
                }

                if (ntwrk == "GXS")
                {
                    rcv.Add("cd receive");
                    rcv.Add("quote site parm=AD=" + thrQlf + ":" + thrId);
                    rcv.Add("get byparm " + tp);

                    snd.Add("cd send");
                    snd.Add("put " + outfile);
                    snd.Add("dir");
                }

                if (ntwrk == "EDS ELITE")
                {
                    rcv.Add("prompt off");
                    rcv.Add("mget sn,s=" + divCode);
                    rcv.Add("pwd");

                    snd.Add("cd fromdata");
                    snd.Add("quote site lrecl=80");
                    snd.Add("put " + outfile);
                    snd.Add("pwd");
                }

                if (ntwrk == "HSTHUB")                          // HONDA NETWORK
                {
                    // rcv.Add("passive");    // not needed in windows
                    rcv.Add("dir");
                    rcv.Add("cd &m");
                    rcv.Add("get *");

                    snd.Add("put " + outfile);
                    snd.Add("ls pb");
                }

                if (ntwrk == "STERLING")
                {
                    rcv.Add("cd receive");
                    rcv.Add("dir");
                    rcv.Add("mget *");
                    rcv.Add("pwd");

                    snd.Add("cd send/commit");
                    snd.Add("put " + outfile);
                    snd.Add("pwd");
                    snd.Add("dir");
                }

                if (ntwrk == "FTP")
                {
                    rcv.Add("cd receive");
                    rcv.Add("dir");
                    rcv.Add("mget *");
                    rcv.Add("pwd");

                    snd.Add("cd send");
                    snd.Add("put " + outfile);
                    snd.Add("pwd");
                    snd.Add("dir");
                }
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

        //EDI41000 column name
        private string SetParamName()
        {
            return "Comm_Save";
        }
    }
}
