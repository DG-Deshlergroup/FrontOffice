using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using FrontOffice.Edi.Components;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.IO;
using System.Globalization;
using FrontOffice.UserControl;

/// <summary>
/// Summary description for FrontOfficeGenerateReport
/// This page(class file) will contain the functionality to print the pdf report using
/// the Trading Partner and Transaction Set.
/// The page also includes functionality to combine multiple reports into a single and display it.
/// So if Trading Partner and multiple Transaction sets are available, then it will combine all Transaction
/// Sets report into single report.
/// On this page we have used the 'iTextSharp dll' for combining the multiple Pdf file to single Pdf file.
/// </summary>

public class FrontOfficeGenerateReport
{
    private static string tradingPartnerId = string.Empty;
    private static string transactionSetNumber = string.Empty;
    private static bool isTransactionSetAvail = false;
    private static bool isAllTransactionSetReportCombined = false;
    MemoryStream combinedMemoryStream = new MemoryStream();
    iTextSharp.text.pdf.PdfCopyFields objPdfCopyFields;   //Used 'iTextSharp dll' present in Bin folder of application
    MasterClass objMasterClass = new MasterClass();

    public FrontOfficeGenerateReport()
    {
        objPdfCopyFields = new iTextSharp.text.pdf.PdfCopyFields(combinedMemoryStream);
    }

    public void GenerateReport(string tradingPartner, string transSetNo)
    {
        tradingPartnerId = tradingPartner;
        string getTransactionSetList = transSetNo;

        string[] transSetList = getTransactionSetList.Split(new Char[] { ',' });
        for (int i = 0; i < transSetList.Length; i++)
        {
            transactionSetNumber = GetTransSetCode(transSetList[i]);

            //TODO: This condition will be true if transaction set list is more than one else false 
            if (i < transSetList.Length && transSetList.Length > 1)
                isTransactionSetAvail = true;
            else
                isTransactionSetAvail = false;

            //TODO: This will be true if all the transaction set report are combined to single report 
            //except last report and the last report will be combined and send to print
            if (transSetList.Length > 1 && i == transSetList.Length - 1)
                isAllTransactionSetReportCombined = true;

            DataSet ds = GetDataSet(tradingPartner, transactionSetNumber);
            TranSetNumber(transactionSetNumber, ds);
        }
    }

    private static string GetTransSetCode(string ts)
    {
        string tsCode = ts;
        switch (ts)
        {
            case "DELFOR":
                tsCode = "DLFR";
                break;
            case "DESADV":
                tsCode = "DSAD";
                break;
            case "DELJIT":
                tsCode = "DLJT";
                break;
            case "APERAK":
                tsCode = "APRK";
                break;
            case "CONTRL":
                tsCode = "CNTL";
                break;
            case "GENRAL":
                tsCode = "GNRL";
                break;
        }
        return tsCode;
    }
    
