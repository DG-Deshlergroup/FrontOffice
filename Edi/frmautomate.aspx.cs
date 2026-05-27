using System;
using System.IO;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Diagnostics;
using System.Globalization;
using FrontOffice.Components;
using TaskScheduler;

namespace FrontOffice.Edi
{
    public partial class frmautomate : System.Web.UI.Page
    {
        MasterClass ObjMasterClass = new MasterClass();
        FrontOffice.UserControl.Setpasswords ObjSetpasswords = new FrontOffice.UserControl.Setpasswords();

        protected string SortColumn
        {
            get
            {
                object o = ViewState["SortColumn"];
                if (o != null)
                {
                    if ((string)o == "Trading_Partner")
                    {
                        ViewState["SortColumn"] = "Trading_Partner";
                        return "Trading_Partner";
                    }

                    return (string)o;
                }
                else
                    return "Trading_Partner";
            }
            set
            {
                ViewState["SortColumn"] = value;
            }
        }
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

        enum HowOften
        {
            howOftenOnlyOnce = 1,
            howOftenHourly,
            howOftenDaily,
            howOftenWeekly,
        };


        protected void Page_Load(object sender, System.EventArgs e)
        {
            // Vit.AddTabAttributes(new Object[] { btnSetup, btnAutomate });
            this.Form.Action = Request.RawUrl;

            if (!IsPostBack)
            {
                BindFields();
                if (Request.QueryString.Count > 0)
                {
                    string tp = Request.QueryString[0];
                    if (tp != null && tp.Trim().Length > 0)
                    {
                        if (SelectDropDown(ddlTpId, tp.Trim()))
                            GetTpData();
                    }
                }
                if (Session["autoMateTable"] != null)
                    Session.Remove("autoMateTable");

                BindGrid();
            }

            headerTitle.InnerHtml = "FrontOffice - <a href='../Home.aspx' class='lnkhover'>Home</a> > <a href='frmsetupedicomm.aspx' class='lnkhover'>EDI- Communications</a> > Automate";
            //lnkEDI.Attributes.Add("Style", "border-radius:5px;background-color:#0E469F;box-shadow:0 1px 2px 0 rgba(0, 0, 0, 0.7);font-weight:bold;font-size:13px;");
            //ulEDI.Attributes.Add("Style", "display:block;");
            //EDI.Attributes.Add("class", "arrow-up active");
            string returnURL = System.Configuration.ConfigurationSettings.AppSettings["automate"];
            HttpContext.Current.Session["returnURL"] = returnURL;
        }

        //****************************************************************************************

