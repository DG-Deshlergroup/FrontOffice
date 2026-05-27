using System;
using System.IO;
using System.Reflection;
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
using System.Text;
using System.Globalization;
using FrontOffice.Components;
using FrontOffice.Edi.Components;

namespace FrontOffice.VendorRelease
{
    public partial class VendorRelease_vendedioutprocess : System.Web.UI.Page
    {
        MasterClass ObjMasterClass = new MasterClass();

        protected int HLcount;
        protected int HLcountT;
        protected int CPScount;
        protected int Linecount;
        protected int pk1 = 0;

        Object Overlay;
        MethodInfo OverlayInfo;


        protected System.Data.SqlClient.SqlDataAdapter daHdr;
        protected System.Data.SqlClient.SqlConnection conn;
        protected SqlCommand sqlDeleteCommand;
        protected SqlCommand sqlInsertCommand;
        protected SqlCommand sqlSelectCommand;
        protected SqlDataAdapter daDtl;
        protected SqlCommand sqlSelectCommand2;
        protected SqlCommand sqlInsertCommand2;
        protected SqlCommand sqlDeleteCommand2;
        protected SqlCommand sqlUpdateCommand2;
        protected SqlCommand sqlUpdateCommand;

        //------------------------------------------------------------------------------------------------

        protected bool SortAscend
        {
            get
            {
                object o = ViewState["SortAscend"];
                if (o != null)
                    return (bool)o;
                else
                    return true;
            }
            set
            {
                ViewState["SortAscend"] = value;
            }
        }

        protected string SortColumn
        {
            get
            {
                object o = ViewState["SortColumn"];
                if (o != null)
                {
                    if ((string)o == "VENDORID")
                    {
                        ViewState["SortColumn"] = "VENDORID";
                        return "VENDORID";
                    }

                    return (string)o;
                }
                else
                    return "VENDORID";
            }
            set
            {
                ViewState["SortColumn"] = value;
            }
        }

        protected void Page_Load(object sender, System.EventArgs e)
        {
            this.Form.Action = Request.RawUrl;
            ImportExportFiles ieFiles = new ImportExportFiles(Server.MapPath(Request.ApplicationPath) + "\\EdiDocs");
            SetExport(ieFiles);

            if (IsPostBack)      // if true then do. 1st time its false. After selecting radio button its true.
            {
                SaveSelection();
                BindDataGrid();
            }
            else                // This is done first...before page is displayed.
            {
                string intgrComm = System.Configuration.ConfigurationSettings.AppSettings["IntegratedCommunication"];
                if (intgrComm == "N")
                {
                    btnTransmit.Visible = false;
                    LabelCount.Visible = false;
                }

                //  Vit.AddTabAttributes(new Object[] { btnInManual, btnOutManual });
                btnTransmit.Attributes.Add("onclick", "return EdiTransmit()");

                Session.Remove("PageId");
                Session.Remove("iMinLimit");
                Session.Remove("iMaxLimit");
            }

            headerTitle.InnerHtml = "FrontOffice - <a href='../Home.aspx' class='lnkhover'>Home</a> > <a href='VendEdiOutProcess.aspx' class='lnkhover'>EDI- Vendor Release</a> > Outbound";
            //lnkEDIVR.Attributes.Add("Style", "border-radius:5px;background-color:#0E469F;box-shadow:0 1px 2px 0 rgba(0, 0, 0, 0.7);font-weight:bold;font-size:13px;");
            //ulEDIVR.Attributes.Add("Style", "display:block;");
            //VR.Attributes.Add("class", "arrow-up active");
            string returnURL = System.Configuration.ConfigurationSettings.AppSettings["vendoroutbound"];
            HttpContext.Current.Session["returnURL"] = returnURL;

        }


        private void SetExport(ImportExportFiles ieFiles)
        {
            int count = ieFiles.ExportCount();
            LabelCount.Text = string.Format(" {0} file(s) ready to transmit ", count);
        }

        private void SetExport(ImportExportFilesOut ieFiles)
        {
            int count = ieFiles.ExportCount();
            LabelCount.Text = string.Format(" {0} file(s) ready to transmit ", count);
        }
        //******************************** SAVE SELECTION ***************************************************

        private void SaveSelection()
        {
            DataTable dt = (DataTable)ViewState["vendor"];
            for (int i = 0; i < dgVendor.Items.Count; i++)          // number of records in datagrid
            {
                ListItemType itemType = dgVendor.Items[i].ItemType;
                if (itemType.Equals(ListItemType.Item) || itemType.Equals(ListItemType.AlternatingItem))
                {
                    CheckBox cb = (CheckBox)dgVendor.Items[i].Cells[0].FindControl("chbSelect");
                    int index = dgVendor.Items[i].DataSetIndex;
                    dt.Rows[index]["Selection"] = (cb.Checked) ? true : false;

                    //					string vendorId = DataGridItemVendorId(dgVendor.Items[i]);
                    //					if (vendorId != "" && ViewState["vendor"] != null)
                    //					{
                    //						string filter = @"VENDORID = '" + vendorId + @"'";
                    //						DataRow[] dtrows = dt.Select(filter);
                    //						if (dtrows.Length > 0)
                    //						{
                    //							if (cb.Checked)
                    //								dtrows[0]["Selection"] = true;
                    //							else
                    //								dtrows[0]["Selection"] = false;
                    //						}
                    //					}
                }
            }
        }


        //------------------------------------------------------------------------------------------

        private string DataGridItemVendorId(DataGridItem dgItem)
        {
            return (dgItem.Cells[1].Text.Trim());
        }

        private string DataGridItemPo(DataGridItem dgItem)
        {
            return (dgItem.Cells[2].Text.Trim());
        }

        private string DataGridItemRelNo(DataGridItem dgItem)
        {
            string relno = string.Empty;
            if (dgItem.Cells[3].Text.Trim() != "")         // .Controls.Count > 0)
                relno = (dgItem.Cells[3].Text.Trim());
            return relno;
        }

        private string DataGridItemItemNo(DataGridItem dgItem)
        {
            return (dgItem.Cells[4].Text.Trim());
        }


        //--------------------------------------------------------------------------------------------

        #region Web Form Designer generated code
        override protected void OnInit(EventArgs e)
        {
            //
            // CODEGEN: This call is required by the ASP.NET Web Form Designer.
            //
            InitializeComponent();
            conn.ConnectionString = System.Configuration.ConfigurationSettings.AppSettings["cn.ConnectionString"];
            base.OnInit(e);
        }

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>