    private DataSet GetDataSet(string tpId, string transSetNo)
    {
        string ColumnName = string.Empty;
        string sql = "select * from EDI10002 WHERE Tp_Id = '" + tpId + "' and Trans_Set_Id = '" + transSetNo + "'";
        CreateFileFromImage file = new CreateFileFromImage(sql, "File_Name", "File_Size", "File_Data", System.Web.HttpContext.Current.Server.MapPath(HttpContext.Current.Request.ApplicationPath), "_Rpt.xml");

        DataSet ds = new DataSet();
        if (file.Path != null)
        {
            ds.ReadXml(file.Path);

            if (File.Exists(file.Path))
                File.Delete(file.Path);
        }
        foreach (DataTable dt in ds.Tables)
        {
            foreach (DataRow dr in dt.Rows)
            {
                if (dt.Columns.Contains("Rec_Date"))
                {
                    ColumnName = "Rec_Date";
                    ConvertDateTime(dr, ColumnName, "D");
                }
                if (dt.Columns.Contains("Trans_Date"))
                {
                    ColumnName = "Trans_Date";
                    ConvertDateTime(dr, ColumnName, "D");
                }
                if (dt.Columns.Contains("Trans_Time"))
                {
                    ColumnName = "Trans_Time";
                    ConvertDateTime(dr, ColumnName, "T");
                }
                if (dt.Columns.Contains("Po_Date"))
                {
                    ColumnName = "Po_Date";
                    ConvertDateTime(dr, ColumnName, "D");
                }
                if (dt.Columns.Contains("Create_Date"))
                {
                    ColumnName = "Create_Date";
                    ConvertDateTime(dr, ColumnName, "D");
                }
                if (dt.Columns.Contains("Create_Time"))
                {
                    ColumnName = "Create_Time";
                    ConvertDateTime(dr, ColumnName, "T");
                }
                if (dt.Columns.Contains("Revision_Date"))
                {
                    ColumnName = "Revision_Date";
                    ConvertDateTime(dr, ColumnName, "D");
                }
                if (dt.Columns.Contains("Ship_Date"))
                {
                    ColumnName = "Ship_Date";
                    ConvertDateTime(dr, ColumnName, "D");
                }
                if (dt.Columns.Contains("Ship_Time"))
                {
                    ColumnName = "Ship_Time";
                    ConvertDateTime(dr, ColumnName, "T");
                }
                if (dt.Columns.Contains("Document_Date"))
                {
                    ColumnName = "Document_Date";
                    ConvertDateTime(dr, ColumnName, "D");
                }
                if (dt.Columns.Contains("Horizon_Start_Date"))
                {
                    ColumnName = "Horizon_Start_Date";
                    ConvertDateTime(dr, ColumnName, "D");
                }
                if (dt.Columns.Contains("Horizon_End_Date"))
                {
                    ColumnName = "Horizon_End_Date";
                    ConvertDateTime(dr, ColumnName, "D");
                }
                if (dt.Columns.Contains("Horz_Start_Date") || dt.Columns.Contains("Horz_Start_Dt"))
                {
                    if (dt.Columns.Contains("Horz_Start_Date"))
                    {
                        ColumnName = "Horz_Start_Date";
                        ConvertDateTime(dr, ColumnName, "D");
                    }
                    if (dt.Columns.Contains("Horz_Start_Dt"))
                    {
                        ColumnName = "Horz_Start_Dt";
                        ConvertDateTime(dr, ColumnName, "D");
                    }
                }
                if (dt.Columns.Contains("Horz_End_Date") || dt.Columns.Contains("Horz_End_Dt"))
                {
                    if (dt.Columns.Contains("Horz_End_Date"))
                    {
                        ColumnName = "Horz_End_Date";
                        ConvertDateTime(dr, ColumnName, "D");
                    }
                    if (dt.Columns.Contains("Horz_End_Dt"))
                    {
                        ColumnName = "Horz_End_Dt";
                        ConvertDateTime(dr, ColumnName, "D");
                    }
                }
                if (dt.Columns.Contains("Cum_Start_Date"))
                {
                    ColumnName = "Cum_Start_Date";
                    ConvertDateTime(dr, ColumnName, "D");
                }
                if (dt.Columns.Contains("Fab_Start_Date"))
                {
                    ColumnName = "Fab_Start_Date";
                    ConvertDateTime(dr, ColumnName, "D");
                }
                if (dt.Columns.Contains("Fab_End_Date"))
                {
                    ColumnName = "Fab_End_Date";
                    ConvertDateTime(dr, ColumnName, "D");
                }
                if (dt.Columns.Contains("Raw_Start_Date"))
                {
                    ColumnName = "Raw_Start_Date";
                    ConvertDateTime(dr, ColumnName, "D");
                }
                if (dt.Columns.Contains("Raw_End_Date"))
                {
                    ColumnName = "Raw_End_Date";
                    ConvertDateTime(dr, ColumnName, "D");
                }
                if (dt.Columns.Contains("Cum_Start_Date"))
                {
                    ColumnName = "Cum_Start_Date";
                    ConvertDateTime(dr, ColumnName, "D");
                }
                if (dt.Columns.Contains("Last_Asn_Ship_Date"))
                {
                    ColumnName = "Last_Asn_Ship_Date";
                    ConvertDateTime(dr, ColumnName, "D");
                }
                if (dt.Columns.Contains("Last_Cum_Ship_Date"))
                {
                    ColumnName = "Last_Cum_Ship_Date";
                    ConvertDateTime(dr, ColumnName, "D");
                }
                if (dt.Columns.Contains("Issue_Date"))
                {
                    ColumnName = "Issue_Date";
                    ConvertDateTime(dr, ColumnName, "D");
                }
                if (dt.Columns.Contains("Issue_Time"))
                {
                    ColumnName = "Issue_Time";
                    ConvertDateTime(dr, ColumnName, "T");
                }
                if (dt.Columns.Contains("Prior_Start_Date"))
                {
                    ColumnName = "Prior_Start_Date";
                    ConvertDateTime(dr, ColumnName, "D");
                }
                if (dt.Columns.Contains("Prior_End_Date"))
                {
                    ColumnName = "Prior_End_Date";
                    ConvertDateTime(dr, ColumnName, "D");
                }
                if (dt.Columns.Contains("Date_Issued"))
                {
                    ColumnName = "Date_Issued";
                    ConvertDateTime(dr, ColumnName, "D");
                }
                if (dt.Columns.Contains("Time_Issued"))
                {
                    ColumnName = "Time_Issued";
                    ConvertDateTime(dr, ColumnName, "T");
                }
                if (dt.Columns.Contains("Check_Issue_Date"))
                {
                    ColumnName = "Check_Issue_Date";
                    ConvertDateTime(dr, ColumnName, "D");
                }
                if (dt.Columns.Contains("Trans_Create_Date"))
                {
                    ColumnName = "Trans_Create_Date";
                    ConvertDateTime(dr, ColumnName, "D");
                }
                if (dt.Columns.Contains("Invoice_Date"))
                {
                    ColumnName = "Invoice_Date";
                    ConvertDateTime(dr, ColumnName, "D");
                }
                if (dt.Columns.Contains("Process_Date"))
                {
                    ColumnName = "Process_Date";
                    ConvertDateTime(dr, ColumnName, "D");
                }
                if (dt.Columns.Contains("Process_Time"))
                {
                    ColumnName = "Process_Time";
                    ConvertDateTime(dr, ColumnName, "T");
                }
                if (dt.Columns.Contains("Asn_Ship_Date"))
                {
                    ColumnName = "Asn_Ship_Date";
                    ConvertDateTime(dr, ColumnName, "D");
                }
                if (dt.Columns.Contains("Receive_Date"))
                {
                    ColumnName = "Receive_Date";
                    ConvertDateTime(dr, ColumnName, "D");
                }
                if (dt.Columns.Contains("Order_Process_Date"))
                {
                    ColumnName = "Order_Process_Date";
                    ConvertDateTime(dr, ColumnName, "D");
                }
                if (dt.Columns.Contains("Order_Process_Time"))
                {
                    ColumnName = "Order_Process_Time";
                    ConvertDateTime(dr, ColumnName, "T");
                }
                if (dt.Columns.Contains("Publication_Date"))
                {
                    ColumnName = "Publication_Date";
                    ConvertDateTime(dr, ColumnName, "D");
                }
                if (dt.Columns.Contains("Contract_Eff_Date"))
                {
                    ColumnName = "Contract_Eff_Date";
                    ConvertDateTime(dr, ColumnName, "D");
                }
                if (dt.Columns.Contains("Contract_Exp_Date"))
                {
                    ColumnName = "Contract_Exp_Date";
                    ConvertDateTime(dr, ColumnName, "D");
                }
                if (dt.Columns.Contains("Effective_Date"))
                {
                    ColumnName = "Effective_Date";
                    ConvertDateTime(dr, ColumnName, "D");
                }
                if (dt.Columns.Contains("Date_Delv_Requested"))
                {
                    ColumnName = "Date_Delv_Requested";
                    ConvertDateTime(dr, ColumnName, "D");
                }
                if (dt.Columns.Contains("Release_Date"))
                {
                    ColumnName = "Release_Date";
                    ConvertDateTime(dr, ColumnName, "D");
                }
                if (dt.Columns.Contains("Despatch_Date"))
                {
                    ColumnName = "Despatch_Date";
                    ConvertDateTime(dr, ColumnName, "D");
                }
                if (dt.Columns.Contains("Period_End_Date"))
                {
                    ColumnName = "Period_End_Date";
                    ConvertDateTime(dr, ColumnName, "D");
                }
                if (dt.Columns.Contains("Cum_Qty_Start"))
                {
                    ColumnName = "Cum_Qty_Start";
                    ConvertDateTime(dr, ColumnName, "D");
                }
                if (dt.Columns.Contains("Forecast_Start_Dt"))
                {
                    ColumnName = "Forecast_Start_Dt";
                    ConvertDateTime(dr, ColumnName, "D");
                }
                if (dt.Columns.Contains("Forecast_End_Dt"))
                {
                    ColumnName = "Forecast_End_Dt";
                    ConvertDateTime(dr, ColumnName, "D");
                }
                if (dt.Columns.Contains("Delv_Sched_Date"))
                {
                    ColumnName = "Delv_Sched_Date";
                    ConvertDateTime(dr, ColumnName, "D");
                }
                if (dt.Columns.Contains("Date_Shipped"))
                {
                    ColumnName = "Date_Shipped";
                    ConvertDateTime(dr, ColumnName, "D");
                }
                if (dt.Columns.Contains("Asn_Create_Date"))
                {
                    ColumnName = "Asn_Create_Date";
                    ConvertDateTime(dr, ColumnName, "D");
                }
                if (dt.Columns.Contains("Asn_Create_Time"))
                {
                    ColumnName = "Asn_Create_Time";
                    ConvertDateTime(dr, ColumnName, "T");
                }
                if (dt.Columns.Contains("Price_Eff_Date"))
                {
                    ColumnName = "Price_Eff_Date";
                    ConvertDateTime(dr, ColumnName, "D");
                }
                if (dt.Columns.Contains("Price_Eff_Time"))
                {
                    ColumnName = "Price_Eff_Time";
                    ConvertDateTime(dr, ColumnName, "T");
                }
                if (dt.Columns.Contains("Price_Exp_Date"))
                {
                    ColumnName = "Price_Exp_Date";
                    ConvertDateTime(dr, ColumnName, "D");
                }
                if (dt.Columns.Contains("Price_Exp_Time"))
                {
                    ColumnName = "Price_Exp_Time";
                    ConvertDateTime(dr, ColumnName, "T");
                }
            }
        }
        return ds;
    }

