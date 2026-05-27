using System;
using System.Collections.Generic;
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
using System.Globalization;

namespace FrontOffice.Edi
{
    public partial class frmdocumentcleanup : System.Web.UI.Page
    {
        MasterClass ObjMasterClass = new MasterClass();
        FrontOffice.UserControl.Setpasswords ObjSetpasswords = new FrontOffice.UserControl.Setpasswords();

        protected void Page_Load(object sender, System.EventArgs e)
        {
            this.Form.Action = Request.RawUrl;

            headerTitle.InnerHtml = "FrontOffice - <a href='../Home.aspx' class='lnkhover'>Home</a> > <a href='frmdocumentcleanup.aspx' class='lnkhover'>EDI- Document Manager</a> > Purge History";
            //lnkEDI.Attributes.Add("Style", "border-radius:5px;background-color:#0E469F;box-shadow:0 1px 2px 0 rgba(0, 0, 0, 0.7);font-weight:bold;font-size:13px;");
            //ulEDI.Attributes.Add("Style", "display:block;");
            //EDI.Attributes.Add("class", "arrow-up active");

            Vit.AddTabAttributes(new Object[] { });

            if (!IsPostBack)
            {
                BindTpId();
            }
            string returnURL = System.Configuration.ConfigurationSettings.AppSettings["purgeedi"];
            HttpContext.Current.Session["returnURL"] = returnURL;
        }

        //***********************************************************************************

        private void BindTpId()
        {
            try
            {
                string SQL = @"SELECT Tp_Id FROM EDI00100";
                TpId.DataSource = Vit.getArrayList(SQL, "ALL");
                TpId.DataBind();
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        //**********************************************************************************


        #region Web Form Designer generated code
        override protected void OnInit(EventArgs e)
        {
            // this.banner.TOCClick += new FrontOffice.UserControls.Banner.TOCClickHandler(this.banner_TOCClick);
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
            //this.Calendar1.VisibleMonthChanged += new System.Web.UI.WebControls.MonthChangedEventHandler(this.Calendar1_VisibleMonthChanged);

        }
        #endregion


        //*********************************************************************************

        private void btnProcess_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            string DocMgrPurgeProcess = ObjSetpasswords.GetSetPasswordValue(SetParamName());
            ViewState["DocMgrPurgeProcess"] = DocMgrPurgeProcess;

            if (!string.IsNullOrEmpty(DocMgrPurgeProcess) && DocMgrPurgeProcess != "")
            {
                //Display popup for entering password only if password respective column id available in the table EDI41000
                txtPassword.Focus();
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "popupDisplay", "DisplayPopup(1);", true);
            }
            else
            {
                ProceedProcess(); // If respective column id password not available in table EDI41000 then delete
            }
        }

        protected void btnPassword_Click(object sender, EventArgs e)
        {
            string DocMgrPurgeProcess = string.Empty;

            try
            {
                if (ViewState["DocMgrPurgeProcess"] != null)
                    DocMgrPurgeProcess = ViewState["DocMgrPurgeProcess"].ToString();

                if (txtPassword.Text.Trim().Equals(DocMgrPurgeProcess))
                {
                    ProceedProcess();
                }
                else
                {
                    txtPassword.Focus();
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "popupDisplay", "DisplayPopup(2);", true);
                }
            }
            catch (SqlException ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }


        private void ProceedProcess()
        {
            string dir = rdlDirection.SelectedItem.Value.Trim();

            string FromShip = "";
            string ToShip = "";
            string tpid = "";
            string prgdt = "";

            try
            {
                if (dir == "Ship" || dir == "Inv")
                {
                    FromShip = TpId.SelectedItem.Text.Trim();
                    ToShip = ToShipper.SelectedItem.Text.Trim();
                }
                else
                {
                    tpid = TpId.SelectedItem.Text.Trim();
                    prgdt = PurgeDt.Text.Trim();
                }


                SqlCommand cmd = new SqlCommand();
                cmd.CommandTimeout = 30;


                //---------------------------------INBOUND EDI-----------------------------------------------

                if (dir == "In")
                {
                    if (tpid == "ALL")
                    {
                        cmd.CommandText = "DELETE FROM EDI10000 WHERE Rec_Date < @Rec_Date";

                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.Add("@Rec_Date", SqlDbType.DateTime, 8, "Rec_Date");
                        // cmd.Parameters["@Rec_Date"].Value = Calendar1.SelectedDate;
                        CultureInfo us = new CultureInfo("en-US");
                        DateTime dt = DateTime.ParseExact(PurgeDt.Text.Trim(), "MM/dd/yyyy", us);
                        cmd.Parameters["@Rec_Date"].Value = dt;

                    }
                    else
                    {
                        cmd.CommandText = "DELETE FROM EDI10000 WHERE Tp_Id = @Tp_Id and Rec_Date < @Rec_Date";

                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.Add("@Tp_Id", SqlDbType.Char, 10, "Tp_Id");
                        cmd.Parameters.Add("@Rec_Date", SqlDbType.DateTime, 8, "Rec_Date");

                        cmd.Parameters["@Tp_Id"].Value = tpid;
                        //cmd.Parameters["@Rec_Date"].Value = Calendar1.SelectedDate;
                        CultureInfo us = new CultureInfo("en-US");
                        DateTime dt = DateTime.ParseExact(PurgeDt.Text.Trim(), "MM/dd/yyyy", us);
                        cmd.Parameters["@Rec_Date"].Value = dt;
                    }

                    Vit.UpdateDB(cmd);
                }

                //---------------------------------OUTBOUND ASNs------------------------------------------------

                if (dir == "Out")
                {
                    if (tpid == "ALL")
                    {
                        cmd.CommandText = "DELETE FROM EDI20000 WHERE Create_Date < @Create_Date";

                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.Add("@Create_Date", SqlDbType.DateTime, 8, "Create_Date");
                        //cmd.Parameters["@Create_Date"].Value = Calendar1.SelectedDate;
                        CultureInfo us = new CultureInfo("en-US");
                        DateTime dt = DateTime.ParseExact(PurgeDt.Text.Trim(), "MM/dd/yyyy", us);
                        cmd.Parameters["@Create_Date"].Value = dt;

                    }
                    else
                    {
                        cmd.CommandText = "DELETE FROM EDI20000 WHERE File_Name = @File_Name and Create_Date < @Create_Date";

                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.Add("@File_Name", SqlDbType.NVarChar, 255, "File_Name");
                        cmd.Parameters.Add("@Create_Date", SqlDbType.DateTime, 8, "Create_Date");

                        cmd.Parameters["@File_Name"].Value = tpid;
                        //cmd.Parameters["@Create_Date"].Value = Calendar1.SelectedDate;
                        CultureInfo us = new CultureInfo("en-US");
                        DateTime dt = DateTime.ParseExact(PurgeDt.Text.Trim(), "MM/dd/yyyy", us);
                        cmd.Parameters["@Create_Date"].Value = dt;
                    }

                    Vit.UpdateDB(cmd);

                }


                //---------------------------------IN/OUTBOUND----------------------------------------------

                if (dir == "InOut")
                {
                    if (tpid == "ALL")
                    {
                        cmd.CommandText = "DELETE FROM EDI10000 WHERE Rec_Date < @Rec_Date";
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.Add("@Rec_Date", SqlDbType.DateTime, 8, "Rec_Date");
                        //cmd.Parameters["@Rec_Date"].Value = Calendar1.SelectedDate;
                        CultureInfo us = new CultureInfo("en-US");
                        DateTime dt = DateTime.ParseExact(PurgeDt.Text.Trim(), "MM/dd/yyyy", us);
                        cmd.Parameters["@Rec_Date"].Value = dt;

                        Vit.UpdateDB(cmd);


                        cmd.CommandText = "DELETE FROM EDI20000 WHERE Create_Date < @Create_Date";
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.Add("@Create_Date", SqlDbType.DateTime, 8, "Create_Date");
                        //cmd.Parameters["@Create_Date"].Value = Calendar1.SelectedDate;
                        cmd.Parameters["@Create_Date"].Value = dt;

                        Vit.UpdateDB(cmd);

                    }
                    else
                    {
                        cmd.CommandText = "DELETE FROM EDI10000 WHERE Tp_Id = @Tp_Id and Rec_Date < @Rec_Date";
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.Add("@Tp_Id", SqlDbType.Char, 10, "Tp_Id");
                        cmd.Parameters.Add("@Rec_Date", SqlDbType.DateTime, 8, "Rec_Date");

                        cmd.Parameters["@Tp_Id"].Value = tpid;
                        //cmd.Parameters["@Rec_Date"].Value = Calendar1.SelectedDate;
                        CultureInfo us = new CultureInfo("en-US");
                        DateTime dt = DateTime.ParseExact(PurgeDt.Text.Trim(), "MM/dd/yyyy", us);
                        cmd.Parameters["@Rec_Date"].Value = dt;

                        Vit.UpdateDB(cmd);


                        cmd.CommandText = "DELETE FROM EDI20000 WHERE File_Name = @File_Name and Create_Date < @Create_Date";
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.Add("@File_Name", SqlDbType.NVarChar, 255, "File_Name");
                        cmd.Parameters.Add("@Create_Date", SqlDbType.DateTime, 8, "Create_Date");

                        cmd.Parameters["@File_Name"].Value = tpid;
                        //cmd.Parameters["@Create_Date"].Value = Calendar1.SelectedDate;
                        cmd.Parameters["@Create_Date"].Value = dt;

                        Vit.UpdateDB(cmd);

                    }
                }


                //----------------------------- SHIPPERS and INVOICE ---------------------------------------


                if (dir == "Ship")
                {
                    string SQLC = "";

                    SQLC = @"DELETE FROM EDI10011 WHERE (Shipper_Num >= '" + FromShip + @"')
						 AND (Shipper_Num <= '" + ToShip + @"')";

                    Vit.UpdateDB(SQLC);

                    SQLC = @"DELETE FROM EDI10006 WHERE (Shipper_Num >= '" + FromShip + @"')
						 AND (Shipper_Num <= '" + ToShip + @"')";

                    Vit.UpdateDB(SQLC);


                    string SQL1 = @"SELECT Shipper_Num FROM EDI10006";
                    ArrayList al = new ArrayList();
                    al = Vit.getArrayList(SQL1);

                    int[] intArray = new int[al.Count];
                    int i = 0;

                    foreach (string stg in al)
                    {
                        intArray[i] = int.Parse(stg);
                        i++;
                    }
                    Array.Sort(intArray);

                    TpId.DataSource = intArray;
                    TpId.DataBind();
                    TpId.Items.Insert(0, new ListItem("-Select One-", ""));

                    ToShipper.DataSource = intArray;
                    ToShipper.DataBind();
                    ToShipper.Items.Insert(0, new ListItem("-Select One-", ""));
                }

                if (dir == "Inv")                   // sam new 11/11/2015 for 810 Invoice History
                {
                    string SQLC = "";

                    SQLC = @"DELETE FROM EDI10035 WHERE (Shipper_Num >= '" + FromShip + @"')
						 AND (Shipper_Num <= '" + ToShip + @"')";

                    Vit.UpdateDB(SQLC);

                    SQLC = @"DELETE FROM EDI10030 WHERE (Shipper_Num >= '" + FromShip + @"')
						 AND (Shipper_Num <= '" + ToShip + @"')";

                    Vit.UpdateDB(SQLC);


                    string SQL1 = @"SELECT Shipper_Num FROM EDI10030";
                    ArrayList al = new ArrayList();
                    al = Vit.getArrayList(SQL1);

                    int[] intArray = new int[al.Count];
                    int i = 0;

                    foreach (string stg in al)
                    {
                        intArray[i] = int.Parse(stg);
                        i++;
                    }
                    Array.Sort(intArray);

                    TpId.DataSource = intArray;
                    TpId.DataBind();
                    TpId.Items.Insert(0, new ListItem("-Select One-", ""));

                    ToShipper.DataSource = intArray;
                    ToShipper.DataBind();
                    ToShipper.Items.Insert(0, new ListItem("-Select One-", ""));
                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        //********************************************************************************************

        private void btnClear_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            rdlDirection.ClearSelection();
            TpId.ClearSelection();
            ToShipper.ClearSelection();
            PurgeDt.Text = "";
        }

        private void btnBack_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            Response.Redirect("frmdocumentmanager.aspx");
        }

        //*******************************************************************************************

        protected void rdlDirection_SelectedIndexChanged(object sender, System.EventArgs e)
        {
            string rdb = rdlDirection.SelectedItem.Value.Trim();

            try
            {
                if (rdb == "Ship")
                {
                    this.lblTpId.Text = "From Shipper:";
                    this.lblToShipper.Text = "To Shipper:";
                    this.lblToShipper.Visible = true;
                    this.ToShipper.Visible = true;

                    string SQL1 = @"SELECT Shipper_Num FROM EDI10006";
                    ArrayList al = new ArrayList();
                    al = Vit.getArrayList(SQL1);

                    int[] intArray = new int[al.Count];
                    int i = 0;

                    foreach (string stg in al)
                    {
                        intArray[i] = int.Parse(stg);
                        i++;
                    }
                    Array.Sort(intArray);


                    TpId.DataSource = intArray;             // Vit.getArrayList(SQL1, "-Select One-");
                    TpId.DataBind();
                    TpId.Items.Insert(0, new ListItem("-Select One-", ""));

                    //    Array.Reverse(intArray);
                    ToShipper.DataSource = intArray;        // Vit.getArrayList(SQL1, "-Select One-");
                    ToShipper.DataBind();
                    ToShipper.Items.Insert(0, new ListItem("-Select One-", ""));

                    this.lblDate.Visible = false;
                    this.PurgeDt.Visible = false;
                    this.iconCalender.Visible = false;
                }
                else
                {
                    if (rdb == "Inv")                               // sam new 11/10/2015 to purge 810 Invoice History
                    {
                        this.lblTpId.Text = "From Invoice:";
                        this.lblToShipper.Text = "To Invoice:";
                        this.lblToShipper.Visible = true;
                        this.ToShipper.Visible = true;

                        string SQL1 = @"SELECT Shipper_Num FROM EDI10030";
                        ArrayList al = new ArrayList();
                        al = Vit.getArrayList(SQL1);

                        int[] intArray = new int[al.Count];
                        int i = 0;

                        foreach (string stg in al)
                        {
                            intArray[i] = int.Parse(stg);
                            i++;
                        }
                        Array.Sort(intArray);

                        TpId.DataSource = intArray;             // Vit.getArrayList(SQL1, "-Select One-");
                        TpId.DataBind();
                        TpId.Items.Insert(0, new ListItem("-Select One-", ""));

                        ///  Array.Reverse(intArray);
                        ToShipper.DataSource = intArray;        // Vit.getArrayList(SQL1, "-Select One-");
                        ToShipper.DataBind();
                        ToShipper.Items.Insert(0, new ListItem("-Select One-", ""));

                        this.lblDate.Visible = false;
                        this.PurgeDt.Visible = false;
                        this.iconCalender.Visible = false;
                    }
                    else
                    {
                        this.lblTpId.Text = "Trading Partner:";
                        this.lblToShipper.Visible = false;
                        this.ToShipper.Visible = false;

                        string SQL2 = @"SELECT Tp_Id FROM EDI00100";
                        TpId.DataSource = Vit.getArrayList(SQL2, "ALL");
                        TpId.DataBind();

                        this.lblDate.Visible = true;
                        this.PurgeDt.Visible = true;
                        this.iconCalender.Visible = true;
                    }
                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        //EDI41000 column name
        private string SetParamName()
        {
            return "DocMgr_Purge_Process";
        }

        //*********************************************************************************************
    }
}