        private void InitializeComponent()
        {
            //System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(VendEdiOutProcess));
            this.daHdr = new System.Data.SqlClient.SqlDataAdapter();
            this.sqlDeleteCommand = new System.Data.SqlClient.SqlCommand();
            this.conn = new System.Data.SqlClient.SqlConnection();
            this.sqlInsertCommand = new System.Data.SqlClient.SqlCommand();
            this.sqlSelectCommand = new System.Data.SqlClient.SqlCommand();
            this.sqlUpdateCommand = new System.Data.SqlClient.SqlCommand();
            this.daDtl = new System.Data.SqlClient.SqlDataAdapter();
            this.sqlDeleteCommand2 = new System.Data.SqlClient.SqlCommand();
            this.sqlInsertCommand2 = new System.Data.SqlClient.SqlCommand();
            this.sqlSelectCommand2 = new System.Data.SqlClient.SqlCommand();
            this.sqlUpdateCommand2 = new System.Data.SqlClient.SqlCommand();
            // 
            // daHdr
            // 
            this.daHdr.DeleteCommand = this.sqlDeleteCommand;
            this.daHdr.InsertCommand = this.sqlInsertCommand;
            this.daHdr.SelectCommand = this.sqlSelectCommand;
            this.daHdr.TableMappings.AddRange(new System.Data.Common.DataTableMapping[] {
            new System.Data.Common.DataTableMapping("Table", "EDI70001", new System.Data.Common.DataColumnMapping[] {
                        new System.Data.Common.DataColumnMapping("VENDORID", "VENDORID"),
                        new System.Data.Common.DataColumnMapping("PONUMBER", "PONUMBER"),
                        new System.Data.Common.DataColumnMapping("RELEASENO", "RELEASENO"),
                        new System.Data.Common.DataColumnMapping("ITEMNMBR", "ITEMNMBR"),
                        new System.Data.Common.DataColumnMapping("RELDATE", "RELDATE"),
                        new System.Data.Common.DataColumnMapping("RELHORZDATE", "RELHORZDATE"),
                        new System.Data.Common.DataColumnMapping("CUMREQD", "CUMREQD"),
                        new System.Data.Common.DataColumnMapping("CUMRCVD", "CUMRCVD"),
                        new System.Data.Common.DataColumnMapping("FABAUTH", "FABAUTH"),
                        new System.Data.Common.DataColumnMapping("RAWAUTH", "RAWAUTH"),
                        new System.Data.Common.DataColumnMapping("PASTDUE", "PASTDUE"),
                        new System.Data.Common.DataColumnMapping("RELNOTES", "RELNOTES"),
                        new System.Data.Common.DataColumnMapping("Create_Trans_Set", "Create_Trans_Set"),
                        new System.Data.Common.DataColumnMapping("File_Id", "File_Id"),
                        new System.Data.Common.DataColumnMapping("Ready_To_Send", "Ready_To_Send"),
                        new System.Data.Common.DataColumnMapping("Grade", "Grade"),
                        new System.Data.Common.DataColumnMapping("Diameter", "Diameter"),
                        new System.Data.Common.DataColumnMapping("Length", "Length"),
                        new System.Data.Common.DataColumnMapping("MPS", "MPS")})});
            this.daHdr.UpdateCommand = this.sqlUpdateCommand;
            // 
            // sqlDeleteCommand
            // 
            this.sqlDeleteCommand.CommandText = "DELETE FROM [EDI70001] WHERE (([VENDORID] = @Original_VENDORID) AND ([PONUMBER] =" +
                " @Original_PONUMBER) AND ([RELEASENO] = @Original_RELEASENO) AND ([ITEMNMBR] = @" +
                "Original_ITEMNMBR))";
            this.sqlDeleteCommand.Connection = this.conn;
            this.sqlDeleteCommand.Parameters.AddRange(new System.Data.SqlClient.SqlParameter[] {
            new System.Data.SqlClient.SqlParameter("@Original_VENDORID", System.Data.SqlDbType.Char, 0, System.Data.ParameterDirection.Input, false, ((byte)(0)), ((byte)(0)), "VENDORID", System.Data.DataRowVersion.Original, null),
            new System.Data.SqlClient.SqlParameter("@Original_PONUMBER", System.Data.SqlDbType.Char, 0, System.Data.ParameterDirection.Input, false, ((byte)(0)), ((byte)(0)), "PONUMBER", System.Data.DataRowVersion.Original, null),
            new System.Data.SqlClient.SqlParameter("@Original_RELEASENO", System.Data.SqlDbType.Char, 0, System.Data.ParameterDirection.Input, false, ((byte)(0)), ((byte)(0)), "RELEASENO", System.Data.DataRowVersion.Original, null),
            new System.Data.SqlClient.SqlParameter("@Original_ITEMNMBR", System.Data.SqlDbType.Char, 0, System.Data.ParameterDirection.Input, false, ((byte)(0)), ((byte)(0)), "ITEMNMBR", System.Data.DataRowVersion.Original, null)});
            // 
            // conn
            // 
            this.conn.ConnectionString = "Data Source=199.178.116.106;Initial Catalog=RMI;Persist Security Info=True;User I" +
                "D=samm;Password=samm";
            this.conn.FireInfoMessageEventOnUserErrors = false;
            // 
            // sqlInsertCommand
            // 
            this.sqlInsertCommand.CommandText = "INSERT INTO [EDI70001] ([VENDORID], [PONUMBER], [RELEASENO], [ITEMNMBR], [RELDATE], [RELHORZDATE], [CUMREQD], [CUMRCVD], [FABAUTH], [RAWAUTH], [PASTDUE], [RELNOTES], [Create_Trans_Set], [File_Id], [Ready_To_Send], [Grade], [Diameter], [Length], [MPS]) VALUES (@VENDORID, @PONUMBER, @RELEASENO, @ITEMNMBR, @RELDATE, @RELHORZDATE, @CUMREQD, @CUMRCVD, @FABAUTH, @RAWAUTH, @PASTDUE, @RELNOTES, @Create_Trans_Set, @File_Id, @Ready_To_Send, @Grade, @Diameter, @Length, @MPS)";
            this.sqlInsertCommand.Connection = this.conn;
            this.sqlInsertCommand.Parameters.AddRange(new System.Data.SqlClient.SqlParameter[] {
            new System.Data.SqlClient.SqlParameter("@VENDORID", System.Data.SqlDbType.Char, 0, "VENDORID"),
            new System.Data.SqlClient.SqlParameter("@PONUMBER", System.Data.SqlDbType.Char, 0, "PONUMBER"),
            new System.Data.SqlClient.SqlParameter("@RELEASENO", System.Data.SqlDbType.Char, 0, "RELEASENO"),
            new System.Data.SqlClient.SqlParameter("@ITEMNMBR", System.Data.SqlDbType.Char, 0, "ITEMNMBR"),
            new System.Data.SqlClient.SqlParameter("@RELDATE", System.Data.SqlDbType.DateTime, 0, "RELDATE"),
            new System.Data.SqlClient.SqlParameter("@RELHORZDATE", System.Data.SqlDbType.DateTime, 0, "RELHORZDATE"),
            new System.Data.SqlClient.SqlParameter("@CUMREQD", System.Data.SqlDbType.Int, 0, "CUMREQD"),
            new System.Data.SqlClient.SqlParameter("@CUMRCVD", System.Data.SqlDbType.Int, 0, "CUMRCVD"),
            new System.Data.SqlClient.SqlParameter("@FABAUTH", System.Data.SqlDbType.Int, 0, "FABAUTH"),
            new System.Data.SqlClient.SqlParameter("@RAWAUTH", System.Data.SqlDbType.Int, 0, "RAWAUTH"),
            new System.Data.SqlClient.SqlParameter("@PASTDUE", System.Data.SqlDbType.Int, 0, "PASTDUE"),
            new System.Data.SqlClient.SqlParameter("@RELNOTES", System.Data.SqlDbType.Text, 0, "RELNOTES"),
            new System.Data.SqlClient.SqlParameter("@Create_Trans_Set", System.Data.SqlDbType.Char, 0, "Create_Trans_Set"),
            new System.Data.SqlClient.SqlParameter("@File_Id", System.Data.SqlDbType.Int, 0, "File_Id"),
            new System.Data.SqlClient.SqlParameter("@Ready_To_Send", System.Data.SqlDbType.Char, 0, "Ready_To_Send"),
            new System.Data.SqlClient.SqlParameter("@Grade", System.Data.SqlDbType.Char, 0, "Grade"),
            new System.Data.SqlClient.SqlParameter("@Diameter", System.Data.SqlDbType.Money, 0, "Diameter"),
            new System.Data.SqlClient.SqlParameter("@Length", System.Data.SqlDbType.Money, 0, "Length"),
            new System.Data.SqlClient.SqlParameter("@MPS", System.Data.SqlDbType.Char, 0, "MPS")});
            // 
            // sqlSelectCommand
            // 
            this.sqlSelectCommand.CommandText = @"SELECT     VENDORID, PONUMBER, RELEASENO, ITEMNMBR, RELDATE, RELHORZDATE, CUMREQD, CUMRCVD, FABAUTH, RAWAUTH, PASTDUE, RELNOTES, 
                      Create_Trans_Set, File_Id, Ready_To_Send, Grade, Diameter, Length, MPS
            FROM         EDI70001";
            this.sqlSelectCommand.Connection = this.conn;
            // 
            // sqlUpdateCommand
            // 
            this.sqlUpdateCommand.CommandText = "UPDATE [EDI70001] SET [VENDORID] = @VENDORID, [PONUMBER] = @PONUMBER, [RELEASENO] = @RELEASENO, [ITEMNMBR] = @ITEMNMBR, [RELDATE] = @RELDATE, [RELHORZDATE] = @RELHORZDATE, [CUMREQD] = @CUMREQD, [CUMRCVD] = @CUMRCVD, [FABAUTH] = @FABAUTH, [RAWAUTH] = @RAWAUTH, [PASTDUE] = @PASTDUE, [RELNOTES] = @RELNOTES, [Create_Trans_Set] = @Create_Trans_Set, [File_Id] = @File_Id, [Ready_To_Send] = @Ready_To_Send, [Grade] = @Grade, [Diameter] = @Diameter, [Length] = @Length, [MPS] = @MPS WHERE (([VENDORID] = @Original_VENDORID) AND ([PONUMBER] = @Original_PONUMBER) AND ([RELEASENO] = @Original_RELEASENO) AND ([ITEMNMBR] = @Original_ITEMNMBR))";
            this.sqlUpdateCommand.Connection = this.conn;
            this.sqlUpdateCommand.Parameters.AddRange(new System.Data.SqlClient.SqlParameter[] {
            new System.Data.SqlClient.SqlParameter("@VENDORID", System.Data.SqlDbType.Char, 0, "VENDORID"),
            new System.Data.SqlClient.SqlParameter("@PONUMBER", System.Data.SqlDbType.Char, 0, "PONUMBER"),
            new System.Data.SqlClient.SqlParameter("@RELEASENO", System.Data.SqlDbType.Char, 0, "RELEASENO"),
            new System.Data.SqlClient.SqlParameter("@ITEMNMBR", System.Data.SqlDbType.Char, 0, "ITEMNMBR"),
            new System.Data.SqlClient.SqlParameter("@RELDATE", System.Data.SqlDbType.DateTime, 0, "RELDATE"),
            new System.Data.SqlClient.SqlParameter("@RELHORZDATE", System.Data.SqlDbType.DateTime, 0, "RELHORZDATE"),
            new System.Data.SqlClient.SqlParameter("@CUMREQD", System.Data.SqlDbType.Int, 0, "CUMREQD"),
            new System.Data.SqlClient.SqlParameter("@CUMRCVD", System.Data.SqlDbType.Int, 0, "CUMRCVD"),
            new System.Data.SqlClient.SqlParameter("@FABAUTH", System.Data.SqlDbType.Int, 0, "FABAUTH"),
            new System.Data.SqlClient.SqlParameter("@RAWAUTH", System.Data.SqlDbType.Int, 0, "RAWAUTH"),
            new System.Data.SqlClient.SqlParameter("@PASTDUE", System.Data.SqlDbType.Int, 0, "PASTDUE"),
            new System.Data.SqlClient.SqlParameter("@RELNOTES", System.Data.SqlDbType.Text, 0, "RELNOTES"),
            new System.Data.SqlClient.SqlParameter("@Create_Trans_Set", System.Data.SqlDbType.Char, 0, "Create_Trans_Set"),
            new System.Data.SqlClient.SqlParameter("@File_Id", System.Data.SqlDbType.Int, 0, "File_Id"),
            new System.Data.SqlClient.SqlParameter("@Ready_To_Send", System.Data.SqlDbType.Char, 0, "Ready_To_Send"),
            new System.Data.SqlClient.SqlParameter("@Grade", System.Data.SqlDbType.Char, 0, "Grade"),
            new System.Data.SqlClient.SqlParameter("@Diameter", System.Data.SqlDbType.Money, 0, "Diameter"),
            new System.Data.SqlClient.SqlParameter("@Length", System.Data.SqlDbType.Money, 0, "Length"),
            new System.Data.SqlClient.SqlParameter("@MPS", System.Data.SqlDbType.Char, 0, "MPS"),
            new System.Data.SqlClient.SqlParameter("@Original_VENDORID", System.Data.SqlDbType.Char, 0, System.Data.ParameterDirection.Input, false, ((byte)(0)), ((byte)(0)), "VENDORID", System.Data.DataRowVersion.Original, null),
            new System.Data.SqlClient.SqlParameter("@Original_PONUMBER", System.Data.SqlDbType.Char, 0, System.Data.ParameterDirection.Input, false, ((byte)(0)), ((byte)(0)), "PONUMBER", System.Data.DataRowVersion.Original, null),
            new System.Data.SqlClient.SqlParameter("@Original_RELEASENO", System.Data.SqlDbType.Char, 0, System.Data.ParameterDirection.Input, false, ((byte)(0)), ((byte)(0)), "RELEASENO", System.Data.DataRowVersion.Original, null),
            new System.Data.SqlClient.SqlParameter("@Original_ITEMNMBR", System.Data.SqlDbType.Char, 0, System.Data.ParameterDirection.Input, false, ((byte)(0)), ((byte)(0)), "ITEMNMBR", System.Data.DataRowVersion.Original, null)});
            // 
            // daDtl
            // 
            this.daDtl.DeleteCommand = this.sqlDeleteCommand2;
            this.daDtl.InsertCommand = this.sqlInsertCommand2;
            this.daDtl.SelectCommand = this.sqlSelectCommand2;
            this.daDtl.TableMappings.AddRange(new System.Data.Common.DataTableMapping[] {
            new System.Data.Common.DataTableMapping("Table", "EDI70002", new System.Data.Common.DataColumnMapping[] {
                        new System.Data.Common.DataColumnMapping("VENDORID", "VENDORID"),
                        new System.Data.Common.DataColumnMapping("PONUMBER", "PONUMBER"),
                        new System.Data.Common.DataColumnMapping("RELEASENO", "RELEASENO"),
                        new System.Data.Common.DataColumnMapping("ITEMNMBR", "ITEMNMBR"),
                        new System.Data.Common.DataColumnMapping("REQDATE", "REQDATE"),
                        new System.Data.Common.DataColumnMapping("NETQTYREQD", "NETQTYREQD"),
                        new System.Data.Common.DataColumnMapping("CUMQTYREQD", "CUMQTYREQD"),
                        new System.Data.Common.DataColumnMapping("PASTDUE", "PASTDUE"),
                        new System.Data.Common.DataColumnMapping("REQTYPE", "REQTYPE")})});
            this.daDtl.UpdateCommand = this.sqlUpdateCommand2;
            // 
            // sqlDeleteCommand2
            // 
            this.sqlDeleteCommand2.CommandText = "DELETE FROM [EDI70002] WHERE (([VENDORID] = @Original_VENDORID) AND ([PONUMBER] = @Original_PONUMBER) AND ([RELEASENO] = @Original_RELEASENO) AND ([ITEMNMBR] = @Original_ITEMNMBR) AND ([REQDATE] = @Original_REQDATE))";
            this.sqlDeleteCommand2.Connection = this.conn;
            this.sqlDeleteCommand2.Parameters.AddRange(new System.Data.SqlClient.SqlParameter[] {
            new System.Data.SqlClient.SqlParameter("@Original_VENDORID", System.Data.SqlDbType.Char, 0, System.Data.ParameterDirection.Input, false, ((byte)(0)), ((byte)(0)), "VENDORID", System.Data.DataRowVersion.Original, null),
            new System.Data.SqlClient.SqlParameter("@Original_PONUMBER", System.Data.SqlDbType.Char, 0, System.Data.ParameterDirection.Input, false, ((byte)(0)), ((byte)(0)), "PONUMBER", System.Data.DataRowVersion.Original, null),
            new System.Data.SqlClient.SqlParameter("@Original_RELEASENO", System.Data.SqlDbType.Char, 0, System.Data.ParameterDirection.Input, false, ((byte)(0)), ((byte)(0)), "RELEASENO", System.Data.DataRowVersion.Original, null),
            new System.Data.SqlClient.SqlParameter("@Original_ITEMNMBR", System.Data.SqlDbType.Char, 0, System.Data.ParameterDirection.Input, false, ((byte)(0)), ((byte)(0)), "ITEMNMBR", System.Data.DataRowVersion.Original, null),
            new System.Data.SqlClient.SqlParameter("@Original_REQDATE", System.Data.SqlDbType.DateTime, 0, System.Data.ParameterDirection.Input, false, ((byte)(0)), ((byte)(0)), "REQDATE", System.Data.DataRowVersion.Original, null)});
            // 
            // sqlInsertCommand2
            // 
            this.sqlInsertCommand2.CommandText = @"INSERT INTO [EDI70002] ([VENDORID], [PONUMBER], [RELEASENO], [ITEMNMBR], [REQDATE], [NETQTYREQD], [CUMQTYREQD], [PASTDUE], [REQTYPE]) VALUES (@VENDORID, @PONUMBER, @RELEASENO, @ITEMNMBR, @REQDATE, @NETQTYREQD, @CUMQTYREQD, @PASTDUE, @REQTYPE)";
            this.sqlInsertCommand2.Connection = this.conn;
            this.sqlInsertCommand2.Parameters.AddRange(new System.Data.SqlClient.SqlParameter[] {
            new System.Data.SqlClient.SqlParameter("@VENDORID", System.Data.SqlDbType.Char, 0, "VENDORID"),
            new System.Data.SqlClient.SqlParameter("@PONUMBER", System.Data.SqlDbType.Char, 0, "PONUMBER"),
            new System.Data.SqlClient.SqlParameter("@RELEASENO", System.Data.SqlDbType.Char, 0, "RELEASENO"),
            new System.Data.SqlClient.SqlParameter("@ITEMNMBR", System.Data.SqlDbType.Char, 0, "ITEMNMBR"),
            new System.Data.SqlClient.SqlParameter("@REQDATE", System.Data.SqlDbType.DateTime, 0, "REQDATE"),
            new System.Data.SqlClient.SqlParameter("@NETQTYREQD", System.Data.SqlDbType.Int, 0, "NETQTYREQD"),
            new System.Data.SqlClient.SqlParameter("@CUMQTYREQD", System.Data.SqlDbType.Int, 0, "CUMQTYREQD"),
            new System.Data.SqlClient.SqlParameter("@PASTDUE", System.Data.SqlDbType.Int, 0, "PASTDUE"),
            new System.Data.SqlClient.SqlParameter("@REQTYPE", System.Data.SqlDbType.Char, 0, "REQTYPE")});
            // 
            // sqlSelectCommand2
            // 
            this.sqlSelectCommand2.CommandText = "SELECT     VENDORID, PONUMBER, RELEASENO, ITEMNMBR, REQDATE, NETQTYREQD, CUMQTYRE" +
                "QD, PASTDUE, REQTYPE FROM EDI70002";
            this.sqlSelectCommand2.Connection = this.conn;
            // 
            // sqlUpdateCommand2
            // 
            this.sqlUpdateCommand2.CommandText = @"UPDATE [EDI70002] SET [VENDORID] = @VENDORID, [PONUMBER] = @PONUMBER, [RELEASENO] = @RELEASENO, [ITEMNMBR] = @ITEMNMBR, [REQDATE] = @REQDATE, [NETQTYREQD] = @NETQTYREQD, [CUMQTYREQD] = @CUMQTYREQD, [PASTDUE] = @PASTDUE, [REQTYPE] = @REQTYPE WHERE (([VENDORID] = @Original_VENDORID) AND ([PONUMBER] = @Original_PONUMBER) AND ([RELEASENO] = @Original_RELEASENO) AND ([ITEMNMBR] = @Original_ITEMNMBR) AND ([REQDATE] = @Original_REQDATE))";
            this.sqlUpdateCommand2.Connection = this.conn;
            this.sqlUpdateCommand2.Parameters.AddRange(new System.Data.SqlClient.SqlParameter[] {
            new System.Data.SqlClient.SqlParameter("@VENDORID", System.Data.SqlDbType.Char, 0, "VENDORID"),
            new System.Data.SqlClient.SqlParameter("@PONUMBER", System.Data.SqlDbType.Char, 0, "PONUMBER"),
            new System.Data.SqlClient.SqlParameter("@RELEASENO", System.Data.SqlDbType.Char, 0, "RELEASENO"),
            new System.Data.SqlClient.SqlParameter("@ITEMNMBR", System.Data.SqlDbType.Char, 0, "ITEMNMBR"),
            new System.Data.SqlClient.SqlParameter("@REQDATE", System.Data.SqlDbType.DateTime, 0, "REQDATE"),
            new System.Data.SqlClient.SqlParameter("@NETQTYREQD", System.Data.SqlDbType.Int, 0, "NETQTYREQD"),
            new System.Data.SqlClient.SqlParameter("@CUMQTYREQD", System.Data.SqlDbType.Int, 0, "CUMQTYREQD"),
            new System.Data.SqlClient.SqlParameter("@PASTDUE", System.Data.SqlDbType.Int, 0, "PASTDUE"),
            new System.Data.SqlClient.SqlParameter("@REQTYPE", System.Data.SqlDbType.Char, 0, "REQTYPE"),
            new System.Data.SqlClient.SqlParameter("@Original_VENDORID", System.Data.SqlDbType.Char, 0, System.Data.ParameterDirection.Input, false, ((byte)(0)), ((byte)(0)), "VENDORID", System.Data.DataRowVersion.Original, null),
            new System.Data.SqlClient.SqlParameter("@Original_PONUMBER", System.Data.SqlDbType.Char, 0, System.Data.ParameterDirection.Input, false, ((byte)(0)), ((byte)(0)), "PONUMBER", System.Data.DataRowVersion.Original, null),
            new System.Data.SqlClient.SqlParameter("@Original_RELEASENO", System.Data.SqlDbType.Char, 0, System.Data.ParameterDirection.Input, false, ((byte)(0)), ((byte)(0)), "RELEASENO", System.Data.DataRowVersion.Original, null),
            new System.Data.SqlClient.SqlParameter("@Original_ITEMNMBR", System.Data.SqlDbType.Char, 0, System.Data.ParameterDirection.Input, false, ((byte)(0)), ((byte)(0)), "ITEMNMBR", System.Data.DataRowVersion.Original, null),
            new System.Data.SqlClient.SqlParameter("@Original_REQDATE", System.Data.SqlDbType.DateTime, 0, System.Data.ParameterDirection.Input, false, ((byte)(0)), ((byte)(0)), "REQDATE", System.Data.DataRowVersion.Original, null)});

            //Event
            this.dgVendor.ItemDataBound += new System.Web.UI.WebControls.DataGridItemEventHandler(this.dgVendor_ItemDataBound);

        }
        #endregion