    private void ConvertDateTime(DataRow dr, string ColumnName, string DtTime)
    {
        string GetDateTime = string.Empty;
        CultureInfo CI = new CultureInfo("en-US");

        GetDateTime = dr[ColumnName].ToString();
        if (DtTime == "D")
        {
            if (GetDateTime.Length > 12)
                dr[ColumnName] = DateTime.Parse(GetDateTime).ToString("MM/dd/yy HH:mm tt");
            else if (!string.IsNullOrEmpty(GetDateTime) && GetDateTime != "" && !GetDateTime.Contains("/"))
            {
                try
                {
                    string[] expectedFormats = new string[] { "yyMMdd", "HHmm", "yyyyMMdd", "yyyyMMddHHmm" };
                    DateTime dateTime = DateTime.ParseExact(GetDateTime, expectedFormats, CI, DateTimeStyles.NoCurrentDateDefault);
                    if (dateTime.Year < 1900)
                        dateTime = new DateTime(1900, 1, 1, dateTime.Hour, dateTime.Minute, dateTime.Second); // set default 1900
                    dr[ColumnName] = dateTime.ToShortDateString();
                }
                catch (Exception ex)
                {
                    objMasterClass.WriteLogToFile(ex);
                }
            }
        }
        else if (DtTime == "T")
        {
            try
            {
                if (GetDateTime.Length <= 12)
                {
                    string[] expectedFormats = new string[] { "HHmmss", "HHmm", "yyyyMMdd", "yyyyMMddHHmm" };
                    dr[ColumnName] = DateTime.ParseExact(GetDateTime, expectedFormats, CI, DateTimeStyles.NoCurrentDateDefault).ToShortTimeString();
                }
            }
            catch (Exception ex)
            {
                objMasterClass.WriteLogToFile(ex);
            }
        }
    }