        private void BindGrid()
        {
            ScheduledTasks objScheduledTasks = new ScheduledTasks();
            TaskServices objTaskServices = new TaskServices();

            try
            {
                string[] tasks = objScheduledTasks.GetTaskNames(); //Get list of all Jobs from 'C:\Windows\Tasks'
                DataTable dt = CreateDataTable();
                string tradingPartner = string.Empty;

                //Get list of all the Tasks scheduled from the local system 'Task Scheduler'
                Microsoft.Win32.TaskScheduler.TaskCollection objTaskCollection = objTaskServices.GetAllScheduledTasks();
                foreach (Microsoft.Win32.TaskScheduler.Task objTask in objTaskCollection)
                {
                    foreach (string tsk in tasks)
                    {
                        if (tsk.Contains("."))
                        {
                            int getTaskIndex = tsk.IndexOf('.');
                            tradingPartner = tsk.Substring(0, getTaskIndex);
                        }
                        else
                            tradingPartner = tsk;

                        if (objTask.Name.ToLower() == tradingPartner.ToLower())
                        {
                            AddTaskDetails(objTask, dt);
                        }
                    }
                }
                AddAutoIncrementNewColumn(dt);
                Session["autoMateTable"] = dt;
                dgSchedTask.DataSource = dt;
                dgSchedTask.DataBind();
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        private void TaskEnableDisableSearch(string tradingPartner, string isEnabledisableSearch)
        {
            try
            {
                TaskServices objTaskServices = new TaskServices();
                Microsoft.Win32.TaskScheduler.TaskCollection objTaskCollection = objTaskServices.GetAllScheduledTasks();
                foreach (Microsoft.Win32.TaskScheduler.Task objTask in objTaskCollection)
                {
                    if (objTask.Name.ToLower() == tradingPartner.ToLower())
                    {
                        if (isEnabledisableSearch == "E")
                            objTask.Enabled = true;
                        else if (isEnabledisableSearch == "D")
                            objTask.Enabled = false;
                        else if (isEnabledisableSearch == "R")
                            objTask.Run(null);
                        else if (isEnabledisableSearch == "S")
                        {
                            DataTable dt = CreateDataTable();
                            AddTaskDetails(objTask, dt);
                            dgSchedTask.DataSource = null;
                            if (dt.Rows.Count > 0)
                            {
                                AddAutoIncrementNewColumn(dt);

                                if (Session["autoMateTable"] != null)
                                    Session.Remove("autoMateTable");

                                Session["autoMateTable"] = dt;
                                dgSchedTask.Visible = true;
                                dgSchedTask.DataSource = dt;
                                dgSchedTask.DataBind();
                                lblNoRecord.Visible = false;
                            }
                            else
                            {
                                dgSchedTask.Visible = false;
                                lblNoRecord.Visible = true;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        private void AddTaskDetails(Microsoft.Win32.TaskScheduler.Task objTask, DataTable dt)
        {
            string triggerType = string.Empty;
            bool isTaskEnabled = false;

            try
            {
                Microsoft.Win32.TaskScheduler.TaskState taskState = objTask.State;
                DateTime lastRuntime = objTask.LastRunTime;
                DateTime? getLastRunTime = GetNullableDate(lastRuntime);
                DateTime nextRunTime = objTask.NextRunTime;
                DateTime? getNextRunTime = GetNullableDate(nextRunTime);
                if (objTask.Enabled)
                    isTaskEnabled = true;
                else
                    isTaskEnabled = false;
                Microsoft.Win32.TaskScheduler.TriggerCollection triggerCollection = objTask.Definition.Triggers;

                if (triggerCollection.Count > 0)
                {
                    if (triggerCollection[0].TriggerType.ToString().ToLower() == "weekly")
                        triggerType = "Weekly";
                    if (triggerCollection[0].TriggerType.ToString().ToLower() == "time")
                        triggerType = "Only Once";
                    if (triggerCollection[0].TriggerType.ToString().ToLower() == "daily")
                    {
                        TimeSpan repetitionHour =  triggerCollection[0].Repetition.Interval;
                        int hour = (int)repetitionHour.TotalHours;

                        if (hour > 0)
                            triggerType = "Hourly";
                        else
                            triggerType = "Daily";
                    }

                    string getTime = triggerCollection[0].StartBoundary.ToString();
                    DateTime parseTime = DateTime.Parse(getTime);
                    getTime = parseTime.ToString("hh:mm tt");
                    AddTableRow(objTask.Name, triggerType, getTime, getLastRunTime, getNextRunTime, taskState.ToString(), isTaskEnabled, dt);
                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        private DataTable CreateDataTable()
        {
            try
            {
                DataTable dt = new DataTable();

                dt.Columns.Add("Trading_Partner", typeof(string));
                dt.Columns.Add("Run_Details", typeof(string));
                dt.Columns.Add("Time", typeof(string));
                dt.Columns.Add("Last_RunTime", typeof(DateTime));
                dt.Columns.Add("Next_RunTime", typeof(DateTime));
                dt.Columns.Add("Status", typeof(string));
                dt.Columns.Add("Enabled", typeof(bool));
                return dt;
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
                return null;
            }
        }

        public void AddAutoIncrementNewColumn(DataTable dt)
        {
            try
            {
                DataColumn NewColumn = new DataColumn("Row_Num", typeof(System.Int32));
                NewColumn.AutoIncrement = true;
                NewColumn.AutoIncrementSeed = 1;
                NewColumn.AutoIncrementStep = 1;
                dt.Columns.Add(NewColumn);
                int RowIndex = 0;
                foreach (DataRow Row in dt.Rows)
                {
                    Row.SetField(NewColumn, ++RowIndex);
                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        public void AddTableRow(string tradingPartner, string runDetails, string time, DateTime? lastRunTime, DateTime? nextRunTime, string Status, bool isEnabled, DataTable dt)
        {
            try
            {
                dt.Rows.Add(new object[] { tradingPartner, runDetails, time, lastRunTime, nextRunTime, Status, isEnabled });
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        private DateTime? GetNullableDate(DateTime date)
        {
            string year = string.Empty;
            year = DateTime.Parse(date.ToString()).Year.ToString();
            if (Convert.ToInt32(year) < 1900)
                return null;
            else
                return date;
        }

        private void BindFields()
        {
            try
            {
                string sql = @"SELECT Tp_Id FROM EDI00100";
                ddlTpId.DataSource = Vit.getArrayList(sql, "-Select One-");
                ddlTpId.DataBind();
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        //*****************************************************************************************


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
            this.btnStart.Click += new System.Web.UI.ImageClickEventHandler(this.btnStart_Click);
            this.btnClear.Click += new System.Web.UI.ImageClickEventHandler(this.btnClear_Click);
            this.btnDelete.Click += new System.Web.UI.ImageClickEventHandler(this.btnDelete_Click);
            this.dgSchedTask.ItemCommand += new System.Web.UI.WebControls.DataGridCommandEventHandler(this.dgSchedTask_ItemCommand);
            this.dgSchedTask.ItemDataBound += new System.Web.UI.WebControls.DataGridItemEventHandler(this.dgSchedTask_ItemDataBound);
            this.dgSchedTask.SortCommand += new System.Web.UI.WebControls.DataGridSortCommandEventHandler(this.dgSchedTask_SortCommand);
            //this.cldOn.VisibleMonthChanged += new System.Web.UI.WebControls.MonthChangedEventHandler(this.cldOn_VisibleMonthChanged);

        }
        #endregion

        //*******************************************************************************************

        private void ddlTpId_SelectedIndexChanged(object sender, System.EventArgs e)
        {
            GetTpData();
        }

        private void GetTpData()
        {
            ClearFields(1);
            SetFocus("ddlExecute");

            try
            {
                string name = ddlTpId.SelectedItem.Text.Trim();
                Task task = GetTask(name);
                if (task != null)
                {
                    if (task.Triggers.Count > 0)
                    {
                        Trigger t = task.Triggers[0];
                        if (t is RunOnceTrigger)
                        {
                            VisibleOnlyOnce();
                            RunOnceTrigger rot = (RunOnceTrigger)t;
                            ddlExecute.SelectedIndex = (int)HowOften.howOftenOnlyOnce;
                            txtTime.Text = rot.StartHour.ToString("00") + ":" + rot.StartMinute;
                            txtDate.Text = rot.BeginDate.ToShortDateString();
                            //  cldOn.SelectedDate = rot.BeginDate;
                        }
                        if (t is DailyTrigger)
                        {
                            DailyTrigger dt = (DailyTrigger)t;
                            ddlExecute.SelectedIndex = (int)HowOften.howOftenDaily;
                            txtTime.Text = dt.StartHour.ToString("00") + ":" + dt.StartMinute;
                        }
                        if (t is WeeklyTrigger)
                        {
                            VisibleWeekly();
                            WeeklyTrigger wt = (WeeklyTrigger)t;
                            ddlExecute.SelectedIndex = (int)HowOften.howOftenWeekly;
                            txtTime.Text = wt.StartHour.ToString("00") + ":" + wt.StartMinute;
                            DaysOfTheWeek dotw = wt.WeekDays;
                            string[] split = dotw.ToString().Split(',');
                            foreach (string s in split)
                            {
                                if (s.Length >= 3)
                                {
                                    string day = s.Trim().Substring(0, 3);
                                    ListItem li = cbDays.Items.FindByValue(day);
                                    if (li != null)
                                        li.Selected = true;
                                }
                            }
                        }
                    }
                    task.Close();
                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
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
        //******************************* Execute *******************************************************		

        protected void ddlExecute_SelectedIndexChanged(object sender, System.EventArgs e)
        {
            ClearFields(2);
            SetFocus("txtTime");

            if (ddlExecute.SelectedIndex == (int)HowOften.howOftenOnlyOnce)
                VisibleOnlyOnce();

            if (ddlExecute.SelectedIndex == (int)HowOften.howOftenWeekly)
                VisibleWeekly();
        }

        private void VisibleOnlyOnce()
        {
            lblOn.Visible = true;
            txtDate.Visible = true;
            lblFormat.Visible = true;
            //imgCal.Visible = true;
            revDate.Enabled = true;
            rfvDate.Enabled = true;
            txtDate.Text = DateTime.Today.ToShortDateString();
            //txtDate.Text = cldOn.SelectedDate.ToShortDateString();
            // imgCal.Attributes.Add("onclick", "BtnShowCalendar()");
        }

        private void VisibleWeekly()
        {
            lblOn.Visible = true;
            cbDays.Visible = true;
        }
        //*************************************************************************************

        private void SetFocus(string field)
        {
            if (!IsStartupScriptRegistered("Focus"))
                RegisterStartupScript("Focus", Vit.SetFocusSelect(field));
        }

        private void ClearFields(int index)
        {
            switch (index)
            {
                case 0:
                    ddlTpId.ClearSelection();
                    goto case 1;
                case 1:
                    ddlExecute.ClearSelection();
                    goto case 2;
                case 2:
                    lblOn.Visible = false;
                    cbDays.Visible = false;
                    lblFormat.Visible = false;
                    // imgCal.Visible = false;
                    txtDate.Visible = false;

                    //CalPanel.Style["visibility"] = "hidden";
                    //cldOn.SelectedDate = DateTime.Now;


                    cbDays.ClearSelection();
                    txtTime.Text = "";
                    txtDate.Text = "";

                    revDate.Enabled = false;
                    rfvDate.Enabled = false;
                    break;
            }
        }


        //********************************************************************************************	

        private void btnStart_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            if (IsValid && ddlTpId.SelectedIndex > 0 && ddlExecute.SelectedIndex > 0)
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
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "showprocessandreceivefileselectionpopup", "ShowProcessAndReceiveFileSelectionPopup();", true);
                        //SaveDetails(); // If respective column id password not available in table EDI41000 then save Records
                    }
                }
                catch (Exception ex)
                {
                    ObjMasterClass.WriteLogToFile(ex);
                }
            }
        }

        private void SaveDetails()
        {
            try
            {
                Task task = CreateNewTask();
                task.Save();
                BindGrid();
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
                string m = ex.Message;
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
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "showprocessandreceivefileselectionpopup", "ShowProcessAndReceiveFileSelectionPopup();", true);
                    //SaveDetails();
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

        private void btnDelete_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            if (ddlTpId.SelectedIndex > 0)
            {
                string name = ddlTpId.SelectedItem.Text.Trim();
                DeleteTask(name);
                ClearFields(0);
            }
        }

        private void DeleteTask(string name)
        {
            if (IsTaskExist(name))
            {
                ScheduledTasks st = new ScheduledTasks();
                st.DeleteTask(name);
            }
        }

        private bool IsTaskExist(string name)
        {
            ScheduledTasks st = new ScheduledTasks();
            string[] tasks = st.GetTaskNames();
            foreach (string s in tasks)
            {
                if (s == name + ".job")
                    return true;
            }
            return false;
        }

        private Task GetTask(string name)
        {
            ScheduledTasks st = new ScheduledTasks();
            string[] tasks = st.GetTaskNames();
            foreach (string s in tasks)
            {
                if (s == name + ".job")
                    return st.OpenTask(name);
            }
            return null;
        }
        //****************************************************************************************

        private Task CreateNewTask()
        {
            string name = ddlTpId.SelectedItem.Text.Trim();
            string exec = ddlExecute.SelectedItem.Text.Trim();

            DateTime time = FormatDateTime(txtTime.Text.Trim(), new string[] { "hh:mm tt" });
            if (time.Year == 1900)
                return null;

            DeleteTask(name);

            ScheduledTasks st = new ScheduledTasks();
            Task t = st.CreateTask(name);

            t.ApplicationName = "AMI.EDI.Communication.exe";
            t.Comment = "Scheduled EDI Receive For " + name;
            t.WorkingDirectory = Server.MapPath(Request.ApplicationPath) + "\\EdiDocs";
            t.Parameters = "-r:" + name;
            t.Flags = TaskFlags.Interactive;
            t.IdleWaitDeadlineMinutes = 20;
            t.IdleWaitMinutes = 10;
            t.MaxRunTime = new TimeSpan(1, 0, 0);
            t.Priority = System.Diagnostics.ProcessPriorityClass.High;
            t.SetAccountInformation("", null);

            if (exec == "Only Once")
            {
                DateTime date = FormatDateTime(txtDate.Text.Trim(), new string[]{"MM/dd/yyyy", "MM/dd/yy",
																										"M/dd/yyyy",  "M/dd/yy",
																									   "MM/d/yyyy",  "MM/d/yy",
																										"M/d/yyyy",    "M/d/yy"});
                if (date.Year == 1900)
                    return null;

                t.Triggers.Add(new RunOnceTrigger(new DateTime(date.Year, date.Month, date.Day, time.Hour, time.Minute, 0)));
            }

            if (exec == "Daily")
                t.Triggers.Add(new DailyTrigger((short)time.Hour, (short)time.Minute));

            //TODO: To schedule every for every hour
            if (exec == "Hourly")
            {
                DailyTrigger objDailyTrigger = new DailyTrigger((short)time.Hour, (short)time.Minute);
                objDailyTrigger.DurationMinutes = 60 * 24;
                objDailyTrigger.IntervalMinutes = 60;

                t.Triggers.Add(objDailyTrigger);
            }

            if (exec == "Weekly")
            {
                int j = 0;
                string[] days = { "", "", "", "", "", "", "" };
                for (int i = 0; i < cbDays.Items.Count; i++)
                {
                    if (cbDays.Items[i].Selected == true)
                    {
                        days[j] = cbDays.Items[i].Value.ToString().Trim();
                        j = j + 1;
                    }
                }

                t.Triggers.Add(new WeeklyTrigger((short)time.Hour, (short)time.Minute, GetDayOfWeek(days[0]) | GetDayOfWeek(days[1]) | GetDayOfWeek(days[2]) | GetDayOfWeek(days[3]) | GetDayOfWeek(days[4]) | GetDayOfWeek(days[5]) | GetDayOfWeek(days[6])));
            }
            return t;
        }

        private DateTime FormatDateTime(string val, string[] expectedFormats)
        {
            try
            {
                CultureInfo CI = new CultureInfo("en-US");
                return DateTime.ParseExact(val, expectedFormats, CI, DateTimeStyles.NoCurrentDateDefault);
            }
            catch { }
            return new DateTime(1900, 1, 1);
        }
        private DaysOfTheWeek GetDayOfWeek(string dow)
        {
            switch (dow)
            {
                case "Sun":
                    return DaysOfTheWeek.Sunday;
                case "Mon":
                    return DaysOfTheWeek.Monday;
                case "Tue":
                    return DaysOfTheWeek.Tuesday;
                case "Wed":
                    return DaysOfTheWeek.Wednesday;
                case "Thu":
                    return DaysOfTheWeek.Thursday;
                case "Fri":
                    return DaysOfTheWeek.Friday;
                case "Sat":
                    return DaysOfTheWeek.Saturday;
            }
            return new DaysOfTheWeek();
        }


        //***************************************************************************************

        protected void btnSetup_Click(object sender, System.EventArgs e)
        {
            string tp = "";
            if (ddlTpId.SelectedIndex > 0)
                tp = "?" + ddlTpId.SelectedValue.Trim();
            Response.Redirect("SetupEdiComm.aspx" + tp);
        }

        protected void btnAutomate_Click(object sender, System.EventArgs e)
        {
            string tp = "";
            if (ddlTpId.SelectedIndex > 0)
                tp = "?" + ddlTpId.SelectedValue.Trim();
            Response.Redirect("Automate.aspx" + tp);
        }

        private void btnClear_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            ClearFields(0);
            txtsearch.Text = string.Empty;
            BindGrid();
        }

        protected void btnContinue_Click(object sender, EventArgs e)
        {
            string argumentsforExe = string.Empty;

            string tpId = ddlTpId.SelectedItem.Text.Trim();

            foreach (ListItem item in this.chkbl.Items)
            {
                if (item.Selected)
                {
                    string itemVal = Convert.ToString(item.Value);

                    if (itemVal.ToLower() == "r")
                        argumentsforExe = "-r";

                    if(itemVal.ToLower() == "rp")
                        argumentsforExe = argumentsforExe + "-a";
                }
            }

            //TODO: Perform Receive file operation as well as process that file based on command from user
            Process objProcess = new Process();
            Vit.ReceiveEDIFile(objProcess, tpId, argumentsforExe); // if only "-r" then recevie else if "-r-a" then receive & process
            
            SaveDetails();
        }

        private void dgSchedTask_ItemDataBound(object sender, System.Web.UI.WebControls.DataGridItemEventArgs e)
        {
            try
            {
                DataGridItem dgi = e.Item;

                if (dgi.ItemType == ListItemType.Header)
                {
                    foreach (TableCell objTableCell in e.Item.Cells)
                    {
                        if (objTableCell.HasControls())
                        {
                            LinkButton objLnkBtn = (LinkButton)objTableCell.Controls[0];
                            if (objLnkBtn != null)
                            {
                                Image sortSymbol = new Image();
                                sortSymbol.ImageUrl = (SortAscend) ? "~/images/sort-asc.png" : "~/images/sort-desc.png";
                                sortSymbol.ToolTip = (SortAscend) ? "sorted by ascending order" : "sorted by descending order";

                                if (SortColumn == objLnkBtn.CommandArgument)
                                {
                                    objTableCell.Controls.Add(new LiteralControl("&nbsp;"));
                                    objTableCell.Controls.Add(sortSymbol);
                                }
                            }
                        }
                    }
                }

                if (dgi.ItemType == ListItemType.Item ||
                    dgi.ItemType == ListItemType.AlternatingItem ||
                    dgi.ItemType == ListItemType.SelectedItem)
                {
                    HiddenField hdnEnable = (HiddenField)e.Item.FindControl("hdnEnable");
                    ImageButton imgbtn = (ImageButton)e.Item.FindControl("imgbtnEnable");
                    if (hdnEnable.Value.ToLower() == "true")
                    {
                        imgbtn.ImageUrl = "~/images/enable.png";
                        imgbtn.ToolTip = "click to disable";
                    }
                    else
                    {
                        imgbtn.ImageUrl = "~/images/pause.png";
                        imgbtn.ToolTip = "click to enable";
                    }
                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        private void dgSchedTask_ItemCommand(object sender, System.Web.UI.WebControls.DataGridCommandEventArgs e)
        {
            try
            {
                if (e.CommandName == "enabledisable" || e.CommandName == "delete" || e.CommandName == "run")
                {
                    string isEnableDisableRun = string.Empty;
                    string tradingPartner = e.CommandArgument.ToString();


                    if (e.CommandName == "delete")
                    {
                        DeleteTask(tradingPartner);
                        BindGrid();
                    }
                    else if (e.CommandName == "enabledisable" || e.CommandName == "run")
                    {
                        HiddenField hdnEnable = (HiddenField)e.Item.FindControl("hdnEnable");
                        if (hdnEnable.Value.ToLower() == "true")
                            isEnableDisableRun = "D";
                        else
                            isEnableDisableRun = "E";

                        if (e.CommandName == "run")
                            isEnableDisableRun = "R";

                        TaskEnableDisableSearch(tradingPartner, isEnableDisableRun);
                        BindGrid();
                    }
                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            ScheduledTasks objScheduledTasks = new ScheduledTasks();
            string[] tasks = objScheduledTasks.GetTaskNames();
            string searchTradingPartner = txtsearch.Text.Trim();
            string tradingPartner = string.Empty;
            bool isSearchTaskAvailable = false;
            try
            {
                foreach (string tsk in tasks)
                {
                    if (tsk.Contains("."))
                    {
                        int getTaskIndex = tsk.IndexOf('.');
                        tradingPartner = tsk.Substring(0, getTaskIndex);
                    }
                    else
                        tradingPartner = tsk;

                    if (tradingPartner.ToLower().Contains(searchTradingPartner.ToLower()) || tradingPartner.ToLower().StartsWith(searchTradingPartner.ToLower()) || tradingPartner.ToLower().EndsWith(searchTradingPartner.ToLower()))
                    {
                        TaskEnableDisableSearch(tradingPartner, "S");
                        isSearchTaskAvailable = true;
                    }
                }
                if (isSearchTaskAvailable)
                {
                    dgSchedTask.Visible = true;
                    lblNoRecord.Visible = false;
                }
                else
                {
                    dgSchedTask.Visible = false;
                    lblNoRecord.Visible = true;
                }
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }

        private void dgSchedTask_SortCommand(object source, System.Web.UI.WebControls.DataGridSortCommandEventArgs e)
        {
            SortDataGrid(e.SortExpression);
        }

        private void SortDataGrid(string sort)
        {
            string currentSortColumn = SortColumn;
            SortColumn = sort;
            if (currentSortColumn == SortColumn)
                SortAscend = !SortAscend;
            else
                SortAscend = true;

            object o = Session["autoMateTable"];
            if (o != null)
            {
                DataView dv = new DataView((DataTable)o);
                if (SortAscend)
                    dv.Sort = SortColumn;
                else
                    dv.Sort = SortColumn + " DESC";

                dgSchedTask.DataSource = dv;
            }
            else
                dgSchedTask.DataSource = null;

            dgSchedTask.DataBind();
        }

        //EDI41000 column name
        private string SetParamName()
        {
            return "Comm_Save";
        }
        //********************************************************************************************
    }
}