        protected void rblSelection_SelectedIndexChanged(object sender, System.EventArgs e)
        {
            dgVendor.CurrentPageIndex = 0;
            Session.Remove("PageId");
            Session.Remove("iMinLimit");
            Session.Remove("iMaxLimit");
            hdnIsCheckedAll.Value = "0";
            txtSearch.Text = string.Empty;
            ViewState.Remove("isSearch");
            GetSelection(true);
        }

        //---------------------------------------------------------------------------------------------

        private void GetSelection(bool clearSelection)
        {
            DataTable dt_prev = (DataTable)ViewState["vendor"];
            string searchParam = string.Empty;
            Boolean isSearch = false;

            ViewState.Remove("vendor");
            if (rblSelection.SelectedIndex >= 0)
            {
                string sel = rblSelection.SelectedItem.Value;
                string sql = string.Empty;
                int iMinLimit = 0;
                int iMaxLimit = 0;

                if (Session["iMinLimit"] != null && Session["iMaxLimit"] != null)
                {
                    iMinLimit = Convert.ToInt32(Session["iMinLimit"]);
                    iMaxLimit = Convert.ToInt32(Session["iMaxLimit"]);
                    if (iMinLimit != 1)
                        btnTopPrev.Visible = btnBottomPrevious.Visible = true;
                    else
                        btnTopPrev.Visible = btnBottomPrevious.Visible = false;
                }
                else
                {
                    iMinLimit = 1;
                    iMaxLimit = 50;
                    Session["PageId"] = 1;
                    btnTopNext.Visible = btnBottomNext.Visible = true;
                    btnTopPrev.Visible = btnBottomPrevious.Visible = false;
                }

                if (ViewState["isSearch"] != null)
                    isSearch = Convert.ToBoolean(ViewState["isSearch"]);

                if (isSearch)
                    searchParam = string.Format("WHERE VENDORID LIKE '%{0}%'", txtSearch.Text);
                try
                {
                    if (sel == "New")
                    {
                        //sql = "select * from EDI7001V";         //  View with multiple files
                        sql = @"SELECT * FROM(SELECT *,Row_number()OVER (ORDER BY VENDORID) AS Row_Num,COUNT(*) OVER (PARTITION BY 1) AS RowsCnt FROM                                  EDI7001V " + searchParam + ") AS TempTable WHERE Row_Num BETWEEN " + iMinLimit + " AND " + iMaxLimit + @"";
                        ImportVendors();
                    }

                    if (sel == "History")
                    {
                        //sql = "select * from EDI7003V";         //  View with multiple files
                        sql = "SELECT * FROM(SELECT *,Row_number() OVER (ORDER BY VENDORID) AS Row_Num,COUNT(*) OVER (PARTITION BY 1) AS RowsCnt FROM                                  EDI7003V " + searchParam + ") AS TempTable WHERE Row_Num BETWEEN " + iMinLimit + " AND " + iMaxLimit + @"";
                    }

                    if (sql != string.Empty)
                    {
                        DataTable dt = Vit.GetDataRecords(sql);
                        int RowsCnt = 0;

                        if (dt.Rows.Count > 0)
                            RowsCnt = Convert.ToInt32(dt.Rows[0]["RowsCnt"]);

                        if (iMaxLimit >= RowsCnt)
                            btnTopNext.Visible = btnBottomNext.Visible = false;
                        else
                            btnTopNext.Visible = btnBottomNext.Visible = true;

                        dt.Columns.Remove("RowsCnt");
                        dt.Columns.Remove("Row_Num");

                        DataColumn dc = new DataColumn("Selection", typeof(bool));
                        dc.DefaultValue = false;
                        dt.Columns.Add(dc);

                        if (!clearSelection)           // save previous selections if going to next page...
                        {
                            for (int i = 0; i < dt.Rows.Count; i++)
                            {
                                string vi = Vit.GetFieldValue(dt.Rows[i], "VENDORID");
                                string po = Vit.GetFieldValue(dt.Rows[i], "PONUMBER");
                                string rn = Vit.GetFieldValue(dt.Rows[i], "RELEASENO");
                                string it = Vit.GetFieldValue(dt.Rows[i], "ITEMNMBR");

                                DataRow[] dr_prev = dt_prev.Select("VENDORID = '" + vi + "' AND PONUMBER = '" + po + "' AND RELEASENO = '" + rn + "' AND ITEMNMBR = '" + it + "'");
                                if (dr_prev.Length > 0)
                                    dt.Rows[i]["Selection"] = dr_prev[0]["Selection"];
                            }
                        }

                        ViewState["vendor"] = dt;            // assign datatable to viewstate
                    }
                }
                catch (Exception ex)
                {
                    ObjMasterClass.WriteLogToFile(ex);
                }

                BindDataGrid();
            }
        }