    private void TranSetNumber(string transSetNo, DataSet ds)
    {
        if (transSetNo == "APRK")
        {
            FrontOfficeTransSetAPRK rptdsAPRK = new FrontOfficeTransSetAPRK();
            foreach (DataTable dt in ds.Tables)
            {
                if (dt.TableName == "UNH")
                {
                    rptdsAPRK.UNH.Merge(dt, true, MissingSchemaAction.Ignore);
                }
                if (dt.TableName == "UNH_1")
                {
                    rptdsAPRK.UNH_1.Merge(dt, true, MissingSchemaAction.Ignore);
                }
            }
            PrintReportAPRK(rptdsAPRK);
        }
        if (transSetNo == "CNTL" || transSetNo == "RECA" || transSetNo == "GNRL")
        {
            FrontOfficeTransSetCNTL rptdsCNTL = new FrontOfficeTransSetCNTL();
            foreach (DataTable dt in ds.Tables)
            {
                if (dt.TableName == "UNH")
                {
                    rptdsCNTL.UNH.Merge(dt, true, MissingSchemaAction.Ignore);
                }
            }
            PrintReportCNTL(rptdsCNTL);
        }
        if (transSetNo == "DLFR")
        {
            FrontOfficeTransSetDLFR rptdsDLFR = new FrontOfficeTransSetDLFR();
            foreach (DataTable dt in ds.Tables)
            {
                if (dt.TableName == "LIN")
                {
                    if (dt.Columns.Contains("Cum_Qty_Rcvd"))
                        dt.Columns["Cum_Qty_Rcvd"].ColumnName = "Cum_Qty";

                    rptdsDLFR.LIN.Merge(dt, true, MissingSchemaAction.Ignore);
                }
                if (dt.TableName == "UNH")
                {
                    rptdsDLFR.UNH.Merge(dt, true, MissingSchemaAction.Ignore);
                }
                if (dt.TableName == "SCC")
                {
                    rptdsDLFR.SCC.Merge(dt, true, MissingSchemaAction.Ignore);
                }
                if (dt.TableName == "SCC_1")
                {
                    rptdsDLFR.SCC_1.Merge(dt, true, MissingSchemaAction.Ignore);
                }
            }
            PrintReportDLFR(rptdsDLFR);
        }
        if (transSetNo == "DLJT")
        {
            FrontOfficeTransSetDLJT rptdsDLJT = new FrontOfficeTransSetDLJT();
            foreach (DataTable dt in ds.Tables)
            {
                if (dt.TableName == "UNH")
                {
                    rptdsDLJT.UNH.Merge(dt, true, MissingSchemaAction.Ignore);
                }
                if (dt.TableName == "SEQ")
                {
                    rptdsDLJT.SEQ.Merge(dt, true, MissingSchemaAction.Ignore);
                }
                if (dt.TableName == "QTY")
                {
                    rptdsDLJT.QTY.Merge(dt, true, MissingSchemaAction.Ignore);
                }
            }
            PrintReportDLJT(rptdsDLJT);
        }
        else if (transSetNo == "820")
        {
            FrontOfficeTransSet820 rptds820 = new FrontOfficeTransSet820();
            foreach (DataTable dt in ds.Tables)
            {
                if (dt.TableName == "ST")
                {
                    rptds820.ST.Merge(dt, true, MissingSchemaAction.Ignore);
                }
                if (dt.TableName == "RMR")
                {
                    rptds820.RMR.Merge(dt, true, MissingSchemaAction.Ignore);
                }
                if (dt.TableName == "RMR_1")
                {
                    rptds820.RMR1.Merge(dt, true, MissingSchemaAction.Ignore);
                }
            }
            PrintReport820(rptds820);
        }
        else if (transSetNo == "824")
        {
            FrontOfficeTransSet824 rptds824 = new FrontOfficeTransSet824();
            foreach (DataTable dt in ds.Tables)
            {
                if (dt.TableName == "ST")
                {
                    rptds824.ST.Merge(dt, true, MissingSchemaAction.Ignore);
                }
                if (dt.TableName == "OTI")
                {
                    rptds824.OTI.Merge(dt, true, MissingSchemaAction.Ignore);
                }
            }

            PrintReport824(rptds824);
        }
        else if (transSetNo == "830" || transSetNo == "862")
        {
           
                FrontOfficeReports rptds830 = new FrontOfficeReports();
                foreach (DataTable dt in ds.Tables)
                {
                    if (dt.TableName == "LIN")
                    {

                        if (dt.Columns.Contains("Part_Desc"))
                            dt.Columns["Part_Desc"].ColumnName = "Part_Description";                        
                        
                        rptds830.LIN.Merge(dt, true, MissingSchemaAction.Ignore);
                    }
                    if (dt.TableName == "ST")
                    {
                        if (dt.Columns.Contains("Issue_Date"))
                            dt.Columns["Issue_Date"].ColumnName = "Date_Issued";
                        if (dt.Columns.Contains("Ship_To_Addr1"))
                            dt.Columns["Ship_To_Addr1"].ColumnName = "Ship_To_Address";

                        rptds830.ST.Merge(dt, true, MissingSchemaAction.Ignore);
                    }
                    if (dt.TableName == "FST")
                    {
                        rptds830.FST.Merge(dt, true, MissingSchemaAction.Ignore);
                    }
                }

                PrintReport830(rptds830);
           
        }
        else if (transSetNo == "850" || transSetNo == "860")
        {
            bool IsTranset860 = false;
            FrontOfficeTransSet850 rptds850 = new FrontOfficeTransSet850();
            if (transSetNo == "860")
                IsTranset860 = true;

            foreach (DataTable dt in ds.Tables)
            {
                if (IsTranset860 && dt.Columns.Contains("POC_Id"))
                    dt.Columns["POC_Id"].ColumnName = "PO1_Id";

                if (dt.Columns.Contains("Tp_Id") || dt.Columns.Contains("Trans_Set_Id"))
                    rptds850.ST.Merge(dt, true, MissingSchemaAction.Ignore);
                else if (dt.Columns.Contains("Clause_No") && (!dt.Columns.Contains("Tp_Id") || !dt.Columns.Contains("Trans_Set_Id")))
                    rptds850.ST_1.Merge(dt, true, MissingSchemaAction.Ignore);
                else if (dt.Columns.Contains("Text_Msgs_Text") || dt.Columns.Contains("Text_Msgs") || dt.Columns.Contains("Msg_Qlf"))
                {
                    if (dt.Columns.Contains("Text_Msgs"))
                        dt.Columns["Text_Msgs"].ColumnName = "Text_Msgs_Text";

                    if (dt.Columns.Contains("Text_Msgs_Text") && dt.Columns.Contains("Msg_Qlf"))
                        rptds850.Msg_Qlf.Merge(dt, true, MissingSchemaAction.Ignore);
                    else
                        rptds850.Txt_Msgs.Merge(dt, true, MissingSchemaAction.Ignore);
                }
                else if (dt.Columns.Contains("Selling_Party_Name") || dt.Columns.Contains("Selling_Party"))
                    rptds850.ST_2.Merge(dt, true, MissingSchemaAction.Ignore);
                else if (dt.Columns.Contains("Line_No") || dt.Columns.Contains("Qty_Ordered"))
                    rptds850.PO1.Merge(dt, true, MissingSchemaAction.Ignore);
                else if (dt.Columns.Contains("Model_Year"))
                    rptds850.PO1_1.Merge(dt, true, MissingSchemaAction.Ignore);
                else if (dt.Columns.Contains("Contact_Name_Text") || dt.Columns.Contains("Contact_Name"))
                    rptds850.Contact_Name.Merge(dt, true, MissingSchemaAction.Ignore);
            }

            PrintReport850(rptds850);
        }
        else if (transSetNo == "853")
        {
            FrontOfficeTransSet853 rptds853 = new FrontOfficeTransSet853();
            foreach (DataTable dt in ds.Tables)
            {
                if (dt.TableName == "ST")
                {
                    rptds853.ST.Merge(dt, true, MissingSchemaAction.Ignore);
                }
                if (dt.TableName == "TD5")
                {
                    rptds853.TD5.Merge(dt, true, MissingSchemaAction.Ignore);
                }
            }

            PrintReport853(rptds853);
        }
        else if (transSetNo == "856")
        {
            FrontOfficeTransSet856 rptds856 = new FrontOfficeTransSet856();
            bool GetMainReport = false;
            ds.EnforceConstraints = false;
            if (!ds.Tables.Contains("LIN_1"))
            {
                rptds856.LIN.Columns.Remove("LIN_Id");
            }
            foreach (DataTable dt in ds.Tables)
            {
                if (dt.TableName == "ST")
                {
                    if (dt.Columns.Contains("Purpose_Cd"))
                        dt.Columns["Purpose_Cd"].ColumnName = "Purpose_Code";

                    rptds856.ST.Merge(dt, true, MissingSchemaAction.Ignore);
                }
                if (dt.TableName == "LIN")
                {
                    rptds856.LIN.Merge(dt, true, MissingSchemaAction.Ignore);
                }
                if (dt.TableName == "LIN_1")
                {
                    rptds856.LIN_1.Merge(dt, true, MissingSchemaAction.Ignore);
                    GetMainReport = true;
                }
            }

            PrintReport856(rptds856, GetMainReport);
        }
        else if (transSetNo == "861")
        {
            FrontOfficeTransSet861 rptds861 = new FrontOfficeTransSet861();
            foreach (DataTable dt in ds.Tables)
            {
                if (dt.TableName == "ST")
                {
                    rptds861.ST.Merge(dt, true, MissingSchemaAction.Ignore);
                }
                if (dt.TableName == "RCD")
                {
                    rptds861.RCD.Merge(dt, true, MissingSchemaAction.Ignore);
                }
            }

            PrintReport861(rptds861);
        }
        else if (transSetNo == "864")
        {
            FrontOfficeTransSet864 rptds864 = new FrontOfficeTransSet864();
            foreach (DataTable dt in ds.Tables)
            {
                if (dt.TableName == "ST")
                {
                    rptds864.ST.Merge(dt, true, MissingSchemaAction.Ignore);
                }
                if (dt.TableName == "MIT")
                {
                    rptds864.MIT.Merge(dt, true, MissingSchemaAction.Ignore);
                }
                if (dt.TableName == "MSG")
                {
                    rptds864.MSG.Merge(dt, true, MissingSchemaAction.Ignore);
                }
            }

            PrintReport864(rptds864);
        }
        else if (transSetNo == "997")
        {
            FrontOfficeTransSet997 rptds997 = new FrontOfficeTransSet997();
            bool HideShowControls = false;

            foreach (DataTable dt in ds.Tables)
            {
                if (dt.TableName == "ST")
                {
                    if (!dt.Columns.Contains("ST_Id"))
                    {
                        AddAutoIncrementNewColumn(dt, "ST_Id");
                    }
                    rptds997.ST.Merge(dt, true, MissingSchemaAction.Ignore);
                }
                if (dt.TableName == "AK2")
                {
                    rptds997.AK2.Merge(dt, true, MissingSchemaAction.Ignore);
                    HideShowControls = true;
                }
            }

            PrintReport997(rptds997, HideShowControls);
        }
    }

    private void AddAutoIncrementNewColumn(DataTable dt, string AddColumnName)
    {
        DataColumn NewColumn = new DataColumn(AddColumnName, typeof(System.Int32));
        NewColumn.AutoIncrement = true;
        NewColumn.AutoIncrementSeed = 1;
        NewColumn.AutoIncrementStep = 1;
        dt.Columns.Add(NewColumn);
        int RowIndex = -1;
        foreach (DataRow Row in dt.Rows)
        {
            Row.SetField(NewColumn, ++RowIndex);
        }
    }

    private void PrintReportAPRK(FrontOfficeTransSetAPRK ds)
    {
        FrontOfficeRptTransSetAPRK report = new FrontOfficeRptTransSetAPRK();
        try
        {
            report.SummaryInfo.ReportTitle = tradingPartnerId + " " + transactionSetNumber + " " + "EDI REPORT";
            report.SetDataSource(ds);

            MemoryStream oStream = (MemoryStream)report.ExportToStream(
                CrystalDecisions.Shared.ExportFormatType.PortableDocFormat);

            if (isTransactionSetAvail)
                MergeMultiplePdfToSinglePdf(oStream);
            else
                PrintToPdf(oStream);
        }
        catch (Exception ex)
        {
            objMasterClass.WriteLogToFile(ex);
        }
    }