        //********************************************************************************************************
        //************************ IMPORT NEW RECORDS FROM DEXTERITY INTO EDI70001 *******************************

        private void ImportVendors()
        {
            //DataTable hdTbl = GetXmlRows("VR830H.xml");
            //DataTable dtTbl = GetXmlRows("VR830D.xml");

            try
            {
                DataRow[] hdRow = GetXmlRows("VR830H.xml");
                if (hdRow != null)
                    UpdateProcessing(hdRow, daHdr, "EDI70001", "830");

                DataRow[] dtRow = GetXmlRows("VR830D.xml");
                if (dtRow != null)
                    UpdateProcessing(dtRow, daDtl, "EDI70002", "830");


                DataRow[] hdRow2 = GetXmlRows("VR862H.xml");
                if (hdRow2 != null)
                    UpdateProcessing(hdRow2, daHdr, "EDI70001", "862");

                DataRow[] dtRow2 = GetXmlRows("VR862D.xml");
                if (dtRow2 != null)
                    UpdateProcessing(dtRow2, daDtl, "EDI70002", "862");

            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }



        //**************************** CHECK FOLDER FOR NEW RECORDS TO IMPORT ********************************

        private DataRow[] GetXmlRows(string fileName)
        {
            string path = string.Format("{0}/Integrated/InVendors/{1}", Server.MapPath(Request.ApplicationPath), fileName);
            if (File.Exists(path))
            {
                DataSet ds = new DataSet();
                ds.ReadXml(path);
                if (ds.Tables.Count > 0)
                {
                    File.Delete(path);
                    return ds.Tables[0].Select();
                }
            }
            return null;
        }

        //****************************************************************************************************

        //private void UpdateProcessing(DataTable fromTable, SqlDataAdapter da, string tname)
        private void UpdateProcessing(DataRow[] rows, SqlDataAdapter da, string tname, string tset)
        {
            try
            {
                DataTable toTable = new DataTable(tname);
                da.Fill(toTable);

                foreach (DataRow fromRow in rows)
                {
                    DataRow toRow = toTable.NewRow();

                    //foreach(DataColumn toCol in toRow.Table.Columns)
                    //    SetValue(fromRow, toRow, toCol.ColumnName);

                    if (tname == "EDI70001")
                    {
                        SetValue(fromRow, "Vendor_ID", toRow, "VENDORID");
                        SetValue(fromRow, "PO_Number", toRow, "PONUMBER");
                        SetValue(fromRow, "RELEASENO", toRow, "RELEASENO");
                        SetValue(fromRow, "Item_Number", toRow, "ITEMNMBR");
                        SetValue(fromRow, "RELDATE", toRow, "RELDATE");
                        SetValue(fromRow, "RELHORZDATE", toRow, "RELHORZDATE");
                        SetValue(fromRow, "CUMREQD", toRow, "CUMREQD");
                        SetValue(fromRow, "CUMRCVD", toRow, "CUMRCVD");
                        SetValue(fromRow, "FABAUTH", toRow, "FABAUTH");
                        SetValue(fromRow, "RAWAUTH", toRow, "RAWAUTH");
                        SetValue(fromRow, "PASTDUE", toRow, "PASTDUE");
                        SetValue(fromRow, "RELNOTES", toRow, "RELNOTES");
                        SetValue(tset, toRow, "Create_Trans_Set");
                        SetValue(fromRow, "File_Id", toRow, "File_Id");
                        SetValue(fromRow, "Grade", toRow, "Grade");
                        SetValue(fromRow, "Diameter", toRow, "Diameter");
                        SetValue(fromRow, "Length", toRow, "Length");
                        SetValue(fromRow, "MPS", toRow, "MPS");
                    }

                    if (tname == "EDI70002")
                    {
                        SetValue(fromRow, "Vendor_ID", toRow, "VENDORID");
                        SetValue(fromRow, "PO_Number", toRow, "PONUMBER");
                        SetValue(fromRow, "RELEASENO", toRow, "RELEASENO");
                        SetValue(fromRow, "Item_Number", toRow, "ITEMNMBR");
                        SetValue(fromRow, "Required_Date", toRow, "REQDATE");
                        SetValue(fromRow, "NETQTYREQD", toRow, "NETQTYREQD");
                        SetValue(fromRow, "CUMQTYREQD", toRow, "CUMQTYREQD");
                        SetValue(fromRow, "PASTDUE", toRow, "PASTDUE");
                        SetValue(fromRow, "REQTYPE", toRow, "REQTYPE");
                    }


                    toTable.Rows.Add(toRow);
                }
                UpdateTable(da, toTable);
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }


        //****************************************************************************************************

        private void SetValue(DataRow fromRow, DataRow toRow, string name)
        {
            SetValue(fromRow, name, toRow, name);
        }


        private void SetValue(DataRow fromRow, string fname, DataRow toRow, string tname)
        {
            if (toRow.Table.Columns.Contains(tname))
            {
                Object o = Convert.DBNull;
                if (fromRow.Table.Columns.Contains(fname))
                {
                    Type type = toRow.Table.Columns[tname].DataType;
                    string val = Vit.GetFieldValue(fromRow, fname);

                    if (type == typeof(string))
                    {
                        if (val.Length == 0 && !toRow.Table.Columns[tname].AllowDBNull)
                            o = " ";
                        else
                            o = val;
                    }
                    if (type == typeof(int) && val != "")
                        o = Convert.ToInt32(val);
                    if (type == typeof(decimal) && val != "")
                        o = Convert.ToDecimal(val);
                    if (type == typeof(DateTime))
                        o = fromRow[fname];
                }
                toRow[tname] = o;
            }
        }


        private void SetValue(string val, DataRow toRow, string tname)
        {
            if (toRow.Table.Columns.Contains(tname))
            {
                Object o = Convert.DBNull;

                Type type = toRow.Table.Columns[tname].DataType;
                if (type == typeof(string))
                    o = val;
                if (type == typeof(int) && val != "")
                    o = Convert.ToInt32(val);
                if (type == typeof(decimal) && val != "")
                    o = Convert.ToDecimal(val);

                toRow[tname] = o;
            }
        }

        private void UpdateTable(SqlDataAdapter da, DataTable dt)
        {
            try
            {
                da.Update(dt);
                dt.AcceptChanges();
            }
            catch (SqlException ex)
            {
                dt.RejectChanges();
                ObjMasterClass.WriteLogToFile(ex);
            }
        }


        //******************************************************************************************************

        private void BindDataGrid()
        {
            object o = ViewState["vendor"];
            if (o != null)
            {
                DataView dv = new DataView((DataTable)o);
                dgVendor.DataSource = dv;
            }
            else
                dgVendor.DataSource = null;

            dgVendor.DataBind();
        }

        protected void btnSearch_click(object sender, EventArgs e)
        {
            dgVendor.CurrentPageIndex = 0;
            Session.Remove("PageId");
            Session.Remove("iMinLimit");
            Session.Remove("iMaxLimit");
            hdnIsCheckedAll.Value = "0";
            ViewState["isSearch"] = true;
            GetSelection(true);
        }

        //*****************************************************************************************************
        //************************************* PROCESS BUTTON ************************************************		

        public void btnProcess_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            if (!IsValid)
                return;

            try
            {
                foreach (DataGridItem dgItem in this.dgVendor.Items)
                {
                    ListItemType itemType = dgItem.ItemType;
                    if (itemType.Equals(ListItemType.Item) || itemType.Equals(ListItemType.AlternatingItem))
                    {
                        CheckBox cb = (CheckBox)dgItem.Cells[0].FindControl("chbSelect");
                        if (cb.Checked)
                        {
                            string sql = null;

                            string ven = DataGridItemVendorId(dgItem);
                            string po = DataGridItemPo(dgItem);
                            string rel = DataGridItemRelNo(dgItem);
                            string itm = DataGridItemItemNo(dgItem);

                            ClearFileId(DataGridItemFileId(dgItem));

                            if (ven.Length > 0)                  // if vendor exists
                            {
                                // read trading partner Id file.
                                sql = @"SELECT Intchg_Hdr_Type, Group_Ver_Id FROM EDI00100 WHERE Tp_Id = '" + ven + "'";
                                DataTable dt = Vit.GetDataRecords(sql);

                                string iht = string.Empty;
                                if (dt.Rows.Count > 0)
                                    iht = Vit.GetFieldValue(dt.Rows[0], "Intchg_Hdr_Type");

                                if (iht.Length > 0)       // interchange hdr type (ISA or UNB)
                                {
                                    DataRow hdrRow = GetVendorHeaderRow(ven, po, rel, itm);      // get EDI70001 records
                                    string ts = GetTransSet(iht, hdrRow);
                                    if (ts != null)
                                    {
                                        CreateOverlayAssembly(ven, ts, hdrRow);   // vendor, trans set, hdr row
                                        CreateFile(ven, po, rel, itm, ts);                  //
                                    }
                                }
                            }
                        }
                    }
                }
                ImportExportFiles ieFiles = new ImportExportFiles(Server.MapPath(Request.ApplicationPath) + "\\EdiDocs");
                SetExport(ieFiles);
                GetSelection(false);
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        //-------------------------------------------------------------------------------------------------------

        private string GetTransSet(string hdrType, DataRow hdrRow)
        {
            string ts = null;
            string tsType = null;

            tsType = Vit.GetFieldValue(hdrRow, "Create_Trans_Set");

            if (hdrType == "ISA")
            {
                ts = tsType;                //  "830";   830 or 862
            }

            if (hdrType == "UNB")
            {
                ts = "DLFR";
            }
            return ts;
        }


        //--------------------------------------- GET OVERLAYS ----------------------------------------------

        private void CreateOverlayAssembly(string ven, string ts, DataRow hdrRow)
        {
            Overlay = null;
            OverlayInfo = null;

            try
            {
                ven = ven.ToUpper();
                if (File.Exists(AppDomain.CurrentDomain.BaseDirectory + "bin/overlay/FrontOffice.Edi.Overlay." + ven + ".dll"))
                {
                    AppDomain.CurrentDomain.AppendPrivatePath("bin\\overlay");
                    Assembly.Load("FrontOffice.Edi.Overlay");
                    Assembly assembly = Assembly.Load("FrontOffice.Edi.Overlay." + ven);
                    AppDomain.CurrentDomain.ClearPrivatePath();

                    Type type = assembly.GetType("FrontOffice.Edi.Overlay." + ven + ".Overlay" + ven);

                    Object[] args = new object[] { hdrRow, ts };
                    Overlay = Activator.CreateInstance(type, args);

                    OverlayInfo = type.GetMethod("ProcessSegment");
                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        //---------------------------- READ VENDOR HEADER FILE (EDI70001) -----------------------------------

        private DataRow GetVendorHeaderRow(string ven, string po, string rel, string itm)
        {
            string hdrName = GetHeaderFileName(ven, po, rel, itm);

            string Sql = "SELECT * FROM " + hdrName + " WHERE (VENDORID  = '" + ven + "' AND PONUMBER = '" + po + "' AND " +
                                                              "RELEASENO = '" + rel + "' AND ITEMNMBR = '" + itm + "')";

            DataTable dt = Vit.GetDataRecords(Sql);

            if (dt != null && dt.Rows.Count > 0)
                return dt.Rows[0];
            else
                return null;
        }


        private string GetHeaderFileName(string vendorId, string poNo, string rlseNo, string itmNo)
        {
            string sql = "SELECT VENDORID, PONUMBER, RELEASENO, ITEMNMBR FROM EDI70001 " + "WHERE (VENDORID  = '" + vendorId + "' AND " +
                                                                                                  "PONUMBER  = '" + poNo + "' AND " +
                                                                                                  "RELEASENO = '" + rlseNo + "' AND " +
                                                                                                  "ITEMNMBR  = '" + itmNo + "')";

            string ven = Vit.GetScalar(sql);
            return (ven != null) ? "EDI70001" : "EDI70003";         // NEW OR HISTORY 
        }


        //------------------------------------------------------------------------------------------------------

        private string DataGridItemFileId(DataGridItem dgItem)
        {
            HyperLink fileId = (HyperLink)dgItem.Cells[7].Controls[0];
            string url = fileId.NavigateUrl;
            if (url != null && url != "")
            {
                string[] urlSplit = url.Split(new char[] { '=', '&' });
                if (urlSplit.Length > 1)
                    return urlSplit[1].Trim();
            }
            return "";
        }

        private void ClearFileId(string fileId)
        {
            if (fileId != "")
            {
                SqlCommand command = new SqlCommand();
                command.CommandText = "UPDATE EDI70001 (File_Id) VALUES (@File_Id) WHERE File_Id = " + fileId;
                command.CommandType = CommandType.Text;
                command.CommandTimeout = 30;
                command.Parameters.Add("@File_Id", SqlDbType.Int, 4, "File_Id");
                command.Parameters["@File_Id"].Value = Convert.DBNull;
                Vit.UpdateDB(command);
                command.CommandText = "UPDATE EDI70003 (File_Id) VALUES (@File_Id) WHERE File_Id = " + fileId;
                Vit.UpdateDB(command);

                Vit.UpdateDB("DELETE FROM EDI20000 WHERE File_Id = " + fileId);
            }
        }

        //========================================================================================

        protected void btnInManual_Click(object sender, System.EventArgs e)
        {

        }

        protected void btnOutManual_Click(object sender, System.EventArgs e)
        {

        }

        private void dgVendor_PageIndexChanged(object source, System.Web.UI.WebControls.DataGridPageChangedEventArgs e)
        {
            dgVendor.CurrentPageIndex = e.NewPageIndex;
            BindDataGrid();
        }

        //==========================================================================================

        private void dgVendor_ItemDataBound(object sender, System.Web.UI.WebControls.DataGridItemEventArgs e)
        {
            DataGridItem dgi = (DataGridItem)e.Item;

            if (dgi.ItemType.Equals(ListItemType.Header))
            {
                foreach (TableCell objTableCell in e.Item.Cells)
                {
                    if (objTableCell.HasControls())
                    {
                        LinkButton objLnkBtn = (LinkButton)objTableCell.Controls[0];
                        if (objLnkBtn != null)
                        {
                            System.Web.UI.WebControls.Image icon = new System.Web.UI.WebControls.Image();
                            icon.ImageUrl = (SortAscend) ? "~/images/sort-asc.png" : "~/Images/sort-desc.png";
                            icon.ToolTip = (SortAscend) ? "sorted by ascending order" : "sorted by descending order";

                            if (SortColumn == objLnkBtn.CommandArgument)
                            {
                                objTableCell.Controls.Add(new LiteralControl("&nbsp;"));
                                objTableCell.Controls.Add(icon);
                            }
                        }
                    }
                }
            }
        }

        private void ReadyToSend_Click(object sender, System.Web.UI.WebControls.CommandEventArgs e)
        {
            GetSelection(false);
        }

        public void btnClear_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            rblSelection.ClearSelection();
            Session.Remove("PageId");
            Session.Remove("iMinLimit");
            Session.Remove("iMaxLimit");
            hdnIsCheckedAll.Value = "0";
            ViewState.Remove("isSearch");
            GetSelection(true);
        }

        //---------------------------------------------------------------------------------------------------

        public void btnDelete_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            if (!IsValid)
                return;
            try
            {
                foreach (DataGridItem dgItem in this.dgVendor.Items)
                {
                    ListItemType itemType = dgItem.ItemType;
                    if (itemType.Equals(ListItemType.Item) || itemType.Equals(ListItemType.AlternatingItem))
                    {
                        CheckBox cb = (CheckBox)dgItem.Cells[0].FindControl("chbSelect");
                        if (cb.Checked)
                        {
                            string ven = DataGridItemVendorId(dgItem);
                            string po = DataGridItemPo(dgItem);
                            string rel = DataGridItemRelNo(dgItem);
                            string itm = DataGridItemItemNo(dgItem);

                            string hdr = GetHeaderFileName(ven, po, rel, itm);
                            string dtl = (hdr == "EDI70001") ? "EDI70002" : "EDI70004";

                            string sql = "DELETE FROM " + dtl + " WHERE (VENDORID  = '" + ven + "' AND " +
                                                                        "PONUMBER  = '" + po + "' AND " +
                                                                        "RELEASENO = '" + rel + "' AND " +
                                                                        "ITEMNMBR  = '" + itm + "')";

                            Vit.UpdateDB(sql);


                            sql = "SELECT File_Id FROM " + hdr + " WHERE (File_Id = (SELECT File_Id FROM " + hdr +
                                                       " WHERE (VENDORID  = '" + ven + "' AND " +
                                                               "PONUMBER  = '" + po + "' AND " +
                                                               "RELEASENO = '" + rel + "' AND " +
                                                               "ITEMNMBR  = '" + itm + "')))";

                            DataTable dt = Vit.GetDataRecords(sql);

                            sql = "DELETE FROM " + hdr + " WHERE (VENDORID  = '" + ven + "' AND " +
                                                                  "PONUMBER  = '" + po + "' AND " +
                                                                  "RELEASENO = '" + rel + "' AND " +
                                                                  "ITEMNMBR  = '" + itm + "')";

                            Vit.UpdateDB(sql);

                            if (dt.Rows.Count == 1)
                            {
                                string fileId = Vit.GetFieldValue(dt.Rows[0], "File_Id");
                                if (fileId != "")
                                {
                                    sql = "DELETE FROM EDI20000 WHERE File_Id = " + Vit.GetFieldValue(dt.Rows[0], "File_Id");
                                    Vit.UpdateDB(sql);
                                }
                            }
                        }
                    }
                }
                //dgVendor.CurrentPageIndex = 0;
                ImportExportFiles ieFiles = new ImportExportFiles(Server.MapPath(Request.ApplicationPath) + "\\EdiDocs");
                SetExport(ieFiles);
                GetSelection(true);
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }


        //----------------------------------------- CREATE FILE ------------------------------------------------------	

        private void CreateFile(string ven, string po, string rel, string itm, string ts)
        {
            OutboundVendorMapProcess MapProcess = new OutboundVendorMapProcess();
            MapProcess.Vend = ven;
            MapProcess.PoNum = po;
            MapProcess.RelNo = rel;
            MapProcess.ItemNo = itm;

            MapProcess.TransSetId = ts;

            bool status = SetMapProcessFromTpFile(MapProcess);
            if (!status)
                return;

            string path = Server.MapPath(Request.ApplicationPath) + "\\Temp\\" + MapProcess.OutboundFileName;
            HLcount = 0;
            HLcountT = 0;
            CPScount = 0;
            Linecount = 0;

            Stream outputStream = null;
            try
            {
                outputStream = File.Open(path, FileMode.Create, FileAccess.Write, FileShare.ReadWrite);
                MapProcess.RowCreated += new OutboundMapRowEventHandler(this.MapProcess_RowCreated);

                MapProcess.BuildMap();  			//PrintMapPair(outputStream, MapProcess.Map); 

                ArrayList al = MapProcess.BindMap();
                MapProcess.NumOfSeg = al.Count + 2;  // ST + SE 

                AddSegment("ST", MapProcess, al);
                AddSegment("GS", MapProcess, al);
                AddSegment("ISA", MapProcess, al);
                // pos end
                AddSegment("SE", MapProcess, al);
                AddSegment("GE", MapProcess, al);
                AddSegment("IEA", MapProcess, al);

                foreach (string s in al)
                {
                    char[] charArray = s.ToCharArray();
                    foreach (char c in charArray)
                        outputStream.WriteByte(Convert.ToByte(c));
                    if (s.Length >= 3 && s.Substring(0, 3) == "ISA")
                    {
                        outputStream.WriteByte(Convert.ToByte(MapProcess.Separator.ToCharArray()[0]));
                        outputStream.WriteByte(Convert.ToByte(MapProcess.SubElemSep.ToCharArray()[0]));
                    }
                    outputStream.WriteByte(Convert.ToByte(MapProcess.SegTerm.ToCharArray()[0]));
                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
            finally
            {
                outputStream.Close();
            }

            DataUpdate(path, ven, po, rel, itm);                // update file EDI20000
            CtlNoUpdate(MapProcess);
        }

        //-------------------------------- UPDATE TABLE EDI20000 -------------------------------------------------

        private void DataUpdate(string path, string ven, string po, string rel, string itm)
        {
            FileStream fs = null;
            try
            {
                fs = File.Open(path, FileMode.Open);
                int fileSize = (int)fs.Length;
                if (fileSize != 0)
                {
                    byte[] fileData = new byte[fileSize];

                    fs.Read(fileData, 0, fileSize);
                    SqlCommand command = new SqlCommand();
                    command.CommandText = "INSERT INTO EDI20000 (File_Name, File_Size, File_Data) VALUES (@File_Name, @File_Size, @File_Data) SELECT @@IDENTITY AS [@@IDENTITY]";
                    command.CommandType = CommandType.Text;
                    command.CommandTimeout = 30;
                    command.Parameters.Add("@File_Name", SqlDbType.NChar, 255, "File_Id");
                    command.Parameters.Add("@File_Data", SqlDbType.Image, 2147483647, "Log_Data");
                    command.Parameters.Add("@File_Size", SqlDbType.Real, 4, "Log_Size");

                    string[] pathArray = path.Split(new char[] { '\\' });
                    string fileName = pathArray[pathArray.Length - 1];

                    DateTime fileDate = new DateTime(DateTime.Now.Ticks);
                    command.Parameters["@File_Name"].Value = fileName;
                    command.Parameters["@File_Data"].Value = fileData;
                    command.Parameters["@File_Size"].Value = fileSize;

                    string fileId = Vit.GetScalar(command);
                    if (fileId != null)
                    {
                        string sql = "UPDATE " + GetHeaderFileName(ven, po, rel, itm) + " SET File_Id = " + fileId + @"WHERE (VENDORID  = '" + ven + @"') AND
																							                                 (PONUMBER  = '" + po + @"') AND
                                                                                                                             (RELEASENO = '" + rel + @"') AND
                                                                                                                             (ITEMNMBR  = '" + itm + @"')";
                        Vit.UpdateDB(sql);
                    }
                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
            finally
            {
                fs.Close();
                if (File.Exists(path))
                    File.Delete(path);
            }
        }

        private void CtlNoUpdate(OutboundVendorMapProcess mp)
        {
            string sql = "UPDATE EDI00100 SET Tset_Ctl_No = " + mp.TsetCtlNo + ", Intchg_Ctl_No = " + long.Parse(mp.IntchgCtlNo) + ", Func_Grp_Ctl_No = " + mp.FuncGrpCtlNo + " WHERE Tp_Id = '" + mp.Vend + "'";
            Vit.UpdateDB(sql);
        }

        //========================================================================================================

        private bool SetMapProcessFromTpFile(OutboundVendorMapProcess mp)
        {
            //Elem_Sep, Seg_Term, Outbound_File_Name, Tset_Ctl_No
            string sql = @"SELECT * FROM EDI00100 WHERE Tp_Id = '" + mp.Vend + "'";

            DataTable dt = Vit.GetDataRecords(sql);

            if (dt.Rows.Count == 0)
                return false;
            try
            {
                DataRow dr = dt.Rows[0];
                mp.Separator = (string)dr["Elem_Sep"];
                if (Vit.GetFieldValue(dt.Rows[0], "Tset_Ctl_No") != "")
                    mp.TsetCtlNo = long.Parse(dr["Tset_Ctl_No"].ToString());
                mp.IntchgHdrType = Vit.GetFieldValue(dr, "Intchg_Hdr_Type");
                mp.AuthQual = (string)dr["Auth_Qual"];
                mp.AuthInfo = Vit.GetFieldValue(dr, "Auth_Info");  // (string) dr["Auth_Info"];	
                mp.SecQual = (string)dr["Sec_Qual"];
                mp.SecInfo = (string)dr["Sec_Info"];
                mp.OurIntchgIdQual = (string)dr["Our_Intchg_Id_Qual"];
                mp.OurIntchgId = (string)dr["Our_Intchg_Id"];
                mp.TheirIntchgIdQual = (string)dr["Their_Intchg_Id_Qual"];
                mp.TheirIntchgId = (string)dr["Their_Intchg_Id"];
                mp.IntchgStdId = (string)dr["Intchg_Std_Id"];
                mp.IntchgVersion = (string)dr["Intchg_Version"];
                if (Vit.GetFieldValue(dt.Rows[0], "Intchg_Ctl_No") != "")
                    mp.IntchgCtlNo = dr["Intchg_Ctl_No"].ToString();
                mp.AckReq = (string)dr["Ack_Req"];
                mp.StatusInd = (string)dr["Status_Ind"];
                mp.SubElemSep = (string)dr["Sub_Elem_Sep"];
                mp.SegTerm = (string)dr["Seg_Term"];
                mp.OutboundFileName = (string)dr["Outbound_File_Name"];
                if (Vit.GetFieldValue(dt.Rows[0], "Func_Grp_Ctl_No") != "")
                    mp.FuncGrpCtlNo = long.Parse(dr["Func_Grp_Ctl_No"].ToString());
                mp.RespAgencyCode = (string)dr["Resp_Agency_Code"];
                mp.TsetCtlNoLen = Vit.GetFieldValueInt(dr, "Tset_Ctl_No_Len");
                mp.IntchgCtlNoLen = Vit.GetFieldValueInt(dr, "Intchg_Ctl_No_Len");
                mp.NoOfIncGrps = Vit.GetFieldValueInt(dr, "No_Of_Inc_Grps");
                mp.DataIntchgCtlNo = Vit.GetFieldValueInt(dr, "Data_Intchg_Ctl_No");
                mp.DataIntchgDate = Vit.GetFieldValue(dr, "Data_Intchg_Date");

                string ver = Vit.GetScalar(@"SELECT Group_Ver_Id FROM EDI40017 " +     // group vers. Id
                             "WHERE (Tp_Id = '" + mp.Vend + @"') AND (Trans_Set_Id = '" + mp.TransSetId + @"')");

                if (ver != null)
                    mp.Version = ver.Trim();

                string fun = Vit.GetScalar(@"SELECT Func_Id_Code FROM EDI40018 " +     // functional Id code
                             "WHERE (Trans_Set_Id = '" + mp.TransSetId + @"')");

                if (fun != null)
                    mp.FuncIdCode = fun.Trim();

                return true;
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
                return false;
            }
        }

        //-------------------------------------------------------------------------------------------------

        private void PrintMapPair(Stream outputStream, ArrayList al)
        {
            foreach (Pair p in al)
            {
                if (p.First.GetType().Equals(typeof(DataRow)))
                {
                    DataRow dr = (DataRow)p.First;
                    foreach (object o in dr.ItemArray)
                    {
                        char[] charArray = o.ToString().ToCharArray();
                        foreach (char c in charArray)
                            outputStream.WriteByte(Convert.ToByte(c));
                        outputStream.WriteByte(Convert.ToByte('#'));
                    }
                    outputStream.WriteByte(Convert.ToByte('$'));
                }
                else
                    PrintMapPair(outputStream, (ArrayList)p.First);
            }
        }

        //=========================================== ADD SEGMENTS ================================================

        private void AddSegment(string segName, OutboundVendorMapProcess mp, ArrayList al)
        {
            string[] s = null;
            string pos = "Start";
            switch (segName)
            {
                case "ISA":
                    s = new string[]{segName, mp.AuthQual,
										mp.AuthInfo,
										mp.SecQual,
										mp.SecInfo,
										mp.OurIntchgIdQual,
										mp.OurIntchgId,
										mp.TheirIntchgIdQual,
										mp.TheirIntchgId,
										mp.CreateDateTime.ToString("yyMMdd", DateTimeFormatInfo.InvariantInfo), 
										mp.CreateDateTime.ToString("HHmm", DateTimeFormatInfo.InvariantInfo),
										mp.IntchgStdId,
										mp.IntchgVersion,
										AddLeadZeros(mp.IntchgCtlNo, mp.IntchgCtlNoLen),
										mp.AckReq,
										mp.StatusInd};
                    break;
                case "GS":
                    s = new string[]{segName, mp.FuncIdCode.Trim(), 
										mp.OurIntchgId.Trim(), 
										mp.TheirIntchgId.Trim(), 
										FormatDateString(mp.CreateDateTime, mp.DataIntchgDate), 
										mp.CreateDateTime.ToString("HHmm", DateTimeFormatInfo.InvariantInfo),
										mp.FuncGrpCtlNo.ToString().Trim(),
										mp.RespAgencyCode.Trim(),
										mp.Version.Trim()};
                    mp.GSGEcount++;
                    break;
                case "ST":
                    s = new string[]{segName, mp.TransSetId,
										AddLeadZeros(mp.TsetCtlNo.ToString(), mp.TsetCtlNoLen)};
                    mp.STSEcount++;
                    break;
                case "SE":
                    pos = "End";
                    s = new string[]{segName, mp.NumOfSeg.ToString(), 
										AddLeadZeros(mp.TsetCtlNo.ToString(), mp.TsetCtlNoLen)};
                    mp.TsetCtlNo++;
                    break;
                case "GE":
                    pos = "End";
                    s = new string[] { segName, mp.STSEcount.ToString(), mp.FuncGrpCtlNo.ToString() };
                    mp.FuncGrpCtlNo++;
                    break;
                case "IEA":
                    pos = "End";
                    s = new string[]{segName, AddLeadZeros(mp.GSGEcount.ToString(), mp.NoOfIncGrps),
										AddLeadZeros(mp.IntchgCtlNo, mp.IntchgCtlNoLen)};
                    mp.IntchgCtlNo = (long.Parse(mp.IntchgCtlNo) + 1).ToString();
                    break;
                default:
                    break;
            }

            if (s != null)
            {
                if (pos == "Start")
                    mp.AddSegmentStart(al, new ArrayList(s));
                else
                    mp.AddSegmentEnd(al, new ArrayList(s));
            }
        }

        //=====================================================================================================

        private void MapProcess_RowCreated(object sender, OutboundMapRowEventArgs e)
        {
            OutboundVendorMapProcess omp = (OutboundVendorMapProcess)sender;
            ArrayList al = e.Row;

            string segm = al[0].ToString();
            switch (segm)
            {
                //	case "HL":
                //		ProcessHL(e);
                //		break;
                //	case "CPS":
                //		ProcessCPS(e);
                //		break;

                case "LIN":
                    ProcessLIN();
                    break;
                case "CTT":
                    ProcessCTT(e);
                    break;

            }

            if (Overlay != null && OverlayInfo != null)
            {
                ArrayList hash = new ArrayList();

                hash.Add(omp.HashTotal);        // hash[0]
                hash.Add(CPScount);             // hash[1]
                hash.Add(Linecount);            // hash[2]
                hash.Add(omp.Vend);             // hash[3]
                hash.Add(omp.PoNum);            // hash[4]
                hash.Add(pk1);                  // hash[5]  not used - added to match Outmanual.aspx for Chry
                hash.Add(omp.RelNo);            // hash[6]  sam 5/7/2012
                hash.Add(omp.ItemNo);           // hash[7]

                //To Avoid Target Invocation Exception
                try
                {
                    Object[] parameters = new object[] { e.Row, e.DtlRow, hash };
                    if (OverlayInfo != null && Overlay != null && parameters != null)
                        OverlayInfo.Invoke(Overlay, parameters);
                }
                catch (Exception ex)
                {
                    ObjMasterClass.WriteLogToFile(ex);
                }

                omp.HashTotal = (int)hash[0];
                CPScount = (int)hash[1];
                Linecount = (int)hash[2];
            }
        }

        //********************************* PROCESS SEGMENTS ***************************************

        /*		private void ProcessHL(OutboundMapRowEventArgs e)
                {
                    HLcount++;
			
                    SetElem(e.Row, 1, HLcount.ToString());

                    if(HLcount - HLcountT - 1 > 0)
                        SetElem(e.Row, 2, (HLcount - HLcountT - 1).ToString());
			
                    ArrayList Elem = e.Row;
                    if (Elem.Count > 3)
                    {	
                        if(Elem[3].ToString().Trim() == "T")
                        {			
                            string splant = e.HdrRow["Service_Plant"].ToString().Trim();
                            if(splant == "Y")
                            {
                                if(HLcount > 1)
                                    HLcountT++;
                                if(HLcountT > 0)
                                    Elem[2] = HLcountT;
                            }
                            else
                                HLcount--;
                        }
                    }
                }
			
                private void ProcessCPS(OutboundMapRowEventArgs e)
                {
                    CPScount++;
                    SetElem(e.Row, 1, CPScount.ToString());
                }
        */


        private void ProcessLIN()
        {
            Linecount++;
        }

        private void ProcessCTT(OutboundMapRowEventArgs e)
        {
            SetElem(e.Row, 1, Linecount.ToString());              // no. of LIN segments (830)
            // SetElem(e.Row, 1, HLcount.ToString());                // no. of HL  segments (856)
        }


        private void FormatDateNow(ArrayList Elem, int index, string format)
        {
            FormatDate(Elem, index, DateTime.Now, format);
        }

        private void FormatDate(ArrayList Elem, int index, DateTime date, string format)
        {
            if (Elem.Count > index)
                Elem[index] = FormatDateString(date, format);
        }

        private string FormatDateString(DateTime date, string format)
        {
            if (format.Trim().Length <= 6)
                format = "yyMMdd";
            else
                format = "yyyyMMdd";

            return date.ToString(format, DateTimeFormatInfo.InvariantInfo);
        }

        private void AddLeadZeros(ArrayList Elem, int index, int size)
        {
            if (Elem.Count > index)
                Elem[index] = AddLeadZeros(Elem[index].ToString(), size);
        }

        private string AddLeadZeros(string s, int size)
        {
            if (size > s.Trim().Length && IsValidNumber(s))
            {
                string format = "{0:d" + size + "}";
                return string.Format(format, long.Parse(s.Trim()));
            }
            return s;
        }

        private bool IsValidNumber(string s)
        {
            s = s.Trim();
            if (s.Length == 0)
                return false;
            else
            {
                for (int i = 0; i < s.Length; i++)
                {
                    if (!char.IsNumber(s, i))
                        return false;
                }
            }
            return true;
        }


        protected bool SetElem(ArrayList Elem, int index, string val)
        {
            if (Elem.Count > index && val != null && val.Trim().Length > 0)
            {
                Elem[index] = val;
                return true;
            }
            return false;
        }

        //******************************************************************************************

        public void btnExport_Click(object sender, EventArgs e)
        {
            if (!IsValid)
                return;

            ArrayList al = new ArrayList();
            try
            {
                foreach (DataGridItem dgItem in this.dgVendor.Items)
                {
                    ListItemType itemType = dgItem.ItemType;
                    if (itemType.Equals(ListItemType.Item) || itemType.Equals(ListItemType.AlternatingItem))
                    {
                        CheckBox cb = (CheckBox)dgItem.Cells[0].FindControl("chbSelect");
                        if (cb.Checked)
                        {
                            string fileId = DataGridItemFileId(dgItem);
                            string tp = DataGridItemVendorId(dgItem);
                            if (fileId != "" && tp != "")
                            {
                                bool exist = false;
                                foreach (Pair p in al)
                                {
                                    if (p.First.ToString() == fileId && p.Second.ToString() == tp)
                                        exist = true;
                                }
                                if (!exist)
                                    al.Add(new Pair(fileId, tp));
                            }
                        }
                    }
                }

                ImportExportFilesOut ieFiles = new ImportExportFilesOut(Server.MapPath(Request.ApplicationPath) + "\\EdiDocs");
                ArrayList statusArray = ieFiles.Export(al);

                DateTime now = DateTime.Now;
                for (int i = 0; i < statusArray.Count; i++)
                {
                    if (Convert.ToBoolean(statusArray[i]))
                    {
                        Pair p = (Pair)al[i];
                        string fileId = p.First.ToString();
                        DataTable dtHdr = Vit.GetDataRecords("SELECT * FROM EDI70001 WHERE File_Id = " + fileId);

                        DataSet ds = new DataSet();
                        CreateHistTable(ds, "EDI70003", dtHdr.Columns);          // history header table

                        foreach (DataRow drHdr in dtHdr.Rows)
                        {
                            CopyHistRow(ds, "EDI70003", now, drHdr);

                            string ven = Vit.GetFieldValue(drHdr, "VENDORID");
                            string po = Vit.GetFieldValue(drHdr, "PONUMBER");
                            string rel = Vit.GetFieldValue(drHdr, "RELEASENO");
                            string itm = Vit.GetFieldValue(drHdr, "ITEMNMBR");

                            DataTable dtDtl = Vit.GetDataRecords("SELECT * FROM EDI70002 WHERE " +
                                                                "VENDORID  = '" + ven + "' AND " +
                                                                "PONUMBER  = '" + po + "' AND " +
                                                                "RELEASENO = '" + rel + "' AND " +
                                                                "ITEMNMBR  = '" + itm + "'");

                            CreateHistTable(ds, "EDI70004", dtDtl.Columns);     // history detail table
                            foreach (DataRow drDtl in dtDtl.Rows)
                                CopyHistRow(ds, "EDI70004", now, drDtl);
                        }

                        if (DataSetUpdate.Update(ds))
                        {
                            foreach (DataRow drHdr in dtHdr.Rows)
                            {
                                string ven = Vit.GetFieldValue(drHdr, "VENDORID");
                                string po = Vit.GetFieldValue(drHdr, "PONUMBER");
                                string rel = Vit.GetFieldValue(drHdr, "RELEASENO");
                                string itm = Vit.GetFieldValue(drHdr, "ITEMNMBR");

                                Vit.UpdateDB("DELETE FROM EDI70002 WHERE VENDORID   = '" + ven + "' AND " +
                                                                         "PONUMBER  = '" + po + "' AND " +
                                                                         "RELEASENO = '" + rel + "' AND " +
                                                                         "ITEMNMBR  = '" + itm + "'");
                            }

                            Vit.UpdateDB("DELETE FROM EDI70001 WHERE File_Id = " + fileId);
                        }
                    }
                }
                // Change count files
                SetExport(ieFiles);
                GetSelection(true);
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        //-------------------------------------------------------------------------------------------------------

        private void CreateHistTable(DataSet ds, string tname, DataColumnCollection cols)
        {
            if (!ds.Tables.Contains(tname))
            {
                DataTable dt = new DataTable();
                dt.TableName = tname;
                ds.Tables.Add(dt);

                dt.Columns.Add("Actual_Ship_Date", typeof(DateTime));
                foreach (DataColumn dc in cols)
                    dt.Columns.Add(dc.ColumnName, dc.DataType);
            }
        }

        private void CopyHistRow(DataSet ds, string tname, DateTime now, DataRow dr)
        {
            DataTable dt = ds.Tables[tname];
            dt.Rows.Add(dt.NewRow());
            dt.Rows[dt.Rows.Count - 1]["Actual_Ship_Date"] = now;
            for (int i = 0; i < dr.Table.Columns.Count; i++)
                dt.Rows[dt.Rows.Count - 1][i + 1] = dr[i];
        }

        protected void btnTransmit_Click(object sender, EventArgs e)
        {

        }

        protected void btnPrevious_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            GetMinAndMax_Limit(0);
        }


        protected void btnNext_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            GetMinAndMax_Limit(1);
        }

        private void GetMinAndMax_Limit(int getVal)
        {
            int iMaxLimit = 0;
            int iMinLimit = 0;
            int PageId = Convert.ToInt32(Session["PageId"]);

            if (getVal == 0)
                PageId = PageId - 1;

            iMinLimit = PageId * 50;
            iMaxLimit = iMinLimit + 50;

            if (PageId >= 1 && getVal == 0)
            {
                iMinLimit = iMinLimit - 50;
                iMaxLimit = iMaxLimit - 50;
            }

            if (getVal == 1)
                Session["PageId"] = Convert.ToInt32(Session["PageId"]) + 1;
            else
                Session["PageId"] = Convert.ToInt32(Session["PageId"]) - 1;

            iMinLimit = iMinLimit + 1;

            Session["iminLimit"] = iMinLimit;
            Session["imaxLimit"] = iMaxLimit;

            GetSelection(true);
        }

        //Check/Uncheck all the checkboxes in the reocrds list based on header checkbox selection
        private void SetCheckUnCheck(bool IsCheckUnCheck)
        {
            foreach (DataGridItem dgItem in this.dgVendor.Items)
            {
                ListItemType itemType = dgItem.ItemType;
                if (itemType.Equals(ListItemType.Item) || itemType.Equals(ListItemType.AlternatingItem))
                {
                    CheckBox chkcheck = (CheckBox)dgItem.Cells[0].FindControl("chbSelect");
                    chkcheck.Checked = IsCheckUnCheck;
                }
            }
        }

        protected void dgVendor_SortCommand(object source, DataGridSortCommandEventArgs e)
        {
            SortDataGrid(e.SortExpression);
        }

        private void SortDataGrid(string sort)
        {
            try
            {
                string currentSortColumn = SortColumn;
                SortColumn = sort;
                if (currentSortColumn == SortColumn)
                    SortAscend = !SortAscend;
                else
                    SortAscend = true;

                SortDataGrid();
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        protected void SortDataGrid()
        {
            object o = ViewState["vendor"];

            try
            {
                if (o != null)
                {
                    DataView dv = new DataView((DataTable)o);       // sam 9/4/13 added section for sorting
                    if (SortAscend)                                 // datagrid columns
                        dv.Sort = SortColumn;
                    else
                        dv.Sort = SortColumn + " DESC";

                    dgVendor.DataSource = dv;                       // sam.....
                    ViewState["vendor"] = dv.ToTable();   //To convert the dataview to datatable as viewstate is used in Binddatagrid
                    if (Convert.ToInt32(Session["PageId"]) > 1)
                        btnTopPrev.Visible = btnBottomPrevious.Visible = true;
                    else
                        btnTopPrev.Visible = btnBottomPrevious.Visible = false;
                }
                else
                    dgVendor.DataSource = null;

                dgVendor.DataBind();
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }
    }
}