    private void PrintReportCNTL(FrontOfficeTransSetCNTL ds)
    {
        FrontOfficeRptTransSetCNTL report = new FrontOfficeRptTransSetCNTL();
        try
        {
            report.SummaryInfo.ReportTitle = tradingPartnerId + " " + transactionSetNumber + " " + "EDI REPORT";
            report.SetDataSource(ds);

            MemoryStream oStream = (MemoryStream)report.ExportToStream(
                CrystalDecisions.Shared.ExportFormatType.PortableDocFormat);

            if (isTransactionSetAvail)
                MergeMultiplePdfToSinglePdf(oStream);
            else
                PrintToPdf(oStream);
        }
        catch (Exception ex)
        {
            objMasterClass.WriteLogToFile(ex);
        }
    }

    private void PrintReportDLFR(FrontOfficeTransSetDLFR ds)
    {
        FrontOfficeRptTransSetDLFR report = new FrontOfficeRptTransSetDLFR();
        try
        {
            report.SummaryInfo.ReportTitle = tradingPartnerId + " " + transactionSetNumber + " " + "EDI REPORT";
            report.SetDataSource(ds);

            MemoryStream oStream = (MemoryStream)report.ExportToStream(
                CrystalDecisions.Shared.ExportFormatType.PortableDocFormat);

            if (isTransactionSetAvail)
                MergeMultiplePdfToSinglePdf(oStream);
            else
                PrintToPdf(oStream);
        }
        catch (Exception ex)
        {
            objMasterClass.WriteLogToFile(ex);
        }
    }

    private void PrintReportDLJT(FrontOfficeTransSetDLJT ds)
    {
        FrontOfficeRptTransSetDLJT report = new FrontOfficeRptTransSetDLJT();
        try
        {
            report.SummaryInfo.ReportTitle = tradingPartnerId + " " + transactionSetNumber + " " + "EDI REPORT";
            report.SetDataSource(ds);

            MemoryStream oStream = (MemoryStream)report.ExportToStream(
                CrystalDecisions.Shared.ExportFormatType.PortableDocFormat);

            if (isTransactionSetAvail)
                MergeMultiplePdfToSinglePdf(oStream);
            else
                PrintToPdf(oStream);
        }
        catch (Exception ex)
        {
            objMasterClass.WriteLogToFile(ex);
        }
    }

    private void PrintReport820(FrontOfficeTransSet820 ds)
    {
        FrontOfficeRptTransSet820 report = new FrontOfficeRptTransSet820();
        try
        {
            report.SummaryInfo.ReportTitle = tradingPartnerId + " " + transactionSetNumber + " " + "EDI REPORT";
            report.SetDataSource(ds);
            report.OpenSubreport("rptTransSet820RMR1.rpt").SetDataSource(ds);

            MemoryStream oStream = (MemoryStream)report.ExportToStream(
                CrystalDecisions.Shared.ExportFormatType.PortableDocFormat);

            if (isTransactionSetAvail)
                MergeMultiplePdfToSinglePdf(oStream);
            else
                PrintToPdf(oStream);
        }
        catch (Exception ex)
        {
            objMasterClass.WriteLogToFile(ex);
        }
    }

    private void PrintReport824(FrontOfficeTransSet824 ds)
    {
        FrontOfficeRptTransSet824 report = new FrontOfficeRptTransSet824();
        try
        {
            report.SummaryInfo.ReportTitle = tradingPartnerId + " " + transactionSetNumber + " " + "EDI REPORT";
            report.SetDataSource(ds);
            report.OpenSubreport("rptTransSet824OTI.rpt").SetDataSource(ds);

            MemoryStream oStream = (MemoryStream)report.ExportToStream(
                CrystalDecisions.Shared.ExportFormatType.PortableDocFormat);

            if (isTransactionSetAvail)
                MergeMultiplePdfToSinglePdf(oStream);
            else
                PrintToPdf(oStream);
        }
        catch (Exception ex)
        {
            objMasterClass.WriteLogToFile(ex);
        }
    }

    private void PrintReport830(FrontOfficeReports ds)
    {
        FrontOfficeRptTransSet830 report = new FrontOfficeRptTransSet830();
        try
        {
            report.SummaryInfo.ReportTitle = tradingPartnerId + " " + transactionSetNumber + " " + "EDI REPORT";
            report.SetDataSource(ds);
            report.OpenSubreport("rptTranSet830FST.rpt").SetDataSource(ds);

            MemoryStream oStream = (MemoryStream)report.ExportToStream(
                CrystalDecisions.Shared.ExportFormatType.PortableDocFormat);

            if (isTransactionSetAvail)
                MergeMultiplePdfToSinglePdf(oStream);
            else
                PrintToPdf(oStream);
        }
        catch (Exception ex)
        {
            objMasterClass.WriteLogToFile(ex);
        }
    }

    private void PrintReport850(FrontOfficeTransSet850 ds)
    {
        FrontOfficeRptTransSet850 report = new FrontOfficeRptTransSet850();
        try
        {
            report.SummaryInfo.ReportTitle = tradingPartnerId + " " + transactionSetNumber + " " + "EDI REPORT";
            report.SetDataSource(ds);

            MemoryStream oStream = (MemoryStream)report.ExportToStream(
                CrystalDecisions.Shared.ExportFormatType.PortableDocFormat);

            if (isTransactionSetAvail)
                MergeMultiplePdfToSinglePdf(oStream);
            else
                PrintToPdf(oStream);
        }
        catch (Exception ex)
        {
            objMasterClass.WriteLogToFile(ex);
        }
    }

    private void PrintReport853(FrontOfficeTransSet853 ds)
    {
        FrontOfficeRptTransSet853 report = new FrontOfficeRptTransSet853();
        try
        {
            report.SummaryInfo.ReportTitle = tradingPartnerId + " " + transactionSetNumber + " " + "EDI REPORT";
            report.SetDataSource(ds);
            report.OpenSubreport("rptTranSet853TD5.rpt").SetDataSource(ds);
            report.OpenSubreport("rptTranSet853TD5_2.rpt").SetDataSource(ds);

            MemoryStream oStream = (MemoryStream)report.ExportToStream(
                CrystalDecisions.Shared.ExportFormatType.PortableDocFormat);

            if (isTransactionSetAvail)
                MergeMultiplePdfToSinglePdf(oStream);
            else
                PrintToPdf(oStream);
        }
        catch (Exception ex)
        {
            objMasterClass.WriteLogToFile(ex);
        }
    }

    private void PrintReport856(FrontOfficeTransSet856 ds, bool GetMainReport)
    {
        if (GetMainReport)
            System.Web.HttpContext.Current.Session["GetMainReport"] = "1";
        else
            System.Web.HttpContext.Current.Session["GetMainReport"] = "0";

        FrontOfficeRptTransSet856 report = new FrontOfficeRptTransSet856();

        try
        {
            report.SummaryInfo.ReportTitle = tradingPartnerId + " " + transactionSetNumber + " " + "EDI REPORT";
            report.SetDataSource(ds);
            if (GetMainReport)
                report.OpenSubreport("rptTransSet856LIN_1.rpt").SetDataSource(ds);
            else
                report.OpenSubreport("rptTransSet856LIN.rpt").SetDataSource(ds);

            MemoryStream oStream = (MemoryStream)report.ExportToStream(
                CrystalDecisions.Shared.ExportFormatType.PortableDocFormat);

            System.Web.HttpContext.Current.Session.Remove("GetMainReport");

            if (isTransactionSetAvail)
                MergeMultiplePdfToSinglePdf(oStream);
            else
                PrintToPdf(oStream);
        }
        catch (Exception ex)
        {
            objMasterClass.WriteLogToFile(ex);
        }
    }

    private void PrintReport861(FrontOfficeTransSet861 ds)
    {
        FrontOfficeRptTransSet861 report = new FrontOfficeRptTransSet861();
        try
        {
            report.SummaryInfo.ReportTitle = tradingPartnerId + " " + transactionSetNumber + " " + "EDI REPORT";
            report.SetDataSource(ds);
            report.OpenSubreport("rptTransSet861RCD.rpt").SetDataSource(ds);
            report.OpenSubreport("rptTransSet861RCD_2.rpt").SetDataSource(ds);

            MemoryStream oStream = (MemoryStream)report.ExportToStream(
                CrystalDecisions.Shared.ExportFormatType.PortableDocFormat);

            if (isTransactionSetAvail)
                MergeMultiplePdfToSinglePdf(oStream);
            else
                PrintToPdf(oStream);
        }
        catch (Exception ex)
        {
            objMasterClass.WriteLogToFile(ex);
        }
    }

    private void PrintReport864(FrontOfficeTransSet864 ds)
    {
        FrontOfficeRptTransSet864 report = new FrontOfficeRptTransSet864();
        try
        {
            report.SummaryInfo.ReportTitle = tradingPartnerId + " " + transactionSetNumber + " " + "EDI REPORT";
            report.SetDataSource(ds);
            report.OpenSubreport("rptTransSet864MSG.rpt").SetDataSource(ds);

            MemoryStream oStream = (MemoryStream)report.ExportToStream(
                CrystalDecisions.Shared.ExportFormatType.PortableDocFormat);

            if (isTransactionSetAvail)
                MergeMultiplePdfToSinglePdf(oStream);
            else
                PrintToPdf(oStream);
        }
        catch (Exception ex)
        {
            objMasterClass.WriteLogToFile(ex);
        }
    }

    private void PrintReport997(FrontOfficeTransSet997 ds, bool HideShowControls)
    {
        FrontOfficeRptTransSet997 report = new FrontOfficeRptTransSet997();
        try
        {
            report.SummaryInfo.ReportTitle = tradingPartnerId + " " + transactionSetNumber + " " + "EDI REPORT";
            report.SetDataSource(ds);
            report.OpenSubreport("rptTransSet997AK2.rpt").SetDataSource(ds);
            report.SetParameterValue("HideShowControls", HideShowControls);
            MemoryStream oStream = (MemoryStream)report.ExportToStream(
                CrystalDecisions.Shared.ExportFormatType.PortableDocFormat);

            if (isTransactionSetAvail)
                MergeMultiplePdfToSinglePdf(oStream);
            else
                PrintToPdf(oStream);
        }
        catch (Exception ex)
        {
            objMasterClass.WriteLogToFile(ex);
        }
    }

    private void MergeMultiplePdfToSinglePdf(MemoryStream oStream)
    {
        oStream.Position = 0;
        objPdfCopyFields.AddDocument(new iTextSharp.text.pdf.PdfReader(oStream));
        oStream.Dispose();

        //TODO: If true then report is the last report to combine with combined report and send to print
        if (isAllTransactionSetReportCombined)
        {
            isAllTransactionSetReportCombined = false;
            objPdfCopyFields.Close();
            PrintToPdf(combinedMemoryStream);
        }
    }

    private void PrintToPdf(MemoryStream ObjMemoryStream)
    {
        try
        {
            System.Web.HttpContext.Current.Response.Clear();
            System.Web.HttpContext.Current.Response.Buffer = true;
            System.Web.HttpContext.Current.Response.ContentType = "application/pdf";
            System.Web.HttpContext.Current.Response.BinaryWrite(ObjMemoryStream.ToArray());
            System.Web.HttpContext.Current.ApplicationInstance.CompleteRequest();
        }
        catch (Exception ex)
        {
            objMasterClass.WriteLogToFile(ex);
        }
    }
}
