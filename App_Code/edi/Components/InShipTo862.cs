using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;       // sam new 4/15/2019 for NTE note to use regex
using System.Text;

using System.Security.Principal;        // sam 6/26/2012 added to get windows username
using System.Threading;                 // sam ""

using FrontOffice.Components;
using FrontOffice.Edi.Components;

namespace FrontOffice.Edi.Components
{
    /// <summary>
    /// Summary description for InShipTo862.
    /// </summary>
    public class InShipTo862
    {
        private DataSet ds;            // dataset for edi40040/edi40050

        protected System.Data.SqlClient.SqlDataAdapter daEDI40050;         // data adapter for EDI40050


        protected System.Data.SqlClient.SqlCommand sqlSelectCommand1;
        protected System.Data.SqlClient.SqlCommand sqlInsertCommand1;
        protected System.Data.SqlClient.SqlCommand sqlUpdateCommand1;
        protected System.Data.SqlClient.SqlCommand sqlDeleteCommand1;

        SqlCommandBuilder cmdBuilder;                 // sam

        protected string prevSeg = "";                // sam - var to hold the previous segment processed
        protected string transType = "";              // sam - type of trans set being processed 862/846/850
        protected string shpTo = "";
        protected string poNum = "";
        protected string hdrDtl = "H";                // sam - flag if in header or detail segment
        protected string prtNum = "";                 // SAM NEW 9/6/2019 FOR CALSONIC Barcode

        protected string frstLin = "Y";               // sam 9/25/2018 to flag LIN if its the first one...for chrysler 830
        protected string mtrlIss = "";                // sam 9/26/2018
        protected string supplr  = "";                // sam 9/26/2018
        protected string supCode = "";
        
        // SAM 11/27/2019 - FOR ICI 810              // SAM ICI 810 FIELDS.
        protected string invNum = "";
        protected string invDate = "";
        protected string bolNum = "";
        protected string vendId = "";
        protected string discDate = "";
        protected string discPcnt = "";
        protected string allowCd = "";
        protected string allowAmt = "";
        protected string allowDesc = "";

        protected string qtyShpd = "";
        protected string unitPrc = "";
        protected string partNumb = "";
        protected string invTotal = "";

        protected string cntrlNo = "";                  // SAM 10/5/2020 ISA Control No for 810
        protected string strRcvDt = "";
        protected string strRcvTm = "";
        protected string gsTime = "";               // sam new 2/11/2021 for new fields in OSI20270

        protected DateTime recvDt = new DateTime();
        protected DateTime recvTm = new DateTime();
        protected string sndrId = "";
        protected string rcvrId = "";
        protected string versNo = "";

        
        protected System.Data.SqlClient.SqlDataAdapter daEDI70815;         // data adapter for EDI70815

        // SAM END OF 810 MOD.............

        protected string frstRMR = "Y";             // SAM NEW 10/28/20 For ICI 820

        protected string TsType = "";
        protected string poNo;
        protected string delSchedNo;
        protected string transRoute;
        protected bool newHdrRow;
        protected bool newDtlRow;

        protected string _hdrTableName;
        protected string _dtlTableName;
        protected string _subTableName = "";


        //---------------EDI HISTORY BACKUP FOR 830/862/864/856 ------------------------ SAM 01/02/2024

        protected System.Data.SqlClient.SqlDataAdapter daEDI20030;      // SAM NEW 01/02/2024   - for 830/862/864 and DELFOR/DELJIT files
        protected System.Data.SqlClient.SqlDataAdapter daEDI20031;      // SAM NEW 01/02/2024

        protected System.Data.SqlClient.SqlDataAdapter daEDI20056;      // SAM NEW 03/21/2024   - for 856 EDI files
        protected System.Data.SqlClient.SqlDataAdapter daEDI20057;      // SAM NEW 03/21/2024   - for 856 EDI files

        protected string _hdrTbl20030;                                  // SAM NEW 01/02/2024  - for 830/862/864 files...
        protected string _dtlTbl20031;
        protected bool newHdrRw20030;
        protected bool newDtlRw20031;

        protected string _hdrTbl20056;                                  // SAM NEW 03/21/2024  - for 856 EDI files
        protected string _dtlTbl20057;
        protected bool newHdrRw20056;
        protected bool newDtlRw20057;

        protected string ctrlNo = "";
        protected string purpCd = "";
        protected string modYr  = "";
        protected string voNum  = "";
        protected string echg   = "";
        protected string relNum = "";
        protected string refNum = "";
        
        protected string frstFst = "Y";
        protected string frstRefSe = "Y";           // SAM for 856 REF*SE (Bundle/Serial No) key field.
        protected string frstHLi = "Y";
        protected int nteCount = 0;                 // count number of NTE segments

        
        protected string lstQtySeg = "";            // SAM 01/22/2024 for EDIFACT segments
        protected string lstSccSeg = "";
        protected string frstQty   = "Y";

        protected string MPS_RevNum = "";           // SAM new 3/4/2025 for 856 Inbound REF*R1 segment. Updates to OSI20270

        //--------------------------------------------------------- SAM 01/02/2024

        protected string TpId;
        protected string DictionaryVersion = "";

        protected const string AWOFF = " SET ANSI_WARNINGS OFF; GO; ";
        protected const string AWON = " SET ANSI_WARNING ON; GO; ";

        protected DateTime LastDTMDate = new DateTime();    // sam 7/29/13 new for Honda 2013 updates uses DTM date for ship date
        protected DateTime LastFSTDate = new DateTime();
        protected DateTime LastSCHDate = new DateTime();    // sam 3/11/2011 new to write 850 to EDI40055
        protected DateTime SCHTime = new DateTime();        // sam 3/11/2011 new to write 850 to EDI40055   
        protected string SCHQty = "";                       // sam ""

        protected DateTime LastSHPDate = new DateTime();    // sam 2/18/2021 new to write Toyota 862 to EDI40055 - uses SHP for shipping not sending FST/JIT
        protected DateTime SHPTime = new DateTime();        // sam 2/18/2021 new to write Toyota 862 to EDI40055 - uses SHP for shipping not sending FST/JIT  
        protected string   SHPQty  = "";                    // sam ""
        protected string _TabSelection = string.Empty;      // new 9/6/23

        string conn = System.Configuration.ConfigurationManager.ConnectionStrings["RMIConnectionString"].ConnectionString;


        // SAM 4/2/2026 added next 3 lines for new table update processes.
        private static readonly CultureInfo EnUs = CultureInfo.GetCultureInfo("en-US");
        private static readonly string[] RecvDateFormats = new string[] { "yyMMdd", "yyyyMMdd" };
        private static readonly string[] GsTimeFormats = new string[] { "HHmm" };



        //--------- 862/846 file data storage ----------

        protected DataTable edi40040
        {
            get { return ds.Tables["EDI40040"]; }
        }

        protected DataTable edi40050
        {
            get { return ds.Tables["EDI40050"]; }
        }


        protected DataTable edi20030                        // SAM NEW 01/02/2024 to update 830/862/864 EDI data
        {
            get { return ds.Tables["EDI20030"]; }
        }

        protected DataTable edi20031                        // SAM 01/02/2024
        {
            get { return ds.Tables["EDI20031"]; }
        }


        //--------- 850 file data storage --------------

        protected DataTable edi850hd
        {
            get { return ds.Tables["EDI850HD"]; }
        }

        protected DataTable edi850dt
        {
            get { return ds.Tables["EDI850DT"]; }
        }

        //--------- 856 file data storage ---------------

        protected DataTable edi40020
        {
            get { return ds.Tables["EDI40020"]; }
        }

        protected DataTable edi40025
        {
            get { return ds.Tables["EDI40025"]; }
        }


        protected DataTable edi20056
        {
            get { return ds.Tables["EDI20056"]; }
        }

        protected DataTable edi20057
        {
            get { return ds.Tables["EDI20057"]; }
        }



        //--------- 810 file data storage ---------------   // SAM NEW 11/27/2019 FOR ICI 810

        protected DataTable edi70810
        {
            get { return ds.Tables["EDI70810"]; }
        }

        protected DataTable edi70815
        {
            get { return ds.Tables["EDI70815"]; }
        }

        protected DataTable edi80810                        // SAM NEW 10/1/2020 new 810 table to hold entire EDI info for ICI
        {
            get { return ds.Tables["EDI80810"]; }
        }


        //----------- 820 Remitt Advice file storage ----------------


        protected DataTable edi80820                        // SAM NEW 10/21/20 for ICI 820 processing.
        {
            get { return ds.Tables["EDI80820"]; }
        }

        //-------------------------------------------------------

        protected string HdrTableName
        {
            get { return _hdrTableName; }
            set { _hdrTableName = value; }
        }

        protected string DtlTableName
        {
            get { return _dtlTableName; }
            set { _dtlTableName = value; }
        }

        protected string SubTableName
        {
            get { return _subTableName; }
            set { _subTableName = value; }
        }

        //--------------------------------------------------------------------------------

        protected string HdrTbl20030                // SAM NEW 01/02/2024
        {
            get { return _hdrTbl20030; }
            set { _hdrTbl20030 = value; }
        }

        protected string DtlTbl20031                // SAM NEW 01/02/2024
        {
            get { return _dtlTbl20031; }
            set { _dtlTbl20031 = value; }
        }


        protected string HdrTbl20056                // SAM NEW 03/25/2024
        {
            get { return _hdrTbl20056; }
            set { _hdrTbl20056 = value; }
        }

        protected string DtlTbl20057                // SAM NEW 03/25/2024
        {
            get { return _dtlTbl20057; }
            set { _dtlTbl20057 = value; }
        }

        //------------------------------------------------------------------------------

        protected DataTable HdrTable
        {
            get { return ds.Tables[HdrTableName]; }
        }

        protected DataTable DtlTable
        {
            get { return ds.Tables[DtlTableName]; }
        }

        protected DataTable SubTable
        {
            get { return ds.Tables[SubTableName]; }
        }


        //-------------------------------------------------------------------------------

        protected DataTable HdrTbl                          // SAM NEW 01/02/2024
        {
            get { return ds.Tables[HdrTbl20030]; }
        }

        protected DataTable DtlTbl                          // SAM NEW 01/02/2024
        {
            get { return ds.Tables[DtlTbl20031]; }
        }


        protected DataTable HdrTbl56                        // SAM NEW 03/25/2024
        {
            get { return ds.Tables[HdrTbl20056]; }
        }

        protected DataTable DtlTbl57                        // SAM NEW 03/25/2024
        {
            get { return ds.Tables[DtlTbl20057]; }
        }


        protected DataRow LstHdRow
        {
            get { return GetLastRow(HdrTbl); }
        }

        protected DataRow LstDtRow
        {
            get { return GetLastRow(DtlTbl); }
        }


        protected DataRow LstHdRow56                        // SAM NEW 03/25/2024 (for 856 history) EDI20056
        {
            get { return GetLastRow(HdrTbl56); }
        }

        protected DataRow LstDtRow57                        // SAM NEW 03/25/2024 (856 history) EDI20057
        {
            get { return GetLastRow(DtlTbl57); }
        }

        //-------------------------------------------------------------------------------


        protected DataRow LastHdrRow
        {
            get { return GetLastRow(HdrTable); }
        }

        protected DataRow LastDtlRow
        {
            get { return GetLastRow(DtlTable); }
        }

        protected DataRow LastSubRow
        {
            get { return GetLastRow(SubTable); }
        }

        protected string TabSelection
        {
            get { return _TabSelection; }
            set { _TabSelection = value; }
        }

    
    //======================================================================================================

        public InShipTo862(string Tp, ArrayList Segements, string tabSelection)
        {
            TpId = Tp;
            ds = null;
            newHdrRow = false;
            newDtlRow = false;
            newHdrRw20030 = false;              // SAM NEW 01/02/2024
            newDtlRw20031 = false;

            _TabSelection = tabSelection;           // new 9/06/23

            foreach (Object o in Segements)
            {
                Segment s = (Segment)o;


                if (s.SegmentName == "ISA")
                {
                    cntrlNo = s.Elements[12];
                    TsType = "ISA";
                }
                if (s.SegmentName == "UNB")
                {                    
                    TsType = "UNB";
                    ProcessUNB(s);
                }

                if (TsType == "ISA")                             // PROCESS X.12 RELEASES
                {
                    if (s.SegmentName == "GS")          // SAM NEW 10/5/2020 FOR ICI 810
                        ProcessGS(s);

                    if (s.SegmentName == "ST")
                        ProcessST(s);

                    if (ds != null)
                    {
                        if (s.SegmentName == "N1")
                        {
                            if (s.Elements[0] == "16" && s.Elements[2] == "92")  // sam - honda 846 detail
                                ProcessN116(s);
                            else
                                ProcessN1(s);
                        }
                        if (s.SegmentName == "N3")
                            ProcessN3(s);
                        if (s.SegmentName == "N4")
                            ProcessN4(s);

                        if (s.SegmentName == "FOB")
                            ProcessFOB(s);

                        if (s.SegmentName == "LIN")
                            ProcessLIN(s);
                        if (s.SegmentName == "UIT" || s.SegmentName == "UNT")
                            ProcessUIT(s);
                        if (s.SegmentName == "REF")
                            ProcessREF(s);
                        if (s.SegmentName == "SHP")
                            ProcessSHP(s);
                        if (s.SegmentName == "PO4")
                            ProcessPO4(s);
                        if (s.SegmentName == "TD5")
                            ProcessTD5(s);
                        if (s.SegmentName == "BIA")             // sam - for honda 846
                            ProcessBIA(s);

                        // SAM 11/27/2019 ICI 810

                        if (s.SegmentName == "BIG")             // SAM 11/27/2019 - for ICI 810
                            ProcessBIG(s);
                        if (s.SegmentName == "ITD")             // SAM 11/27/2019 - for ICI 810
                            ProcessITD(s);
                        if (s.SegmentName == "IT1")             // SAM 11/27/2019 - for ICI 810
                            ProcessIT1(s);
                        if (s.SegmentName == "TDS")             // SAM 11/27/2019 - for ICI 810
                            ProcessTDS(s);
                        if (s.SegmentName == "SAC")             // SAM 11/27/2019 - for ICI 810
                            ProcessSAC(s);

                        // SAM 12/11/2019 ICI HYUNDAI 856

                        if (s.SegmentName == "BSS")             // SAM 12/11/2019 - 862
                            ProcessBSS(s);

                        if (s.SegmentName == "BFR")             // SAM NEW 01/02/2024 830
                            ProcessBFR(s);

                        if (s.SegmentName == "BSN")             // SAM NEW 01/02/2024 856
                            ProcessBSN(s);

                        // SAM 10/21/2020 NEW FOR ICI 820 

                        if (s.SegmentName == "BPR")
                            ProcessBPR(s);
                        if (s.SegmentName == "TRN")
                            ProcessTRN(s);
                        if (s.SegmentName == "CUR")
                            ProcessCUR(s);
                        if (s.SegmentName == "RMR")
                            ProcessRMR(s);
                        
                        //--------------------------------------------------------------

                        if (s.SegmentName == "BEG")             // sam - for 850 po's
                            ProcessBEG(s);
                        if (s.SegmentName == "PO1")             // sam - for 850
                            ProcessPO1(s);
                        if (s.SegmentName == "TD1")             // sam - 850
                            ProcessTD1(s);
                        if (s.SegmentName == "SCH")             // sam - 850
                            ProcessSCH(s);

                        if (s.SegmentName == "DTM")
                            ProcessDTM(s);
                        if (s.SegmentName == "MEA")
                            ProcessMEA(s);
                        if (s.SegmentName == "NTE")
                            ProcessNTE(s);
                        if (s.SegmentName == "PID")
                            ProcessPID(s);
                        if (s.SegmentName == "SN1")
                            ProcessSN1(s);
                        if (s.SegmentName == "PRF")
                            ProcessPRF(s);
                        if (s.SegmentName == "JIT")
                            ProcessJIT(s);
                        if (s.SegmentName == "FST")
                            ProcessFST(s);
                        if (s.SegmentName == "BMG")         // SAM NEW 01/02/2024 FOR 864
                            ProcessBMG(s);
                        if (s.SegmentName == "MIT")         // SAM NEW 01/02/2024 FOR 864
                            ProcessMIT(s);
                        if (s.SegmentName == "MSG")         // SAM NEW 01/02/2024 FOR 864
                            ProcessMSG(s);
                        if (s.SegmentName == "HL")          // SAM NEW 01/18/2024 FOR 856 HL key section
                            ProcessHL(s);



                    }
                    if (s.SegmentName == "SE")                 // SAM - WAS "GE"...CHANGED 6/3/2008
                    {
                        UpdateFiles();
                        ds = null;
                        newHdrRow = false;                     // SAM - NEW 01/03/2017 reset after each trans set.
                        newDtlRow = false;                     // SAM - NEW 01/03/2017 ....
                        
                        newHdrRw20030 = false;          // SAM NEW 01/02/2024
                        newDtlRw20031 = false;
                        newHdrRw20056 = false;          // SAM NEW 03/25/2024
                        newDtlRw20057 = false;  
                       
                        frstLin = "Y";                  // sam 9/25/2018 reset
                        frstRMR = "Y";                  // SAM 10/28/2020 FOR 820
                        frstFst = "Y";                  // SAM 01/02/2024
                        frstRefSe = "Y";                // SAM 01/18/2024
                        frstHLi   = "Y";                // SAM 01/18/2024

                        modYr  = "";                 // SAM 3/22/2026
                        relNum = "";                 // SAM 3/22/2026
                        refNum = "";                 // SAM 3/22/2026
                    }
                }

                if (TsType == "UNB")                             // PROCESS EDIFACT RELEASES
                {
                    if (s.SegmentName == "UNH")
                    {
                        poNo = string.Empty;
                        delSchedNo = string.Empty;
                        transRoute = string.Empty;
                        ProcessUNH(s);
                    }

                    if (ds != null)
                    {
                        if (s.SegmentName == "BGM")
                            ProcessBGM(s);
                        if (s.SegmentName == "SCC")
                            ProcessSCC(s);

                        if (s.SegmentName == "RFF")
                            ProcessRFF(s);
                        if (s.SegmentName == "NAD")
                            ProcessNAD(s);
                        if (s.SegmentName == "PCI")
                            ProcessPCI(s);
                        if (s.SegmentName == "LIN")
                            ProcessLIN1(s);
                        if (s.SegmentName == "QTY")
                            ProcessQTY(s);
                        if (s.SegmentName == "LOC")
                            ProcessLOC(s);
                        if (s.SegmentName == "GIN")
                            ProcessGIN(s);
                        if (s.SegmentName == "GIR")             // sam 11/04/2010 new for AAM
                            ProcessGIR(s);
                        if (s.SegmentName == "PIA")             // sam 11/04/2010 new for AAM
                            ProcessPIA(s);
                        if (s.SegmentName == "DTM")
                            ProcessDTM2(s);
                        if (s.SegmentName == "PAC")             // sam 9/13/2018 new for GM 2D barcode to include Container Type "B" qlf.
                            ProcessPAC(s);
                    }
                    if (s.SegmentName == "UNT")
                    {
                        UpdateFiles();
                        ds = null;
                        newHdrRow = false;                     // SAM - NEW 01/03/2017 reset after each trans set.
                        newDtlRow = false;                     // SAM - NEW 01/03/2017 ....

                        newHdrRw20030 = false;          // SAM NEW 01/02/2024
                        newDtlRw20031 = false;
                        frstLin = "Y";
                        frstQty = "Y";
                    }
                }
            }
        //    UpdateFiles();
        }



    //-------------------------------- CHECK IF 862/DELJIT TRANSACTION SETS --------------------------

        private void ProcessST(Segment s)
        {
            if (s.Elements.Length > 0 && (s.Elements[0] == "862" || s.Elements[0] == "846" ||
                                          s.Elements[0] == "850" || s.Elements[0] == "856" || s.Elements[0] == "864" ||         // SAM NEW 01/02/2024 added 864
                                          s.Elements[0] == "830" || s.Elements[0] == "810" || s.Elements[0] == "820"))            // SAM 810 FOR ICI 11/27/19  
            {
                transType = s.Elements[0];           
                nteCount = 0;                   // reset NTE count               

                if ((transType == "856" || transType == "810") && (TpId != "MAC02" && TpId != "TIM10" && TpId != "USS10" && TpId != "HON03" && TpId != "NUC02"))
                {
                    // do nothing...skip if not one of the ICI TPs. Only process ICI 856's and 810's

                    DictionaryVersion = GetDictVersion(); 
                    BuildDataSet();
                }
                else
                {
                    hdrDtl = "H";

                    DictionaryVersion = GetDictVersion();
                    BuildDataSet();

                }
            }
        }


        private void ProcessUNH(Segment s)
        {
            if (s.Elements.Length > 1)
            {
                transType = s.Elements[1].Split(new char[] { ':' })[0];
                ctrlNo    = s.Elements[0];

                hdrDtl = "H";

                if (s.Elements[1].Split(new char[] { ':' })[0] == "DELJIT")
                    BuildDataSet();

                if (s.Elements[1].Split(new char[] { ':' })[0] == "DELFOR")         // sam 9/11/2018   && TpId == "VW")
                    BuildDataSet();
            }
        }


     //--------------------------------------- BuilddataSet ---------------------------------------------

        private void BuildDataSet()
        {
            ds = new DataSet();

            HdrTableName = "";      // SAM 01/24/2024 reset all table names.
            DtlTableName = "";
            SubTableName = "";
            HdrTbl20030  = "";
            DtlTbl20031  = "";
            HdrTbl20056  = "";
            DtlTbl20057  = "";


            switch (transType)
            {
                case "850":
                    HdrTableName = "EDI850HD";
                    DtlTableName = "EDI850DT";
                    BuildDataSetTables(" WHERE Plant_Id = ''");

                    SubTableName = "EDI850TM";                      // sam 3/11/2011 new for 850s
                    BuildDataSetTables(" WHERE Mfg_Plant = ''");
                    break;
                case "856":
                    HdrTableName = "EDI40020";
                    DtlTableName = "EDI40025";
                    BuildDataSetTables(" WHERE Vendor_Order = '' AND BOL_Num = '' AND Cust_Part_Num = ''");

                    HdrTbl20056 = "EDI20056";                           // SAM NEW 03/25/2024 for 856 EDI data storage
                    DtlTbl20057 = "EDI20057";
                    BuildDataSetTables(" WHERE Mfg_Plant = ''");
                                
                    break;
                case "810":                                 // SAM 11/27/2019 NEW FOR ICI 810
                    HdrTableName = "EDI70810";
                    DtlTableName = "EDI70815";
                    SubTableName = "EDI80810";              // SAM NEW 10/01/2020 FOR ICI 810 
                    BuildDataSetTables(" WHERE Tp_Id = '' AND INVCNMBR = ''");
                    break;
                case "820":                                 // SAM NEW 10/21/2020 NEW FOR ICI 820
                    HdrTableName = "EDI80820";
                    BuildDataSetTables(" WHERE Tp_Id = '' AND Invoice_No = ''");
                    break;
                default:
                    HdrTableName = "EDI40040";
                    DtlTableName = "EDI40050";
                    SubTableName = "EDI40055";
                    BuildDataSetTables(" WHERE Mfg_Plant = ''");

                    HdrTbl20030 = "EDI20030";                           // SAM NEW 01/02/2024 for 830/862/864 EDI data storage
                    DtlTbl20031 = "EDI20031";
                    BuildDataSetTables(" WHERE Mfg_Plant = ''");
                    break;
            }
        }

        private void BuildDataSetTables(string where)
        {
            if (!ds.Tables.Contains(HdrTableName))
                BuildTable(HdrTableName, where);

            if (!ds.Tables.Contains(DtlTableName))
                BuildTable(DtlTableName, where);

            if (!ds.Tables.Contains(SubTableName))
                BuildTable(SubTableName, where);

            if (!ds.Tables.Contains(HdrTbl20030))                   // SAM NEW 01/02/2024
                BuildTable(HdrTbl20030, where);

            if (!ds.Tables.Contains(DtlTbl20031))                   // SAM NEW 01/02/2024
                BuildTable(DtlTbl20031, where);


            if (!ds.Tables.Contains(HdrTbl20056))                   // SAM NEW 03/25/2024
                BuildTable(HdrTbl20056, where);

            if (!ds.Tables.Contains(DtlTbl20057))                   // SAM NEW 03/25/2024
                BuildTable(DtlTbl20057, where);
        }

        private void BuildTable(string tname, string where)
        {
            if (tname != null && tname.Trim().Length > 0)
            {
                string sql = "select * from " + tname + where;
                DataTable dt = Vit.getTable(sql);
                dt.TableName = tname;
                ds.Tables.Add(dt);
            }
        }

        //---------------------------------------- PROCESS SEGMENTS ----------------------------------

        private DateTime FormatDate(string strDate)
        {
            DateTime dateTime;

            CultureInfo CI = new CultureInfo("en-US");
            string[] expectedFormats = new string[] { "yyMMdd", "yyyyMMdd" };
            dateTime = DateTime.ParseExact(strDate, expectedFormats, CI, DateTimeStyles.NoCurrentDateDefault);
            if (dateTime.Year < 1900)
                dateTime = new DateTime(1900, 1, 1, dateTime.Hour, dateTime.Minute, dateTime.Second); // set default 1900

            return dateTime;
        }


    //=========================================================================================================
       
        private void ProcessBGM(Segment s)                      // SAM 01/19/2024 EDIFACT
        {
            purpCd = "";

            if (s.Elements.Length > 1)
            {               
                DataRow drhst = CreateNewHeaderRow20030();
             
                if (s.Elements.Length > 2)
                    purpCd = s.Elements[2];

                drhst["Purpose_Cd"]   = purpCd;
                drhst["Reference_No"] = s.Elements[1];
                               
            }
        }


        private void ProcessUNB(Segment s)                      // SAM 01/19/2024 EDIFACT
        {
            if (s.Elements.Length > 2)
            {                                              
                sndrId = s.Elements[1].Split(new char[] { ':' })[0];
                rcvrId = s.Elements[2].Split(new char[] { ':' })[0];

                string dt = s.Elements[3].Split(new char[] { ':' })[0];
                string tm = s.Elements[3].Split(new char[] { ':' })[1];

                CultureInfo CI = new CultureInfo("en-US");
                string[] expectedFormats = new string[] { "yyMMdd HHmm" };
                recvDt = DateTime.ParseExact(dt + " " + tm, expectedFormats, CI, DateTimeStyles.NoCurrentDateDefault);
            }
        }


    //==========================================================================

        private void ProcessGS(Segment s)
        {
            sndrId   = s.Elements[1];
            rcvrId   = s.Elements[2];
            strRcvDt = s.Elements[3].Trim();
            strRcvTm = s.Elements[4].Trim();
            ctrlNo   = s.Elements[5].Trim();
            versNo   = s.Elements[7];

            gsTime = strRcvTm;                  // sam new 2/11/2021 for new field in OSI20270
            
            string rcvTime = strRcvTm;

            if (strRcvTm.Length > 2)
            {
                string qlf = "AM";                  // default to AM
                int ndx = strRcvTm.Trim().Length;
                int hr = int.Parse(strRcvTm.Substring(0, ndx - 2));
                int mm = int.Parse(strRcvTm.Substring(ndx - 2));

                if (hr > 12)
                    qlf = "PM";

                strRcvTm = hr.ToString("00") + ":" + mm.ToString("00") + " " + qlf;
            }

            CultureInfo CI = new CultureInfo("en-US");
            string[] expectedFormats = new string[] { "yyMMdd", "yyyyMMdd", "yyMMdd HHmm", "yyyyMMdd HHmm" };
            recvDt = DateTime.ParseExact(strRcvDt, expectedFormats, CI, DateTimeStyles.NoCurrentDateDefault);
       //   recvDt = DateTime.ParseExact(strRcvDt + " " + rcvTime, expectedFormats, CI, DateTimeStyles.NoCurrentDateDefault);

            //recvTm = DateTime.ParseExact(strRcvTm, "HHmm", null);
        }


    //====================================================================================================

        private void ProcessBIA(Segment s)                      // sam for 846
        {
            if (s.Elements.Length > 5)
            {
                DataRow dr = CreateNewHeaderRow();
                dr["Orig_Inv_Advice_No"] = s.Elements[2];
            }
        }


        private void ProcessBFR(Segment s)                      // SAM NEW 01/02/2024 (830)
        {
            if (s.Elements.Length > 2)
            {
                DataRow dr    = CreateNewHeaderRow();
                DataRow drhst = CreateNewHeaderRow20030();
                purpCd = s.Elements[0];

                refNum = s.Elements[1];
                relNum = s.Elements[2];
                
                drhst["Reference_No"] = s.Elements[1];
                drhst["Rel_Num"] = s.Elements[2];

                CultureInfo CI = new CultureInfo("en-US");
                string[] expectedFormats = new string[] { "yyMMdd", "yyyyMMdd" };
                DateTime relDt = DateTime.ParseExact(s.Elements[7], expectedFormats, CI, DateTimeStyles.NoCurrentDateDefault);
                drhst["Rel_Date_Po"] = relDt;

                if (TpId == "CHRY" || TpId == "CHRYAWT" || TpId == "CHRYGS" && (transType == "830"))
                {
                    modYr = s.Elements[2];
                    modYr = modYr.Substring(0, 1);    // take first number of release for modyr

                    if (modYr == "3")
                        modYr = "D";
                    if (modYr == "4")
                        modYr = "E";
                    if (modYr == "5")
                        modYr = "F";
                    if (modYr == "6")
                        modYr = "G";
                    if (modYr == "7")
                        modYr = "H";
                    if (modYr == "8")
                        modYr = "I";          // SAM 3/10/2016 WAS "8"
                    if (modYr == "9")
                        modYr = "J";          // SAM 3/10/2016 WAS "9"

                    if (modYr == "0")         // SAM 8/7/2018 Chry sending model years 8, 9, & 0 and were out of order.
                        modYr = "K";          //              Changed temporarly for now.
                    if (modYr == "1")
                        modYr = "L";
                    if (modYr == "2")
                        modYr = "M";

                    drhst["Mod_Yr"] = modYr;
                }

            }
        }

        private void ProcessBSS(Segment s)                      // SAM 12/11/2019 862
        {
            if (s.Elements.Length > 6)
            {
                DataRow dr    = CreateNewHeaderRow();
                DataRow drhst = CreateNewHeaderRow20030();
                purpCd = s.Elements[0];
                poNo   = s.Elements[6];

                refNum = s.Elements[1];
                relNum = s.Elements[6];

                drhst["Reference_No"] = s.Elements[1];
                drhst["Rel_Num"] = s.Elements[6];

                CultureInfo CI = new CultureInfo("en-US");
                string[] expectedFormats = new string[] { "yyMMdd", "yyyyMMdd" };
                DateTime relDt = DateTime.ParseExact(s.Elements[2], expectedFormats, CI, DateTimeStyles.NoCurrentDateDefault);
                drhst["Rel_Date_Po"] = relDt; 

            }
        }


        private void ProcessBSN(Segment s)                      // SAM 01/02/2024 856
        {
            if (s.Elements.Length > 1)
            {               
                DataRow drhst = CreateNewHeaderRow20056();
                purpCd = s.Elements[0];
                drhst["Reference_No"] = s.Elements[1];

                CultureInfo CI = new CultureInfo("en-US");
                string[] expectedFormats = new string[] { "yyMMdd", "yyyyMMdd" };
                DateTime relDt = DateTime.ParseExact(s.Elements[2], expectedFormats, CI, DateTimeStyles.NoCurrentDateDefault);
                drhst["Rel_Date_Po"] = relDt;
            }
        }
       

        private void ProcessBIG(Segment s)                      // SAM 11/27/2019 FOR ICI 810
        {
            if (s.Elements.Length > 1)
            {
                DataRow dr = CreateNewHeaderRow();
                DataRow drs = CreateNewSubRow(s);

                dr["INVCNMBR"] = s.Elements[1];

                drs["INVCNMBR"] = s.Elements[1];

                drs["Big_Po_No"] = s.Elements[3];

                if (s.Elements.Length > 6)
                    drs["Trans_Type"] = s.Elements[6];

                invDate = s.Elements[0].Trim();

                try
                {
                    CultureInfo CI = new CultureInfo("en-US");
                    string[] expectedFormats = new string[] { "yyMMdd", "yyyyMMdd" };
                    DateTime dateTime = DateTime.ParseExact(invDate, expectedFormats, CI, DateTimeStyles.NoCurrentDateDefault);
                    if (dateTime.Year < 1900)
                        dateTime = new DateTime(1900, 1, 1, dateTime.Hour, dateTime.Minute, dateTime.Second); // set default 1900

                    dr["INVODATE"] = dateTime;
                    drs["Invoice_Date"] = dateTime;
                }
                catch { }

                dr["Tp_Id"] = TpId;

                drs["Tp_Id"] = TpId;
                drs["Control_No"] = cntrlNo;        // from ISA

                drs["Rec_Date"]   = recvDt;         // from GS
                drs["Sender_Id"]  = sndrId;         // from GS
                drs["Rec_Id"]     = rcvrId;         // from GS
                drs["Version_No"] = versNo;         // from GS
                drs["Trans_Date"] = DateTime.Parse(recvDt.ToShortDateString());
                drs["Trans_Time"] = strRcvTm;                                       // recvTm;

                invNum = s.Elements[1];
            }
        }


//========================================== 820 SEGMENTS =======================================

        private void ProcessBPR(Segment s)              // SAM NEW 10/21/2020 ICI 820
        {
            if (s.Elements.Length > 1)
            {
                DataRow dr = CreateNewHeaderRow();
                
                dr["Handling_Code"]     = s.Elements[0];
                dr["Total_Payment_Amt"] = s.Elements[1];
                dr["Credit_Debit"]      = s.Elements[2];
                dr["Payment_Method"]    = s.Elements[3];

                if (s.Elements.Length > 15)
                    invDate = s.Elements[15].Trim();

                if (invDate != null && invDate.Length > 0)
                {
                    try
                    {
                        CultureInfo CI = new CultureInfo("en-US");
                        string[] expectedFormats = new string[] { "yyMMdd", "yyyyMMdd" };
                        DateTime dateTime = DateTime.ParseExact(invDate, expectedFormats, CI, DateTimeStyles.NoCurrentDateDefault);
                        if (dateTime.Year < 1900)
                            dateTime = new DateTime(1900, 1, 1, dateTime.Hour, dateTime.Minute, dateTime.Second); // set default 1900

                        dr["Check_Issue_Date"] = dateTime;
                    }
                    catch { }
                }
                
                dr["Tp_Id"] = TpId;
                dr["Control_No"] = cntrlNo;        // from ISA
                 
                dr["Rec_Date"]   = recvDt;         // from GS
                dr["Sender_Id"]  = sndrId;         // from GS
                dr["Rec_Id"]     = rcvrId;         // from GS
                dr["Version_No"] = versNo;         // from GS
                dr["Trans_Date"] = DateTime.Parse(recvDt.ToShortDateString());
                dr["Trans_Time"] = strRcvTm;                                       // recvTm;
                                
            }
        
        }
                


    //========================== 864 Processing ========================================

        private void ProcessBMG(Segment s)
        {
            DataRow drhst = CreateNewHeaderRow20030();
            purpCd = s.Elements[0];

        }


        private void ProcessMIT(Segment s)
        {
            if (s.Elements[0].Length > 0)
            {
                DataRow drdhst = CreateNewDetailRow20031(s);

                string msgId = s.Elements[0];
                drdhst["Message_Id_864"] = msgId;
                
            }
        }



        private void ProcessMSG(Segment s)
        {
            if (s.Elements[0].Length > 0)
            {
                DataRow drdhst = GetLastRowHist(DtlTbl);

                string msg = s.Elements[0];
                if (msg.Length > 80)
                    msg = msg.Substring(0, 80);

                drdhst["Message_864"] = msg;
                                
            }
        }


        //=================================================================

        private void ProcessTRN(Segment s)
        {
            if (s.Elements.Length > 2)
            {
                DataRow dr = LastHdrRow;

                dr["Check_No"] = s.Elements[1];
                dr["Company_Id"] = s.Elements[2];
                
            }
        }

        private void ProcessCUR(Segment s)
        {
            if (transType == "820")
            {
                if (s.Elements.Length > 1)
                {
                    DataRow dr = LastHdrRow;

                    dr["Currency"] = s.Elements[1];
                }
            }
        }

        private void ProcessRMR(Segment s)
        {
            if (transType == "820" && frstRMR == "N")       // if not the first RMR seg. then update record and create a new row.
            {
                UpdateEDI80820();
                
                var newRow = HdrTable.NewRow();                                                            // create new row for each RMR Invoice no.
                newRow.ItemArray = HdrTable.Rows[HdrTable.Rows.Count - 1].ItemArray.Clone() as object[];   // copy previous row to new row created
                HdrTable.Rows.Add(newRow);                                                                 // add new row to table

                DataRow dr = LastHdrRow;                                    // get new row added and modify fields

                decimal grossAmt = 0;
                decimal invAmt = decimal.Parse(s.Elements[3].Trim());
                if (s.Elements.Length > 4)
                    grossAmt = decimal.Parse(s.Elements[4].Trim());

                dr["Invoice_No"] = s.Elements[1];                           // replace with new invoice no
                dr["Total_Net_Inv_Amt"] = invAmt;
                dr["Gross_Inv_Amt"] = grossAmt;

            }
            else
            {                
                DataRow dr = LastHdrRow;                                    // first RMR segment

                decimal grossAmt = 0;
                decimal invAmt = decimal.Parse(s.Elements[3].Trim());
                if (s.Elements.Length > 4)
                    grossAmt = decimal.Parse(s.Elements[4].Trim());

                dr["Invoice_No"] = s.Elements[1];
                dr["Total_Net_Inv_Amt"] = invAmt;
                dr["Gross_Inv_Amt"] = grossAmt;
            }

            frstRMR = "N";
        }

        


//===================================================================================================


        private void ProcessBEG(Segment s)                      // sam for 850
        {
            if (s.Elements.Length > 4)
            {
                DataRow dr = CreateNewHeaderRow();

                dr["Document_Id"] = s.Elements[2].Trim();
                poNum = s.Elements[2].Trim();

                try
                {
                    CultureInfo CI = new CultureInfo("en-US");
                    string[] expectedFormats = new string[] { "yyMMdd", "yyyyMMdd" };
                    DateTime dateTime = DateTime.ParseExact(s.Elements[4].Trim(), expectedFormats, CI, DateTimeStyles.NoCurrentDateDefault);
                    if (dateTime.Year < 1900)
                        dateTime = new DateTime(1900, 1, 1, dateTime.Hour, dateTime.Minute, dateTime.Second); // set default 1900

                    dr["Create_Date"] = dateTime;

                }
                catch { }

            }
        }


        private void ProcessN1(Segment s)
        {
            prevSeg = s.Elements[0];        // sam - for N3/N4 segments

            if (s.Elements.Length > 3)
            {
                if (transType == "810")                     // SAM 11/27/2019 NEW FOR ICI 810
                {
                    DataRow dr = LastHdrRow;
                    DataRow drs = LastSubRow;

                    if (s.Elements[0] == "SE")
                    {
                        drs["Selling_Party_Name"] = s.Elements[1].Trim();
                        drs["Selling_Party_Id"] = s.Elements[3].Trim();
                    }

                    if (s.Elements[0] == "ST")
                    {
                        drs["Ship_To_Name"] = s.Elements[1].Trim();
                        drs["Ship_To"] = s.Elements[3].Trim();

                        dr["Ship_To"] = s.Elements[3].Trim();

                    }

                    if (s.Elements[0] == "SU")
                    {
                        drs["Supplier_Name"] = s.Elements[1].Trim();
                        drs["Supplier_Code"] = s.Elements[3].Trim();
                    }

                }
                else
                {
                    if (transType == "856")
                    {
                        DataRow dr = LastHdrRow;
                        DataRow drhst = GetLastRowHist(HdrTbl56);

                        if (s.Elements[0] == "ST")
                        {
                            string stName = s.Elements[1].Trim();       // ship to name
                            if (stName.Length > 35)
                                stName = stName.Substring(0, 35);       // sam 9/3/2015 if longer than field then only take first 35.

                            if (s.Elements[3].Trim().Length > 0)        // if Ship_To code exists in Elem 4
                            {
                                dr["Plant"] = s.Elements[3].Trim();
                                dr["Ship_To_Name"] = stName;            // sam 9/3/2015

                                drhst["Mfg_Plant"] = s.Elements[3].Trim();
                            }
                            else
                            {                                           // SAM 10/1/2013 Per Mike.
                                string stPlnt = s.Elements[1].Trim();   // if ST*04 "ship to" is missing then
                                if (stPlnt.Length > 20)                 // write the ship-to-name for the shipto
                                    stPlnt = stPlnt.Substring(0, 20);   // because HON03 is not sending a ST*04 element.

                                dr["Plant"] = stPlnt;
                                dr["Ship_To_Name"] = stName;            // sam 9/3/2015
                            }
                        }

                        if (s.Elements[0] == "SU")
                        {
                            dr["Supplier"] = TpId;
                            drhst["Supplier_Code"] = s.Elements[3].Trim();
                            drhst["Supplier_Name"] = s.Elements[1].Trim();
                        }

                        if (s.Elements[0] == "SF")
                        {
                            dr["Ship_From_Name"]    = s.Elements[1].Trim();
                            drhst["Ship_From_Name"] = s.Elements[1].Trim();
                        }
                    }
                    else
                    {
                        if (transType == "820")
                        {
                            DataRow dr = LastHdrRow;

                            if (s.Elements[0] == "PR")
                            {
                                dr["Payer_Name"] = s.Elements[1].Trim();
                                dr["Payer_Code"] = s.Elements[3].Trim();
                            }

                            if (s.Elements[0] == "PE")
                            {
                                dr["Payee_Name"] = s.Elements[1].Trim();
                                dr["Payee_Code"] = s.Elements[3].Trim();
                            }

                        }
                        else if (transType == "850")
                        {
                            DataRow dr  = GetLastRow(HdrTable);
                            DataRow drd = GetLastRow(DtlTable);
                            
                            if (s.Elements[0] == "ST")
                            {
                                shpTo = s.Elements[3].Trim();  // sam - save ship to from detail of 830 & 850 for header
                                                                
                                if (hdrDtl == "H")
                                {
                                    dr["Ship_To"] = s.Elements[3].Trim();
                                    dr["Ship_To_Name"] = s.Elements[1].Trim();
                                }
                                else
                                {
                                    if (TpId == "HONDA" || TpId == "HONDATV")           // sam added 02/28/2022
                                        dr["Ship_To_Name"] = s.Elements[1].Trim();
                                    
                                    drd["Ship_To"]      = s.Elements[3].Trim();
                                    drd["Ship_To_Name"] = s.Elements[1].Trim();
                                }

                                // Sam 03/11/2011 - add subTable here to write to EDI850TM from HONDA 850 PO's.
                                // Sam - for Honda Only - data comes from SCH segment which is processed before
                                //       the N1*ST segment on HONDA 850 file.

                                if (TpId == "HONDA" || TpId == "HONDATV")
                                {
                                    CreateNewSubRow(s);

                                    LastSubRow["Ship_Date"] = new DateTime(LastSCHDate.Year, LastSCHDate.Month, LastSCHDate.Day, 0, 0, 0);
                                    LastSubRow["TIME1"] = new DateTime(1900, 1, 1, SCHTime.Hour, SCHTime.Minute, 0);
                                    LastSubRow["Seq_Num"] = GetSeqNo();
                                    LastSubRow["Ship_Quantity"] = SCHQty;
                                    LastSubRow["Po_No"] = drd["Po_No"];
                                }
                                
                            }


                            if (s.Elements[0] == "SU")
                            {
                                supplr = s.Elements[3].Trim();                  // sam 9/26/2018

                                dr["Supplier_Code"] = s.Elements[3].Trim();
                                dr["Supplier_Name"] = s.Elements[1].Trim();
                            }
                                                        
                            if (s.Elements[0] == "SN")              // sam - store no...for 850 retail EDI 7/30/2009
                                dr["Store_No"] = s.Elements[3].Trim();

                            if (s.Elements[0] == "BY" && HdrTable.TableName == "EDI850HD")    // sam - buyer code 850 retail
                                dr["Buyer_Cd"] = s.Elements[3].Trim();
                                                        
                            if (s.Elements[0] == "SF")
                                dr["Ship_From"] = s.Elements[3].Trim();

                            if (s.Elements[0] == "BT")
                                dr["Bill_To"] = s.Elements[3].Trim();

                            if (s.Elements[0] == "MA")
                                dr["Ultimate_Dest"] = s.Elements[3].Trim();

                            if (s.Elements[0] == "IC")
                                dr["Int_Consignee"] = s.Elements[3].Trim();

                            if (s.Elements[0] == "16" && (s.Elements[2] == "6" || s.Elements[2] == "98")) // sam 830/846/850 - header
                            {
                                dr["Plant_Id"] = s.Elements[3].Trim();
                                
                                string pnm = s.Elements[1].Trim();      // SAM 1/30/2022 max length is 25 for field name
                                if (pnm.Length > 25)                    // sam 1/30/2022..
                                    pnm = pnm.Substring(0, 25);

                                dr["Plant_Name"] = pnm;                 // sam 1/30/2022

                                if (transType == "846")
                                    dr["Mfg_Plant"] = s.Elements[3].Trim();
                            }

                        }
                        else
                        {
                            DataRow dr     = GetLastRow(HdrTable);
                            DataRow drd    = GetLastRow(DtlTable);

                            DataRow drhst  = GetLastRowHist(HdrTbl);        // SAM EDI20030 History header
                            DataRow drdhst = GetLastRowHist(DtlTbl);        // SAM EDI20031 History detail
                                                                                                   
                           
                            if (s.Elements[0] == "ST")
                            {
                                shpTo = s.Elements[3].Trim();  // sam - save ship to from detail of 830 & 850 for header
                                                                                              
                                // Sam - 5/25/2010 the following "if" statement is for chrysler/OMMC TP's.
                                // it is used for storing the Plant-Extension (N1*ST) from the 830/862 detail.
                                // No current "Plant_Extension" field is available, so I used the Plant_Code field
                                // in EDI40050 to store this info. Will check for it in the Overlays.

                                if (TpId == "CHRY" || TpId == "CHRYAWT" || TpId == "CHRYGS" || TpId == "OMMC" || TpId == "OMMCGS")
                                {
                                    if (transType == "862" && hdrDtl == "D")
                                        drd["Plant_Code"] = s.Elements[3].Trim();
                                }
                                
                                if (hdrDtl == "H")
                                {                                                                                
                                    dr["Mfg_Plant"]    = s.Elements[3].Trim();
                                    drhst["Mfg_Plant"] = s.Elements[3].Trim();
                                }
                                else
                                {
                                    if (hdrDtl == "D" && transType == "830")                // Sam 9/21/2018 chrysler 830 N1*ST segment is after LIN in detail.
                                    {
                                        dr["Mfg_Plant"]     = s.Elements[3].Trim();
                                        drhst["Mfg_Plant"]  = s.Elements[3].Trim();
                                        drdhst["Mfg_Plant"] = s.Elements[3].Trim();

                                        if (drd["Mfg_Plant"].ToString().Trim().Length == 0)
                                        {
                                            drd["Mfg_Plant"]    = s.Elements[3].Trim();
                                          //drdhst["Mfg_Plant"] = s.Elements[3].Trim();
                                        }
                                    }
                                }
                            }


                            if (s.Elements[0] == "SU")
                            {
                                supplr = s.Elements[3].Trim();                  // sam 9/26/2018

                                dr["Supplier_Code"] = s.Elements[3].Trim();
                                dr["Supplier_Name"] = s.Elements[1].Trim();

                                drhst["Supplier_Code"] = s.Elements[3].Trim();
                            }

                            if (s.Elements[0] == "MI" || s.Elements[0] == "SI")
                            {                                
                                mtrlIss = s.Elements[3].Trim();                 // sam 9/26/2018
                                dr["Rlse_Issuer"] = s.Elements[3].Trim();
                            }
                                                                                                               
                            if (s.Elements[0] == "BY" && HdrTable.TableName == "EDI40040")    // sam - 12/3/2014 buyer code 830 Modine
                                dr["Plant_Id"] = s.Elements[3].Trim();

                            if (s.Elements[0] == "SF")
                            {
                                drhst["Supplier_Code"] = s.Elements[3].Trim();      // some TP don't send N1*SU

                                dr["Ship_From"] = s.Elements[3].Trim();
                            }
                            if (s.Elements[0] == "BT")
                                dr["Bill_To"] = s.Elements[3].Trim();

                            if (s.Elements[0] == "MA")
                                dr["Ultimate_Dest"] = s.Elements[3].Trim();

                            if (s.Elements[0] == "IC")
                                dr["Int_Consignee"] = s.Elements[3].Trim();

                            if (s.Elements[0] == "16" && (s.Elements[2] == "6" || s.Elements[2] == "98")) // sam 830/846/850 - header
                            {
                                dr["Plant_Id"]      = s.Elements[3].Trim();
                                drhst["Plant_Id"]   = s.Elements[3].Trim();
                                drhst["Plant_Name"] = s.Elements[1].Trim();

                                string pnm = s.Elements[1].Trim();      // SAM 1/30/2022 max length is 25 for field name
                                if (pnm.Length > 25)                    // sam 1/30/2022..
                                    pnm = pnm.Substring(0, 25);

                                dr["Plant_Name"] = pnm;                 // sam 1/30/2022

                                if (transType == "846")
                                    dr["Mfg_Plant"] = s.Elements[3].Trim();
                            }
                        }
                    }
                }
            }
            else
            {
                if (TpId == "TOYOTA" && s.Elements.Length > 1 && s.Elements[0] == "MI")
                {
                    DataRow dr    = CreateNewHeaderRow();
                    DataRow drhst = CreateNewHeaderRow20030();

                    string mi = s.Elements[1].Trim();

                    if (mi == "TMMK")
                        shpTo = "161955380";
                    else if (mi == "TMMI")
                        shpTo = "002121064";
                    else if (mi == "TMMTX")
                        shpTo = "170114776";
                    else if (mi == "TMMMS")
                        shpTo = "808369495";
                    else if (mi == "TABC" || mi == "TABCI")
                        shpTo = "071890305";
                    else if (mi == "TMMW" || mi == "TMMWV")
                        shpTo = "965703366";
                    else if (mi == "TMAL" || mi == "TMMAL")
                        shpTo = "107978962";
                    else if (mi == "TMMBC")
                        shpTo = "812678378";
                    else if (mi == "TMMGT")
                        shpTo = "812821996";
                    else if (mi == "TMMNA")
                        shpTo = "961659588";

                    dr["Mfg_Plant"] = shpTo;
                    drhst["Mfg_Plant"] = shpTo;

                    //DataRow drd = GetLastRow(DtlTable);         // sam 

                }
            }
        }


        private void ProcessN3(Segment s)
        {
            if (transType == "810")             // SAM NEW 11/27/2019 FOR ICI 810
            {
                DataRow drs = LastSubRow;

                if (prevSeg == "SE")
                {
                    drs["Seller_Address"] = s.Elements[0].Trim();
                }

                if (prevSeg == "ST")
                {
                    drs["Ship_To_Address"] = s.Elements[0].Trim();
                }

                if (prevSeg == "SU")
                {
                    drs["Supplier_Address"] = s.Elements[0].Trim();
                }
            }
            else
            {
                if (s.Elements.Length > 0)
                {
                    if (transType == "856")
                    {
                        if (prevSeg == "ST")
                        {
                            LastHdrRow["Ship_To_Address1"] = s.Elements[0].Trim();
                            if (s.Elements.Length > 1)
                                LastHdrRow["Ship_To_Address2"] = s.Elements[1].Trim();
                        }
                        if (prevSeg == "SF")
                        {
                            LastHdrRow["Ship_From_Address1"] = s.Elements[0].Trim();
                            if (s.Elements.Length > 1)
                                LastHdrRow["Ship_From_Address2"] = s.Elements[1].Trim();
                        }
                    }
                    else
                    {
                        DataRow dr = CreateNewHeaderRow();
                        DataRow drd = GetLastRow(DtlTable);         // sam 

                        if (prevSeg == "ST")
                        {
                            if (transType == "850")
                            {
                                if (hdrDtl == "H")
                                {
                                    dr["Ship_To_Addr1"] = s.Elements[0].Trim();
                                    if (s.Elements.Length > 1)
                                        dr["Ship_To_Addr2"] = s.Elements[1].Trim();
                                }
                                else
                                {
                                    if (TpId == "HONDA" || TpId == "HONDATV")           // sam added 02/28/2022
                                    {
                                        DataRow drh = GetLastRow(HdrTable);
                                        drh["Ship_To_Addr1"] = s.Elements[0].Trim();
                                    }
                                    
                                    drd["Ship_To_Addr1"] = s.Elements[0].Trim();
                                    if (s.Elements.Length > 1)
                                        drd["Ship_To_Addr2"] = s.Elements[1].Trim();
                                }
                            }
                            else
                            {
                                dr["Ship_To_Addr1"] = s.Elements[0].Trim();
                                if (s.Elements.Length > 1)
                                    dr["Ship_To_Addr2"] = s.Elements[1].Trim();
                            }
                        }
                    }
                }
            }
        }

        private void ProcessN4(Segment s)
        {
            if (transType == "810")             // SAM NEW 11/27/2019 FOR ICI 810
            {
                DataRow drs = LastSubRow;

                if (prevSeg == "SE")
                {
                    drs["Seller_City"] = s.Elements[0].Trim();
                    drs["Seller_State"] = s.Elements[1].Trim();
                    drs["Seller_Zip"] = s.Elements[2].Trim();

                    if (s.Elements.Length > 3)
                        drs["Seller_Country"] = s.Elements[3].Trim();
                }

                if (prevSeg == "ST")
                {
                    drs["Ship_To_City"] = s.Elements[0].Trim();
                    drs["Ship_To_State"] = s.Elements[1].Trim();
                    drs["Ship_To_Zip"] = s.Elements[2].Trim();

                    if (s.Elements.Length > 3)
                        drs["Ship_To_Country"] = s.Elements[3].Trim();

                }

                if (prevSeg == "SU")
                {
                    drs["Supplier_City"] = s.Elements[0].Trim();
                    drs["Supplier_State"] = s.Elements[1].Trim();
                    drs["Supplier_Zip"] = s.Elements[2].Trim();

                    if (s.Elements.Length > 3)
                        drs["Supplier_Country"] = s.Elements[3].Trim();
                }
            }
            else
            {
                if (s.Elements.Length > 3)
                {
                    if (transType == "856")
                    {
                        if (prevSeg == "ST")
                        {
                            DataRow dr = LastHdrRow;
                            dr["Ship_To_City"] = s.Elements[0].Trim();
                            dr["Ship_To_State"] = s.Elements[1].Trim();
                            dr["Ship_To_Zip"] = s.Elements[2].Trim();
                            dr["Ship_To_Country"] = s.Elements[3].Trim();
                        }
                        if (prevSeg == "SF")
                        {
                            DataRow dr = LastHdrRow;
                            dr["Ship_From_City"] = s.Elements[0].Trim();
                            dr["Ship_From_State"] = s.Elements[1].Trim();
                            dr["Ship_From_Zip"] = s.Elements[2].Trim();
                            dr["Ship_From_Country"] = s.Elements[3].Trim();
                        }
                    }
                }
            }
        }


        private void ProcessFOB(Segment s)          // sam - for 850 retail EDI
        {
            if (transType == "850")
            {
                if (s.Elements.Length > 0)
                    LastHdrRow["Pay_Method"] = s.Elements[0].Trim();
            }
        }




        private void ProcessN116(Segment s)
        {
            if (s.Elements.Length > 3)
            {
                DataRow dr = GetLastRow(DtlTable);             //  (edi40050);
                if (s.Elements[0] == "16" && s.Elements[2] == "92")      // sam honda 846 - detail
                    dr["IA_Parent_Plant_Id"] = s.Elements[3].Trim();
            }
        }


    //=========================================================================================================

        private void ProcessNAD(Segment s)
        {
            if (s.Elements.Length > 1)
            {
                DataRow dr = CreateNewHeaderRow();
                DataRow drhst = GetLastRowHist(HdrTbl);

                if (s.Elements[0] == "ST")
                {
                    drhst["Mfg_Plant"] = s.Elements[1].Split(new char[] { ':' })[0];

                    if (TpId == "GM" || TpId == "GMAWT" || TpId == "GMCLS" || TpId == "GM_LIOHO" || TpId == "GM_LIUFENG")     // sam 11/09/2011 prefixes
                    {
                        if (TpId == "GMCLS")
                            dr["Mfg_Plant"] = "S" + s.Elements[1].Split(new char[] { ':' })[0];   // SINTZ GM
                        else if (TpId == "GMAWT")
                            dr["Mfg_Plant"] = "A" + s.Elements[1].Split(new char[] { ':' })[0];   // AWT GM
                        else if (supCode == "000202388")
                            dr["Mfg_Plant"] = "O" + s.Elements[1].Split(new char[] { ':' })[0];   // SAM FOR FEBLO 1/4/2021 GM_LIOHO
                        else if (supCode == "000202389")
                            dr["Mfg_Plant"] = "U" + s.Elements[1].Split(new char[] { ':' })[0];   // SAM FOR FEBLO 1/4/2021 GM_LIUFENG
                        else
                            dr["Mfg_Plant"] = "G" + s.Elements[1].Split(new char[] { ':' })[0];   // ABB GM
                        
                    }
                    else
                    {
                        if (TpId == "NEXTEERJY")
                            dr["Mfg_Plant"] = s.Elements[1].Split(new char[] { ':' })[0] + "J";
                        else
                            dr["Mfg_Plant"] = s.Elements[1].Split(new char[] { ':' })[0];
                    }

                }


                if (s.Elements[0] == "CN")              // sam 3/12/12 factory/plant for V.W. DELFOR
                    dr["Mfg_Plant"] = s.Elements[1].Split(new char[] { ':' })[0];

                if (s.Elements[0] == "SU")
                {
                    supCode = s.Elements[1].Split(new char[] { ':' })[0];
                    dr["Supplier_Code"] = s.Elements[1].Split(new char[] { ':' })[0];

                    drhst["Supplier_Code"] = s.Elements[1].Split(new char[] { ':' })[0];
                    rcvrId = s.Elements[1].Split(new char[] { ':' })[0];
                }

                if (s.Elements[0] == "SF")
                    dr["Ship_From"] = s.Elements[1].Split(new char[] { ':' })[0];

                if (s.Elements[0] == "MI" || s.Elements[0] == "SI")
                {
                    dr["Rlse_Issuer"]   = s.Elements[1].Split(new char[] { ':' })[0];
                    drhst["Mfg_Source"] = s.Elements[1].Split(new char[] { ':' })[0];
                    sndrId = s.Elements[1].Split(new char[] { ':' })[0];
                }
                if (s.Elements[0] == "OB")
                    dr["Ordered_By"] = s.Elements[1].Split(new char[] { ':' })[0];

                if (s.Elements[0] == "UD")
                    dr["Ultimate_Dest"] = s.Elements[1].Split(new char[] { ':' })[0];

            }
        }


        // SAM NEW 11/27/2019 FOR ICI 810

        private void ProcessITD(Segment s)
        {
            if (transType == "810")
            {
                if (s.Elements.Length > 6)
                {
                    DataRow dr = LastHdrRow;
                    DataRow drs = LastSubRow;

                    string discdt = s.Elements[3].Trim();
                    string netduedt = s.Elements[5].Trim();

                    try
                    {
                        CultureInfo CI = new CultureInfo("en-US");
                        string[] expectedFormats = new string[] { "yyMMdd", "yyyyMMdd" };
                        DateTime dateTime = DateTime.ParseExact(discdt, expectedFormats, CI, DateTimeStyles.NoCurrentDateDefault);
                        if (dateTime.Year < 1900)
                            dateTime = new DateTime(1900, 1, 1, dateTime.Hour, dateTime.Minute, dateTime.Second); // set default 1900

                        dr["DISCDATE"] = dateTime;
                        drs["Terms_Disc_Due_Date"] = dateTime;                              // ITD04
                    }
                    catch { }


                    try
                    {
                        CultureInfo CI = new CultureInfo("en-US");
                        string[] expectedFormats = new string[] { "yyMMdd", "yyyyMMdd" };
                        DateTime dateTime = DateTime.ParseExact(netduedt, expectedFormats, CI, DateTimeStyles.NoCurrentDateDefault);
                        if (dateTime.Year < 1900)
                            dateTime = new DateTime(1900, 1, 1, dateTime.Hour, dateTime.Minute, dateTime.Second); // set default 1900

                        drs["Terms_Net_Due_Date"] = dateTime;                              // ITD06
                    }
                    catch { }


                    if (s.Elements[2].Trim().Length > 0)
                    {
                        decimal prcnt = decimal.Parse(s.Elements[2].Trim());
                        dr["Discount_Percent"] = prcnt;
                        drs["Terms_Disc_Pcnt"] = prcnt;                                     // ITD03
                    }


                    if (s.Elements.Length > 4 && s.Elements[4].Trim().Length > 0)
                        drs["Terms_Disc_Days_Due"] = s.Elements[4].Trim();                  // ITD05

                    if (s.Elements.Length > 6 && s.Elements[6].Trim().Length > 0)
                        drs["Terms_Net_Days"] = s.Elements[6].Trim();                       // ITD07

                    if (s.Elements.Length > 7 && s.Elements[7].Trim().Length > 0)
                    {
                        string dscamt = s.Elements[7].Trim();
                        int leng = dscamt.Length;
                        dscamt = dscamt.Substring(0, leng - 2) + "." + dscamt.Substring(leng - 2);

                        drs["Terms_Disc_Amount"] = decimal.Parse(dscamt);                   // ITD08

                    }

                    if (s.Elements.Length > 10)
                    {
                        dr["Discount_Desc"] = s.Elements[11].Trim();
                        drs["Terms_Description"] = s.Elements[11].Trim();                    // ITD12
                    }

                    //dr["Discount_Allowable"] = "";

                }
            }
        }


        private void ProcessIT1(Segment s)
        {
            if (transType == "810")
            {
                hdrDtl = "D";

                DataRow dr = CreateNewDetailRow(s);
                DataRow drs = LastSubRow;

                if (s.Elements.Length > 6)
                {
                    dr["QTYSHPPD"] = s.Elements[1].Trim();
                    dr["Qty_Uom"] = s.Elements[2].Trim();
                    dr["UNITPRCE"] = s.Elements[3].Trim();
                    dr["Up_Uom"] = s.Elements[4].Trim();
                    dr["Part_Number"] = s.Elements[6].Trim();
                    
                    string qty1 = s.Elements[1].Trim();
                    string uprc = s.Elements[3].Trim();

                    drs["Qty_Invoiced"] = decimal.Parse(qty1);
                    drs["Uom"] = s.Elements[2].Trim();
                    drs["Unit_Price"] = decimal.Parse(uprc);
                    drs["Up_Uom"] = s.Elements[4].Trim();
                    drs["Part_Number"] = s.Elements[6].Trim();
                    
                }
            }

            if (transType == "820")
            {                
                DataRow dr = LastHdrRow;
                
                if (s.Elements.Length > 3)
                {                    
                    string qty1 = s.Elements[1].Trim();
                    string uprc = s.Elements[3].Trim();

                    dr["Remit_Line_No"]    = s.Elements[0];
                    dr["Remit_Qty"]        = decimal.Parse(qty1);
                    dr["Remit_Uom"]        = s.Elements[2].Trim();
                    dr["Remit_Unit_Price"] = decimal.Parse(uprc);
                    
                    if (s.Elements.Length > 4)
                        dr["Remit_Up_Uom"]     = s.Elements[4].Trim();

                    if (s.Elements.Length > 7)
                        dr["Part_Number"] = s.Elements[6].Trim();               // sam new 7/28/2021
                }
            }
        }



        private void ProcessTDS(Segment s)
        {
            if (transType == "810")
            {
                if (s.Elements.Length > 0)
                {
                    DataRow dr = LastHdrRow;
                    DataRow drs = LastSubRow;

                    dr["Invoice_Total"] = s.Elements[0].Trim();
                                        
                    string ttlamt = s.Elements[0].Trim();

                    if (!ttlamt.Contains("."))                  // SAM 8/2/2023 if total amount does NOT contain a decimal place
                    {
                        int leng = ttlamt.Length;
                        ttlamt = ttlamt.Substring(0, leng - 2) + "." + ttlamt.Substring(leng - 2);
                    }

                    drs["Total_Inv_Amount"] = decimal.Parse(ttlamt);

                    invTotal = s.Elements[0].Trim();

                }
            }
        }

        private void ProcessSAC(Segment s)
        {
            if (transType == "810")
            {
                if (s.Elements.Length > 14)
                {
                    DataRow dr = LastHdrRow;
                    DataRow drs = LastSubRow;

                    dr["Allow_Chrg_Code"] = s.Elements[1].Trim();
                    dr["Allow_Chrg_Amount"] = s.Elements[4].Trim();
                    dr["Allow_Chrg_Desc"] = s.Elements[14].Trim();

                    allowCd = s.Elements[1].Trim();
                    allowAmt = s.Elements[4].Trim();
                    allowDesc = s.Elements[14].Trim();


                    string sacamt = "";
                    for (int i = 1; i < 8; i++)
                    {
                        if (LastSubRow["Indicator_Type_" + i.ToString()].ToString().Trim() == "")
                        {
                            int leng = allowAmt.Length;
                            sacamt = allowAmt.Substring(0, leng - 2) + "." + allowAmt.Substring(leng - 2);

                            drs["Indicator_Type_" + i.ToString()] = s.Elements[0].Trim();
                            drs["Sac_Code_" + i.ToString()] = s.Elements[1].Trim();
                            drs["Sac_Amount_" + i.ToString()] = decimal.Parse(sacamt);
                            drs["Sac_Desc_" + i.ToString()] = s.Elements[14].Trim();

                            i = 9;      // exit loop
                        }
                    }


                }
            }
        }

        // SAM - END OF MODS....


        //-----------------------------------------------------------------------------------------------

        private void ProcessLIN(Segment s)
        {
            hdrDtl = "D";      // sam set flag to "D" if in detail segment
                        
            if (transType == "856")
            {                
                DataRow dr = CreateNewHeaderRow(s);
                DataRow drdhst = CreateNewDetailRow20057(s);

                string id = string.Empty;
                for (int i = 0; i < s.Elements.Length; i++)
                {
                    string elem = s.Elements[i].Trim();
                    if (i % 2 != 0)                     // all odd numbers for 'i' will NOT be zero
                        id = elem;                      // all even numbers will be zero
                    else
                    {
                        if (i != 0)
                        {
                            if (id != string.Empty)
                            {
                                if (id == "BP")
                                {
                                    prtNum = elem;
                                    dr["Cust_Part_Num"] = elem;
                                    drdhst["Part_Number"] = elem;
                                }

                                if (id == "VO")
                                {
                                    voNum = elem;
                                    dr["Vendor_Order"] = elem;
                                    drdhst["Vendor_Order_No"] = elem;
                                }

                                if (id == "GC")
                                {
                                    dr["Type"] = elem;
                                    drdhst["Grade_Code"] = elem;
                                }

                                if (id == "EC")
                                {
                                    echg = elem;
                                    drdhst["Eng_Change"] = elem;
                                }

                                id = string.Empty;
                            }
                        }
                    }
                }
            }
            else
            {                
                if (transType == "830" && frstLin == "N" && (TpId == "CHRY" || TpId == "CHRYAWT" || TpId == "CHRYGS"))
                {
                    DataRow drh = CreateNewHeaderRow(s);

                    drh["Supplier_Code"] = supplr;
                    drh["Rlse_Issuer"] = mtrlIss;
                }

                if (transType == "830" && (TpId == "CHRY" || TpId == "CHRYAWT" || TpId == "CHRYGS"))
                {
                    if (s.Elements.Length > 4)
                    {
                        if (s.Elements[3].Trim() == "PO")
                            poNum = s.Elements[4].Trim();
                    }
                }

                DataRow dr = CreateNewDetailRow(s);               // EDI40050

                DataRow drhst = LstHdRow;                         // sam get the last header row EDI20030 on the first LIN.
                if (frstLin == "N")                               // sam 3/13/2026 create a new header row for each LIN after the 1st one has been processed.
                    drhst = CreateNewHeaderRow20030(s);           // sam 3/13/2026 add Part_Number to header table per mike. Was LstHdRow;
                
                DataRow drdhst = CreateNewDetailRow20031(s);
                

                if ((TpId == "HONDA" || TpId == "HONDATV") && transType == "862")           // SAM add 10/19/2023 to know if record is from 862 or 850 file.
                    dr["Plant_Code"] = "S";
                   

                string id = string.Empty;
                for (int i = 0; i < s.Elements.Length; i++)
                {
                    string elem = s.Elements[i].Trim();
                    if (i % 2 != 0)
                        id = elem;
                    else
                    {
                        if (i == 0)
                        {
                            dr["Line_No"] = elem;

                            if (TpId == "HONDA" || TpId == "HONDATV")
                                dr["IA_Seq_No"] = elem;                 // sam for honda 846 12/22/16
                        }
                        else
                        {
                            if (id != string.Empty)
                            {
                                if (id == "BP")
                                {
                                    prtNum = elem;                                    // sam 9/6/2019 for CALSONIC Barcode
                                    dr["Part_Number"] = elem;
                                
                                    drdhst["Part_Number"] = elem;
                                    drhst["Part_Number"]  = elem;           // sam 3/13/2026 added Part_Number to header table EDI20030 per Mike
                                    
                                    if (TpId == "HYUNDAI" && transType == "862")      // SAM 12/11/2019 ICI HYUNDAI 862 - poNo comes from BSS Segment.
                                    {
                                        dr["Po_No"] = poNo;
                                        drdhst["Po_No"] = poNo;
                                    }
                                }

                                if (id == "PO")
                                {
                                    poNum = elem;
                                    dr["Po_No"] = elem;
                                    drdhst["Po_No"] = elem;
                                }
                                if (id == "EC")
                                {
                                    dr["Eng_Change"] = elem;
                                    drdhst["Eng_Change"] = elem;
                                }
                                if (id == "PL")                     // SAM added new 5/6/2010 (used by BENT)
                                {
                                    dr["Po_Line_No"] = elem;
                                    drdhst["Po_Line_No"] = elem;
                                }
                                if (id == "RN")                     // SAM 5/6/2010 (used by BENTELER)
                                {
                                    dr["Release_No"] = elem;
                                    drdhst["Release_No"] = elem;
                                }
                                if (id == "RC")                       // SAM TOYOTA
                                {
                                    dr["Beg_Kb_No"] = elem;
                                    dr["End_Kb_No"] = elem;
                                    drdhst["Kanban_No"] = elem;
                                }

                                if (id == "ZZ")                     // SAM 10/21/2019 FOR TOYOTA
                                    drdhst["Order_Type"] = elem;

                                if (id == "ON")
                                {
                                    dr["Order_No"] = elem;
                                    drdhst["Order_No"] = elem;
                                }

                                if (id == "L1")
                                {
                                    dr["Project_No"] = elem;
                                    drdhst["Project_No"] = elem;

                                }
                                if (id == "PD")
                                {
                                    dr["Part_Descr"] = elem;
                                    drdhst["Part_Desc"] = elem;
                                }
                                if (id == "PR")                     // sam 1/18/2011 new for Isuzu
                                    dr["Project_No"] = elem;        // Process_No, using Project_No field.

                                if (id == "VP")                         // Sam 9/20/2018 new for CHRYSLER to include Vendors part number on barcode labels.
                                    dr["Sub_Route_No"] = elem;          // comes on the 830 LIN segment.

                                if (id == "KK")
                                {
                                    dr["GBM_Code"] = elem;              // SAM 4/14/20 for Hyundai barcode "Broadcast Code" - storing in GBM_Code field
                                    drdhst["Broadcast_Code"] = elem;    // because broadcast field not available. From 830.
                                }

                                id = string.Empty;
                            }
                        }
                    }
                }
            }
            frstLin   = "N";      // sam 9/25/2018 set to "N" after the first LIN has been processed.
            frstFst   = "Y";      // reset after every LIN segment.
            frstRefSe = "Y";      // reset after every LIN
            frstHLi   = "Y";      // reset after every LIN
        }


        private void ProcessPO1(Segment s)
        {
            hdrDtl = "D";           // sam set flag to "D" if in detail section            

            DataRow dr = CreateNewDetailRow(s);

            string id = string.Empty;
            for (int i = 0; i < s.Elements.Length; i++)
            {
                string elem = s.Elements[i].Trim();
                if (i % 2 != 0)
                    id = elem;
                else
                {
                    if (i == 0)
                    {
                        //if (transType != "850")             // SAM 3/11/2011 remmed line and replaced
                        if (transType == "850")             // with this. ???
                            dr["Po_No"] = elem;

                    }
                    else
                    {
                        if (id != string.Empty)
                        {
                            if (id == "BP" || id == "IN")
                                dr["Part_Number"] = elem;
                            if (id == "EC" || id == "BE")
                                dr["Eng_Change"] = elem;
                            if (id == "PD")
                                dr["Part_Desc"] = elem;
                            if (id == "L1")
                                dr["Project_No"] = elem;

                            if (id == "UP")
                                dr["UPC_Prod_Cd"] = elem;
                            if (id == "UA")
                                dr["UPC_Case_Cd"] = elem;
                            if (id == "EN")
                                dr["EAN_Cd"] = elem;
                            if (id == "UK")
                                dr["GTIN_Cd"] = elem;
                            if (id == "VP" || id == "VN")
                                dr["Vendors_Item_No"] = elem;
                            if (id == "SZ" || id == "IZ")
                                dr["Buyers_Size_Cd"] = elem;
                            if (id == "VE" || id == "BO")
                                dr["Buyers_Color_Cd"] = elem;
                            if (id == "VA")
                                dr["Style_No"] = elem;

                            id = string.Empty;
                        }
                    }
                }
            }
        }

        private void ProcessPCI(Segment s)
        {
            DataRow dr = CreateNewDetailRow(s);
            if (s.Elements.Length > 3)
            {
                string pciElem1 = s.Elements[1].Trim();             // sam 9/5/12 to check length of fields
                if (pciElem1 != null && pciElem1.Length > 25)       // some are longer than 25 so was 
                    pciElem1 = pciElem1.Substring(0, 25);           // getting error. Take first 25 only.

                string z = s.Elements[3].Split(new char[] { ':' })[0].ToLower();
                if (dr.Table.Columns.Contains("Pci_" + z))
                    dr["Pci_" + z] = pciElem1;            // s.Elements[1].Trim();  // "Pci_11z" - "Pci_17z"
            }
            else
            {
                if (s.Elements.Length > 1)              // sam added else for V.W. only has 2 elements
                {
                    string[] sub = s.Elements[1].Split(new char[] { ':' });

                    if (sub.Length > 0)
                    {
                        dr["P_Lane_No"] = sub[0];
                        dr["Supermarket_Handling_Cd"] = sub[1];
                        dr["Internal_Route_No"] = sub[2];
                        dr["Delivery_Location"] = sub[3];
                    }
                }
            }
        }

    //============================================================================== EDIFACT

        private void ProcessLIN1(Segment s)
        {
            hdrDtl = "D";      // sam set flag to "D" if in detail segment

            DataRow dr = CreateNewDetailRow(s);
            DataRow drdhst = CreateNewDetailRow20031(s);

            if (s.Elements.Length > 0)
                dr["Line_No"] = s.Elements[0].Trim();

            if (s.Elements.Length > 2)
            {
                string[] sub = s.Elements[2].Split(new char[] { ':' });
                if (sub.Length > 1 && sub[1] == "IN")
                {
                    dr["Part_Number"]     = sub[0];
                    drdhst["Part_Number"] = sub[0];
                    prtNum = sub[0];
                }
            }
            frstLin = "N";
            frstQty = "Y";
        }



        private void ProcessUIT(Segment s)
        {
            DataRow dr = GetLastRow(DtlTable);      // (edi40050);
            DataRow drdhst = GetLastRowHist(DtlTbl);

            if (s.Elements.Length > 0)
            {
                dr["Uom"] = s.Elements[0].Trim();
                drdhst["Uom"] = s.Elements[0].Trim();
            }
        }


    //==================================================================================================

        private void ProcessSCC(Segment s)
        {
            string qlf = s.Elements[0].ToString();
            lstSccSeg = qlf;
        }


        private void ProcessQTY(Segment s)
        {
            DataRow dr = GetLastRow(DtlTable);       //  (edi40050);
            DataRow drdhst = GetLastRowHist(DtlTbl);


            string[] sub = s.Elements[0].Split(new char[] { ':' });

            if (sub.Length > 1)
                lstQtySeg = sub[0].Trim();

            if ((sub[0].Trim() == "1" || sub[0].Trim() == "21") && frstQty == "N")         // first time will be "Y";
                drdhst = CreateNewDetailRow20031(s);
            

            if (sub.Length > 1 && (sub[0].Trim() == "1" || sub[0].Trim() == "21"))
            {
                drdhst["Ship_Quantity"] = int.Parse(sub[1]);
            }

            if (sub.Length > 1 && sub[0].Trim() == "52" && sub[1].Trim().Length > 0)
            {
                dr["Qty_Per_Pack"] = sub[1];
                drdhst["Qty_Per_Cntr"] = sub[1];
            }

            if ((dr["Uom"] == null || dr["Uom"].ToString().Trim().Length == 0) && s.Elements.Length > 0)
            {
                if (sub.Length > 2 && sub[2].Trim().Length > 0)
                    dr["Uom"] = sub[2];
            }

            if (sub[0].Trim() == "1" || sub[0].Trim() == "21")
                frstQty = "N";
        }


        private void ProcessDTM2(Segment s)
        {
            if (s.Elements.Length > 0)
            {
                DataRow drhst = GetLastRowHist(HdrTbl);
                DataRow drdhst = GetLastRowHist(DtlTbl);
                DateTime time = DateTime.Now;
                DateTime hstTime = DateTime.Now;

                string[] subElem = s.Elements[0].Split(new char[] { ':' });

                CultureInfo CI = new CultureInfo("en-US");
                string[] expectedFormats = new string[] { "yyyyMMdd" };
                DateTime dateTime = DateTime.ParseExact(subElem[1].Substring(0, 8).Trim(), expectedFormats, CI, DateTimeStyles.NoCurrentDateDefault);
                
                if (dateTime.Year < 1900)
                    dateTime = new DateTime(1900, 1, 1, dateTime.Hour, dateTime.Minute, dateTime.Second); // set default 1900

                if (subElem[1].Length > 8)
                {
                    expectedFormats = new string[] { "yyyyMMdd", "yyyyMMdd HHmm" };
                       time = DateTime.ParseExact(subElem[1].Substring(0, 8).Trim() + " " + subElem[1].Substring(8).Trim(), expectedFormats, CI, DateTimeStyles.NoCurrentDateDefault);
                    hstTime = DateTime.ParseExact(subElem[1].Substring(0, 8).Trim(), expectedFormats, CI, DateTimeStyles.NoCurrentDateDefault);

                    
                    if (time.Year < 1900)
                        time = new DateTime(1900, 1, 1, time.Hour, time.Minute, time.Second); // set default 1900

                    if (time.Year < 1900)
                        hstTime = new DateTime(1900, 1, 1, time.Hour, time.Minute, time.Second); // set default 1900
                }

                //----------------------------------------------------------------------------------------------

                if (hdrDtl == "H")
                {
                    if (subElem.Length > 1)
                    {
                        if (subElem[0] == "137")
                        {
                            if (subElem[1].Length > 8)
                                drhst["Recv_Date"] = hstTime;
                            else
                                drhst["Recv_Date"] = dateTime;
                        }
                    }
                }
                else
                {
                    if (subElem.Length > 1)
                    {
                        if (subElem[0] == "2" || subElem[0] == "10" || subElem[0] == "136")   
                            drdhst["Ship_Date"] = dateTime;
                    }
                }
            }
        }



//================================== REF ============================================================

        private void ProcessREF(Segment s)
        {
            if (transType == "810" || transType == "820")                     // SAM 11/27/2019 NEW FOR ICI 810
            {
                if (s.Elements.Length > 1)
                {
                    if (transType == "810")
                    {
                        if (s.Elements[0] == "BM")
                        {
                            LastHdrRow["BOL_Number"] = s.Elements[1].Trim();
                            bolNum = s.Elements[1].Trim();
                            LastSubRow["Bill_Of_Lading"] = bolNum;
                        }
                    }
                    else
                    {
                        DataRow dr = LastHdrRow;

                        if (s.Elements[0] == "PM")
                            dr["Part_Number"] = s.Elements[1].Trim();

                        if (s.Elements[0] == "PO")
                            dr["Po_No"] = s.Elements[1].Trim();
                    }
                }
            }
            else
            {
                DataRow dr = GetLastRow(DtlTable);

                DataRow drhst  = GetLastRowHist(HdrTbl56);          // EDI20056
                DataRow drdhst;   
             
                if (dr == null)
                    dr = CreateNewHeaderRow();

                if (s.Elements.Length > 1)
                {
                    if (transType == "856")
                    {                        
                        //if (frstRefSe == "Y")                      // first time = "Y";
                            drdhst = GetLastRowHist(DtlTbl57);       // Get last LIN row EDI20057
                        //else
                        //    drdhst = CreateNewDetailRow20031(s);   // create a new row
                        
                        
                        if (s.Elements[0] == "BM")
                        {
                            LastHdrRow["BOL_Num"] = s.Elements[1].Trim();

                            drhst["Bol_No"] = s.Elements[1].Trim();
                        }

                        if (s.Elements[0] == "SE")
                        {
                            string bsn = s.Elements[1].Trim();
                            int n1 = bsn.Length;

                            if (TpId == "USS10")                         // SAM 9/7/12 added if statement
                            {
                                if (bsn.Length > 6)
                                {
                                    n1 = (n1 - 6);                       // sam 9/7/12 for USS10 only.
                                    bsn = bsn.Substring(n1, 6);          // sam 9/7/12 take last 6 chars only 
                                }
                            }

                            LastDtlRow["Bundle_Serial_Num"] = bsn;       // s.Elements[1].Trim();
                            drdhst["Bundle_Serial_Num"] = bsn;
                        }

                        if (s.Elements[0] == "HC")
                        {
                            drdhst["Heat_Number"] = s.Elements[1].Trim();

                            LastDtlRow["Mill_Heat_Num"] = s.Elements[1].Trim();
                            UpdateHeatNum(s.Elements[1].Trim());
                        }

                        if (s.Elements[0] == "R1")                              // SAM NEW 12/12/2024 for MPS Revision number
                        {
                            LastHdrRow["MPS_Num"] = s.Elements[1].Trim();
                            MPS_RevNum = s.Elements[1].Trim();                  // SAM NEW 3/4/2025 update OSI20270 
                        }



                        if (s.Elements[0] == "W4")
                        {
                            LastHdrRow["MPS_Num"] = s.Elements[1].Trim();
                            drdhst["Procurement_No"] = s.Elements[1].Trim();
                        }
                    }
                    else
                    {
                        if (transType == "850")             // sam - for 850 retail po
                        {
                            if (s.Elements[0] == "DP")
                                LastHdrRow["Department_No"] = s.Elements[1].Trim();
                            if (s.Elements[0] == "MR")
                                LastHdrRow["Merchandise_Type"] = s.Elements[1].Trim();
                            if (s.Elements[0] == "PD")
                                LastHdrRow["Promo_Deal_No"] = s.Elements[1].Trim();
                            if (s.Elements[0] == "IA")
                                LastHdrRow["Vendor_No"] = s.Elements[1].Trim();

                        }
                        else
                        {
                            drdhst = GetLastRowHist(DtlTbl);
                            
                            if (s.Elements[0] == "DK")
                            {
                                dr["Dock_Code"] = s.Elements[1].Trim();
                                drdhst["Dock_Code"] = s.Elements[1].Trim();
                            }

                            if (s.Elements[0] == "LF")
                            {
                                dr["Line_Feed"] = s.Elements[1].Trim();
                                drdhst["Line_Feed"] = s.Elements[1].Trim();
                            }
                            if (s.Elements[0] == "RL")
                                dr["Reserve_Line"] = s.Elements[1].Trim();

                            if (s.Elements[0] == "PE")
                            {
                                dr["Plant_Code"] = s.Elements[1].Trim();
                            }

                            if (s.Elements[0] == "DO")
                            {
                                dr["Delivery_Order_No"] = s.Elements[1].Trim();
                                drdhst["Delivery_Order_No"] = s.Elements[1].Trim();
                            }

                            if (s.Elements[0] == "M1")                                  // SAM 12/11/2019 ICI HYUNDAI 856
                            {
                                dr["Storage_Location"] = s.Elements[1].Trim();
                            }

                            if (s.Elements[0] == "MR")                                  // SAM TOYOTA - CARD NO. (Merchandise Type Code)
                            {
                                dr["Ref_No"] = s.Elements[1].Trim();
                                drdhst["Card_No"] = s.Elements[1].Trim();
                            }

                            if (s.Elements[0] == "MK")                                  // SAM TOYOTA
                            {
                                if (TpId == "TOYOTA")
                                {
                                    string[] mkElem = s.Elements[3].Split(new Char[] { '<' });
                                    if (mkElem.Length == 1)
                                        mkElem = s.Elements[3].Split(new Char[] { '#' });
                                    if (mkElem.Length == 1)
                                        mkElem = s.Elements[3].Split(new Char[] { '?' });

                                    if (mkElem.Length > 5)
                                    {
                                        drdhst["Delivery_No"]       = mkElem[1];
                                        drdhst["Delivery_Order_No"] = mkElem[3];
                                        drdhst["Num_Of_Cntrs"]      = mkElem[5];
                                    }
                                    else if (mkElem.Length > 3)
                                    {
                                        drdhst["Delivery_No"] = mkElem[1];
                                        drdhst["Delivery_Order_No"] = mkElem[3];
                                    }


                                    dr["Release_No"] = s.Elements[1].Trim();                         // Toyota Manifest_No + Release_No to large so had to put in "Release_No" field.
                                    drdhst["Manifest_No"] = s.Elements[1].Trim();

                                    if (s.Elements[1].Trim().Length > 8)
                                        dr["Manifest_No"] = s.Elements[1].Trim().Substring(0, 8);    // Sam - first 8 chars are the manifest no.


                                    CreateNewSubRow(s);
                                    LastSubRow["Ship_Date"] = new DateTime(LastSHPDate.Year, LastSHPDate.Month, LastSHPDate.Day, 0, 0, 0);
                                    LastSubRow["TIME1"]     = new DateTime(1900, 1, 1, SHPTime.Hour, SHPTime.Minute, 0);
                                    LastSubRow["Seq_Num"]   = GetSeqNo();
                                    LastSubRow["Ship_Quantity"] = SHPQty;
                                    LastSubRow["Order_No"] = s.Elements[1].Trim().Substring(0, 8);      // SAM 5/25/2021 Update TOYOTA Manifest_No first 8 characters only to EDI40055
                                                                    
                                }
                                else
                                    dr["Manifest_No"] = s.Elements[1].Trim();
                            }


                            if (s.Elements[0] == "ZZ")
                            {
                                dr["Po_No"] = s.Elements[1].Trim();
                                dr["Storage_Location"] = s.Elements[1].Trim();

                                if (TpId == "TOYOTA")
                                {
                                    string rtseq = "", uldate = "", ultime = "";

                                    drdhst["Main_Route"] = s.Elements[1].Trim();
                                                                       
                                    string[] route = s.Elements[3].Split(new Char[] { '<' });
                                    if (route.Length == 1)                                      // if char '<' not found then check next
                                        route = s.Elements[3].Split(new Char[] { '#' });        // check for char '#'
                                    if (route.Length == 1)
                                        route = s.Elements[3].Split(new Char[] { '?' });        // if not found then check for char '?'

                                    if (route.Length > 5)
                                    {
                                        drdhst["Routing_Seq_No"] = route[1];
                                        uldate = route[3];
                                        drdhst["Unload_Time"] = route[5];
                                    }
                                    else if (route.Length > 3)
                                    {
                                        drdhst["Routing_Seq_No"] = route[1];
                                        uldate = route[3];
                                    }
                                                                        
                                    //int indx1 = route.IndexOf("ZZ", 0);              // search for first occurrance of # starting at 0 index.
                                    //int indx2 = route.IndexOf("ZZ", indx1 + 3);      // search for second occurrance of # starting search after first index.
                                    //if (indx1 >= 0 && indx2 >= 0)
                                    //    rtseq = route.Substring(indx1 + 3, indx2 - (indx1+3) - 1);

                                    //indx1 = indx2;
                                    //indx2 = route.IndexOf("ZZ", indx1 + 3);
                                    //if (indx1 >= 0 && indx2 >= 0)
                                    //    uldate = route.Substring(indx1 + 3, indx2 - (indx1+3) - 1);

                                    //indx1 = indx2;
                                    //if (indx1 >= 0)
                                    //    ultime = route.Substring(indx1 + 3);
                                                                        
                                    CultureInfo CI = new CultureInfo("en-US");
                                    DateTime dateTime;

                                    if (uldate.Length > 6)
                                    {
                                        string[] expectedFormats = new string[] { "yyyyMMdd" };
                                        dateTime = DateTime.ParseExact(uldate, expectedFormats, CI, DateTimeStyles.NoCurrentDateDefault);

                                        if (dateTime.Year < 1900)
                                            dateTime = new DateTime(1900, 1, 1, dateTime.Hour, dateTime.Minute, dateTime.Second); // set default 1900

                                        drdhst["Unload_Date"] = dateTime;
                                    }                                                                       
                                    
                                }


                                if (TpId == "HONDA" || TpId == "HONDATV")
                                {
                                    drdhst["Ship_Time"] = s.Elements[1].Trim();

                                    // sam 7/29/13 for Honda ship time
                                    DateTime time = DateTime.ParseExact(s.Elements[1], "HHmm", null);
                                    LastSubRow["TIME1"] = new DateTime(1900, 1, 1, time.Hour, time.Minute, 0);
                                    LastSubRow["Seq_Num"] = GetSeqNo();
                                }
                            }

                            if (s.Elements[0] == "DP")
                                dr["Line_Supply_Location"] = s.Elements[1].Trim();
                            if (s.Elements[0] == "PRT")
                            {
                                dr["Part_Descr"]    = s.Elements[1].Trim();
                                drdhst["Part_Desc"] = s.Elements[1].Trim();
                            }
                            if (s.Elements[0] == "98")
                                dr["Container_Style"] = s.Elements[1].Trim();
                            if (s.Elements[0] == "RU")
                            {
                                dr["Sub_Route_No"] = s.Elements[1].Trim();
                                drdhst["Issuers_Dock_Cd"] = s.Elements[1].Trim();
                            }
                            if (s.Elements[0] == "LU")
                            {
                                dr["Location_No"] = s.Elements[1].Trim();
                                drdhst["Location_No"] = s.Elements[1].Trim();
                            }
                            if (s.Elements[0] == "LW")
                                dr["Cell_No"] = s.Elements[1].Trim();

                            if (s.Elements[0] == "SI")                              // sam new 12/3/2014 for Modine
                                dr["SID_Num"] = s.Elements[1].Trim();
                            if (s.Elements[0] == "WS")                              // sam new 12/3/2014 for Modine 'Warehouse storage location'
                                dr["Storage_Location"] = s.Elements[1].Trim();


                            if (s.Elements[0] == "89")
                                dr["IA_Parent_Part_No"] = s.Elements[1].Trim();     // sam for honda 846
                            if (s.Elements[0] == "ON")
                            {
                                dr["Order_No"]     = s.Elements[1].Trim();     // sam for honda ship schedule order no
                                drdhst["Order_No"] = s.Elements[1].Trim();
 
                                dr["Ship_Auth_No"] = "S-" + s.Elements[1].Trim();
                                LastSubRow["Order_No"] = s.Elements[1].Trim();
                            }
                            if (s.Elements[0] == "LT")
                            {
                                drdhst["Lot_No"] = s.Elements[1].Trim();
                                dr["Lot_No"]     = s.Elements[1].Trim();     // sam lot no
                                LastSubRow["Mfg_Lot_No"] = s.Elements[1].Trim();
                            }

                            if (s.Elements[0] == "BT")
                            {
                                dr["Delv_Batch_No"] = s.Elements[1].Trim();     // sam small lot/delivery batch no
                                LastSubRow["Batch_No"] = s.Elements[1].Trim();
                            }

                            if (s.Elements[0] == "JS")
                            {
                                dr["Job_Seq_No"] = s.Elements[1].Trim();     // sam job sequence no
                                LastSubRow["Job_Seq_No"] = s.Elements[1].Trim();
                            }
                        }
                    }
                }
                //frstRefSe = "N";
            }
        }

    //========================================================================================================

        private void ProcessRFF(Segment s)
        {
            if (s.Elements.Length > 0)
            {
                DataRow dr;
                DataRow drdhst = GetLastRowHist(DtlTbl);

                string[] sub = s.Elements[0].Split(new char[] { ':' });

                if (sub.Length > 1 && sub[0] == "ON")
                {
                    dr = GetLastRow(DtlTable);

                    poNo  = sub[1].Trim();
                    poNum = sub[1].Trim();

                    dr["Po_No"] = sub[1].Trim();
                    drdhst["Po_No"] = sub[1].Trim();
                }

                if (sub.Length > 1 && sub[0] == "AAN")
                {
                    delSchedNo = sub[1].Trim();
                    if (delSchedNo.Length > 11)                     // sam 7/17/2014 added. string too long
                        delSchedNo = delSchedNo.Substring(0, 11);
                }


                if (sub.Length > 1 && sub[0] == "ADE")                  // sam 8/6/2019 for FAURECIA ASN
                {
                    dr = CreateNewHeaderRow();
                    dr["Sellers_Acct_No"] = sub[1].Trim();
                }

                if (sub.Length > 1 && sub[0] == "MA")                  // sam 8/6/2019 for FAURECIA ASN
                {
                    dr = GetLastRow(DtlTable);
                    dr["Manifest_No"] = sub[1].Trim();
                    drdhst["Manifest_No"] = sub[1].Trim();
                }

                if (sub.Length > 1 && sub[0] == "AAO")                  // sam 8/6/2019 for FAURECIA ASN
                {
                    dr = GetLastRow(DtlTable);
                    dr["Ref_No"] = sub[1].Trim();                       // FAURECIA Manifest Seq. Number
                }


                if (sub.Length > 1 && sub[0] == "AEM")
                    transRoute = sub[1].Trim();

                if (TpId == "NEXTEER" || TpId == "NEXTEERJY")
                {
                    dr = GetLastRow(DtlTable);

                    if (sub.Length > 2 && sub[0] == "ON")           // sam new 8/28/13 for nexteer Line No.
                    {
                        dr["Po_No"] = sub[1].Trim();
                        dr["Po_Line_No"] = sub[2].Trim();
                    }
                }

            }
        }

        
    //===================================================================================================


        private void ProcessDTM(Segment s)
        {
            if (transType == "856" && s.Elements.Length > 1)
            {
                DataRow dr = CreateNewHeaderRow(s);
                DataRow drhst = GetLastRowHist(HdrTbl56);

                try
                {
                    CultureInfo CI = new CultureInfo("en-US");
                    DateTime dateTime;
                    DateTime dateHist;

                    if (s.Elements[0] == "011")
                    {
                        if (s.Elements.Length > 2 && s.Elements[2].Trim().Length > 0)       // Sam 2/9/2023 check if "Time" exists.
                        {
                            string[] expectedFormats = new string[] { "yyMMdd", "yyyyMMdd", "yyMMdd HHmm", "yyyyMMdd HHmm" };
                            dateTime = DateTime.ParseExact(s.Elements[1].Trim() + " " + s.Elements[2].Trim(), expectedFormats, CI, DateTimeStyles.NoCurrentDateDefault);
                            dateHist = DateTime.ParseExact(s.Elements[1].Trim(), expectedFormats, CI, DateTimeStyles.NoCurrentDateDefault);

                        }
                        else
                        {
                            string[] expectedFormats = new string[] { "yyMMdd", "yyyyMMdd" };
                            dateTime = DateTime.ParseExact(s.Elements[1].Trim(), expectedFormats, CI, DateTimeStyles.NoCurrentDateDefault);
                            dateHist = DateTime.ParseExact(s.Elements[1].Trim(), expectedFormats, CI, DateTimeStyles.NoCurrentDateDefault);

                        }

                        if (dateTime.Year < 1900)
                            dateTime = new DateTime(1900, 1, 1, dateTime.Hour, dateTime.Minute, dateTime.Second); // set default 1900

                        if (dateTime.Year < 1900)
                            dateHist = new DateTime(1900, 1, 1, dateHist.Hour, dateHist.Minute, dateHist.Second); // set default 1900

                        dr["Ship_Date"] = dateTime;
                        drhst["Ship_Date"] = dateHist;
                    }


                    if (s.Elements[0] == "017")
                    {
                        if (s.Elements.Length > 2 && s.Elements[2].Trim().Length > 0)       // Sam 2/9/2023 check if "Time" exists.
                        {
                            string[] expectedFormats = new string[] { "yyMMdd", "yyyyMMdd", "yyMMdd HHmm", "yyyyMMdd HHmm" };
                            dateTime = DateTime.ParseExact(s.Elements[1].Trim() + " " + s.Elements[2].Trim(), expectedFormats, CI, DateTimeStyles.NoCurrentDateDefault);
                            dateHist = DateTime.ParseExact(s.Elements[1].Trim(), expectedFormats, CI, DateTimeStyles.NoCurrentDateDefault);

                        }
                        else
                        {
                            string[] expectedFormats = new string[] { "yyMMdd", "yyyyMMdd" };
                            dateTime = DateTime.ParseExact(s.Elements[1].Trim(), expectedFormats, CI, DateTimeStyles.NoCurrentDateDefault);
                            dateHist = DateTime.ParseExact(s.Elements[1].Trim(), expectedFormats, CI, DateTimeStyles.NoCurrentDateDefault);

                        }

                        if (dateTime.Year < 1900)
                            dateTime = new DateTime(1900, 1, 1, dateTime.Hour, dateTime.Minute, dateTime.Second); // set default 1900

                        if (dateTime.Year < 1900)
                            dateHist = new DateTime(1900, 1, 1, dateHist.Hour, dateHist.Minute, dateHist.Second); // set default 1900

                        dr["Ship_Date"] = dateTime;
                        drhst["Est_Delv_Date"] = dateHist;
                                                
                    }
                }
                catch { }
            }


            if (transType == "862" && s.Elements.Length > 1)
            {
                if (hdrDtl == "D")          // process DTM segment in detail section.
                {
                    DataRow dr = GetLastRow(DtlTable);          //    CreateNewHeaderRow(s);
                    DataRow drdhst = GetLastRowHist(DtlTbl);

                    try
                    {
                        CultureInfo CI = new CultureInfo("en-US");
                        string[] expectedFormats = new string[] { "yyMMdd", "yyyyMMdd" };
                        DateTime dateTime = DateTime.ParseExact(s.Elements[1].Trim(), expectedFormats, CI, DateTimeStyles.NoCurrentDateDefault);
                        if (dateTime.Year < 1900)
                            dateTime = new DateTime(1900, 1, 1, dateTime.Hour, dateTime.Minute, dateTime.Second); // set default 1900


                        dr["Ship_Delv_Date"] = dateTime;
                        dr["Ship_Delv_Dt_Qlf"] = s.Elements[0];

                        if (TpId == "HONDA" && s.Elements[0] == "010")
                            drdhst["Ship_Date"] = dateTime;

                        // sam 7/29/13 added to use DTM Date for Ship date for Honda 2013 updates..to update EDI40055

                        LastDTMDate = DateTime.ParseExact(s.Elements[1].Trim(), expectedFormats, CI, DateTimeStyles.NoCurrentDateDefault);

                    }
                    catch { }
                }
            }


            if (transType == "820" && s.Elements.Length > 1)
            {
                DataRow dr = LastHdrRow;    
               
                try
                {
                    CultureInfo CI = new CultureInfo("en-US");
                    
                    string[] expectedFormats = new string[] { "yyMMdd" };
                    if (s.Elements[1].Trim().Length > 6)
                        expectedFormats = new string[] { "yyyyMMdd" };
                                        
                    DateTime dateTime = DateTime.ParseExact(s.Elements[1].Trim(), expectedFormats, CI, DateTimeStyles.NoCurrentDateDefault);
                   
                    if (dateTime.Year < 1900)
                        dateTime = new DateTime(1900, 1, 1, dateTime.Hour, dateTime.Minute, dateTime.Second); // set default 1900
                    
                    if (s.Elements[0] == "097")
                        dr["Create_Date"] = dateTime;

                    if (s.Elements[0] == "003")
                        dr["Invoice_Date"] = dateTime;
                                        
                }
                catch { }
            }
            
        }

        //=====================================================================================

        private void ProcessSCH(Segment s)
        {
            DataRow dr = GetLastRow(DtlTable);

            if (s.Elements.Length > 6)
            {
                dr["Ship_Delv_Qlf"] = s.Elements[4].Trim();
                dr["Ship_Delv_Time"] = s.Elements[6].Trim();

                try
                {
                    CultureInfo CI = new CultureInfo("en-US");
                    string[] expectedFormats = new string[] { "yyMMdd", "yyyyMMdd" };
                    DateTime dateTime = DateTime.ParseExact(s.Elements[5].Trim(), expectedFormats, CI, DateTimeStyles.NoCurrentDateDefault);
                    if (dateTime.Year < 1900)
                        dateTime = new DateTime(1900, 1, 1, dateTime.Hour, dateTime.Minute, dateTime.Second); // set default 1900

                    dr["Ship_Delv_Date"] = dateTime;

                    // Sam 03/11/2011 - added the following lines to write PO info to EDI40055 for Honda

                    LastSCHDate = DateTime.ParseExact(s.Elements[5].Trim(), expectedFormats, CI, DateTimeStyles.NoCurrentDateDefault);
                    SCHTime = DateTime.ParseExact(s.Elements[6], "HHmm", null);
                    SCHQty = s.Elements[0];
                }
                catch { }
            }
        }


        //===========================================================================================================

        private void ProcessJIT(Segment s)
        {
            DataRow dr = GetLastRow(DtlTable);
            
            if (s.Elements.Length > 0)
                dr["Ship_Delv_Time"] = s.Elements[1].Trim();                // EDI40050

            if (transType == "842" || transType == "862")
            {
                CreateNewSubRow(s);                                             // EDI40055

                if (s.Elements.Length > 1 && s.Elements[1].Length >= 4)         // sam 9/16/2016 changed from == 4 to >= 4 for MINERVA sends 000001 instead of time???
                {
                    DateTime time;

                    if (s.Elements[1].Length == 4)
                        time = DateTime.ParseExact(s.Elements[1], "HHmm", null);                        // sam 9/16/2016
                    else
                        time = DateTime.ParseExact(s.Elements[1].Substring(0, 4), "HHmm", null);         // sam 9/16/2016 Minerva not sending time in field, sends 000001


                    if (TpId == "HONDA" || TpId == "HONDATV")
                    {
                        // SAM 7/29/13 FOR HONDA 2013 UPDATES...SHIP DATE/TIME NOW FROM DTM/REF Segments.
                                                
                        if (LastDTMDate.ToString().Trim().Length > 0)
                            LastSubRow["Ship_Date"] = new DateTime(LastDTMDate.Year, LastDTMDate.Month, LastDTMDate.Day, 0, 0, 0);

                        // SAM new 8/1/13 New for Honda 2013 updates. Added two new fields to EDI40055 for delv. date/time
                        LastSubRow["Delivery_Date"] = new DateTime(LastFSTDate.Year, LastFSTDate.Month, LastFSTDate.Day, 0, 0, 0);
                        LastSubRow["Delivery_Time"] = new DateTime(1900, 1, 1, time.Hour, time.Minute, 0);

                        //LastSubRow["Seq_Num"]   = GetSeqNo();   // SAM 7/29/13 REMMED & ADDED IN REF*ZZ seg.
                        LastSubRow["Ship_Quantity"] = decimal.Parse(s.Elements[0]);
                    }
                    else
                    {
                        LastSubRow["Ship_Date"] = new DateTime(LastFSTDate.Year, LastFSTDate.Month, LastFSTDate.Day, 0, 0, 0);
                        LastSubRow["TIME1"] = new DateTime(1900, 1, 1, time.Hour, time.Minute, 0);

                        LastSubRow["Seq_Num"] = GetSeqNo();
                        LastSubRow["Ship_Quantity"] = decimal.Parse(s.Elements[0]);

                    }

                }
            }
        }


        private int GetSeqNo()
        {
            string date = ((DateTime)LastSubRow["Ship_Date"]).ToString("yyyy-MM-dd HH:mm:ss");
            string time = ((DateTime)LastSubRow["TIME1"]).ToString("yyyy-MM-dd HH:mm:ss");
            string select = string.Format("Mfg_Plant = '{0}' AND Part_Number = '{1}' AND Ship_Date = #{2}# AND TIME1 = #{3}#", Vit.GetFieldValue(LastSubRow, 0), Vit.GetFieldValue(LastSubRow, 1), date, time);
            return SubTable.Select(select).Length;
        }



        private void ProcessMEA(Segment s)
        {
            if (transType == "856" && s.Elements.Length > 2)
            {
                DataRow drhst  = GetLastRowHist(HdrTbl56);
                DataRow drdhst = GetLastRowHist(DtlTbl57);

                if (s.Elements[1] == "G")
                    drhst["Gross_Weight"] = decimal.Parse(s.Elements[2].Trim());
                    
                
                if (s.Elements[1] == "N")
                    drhst["Net_Weight"]   = decimal.Parse(s.Elements[2].Trim());


                if (s.Elements[1] == "LM")
                {
                    LastHdrRow["Max_Length"] = s.Elements[2].Trim();
                    LastHdrRow["Max_Length_UOM"] = s.GetElementAt(3);

                    drdhst["Mea_Max_Length"] = decimal.Parse(s.Elements[2].Trim());
                    drdhst["Mea_Max_Length_Uom"] = s.Elements[3].Trim();
                }

                if (s.Elements[1] == "LN")
                {
                    LastHdrRow["Min_Length"] = s.Elements[2].Trim();
                    LastHdrRow["Min_Length_UOM"] = s.GetElementAt(3);

                    drdhst["Mea_Length"] = decimal.Parse(s.Elements[2].Trim());
                    drdhst["Mea_Length_Uom"] = s.Elements[3].Trim();
                }

                if (s.Elements[1] == "WT")
                {
                    if (s.Elements[0] != "WT")          // SAM 8/9/13 for ICI HON03 856. Skip header MEA
                    {
                        int wt = 0;
                        double wght = double.Parse(s.Elements[2]);
                        double decimalpoints = Math.Abs(wght - Math.Floor(wght));
                        if (decimalpoints >= .5)
                            wt = (int)Math.Round(wght);         // SAM 11/4/2020 Round integer up if decimal is >= .50
                        else
                            wt = (int)Math.Floor(wght);         // else no rounding just take the integer part.

                        //double num = 23.345;
                        //int intpart = (int)num;
                        //double decpart = num - intpart;


                        LastDtlRow["Weight"] = wt.ToString();       //  s.Elements[2].Trim();
                        LastDtlRow["UOM"] = s.GetElementAt(3);

                        drdhst["Mea_Weight"] = decimal.Parse(s.Elements[2].Trim());
                        drdhst["Mea_Weight_Uom"] = s.Elements[3].Trim();
                    }
                }

                if (s.Elements[1] == "DI")
                {
                    LastHdrRow["Diameter"] = s.Elements[2].Trim();
                    LastHdrRow["Diameter_UOM"] = s.GetElementAt(3);

                    drdhst["Mea_Dimensions"] = decimal.Parse(s.Elements[2].Trim());
                    drdhst["Mea_Dimensions_Uom"] = s.Elements[3].Trim();
                }

                if (s.Elements[1] == "MU")
                {
                    LastHdrRow["Mults"] = s.Elements[2].Trim();
                    LastHdrRow["Mults_UOM"] = s.GetElementAt(3);

                    drdhst["Mea_Multiple"] = decimal.Parse(s.Elements[2].Trim());
                    drdhst["Mea_Mult_Uom"] = s.Elements[3].Trim();
                }

                if (s.Elements[1] == "SL")
                {
                    LastHdrRow["Shorts"] = s.Elements[2].Trim();
                    LastHdrRow["Shorts_UOM"] = s.GetElementAt(3);

                    drdhst["Mea_Short_Length"] = decimal.Parse(s.Elements[2].Trim());
                    drdhst["Mea_Short_Len_Uom"] = s.Elements[3].Trim();
                }
            }
            else
            {
                if (transType == "810" && s.Elements.Length > 2)        // SAM NEW 11/27/2019 FOR ICI 810
                {
                    LastDtlRow["Ship_Weight"] = s.Elements[2].Trim();
                    LastDtlRow["Weight_Uom"] = s.Elements[3].Trim();

                    LastSubRow["Net_Weight"] = s.Elements[2].Trim();
                    LastSubRow["Ship_Weight"] = s.Elements[2].Trim();
                    LastSubRow["Wght_Uom"] = s.Elements[3].Trim();
                }
            }
        }


        // SAM 3/27/2019 Added new for ICI Nucor 856 because they can't send these in the MEA Segment, they send in the NTE segment.
        private void ProcessNTE(Segment s)
        {
            if (transType == "856" && TpId == "NUC02")
            {
                //string nte = "Min=6272mm=247";

                DataRow drhst = GetLastRowHist(HdrTbl56);

                if (s.Elements.Length > 0)                  // sam 2/2/21 was picking up NTE from INTERNATIONAL CRANK....
                {
                    string nte = s.Elements[1].ToUpper();

                    nteCount++;

                    if (nteCount == 1)
                    {
                        if (nte.Length > 150)
                            nte = nte.Substring(0, 150);

                        drhst["Nte_Message1"] = nte;
                    }

                    if (nteCount == 2)
                        drhst["Nte_Message2"] = nte;
                    if (nteCount == 3)
                        drhst["Nte_Message3"] = nte;
                    if (nteCount == 4)
                        drhst["Nte_Message4"] = nte;
                    if (nteCount == 5)
                        drhst["Nte_Message5"] = nte;
                    if (nteCount == 6)
                        drhst["Nte_Message6"] = nte;
                    

                    if (nte.Contains("MIN=") || nte.Contains("MAX=") || nte.Contains("MULTS=") ||
                        nte.Contains("SHORTS=") || nte.Contains("APPOINTMENT DAY"))
                    {
                        if (nte.Contains("MIN="))
                        {
                            string id1 = "MIN=";
                            string id2 = "MM=";
                            int index1 = nte.IndexOf(id1) + id1.Length;
                            int index2 = nte.IndexOf(id2);

                            string val1 = nte.Substring(index1, index2 - index1);
                            //string val2 = nte.Substring(index2 + id2.Length);

                            LastHdrRow["Min_Length"] = val1;
                            LastHdrRow["Min_Length_UOM"] = "MM";            //  val2;
                        }

                        if (nte.Contains("MAX="))
                        {
                            string id1 = "MAX=";
                            string id2 = "MM=";
                            int index1 = nte.IndexOf(id1) + id1.Length;
                            int index2 = nte.IndexOf(id2);

                            string val1 = nte.Substring(index1, index2 - index1);
                            //string val2 = nte.Substring(index2 + id2.Length);

                            LastHdrRow["Max_Length"] = val1;
                            LastHdrRow["Max_Length_UOM"] = "MM";            // val2;
                        }

                        if (nte.Contains("MULTS="))
                        {
                            string id1 = "MULTS=";
                            string id2 = "MM=";
                            int index1 = nte.IndexOf(id1) + id1.Length;
                            int index2 = nte.IndexOf(id2);

                            string val1 = nte.Substring(index1, index2 - index1);
                            //string val2 = nte.Substring(index2 + id2.Length);

                            LastHdrRow["Mults"] = val1;
                            LastHdrRow["Mults_UOM"] = "MM";            // val2;
                        }

                        if (nte.Contains("SHORTS="))
                        {
                            string id1 = "SHORTS=";
                            string id2 = "MM=";
                            int index1 = nte.IndexOf(id1) + id1.Length;
                            int index2 = nte.IndexOf(id2);

                            string val1 = nte.Substring(index1, index2 - index1);
                            //string val2 = nte.Substring(index2 + id2.Length);

                            LastHdrRow["Shorts"] = val1;
                            LastHdrRow["Shorts_UOM"] = "MM";            // val2;
                        }

                        if (nte.Contains("APPOINTMENT DAY"))
                        {
                            DateTime dt = DateTime.Now;
                            DateTime tm = DateTime.Now;
                            string dtValid = "", tmValid = "";

                            var regexdt = new Regex(@"\b\d{2}\/\d{2}/\d{4}\b");     // "MM/dd/yyyy"
                            var regextm = new Regex(@"\b\d{1}\:\d{2}\b");

                            if (regexdt.Matches(nte).Count == 0)
                                regexdt = new Regex(@"\b\d{1}\/\d{2}/\d{4}\b");     // "M/dd/yyyy"

                            if (regexdt.Matches(nte).Count == 0)
                                regexdt = new Regex(@"\b\d{1}\/\d{2}/\d{2}\b");     // "M/dd/yy"

                            if (regexdt.Matches(nte).Count == 0)
                                regexdt = new Regex(@"\b\d{2}\/\d{2}/\d{2}\b");     // "MM/dd/yy"

                            if (regextm.Matches(nte).Count == 0)
                                regextm = new Regex(@"\b\d{2}\:\d{2}\b");

                            foreach (Match d in regexdt.Matches(nte))
                            {
                                string[] expectedFormats = new string[] { "M/dd/yy", "M/dd/yyyy", "MM/dd/yy", "MM/dd/yyyy" };

                                if (DateTime.TryParseExact(d.Value, expectedFormats, null, DateTimeStyles.None, out dt))
                                    dtValid = "Y";
                            }

                            foreach (Match t in regextm.Matches(nte))
                            {
                                string[] expectedFormats = new string[] { "H:mm", "HH:mm" };

                                if (DateTime.TryParseExact(t.Value.Trim(), expectedFormats, null, DateTimeStyles.None, out tm))
                                    tmValid = "Y";
                            }

                            if (dtValid == "Y" && tmValid == "Y")
                            {
                                string fullDt = dt.ToShortDateString() + " " + tm.ToShortTimeString();
                                DateTime dtime = DateTime.Parse(fullDt);

                                LastHdrRow["Ship_Date"] = dtime;
                            }
                        }
                    }
                    else
                    {

                        if (s.Elements.Length > 3)
                        {
                            nte = s.Elements[3].ToUpper();

                            if (nte.Contains("APPOINTMENT DAY"))
                            {
                                DateTime dt = DateTime.Now;
                                DateTime tm = DateTime.Now;
                                string dtValid = "", tmValid = "";

                                var regexdt = new Regex(@"\b\d{2}\/\d{2}/\d{4}\b");     // "MM/dd/yyyy"
                                var regextm = new Regex(@"\b\d{1}\:\d{2}\b");

                                if (regexdt.Matches(nte).Count == 0)
                                    regexdt = new Regex(@"\b\d{1}\/\d{2}/\d{4}\b");     // "M/dd/yyyy"

                                if (regexdt.Matches(nte).Count == 0)
                                    regexdt = new Regex(@"\b\d{1}\/\d{2}/\d{2}\b");     // "M/dd/yy"

                                if (regexdt.Matches(nte).Count == 0)
                                    regexdt = new Regex(@"\b\d{2}\/\d{2}/\d{2}\b");     // "MM/dd/yy"

                                if (regextm.Matches(nte).Count == 0)                    // Time
                                    regextm = new Regex(@"\b\d{2}\:\d{2}\b");

                                foreach (Match d in regexdt.Matches(nte))
                                {
                                    string[] expectedFormats = new string[] { "M/dd/yy", "M/dd/yyyy", "MM/dd/yy", "MM/dd/yyyy" };

                                    if (DateTime.TryParseExact(d.Value, expectedFormats, null, DateTimeStyles.None, out dt))
                                        dtValid = "Y";
                                }

                                foreach (Match t in regextm.Matches(nte))
                                {
                                    string[] expectedFormats = new string[] { "H:mm", "HH:mm" };

                                    if (DateTime.TryParseExact(t.Value.Trim(), expectedFormats, null, DateTimeStyles.None, out tm))
                                        tmValid = "Y";
                                }

                                if (dtValid == "Y" && tmValid == "Y")
                                {
                                    string fullDt = dt.ToShortDateString() + " " + tm.ToShortTimeString();
                                    DateTime dtime = DateTime.Parse(fullDt);

                                    LastHdrRow["Ship_Date"] = dtime;
                                }
                            }
                        }
                    }
                }
            }
        }


        private void ProcessPID(Segment s)
        {
            if (transType == "856" && s.Elements.Length > 4)
            {
                string desc = s.Elements[4].Trim();         // sam 5/16/2018 length too long causing record to not get added
                if (desc.Length > 35)
                    desc = desc.Substring(0, 35);

                LastHdrRow["Paint_Inst"] = desc;            //  s.Elements[4].Trim();
            }
            else
            {
                if (transType == "810" && s.Elements.Length > 4)        // SAM NEW 11/27/2019 FOR ICI 810
                {
                    string desc = s.Elements[4].Trim();
                    if (desc.Length > 35)
                        desc = desc.Substring(0, 35);

                    LastDtlRow["Part_Desc"] = desc;
                }

            }
        }

        private void ProcessSN1(Segment s)
        {
            if (transType == "856" && s.Elements.Length > 2)
            {
                DataRow dr = CreateNewDetailRow(s);
                
                DataRow drdhst = GetLastRowHist(DtlTbl57);

                drdhst["Units_Shipped"] = int.Parse(s.Elements[1].Trim());

                if (Vit.GetFieldValue(dr, "Num_Of_Bundles").Length == 0)
                    dr["Num_Of_Bundles"] = 1;

                if (s.Elements[2] == "BD")
                    dr["Num_Of_Bundles"] = s.Elements[1].Trim();

                if (s.Elements[2] == "PC")
                    dr["Num_Of_Pieces"] = s.Elements[1].Trim();
            }
        }

        private void ProcessPRF(Segment s)
        {
            if (transType == "856" && s.Elements.Length > 0)
            {
                DataRow drdhst = GetLastRowHist(DtlTbl57);
                drdhst["Po_No"] = s.Elements[0].Trim();
                poNum = s.Elements[0].Trim();

                LastHdrRow["Cust_PO"] = s.Elements[0].Trim();
               
            }
        }

        private void ProcessSHP(Segment s)
        {
            DataRow dr = GetLastRow(DtlTable);          // (edi40050);
            DataRow drdhst = GetLastRowHist(DtlTbl);

            if (s.Elements.Length > 3)
            {
                try
                {
                    if (s.Elements[0].Trim() == "02" || s.Elements[0].Trim() == "38")    // "38" for FIO/TOYOTA 862
                    {
                        CultureInfo CI = new CultureInfo("en-US");
                        string[] expectedFormats = new string[] { "yyMMdd", "yyyyMMdd" };
                        DateTime dateTime = DateTime.ParseExact(s.Elements[3].Trim(), expectedFormats, CI, DateTimeStyles.NoCurrentDateDefault);

                        if (dateTime.Year < 1900)
                            dateTime = new DateTime(1900, 1, 1, dateTime.Hour, dateTime.Minute, dateTime.Second); // set default 1900

                        dr["Ship_Date"]   = dateTime;
                        dr["Pickup_Date"] = dateTime;                       // sam for TOYOTA

                  //      drdhst["Ship_Date"]   = dateTime;         // SAM 3/18/2026 remmed because was overwriting the FST Ship_Date
                        drdhst["Pickup_Date"] = dateTime;

                        if (s.Elements[4].Trim().Length > 2)                // SAM for TOYOTA
                        {
                            dr["Pickup_Time"]     = s.Elements[4].Trim();
                            drdhst["Pickup_Time"] = s.Elements[4].Trim();
                            drdhst["Ship_Time"]   = s.Elements[4].Trim();
                        }
                        if (TpId == "TOYOTA")                       // sam new 2/18/2021 to update EDI40055
                        {
                            LastSHPDate = dateTime;
                            SHPTime = DateTime.ParseExact(s.Elements[4], "HHmm", null);
                            SHPQty  = s.Elements[1];

                            drdhst["Ship_Quantity"] = int.Parse(s.Elements[1]);
                            drdhst["Pickup_Qty"]    = int.Parse(s.Elements[1]);
                        }

                    }
                }
                catch { }
            }

            if (s.Elements.Length > 4)
            {
                try
                {
                    if (s.Elements[0].Trim() == "02")
                    {
                        CultureInfo CI = new CultureInfo("en-US");
                        string[] expectedFormats = new string[] { "HHmm" };
                        DateTime dateTime = DateTime.ParseExact(s.Elements[4].Trim(), expectedFormats, CI, DateTimeStyles.NoCurrentDateDefault);
                        if (dateTime.Year < 1900)
                            dateTime = new DateTime(1900, 1, 1, dateTime.Hour, dateTime.Minute, dateTime.Second); // set default 1900
                        dr["Ship_Time"] = dateTime;
                    }
                }
                catch { }
            }
        }


        private void ProcessPO4(Segment s)
        {
            DataRow dr = GetLastRow(DtlTable);
            DataRow drdhst = GetLastRowHist(DtlTbl);

            if (transType == "850")                 // sam - 850 retail EDI
            {
                if (s.Elements.Length > 0)
                    dr["Pack_Qty"] = s.Elements[0].Trim();
                if (s.Elements.Length > 13)
                    dr["Inner_Pack_Qty"] = s.Elements[13].Trim();
            }
            else
            {
                if (s.Elements.Length > 0)
                {
                    dr["Qty_Per_Pack"] = s.Elements[0].Trim();
                    drdhst["Num_Inner_Cntrs"] = s.Elements[0].Trim();
                }
            }


        }


        private void ProcessTD1(Segment s)
        {
            DataRow dr = GetLastRow(DtlTable);              // (edi40050);
            DataRow drdhst = null;
            
            if (transType != "850")
                drdhst = GetLastRowHist(DtlTbl);

            if (transType == "850")
            {
                if (s.Elements.Length > 4)
                    dr["Cntr_Type"] = s.Elements[4].Trim();
            }
            else
            {
                if (transType == "856")
                {
                    DataRow drhst = GetLastRowHist(HdrTbl56);

                    if (TpId != "HONDA" && TpId != "HONDATV")
                    {
                        if (s.Elements.Length > 4)
                            dr["Pkg_Type"] = s.Elements[4].Trim();

                        drhst["Pkg_Code"] = s.Elements[0].Trim();
                    }
                }
                else
                {
                    if (s.Elements.Length > 4)
                    {
                        dr["Pkg_Type"] = s.Elements[4].Trim();

                        if (TpId == "HONDA" || TpId == "HONDATV")
                        {
                            drdhst["Pallet_Type"] = s.Elements[3].Trim();
                            drdhst["Cntr_Type"]   = s.Elements[4].Trim();
                        }
                    }
                }
            }

        }

        private void ProcessTD5(Segment s)
        {
            DataRow dr = GetLastRow(DtlTable);          // (edi40050);
            

            if (transType == "856")
            {
                DataRow drhst = GetLastRowHist(HdrTbl56);

                if (s.Elements.Length > 3)
                {
                    drhst["Scac_Code"] = s.Elements[2].Trim();
                    drhst["Mode_Code"] = s.Elements[3].Trim();

                    LastHdrRow["Carrier_Name"] = s.Elements[2].Trim();
                    string cn = Vit.GetScalar("SELECT Scac_Desc FROM EDI40070 WHERE Scac_Code = '" + s.Elements[2] + "'");
                    if (cn != null)
                        LastHdrRow["Carrier_Name"] = cn;

                    LastHdrRow["Ship_Type"] = s.Elements[3].Trim();
                    string st = Vit.GetScalar("SELECT Mode_Desc FROM EDI40065 WHERE Mode_Code = '" + s.Elements[3] + "'");
                    if (st != null)
                        LastHdrRow["Ship_Type"] = st;
                }
            }
            else
            {
                if (transType == "850")
                {
                    if (s.Elements[2].Trim().Length > 0)
                        dr["Scac_Code"] = s.Elements[2].Trim();
                }
                else
                {
                    if (transType == "830" || transType == "862" || transType == "864")
                    {
                        if (hdrDtl == "H")
                        {
                            DataRow drhst = GetLastRowHist(HdrTbl);
                            drhst["Scac_Code"] = s.Elements[2].Trim();
                        }
                        else
                        {
                            DataRow drdhst = GetLastRowHist(DtlTbl);
                            drdhst["Scac_Code"] = s.Elements[2].Trim();

                            if (s.Elements.Length > 7)
                                drdhst["Route_Code"] = s.Elements[7].Trim();
                        }
                    }


                    if (s.Elements.Length > 7)
                    {
                        if (s.Elements[6] == "IT")
                            dr["Sub_Route_No"] = s.Elements[7].Trim();

                        if (s.Elements[6] == "DE")
                            dr["Main_Route_No"] = s.Elements[7].Trim();
                                                
                    }
                }
            }
        }


        private void ProcessLOC(Segment s)
        {
            DataRow dr = GetLastRow(DtlTable);
            DataRow drdhst = GetLastRowHist(DtlTbl);

            if (s.Elements.Length > 1)
            {
                if (s.Elements[0].Trim() == "11")
                {
                    string dkcd = s.Elements[1].Trim();
                    
                    if (hdrDtl == "D")
                        drdhst["Dock_Code"] = dkcd;

                    if (dkcd.Length > 7)
                        dkcd = s.Elements[1].Trim().Substring(0, 7);

                    if (TpId == "FAURECIA")                 // SAM 8/16/19
                    {
                        dr = GetLastRow(HdrTable);
                        dr["Dock_Code"] = dkcd;
                    }
                    else
                        dr["Dock_Code"] = dkcd;
                }

                if (s.Elements[0].Trim() == "159")                      // SAM FAURECIA 8/16/19
                {
                    if (TpId == "FAURECIA")
                    {
                        if (transType == "DELFOR")
                        {
                            dr = CreateNewDetailRow(s);
                            dr["Storage_Location"] = s.Elements[1].Trim();      // DELFOR in header section
                        }
                        else
                            dr["Storage_Location"] = s.Elements[1].Trim();      // DELJIT in detail section
                    }

                    if (hdrDtl == "D")
                        drdhst["Line_Feed"] = s.Elements[1].Trim();
                }


                //  if (s.Elements[0].Trim() == "159")                    // for GMCH multi locations for 
                //      dr["Delivery_Location"] = s.Elements[1].Trim();   // same plant. Bldgs 7 & 10

                if (s.Elements[0].Trim() == "7")                    // sam new for V.W. 2/23/2012
                    dr["Place_Of_Delivery"] = s.Elements[1].Trim();
            }
        }

        private void ProcessGIN(Segment s)
        {
            DataRow dr = GetLastRow(DtlTable);  // (edi40050);
            if (s.Elements.Length > 1)
            {
                if (s.Elements[0].Trim() == "AL")
                {
                    string[] sub = s.Elements[1].Split(new char[] { ':' });
                    if (sub.Length > 0)
                        dr["Beg_Kb_No"] = sub[0].Trim();
                    if (sub.Length > 1)
                        dr["End_Kb_No"] = sub[1].Trim();
                }
            }
        }


        private void ProcessGIR(Segment s)
        {
            DataRow dr = GetLastRow(DtlTable);  // (edi40050);
            if (s.Elements.Length > 1)
            {
                if (s.Elements[1].Length > 0)
                {
                    string[] sub = s.Elements[1].Split(new char[] { ':' });
                    if (sub[1].Trim() == "AL")
                        dr["Pull_Signal"] = sub[0].Trim();                     // Kanban No
                    if (sub[1].Trim() == "AQ")
                        dr["Release_No"] = sub[0].Trim();                      // Release Number
                    if (sub[1].Trim() == "AM")
                        dr["Delivery_Order_No"] = sub[0].Trim();               // Shipment Order Id
                    if (sub[1].Trim() == "BX")
                        dr["Lot_No"] = sub[0].Trim();
                }
            }

            if (s.Elements.Length > 2)
            {
                if (s.Elements[2].Length > 0)
                {
                    string[] sub = s.Elements[2].Split(new char[] { ':' });
                    if (sub[1].Trim() == "AL")
                        dr["Pull_Signal"] = sub[0].Trim();                     // Kanban No
                    if (sub[1].Trim() == "AQ")
                        dr["Release_No"] = sub[0].Trim();                      // Release Number
                    if (sub[1].Trim() == "AM")
                        dr["Delivery_Order_No"] = sub[0].Trim();               // Shipment Order Id
                    if (sub[1].Trim() == "BX")
                        dr["Lot_No"] = sub[0].Trim();
                }
            }

            if (s.Elements.Length > 3)
            {
                if (s.Elements[3].Length > 0)
                {
                    string[] sub = s.Elements[3].Split(new char[] { ':' });
                    if (sub[1].Trim() == "AL")
                        dr["Pull_Signal"] = sub[0].Trim();                     // Kanban No
                    if (sub[1].Trim() == "AQ")
                        dr["Release_No"] = sub[0].Trim();                      // Release Number
                    if (sub[1].Trim() == "AM")
                        dr["Delivery_Order_No"] = sub[0].Trim();               // Shipment Order Id
                    if (sub[1].Trim() == "BX")
                        dr["Lot_No"] = sub[0].Trim();
                }
            }

            if (s.Elements.Length > 4)
            {
                if (s.Elements[4].Length > 0)
                {
                    string[] sub = s.Elements[4].Split(new char[] { ':' });
                    if (sub[1].Trim() == "AL")
                        dr["Pull_Signal"] = sub[0].Trim();                     // Kanban No
                    if (sub[1].Trim() == "AQ")
                        dr["Release_No"] = sub[0].Trim();                      // Release Number
                    if (sub[1].Trim() == "AM")
                        dr["Delivery_Order_No"] = sub[0].Trim();               // Shipment Order Id
                    if (sub[1].Trim() == "BX")
                        dr["Lot_No"] = sub[0].Trim();
                }
            }
        }


        private void ProcessPIA(Segment s)
        {
            DataRow dr = GetLastRow(DtlTable);  // (edi40050);

            if (s.Elements.Length > 3)
            {
                if (s.Elements[1].Length > 0)
                {
                    string[] sub = s.Elements[1].Split(new char[] { ':' });

                    if (sub[1].Trim() == "BB")
                        dr["Lot_No"] = sub[0].Trim();
                    if (sub[1].Trim() == "EC")
                        dr["Eng_Change"] = sub[0].Trim();

                    if (sub[1].Trim() == "MP")                      // sam new 11/4/2019 Faurecia - Product ID
                        dr["Project_No"] = sub[0].Trim();
                }

                if (s.Elements[2].Length > 0)
                {
                    string[] sub = s.Elements[2].Split(new char[] { ':' });

                    if (sub[1].Trim() == "BB")
                        dr["Lot_No"] = sub[0].Trim();
                    if (sub[1].Trim() == "EC")
                        dr["Eng_Change"] = sub[0].Trim();

                    if (sub[1].Trim() == "MP")                      // sam new 11/4/2019 Faurecia - Product ID
                        dr["Project_No"] = sub[0].Trim();
                }

                if (s.Elements[3].Length > 0)
                {
                    string[] sub = s.Elements[3].Split(new char[] { ':' });
                    if (sub[1].Trim() == "BB")
                        dr["Lot_No"] = sub[0].Trim();
                    if (sub[1].Trim() == "EC")
                        dr["Eng_Change"] = sub[0].Trim();
                }
            }
            else
            {
                if (s.Elements.Length > 2)
                {
                    if (s.Elements[1].Length > 0)
                    {
                        string[] sub = s.Elements[1].Split(new char[] { ':' });
                        if (sub[1].Trim() == "BB")
                            dr["Lot_No"] = sub[0].Trim();
                        if (sub[1].Trim() == "EC")
                            dr["Eng_Change"] = sub[0].Trim();

                        if (sub[1].Trim() == "MP")                      // sam new 11/4/2019 Faurecia - Product ID
                            dr["Project_No"] = sub[0].Trim();
                    }
                    if (s.Elements[2].Length > 0)
                    {
                        string[] sub = s.Elements[2].Split(new char[] { ':' });
                        if (sub[1].Trim() == "BB")
                            dr["Lot_No"] = sub[0].Trim();
                        if (sub[1].Trim() == "EC")
                            dr["Eng_Change"] = sub[0].Trim();

                        if (sub[1].Trim() == "SA")                      // sam new 11/18/2019 Faurecia - Supplier Article No.
                            dr["Release_No"] = sub[0].Trim();
                    }
                }
                else
                {
                    if (s.Elements[1].Length > 0)
                    {
                        string[] sub = s.Elements[1].Split(new char[] { ':' });
                        if (sub[1].Trim() == "BB")
                            dr["Lot_No"] = sub[0].Trim();
                        if (sub[1].Trim() == "EC")
                            dr["Eng_Change"] = sub[0].Trim();

                        if (sub[1].Trim() == "MP")                      // sam new 11/4/2019 Faurecia - Product ID
                            dr["Project_No"] = sub[0].Trim();
                    }
                }
            }
        }



        private void ProcessPAC(Segment s)                // Sam 9/13/2018 new to use on GM 2D Barcode for Container-Type
        {
            DataRow dr = GetLastRow(DtlTable);            // (edi40050);
            DataRow drdhst = GetLastRowHist(DtlTbl);

            if (s.Elements.Length > 2)
            {
                if (s.Elements[2].Length > 0)
                {
                    if (TpId == "FAURECIA")
                    {
                        int indx = s.Elements[2].IndexOf(':');
                        //  string[] sub = s.Elements[2].Split(new char[] { ':' });
                        string cntr = s.Elements[2].Substring(0, indx);
                        dr["Container_Style"] = cntr;               // sub[0];  // SAM NEW 11/18/2019 FOR Faurecia ASN & BARCODE.

                        drdhst["Cntr_Type"] = cntr;
                    }
                    else
                    {
                        string[] sub = s.Elements[2].Split(new char[] { ':' });
                        dr["Container_Style"] = sub[0];                     //  s.Elements[2].Trim();
                    }
                }
            }
        }


    //============================================================================================

        private void ProcessHL(Segment s)
        {
            DataRow drdhst;

            if (transType == "856" && s.Elements[2] == "I")
            {

                if (frstHLi == "Y")                         // first time = "Y";
                    drdhst = GetLastRowHist(DtlTbl57);        // Get last LIN row
                else
                    drdhst = CreateNewDetailRow20057(s);   // create a new row for each HL*I

                if (s.Elements.Length > 2)
                {
                    drdhst["Vendor_Order_No"] = voNum;
                    drdhst["Eng_Change"] = echg;
                }

                frstHLi = "N";
            }
        }

    //==============================================================================================

        private void ProcessFST(Segment s)
        {
            DataRow dr = GetLastRow(DtlTable);              // (edi40050)
            DataRow drdhst;

            if (frstFst == "Y")                         // first time = "Y", then reset back to "Y" after LIN and after SE.
                drdhst = GetLastRowHist(DtlTbl);        // Get last LIN row
            else
                drdhst =  CreateNewDetailRow20031(s);   // create a new row for each FST after the 1st one has been processed.

            if (s.Elements.Length > 3)
            {
                CultureInfo CINFO = new CultureInfo("en-US");
                string[] expFormats = new string[] { "yyMMdd", "yyyyMMdd" };
                DateTime sDt = DateTime.ParseExact(s.Elements[3].Trim(), expFormats, CINFO, DateTimeStyles.NoCurrentDateDefault);
                
                drdhst["Ship_Date"] = sDt;
                drdhst["Ship_Quantity"] = int.Parse(s.Elements[0]);
                
                
                if (TpId == "HYUNDAI" && s.Elements.Length > 6)
                {
                    if (s.Elements[5] == "002")
                        dr["Ship_Delv_Time"] = s.Elements[6].Trim();
                }


                if (s.Elements.Length > 8)                              // SAM 
                {
                    string qlf = "";

                    if (s.Elements[7] == "DO")              // SAM 1-18-2011 for Isuzu
                    {
                        qlf = "DO";

                        string don = s.Elements[8].Trim();

                     //   CultureInfo CINFO = new CultureInfo("en-US");
                     //   string[] expFormats = new string[] { "yyMMdd", "yyyyMMdd" };
                        DateTime shppDt = DateTime.ParseExact(s.Elements[3].Trim(), expFormats, CINFO, DateTimeStyles.NoCurrentDateDefault);

                        if (TpId == "CALSONIC" && don.Length > 0)
                            UpdateEDI40055(shpTo, prtNum, shppDt, don);      // SAM 9/6/2019 FOR CALSONIC Barcode

                        if (TpId == "TOYOTA" && don.Length > 0)
                            UpdateToyota40055(shpTo, prtNum, shppDt, don, qlf);   // SAM 10/21/2019 FOR TOYOTA

                        if (don.Length > 11)
                            don = don.Substring(0, 11);

                        dr["Delivery_Order_No"] = don;        // SAM
                    }


                    if (s.Elements[7] == "MA")
                    {
                        qlf = "MA";

                        string mnfst = s.Elements[8].Trim();

                   //     CultureInfo CINFO = new CultureInfo("en-US");
                   //     string[] expFormats = new string[] { "yyMMdd", "yyyyMMdd" };
                        DateTime shppDt = DateTime.ParseExact(s.Elements[3].Trim(), expFormats, CINFO, DateTimeStyles.NoCurrentDateDefault);

                        if (TpId == "TOYOTA" && mnfst.Length > 0)
                            UpdateToyota40055(shpTo, prtNum, shppDt, mnfst, qlf);   // SAM 10/21/2019 FOR TOYOTA

                        dr["Manifest_No"] = mnfst;
                    }

                }

                CultureInfo CI = new CultureInfo("en-US");
                string[] expectedFormats = new string[] { "yyMMdd", "yyyyMMdd" };
                LastFSTDate = DateTime.ParseExact(s.Elements[3].Trim(), expectedFormats, CI, DateTimeStyles.NoCurrentDateDefault);   // save to use in JIT process.
            }
            frstFst = "N";
        }


        // SAM 10/21/2019 FOR TOYOTA - Store FST Dates with Delivery Order Numbers "DO" and Manifest No. "MA" for each FST Date.
        private void UpdateToyota40055(string shpto, string prtn, DateTime shpdt, string val, string qlfr)
        {
            string sdat = shpdt.ToShortDateString();

            int seq = 1;
            string tim = "1200";
            DateTime Time1 = DateTime.ParseExact(tim, "HHmm", null);
            DateTime tmpTime = new DateTime(1900, 1, 1, Time1.Hour, Time1.Minute, 0);

            string sql = string.Format(@"SELECT * FROM EDI40055 WHERE Mfg_Plant = '{0}' AND Part_Number = '{1}' AND Ship_Date = '{2}' AND TIME1 = '{3}'", shpto, prtn, sdat, tmpTime);

            DataTable dt = Vit.getTable(sql);
            if (dt.Rows.Count == 0)             // if record doesn't exist then add it.
            {
                sql = string.Format(@"INSERT INTO EDI40055 VALUES ('{0}', '{1}', '{2}', '{3}', '{4}', '{5}', '{6}', '{7}', '{8}', '{9}', '{10}', '{11}')", new object[] { shpto, prtn, sdat, tmpTime, seq, 0, val, "", qlfr, "", null, null });
                Vit.UpdateDB(sql);
            }
            else
            {
                sql = string.Format(@"UPDATE EDI40055 SET Order_No = '{0}', Batch_No = '{1}' WHERE Mfg_Plant = '{2}' AND Part_Number = '{3}' AND Ship_Date = '{4}' AND TIME1 = '{5}'", new object[] { val, qlfr, shpto, prtn, sdat, tmpTime });
                Vit.UpdateDB(sql);
            }
        }



        // SAM 9/6/2019 FOR CALSONIC Barcode Label - Store FST Dates with Delivery Order Numbers "DO" for each FST Date.
        private void UpdateEDI40055(string shpto, string prtn, DateTime shpdt, string dono)
        {
            string sdat = shpdt.ToShortDateString();

            int indx = dono.IndexOf("-");

            string ponmbr = dono.Substring(0, indx);
            string linrel = dono.Substring(indx + 1);

            //string sql = string.Format(@"SELECT * FROM EDI42000 WHERE Mfg_Source = '{0}' AND Part_Number = '{1}' AND Ship_Date = '{2}'", shpto, prtn, sdat);

            //DataTable dt = Vit.getTable(sql);
            //if (dt.Rows.Count == 0)             // if record doesn't exist then add it.
            //{
            //    sql = string.Format(@"INSERT INTO EDI42000 VALUES ('{0}', '{1}', '{2}', '{3}', '{4}', '{5}', '{6}', '{7}')", new object[] { shpto, prtn, sdat, dono, ponmbr, linrel, "", "" });
            //    Vit.UpdateDB(sql);
            //}
            //else
            //{
            //    sql = string.Format(@"UPDATE EDI42000 SET Delivery_Order_No = '{0}', Po_No = '{1}', Line_Release = '{2}' WHERE Mfg_Source = '{3}' AND Part_Number = '{4}' AND Ship_Date = '{5}'", new object[] { dono, ponmbr, linrel, shpto, prtn, sdat });
            //    Vit.UpdateDB(sql);
            //}

            int seq = 1;
            string tim = "1200";
            DateTime Time1 = DateTime.ParseExact(tim, "HHmm", null);
            DateTime tmpTime = new DateTime(1900, 1, 1, Time1.Hour, Time1.Minute, 0);

            string sql = string.Format(@"SELECT * FROM EDI40055 WHERE Mfg_Plant = '{0}' AND Part_Number = '{1}' AND Ship_Date = '{2}' AND TIME1 = '{3}'", shpto, prtn, sdat, tmpTime);

            DataTable dt = Vit.getTable(sql);
            if (dt.Rows.Count == 0)             // if record doesn't exist then add it.
            {
                sql = string.Format(@"INSERT INTO EDI40055 VALUES ('{0}', '{1}', '{2}', '{3}', '{4}', '{5}', '{6}', '{7}', '{8}', '{9}', '{10}', '{11}')", new object[] { shpto, prtn, sdat, tmpTime, seq, 0, ponmbr, "", "", linrel, null, null });
                Vit.UpdateDB(sql);
            }
            else
            {
                sql = string.Format(@"UPDATE EDI40055 SET Order_No = '{0}', Job_Seq_No = '{1}' WHERE Mfg_Plant = '{2}' AND Part_Number = '{3}' AND Ship_Date = '{4}' AND TIME1 = '{5}'", new object[] { ponmbr, linrel, shpto, prtn, sdat, tmpTime });
                Vit.UpdateDB(sql);
            }

        }


//==================================================================================================
//==================================================================================================


        private DataRow CreateNewHeaderRow()
        {
            if (HdrTable.Rows.Count == 0)
                HdrTable.Rows.Add(HdrTable.NewRow());

            return HdrTable.Rows[0];
        }

        private DataRow CreateNewHeaderRow(Segment s)
        {
            DataRow dr;
            if (!newHdrRow)                     // first time = false
            {
                newHdrRow = true;
                dr = CreateNewRow(HdrTable);        // creates a new datarow and adds to HdrTable.

                if (transType == "856")
                {
                    if (HdrTable.Rows.Count > 1)
                    {
                        for (int i = 0; i < HdrTable.Columns.Count; i++)
                            dr[i] = HdrTable.Rows[0][i];
                    }
                }
            }
            else
                dr = LastHdrRow;

            if (transType == "856")
            {
                if (s.SegmentName == "LIN")
                    newHdrRow = false;
            }

            if (transType == "830")
            {
                if (s.SegmentName == "LIN")
                    newHdrRow = false;
            }
                        
            return dr;
        }

        //===============================================================================================================

        private DataRow CreateNewDetailRow(Segment s)
        {
            DataRow dr;
            if (!newDtlRow)                 // first time false
            {
                newDtlRow = true;
                dr = CreateNewRow(DtlTable);                                  // sam

                if (transType == "850")                                      // sam
                {
                    if (DtlTable.TableName != "EDI850TM")
                        dr["Plant_Id"] = HdrTable.Rows[0]["Plant_Id"];
                }
                else if (transType == "856")                                // sent here from SN1 segment.
                {
                    dr["Vendor_Order"] = LastHdrRow["Vendor_Order"];
                    dr["BOL_Num"] = LastHdrRow["BOL_Num"];
                    dr["Cust_Part_Num"] = LastHdrRow["Cust_Part_Num"];
                }
                else if (transType == "810")                                // SAM 12/2/2019 for ICI 810
                {
                    dr["Tp_Id"] = LastHdrRow["Tp_Id"];
                    dr["INVCNMBR"] = LastHdrRow["INVCNMBR"];
                }
                else
                {
                    if (transType != "830" || (TpId != "CHRY" && TpId != "CHRYAWT" && TpId != "CHRYGS"))     // sam 9/26/2018 new to skip 830 Chry. Doing in N1 seg.
                    {
                        if (HdrTable.Rows[0]["Mfg_Plant"].ToString().Trim().Length == 0 && transType == "846")              // SAM 10/3/2023 added  "transType == "846" to end of if statement. 
                            dr["Mfg_Plant"] = HdrTable.Rows[0]["Plant_Id"];       // sam use plant Id - for honda 846
                        else
                            dr["Mfg_Plant"] = HdrTable.Rows[0]["Mfg_Plant"];
                    }
                }

                if (TsType == "UNB")
                {
                    dr["Po_No"] = poNo;
                    dr["Delivery_Schedule_No"] = delSchedNo;
                    dr["Transport_Route"] = transRoute;
                }
            }
            else
                dr = LastDtlRow;

            if (transType == "856")
            {
                if (s.SegmentName == "SN1")
                    newDtlRow = false;
            }
            else if (s.SegmentName == "LIN" || s.SegmentName == "PO1")            // sam added "PO1" for 850
                newDtlRow = false;

            return dr;
        }



        private DataRow CreateNewSubRow(Segment s)
        {
            if (transType == "810" || transType == "846" || transType == "862" || transType == "850")     // sam 3/11/2011 "850"
            {
                CreateNewRow(SubTable);

                if (transType == "850")                                         // sam 3/11/2011
                {                                                               // sam
                    LastSubRow["Mfg_Plant"]   = LastDtlRow["Ship_To"];          // sam
                    LastSubRow["Part_Number"] = LastDtlRow["Part_Number"];      // sam ""
                }
                else if (transType == "846" || transType == "862")
                {
                    LastSubRow["Mfg_Plant"]   = LastDtlRow["Mfg_Plant"];
                    LastSubRow["Part_Number"] = LastDtlRow["Part_Number"];
                }

            }
            return LastSubRow;
        }


        //-----------------------------------------------------------------------------------------------
        private DataRow CreateNewRow(DataTable dt)
        {
            DataRow dr = dt.NewRow();
            dt.Rows.Add(dr);
            return dr;
        }

        private DataRow GetLastRow(DataTable dt)
        {
            return (dt != null && dt.Rows.Count > 0) ? dt.Rows[dt.Rows.Count - 1] : null;
        }



    //============================ SAM NEW 01/02/2024 FOR NEW EDI HISTORY TABLES ====================================

        private DataRow CreateNewHeaderRow20030()
        {
            if (HdrTbl.Rows.Count == 0)
                HdrTbl.Rows.Add(HdrTbl.NewRow());

            return HdrTbl.Rows[0];
        }

        private DataRow CreateNewHeaderRow20030(Segment s)
        {
            DataRow dr;
            if (!newHdrRw20030)                     // first time = false
            {
                newHdrRw20030 = true;
                dr = CreateNewRowHist(HdrTbl);        // creates a new datarow and adds to HdrTbl.
                                
            }
            else
                dr = LstHdRow;
                       
            if (transType == "830" || transType == "862")
            {
                if (s.SegmentName == "LIN")
                    newHdrRw20030 = false;
            }

            return dr;
        }

     //===============================================================================================================

        private DataRow CreateNewDetailRow20031(Segment s)
        {
            DataRow dr;
            DataRow prevDr;

            int x = 0;
            string mfgp = "";

            if (!newDtlRw20031)                   // first time false.. Only LIN and every FST or HL*I (856) after the first will hit this section and create a new dtl row.
            {                                     // 1st FST will hit the "GetLastRowHist()"
                newDtlRw20031 = true;
                dr = CreateNewRowHist(DtlTbl);    // create a new detail row.

                if ((TpId == "CHRY" || TpId == "CHRYAWT" || TpId == "CHRYGS" || TpId == "OMMC" || TpId == "OMMCGS") && transType == "830")
                {
                    if (poNum == "NA")
                        dr["Mfg_Plant"] = shpTo;
                                                                                
                    //x = HdrTbl.Rows.Count;
                    //if (x >= 1)
                    //    mfgp = HdrTbl.Rows[x - 1]["Mfg_Plant"].ToString();
                                       
                }
                else
                    dr["Mfg_Plant"] = HdrTbl.Rows[0]["Mfg_Plant"];


                if (s.SegmentName == "FST")
                {                
                    dr["Tp_Id"]       = TpId;
                    dr["Trans_Set"]   = transType;
                    dr["Recv_Date"]   = recvDt;
                    dr["Control_No"]  = ctrlNo;
                    dr["Mfg_Source"]  = sndrId;
                    dr["Mod_Yr"]      = modYr;
                    dr["Mfg_Plant"]   = shpTo;                // HdrTbl.Rows[0]["Mfg_Plant"];
                    dr["Part_Number"] = prtNum;
                    dr["Po_No"]       = poNum;

                    CultureInfo CINFO = new CultureInfo("en-US");
                    string[] expFormats = new string[] { "yyMMdd", "yyyyMMdd" };
                    DateTime sDt = DateTime.ParseExact(s.Elements[3].Trim(), expFormats, CINFO, DateTimeStyles.NoCurrentDateDefault);
                                        
                    dr["Ship_Date"]     = sDt;
                    dr["Ship_Quantity"] = s.Elements[0];

                    if (DtlTbl.Rows.Count > 1)
                    {
                        prevDr = DtlTbl.Rows[DtlTbl.Rows.Count - 2];    // copy last detail row to new row for each FST       
            
                        for (int j = 13; j < DtlTbl.Columns.Count; j++)
                        {
                            if (Vit.GetFieldValue(prevDr, j).Length > 0)
                                dr[j] = prevDr[j];
                        }
                    }
                }


                if (s.SegmentName == "HL")                     // for 856 REF*SE bundle/serial no which is a key (sent multiple times in detail like FST).
                {
                    dr["Tp_Id"]       = TpId;
                    dr["Trans_Set"]   = transType;
                    dr["Recv_Date"]   = recvDt;
                    dr["Control_No"]  = ctrlNo;
                    dr["Mfg_Source"]  = sndrId;
                    dr["Mod_Yr"]      = modYr;
                    dr["Mfg_Plant"]   = HdrTbl.Rows[0]["Mfg_Plant"];
                    dr["Part_Number"] = prtNum;
                    dr["Po_No"]       = poNum;
                //  dr["Bundle_Serial_Num"] = "";
                                       
                    if (DtlTbl.Rows.Count > 1)
                    {
                        prevDr = DtlTbl.Rows[DtlTbl.Rows.Count - 2];    // copy last detail row to new row for each HL       

                        for (int j = 13; j < DtlTbl.Columns.Count; j++)
                        {
                            if (Vit.GetFieldValue(prevDr, j).Length > 0)
                                dr[j] = prevDr[j];
                        }
                    }
                }


                if (s.SegmentName == "QTY")                     // for EDIFACT DELFOR/DELJIT
                {
                    dr["Tp_Id"]       = TpId;
                    dr["Trans_Set"]   = transType;
                    dr["Recv_Date"]   = recvDt;
                    dr["Control_No"]  = ctrlNo;
                    dr["Mfg_Source"]  = sndrId;
                    dr["Mod_Yr"]      = modYr;
                    dr["Mfg_Plant"]   = HdrTbl.Rows[0]["Mfg_Plant"];
                    dr["Part_Number"] = prtNum;
                    dr["Po_No"]       = poNum;

                    if (DtlTbl.Rows.Count > 1)
                    {
                        prevDr = DtlTbl.Rows[DtlTbl.Rows.Count - 2];    // copy last detail row to new row for each HL       

                        for (int j = 13; j < DtlTbl.Columns.Count; j++)
                        {
                            if (Vit.GetFieldValue(prevDr, j).Length > 0)
                                dr[j] = prevDr[j];
                        }
                    }
                }




                if (TpId == "TOYOTA" && transType == "862")         // Toyota doesn't send FST's in 862 (sends them in SHP segment)
                {
                    dr["Tp_Id"]       = TpId;
                    dr["Trans_Set"]   = transType;
                    dr["Recv_Date"]   = recvDt;
                    dr["Control_No"]  = ctrlNo;
                    dr["Mfg_Source"]  = sndrId;
                    dr["Mfg_Plant"]   = HdrTbl.Rows[0]["Mfg_Plant"];
                    dr["Part_Number"] = prtNum;
                    dr["Po_No"]       = poNum;
                                
                }

            }
            else
                dr = LstDtRow;

       
            
            
            if (s.SegmentName == "FST")     
            {            
                newDtlRw20031 = false;
            }


            if (s.SegmentName == "HL")
            {
                newDtlRw20031 = false;
            }

            if (s.SegmentName == "QTY")
            {
                newDtlRw20031 = false;
            }


            if (s.SegmentName == "LIN")
            {
                // update header file keys
                
                int i = HdrTbl.Rows.Count;          // SAM 3/17/2026 added index i and used in HdrTbl.Rows[] below.
                int n = i;

                if (i >= 1)
                    n = n - 1;

                HdrTbl.Rows[n]["Tp_Id"]        = TpId;
                HdrTbl.Rows[n]["Trans_Set"]    = transType;
                HdrTbl.Rows[n]["Recv_Date"]    = recvDt;
                HdrTbl.Rows[n]["Control_No"]   = ctrlNo;
                HdrTbl.Rows[n]["Mfg_Source"]   = sndrId;
                HdrTbl.Rows[n]["Mod_Yr"]       = modYr;              // SAM 3/22/2026 
                HdrTbl.Rows[n]["Part_Number"]  = prtNum;             // SAM 3/13/2026 Added Part_Number to header table.
                HdrTbl.Rows[n]["Rel_Num"]      = relNum;
                HdrTbl.Rows[n]["Reference_No"] = refNum;
                HdrTbl.Rows[n]["Purpose_Cd"]   = purpCd;
                HdrTbl.Rows[n]["Sender_Id"]    = sndrId;
                HdrTbl.Rows[n]["Recver_Id"]    = rcvrId;

                if (i > 1)
                {
                    HdrTbl.Rows[n]["Mod_Yr"]        = HdrTbl.Rows[n-1]["Mod_Yr"];               // SAM 3/22/2026
                    
                    HdrTbl.Rows[n]["Mfg_Plant"] = shpTo;
                  
             //     HdrTbl.Rows[n]["Mfg_Plant"]     = HdrTbl.Rows[n-1]["Mfg_Plant"];            // SAM 3/13/2026 write these fields from the previous row to the new row created.
                    HdrTbl.Rows[n]["Rel_Num"]       = HdrTbl.Rows[n-1]["Rel_Num"];
                    HdrTbl.Rows[n]["Reference_No"]  = HdrTbl.Rows[n-1]["Reference_No"];         // SAM ""
                    HdrTbl.Rows[n]["Rel_Date_Po"]   = HdrTbl.Rows[n-1]["Rel_Date_Po"];          // SAM ""
                    HdrTbl.Rows[n]["Supplier_Code"] = HdrTbl.Rows[n-1]["Supplier_Code"];        // SAM ""
                }



                // update detail file keys
                dr["Tp_Id"]       = TpId;
                dr["Trans_Set"]   = transType;
                dr["Recv_Date"]   = recvDt;
                dr["Control_No"]  = ctrlNo;
                dr["Mfg_Source"]  = sndrId;
                dr["Mod_Yr"]      = modYr;
                dr["Mfg_Plant"]   = shpTo;        // HdrTbl.Rows[0]["Mfg_Plant"];
                dr["Part_Number"] = prtNum;
                dr["Po_No"]       = poNum;

                newDtlRw20031 = false;
            }

            
            //if (TpId == "TOYOTA" && s.SegmentName == "SHP")         // Toyota 862 uses SHP for ship date & qty instead of FST.
            //    newDtlRw20031 = false;

            return dr;
        }
        
        
        private DataRow CreateNewRowHist(DataTable dt)
        {
            DataRow dr = dt.NewRow();
            dt.Rows.Add(dr);
            return dr;
        }

        private DataRow GetLastRowHist(DataTable dt)
        {            
            return (dt != null && dt.Rows.Count > 0) ? dt.Rows[dt.Rows.Count - 1] : null;
        }



     //============================ SAM NEW 03/28/2024 FOR NEW 856 EDI HISTORY TABLES ====================================

        private DataRow CreateNewHeaderRow20056()
        {
            if (HdrTbl56.Rows.Count == 0)
                HdrTbl56.Rows.Add(HdrTbl56.NewRow());

            return HdrTbl56.Rows[0];
        }


        private DataRow CreateNewHeaderRow20056(Segment s)
        {
            DataRow dr;
            if (!newHdrRw20056)                     // first time = false
            {
                newHdrRw20056 = true;
                dr = CreateNewRowHist(HdrTbl56);        // creates a new datarow and adds to HdrTbl56.

            }
            else
                dr = LstHdRow56;
                        
            return dr;
        }

        //===============================================================================================================

        private DataRow CreateNewDetailRow20057(Segment s)
        {
            DataRow dr;
            DataRow prevDr;

            if (!newDtlRw20057)                   // first time false.. Only LIN and 2nd HL*I (856) will hit this section and create a new dtl row.
            {                                     // 1st FST will hit the "GetLastRowHist()"
                newDtlRw20057 = true;
                dr = CreateNewRowHist(DtlTbl57);    // create a new detail row.

                dr["Mfg_Plant"] = HdrTbl56.Rows[0]["Mfg_Plant"];

                
                if (s.SegmentName == "HL")                     // for 856 REF*SE bundle/serial no which is a key (sent multiple times in detail like FST).
                {
                    dr["Tp_Id"]      = TpId;
                    dr["Trans_Set"]  = transType;
                    dr["Recv_Date"]  = recvDt;
                    dr["Control_No"] = ctrlNo;
                    dr["Mfg_Source"] = sndrId;
                    dr["Mfg_Plant"]  = HdrTbl56.Rows[0]["Mfg_Plant"];
                    dr["Part_Number"] = prtNum;
                    dr["Po_No"] = poNum;
                    //  dr["Bundle_Serial_Num"] = "";

                    if (DtlTbl57.Rows.Count > 1)
                    {
                        prevDr = DtlTbl57.Rows[DtlTbl57.Rows.Count - 2];    // copy last detail row to new row for each HL       

                        for (int j = 13; j < DtlTbl57.Columns.Count; j++)
                        {
                            if (Vit.GetFieldValue(prevDr, j).Length > 0)
                                dr[j] = prevDr[j];
                        }
                    }
                }
                              
            }
            else
                dr = LstDtRow57;
                       
            if (s.SegmentName == "HL")
            {
                newDtlRw20057 = false;
            }

            
            if (s.SegmentName == "LIN")
            {
                // update header file keys
                HdrTbl56.Rows[0]["Tp_Id"]      = TpId;
                HdrTbl56.Rows[0]["Trans_Set"]  = transType;
                HdrTbl56.Rows[0]["Recv_Date"]  = recvDt;
                HdrTbl56.Rows[0]["Control_No"] = ctrlNo;
                HdrTbl56.Rows[0]["Mfg_Source"] = sndrId;
                HdrTbl56.Rows[0]["Purpose_Cd"] = purpCd;
                HdrTbl56.Rows[0]["Sender_Id"]  = sndrId;
                HdrTbl56.Rows[0]["Recver_Id"]  = rcvrId;

                // update detail file keys
                dr["Tp_Id"]       = TpId;
                dr["Trans_Set"]   = transType;
                dr["Recv_Date"]   = recvDt;
                dr["Control_No"]  = ctrlNo;
                dr["Mfg_Source"]  = sndrId;
                dr["Mfg_Plant"]   = HdrTbl56.Rows[0]["Mfg_Plant"];
                dr["Part_Number"] = prtNum;
                dr["Po_No"]       = poNum;

                newDtlRw20057 = false;
            }
                      
            return dr;
        }




    //===================================== UPDATE AFTER EACH SE SEGMENT ==============================================

        private void UpdateFiles()
        {
            if (ds != null)
            {
                if (transType == "850")             // sam
                {
                    UpdateEDI850HD();               // sam
                    UpdateEDI850DT();               // sam

                    if (TpId == "HONDA" || TpId == "HONDATV")
                        UpdateEDI850TM();           // sam ......new 03/11/2011
                }
                else if (transType == "856")
                {
                    UpdateOSI20270();               // SAM NEW 4/17/20
                    UpdateEDI40020();
                    UpdateEDI40025();

                    UpdateEDI20056();               // SAM NEW 03/28/2024 856 history tables.
                    UpdateEDI20057();               // SAM
                }
                else if (transType == "810")        // SAM NEW 11/27/2019 FOR ICI 810
                {
                    UpdateEDI80810();               // SAM NEW 10/05/2020
                    UpdateEDI70810();
                    UpdateEDI70815();
                }
                else if (transType == "820")        // SAM NEW 10/29/2020 ICI 820
                {
                    UpdateEDI80820();
                }
                else
                {
                    UpdateEDI40040();
                    UpdateEDI40050();
                    UpdateEDI40055();

                    UpdateEDI20030();               // SAM NEW 01/02/2024 830/862/864 history tables.
                    UpdateEDI20031();               // SAM
                }
            }
        }

                                

        //*************************************** UPDATE EDI850HD TABLE **********************************

        private void UpdateEDI850HD()
        {
            DataTable ediHD = edi850hd;

            if (ediHD != null && ediHD.Rows.Count > 0)
            {
                string plantId = Vit.GetFieldValue(ediHD.Rows[0], "Plant_Id");              // sam
                if (plantId.Length == 0)
                    plantId = shpTo;

                string plantNm = Vit.GetFieldValue(ediHD.Rows[0], "Plant_Name");            // sam

                string docId = Vit.GetFieldValue(ediHD.Rows[0], "Document_Id");
                string shipTo = Vit.GetFieldValue(ediHD.Rows[0], "Ship_To");

                if (shipTo.Length == 0)          // sam - check if N1*ST doesn't exist in header
                    shipTo = shpTo;              // if not then add ship-to from detail of 850

                string stname = Vit.GetFieldValue(ediHD.Rows[0], "Ship_To_Name");          // sam
                string staddr1 = Vit.GetFieldValue(ediHD.Rows[0], "Ship_To_Addr1");         // sam
                string staddr2 = Vit.GetFieldValue(ediHD.Rows[0], "Ship_To_Addr2");         // sam

                if (plantNm.Length == 0)
                    plantNm = stname;


                string supl = Vit.GetFieldValue(ediHD.Rows[0], "Supplier_Code");
                string suplnm = Vit.GetFieldValue(ediHD.Rows[0], "Supplier_Name");
                string crtDt = Vit.GetFieldValue(ediHD.Rows[0], "Create_Date");
                string contact = Vit.GetFieldValue(ediHD.Rows[0], "Contact_Name");

                // new for 850 retail edi......
                string billto = Vit.GetFieldValue(ediHD.Rows[0], "Bill_To");
                string shipfrm = Vit.GetFieldValue(ediHD.Rows[0], "Ship_From");
                string buyercd = Vit.GetFieldValue(ediHD.Rows[0], "Buyer_Cd");
                string vndrcd = Vit.GetFieldValue(ediHD.Rows[0], "Vendor_No");
                string deptno = Vit.GetFieldValue(ediHD.Rows[0], "Department_No");
                string merchtype = Vit.GetFieldValue(ediHD.Rows[0], "Merchandise_Type");
                string potype = Vit.GetFieldValue(ediHD.Rows[0], "PO_Type");
                string storeno = Vit.GetFieldValue(ediHD.Rows[0], "Store_No");
                string promono = Vit.GetFieldValue(ediHD.Rows[0], "Promo_Deal_No");
                string paymthd = Vit.GetFieldValue(ediHD.Rows[0], "Pay_Method");
                string transmode = Vit.GetFieldValue(ediHD.Rows[0], "Transport_Mode");
                string scaccd = Vit.GetFieldValue(ediHD.Rows[0], "Scac_Cd");
                string custref = Vit.GetFieldValue(ediHD.Rows[0], "Cust_Ref_No");


                string sql = string.Format(@"select * from EDI850HD where Plant_Id = '{0}'", plantId);

                DataTable dt = Vit.getTable(sql);

                if (dt.Rows.Count == 0)
                    sql = string.Format(@"insert into EDI850HD values('{0}', '{1}', '{2}', '{3}', '{4}', '{5}', '{6}', '{7}', '{8}', '{9}', '{10}', '{11}', '{12}', '{13}', '{14}', '{15}', '{16}', '{17}', '{18}', '{19}', '{20}', '{21}', '{22}', '{23}')", new object[] { plantId, plantNm, docId, shipTo, stname, staddr1, staddr2, supl, suplnm, crtDt, contact, billto, shipfrm, buyercd, vndrcd, deptno, merchtype, potype, storeno, promono, paymthd, transmode, scaccd, custref });
                else
                {
                    if (plantNm.Length == 0)
                        plantNm = Vit.GetFieldValue(dt.Rows[0], "Plant_Name");
                    if (docId.Length == 0)
                        docId = Vit.GetFieldValue(dt.Rows[0], "Document_Id");
                    if (shipTo.Length == 0)
                        shipTo = Vit.GetFieldValue(dt.Rows[0], "Ship_To");
                    if (stname.Length == 0)
                        stname = Vit.GetFieldValue(dt.Rows[0], "Ship_To_Name");
                    if (staddr1.Length == 0)
                        staddr1 = Vit.GetFieldValue(dt.Rows[0], "Ship_To_Addr1");
                    if (staddr2.Length == 0)
                        staddr2 = Vit.GetFieldValue(dt.Rows[0], "Ship_To_Addr2");

                    if (supl.Length == 0)
                        supl = Vit.GetFieldValue(dt.Rows[0], "Supplier_Code");
                    if (suplnm.Length == 0)
                        suplnm = Vit.GetFieldValue(dt.Rows[0], "Supplier_Name");
                    if (crtDt.Length == 0)
                        crtDt = Vit.GetFieldValue(dt.Rows[0], "Create_Date");
                    if (contact.Length == 0)
                        contact = Vit.GetFieldValue(dt.Rows[0], "Contact_Name");

                    // new for 850 retail edi....
                    if (billto.Length == 0)
                        billto = Vit.GetFieldValue(dt.Rows[0], "Bill_To");
                    if (shipfrm.Length == 0)
                        shipfrm = Vit.GetFieldValue(dt.Rows[0], "Ship_From");
                    if (buyercd.Length == 0)
                        buyercd = Vit.GetFieldValue(dt.Rows[0], "Buyer_Cd");
                    if (vndrcd.Length == 0)
                        vndrcd = Vit.GetFieldValue(dt.Rows[0], "Vendor_No");

                    if (deptno.Length == 0)
                        deptno = Vit.GetFieldValue(dt.Rows[0], "Department_No");
                    if (merchtype.Length == 0)
                        merchtype = Vit.GetFieldValue(dt.Rows[0], "Merchandise_Type");
                    if (potype.Length == 0)
                        potype = Vit.GetFieldValue(dt.Rows[0], "PO_Type");
                    if (storeno.Length == 0)
                        storeno = Vit.GetFieldValue(dt.Rows[0], "Store_No");
                    if (promono.Length == 0)
                        promono = Vit.GetFieldValue(dt.Rows[0], "Promo_Deal_No");

                    if (paymthd.Length == 0)
                        paymthd = Vit.GetFieldValue(dt.Rows[0], "Pay_Method");
                    if (transmode.Length == 0)
                        transmode = Vit.GetFieldValue(dt.Rows[0], "Transport_Mode");
                    if (scaccd.Length == 0)
                        scaccd = Vit.GetFieldValue(dt.Rows[0], "Scac_Cd");
                    if (custref.Length == 0)
                        custref = Vit.GetFieldValue(dt.Rows[0], "Cust_Ref_No");


                    sql = string.Format(@"update EDI850HD set Supplier_Code = '{0}', Supplier_Name = '{1}', Document_Id = '{2}', Create_Date = '{3}', Contact_Name = '{4}', Ship_To = '{5}', Plant_Name = '{6}', Ship_To_Name = '{7}', Ship_To_Addr1 = '{8}', Ship_To_Addr2 = '{9}', Bill_To = '{10}', Ship_From = '{11}', Buyer_Cd = '{12}', Vendor_No = '{13}', Department_No = '{14}', Merchandise_Type = '{15}', PO_Type = '{16}', Store_No = '{17}', Promo_Deal_No = '{18}', Pay_Method = '{19}', Transport_Mode = '{20}', Scac_Cd = '{21}', Cust_Ref_No = '{22}' where Plant_Id = '{23}'", new object[] { supl, suplnm, docId, crtDt, contact, shipTo, plantNm, stname, staddr1, staddr2, billto, shipfrm, buyercd, vndrcd, deptno, merchtype, potype, storeno, promono, paymthd, transmode, scaccd, custref, plantId });
                }
                Vit.UpdateDB(sql);




                // UPDATE 862 FILES WITH 850 DATA PER MIKE FOR BARCODING...4/13/2011 --------------------------------------------------------

                //shipTo = Vit.GetFieldValue(ediHD.Rows[0], "Ship_To");

                //if (shipTo.Length == 0)          // sam - check if N1*ST doesn't exist in header
                //    shipTo = shpTo;              // if not then add ship-to from detail of 850

                //supl   = Vit.GetFieldValue(ediHD.Rows[0], "Supplier_Code");
                //suplnm = Vit.GetFieldValue(ediHD.Rows[0], "Supplier_Name");
                //string icons  = "";
                //string shpfrm = Vit.GetFieldValue(ediHD.Rows[0], "Ship_From");
                //string issuer = "";
                //billto = Vit.GetFieldValue(ediHD.Rows[0], "Bill_To");
                //string ultdest = "";
                //string orderby = "";
                //string origIa  = "";
                //plantId = Vit.GetFieldValue(ediHD.Rows[0], "Plant_Id");
                //plantNm = Vit.GetFieldValue(ediHD.Rows[0], "Plant_Name");
                //stname = Vit.GetFieldValue(ediHD.Rows[0], "Ship_To_Name");          // sam
                //staddr1 = Vit.GetFieldValue(ediHD.Rows[0], "Ship_To_Addr1");         // sam
                //staddr2 = Vit.GetFieldValue(ediHD.Rows[0], "Ship_To_Addr2");         // sam

                //string expdelvdt = "";              // Vit.GetFieldValue(edi4, "Expected_Delv_Date");
                //string expdelvtm = "";              // Vit.GetFieldValue(edi4, "Expected_Delv_Time");
                //string planedt   = "";              // Vit.GetFieldValue(edi4, "P_Lane_Date");
                //string planetm   = "";              // Vit.GetFieldValue(edi4, "P_Lane_Time");
                //string hdrDock   = "";              // Vit.GetFieldValue(edi4, "Dock_Code");               
                //string sellAcct  = "";              // Vit.GetFieldValue(edi4, "Sellers_Acct_No"); 


                //if (supl.Length == 0)
                //    supl = shpfrm;

                //sql = string.Format(@"select * from EDI40040 where Mfg_Plant = '{0}'", shipTo);
                //dt = Vit.getTable(sql);

                //if (dt.Rows.Count == 0)          // if record doesn't exist then add
                //    sql = string.Format(@"insert into EDI40040 values('{0}', '{1}', '{2}', '{3}', '{4}', '{5}', '{6}', '{7}', '{8}', '{9}', '{10}', '{11}', '{12}', '{13}', '{14}', '{15}', '{16}', '{17}', '{18}', '{19}', '{20}')", new object[] { shipTo, supl, suplnm, icons, shpfrm, issuer, billto, ultdest, orderby, origIa, plantId, plantNm, stname, staddr1, staddr2, expdelvdt, expdelvtm, planedt, planetm, hdrDock, sellAcct });
                //else
                //{                               // else update record.
                //    if (supl.Length == 0)
                //        supl = Vit.GetFieldValue(dt.Rows[0], "Supplier_Code");
                //    if (suplnm.Length == 0)
                //        suplnm = Vit.GetFieldValue(dt.Rows[0], "Supplier_Name");
                //    if (shpfrm.Length == 0)
                //        shpfrm = Vit.GetFieldValue(dt.Rows[0], "Ship_From");
                //    if (billto.Length == 0)
                //        billto = Vit.GetFieldValue(dt.Rows[0], "Bill_To");
                //    if (plantId.Length == 0)
                //        plantId = Vit.GetFieldValue(dt.Rows[0], "Plant_Id");
                //    if (plantNm.Length == 0)
                //        plantNm = Vit.GetFieldValue(dt.Rows[0], "Plant_Name");
                //    if (stname.Length == 0)
                //        stname = Vit.GetFieldValue(dt.Rows[0], "Ship_To_Name");
                //    if (staddr1.Length == 0)
                //        staddr1 = Vit.GetFieldValue(dt.Rows[0], "Ship_To_Addr1");
                //    if (staddr2.Length == 0)
                //        staddr2 = Vit.GetFieldValue(dt.Rows[0], "Ship_To_Addr2");


                //    sql = string.Format(@"update EDI40040 set Supplier_Code = '{0}', Supplier_Name = '{1}', Int_Consignee = '{2}', Ship_From = '{3}', Rlse_Issuer = '{4}', Bill_To = '{5}', Ultimate_Dest = '{6}', Ordered_By = '{7}', Orig_Inv_Advice_No = '{8}', Plant_Id = '{9}', Plant_Name = '{10}', Ship_To_Name = '{11}', Ship_To_Addr1 = '{12}', Ship_To_Addr2 = '{13}', Expected_Delv_Date = '{14}', Expected_Delv_Time = '{15}', P_Lane_Date = '{16}', P_Lane_Time = '{17}', Dock_Code = '{18}', Sellers_Acct_No = '{19}' where Mfg_Plant = '{20}'", new object[] { supl, suplnm, icons, shpfrm, issuer, billto, ultdest, orderby, origIa, plantId, plantNm, stname, staddr1, staddr2, expdelvdt, expdelvtm, planedt, planetm, hdrDock, sellAcct, shipTo });
                //}
                //Vit.UpdateDB(sql);

            }
        }


        //*************************************** UPDATE EDI850DT TABLE **********************************

        private void UpdateEDI850DT()
        {
            DataTable ediDT = edi850dt;

            if (ediDT != null && ediDT.Rows.Count > 0)
            {

                foreach (DataRow dr850 in ediDT.Rows)
                {
                    string plntId = Vit.GetFieldValue(dr850, "Plant_Id");
                    if (plntId.Length == 0)
                        plntId = shpTo;

                    string prtNo = Vit.GetFieldValue(dr850, "Part_Number");
                    string pono = Vit.GetFieldValue(dr850, "Po_No");             // sam
                    if (pono.Length == 0)
                        pono = poNum;

                    string shipTo = Vit.GetFieldValue(dr850, "Ship_To");
                    string shipNm = Vit.GetFieldValue(dr850, "Ship_To_Name");
                    string shipAd1 = Vit.GetFieldValue(dr850, "Ship_To_Addr1");
                    string shipAd2 = Vit.GetFieldValue(dr850, "Ship_To_Addr2");

                    string prtdesc = Vit.GetFieldValue(dr850, "Part_Desc");         // sam
                    string engch = Vit.GetFieldValue(dr850, "Eng_Change");        // sam
                    string projno = Vit.GetFieldValue(dr850, "Project_No");
                    string cntr = Vit.GetFieldValue(dr850, "Cntr_Type");
                    string scaccd = Vit.GetFieldValue(dr850, "Scac_Code");         // sam

                    string shpqlf = Vit.GetFieldValue(dr850, "Ship_Delv_Qlf");     // sam
                    string shpdat = Vit.GetFieldValue(dr850, "Ship_Delv_Date");
                    string shptim = Vit.GetFieldValue(dr850, "Ship_Delv_Time");

                    //string authno  = Vit.GetFieldValue(dr850, "Ship_Auth_No");
                    string authno = "P-" + pono;


                    // new for 850 retail edi......
                    string vnditem = Vit.GetFieldValue(dr850, "Vendors_Item_No");
                    string upcprod = Vit.GetFieldValue(dr850, "UPC_Prod_Cd");
                    string upccase = Vit.GetFieldValue(dr850, "UPC_Case_Cd");
                    string eancode = Vit.GetFieldValue(dr850, "EAN_Cd");
                    string gtincode = Vit.GetFieldValue(dr850, "GTIN_Cd");
                    string colorcd = Vit.GetFieldValue(dr850, "Buyers_Color_Cd");
                    string sizecode = Vit.GetFieldValue(dr850, "Buyers_Size_Cd");
                    string styleno = Vit.GetFieldValue(dr850, "Style_No");
                    string packqty = Vit.GetFieldValue(dr850, "Pack_Qty");
                    string inpackq = Vit.GetFieldValue(dr850, "Inner_Pack_Qty");
                    string deptcode = Vit.GetFieldValue(dr850, "Depart_Cd");
                    string storeid = Vit.GetFieldValue(dr850, "Store_ID");

                    // string sql = string.Format(@"select * from EDI850DT where Plant_Id = '{0}' AND Part_Number = '{1}' AND Po_No = '{2}'", plntId, prtNo, pono);
                    string sql = string.Format(@"select * from EDI850DT where Plant_Id = '{0}' AND Po_No = '{1}'", plntId, pono);

                    DataTable dt = Vit.getTable(sql);
                    if (dt.Rows.Count == 0)         // if record doesn't exist then add it.
                    {
                        sql = string.Format(@"insert into EDI850DT values('{0}', '{1}', '{2}', '{3}', '{4}', '{5}', '{6}', '{7}', '{8}', '{9}', '{10}', '{11}', '{12}', '{13}', '{14}', '{15}', '{16}', '{17}', '{18}', '{19}', '{20}', '{21}', '{22}', '{23}', '{24}', '{25}', '{26}', '{27}')", new object[] { plntId, prtNo, pono, shipTo, shipNm, shipAd1, shipAd2, prtdesc, engch, projno, cntr, scaccd, shpqlf, shpdat, shptim, authno, vnditem, upcprod, upccase, eancode, gtincode, colorcd, sizecode, styleno, packqty, inpackq, deptcode, storeid });
                        Vit.UpdateDB(sql);
                    }
                    else
                    {                               // else update existing record
                        if (shipTo.Length == 0)
                            shipTo = Vit.GetFieldValue(dt.Rows[0], "Ship_To");
                        if (shipNm.Length == 0)
                            shipNm = Vit.GetFieldValue(dt.Rows[0], "Ship_To_Name");
                        if (shipAd1.Length == 0)
                            shipAd1 = Vit.GetFieldValue(dt.Rows[0], "Ship_To_Addr1");
                        if (shipAd2.Length == 0)
                            shipAd2 = Vit.GetFieldValue(dt.Rows[0], "Ship_To_Addr2");

                        if (prtdesc.Length == 0)
                            prtdesc = Vit.GetFieldValue(dt.Rows[0], "Part_Desc");
                        if (engch.Length == 0)
                            engch = Vit.GetFieldValue(dt.Rows[0], "Eng_Change");

                        if (projno.Length == 0)
                            projno = Vit.GetFieldValue(dt.Rows[0], "Project_No");
                        if (cntr.Length == 0)
                            cntr = Vit.GetFieldValue(dt.Rows[0], "Cntr_Type");
                        if (scaccd.Length == 0)
                            scaccd = Vit.GetFieldValue(dt.Rows[0], "Scac_Code");
                        if (shpqlf.Length == 0)
                            shpqlf = Vit.GetFieldValue(dt.Rows[0], "Ship_Delv_Qlf");
                        if (shpdat.Length == 0)
                            shpdat = Vit.GetFieldValue(dt.Rows[0], "Ship_Delv_Date");
                        if (shptim.Length == 0)
                            shptim = Vit.GetFieldValue(dt.Rows[0], "Ship_Delv_Time");
                        if (authno.Length == 0)
                            authno = Vit.GetFieldValue(dt.Rows[0], "Ship_Auth_No");


                        // new for 850 retail edi.....
                        if (vnditem.Length == 0)
                            vnditem = Vit.GetFieldValue(dt.Rows[0], "Vendors_Item_No");
                        if (upcprod.Length == 0)
                            upcprod = Vit.GetFieldValue(dt.Rows[0], "UPC_Prod_Cd");
                        if (upccase.Length == 0)
                            upccase = Vit.GetFieldValue(dt.Rows[0], "UPC_Case_Cd");
                        if (eancode.Length == 0)
                            eancode = Vit.GetFieldValue(dt.Rows[0], "EAN_Cd");
                        if (gtincode.Length == 0)
                            gtincode = Vit.GetFieldValue(dt.Rows[0], "GTIN_Cd");
                        if (colorcd.Length == 0)
                            colorcd = Vit.GetFieldValue(dt.Rows[0], "Buyers_Color_Cd");
                        if (sizecode.Length == 0)
                            sizecode = Vit.GetFieldValue(dt.Rows[0], "Buyers_Size_Cd");
                        if (styleno.Length == 0)
                            styleno = Vit.GetFieldValue(dt.Rows[0], "Style_No");
                        if (packqty.Length == 0)
                            packqty = Vit.GetFieldValue(dt.Rows[0], "Pack_Qty");
                        if (inpackq.Length == 0)
                            inpackq = Vit.GetFieldValue(dt.Rows[0], "Inner_Pack_Qty");
                        if (deptcode.Length == 0)
                            deptcode = Vit.GetFieldValue(dt.Rows[0], "Depart_Cd");
                        if (storeid.Length == 0)
                            storeid = Vit.GetFieldValue(dt.Rows[0], "Store_ID");


                        // delete existing record then add new
                        sql = "DELETE FROM EDI850DT WHERE (Plant_Id = '" + plntId + "' AND Part_Number = '" + prtNo + "' AND Po_No = '" + pono + "')";
                        Vit.UpdateDB(sql);

                        sql = string.Format(@"insert into EDI850DT values('{0}', '{1}', '{2}', '{3}', '{4}', '{5}', '{6}', '{7}', '{8}', '{9}', '{10}', '{11}', '{12}', '{13}', '{14}', '{15}', '{16}', '{17}', '{18}', '{19}', '{20}', '{21}', '{22}', '{23}', '{24}', '{25}', '{26}', '{27}')", new object[] { plntId, prtNo, pono, shipTo, shipNm, shipAd1, shipAd2, prtdesc, engch, projno, cntr, scaccd, shpqlf, shpdat, shptim, authno, vnditem, upcprod, upccase, eancode, gtincode, colorcd, sizecode, styleno, packqty, inpackq, deptcode, storeid });
                        Vit.UpdateDB(sql);

                        //sql = string.Format(@"update EDI850DT set Part_Desc = '{0}', Eng_Change = '{1}', Project_No = '{2}', Cntr_Type = '{3}', Scac_Code = '{4}', Ship_Delv_Qlf = '{5}', Ship_Delv_Date = '{6}', Ship_Delv_Time = '{7}', Ship_Auth_No = '{8}', Ship_To = '{9}', Ship_To_Name = '{10}', Ship_To_Addr1 = '{11}', Ship_To_Addr2 = '{12}' where Plant_Id = '{13}' AND Part_Number = '{14}' AND Po_No = '{15}'", new object[] { prtdesc, engch, projno, cntr, scaccd, shpqlf, shpdat, shptim, authno, shipTo, shipNm, shipAd1, shipAd2, plntId, prtNo, pono });
                    }



                    // ADD MODS TO UPDATE 862 DETAIL WITH 850 DATA FOR BARCODING 4/13/2011

                    //string pltcd = "P";         // sam added 2/28/2022 to know if record is from 850 or 862

                    //sql = string.Format(@"select * from EDI40050 where Mfg_Plant = '{0}' AND Part_Number = '{1}'", shipTo, prtNo);

                    //dt = Vit.getTable(sql);
                    //if (dt.Rows.Count == 0)         // if record doesn't exist then add it.
                    //{
                    //    sql = string.Format(@"insert into EDI40050 values('{0}', '{1}', '{2}', '{3}', '{4}', '{5}', '{6}', '{7}', '{8}', '{9}', '{10}', '{11}', '{12}', '{13}', '{14}', '{15}', '{16}', '{17}', '{18}', '{19}', '{20}', '{21}', '{22}', '{23}', '{24}', '{25}', '{26}', '{27}', '{28}', '{29}', '{30}', '{31}', '{32}', '{33}', '{34}', '{35}', '{36}', '{37}', '{38}', '{39}', '{40}', '{41}', '{42}', '{43}', '{44}', '{45}', '{46}', '{47}', '{48}', '{49}', '{50}', '{51}', '{52}', '{53}', '{54}', '{55}', '{56}', '{57}', '{58}', '{59}', '{60}', '{61}', '{62}', '{63}', '{64}', '{65}', '{66}', '{67}', '{68}', '{69}', '{70}', '{71}', '{72}', '{73}', '{74}', '{75}', '{76}', '{77}', '{78}', '{79}', '{80}', '{81}' )", new object[] { shipTo, prtNo, "", pono, engch, "", "", "", "", pltcd, "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", prtdesc, "", "", "", "", "", "", "", "", "", "", "", "", plntId, "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", projno, cntr, scaccd, authno, shpqlf, shpdat, shptim, "", "", "", "", "", "", "", "", "", "", "", "", "" });
                    //    Vit.UpdateDB(sql);
                    //}
                    //else
                    //{                               // else update existing record
                    //    if (pono.Length == 0)
                    //        pono = Vit.GetFieldValue(dt.Rows[0], "Po_No");
                    //    if (plntId.Length == 0)
                    //        plntId = Vit.GetFieldValue(dt.Rows[0], "Plant_Id");
                    //    if (prtdesc.Length == 0)
                    //        prtdesc = Vit.GetFieldValue(dt.Rows[0], "Part_Desc");
                    //    if (engch.Length == 0)
                    //        engch = Vit.GetFieldValue(dt.Rows[0], "Eng_Change");
                    //    if (projno.Length == 0)
                    //        projno = Vit.GetFieldValue(dt.Rows[0], "Project_No");
                    //    if (cntr.Length == 0)
                    //        cntr = Vit.GetFieldValue(dt.Rows[0], "Pkg_Type");
                    //    if (scaccd.Length == 0)
                    //        scaccd = Vit.GetFieldValue(dt.Rows[0], "Scac_Code");
                    //    if (shpqlf.Length == 0)
                    //        shpqlf = Vit.GetFieldValue(dt.Rows[0], "Ship_Delv_Dt_Qlf");
                    //    if (shpdat.Length == 0)
                    //        shpdat = Vit.GetFieldValue(dt.Rows[0], "Ship_Delv_Date");
                    //    if (shptim.Length == 0)
                    //        shptim = Vit.GetFieldValue(dt.Rows[0], "Ship_Delv_Time");
                    //    if (authno.Length == 0)
                    //        authno = Vit.GetFieldValue(dt.Rows[0], "Ship_Auth_No");

                    //    sql = "DELETE FROM EDI40050 WHERE (Mfg_Plant = '" + shipTo + "' AND Part_Number = '" + prtNo + "')";
                    //    Vit.UpdateDB(sql);

                    //    sql = string.Format(@"insert into EDI40050 values('{0}', '{1}', '{2}', '{3}', '{4}', '{5}', '{6}', '{7}', '{8}', '{9}', '{10}', '{11}', '{12}', '{13}', '{14}', '{15}', '{16}', '{17}', '{18}', '{19}', '{20}', '{21}', '{22}', '{23}', '{24}', '{25}', '{26}', '{27}', '{28}', '{29}', '{30}', '{31}', '{32}', '{33}', '{34}', '{35}', '{36}', '{37}', '{38}', '{39}', '{40}', '{41}', '{42}', '{43}', '{44}', '{45}', '{46}', '{47}', '{48}', '{49}', '{50}', '{51}', '{52}', '{53}', '{54}', '{55}', '{56}', '{57}', '{58}', '{59}', '{60}', '{61}', '{62}', '{63}', '{64}', '{65}', '{66}', '{67}', '{68}', '{69}', '{70}', '{71}', '{72}', '{73}', '{74}', '{75}', '{76}', '{77}', '{78}', '{79}', '{80}', '{81}' )", new object[] { shipTo, prtNo, "", pono, engch, "", "", "", "", pltcd, "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", prtdesc, "", "", "", "", "", "", "", "", "", "", "", "", plntId, "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", projno, cntr, scaccd, authno, shpqlf, shpdat, shptim, "", "", "", "", "", "", "", "", "", "", "", "", "" });
                    //    Vit.UpdateDB(sql);
                    //}

                }
            }
        }


        //*********************************** UPDATE EDI850TM TABLE ***********************************

        private void UpdateEDI850TM()
        {
            if (SubTable != null && SubTable.Rows.Count > 0)
            {
                string st = Vit.GetFieldValue(SubTable.Rows[0], "Mfg_Plant");
                DataTable dt = new DataTable();
                SqlDataAdapter da = CreateDataAdapter(SubTableName, st, dt);

                DeletePrevRecords(da, dt, SubTable);               // delete all existing part no's

                foreach (DataRow drSub in SubTable.Rows)
                {
                    string pn = Vit.GetFieldValue(drSub, "Part_Number");
                    string date = Vit.GetFieldValue(drSub, "Ship_Date");
                    string time = Vit.GetFieldValue(drSub, "TIME1");
                    string seq = Vit.GetFieldValue(drSub, "Seq_Num");

                    if (pn.Length > 0 && date.Length > 0 && time.Length > 0 && seq.Length > 0)
                    {
                        DataRow dr = dt.NewRow();

                        for (int j = 0; j < SubTable.Columns.Count; j++)
                            dr[j] = drSub[j];
                        dt.Rows.Add(dr);
                    }
                }

                try
                {
                    RemoveNulls(dt);
                    da.Update(dt);
                }
                catch (Exception e)
                {
                    string m = e.Message;
                }
            }
        }

//============================= UPDATE 820 NEW FOR ICI 10/30/2020 =========================================

        private void UpdateEDI80820()
        {
            DataTable dt820 = edi80820;

            if (dt820 != null && dt820.Rows.Count > 0)
            {
                foreach (DataRow drw810 in dt820.Rows)
                {
                    string _invc = Vit.GetFieldValue(drw810, "Invoice_No");

                    if (_invc != null && _invc.Length > 0)
                    {
                        string tpid = Vit.GetFieldValue(drw810, "Tp_Id");
                        string recDt = Vit.GetFieldValue(drw810, "Rec_Date");              // date
                        DateTime recDate = ConvertToDateTime(recDt);

                        string cntrNo = Vit.GetFieldValue(drw810, "Control_No");

                        string sndId = Vit.GetFieldValue(drw810, "Sender_Id");
                        string recId = Vit.GetFieldValue(drw810, "Rec_Id");
                        string tranDt = Vit.GetFieldValue(drw810, "Trans_Date");            // date
                        DateTime trnDate = ConvertToDateTime(tranDt);

                        string tranTm = Vit.GetFieldValue(drw810, "Trans_Time");            // time
                        string verNo = Vit.GetFieldValue(drw810, "Version_No");
                        string hndlCd = Vit.GetFieldValue(drw810, "Handling_Code");
                        string totpmtAmt = Vit.GetFieldValue(drw810, "Total_Payment_Amt");
                        string crdDbt = Vit.GetFieldValue(drw810, "Credit_Debit");
                        string pmtMthd = Vit.GetFieldValue(drw810, "Payment_Method");

                        string ckissDt = Vit.GetFieldValue(drw810, "Check_Issue_Date");         // date
                        DateTime issueDt = ConvertToDateTime(ckissDt);

                        string chkNo = Vit.GetFieldValue(drw810, "Check_No");
                        string cmpId = Vit.GetFieldValue(drw810, "Company_Id");
                        string crrncy = Vit.GetFieldValue(drw810, "Currency");

                        string crtDt = Vit.GetFieldValue(drw810, "Create_Date");         // date
                        DateTime createDt = ConvertToDateTime(crtDt);

                        string payerNm = Vit.GetFieldValue(drw810, "Payer_Name");
                        string payerCd = Vit.GetFieldValue(drw810, "Payer_Code");
                        string payeeNm = Vit.GetFieldValue(drw810, "Payee_Name");
                        string payeeCd = Vit.GetFieldValue(drw810, "Payee_Code");

                        string netInvAmt = Vit.GetFieldValue(drw810, "Total_Net_Inv_Amt");
                        string grsInvAmt = Vit.GetFieldValue(drw810, "Gross_Inv_Amt");

                        string invDt = Vit.GetFieldValue(drw810, "Invoice_Date");         // date
                        DateTime invcDt = ConvertToDateTime(invDt);

                        string remitLn  = Vit.GetFieldValue(drw810, "Remit_Line_No");
                        string remQty   = Vit.GetFieldValue(drw810, "Remit_Qty");
                        string remitUom = Vit.GetFieldValue(drw810, "Remit_Uom");
                        string remUprc  = Vit.GetFieldValue(drw810, "Remit_Unit_Price");
                        string remUpUom = Vit.GetFieldValue(drw810, "Remit_Up_Uom");

                        string partNo = Vit.GetFieldValue(drw810, "Part_Number");
                        string poNo = Vit.GetFieldValue(drw810, "Po_No");

                        if (totpmtAmt == null || totpmtAmt.Trim().Length == 0)
                            totpmtAmt = "0";
                        if (netInvAmt == null || netInvAmt.Trim().Length == 0)
                            netInvAmt = "0";
                        if (grsInvAmt == null || grsInvAmt.Trim().Length == 0)
                            grsInvAmt = "0";
                        if (remQty == null || remQty.Trim().Length == 0)
                            remQty = "0";
                        if (remUprc == null || remUprc.Trim().Length == 0)
                            remUprc = "0";

                        decimal totAmt   = decimal.Parse(totpmtAmt);
                        decimal netAmt   = decimal.Parse(netInvAmt);
                        decimal grssAmt  = decimal.Parse(grsInvAmt);
                        decimal remitQty = decimal.Parse(remQty);
                        decimal remitUp  = decimal.Parse(remUprc);

                        object[] Insert820 = new object[] { tpid, recDate, cntrNo, _invc, sndId, recId, trnDate, tranTm, verNo, hndlCd, totAmt, crdDbt, pmtMthd, issueDt, chkNo, cmpId, crrncy, createDt,
                                                            payerNm, payerCd, payeeNm, payeeCd, netAmt, grssAmt, invcDt, remitLn, remitQty, remitUom, remitUp, remUpUom, partNo, poNo};

                        string sql = string.Format(@"SELECT * FROM EDI80820 WHERE Tp_Id = '{0}' AND Invoice_No = '{1}'", TpId, _invc);
                        DataTable dt = Vit.getTable(sql);

                        if (dt.Rows.Count == 0)          // if record doesn't exist then add
                            sql = string.Format(@"INSERT INTO EDI80820 values('{0}',  '{1}', '{2}', '{3}', '{4}', '{5}', '{6}', '{7}', '{8}', '{9}', {10}, '{11}', '{12}', '{13}', '{14}', '{15}', '{16}', '{17}', '{18}', '{19}', 
                                                                              '{20}', '{21}', {22}, {23}, '{24}', '{25}', {26}, '{27}', {28}, '{29}', '{30}', '{31}')", Insert820);
                        else
                        {                       // else update record.
                            sql = "DELETE FROM EDI80820 WHERE (Tp_Id = '" + TpId + "' AND Invoice_No = '" + _invc + "')";
                            Vit.UpdateDB(sql);

                            sql = string.Format(@"INSERT INTO EDI80820 values('{0}',  '{1}', '{2}', '{3}', '{4}', '{5}', '{6}', '{7}', '{8}', '{9}', {10}, '{11}', '{12}', '{13}', '{14}', '{15}', '{16}', '{17}', '{18}', '{19}', 
                                                                              '{20}', '{21}', {22}, {23}, '{24}', '{25}', {26}, '{27}', {28}, '{29}', '{30}', '{31}')", Insert820);
                        }
                        Vit.UpdateDB(sql);

                    }
                }
            }
        }

        
//====================================== UPDATE 810 EDI80810 FILE ===============================

        private void UpdateEDI80810()
        {
            DataTable dt810 = edi80810;

            if (dt810 != null && dt810.Rows.Count > 0)
            {
                foreach (DataRow drw810 in dt810.Rows)
                {
                    string _invc = Vit.GetFieldValue(drw810, "INVCNMBR");

                    if (_invc != null && _invc.Length > 0)
                    {
                        string tpid = Vit.GetFieldValue(drw810, "Tp_Id");
                        string recDt = Vit.GetFieldValue(drw810, "Rec_Date");              // date
                        DateTime recDate = ConvertToDateTime(recDt);

                        string cntrNo = Vit.GetFieldValue(drw810, "Control_No");

                        string invDt = Vit.GetFieldValue(drw810, "Invoice_Date");          // date
                        DateTime invDate = ConvertToDateTime(invDt);

                        string sndId = Vit.GetFieldValue(drw810, "Sender_Id");
                        string recId = Vit.GetFieldValue(drw810, "Rec_Id");
                        string tranDt = Vit.GetFieldValue(drw810, "Trans_Date");            // date
                        DateTime trnDate = ConvertToDateTime(tranDt);

                        string tranTm = Vit.GetFieldValue(drw810, "Trans_Time");            // time
                        string verNo = Vit.GetFieldValue(drw810, "Version_No");
                        string shpDt = Vit.GetFieldValue(drw810, "Shipping_Date");         // date
                        DateTime shDate = ConvertToDateTime(shpDt);

                        string poDt = Vit.GetFieldValue(drw810, "Po_Date");                // date
                        DateTime poDate = ConvertToDateTime(poDt);

                        string bigPo = Vit.GetFieldValue(drw810, "Big_Po_No");
                        string ttype = Vit.GetFieldValue(drw810, "Trans_Type");
                        string bolNo = Vit.GetFieldValue(drw810, "Bill_Of_Lading");

                        string spName = Vit.GetFieldValue(drw810, "Selling_Party_Name");
                        string spId = Vit.GetFieldValue(drw810, "Selling_Party_Id");
                        string spAddr = Vit.GetFieldValue(drw810, "Seller_Address");
                        string spCity = Vit.GetFieldValue(drw810, "Seller_City");
                        string spState = Vit.GetFieldValue(drw810, "Seller_State");
                        string spZip = Vit.GetFieldValue(drw810, "Seller_Zip");
                        string spCntry = Vit.GetFieldValue(drw810, "Seller_Country");

                        string stName = Vit.GetFieldValue(drw810, "Ship_To_Name");
                        string stId = Vit.GetFieldValue(drw810, "Ship_To");
                        string stAddr = Vit.GetFieldValue(drw810, "Ship_To_Address");
                        string stCity = Vit.GetFieldValue(drw810, "Ship_To_City");
                        string stState = Vit.GetFieldValue(drw810, "Ship_To_State");
                        string stZip = Vit.GetFieldValue(drw810, "Ship_To_Zip");
                        string stCntry = Vit.GetFieldValue(drw810, "Ship_To_Country");

                        string suName = Vit.GetFieldValue(drw810, "Supplier_Name");
                        string suCode = Vit.GetFieldValue(drw810, "Supplier_Code");
                        string suAddr = Vit.GetFieldValue(drw810, "Supplier_Address");
                        string suCity = Vit.GetFieldValue(drw810, "Supplier_City");
                        string suState = Vit.GetFieldValue(drw810, "Supplier_State");
                        string suZip = Vit.GetFieldValue(drw810, "Supplier_Zip");
                        string suCntry = Vit.GetFieldValue(drw810, "Supplier_Country");

                        string discPcnt = Vit.GetFieldValue(drw810, "Terms_Disc_Pcnt");
                        string discAmnt = Vit.GetFieldValue(drw810, "Terms_Disc_Amount");
                        string discDt = Vit.GetFieldValue(drw810, "Terms_Disc_Due_Date");             // date
                        DateTime dscDate = ConvertToDateTime(discDt);

                        string discDays = Vit.GetFieldValue(drw810, "Terms_Disc_Days_Due");
                        string netDueDt = Vit.GetFieldValue(drw810, "Terms_Net_Due_Date");              // date
                        DateTime netDate = ConvertToDateTime(netDueDt);

                        string netDays = Vit.GetFieldValue(drw810, "Terms_Net_Days");
                        string termDesc = Vit.GetFieldValue(drw810, "Terms_Description");
                        string totAmnt = Vit.GetFieldValue(drw810, "Total_Inv_Amount");

                        string assignId = Vit.GetFieldValue(drw810, "Assigned_Id");
                        string qtyInvcd = Vit.GetFieldValue(drw810, "Qty_Invoiced");
                        string qtyUom = Vit.GetFieldValue(drw810, "Uom");
                        string uPrice = Vit.GetFieldValue(drw810, "Unit_Price");
                        string upUom = Vit.GetFieldValue(drw810, "Up_Uom");
                        string partNo = Vit.GetFieldValue(drw810, "Part_Number");
                        string partDesc = Vit.GetFieldValue(drw810, "Part_Description");

                        string netWght = Vit.GetFieldValue(drw810, "Net_Weight");
                        string shipWght = Vit.GetFieldValue(drw810, "Ship_Weight");
                        string wghtUom = Vit.GetFieldValue(drw810, "Wght_Uom");

                        string taxType = Vit.GetFieldValue(drw810, "Tax_Type");
                        string taxAmnt = Vit.GetFieldValue(drw810, "Tax_Amount");

                        string indic1 = Vit.GetFieldValue(drw810, "Indicator_Type_1");
                        string sacCd1 = Vit.GetFieldValue(drw810, "Sac_Code_1");
                        string sacAmt1 = Vit.GetFieldValue(drw810, "Sac_Amount_1");
                        string sacDes1 = Vit.GetFieldValue(drw810, "Sac_Desc_1");

                        string indic2 = Vit.GetFieldValue(drw810, "Indicator_Type_2");
                        string sacCd2 = Vit.GetFieldValue(drw810, "Sac_Code_2");
                        string sacAmt2 = Vit.GetFieldValue(drw810, "Sac_Amount_2");
                        string sacDes2 = Vit.GetFieldValue(drw810, "Sac_Desc_2");

                        string indic3 = Vit.GetFieldValue(drw810, "Indicator_Type_3");
                        string sacCd3 = Vit.GetFieldValue(drw810, "Sac_Code_3");
                        string sacAmt3 = Vit.GetFieldValue(drw810, "Sac_Amount_3");
                        string sacDes3 = Vit.GetFieldValue(drw810, "Sac_Desc_3");

                        string indic4 = Vit.GetFieldValue(drw810, "Indicator_Type_4");
                        string sacCd4 = Vit.GetFieldValue(drw810, "Sac_Code_4");
                        string sacAmt4 = Vit.GetFieldValue(drw810, "Sac_Amount_4");
                        string sacDes4 = Vit.GetFieldValue(drw810, "Sac_Desc_4");

                        string indic5 = Vit.GetFieldValue(drw810, "Indicator_Type_5");
                        string sacCd5 = Vit.GetFieldValue(drw810, "Sac_Code_5");
                        string sacAmt5 = Vit.GetFieldValue(drw810, "Sac_Amount_5");
                        string sacDes5 = Vit.GetFieldValue(drw810, "Sac_Desc_5");

                        string indic6 = Vit.GetFieldValue(drw810, "Indicator_Type_6");
                        string sacCd6 = Vit.GetFieldValue(drw810, "Sac_Code_6");
                        string sacAmt6 = Vit.GetFieldValue(drw810, "Sac_Amount_6");
                        string sacDes6 = Vit.GetFieldValue(drw810, "Sac_Desc_6");

                        string indic7 = Vit.GetFieldValue(drw810, "Indicator_Type_7");
                        string sacCd7 = Vit.GetFieldValue(drw810, "Sac_Code_7");
                        string sacAmt7 = Vit.GetFieldValue(drw810, "Sac_Amount_7");
                        string sacDes7 = Vit.GetFieldValue(drw810, "Sac_Desc_7");

                        if (discPcnt == null || discPcnt.Trim().Length == 0)
                            discPcnt = "0";
                        if (discAmnt == null || discAmnt.Trim().Length == 0)
                            discAmnt = "0";
                        if (totAmnt == null || totAmnt.Trim().Length == 0)
                            totAmnt = "0";
                        if (qtyInvcd == null || qtyInvcd.Trim().Length == 0)
                            qtyInvcd = "0";
                        if (uPrice == null || uPrice.Trim().Length == 0)
                            uPrice = "0";
                        if (netWght == null || netWght.Trim().Length == 0)
                            netWght = "0";
                        if (shipWght == null || shipWght.Trim().Length == 0)
                            shipWght = "0";
                        if (taxAmnt == null || taxAmnt.Trim().Length == 0)
                            taxAmnt = "0";

                        if (sacAmt1 == null || sacAmt1.Trim().Length == 0)
                            sacAmt1 = "0";
                        if (sacAmt2 == null || sacAmt2.Trim().Length == 0)
                            sacAmt2 = "0";
                        if (sacAmt3 == null || sacAmt3.Trim().Length == 0)
                            sacAmt3 = "0";
                        if (sacAmt4 == null || sacAmt4.Trim().Length == 0)
                            sacAmt4 = "0";
                        if (sacAmt5 == null || sacAmt5.Trim().Length == 0)
                            sacAmt5 = "0";
                        if (sacAmt6 == null || sacAmt6.Trim().Length == 0)
                            sacAmt6 = "0";
                        if (sacAmt7 == null || sacAmt7.Trim().Length == 0)
                            sacAmt7 = "0";

                        decimal disPcnt = decimal.Parse(discPcnt);
                        decimal disAmt = decimal.Parse(discAmnt);
                        decimal ttlAmt = decimal.Parse(totAmnt);
                        decimal qtyInv = decimal.Parse(qtyInvcd);
                        decimal unitPrc = decimal.Parse(uPrice);
                        decimal netWt = decimal.Parse(netWght);
                        decimal shpWt = decimal.Parse(shipWght);
                        decimal txAmt = decimal.Parse(taxAmnt);
                        decimal sacA1 = decimal.Parse(sacAmt1);
                        decimal sacA2 = decimal.Parse(sacAmt2);
                        decimal sacA3 = decimal.Parse(sacAmt3);
                        decimal sacA4 = decimal.Parse(sacAmt4);
                        decimal sacA5 = decimal.Parse(sacAmt5);
                        decimal sacA6 = decimal.Parse(sacAmt6);
                        decimal sacA7 = decimal.Parse(sacAmt7);


                        object[] Insert810 = new object[] { tpid, _invc, recDate, cntrNo, invDate, sndId, recId, trnDate, tranTm, verNo, shDate, poDate, bigPo, ttype, bolNo, spName, spId, spAddr, spCity, spState, spZip,
                                                            spCntry, stName, stId, stAddr, stCity, stState, stZip, stCntry, suName, suCode, suAddr, suCity, suState, suZip, suCntry, disPcnt, disAmt, dscDate, discDays,
                                                            netDate, netDays, termDesc, ttlAmt, assignId, qtyInv, qtyUom, unitPrc, upUom, partNo, partDesc, netWt, shpWt, wghtUom, taxType, txAmt, indic1, sacCd1, 
                                                            sacA1, sacDes1, indic2, sacCd2, sacA2, sacDes2, indic3, sacCd3, sacA3, sacDes3, indic4, sacCd4, sacA4, sacDes4, indic5, sacCd5, sacA5, sacDes5,
                                                            indic6, sacCd6, sacA6, sacDes6, indic7, sacCd7, sacA7, sacDes7};

                        string sql = string.Format(@"SELECT * FROM EDI80810 where Tp_Id = '{0}' AND INVCNMBR = '{1}'", TpId, _invc);
                        DataTable dt = Vit.getTable(sql);

                        if (dt.Rows.Count == 0)          // if record doesn't exist then add
                            sql = string.Format(@"INSERT INTO EDI80810 values('{0}',  '{1}', '{2}', '{3}', '{4}', '{5}', '{6}', '{7}', '{8}', '{9}', '{10}', '{11}', '{12}', '{13}', '{14}', '{15}', '{16}', '{17}', '{18}', '{19}', 
                                                                              '{20}', '{21}', '{22}', '{23}', '{24}', '{25}', '{26}', '{27}', '{28}', '{29}', '{30}', '{31}', '{32}', '{33}', '{34}', '{35}', {36}, {37}, 
                                                                              '{38}', '{39}', '{40}', '{41}', '{42}', {43}, '{44}', {45}, '{46}', {47}, '{48}', '{49}', '{50}', {51}, {52}, '{53}', '{54}', {55}, 
                                                                              '{56}', '{57}', {58},  '{59}', '{60}', '{61}', {62}, '{63}', '{64}', '{65}', {66}, '{67}', '{68}', '{69}', {70}, '{71}', '{72}', '{73}', 
                                                                              {74}, '{75}', '{76}',  '{77}', {78}, '{79}', '{80}', '{81}', {82}, '{83}')", Insert810);
                        else
                        {                       // else update record.

                            // sql = string.Format(@"UPDATE EDI80810 SET INVODATE = '{0}', BOL_Number = '{1}', Ship_To = '{2}', Discount_Allowable = {3}, DISCDATE = '{4}', Discount_Percent = {5}, Discount_Desc = '{6}', Invoice_Total = {7}, Allow_Chrg_Code = '{8}', Allow_Chrg_Amount = {9}, Allow_Chrg_Desc = '{10}', Reserve_1 = '{11}', Reserve_2 = '{12}' WHERE Tp_Id = '{13}' AND INVCNMBR = '{14}'", new object[] { invDt, bolNo, shpto, disc_allow, disdate, disc_prcnt, disdesc, invc_total, allowcd, allow_amt, allowdes, "", "", TpId, _invNo });
                        }
                        Vit.UpdateDB(sql);

                    }
                }
            }
        }

        private DateTime ConvertToDateTime(string date1)
        {
            DateTime retDate = new DateTime();

            if (date1 != null && date1.Trim().Length > 0)
                retDate = DateTime.Parse(date1);
            else
            {
                //CultureInfo CI = new CultureInfo("en-US");
                //string[] expectedFormats = new string[] { "yyMMdd", "yyyyMMdd" };
                //DateTime dateTime = DateTime.ParseExact(invDate, expectedFormats, CI, DateTimeStyles.NoCurrentDateDefault);
                if (retDate.Year < 1900)
                    retDate = new DateTime(1900, 1, 1, retDate.Hour, retDate.Minute, retDate.Second);       // set default 1900
            }

            return retDate;
        }


        //************************************** UPDATE 810 EDI70810 HEADER ******************************

        private void UpdateEDI70810()
        {
            DataTable edi810 = edi70810;

            if (edi810 != null && edi810.Rows.Count > 0)
            {
                foreach (DataRow edi10 in edi810.Rows)
                {
                    string _invNo = Vit.GetFieldValue(edi10, "INVCNMBR");

                    if (_invNo != null && _invNo.Length > 0)
                    {

                        string invDt = Vit.GetFieldValue(edi10, "INVODATE");
                        string bolNo = Vit.GetFieldValue(edi10, "BOL_Number");
                        string shpto = Vit.GetFieldValue(edi10, "Ship_To");

                        string disallow = Vit.GetFieldValue(edi10, "Discount_Allowable");

                        string disdate = Vit.GetFieldValue(edi10, "DISCDATE");
                        string disprct = Vit.GetFieldValue(edi10, "Discount_Percent");
                        string disdesc = Vit.GetFieldValue(edi10, "Discount_Desc");
                        string invtot = Vit.GetFieldValue(edi10, "Invoice_Total");
                        string allowcd = Vit.GetFieldValue(edi10, "Allow_Chrg_Code");
                        string allowamt = Vit.GetFieldValue(edi10, "Allow_Chrg_Amount");
                        string allowdes = Vit.GetFieldValue(edi10, "Allow_Chrg_Desc");

                        if (disallow == null || disallow.Trim().Length == 0)
                            disallow = "0";
                        if (disprct == null || disprct.Trim().Length == 0)
                            disprct = "0";
                        if (invtot == null || invtot.Trim().Length == 0)
                            invtot = "0";
                        if (allowamt == null || allowamt.Trim().Length == 0)
                            allowamt = "0";

                        decimal disc_allow = decimal.Parse(disallow);
                        decimal disc_prcnt = decimal.Parse(disprct);
                        decimal invc_total = decimal.Parse(invtot);
                        decimal allow_amt = decimal.Parse(allowamt);


                        string sql = string.Format(@"SELECT * FROM EDI70810 where Tp_Id = '{0}' AND INVCNMBR = '{1}'", TpId, _invNo);

                        DataTable dt = Vit.getTable(sql);

                        if (dt.Rows.Count == 0)          // if record doesn't exist then add
                            sql = string.Format(@"INSERT INTO EDI70810 values('{0}', '{1}', '{2}', '{3}', '{4}', {5}, '{6}', {7}, '{8}', {9}, '{10}', {11}, '{12}', '{13}', '{14}')", new object[] { TpId, _invNo, invDt, bolNo, shpto, disc_allow, disdate, disc_prcnt, disdesc, invc_total, allowcd, allow_amt, allowdes, "", "" });
                        else
                        {                               // else update record.
                            if (invDt.Length == 0)
                                invDt = Vit.GetFieldValue(dt.Rows[0], "INVODATE");
                            if (bolNo.Length == 0)
                                bolNo = Vit.GetFieldValue(dt.Rows[0], "BOL_Number");
                            if (shpto.Length == 0)
                                shpto = Vit.GetFieldValue(dt.Rows[0], "Ship_To");
                            if (disallow.Length == 0)
                                disallow = Vit.GetFieldValue(dt.Rows[0], "Discount_Allowable");
                            if (disdate.Length == 0)
                                disdate = Vit.GetFieldValue(dt.Rows[0], "DISCDATE");
                            if (disprct.Length == 0)
                                disprct = Vit.GetFieldValue(dt.Rows[0], "Discount_Percent");
                            if (disdesc.Length == 0)
                                disdesc = Vit.GetFieldValue(dt.Rows[0], "Discount_Desc");
                            if (invtot.Length == 0)
                                invtot = Vit.GetFieldValue(dt.Rows[0], "Invoice_Total");

                            if (allowcd.Length == 0)
                                allowcd = Vit.GetFieldValue(dt.Rows[0], "Allow_Chrg_Code");
                            if (allowamt.Length == 0)
                                allowamt = Vit.GetFieldValue(dt.Rows[0], "Allow_Chrg_Amount");
                            if (allowdes.Length == 0)
                                allowdes = Vit.GetFieldValue(dt.Rows[0], "Allow_Chrg_Desc");


                            if (disallow == null || disallow.Trim().Length == 0)
                                disallow = "0";
                            if (disprct == null || disprct.Trim().Length == 0)
                                disprct = "0";
                            if (invtot == null || invtot.Trim().Length == 0)
                                invtot = "0";
                            if (allowamt == null || allowamt.Trim().Length == 0)
                                allowamt = "0";


                            disc_allow = decimal.Parse(disallow);
                            disc_prcnt = decimal.Parse(disprct);
                            invc_total = decimal.Parse(invtot);
                            allow_amt = decimal.Parse(allowamt);

                            sql = string.Format(@"UPDATE EDI70810 SET INVODATE = '{0}', BOL_Number = '{1}', Ship_To = '{2}', Discount_Allowable = {3}, DISCDATE = '{4}', Discount_Percent = {5}, Discount_Desc = '{6}', Invoice_Total = {7}, Allow_Chrg_Code = '{8}', Allow_Chrg_Amount = {9}, Allow_Chrg_Desc = '{10}', Reserve_1 = '{11}', Reserve_2 = '{12}' WHERE Tp_Id = '{13}' AND INVCNMBR = '{14}'", new object[] { invDt, bolNo, shpto, disc_allow, disdate, disc_prcnt, disdesc, invc_total, allowcd, allow_amt, allowdes, "", "", TpId, _invNo });
                        }
                        Vit.UpdateDB(sql);
                    }
                }
            }

        }


        //************************************** UPDATE 810 EDI70815 DETAIL **********************************

        private void UpdateEDI70815()
        {
            DataTable edi15 = edi70815;
            DataTable dt = new DataTable();

            if (edi15 != null && edi15.Rows.Count > 0)
            {

                foreach (DataRow dr815 in edi15.Rows)
                {
                    string ivn = Vit.GetFieldValue(dr815, "INVCNMBR");

                    if (ivn != null && ivn.Length > 0)
                    {
                        dt = new DataTable();
                        daEDI70815 = CreateInvDataAdapter("EDI70815", ivn, dt);

                        string pn = Vit.GetFieldValue(dr815, "Part_Number");

                        if (pn.Length > 0)
                        {
                            DataRow[] rows = dt.Select("Tp_Id = '" + TpId + "' AND INVCNMBR = '" + ivn + "' AND Part_Number = '" + pn + "'");

                            if (rows.Length > 0)
                            {
                                DataRow dr = rows[0];
                                for (int j = 2; j < edi15.Columns.Count; j++)
                                {
                                    if (Vit.GetFieldValue(dr815, j).Length > 0)
                                        dr[j] = dr815[j];
                                }
                            }
                            else
                            {
                                DataRow dr = dt.NewRow();
                                for (int j = 0; j < edi15.Columns.Count; j++)
                                    dr[j] = dr815[j];

                                dt.Rows.Add(dr);
                            }
                        }
                    }

                    try
                    {
                        RemoveNulls(dt);
                        daEDI70815.Update(dt);
                    }
                    catch (Exception e)
                    {
                        string m = e.Message;
                    }
                }

            }
        }


     //=================================================================================================

        private void UpdateEDI20056()
        {
            if (edi20056 == null || edi20056.Rows.Count == 0)
                return;

            DataTable uploadTable = edi20056.Copy();

            RemoveNulls(uploadTable);

            string[] pkColumns = new string[]
            {
                "Tp_Id",
                "Trans_Set",
                "Recv_Date",
                "Control_No",
                "Mfg_Source",
                "Mfg_Plant"
            };

            // Remove duplicate rows from the incoming DataTable first
            uploadTable = RemoveDuplicateRows(uploadTable, pkColumns);

            using (SqlConnection sqlConn = new SqlConnection(conn))
            {
                sqlConn.Open();

                using (SqlTransaction tx = sqlConn.BeginTransaction())
                {
                    try
                    {
                        string createTempSql = @"
                            SELECT TOP 0 *
                            INTO #EDI20056_Stage
                            FROM dbo.EDI20056;";

                        using (SqlCommand cmd = new SqlCommand(createTempSql, sqlConn, tx))
                        {
                            cmd.CommandTimeout = 120;
                            cmd.ExecuteNonQuery();
                        }

                        List<string> allColumns = GetWritableColumns(uploadTable);
                        List<string> nonPkColumns = GetNonPkColumns(allColumns, pkColumns);

                        using (SqlBulkCopy bulkCopy = new SqlBulkCopy(sqlConn, SqlBulkCopyOptions.Default, tx))
                        {
                            bulkCopy.DestinationTableName = "#EDI20056_Stage";
                            bulkCopy.BatchSize = 1000;
                            bulkCopy.BulkCopyTimeout = 120;

                            foreach (string colName in allColumns)
                            {
                                bulkCopy.ColumnMappings.Add(colName, colName);
                            }

                            bulkCopy.WriteToServer(uploadTable);
                        }

                        string joinClause = BuildJoinClause(pkColumns, "t", "s");
                        string setClause = BuildSetClause(nonPkColumns, "t", "s");
                        string insertColumns = BuildColumnList(allColumns);
                        string selectColumns = BuildPrefixedColumnList(allColumns, "s");

                        // Update rows that already exist
                        if (nonPkColumns.Count > 0)
                        {
                            string updateSql = @"
                                UPDATE t
                                   SET " + setClause + @"
                                FROM dbo.EDI20056 t
                                INNER JOIN #EDI20056_Stage s
                                        ON " + joinClause + ";";

                            using (SqlCommand cmd = new SqlCommand(updateSql, sqlConn, tx))
                            {
                                cmd.CommandTimeout = 120;
                                cmd.ExecuteNonQuery();
                            }
                        }

                        // Insert rows that do not already exist
                        string insertSql = @"
                            INSERT INTO dbo.EDI20056
                            (
                                " + insertColumns + @"
                            )
                            SELECT
                                " + selectColumns + @"
                            FROM #EDI20056_Stage s
                            WHERE NOT EXISTS
                            (
                                SELECT 1
                                FROM dbo.EDI20056 t
                                WHERE " + joinClause + @"
                            );";

                        using (SqlCommand cmd = new SqlCommand(insertSql, sqlConn, tx))
                        {
                            cmd.CommandTimeout = 120;
                            cmd.ExecuteNonQuery();
                        }

                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

               

     //---------------------------------------------------------------------------------------

        private void UpdateEDI20057()
        {
            if (edi20057 == null || edi20057.Rows.Count == 0)
                return;

            DataTable uploadTable = edi20057.Copy();

            // Clean Mfg_Plant values once before upload
            if (uploadTable.Columns.Contains("Mfg_Plant"))
            {
                foreach (DataRow row in uploadTable.Rows)
                {
                    if (row["Mfg_Plant"] != DBNull.Value)
                        row["Mfg_Plant"] = row["Mfg_Plant"].ToString().Replace("\r", string.Empty);
                }
            }

            RemoveNulls(uploadTable);

            string[] pkColumns = new string[]
            {
                "Tp_Id",
                "Trans_Set",
                "Recv_Date",
                "Control_No",
                "Mfg_Source",
                "Part_Number",
                "Mfg_Plant",
                "Po_No",
                "Bundle_Serial_Num"
            };

            // Remove duplicate rows from incoming data first
            uploadTable = RemoveDuplicateRows(uploadTable, pkColumns);

            using (SqlConnection sqlConn = new SqlConnection(conn))
            {
                sqlConn.Open();

                using (SqlTransaction tx = sqlConn.BeginTransaction())
                {
                    try
                    {
                        string createTempSql = @"
                            SELECT TOP 0 *
                            INTO #EDI20057_Stage
                            FROM dbo.EDI20057;";

                        using (SqlCommand cmd = new SqlCommand(createTempSql, sqlConn, tx))
                        {
                            cmd.CommandTimeout = 120;
                            cmd.ExecuteNonQuery();
                        }

                        List<string> allColumns = GetWritableColumns(uploadTable);
                        List<string> nonPkColumns = GetNonPkColumns(allColumns, pkColumns);

                        using (SqlBulkCopy bulkCopy = new SqlBulkCopy(sqlConn, SqlBulkCopyOptions.Default, tx))
                        {
                            bulkCopy.DestinationTableName = "#EDI20057_Stage";
                            bulkCopy.BatchSize = 1000;
                            bulkCopy.BulkCopyTimeout = 120;

                            foreach (string colName in allColumns)
                            {
                                bulkCopy.ColumnMappings.Add(colName, colName);
                            }

                            bulkCopy.WriteToServer(uploadTable);
                        }

                        string joinClause = BuildJoinClause(pkColumns, "t", "s");
                        string setClause = BuildSetClause(nonPkColumns, "t", "s");
                        string insertColumns = BuildColumnList(allColumns);
                        string selectColumns = BuildPrefixedColumnList(allColumns, "s");

                        if (nonPkColumns.Count > 0)
                        {
                            string updateSql = @"
                                UPDATE t
                                   SET " + setClause + @"
                                FROM dbo.EDI20057 t
                                INNER JOIN #EDI20057_Stage s
                                        ON " + joinClause + ";";

                            using (SqlCommand cmd = new SqlCommand(updateSql, sqlConn, tx))
                            {
                                cmd.CommandTimeout = 120;
                                cmd.ExecuteNonQuery();
                            }
                        }

                        string insertSql = @"
                            INSERT INTO dbo.EDI20057
                            (
                                " + insertColumns + @"
                            )
                            SELECT
                                " + selectColumns + @"
                            FROM #EDI20057_Stage s
                            WHERE NOT EXISTS
                            (
                                SELECT 1
                                FROM dbo.EDI20057 t
                                WHERE " + joinClause + @"
                            );";

                        using (SqlCommand cmd = new SqlCommand(insertSql, sqlConn, tx))
                        {
                            cmd.CommandTimeout = 120;
                            cmd.ExecuteNonQuery();
                        }

                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }
                  

     //============================ UPDATE EDI20030 HISTORY HDR =====================================================

        private void UpdateEDI20030()
        {
            if (edi20030 == null || edi20030.Rows.Count == 0)
                return;

            DataTable uploadTable = edi20030.Copy();
            RemoveNulls(uploadTable);

            string[] pkColumns = new string[]
            {
                "Tp_Id",
                "Trans_Set",
                "Recv_Date",
                "Control_No",
                "Mfg_Source",
                "Mod_Yr",
                "Part_Number",
                "Mfg_Plant"
            };

            // Remove duplicates inside the incoming DataTable first
            uploadTable = RemoveDuplicateRows(uploadTable, pkColumns);

            using (SqlConnection sqlConn = new SqlConnection(conn))
            {
                sqlConn.Open();

                using (SqlTransaction tx = sqlConn.BeginTransaction())
                {
                    try
                    {
                        // 1. Create temp staging table
                        string createTempSql = @"
                            SELECT TOP 0 *
                            INTO #EDI20030_Stage
                            FROM dbo.EDI20030;";

                        using (SqlCommand cmd = new SqlCommand(createTempSql, sqlConn, tx))
                        {
                            cmd.CommandTimeout = 120;
                            cmd.ExecuteNonQuery();
                        }

                        // 2. Bulk copy into staging table
                        using (SqlBulkCopy bulkCopy = new SqlBulkCopy(sqlConn, SqlBulkCopyOptions.Default, tx))
                        {
                            bulkCopy.DestinationTableName = "#EDI20030_Stage";
                            bulkCopy.BatchSize = 1000;
                            bulkCopy.BulkCopyTimeout = 120;

                            foreach (DataColumn col in uploadTable.Columns)
                            {
                                bulkCopy.ColumnMappings.Add(col.ColumnName, col.ColumnName);
                            }

                            bulkCopy.WriteToServer(uploadTable);
                        }

                        // 3. Build dynamic UPDATE and INSERT SQL
                        List<string> allColumns = GetWritableColumns(uploadTable);
                        List<string> nonPkColumns = GetNonPkColumns(allColumns, pkColumns);

                        string joinClause = BuildJoinClause(pkColumns, "t", "s");
                        string setClause = BuildSetClause(nonPkColumns, "t", "s");
                        string insertColumns = BuildColumnList(allColumns);
                        string selectColumns = BuildPrefixedColumnList(allColumns, "s");

                        // 4. Update existing rows
                        if (nonPkColumns.Count > 0)
                        {
                            string updateSql = @"
                                UPDATE t
                                   SET " + setClause + @"
                                FROM dbo.EDI20030 t
                                INNER JOIN #EDI20030_Stage s
                                        ON " + joinClause + ";";

                            using (SqlCommand cmd = new SqlCommand(updateSql, sqlConn, tx))
                            {
                                cmd.CommandTimeout = 120;
                                cmd.ExecuteNonQuery();
                            }
                        }

                        // 5. Insert rows that do not exist
                        string insertSql = @"
                            INSERT INTO dbo.EDI20030
                            (
                                " + insertColumns + @"
                            )
                            SELECT
                                " + selectColumns + @"
                            FROM #EDI20030_Stage s
                            WHERE NOT EXISTS
                            (
                                SELECT 1
                                FROM dbo.EDI20030 t
                                WHERE " + BuildJoinClause(pkColumns, "t", "s") + @"
                            );";

                        using (SqlCommand cmd = new SqlCommand(insertSql, sqlConn, tx))
                        {
                            cmd.CommandTimeout = 120;
                            cmd.ExecuteNonQuery();
                        }

                        tx.Commit();
                    }
                    catch (Exception e)
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }
                        

     //============================ UPDATE EDI20031 HISTORY DTL =====================================================

        private void UpdateEDI20031()
        {
            if (edi20031 == null || edi20031.Rows.Count == 0)
                return;

            DataTable uploadTable = edi20031.Copy();

            // Clean Mfg_Plant values once before upload
            if (uploadTable.Columns.Contains("Mfg_Plant"))
            {
                foreach (DataRow row in uploadTable.Rows)
                {
                    if (row["Mfg_Plant"] != DBNull.Value)
                        row["Mfg_Plant"] = row["Mfg_Plant"].ToString().Replace("\r", string.Empty);
                }
            }

            RemoveNulls(uploadTable);

            string[] pkColumns = new string[]
                {
                    "Tp_Id",
                    "Trans_Set",
                    "Recv_Date",
                    "Control_No",
                    "Mfg_Source",
                    "Mod_Yr",
                    "Part_Number",
                    "Mfg_Plant",
                    "Po_No",
                    "Manifest_No",
                    "Bundle_Serial_Num",
                    "Ship_Date"
                };

            // Remove duplicates from the incoming DataTable first
            uploadTable = RemoveDuplicateRows(uploadTable, pkColumns);

            using (SqlConnection sqlConn = new SqlConnection(conn))
            {
                sqlConn.Open();

                using (SqlTransaction tx = sqlConn.BeginTransaction())
                {
                    try
                    {
                        // 1. Create temp staging table
                        string createTempSql = @"
                            SELECT TOP 0 *
                            INTO #EDI20031_Stage
                            FROM dbo.EDI20031;";

                        using (SqlCommand cmd = new SqlCommand(createTempSql, sqlConn, tx))
                        {
                            cmd.CommandTimeout = 120;
                            cmd.ExecuteNonQuery();
                        }

                        // 2. Bulk copy into staging table
                        using (SqlBulkCopy bulkCopy = new SqlBulkCopy(sqlConn, SqlBulkCopyOptions.Default, tx))
                        {
                            bulkCopy.DestinationTableName = "#EDI20031_Stage";
                            bulkCopy.BatchSize = 1000;
                            bulkCopy.BulkCopyTimeout = 120;

                            foreach (DataColumn col in uploadTable.Columns)
                            {
                                bulkCopy.ColumnMappings.Add(col.ColumnName, col.ColumnName);
                            }

                            bulkCopy.WriteToServer(uploadTable);
                        }

                        // 3. Build SQL dynamically
                        List<string> allColumns = GetWritableColumns(uploadTable);
                        List<string> nonPkColumns = GetNonPkColumns(allColumns, pkColumns);

                        string joinClause = BuildJoinClause(pkColumns, "t", "s");
                        string setClause = BuildSetClause(nonPkColumns, "t", "s");
                        string insertColumns = BuildColumnList(allColumns);
                        string selectColumns = BuildPrefixedColumnList(allColumns, "s");

                        // 4. Update rows that already exist
                        if (nonPkColumns.Count > 0)
                        {
                            string updateSql = @"
                                UPDATE t
                                   SET " + setClause + @"
                                FROM dbo.EDI20031 t
                                INNER JOIN #EDI20031_Stage s
                                        ON " + joinClause + ";";

                            using (SqlCommand cmd = new SqlCommand(updateSql, sqlConn, tx))
                            {
                                cmd.CommandTimeout = 120;
                                cmd.ExecuteNonQuery();
                            }
                        }

                        // 5. Insert rows that do not exist yet
                        string insertSql = @"
                            INSERT INTO dbo.EDI20031
                            (
                                " + insertColumns + @"
                            )
                            SELECT
                                " + selectColumns + @"
                            FROM #EDI20031_Stage s
                            WHERE NOT EXISTS
                            (
                                SELECT 1
                                FROM dbo.EDI20031 t
                                WHERE " + joinClause + @"
                            );";

                        using (SqlCommand cmd = new SqlCommand(insertSql, sqlConn, tx))
                        {
                            cmd.CommandTimeout = 120;
                            cmd.ExecuteNonQuery();
                        }

                        tx.Commit();
                    }
                    catch (Exception e)
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }
       

    // --------(Start)------------- The Following code is used for all table updates ------------------------------------------

        private DataTable RemoveDuplicateRows(DataTable source, string[] keyColumns)
        {
            DataTable result = source.Clone();
            Hashtable seen = new Hashtable();

            foreach (DataRow row in source.Rows)
            {
                StringBuilder sb = new StringBuilder();

                for (int i = 0; i < keyColumns.Length; i++)
                {
                    object val = row[keyColumns[i]];
                    sb.Append(val == DBNull.Value ? "" : val.ToString().Trim());
                    sb.Append("|");
                }

                string key = sb.ToString();

                if (!seen.ContainsKey(key))
                {
                    seen.Add(key, null);
                    result.ImportRow(row);
                }
            }

            return result;
        }

        private List<string> GetWritableColumns(DataTable table)
        {
            List<string> cols = new List<string>();

            foreach (DataColumn col in table.Columns)
            {
                if (!IsExcludedSqlManagedColumn(col.ColumnName))
                    cols.Add(col.ColumnName);
            }

            return cols;
        }


        private bool IsExcludedSqlManagedColumn(string colName)
        {
            string name = colName.Trim();

            return string.Compare(name, "DEX_ROW_ID", true) == 0
                || string.Compare(name, "rowversion", true) == 0
                || string.Compare(name, "timestamp", true) == 0;
        }



        private List<string> GetNonPkColumns(List<string> allColumns, string[] pkColumns)
        {
            List<string> cols = new List<string>();

            foreach (string col in allColumns)
            {
                bool isPk = false;

                for (int i = 0; i < pkColumns.Length; i++)
                {
                    if (string.Compare(col, pkColumns[i], true) == 0)
                    {
                        isPk = true;
                        break;
                    }
                }

                if (!isPk)
                    cols.Add(col);
            }

            return cols;
        }

        private string BuildJoinClause(string[] keyColumns, string leftAlias, string rightAlias)
        {
            StringBuilder sb = new StringBuilder();

            for (int i = 0; i < keyColumns.Length; i++)
            {
                if (i > 0)
                    sb.Append(" AND ");

                sb.Append(leftAlias);
                sb.Append(".[");
                sb.Append(keyColumns[i]);
                sb.Append("] = ");
                sb.Append(rightAlias);
                sb.Append(".[");
                sb.Append(keyColumns[i]);
                sb.Append("]");
            }

            return sb.ToString();
        }

        private string BuildSetClause(List<string> columns, string targetAlias, string sourceAlias)
        {
            StringBuilder sb = new StringBuilder();

            for (int i = 0; i < columns.Count; i++)
            {
                if (i > 0)
                    sb.Append(", ");

                sb.Append(targetAlias);
                sb.Append(".[");
                sb.Append(columns[i]);
                sb.Append("] = ");
                sb.Append(sourceAlias);
                sb.Append(".[");
                sb.Append(columns[i]);
                sb.Append("]");
            }

            return sb.ToString();
        }

        private string BuildColumnList(List<string> columns)
        {
            StringBuilder sb = new StringBuilder();

            for (int i = 0; i < columns.Count; i++)
            {
                if (i > 0)
                    sb.Append(", ");

                sb.Append("[");
                sb.Append(columns[i]);
                sb.Append("]");
            }

            return sb.ToString();
        }

        private string BuildPrefixedColumnList(List<string> columns, string alias)
        {
            StringBuilder sb = new StringBuilder();

            for (int i = 0; i < columns.Count; i++)
            {
                if (i > 0)
                    sb.Append(", ");

                sb.Append(alias);
                sb.Append(".[");
                sb.Append(columns[i]);
                sb.Append("]");
            }

            return sb.ToString();
        }
        
    //----------(End) -------------------------------------------------------------------------------------




     //**************************** UPDATE EDI40040 TABLE ***************************************************

        //private void UpdateEDI40040()
        //{
        //    DataTable edi40 = edi40040;

        //    if (edi40 != null && edi40.Rows.Count > 0)
        //    {
        //        foreach (DataRow edi4 in edi40.Rows)
        //        {
        //            string shipTo = Vit.GetFieldValue(edi4, "Mfg_Plant");

        //            if (shipTo != null && shipTo.Length > 0)
        //            {

        //                string supl = Vit.GetFieldValue(edi4, "Supplier_Code");
        //                string suplnm = Vit.GetFieldValue(edi4, "Supplier_Name");
        //                string icons = Vit.GetFieldValue(edi4, "Int_Consignee");

        //                string shpfrm = Vit.GetFieldValue(edi4, "Ship_From");
        //                string issuer = Vit.GetFieldValue(edi4, "Rlse_Issuer");
        //                string billto = Vit.GetFieldValue(edi4, "Bill_To");
        //                string ultdest = Vit.GetFieldValue(edi4, "Ultimate_Dest");
        //                string orderby = Vit.GetFieldValue(edi4, "Ordered_By");

        //                string origIa = Vit.GetFieldValue(edi4, "Orig_Inv_Advice_No");    // sam honda 846
        //                string plantId = Vit.GetFieldValue(edi4, "Plant_Id");              // sam
        //                string plantNm = Vit.GetFieldValue(edi4, "Plant_Name");            // sam
        //                string stname = Vit.GetFieldValue(edi4, "Ship_To_Name");          // sam
        //                string staddr1 = Vit.GetFieldValue(edi4, "Ship_To_Addr1");         // sam
        //                string staddr2 = Vit.GetFieldValue(edi4, "Ship_To_Addr2");         // sam

        //                string expdelvdt = Vit.GetFieldValue(edi4, "Expected_Delv_Date");
        //                string expdelvtm = Vit.GetFieldValue(edi4, "Expected_Delv_Time");
        //                string planedt = Vit.GetFieldValue(edi4, "P_Lane_Date");
        //                string planetm = Vit.GetFieldValue(edi4, "P_Lane_Time");
        //                string hdrDock = Vit.GetFieldValue(edi4, "Dock_Code");               // sam 01/19/2015 added new field for header 'Dock Code'
        //                string sellAcct = Vit.GetFieldValue(edi4, "Sellers_Acct_No");        // SAM 8/14/2019 new for FAURECIA EDI

        //                if (supl.Length == 0)
        //                    supl = shpfrm;


        //                string sql = string.Format(@"select * from EDI40040 where Mfg_Plant = '{0}'", shipTo);

        //                DataTable dt = Vit.getTable(sql);

        //                if (dt.Rows.Count == 0)          // if record doesn't exist then add
        //                    sql = string.Format(@"insert into EDI40040 values('{0}', '{1}', '{2}', '{3}', '{4}', '{5}', '{6}', '{7}', '{8}', '{9}', '{10}', '{11}', '{12}', '{13}', '{14}', '{15}', '{16}', '{17}', '{18}', '{19}', '{20}')", new object[] { shipTo, supl, suplnm, icons, shpfrm, issuer, billto, ultdest, orderby, origIa, plantId, plantNm, stname, staddr1, staddr2, expdelvdt, expdelvtm, planedt, planetm, hdrDock, sellAcct });
        //                else
        //                {                               // else update record.
        //                    if (supl.Length == 0)
        //                        supl = Vit.GetFieldValue(dt.Rows[0], "Supplier_Code");
        //                    if (suplnm.Length == 0)
        //                        suplnm = Vit.GetFieldValue(dt.Rows[0], "Supplier_Name");
        //                    if (icons.Length == 0)
        //                        icons = Vit.GetFieldValue(dt.Rows[0], "Int_Consignee");
        //                    if (shpfrm.Length == 0)
        //                        shpfrm = Vit.GetFieldValue(dt.Rows[0], "Ship_From");
        //                    if (issuer.Length == 0)
        //                        issuer = Vit.GetFieldValue(dt.Rows[0], "Rlse_Issuer");
        //                    if (billto.Length == 0)
        //                        billto = Vit.GetFieldValue(dt.Rows[0], "Bill_To");
        //                    if (ultdest.Length == 0)
        //                        ultdest = Vit.GetFieldValue(dt.Rows[0], "Ultimate_Dest");
        //                    if (orderby.Length == 0)
        //                        orderby = Vit.GetFieldValue(dt.Rows[0], "Ordered_By");

        //                    if (origIa.Length == 0)                                             // sam honda 846
        //                        origIa = Vit.GetFieldValue(dt.Rows[0], "Orig_Inv_Advice_No");
        //                    if (plantId.Length == 0)
        //                        plantId = Vit.GetFieldValue(dt.Rows[0], "Plant_Id");
        //                    if (plantNm.Length == 0)
        //                        plantNm = Vit.GetFieldValue(dt.Rows[0], "Plant_Name");
        //                    if (stname.Length == 0)
        //                        stname = Vit.GetFieldValue(dt.Rows[0], "Ship_To_Name");
        //                    if (staddr1.Length == 0)
        //                        staddr1 = Vit.GetFieldValue(dt.Rows[0], "Ship_To_Addr1");
        //                    if (staddr2.Length == 0)
        //                        staddr2 = Vit.GetFieldValue(dt.Rows[0], "Ship_To_Addr2");

        //                    if (expdelvdt.Length == 0)
        //                        expdelvdt = Vit.GetFieldValue(dt.Rows[0], "Expected_Delv_Date");
        //                    if (expdelvtm.Length == 0)
        //                        expdelvtm = Vit.GetFieldValue(dt.Rows[0], "Expected_Delv_Time");
        //                    if (planedt.Length == 0)
        //                        planedt = Vit.GetFieldValue(dt.Rows[0], "P_Lane_Date");
        //                    if (planetm.Length == 0)
        //                        planetm = Vit.GetFieldValue(dt.Rows[0], "P_Lane_Time");
        //                    if (hdrDock.Length == 0)
        //                        hdrDock = Vit.GetFieldValue(dt.Rows[0], "Dock_Code");
        //                    if (sellAcct.Length == 0)
        //                        sellAcct = Vit.GetFieldValue(dt.Rows[0], "Sellers_Acct_No");

        //                    sql = string.Format(@"update EDI40040 set Supplier_Code = '{0}', Supplier_Name = '{1}', Int_Consignee = '{2}', Ship_From = '{3}', Rlse_Issuer = '{4}', Bill_To = '{5}', Ultimate_Dest = '{6}', Ordered_By = '{7}', Orig_Inv_Advice_No = '{8}', Plant_Id = '{9}', Plant_Name = '{10}', Ship_To_Name = '{11}', Ship_To_Addr1 = '{12}', Ship_To_Addr2 = '{13}', Expected_Delv_Date = '{14}', Expected_Delv_Time = '{15}', P_Lane_Date = '{16}', P_Lane_Time = '{17}', Dock_Code = '{18}', Sellers_Acct_No = '{19}' where Mfg_Plant = '{20}'", new object[] { supl, suplnm, icons, shpfrm, issuer, billto, ultdest, orderby, origIa, plantId, plantNm, stname, staddr1, staddr2, expdelvdt, expdelvtm, planedt, planetm, hdrDock, sellAcct, shipTo });
        //                }
        //                Vit.UpdateDB(sql);
        //            }
        //        }
        //    }
        //}


        private void UpdateEDI40040()
        {
            if (edi40040 == null || edi40040.Rows.Count == 0)
                return;

            DataTable uploadTable = BuildMergedEDI40040Table(edi40040);

            if (uploadTable.Rows.Count == 0)
                return;

            using (SqlConnection sqlConn = new SqlConnection(conn))
            {
                sqlConn.Open();

                using (SqlTransaction tx = sqlConn.BeginTransaction())
                {
                    try
                    {
                        string createTempSql = @"
                            SELECT TOP 0 *
                            INTO #EDI40040_Stage
                            FROM dbo.EDI40040;";

                        using (SqlCommand cmd = new SqlCommand(createTempSql, sqlConn, tx))
                        {
                            cmd.CommandTimeout = 120;
                            cmd.ExecuteNonQuery();
                        }

                        List<string> allColumns = GetWritableColumns(uploadTable);

                        using (SqlBulkCopy bulkCopy = new SqlBulkCopy(sqlConn, SqlBulkCopyOptions.Default, tx))
                        {
                            bulkCopy.DestinationTableName = "#EDI40040_Stage";
                            bulkCopy.BatchSize = 1000;
                            bulkCopy.BulkCopyTimeout = 120;

                            foreach (string colName in allColumns)
                            {
                                bulkCopy.ColumnMappings.Add(colName, colName);
                            }

                            bulkCopy.WriteToServer(uploadTable);
                        }

                        string updateSql = @"
                            UPDATE t
                               SET t.[Supplier_Code]      = CASE WHEN LTRIM(RTRIM(ISNULL(s.[Supplier_Code], '')))      <> '' THEN s.[Supplier_Code]      ELSE t.[Supplier_Code] END,
                                   t.[Supplier_Name]      = CASE WHEN LTRIM(RTRIM(ISNULL(s.[Supplier_Name], '')))      <> '' THEN s.[Supplier_Name]      ELSE t.[Supplier_Name] END,
                                   t.[Int_Consignee]      = CASE WHEN LTRIM(RTRIM(ISNULL(s.[Int_Consignee], '')))      <> '' THEN s.[Int_Consignee]      ELSE t.[Int_Consignee] END,
                                   t.[Ship_From]          = CASE WHEN LTRIM(RTRIM(ISNULL(s.[Ship_From], '')))          <> '' THEN s.[Ship_From]          ELSE t.[Ship_From] END,
                                   t.[Rlse_Issuer]        = CASE WHEN LTRIM(RTRIM(ISNULL(s.[Rlse_Issuer], '')))        <> '' THEN s.[Rlse_Issuer]        ELSE t.[Rlse_Issuer] END,
                                   t.[Bill_To]            = CASE WHEN LTRIM(RTRIM(ISNULL(s.[Bill_To], '')))            <> '' THEN s.[Bill_To]            ELSE t.[Bill_To] END,
                                   t.[Ultimate_Dest]      = CASE WHEN LTRIM(RTRIM(ISNULL(s.[Ultimate_Dest], '')))      <> '' THEN s.[Ultimate_Dest]      ELSE t.[Ultimate_Dest] END,
                                   t.[Ordered_By]         = CASE WHEN LTRIM(RTRIM(ISNULL(s.[Ordered_By], '')))         <> '' THEN s.[Ordered_By]         ELSE t.[Ordered_By] END,
                                   t.[Orig_Inv_Advice_No] = CASE WHEN LTRIM(RTRIM(ISNULL(s.[Orig_Inv_Advice_No], ''))) <> '' THEN s.[Orig_Inv_Advice_No] ELSE t.[Orig_Inv_Advice_No] END,
                                   t.[Plant_Id]           = CASE WHEN LTRIM(RTRIM(ISNULL(s.[Plant_Id], '')))           <> '' THEN s.[Plant_Id]           ELSE t.[Plant_Id] END,
                                   t.[Plant_Name]         = CASE WHEN LTRIM(RTRIM(ISNULL(s.[Plant_Name], '')))         <> '' THEN s.[Plant_Name]         ELSE t.[Plant_Name] END,
                                   t.[Ship_To_Name]       = CASE WHEN LTRIM(RTRIM(ISNULL(s.[Ship_To_Name], '')))       <> '' THEN s.[Ship_To_Name]       ELSE t.[Ship_To_Name] END,
                                   t.[Ship_To_Addr1]      = CASE WHEN LTRIM(RTRIM(ISNULL(s.[Ship_To_Addr1], '')))      <> '' THEN s.[Ship_To_Addr1]      ELSE t.[Ship_To_Addr1] END,
                                   t.[Ship_To_Addr2]      = CASE WHEN LTRIM(RTRIM(ISNULL(s.[Ship_To_Addr2], '')))      <> '' THEN s.[Ship_To_Addr2]      ELSE t.[Ship_To_Addr2] END,
                                   t.[Expected_Delv_Date] = CASE WHEN LTRIM(RTRIM(ISNULL(s.[Expected_Delv_Date], ''))) <> '' THEN s.[Expected_Delv_Date] ELSE t.[Expected_Delv_Date] END,
                                   t.[Expected_Delv_Time] = CASE WHEN LTRIM(RTRIM(ISNULL(s.[Expected_Delv_Time], ''))) <> '' THEN s.[Expected_Delv_Time] ELSE t.[Expected_Delv_Time] END,
                                   t.[P_Lane_Date]        = CASE WHEN LTRIM(RTRIM(ISNULL(s.[P_Lane_Date], '')))        <> '' THEN s.[P_Lane_Date]        ELSE t.[P_Lane_Date] END,
                                   t.[P_Lane_Time]        = CASE WHEN LTRIM(RTRIM(ISNULL(s.[P_Lane_Time], '')))        <> '' THEN s.[P_Lane_Time]        ELSE t.[P_Lane_Time] END,
                                   t.[Dock_Code]          = CASE WHEN LTRIM(RTRIM(ISNULL(s.[Dock_Code], '')))          <> '' THEN s.[Dock_Code]          ELSE t.[Dock_Code] END,
                                   t.[Sellers_Acct_No]    = CASE WHEN LTRIM(RTRIM(ISNULL(s.[Sellers_Acct_No], '')))    <> '' THEN s.[Sellers_Acct_No]    ELSE t.[Sellers_Acct_No] END
                            FROM dbo.EDI40040 t
                            INNER JOIN #EDI40040_Stage s
                                    ON t.[Mfg_Plant] = s.[Mfg_Plant];";

                        using (SqlCommand cmd = new SqlCommand(updateSql, sqlConn, tx))
                        {
                            cmd.CommandTimeout = 120;
                            cmd.ExecuteNonQuery();
                        }

                        string insertSql = @"
                            INSERT INTO dbo.EDI40040
                            (
                                [Mfg_Plant],
                                [Supplier_Code],
                                [Supplier_Name],
                                [Int_Consignee],
                                [Ship_From],
                                [Rlse_Issuer],
                                [Bill_To],
                                [Ultimate_Dest],
                                [Ordered_By],
                                [Orig_Inv_Advice_No],
                                [Plant_Id],
                                [Plant_Name],
                                [Ship_To_Name],
                                [Ship_To_Addr1],
                                [Ship_To_Addr2],
                                [Expected_Delv_Date],
                                [Expected_Delv_Time],
                                [P_Lane_Date],
                                [P_Lane_Time],
                                [Dock_Code],
                                [Sellers_Acct_No]
                            )
                            SELECT
                                s.[Mfg_Plant],
                                s.[Supplier_Code],
                                s.[Supplier_Name],
                                s.[Int_Consignee],
                                s.[Ship_From],
                                s.[Rlse_Issuer],
                                s.[Bill_To],
                                s.[Ultimate_Dest],
                                s.[Ordered_By],
                                s.[Orig_Inv_Advice_No],
                                s.[Plant_Id],
                                s.[Plant_Name],
                                s.[Ship_To_Name],
                                s.[Ship_To_Addr1],
                                s.[Ship_To_Addr2],
                                s.[Expected_Delv_Date],
                                s.[Expected_Delv_Time],
                                s.[P_Lane_Date],
                                s.[P_Lane_Time],
                                s.[Dock_Code],
                                s.[Sellers_Acct_No]
                            FROM #EDI40040_Stage s
                            WHERE NOT EXISTS
                            (
                                SELECT 1
                                FROM dbo.EDI40040 t
                                WHERE t.[Mfg_Plant] = s.[Mfg_Plant]
                            );";

                        using (SqlCommand cmd = new SqlCommand(insertSql, sqlConn, tx))
                        {
                            cmd.CommandTimeout = 120;
                            cmd.ExecuteNonQuery();
                        }

                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }


        private DataTable BuildMergedEDI40040Table(DataTable source)
        {
            DataTable result = source.Clone();
            Hashtable rowMap = new Hashtable();

            foreach (DataRow src in source.Rows)
            {
                string shipTo = Vit.GetFieldValue(src, "Mfg_Plant").Replace("\r", string.Empty).Trim();

                if (shipTo.Length == 0)
                    continue;

                if (!rowMap.ContainsKey(shipTo))
                {
                    DataRow newRow = result.NewRow();

                    foreach (DataColumn col in source.Columns)
                    {
                        if (string.Compare(col.ColumnName, "Mfg_Plant", true) == 0)
                            newRow[col.ColumnName] = shipTo;
                        else
                            newRow[col.ColumnName] = src[col.ColumnName];
                    }

                    string supl = GetSafeString(newRow, "Supplier_Code");
                    string shpfrm = GetSafeString(newRow, "Ship_From");
                    if (supl.Length == 0)
                        newRow["Supplier_Code"] = shpfrm;

                    result.Rows.Add(newRow);
                    rowMap.Add(shipTo, newRow);
                }
                else
                {
                    DataRow existing = (DataRow)rowMap[shipTo];
                    MergeEDI40040Row(existing, src);
                }
            }

            RemoveNulls(result);
            return result;
        }


        private void MergeEDI40040Row(DataRow target, DataRow source)
        {
            SetIfNotBlank(target, source, "Supplier_Code");
            SetIfNotBlank(target, source, "Supplier_Name");
            SetIfNotBlank(target, source, "Int_Consignee");
            SetIfNotBlank(target, source, "Ship_From");
            SetIfNotBlank(target, source, "Rlse_Issuer");
            SetIfNotBlank(target, source, "Bill_To");
            SetIfNotBlank(target, source, "Ultimate_Dest");
            SetIfNotBlank(target, source, "Ordered_By");
            SetIfNotBlank(target, source, "Orig_Inv_Advice_No");
            SetIfNotBlank(target, source, "Plant_Id");
            SetIfNotBlank(target, source, "Plant_Name");
            SetIfNotBlank(target, source, "Ship_To_Name");
            SetIfNotBlank(target, source, "Ship_To_Addr1");
            SetIfNotBlank(target, source, "Ship_To_Addr2");
            SetIfNotBlank(target, source, "Expected_Delv_Date");
            SetIfNotBlank(target, source, "Expected_Delv_Time");
            SetIfNotBlank(target, source, "P_Lane_Date");
            SetIfNotBlank(target, source, "P_Lane_Time");
            SetIfNotBlank(target, source, "Dock_Code");
            SetIfNotBlank(target, source, "Sellers_Acct_No");

            string supl = GetSafeString(target, "Supplier_Code");
            string shpfrm = GetSafeString(target, "Ship_From");
            if (supl.Length == 0 && shpfrm.Length > 0)
                target["Supplier_Code"] = shpfrm;
        }

        private void SetIfNotBlank(DataRow target, DataRow source, string columnName)
        {
            string value = Vit.GetFieldValue(source, columnName);
            if (value != null && value.Trim().Length > 0)
                target[columnName] = value;
        }

        private string GetSafeString(DataRow row, string columnName)
        {
            object val = row[columnName];
            return val == DBNull.Value || val == null ? "" : val.ToString().Trim();
        }


      //*************************************** UPDATE EDI40050 TABLE **********************************************

        //private void UpdateEDI40050()
        //{           
        //    DataTable edi50 = edi40050;
        //    DataTable dt = new DataTable();

        //    if (edi50 != null && edi50.Rows.Count > 0)
        //    {               
        //        foreach (DataRow dr50 in edi50.Rows)
        //        {
        //            string st = Vit.GetFieldValue(dr50, "Mfg_Plant");       
        //            st = st.Replace("\r", string.Empty);

        //            if (st != null && st.Length > 0)
        //            {
        //                dt = new DataTable();
        //                daEDI40050 = CreateDataAdapter("EDI40050", st, dt);


        //                string pn = Vit.GetFieldValue(dr50, "Part_Number");

        //                if (pn.Length > 0)
        //                {
        //                    DataRow[] rows = dt.Select("Mfg_Plant = '" + st + "' AND Part_Number = '" + pn + "'");

        //                    if (rows.Length > 0)
        //                    {
        //                        DataRow dr = rows[0];
        //                        for (int j = 2; j < edi50.Columns.Count; j++)
        //                        {
        //                            if (Vit.GetFieldValue(dr50, j).Length > 0)
        //                                dr[j] = dr50[j];
        //                        }
        //                    }
        //                    else
        //                    {
        //                        DataRow dr = dt.NewRow();
        //                        for (int j = 0; j < edi50.Columns.Count; j++)
        //                            dr[j] = dr50[j];

        //                        dt.Rows.Add(dr);
        //                    }
        //                }
        //            }

        //            try
        //            {
        //                RemoveNulls(dt);
        //                daEDI40050.Update(dt);
        //            }
        //            catch (Exception e)
        //            {
        //                string m = e.Message;
        //            }
        //        }
        //    }
        //}



        private void UpdateEDI40050()
        {
            if (edi40050 == null || edi40050.Rows.Count == 0)
                return;

            DataTable uploadTable = BuildMergedEDI40050Table(edi40050);

            if (uploadTable.Rows.Count == 0)
                return;

            using (SqlConnection sqlConn = new SqlConnection(conn))
            {
                sqlConn.Open();

                using (SqlTransaction tx = sqlConn.BeginTransaction())
                {
                    try
                    {
                        string createTempSql = @"
                            SELECT TOP 0 *
                            INTO #EDI40050_Stage
                            FROM dbo.EDI40050;";

                        using (SqlCommand cmd = new SqlCommand(createTempSql, sqlConn, tx))
                        {
                            cmd.CommandTimeout = 120;
                            cmd.ExecuteNonQuery();
                        }

                        List<string> allColumns = GetWritableColumns(uploadTable);

                        using (SqlBulkCopy bulkCopy = new SqlBulkCopy(sqlConn, SqlBulkCopyOptions.Default, tx))
                        {
                            bulkCopy.DestinationTableName = "#EDI40050_Stage";
                            bulkCopy.BatchSize = 1000;
                            bulkCopy.BulkCopyTimeout = 120;

                            foreach (string colName in allColumns)
                            {
                                bulkCopy.ColumnMappings.Add(colName, colName);
                            }

                            bulkCopy.WriteToServer(uploadTable);
                        }

                        List<string> updateColumns = new List<string>();
                        foreach (string col in allColumns)
                        {
                            if (string.Compare(col, "Mfg_Plant", true) == 0) continue;
                            if (string.Compare(col, "Part_Number", true) == 0) continue;
                            updateColumns.Add(col);
                        }

                        string updateSetClause = BuildNonBlankUpdateSetClause(updateColumns, "t", "s");

                        if (updateColumns.Count > 0)
                        {
                            string updateSql = @"
                                UPDATE t
                                   SET " + updateSetClause + @"
                                FROM dbo.EDI40050 t
                                INNER JOIN #EDI40050_Stage s
                                        ON t.[Mfg_Plant] = s.[Mfg_Plant]
                                       AND t.[Part_Number] = s.[Part_Number];";

                            using (SqlCommand cmd = new SqlCommand(updateSql, sqlConn, tx))
                            {
                                cmd.CommandTimeout = 120;
                                cmd.ExecuteNonQuery();
                            }
                        }

                        string insertColumns = BuildColumnList(allColumns);
                        string selectColumns = BuildPrefixedColumnList(allColumns, "s");

                        string insertSql = @"
                            INSERT INTO dbo.EDI40050
                            (
                                " + insertColumns + @"
                            )
                            SELECT
                                " + selectColumns + @"
                            FROM #EDI40050_Stage s
                            WHERE NOT EXISTS
                            (
                                SELECT 1
                                FROM dbo.EDI40050 t
                                WHERE t.[Mfg_Plant] = s.[Mfg_Plant]
                                  AND t.[Part_Number] = s.[Part_Number]
                            );";

                        using (SqlCommand cmd = new SqlCommand(insertSql, sqlConn, tx))
                        {
                            cmd.CommandTimeout = 120;
                            cmd.ExecuteNonQuery();
                        }

                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }


        private DataTable BuildMergedEDI40050Table(DataTable source)
        {
            DataTable result = source.Clone();
            Hashtable rowMap = new Hashtable();

            foreach (DataRow src in source.Rows)
            {
                string mfgPlant   = Vit.GetFieldValue(src, "Mfg_Plant").Replace("\r", string.Empty).Trim();
                string partNumber = Vit.GetFieldValue(src, "Part_Number").Trim();

                if (mfgPlant.Length == 0 || partNumber.Length == 0)
                    continue;

                string key = mfgPlant + "|" + partNumber;

                if (!rowMap.ContainsKey(key))
                {
                    DataRow newRow = result.NewRow();

                    foreach (DataColumn col in source.Columns)
                    {
                        if (string.Compare(col.ColumnName, "Mfg_Plant", true) == 0)
                            newRow[col.ColumnName] = mfgPlant;
                        else if (string.Compare(col.ColumnName, "Part_Number", true) == 0)
                            newRow[col.ColumnName] = partNumber;
                        else
                            newRow[col.ColumnName] = src[col.ColumnName];
                    }

                    result.Rows.Add(newRow);
                    rowMap.Add(key, newRow);
                }
                else
                {
                    DataRow existing = (DataRow)rowMap[key];
                    MergeEDI40050Row(existing, src);
                }
            }

            RemoveNulls(result);
            return result;
        }


        private void MergeEDI40050Row(DataRow target, DataRow source)
        {
            for (int j = 2; j < source.Table.Columns.Count; j++)
            {
                string colName = source.Table.Columns[j].ColumnName;

                if (IsExcludedSqlManagedColumn(colName))
                    continue;

                string value = Vit.GetFieldValue(source, j);
                if (value.Length > 0)
                    target[colName] = source[j];
            }
        }

        private string BuildNonBlankUpdateSetClause(List<string> columns, string targetAlias, string sourceAlias)
        {
            StringBuilder sb = new StringBuilder();

            for (int i = 0; i < columns.Count; i++)
            {
                if (i > 0)
                    sb.Append(", ");

                string col = columns[i];

                sb.Append(targetAlias);
                sb.Append(".[");
                sb.Append(col);
                sb.Append("] = CASE WHEN LTRIM(RTRIM(ISNULL(CONVERT(varchar(max), ");
                sb.Append(sourceAlias);
                sb.Append(".[");
                sb.Append(col);
                sb.Append("]), ''))) <> '' THEN ");
                sb.Append(sourceAlias);
                sb.Append(".[");
                sb.Append(col);
                sb.Append("] ELSE ");
                sb.Append(targetAlias);
                sb.Append(".[");
                sb.Append(col);
                sb.Append("] END");
            }

            return sb.ToString();
        }




    //-----------------------------------------------------------------------------------------------------

        private void RemoveNulls(DataTable dt)
        {
            foreach (DataRow dr in dt.Rows)
            {
                foreach (DataColumn dc in dt.Columns)
                {
                    if (dc.ColumnName != "DEX_ROW_ID")
                    {

                        if (Convert.IsDBNull(dr[dc]) || dr[dc] == null ||
                            dr[dc].ToString().Trim().Length == 0)
                        {
                            if (dc.DataType == typeof(string))
                                dr[dc] = " ";
                            else if (dc.DataType == typeof(DateTime))
                                dr[dc] = new DateTime(1900, 1, 1);
                            else if (dc.DataType == typeof(int) ||
                                dc.DataType == typeof(short) ||
                                dc.DataType == typeof(long) ||
                                dc.DataType == typeof(float) ||
                                dc.DataType == typeof(double) ||
                                dc.DataType == typeof(decimal))
                                dr[dc] = 0;
                            else
                            {
                                Type t = dc.DataType;
                            }
                        }
                    }
                }
            }
        }




     // *********************************** UPDATE EDI40055 TABLE *************************************************

        //private void UpdateEDI40055()
        //{
        //    if (TpId != "FORD" && TpId != "FORDFEB" && TpId != "FORDCRWN" && TpId != "FORDHEARN")    // SAM 11/6/2017 dont write FORD JITs to this table
        //    {
        //        if (SubTable != null && SubTable.Rows.Count > 0)        // SubTable = "EDI40055" for 862 JITS....
        //        {
        //            if (transType != "850")                 // sam 3/11/2011 added to skip if 850..only for 862
        //                UpdateDifference(SubTable);         // update difference report.

        //            string st = Vit.GetFieldValue(SubTable.Rows[0], "Mfg_Plant");
                    
        //            DataTable dt = new DataTable();
        //            SqlDataAdapter da = new SqlDataAdapter();


        //            // SAM 4/28/2021 Added below mods to not delete all records. Only delete if plant/part/date/time match. (TOYOTA ONLY!)
        //            if (TpId != "TOYOTA" && TpId != "HONDA" && TpId != "HONDATV")           // SAM 11/21/2023 Added HONDA because was deleting records that were not in new releases.
        //            {
        //                da = CreateDataAdapter(SubTableName, st, dt);
        //                DeletePrevRecords(da, dt, SubTable);                      // delete all existing part no's
        //            }
        //            else
        //            {
        //                da = new SqlDataAdapter("SELECT * FROM " + SubTableName + " WHERE Mfg_Plant = '" + st + "'", conn);     // select all records from EDI40055 by plant
        //                cmdBuilder = new SqlCommandBuilder(da);
        //                da.Fill(dt);                                // fill the datatable with records selected.
        //                dt.Clear();                                 // now clear all records in datatable so to write the new ones below. 
        //                                                            // Only want to delete/rewrite new records or update records with same date/time. Leave older records.

        //                DataTable dttmp = new DataTable();
        //                string sqltmp = "";
        //                bool flg = true;
        //                DateTime datetmp;
        //                DateTime timetmp;

        //                foreach (DataRow drSub in SubTable.Rows)                        // for each new row processed from release, we want to check if it exists in EDI40055 by (plant/part/date/time)
        //                {                                                               // if so then we want to delete it and write the new one from the release.
        //                    string pn   = Vit.GetFieldValue(drSub, "Part_Number");
        //                    string date = Vit.GetFieldValue(drSub, "Ship_Date");
        //                    string time = Vit.GetFieldValue(drSub, "TIME1");
        //                    string seq  = Vit.GetFieldValue(drSub, "Seq_Num");

        //                    datetmp = DateTime.Parse(date);
        //                    timetmp = DateTime.Parse(time);

        //                    dttmp = Vit.GetDataRecords(string.Format(@"SELECT * FROM EDI40055 WHERE Mfg_Plant = '" + st + "' AND Part_Number = '" + pn + "' AND Ship_Date = CONVERT(DATETIME, \'{0}\', 102) AND TIME1 = CONVERT(DATETIME, \'{1}\', 102)", datetmp.ToString("MM/dd/yyyy"), timetmp.ToString("MM/dd/yyyy HH:mm")));
        //                    if (dttmp.Rows.Count > 0)           // if duplicate record exists then delete it.
        //                    {
        //                        sqltmp = string.Format(@"DELETE FROM EDI40055 WHERE Mfg_Plant = '" + st + "' AND Part_Number = '" + pn + "' AND Ship_Date = CONVERT(DATETIME, \'{0}\', 102) AND TIME1 = CONVERT(DATETIME, \'{1}\', 102)", datetmp.ToString("MM/dd/yyyy"), timetmp.ToString("MM/dd/yyyy HH:mm"));
        //                        flg = Vit.UpdateDB(sqltmp);
        //                    }
        //                }
        //            }
        //            // SAM END OF MODS........... Now we write the new rows in below loop.
                 
                    
        //            foreach (DataRow drSub in SubTable.Rows)
        //            {
        //                string pn   = Vit.GetFieldValue(drSub, "Part_Number");
        //                string date = Vit.GetFieldValue(drSub, "Ship_Date");
        //                string time = Vit.GetFieldValue(drSub, "TIME1");
        //                string seq  = Vit.GetFieldValue(drSub, "Seq_Num");
        //                string qty  = Vit.GetFieldValue(drSub, "Ship_Quantity");                     // SAM 6/22/2021 New to check if Qty = 0 to skip record TOYOTA                        
        //                   int qty1 = int.Parse(qty);                                                // SAM ""

        //                if (pn.Length > 0 && date.Length > 0 && time.Length > 0 && seq.Length > 0)
        //                {
        //                    if (TpId == "TOYOTA")                   // SAM 6/22/2021
        //                    {
        //                        if (qty1 > 0)                       // SAM 6/22/2021 if Qty = 0 skip record.
        //                        {
        //                            DataRow dr = dt.NewRow();
        //                            for (int j = 0; j < SubTable.Columns.Count; j++)
        //                                dr[j] = drSub[j];
        //                            dt.Rows.Add(dr);
        //                        }
        //                    }
        //                    else
        //                    {
        //                        DataRow dr = dt.NewRow();
        //                        for (int j = 0; j < SubTable.Columns.Count; j++)
        //                            dr[j] = drSub[j];
        //                        dt.Rows.Add(dr);
        //                    }
        //                }
        //            }

        //            try
        //            {
        //                RemoveNulls(dt);
        //                da.Update(dt);
        //            }
        //            catch (Exception e)
        //            {
        //                string m = e.Message;
        //            }
        //        }
        //    }
        //}



        private void UpdateEDI40055()
        {
            if (TpId == "FORD" || TpId == "FORDFEB" || TpId == "FORDCRWN" || TpId == "FORDHEARN")
                return;

            if (SubTable == null || SubTable.Rows.Count == 0)
                return;

            if (transType != "850")
                UpdateDifference(SubTable);

            DataTable uploadTable = BuildMergedEDI40055Table(SubTable);

            if (uploadTable.Rows.Count == 0)
                return;

            string[] pkColumns = new string[]
            {
                "Mfg_Plant",
                "Part_Number",
                "Ship_Date",
                "TIME1",
                "Seq_Num"
            };

            using (SqlConnection sqlConn = new SqlConnection(conn))
            {
                sqlConn.Open();

                using (SqlTransaction tx = sqlConn.BeginTransaction())
                {
                    try
                    {
                        string createTempSql = @"
                            SELECT TOP 0 *
                            INTO #EDI40055_Stage
                            FROM dbo.EDI40055;";

                        using (SqlCommand cmd = new SqlCommand(createTempSql, sqlConn, tx))
                        {
                            cmd.CommandTimeout = 120;
                            cmd.ExecuteNonQuery();
                        }

                        List<string> allColumns = GetWritableColumns(uploadTable);
                        List<string> nonPkColumns = GetNonPkColumns(allColumns, pkColumns);

                        using (SqlBulkCopy bulkCopy = new SqlBulkCopy(sqlConn, SqlBulkCopyOptions.Default, tx))
                        {
                            bulkCopy.DestinationTableName = "#EDI40055_Stage";
                            bulkCopy.BatchSize = 1000;
                            bulkCopy.BulkCopyTimeout = 120;

                            foreach (string colName in allColumns)
                                bulkCopy.ColumnMappings.Add(colName, colName);

                            bulkCopy.WriteToServer(uploadTable);
                        }

                        bool preserveOlderRows =
                            (TpId == "TOYOTA" || TpId == "HONDA" || TpId == "HONDATV");

                        if (!preserveOlderRows)
                        {
                            // Old behavior was "DeletePrevRecords(...)" then write fresh rows.
                            // Do that in one set-based delete instead of row-by-row adapter work.
                            string deleteSql = @"
                                DELETE t
                                FROM dbo.EDI40055 t
                                WHERE EXISTS
                                (
                                    SELECT 1
                                    FROM
                                    (
                                        SELECT DISTINCT s.[Mfg_Plant], s.[Part_Number]
                                        FROM #EDI40055_Stage s
                                    ) x
                                    WHERE x.[Mfg_Plant] = t.[Mfg_Plant]
                                      AND x.[Part_Number] = t.[Part_Number]
                                );";

                            using (SqlCommand cmd = new SqlCommand(deleteSql, sqlConn, tx))
                            {
                                cmd.CommandTimeout = 120;
                                cmd.ExecuteNonQuery();
                            }

                            string insertColumnsOnly = BuildColumnList(allColumns);
                            string selectColumnsOnly = BuildPrefixedColumnList(allColumns, "s");

                            string insertFreshSql = @"
                                INSERT INTO dbo.EDI40055
                                (
                                    " + insertColumnsOnly + @"
                                )
                                SELECT
                                    " + selectColumnsOnly + @"
                                FROM #EDI40055_Stage s;";

                            using (SqlCommand cmd = new SqlCommand(insertFreshSql, sqlConn, tx))
                            {
                                cmd.CommandTimeout = 120;
                                cmd.ExecuteNonQuery();
                            }
                        }
                        else
                        {
                            // Toyota/Honda/HONDATV behavior:
                            // keep older unmatched rows, replace/update exact-key matches only
                            string joinClause = BuildJoinClause(pkColumns, "t", "s");
                            string setClause = BuildSetClause(nonPkColumns, "t", "s");
                            string insertColumns = BuildColumnList(allColumns);
                            string selectColumns = BuildPrefixedColumnList(allColumns, "s");

                            if (nonPkColumns.Count > 0)
                            {
                                string updateSql = @"
                                    UPDATE t
                                       SET " + setClause + @"
                                    FROM dbo.EDI40055 t
                                    INNER JOIN #EDI40055_Stage s
                                            ON " + joinClause + ";";

                                using (SqlCommand cmd = new SqlCommand(updateSql, sqlConn, tx))
                                {
                                    cmd.CommandTimeout = 120;
                                    cmd.ExecuteNonQuery();
                                }
                            }

                            string insertSql = @"
                                INSERT INTO dbo.EDI40055
                                (
                                    " + insertColumns + @"
                                )
                                SELECT
                                    " + selectColumns + @"
                                FROM #EDI40055_Stage s
                                WHERE NOT EXISTS
                                (
                                    SELECT 1
                                    FROM dbo.EDI40055 t
                                    WHERE " + joinClause + @"
                                );";

                            using (SqlCommand cmd = new SqlCommand(insertSql, sqlConn, tx))
                            {
                                cmd.CommandTimeout = 120;
                                cmd.ExecuteNonQuery();
                            }
                        }

                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }


        private DataTable BuildMergedEDI40055Table(DataTable source)
        {
            DataTable result = source.Clone();
            Hashtable rowMap = new Hashtable();

            foreach (DataRow drSub in source.Rows)
            {
                string plant = Vit.GetFieldValue(drSub, "Mfg_Plant").Replace("\r", string.Empty).Trim();
                string part = Vit.GetFieldValue(drSub, "Part_Number").Trim();
                string date = Vit.GetFieldValue(drSub, "Ship_Date").Trim();
                string time = Vit.GetFieldValue(drSub, "TIME1").Trim();
                string seq = Vit.GetFieldValue(drSub, "Seq_Num").Trim();
                string qty = Vit.GetFieldValue(drSub, "Ship_Quantity").Trim();

                if (plant.Length == 0 || part.Length == 0 || date.Length == 0 || time.Length == 0 || seq.Length == 0)
                    continue;

                if (TpId == "TOYOTA")
                {
                    int qty1 = 0;
                    int.TryParse(qty, out qty1);
                    if (qty1 <= 0)
                        continue;
                }

                string key = BuildEDI40055Key(drSub, plant);

                if (!rowMap.ContainsKey(key))
                {
                    DataRow newRow = result.NewRow();

                    foreach (DataColumn col in source.Columns)
                    {
                        if (string.Compare(col.ColumnName, "Mfg_Plant", true) == 0)
                            newRow[col.ColumnName] = plant;
                        else
                            newRow[col.ColumnName] = drSub[col.ColumnName];
                    }

                    result.Rows.Add(newRow);
                    rowMap.Add(key, newRow);
                }
                else
                {
                    // Exact same PK duplicate in incoming data:
                    // keep the later row values, matching the "new release wins" idea
                    DataRow existing = (DataRow)rowMap[key];

                    foreach (DataColumn col in source.Columns)
                    {
                        string colName = col.ColumnName;
                        if (IsExcludedSqlManagedColumn(colName))
                            continue;

                        existing[colName] = drSub[colName];
                    }

                    if (result.Columns.Contains("Mfg_Plant"))
                        existing["Mfg_Plant"] = plant;
                }
            }

            RemoveNulls(result);
            return result;
        }

        private string BuildEDI40055Key(DataRow row, string cleanedPlant)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(cleanedPlant);
            sb.Append("|");
            sb.Append(Vit.GetFieldValue(row, "Part_Number").Trim());
            sb.Append("|");
            sb.Append(GetComparableDateKey(row["Ship_Date"]));
            sb.Append("|");
            sb.Append(GetComparableDateKey(row["TIME1"]));
            sb.Append("|");
            sb.Append(Vit.GetFieldValue(row, "Seq_Num").Trim());
            return sb.ToString();
        }

        private string GetComparableDateKey(object value)
        {
            if (value == null || value == DBNull.Value)
                return "";

            DateTime dt;
            if (value is DateTime)
            {
                dt = (DateTime)value;
                return dt.ToString("yyyy-MM-dd HH:mm:ss");
            }

            DateTime.TryParse(value.ToString(), out dt);
            return dt == DateTime.MinValue ? value.ToString().Trim() : dt.ToString("yyyy-MM-dd HH:mm:ss");
        }





      //===============================================================================================================================

        private void UpdateDifference(DataTable currDt)
        {
            string st = Vit.GetFieldValue(SubTable.Rows[0], "Mfg_Plant");

            DataTable prevDt = Vit.GetDataRecords("SELECT * FROM EDI40055 WHERE Mfg_Plant = '" + st + "'");

            DataTable rptDt = new DataTable();
            SqlDataAdapter rptDa = CreateDataAdapter("EDI40056", st, rptDt);

            DeletePrevRecords(rptDa, rptDt, currDt);                // delete all rows in EDI40056 with part number matching that in EDI40055

            foreach (DataRow currDr in currDt.Rows)                 // foreach row in EDI40055
            {
                string part = Vit.GetFieldValue(currDr, "Part_Number");
                string date = ((DateTime)currDr["Ship_Date"]).ToString("yyyy-MM-dd HH:mm:ss");
                string time = ((DateTime)currDr["TIME1"]).ToString("yyyy-MM-dd HH:mm:ss");

                DataRow[] prevRows = prevDt.Select(String.Format("Part_Number = '{0}' AND Ship_Date = #{1}# AND TIME1 = #{2}# ", part, date, time));
                if (prevRows.Length == 0)
                    AddReportRow(rptDt, null, currDr);
                else
                {
                    if (Vit.GetFieldValueInt(currDr, "Ship_Quantity") != Vit.GetFieldValueInt(prevRows[0], "Ship_Quantity"))
                        AddReportRow(rptDt, prevRows[0], currDr);

                    prevDt.Rows.Remove(prevRows[0]);

                }
            }

            foreach (DataRow rptDr in rptDt.Rows)
            {
                string part = Vit.GetFieldValue(rptDr, "Part_Number");
                string date = ((DateTime)rptDr["Ship_Date"]).ToString("yyyy-MM-dd HH:mm:ss");

                DataRow[] prevRows = prevDt.Select(String.Format("Part_Number = '{0}' AND Ship_Date = #{1}#", part, date));
                if (prevRows.Length > 0)
                {
                    SetReportPrev(rptDr, prevRows[0]);
                    prevDt.Rows.Remove(prevRows[0]);
                }
            }

            rptDa.Update(rptDt);
        }

  
        
      //************************** Delete Previous Records with Matching Part No ***********************

        private void DeletePrevRecords(SqlDataAdapter da, DataTable dt, DataTable partsDt)
        {
            ArrayList parts = Vit.BuildArrayList(partsDt, 1);                 // partsDt = table EDI40055 
            foreach (string part in parts)
            {
                DataRow[] rows = dt.Select("Part_Number = '" + part + "'");     // Select all rows in EDI40056 Where Part_Number = EDI40055.Part_Number
                foreach (DataRow dr in rows)
                    dr.Delete();                                                // delete matching rows
            }
            da.Update(dt);
        }

        private void AddReportRow(DataTable rptDt, DataRow prevDr, DataRow currDr)
        {
            string st = Vit.GetFieldValue(SubTable.Rows[0], "Mfg_Plant");
            string part = Vit.GetFieldValue(currDr, "Part_Number");
            string date = ((DateTime)currDr["Ship_Date"]).ToString("yyyy-MM-dd HH:mm:ss");

            int seq = rptDt.Select(String.Format("Mfg_Plant = '{0}' AND Part_Number = '{1}' AND Ship_Date = #{2}#", st, part, date)).Length + 1;
            if (prevDr == null)
                rptDt.Rows.Add(currDr["Mfg_Plant"], currDr["Part_Number"], currDr["Ship_Date"], seq, Convert.DBNull, Convert.DBNull, Convert.DBNull, Convert.DBNull, Convert.DBNull, Convert.DBNull, currDr["TIME1"], currDr["Ship_Quantity"], currDr["Order_No"], currDr["Mfg_Lot_No"], currDr["Batch_No"], currDr["Job_Seq_No"]);
            else
                rptDt.Rows.Add(currDr["Mfg_Plant"], currDr["Part_Number"], currDr["Ship_Date"], seq, prevDr["TIME1"], prevDr["Ship_Quantity"], prevDr["Order_No"], prevDr["Mfg_Lot_No"], prevDr["Batch_No"], prevDr["Job_Seq_No"], currDr["TIME1"], currDr["Ship_Quantity"], currDr["Order_No"], currDr["Mfg_Lot_No"], currDr["Batch_No"], currDr["Job_Seq_No"]);
        }

        private void SetReportPrev(DataRow rptDr, DataRow prevDr)
        {
            rptDr["Previous_TIME1"] = prevDr["TIME1"];
            rptDr["Previous_Ship_Quantity"] = prevDr["Ship_Quantity"];
            rptDr["Previous_Order_No"] = prevDr["Order_No"];
            rptDr["Previous_Mfg_Lot_No"] = prevDr["Mfg_Lot_No"];
            rptDr["Previous_Batch_No"] = prevDr["Batch_No"];
            rptDr["Previous_Job_Seq_No"] = prevDr["Job_Seq_No"];
        }

        private SqlDataAdapter CreateDataAdapter(string tname, string mp, DataTable dt)
        {
            SqlDataAdapter da = new SqlDataAdapter("select * from " + tname + " where Mfg_Plant = '" + mp + "'", conn);
            cmdBuilder = new SqlCommandBuilder(da);
            da.Fill(dt);
            return da;
        }


        // SAM 12/3/2019 FOR ICI 810
        private SqlDataAdapter CreateInvDataAdapter(string tname, string iv, DataTable dt)
        {
            SqlDataAdapter da = new SqlDataAdapter("select * from " + tname + " where Tp_Id = '" + TpId + "' AND INVCNMBR = '" + iv + "'", conn);
            cmdBuilder = new SqlCommandBuilder(da);
            da.Fill(dt);
            return da;
        }

       

     // ==================(856)==================== UPDATE OSI20270 TABLE ====================================

        //private void UpdateOSI20270()                              // SAM 4/19/2020 New Process to update NEW Steel table off of EDI40020/25
        //{
        //    if (HdrTable != null && HdrTable.Rows.Count > 0)
        //    {                                
                
        //        // sam 2/11/2021 added section for two new fields to OSI20270 
        //        DateTime timePart = DateTime.Now;
        //        CultureInfo CI = new CultureInfo("en-US");
        //        string[] expectedFormats = new string[] { "yyMMdd", "yyyyMMdd" };
        //        recvDt = DateTime.ParseExact(strRcvDt, expectedFormats, CI, DateTimeStyles.NoCurrentDateDefault);

        //        if (gsTime.Length > 3)
        //        {                    
        //            expectedFormats = new string[] { "HHmm" };
        //            timePart = DateTime.ParseExact(gsTime, expectedFormats, CI, DateTimeStyles.NoCurrentDateDefault);
        //            if (timePart.Year < 1900)
        //                timePart = new DateTime(1900, 1, 1, timePart.Hour, timePart.Minute, timePart.Second); // set default 1900
        //        }
        //        // sam end of mod.............................................
                


        //        foreach (DataRow drHdr in HdrTable.Rows)                        // HdrTable = EDI40020
        //        {
        //            string vend = Vit.GetFieldValue(drHdr, "Vendor_Order");
        //            string bol  = Vit.GetFieldValue(drHdr, "BOL_Num");
        //            string part = Vit.GetFieldValue(drHdr, "Cust_Part_Num");
        //            string pon  = Vit.GetFieldValue(drHdr, "Cust_PO");
        //            string sdt  = Vit.GetFieldValue(drHdr, "Ship_Date");
        //            string supl = Vit.GetFieldValue(drHdr, "Supplier");

        //            DateTime shpdt = DateTime.Now;
        //            if (sdt != null && sdt.Length > 0)
        //                shpdt = DateTime.Parse(sdt);

        //            string dtstr = shpdt.ToString("yyyy/MM/dd 00:00:00");
        //            shpdt = DateTime.Parse(dtstr);

        //            string shortDt = shpdt.ToShortDateString();

        //            if (vend.Length > 0 && bol.Length > 0 && part.Length > 0)
        //            {
        //                DataRow[] rows = DtlTable.Select("Vendor_Order = '" + vend + "' AND BOL_Num = '" + bol + "' AND Cust_Part_Num = '" + part + "'");           // DtlTable = EDI40025

        //                foreach (DataRow dtrow in rows)
        //                {
        //                    string serl = Vit.GetFieldValue(dtrow, "Bundle_Serial_Num");

        //                    if (serl == null || serl.Length == 0)
        //                        continue;

        //                    string htnum = Vit.GetFieldValue(dtrow, "Mill_Heat_Num");

        //                    string custHeat = GetCustHeatNo(htnum);                             // sam new 5/27/2020 to add Cust_Heat_Num to OSI20270

        //                    string nobun = Vit.GetFieldValue(dtrow, "Num_Of_Bundles");
        //                    string nopc  = Vit.GetFieldValue(dtrow, "Num_Of_Pieces");
        //                    string wg    = Vit.GetFieldValue(dtrow, "Weight");

        //                    int numbndls = 0;
        //                    int numpcs   = 0;
        //                    int safetystk = 0;                  // SAM NEW 04/11/2024
        //                    double wght  = 0;

        //                    string heatComp  = "";              // SAM NEW 12/23/2024

        //                    if (nobun != null && nobun.Length > 0)
        //                        numbndls = int.Parse(nobun);
        //                    if (nopc != null && nopc.Length > 0)
        //                        numpcs = int.Parse(nopc);
        //                    if (wg != null && wg.Length > 0)
        //                        wght = double.Parse(wg);

        //                    string uom = Vit.GetFieldValue(dtrow, "UOM");
        //                    DateTime fillDt = DateTime.Parse("1/1/1900 12:00:00 AM");      // .MinValue;

        //                    string sql = string.Format(@"SELECT * FROM OSI20270 WHERE Bundle_Serial_Num = '{0}' AND INVCNMBR = '{1}'", serl, bol);
        //                    string mtFlag = "No";           // sam new 1/14/2022 

        //                    object[] In20270 = new object[] { serl, bol, "", fillDt, fillDt, vend, part, part, pon, shortDt, supl, "", htnum, custHeat, numbndls, numpcs, wght, "", "", wght, uom, fillDt, "", "", "", "", "", "", "", "", "Yes", "", "", "", "", "", fillDt, fillDt, "", "", "", fillDt, fillDt, recvDt, timePart, mtFlag, mtFlag, "", "", "", safetystk, "", MPS_RevNum, heatComp };

        //                    DataTable dt = Vit.getTable(sql);
        //                    if (dt.Rows.Count == 0)             // if record doesn't exist then add it.
        //                    {                                
        //                        sql = string.Format(@"INSERT INTO OSI20270 VALUES ('{0}', '{1}', '{2}', '{3}', '{4}', '{5}', '{6}', '{7}', '{8}', '{9}', '{10}', '{11}', '{12}', '{13}', {14}, {15}, {16}, '{17}', '{18}', {19}, '{20}', '{21}', '{22}', '{23}', '{24}', '{25}', '{26}', '{27}', '{28}', '{29}', '{30}', '{31}', '{32}', '{33}', '{34}', '{35}', '{36}', '{37}', '{38}', '{39}', '{40}', '{41}', '{42}', '{43}', '{44}', '{45}', '{46}', '{47}', '{48}', '{49}', {50}, '{51}', '{52}', '{53}' )", In20270);
        //                        Vit.UpdateDB(sql);
        //                    }
        //                    else
        //                    {
        //                        sql = string.Format(@"UPDATE OSI20270 SET Vendor_Order = '{0}', Part_Number = '{1}', ITEMNMBR = '{2}', CSTPONBR = '{3}', Ship_Date = '{4}', Supplier = '{5}', Mill_Heat_Num = '{6}', Cust_Heat_Num = '{7}', Number_Of_Bundles = {8}, Number_Of_Bars = {9}, Expected_Weight = {10}, UOFM = '{11}' WHERE Bundle_Serial_Num = '{12}' AND INVCNMBR = '{13}'", new object[] { vend, part, part, pon, shpdt, supl, htnum, custHeat, numbndls, numpcs, wght, uom, serl, bol });
        //                        Vit.UpdateDB(sql);
        //                    }

        //                }
        //            }
        //        }
        //    }
        //}



        private void UpdateOSI20270()
        {
            if (HdrTable == null || HdrTable.Rows.Count == 0)
                return;

            DateTime recvDatePart = ParseRecvDate(strRcvDt);
            DateTime recvTimePart = ParseGsTime(gsTime);

            DataTable uploadTable = BuildOSI20270UploadTable(recvDatePart, recvTimePart);

            if (uploadTable.Rows.Count == 0)
                return;

            string[] pkColumns = new string[]
            {
                "Bundle_Serial_Num",
                "INVCNMBR"
            };

            using (SqlConnection sqlConn = new SqlConnection(conn))
            {
                sqlConn.Open();

                using (SqlTransaction tx = sqlConn.BeginTransaction())
                {
                    try
                    {
                        string createTempSql = @"
                            SELECT TOP 0 *
                            INTO #OSI20270_Stage
                            FROM dbo.OSI20270;";

                        using (SqlCommand cmd = new SqlCommand(createTempSql, sqlConn, tx))
                        {
                            cmd.CommandTimeout = 120;
                            cmd.ExecuteNonQuery();
                        }

                        List<string> allColumns = GetWritableColumns(uploadTable);
                        List<string> nonPkColumns = GetNonPkColumns(allColumns, pkColumns);

                        using (SqlBulkCopy bulkCopy = new SqlBulkCopy(sqlConn, SqlBulkCopyOptions.Default, tx))
                        {
                            bulkCopy.DestinationTableName = "#OSI20270_Stage";
                            bulkCopy.BatchSize = 1000;
                            bulkCopy.BulkCopyTimeout = 120;

                            foreach (string colName in allColumns)
                                bulkCopy.ColumnMappings.Add(colName, colName);

                            bulkCopy.WriteToServer(uploadTable);
                        }

                        string joinClause = BuildJoinClause(pkColumns, "t", "s");
                        string setClause = BuildSetClause(nonPkColumns, "t", "s");
                        string insertColumns = BuildColumnList(allColumns);
                        string selectColumns = BuildPrefixedColumnList(allColumns, "s");

                        if (nonPkColumns.Count > 0)
                        {
                            string updateSql = @"
                                UPDATE t
                                   SET " + setClause + @"
                                FROM dbo.OSI20270 t
                                INNER JOIN #OSI20270_Stage s
                                        ON " + joinClause + ";";

                            using (SqlCommand cmd = new SqlCommand(updateSql, sqlConn, tx))
                            {
                                cmd.CommandTimeout = 120;
                                cmd.ExecuteNonQuery();
                            }
                        }

                        string insertSql = @"
                            INSERT INTO dbo.OSI20270
                            (
                                " + insertColumns + @"
                            )
                            SELECT
                                " + selectColumns + @"
                            FROM #OSI20270_Stage s
                            WHERE NOT EXISTS
                            (
                                SELECT 1
                                FROM dbo.OSI20270 t
                                WHERE " + joinClause + @"
                            );";

                        using (SqlCommand cmd = new SqlCommand(insertSql, sqlConn, tx))
                        {
                            cmd.CommandTimeout = 120;
                            cmd.ExecuteNonQuery();
                        }

                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }


        // Buiod upload table ONCE.
        private DataTable BuildOSI20270UploadTable(DateTime recvDatePart, DateTime recvTimePart)
        {
            DataTable result = GetEmptyOSI20270Schema();
            Hashtable rowMap = new Hashtable();

            // Build a lookup for detail rows instead of repeatedly calling DtlTable.Select(...)
            Hashtable detailMap = BuildOSI20270DetailLookup();

            DateTime fillDt = DateTime.Parse("1/1/1900 12:00:00 AM");

            foreach (DataRow drHdr in HdrTable.Rows)
            {
                string vend = Vit.GetFieldValue(drHdr, "Vendor_Order");
                string bol = Vit.GetFieldValue(drHdr, "BOL_Num");
                string part = Vit.GetFieldValue(drHdr, "Cust_Part_Num");
                string pon = Vit.GetFieldValue(drHdr, "Cust_PO");
                string sdt = Vit.GetFieldValue(drHdr, "Ship_Date");
                string supl = Vit.GetFieldValue(drHdr, "Supplier");

                DateTime shpdt = fillDt;
                if (sdt != null && sdt.Length > 0)
                    shpdt = DateTime.Parse(sdt);

                shpdt = DateTime.Parse(shpdt.ToString("yyyy/MM/dd 00:00:00"));
                string shortDt = shpdt.ToShortDateString();

                if (vend.Length == 0 || bol.Length == 0 || part.Length == 0)
                    continue;

                string hdrKey = vend + "|" + bol + "|" + part;
                ArrayList matchingDetails = (ArrayList)detailMap[hdrKey];
                if (matchingDetails == null || matchingDetails.Count == 0)
                    continue;

                foreach (DataRow dtrow in matchingDetails)
                {
                    string serl = Vit.GetFieldValue(dtrow, "Bundle_Serial_Num");
                    if (serl == null || serl.Length == 0)
                        continue;

                    string htnum = Vit.GetFieldValue(dtrow, "Mill_Heat_Num");
                    string custHeat = GetCustHeatNo(htnum);

                    string nobun = Vit.GetFieldValue(dtrow, "Num_Of_Bundles");
                    string nopc = Vit.GetFieldValue(dtrow, "Num_Of_Pieces");
                    string wg = Vit.GetFieldValue(dtrow, "Weight");

                    int numbndls = 0;
                    int numpcs = 0;
                    int safetystk = 0;
                    double wght = 0;
                    string heatComp = "";
                    string mtFlag = "No";

                    if (nobun != null && nobun.Length > 0)
                        int.TryParse(nobun, out numbndls);
                    if (nopc != null && nopc.Length > 0)
                        int.TryParse(nopc, out numpcs);
                    if (wg != null && wg.Length > 0)
                        double.TryParse(wg, out wght);

                    string uom = Vit.GetFieldValue(dtrow, "UOM");

                    string pk = serl.Trim() + "|" + bol.Trim();

                    DataRow target;
                    if (!rowMap.ContainsKey(pk))
                    {
                        target = result.NewRow();

                        target["Bundle_Serial_Num"] = serl;
                        target["INVCNMBR"] = bol;
                        target["DOCNUMBR"] = "";
                        target["DOCDATE"] = fillDt;
                        target["GLPOSTDT"] = fillDt;
                        target["Vendor_Order"] = vend;
                        target["Part_Number"] = part;
                        target["ITEMNMBR"] = part;
                        target["CSTPONBR"] = pon;
                        target["Ship_Date"] = shpdt;
                        target["Supplier"] = supl;
                        target["Batch_Number"] = "";
                        target["Mill_Heat_Num"] = htnum;
                        target["Cust_Heat_Num"] = custHeat;
                        target["Number_Of_Bundles"] = numbndls;
                        target["Number_Of_Bars"] = numpcs;
                        target["Expected_Weight"] = wght;
                        target["Packing_Slip"] = "";
                        target["Receipt_Number"] = "";
                        target["Received_Weight"] = wght;
                        target["UOFM"] = uom;
                        target["Receipt_Date"] = fillDt;
                        target["Received_By"] = "";
                        target["Location"] = "";
                        target["Bin"] = "";
                        target["Status"] = "";
                        target["Comments"] = "";
                        target["Carrier"] = "";
                        target["Trailer_Num"] = "";
                        target["Receiver_Num"] = "";
                        target["Steel"] = "Yes";
                        target["Steel_Type"] = "";
                        target["Grade"] = "";
                        target["Size"] = "";
                        target["Length"] = "";
                        target["Shape"] = "";
                        target["Cert_Date"] = fillDt;
                        target["MTR_Date"] = fillDt;
                        target["MTR_Number"] = "";
                        target["Tag_Number"] = "";
                        target["Lot_Number"] = "";
                        target["Invoice_Date"] = fillDt;
                        target["Due_Date"] = fillDt;
                        target["Recv_Date"] = recvDatePart;
                        target["Recv_Time"] = recvTimePart;
                        target["Mill_Test_Flag"] = mtFlag;
                        target["Cert_Flag"] = mtFlag;
                        target["Mill_Name"] = "";
                        target["Origin"] = "";
                        target["Remarks"] = "";
                        target["Safety_Stock"] = safetystk;
                        target["Planner_Code"] = "";
                        target["MPS_RevNum"] = MPS_RevNum;
                        target["Heat_Comp"] = heatComp;

                        result.Rows.Add(target);
                        rowMap.Add(pk, target);
                    }
                    else
                    {
                        // If duplicate PK appears in incoming data, let later row win
                        target = (DataRow)rowMap[pk];

                        target["Vendor_Order"] = vend;
                        target["Part_Number"] = part;
                        target["ITEMNMBR"] = part;
                        target["CSTPONBR"] = pon;
                        target["Ship_Date"] = shpdt;
                        target["Supplier"] = supl;
                        target["Mill_Heat_Num"] = htnum;
                        target["Cust_Heat_Num"] = custHeat;
                        target["Number_Of_Bundles"] = numbndls;
                        target["Number_Of_Bars"] = numpcs;
                        target["Expected_Weight"] = wght;
                        target["Received_Weight"] = wght;
                        target["UOFM"] = uom;
                        target["Recv_Date"] = recvDatePart;
                        target["Recv_Time"] = recvTimePart;
                        target["MPS_RevNum"] = MPS_RevNum;
                        target["Heat_Comp"] = heatComp;
                        target["Safety_Stock"] = safetystk;
                    }
                }
            }

            RemoveNulls(result);
            return result;
        }


        // Build Detail lookup once  (Instead of repeated DtlTable.Select(...) calls).
        private Hashtable BuildOSI20270DetailLookup()
        {
            Hashtable map = new Hashtable();

            if (DtlTable == null || DtlTable.Rows.Count == 0)
                return map;

            foreach (DataRow row in DtlTable.Rows)
            {
                string vend = Vit.GetFieldValue(row, "Vendor_Order");
                string bol = Vit.GetFieldValue(row, "BOL_Num");
                string part = Vit.GetFieldValue(row, "Cust_Part_Num");

                string key = vend + "|" + bol + "|" + part;

                ArrayList list = (ArrayList)map[key];
                if (list == null)
                {
                    list = new ArrayList();
                    map.Add(key, list);
                }

                list.Add(row);
            }

            return map;
        }


        // Get an empty OSI20270 schema
        private DataTable GetEmptyOSI20270Schema()
        {
            using (SqlConnection sqlConn = new SqlConnection(conn))
            {
                using (SqlDataAdapter da = new SqlDataAdapter("SELECT TOP 0 * FROM OSI20270", sqlConn))
                {
                    DataTable dt = new DataTable("OSI20270");
                    da.Fill(dt);
                    return dt;
                }
            }
        }

        private DateTime ParseRecvDate(string value)
        {
            DateTime dt = DateTime.ParseExact(value, RecvDateFormats, EnUs, DateTimeStyles.NoCurrentDateDefault);
            return dt.Year < 1900 ? new DateTime(1900, 1, 1) : dt;
        }

        private DateTime ParseGsTime(string value)
        {
            if (value == null || value.Length <= 3)
                return DateTime.Parse("1/1/1900 12:00:00 AM");

            DateTime dt = DateTime.ParseExact(value, GsTimeFormats, EnUs, DateTimeStyles.NoCurrentDateDefault);

            if (dt.Year < 1900)
                dt = new DateTime(1900, 1, 1, dt.Hour, dt.Minute, dt.Second);

            return dt;
        }




      //============================================================== SAM NEW 5/27/2020 to GET Cust_Heat_Num for OSI20270

        private string GetCustHeatNo(string htnum)
        {
            string custHeat = "";

            string sql = "SELECT Cust_Heat_Num FROM EDI40029 WHERE (Mill_Heat_Num = N'" + htnum + "')";
            custHeat = Vit.GetScalar(sql);
            if (custHeat == null)
            {
                Vit.UpdateDB("UPDATE EDI40029 SET Mill_Heat_Num = N'" + htnum +
                             "', Mill_Heat_Date = GETDATE() " +
                             "WHERE (Cust_Heat_Num = " +
                                  "(SELECT TOP (1) Cust_Heat_Num " +
                                  "FROM EDI40029 AS EDI40029_1 WHERE (Mill_Heat_Num IS NULL)))");
                custHeat = Vit.GetScalar(sql);
            }

            if (custHeat == null)
                custHeat = "";

            return custHeat;
        }


     // ********************(856)***************** UPDATE EDI40020 TABLE ***********************************

        private void UpdateEDI40020()
        {
            if (HdrTable != null && HdrTable.Rows.Count > 0)
            {
                DataTable dt = new DataTable();
                SqlDataAdapter daHdr = new SqlDataAdapter("select * from EDI40020", conn);
                cmdBuilder = new SqlCommandBuilder(daHdr);
                daHdr.Fill(dt);

                foreach (DataRow drHdr in HdrTable.Rows)
                {
                    string vend = Vit.GetFieldValue(drHdr, "Vendor_Order");
                    string bol  = Vit.GetFieldValue(drHdr, "BOL_Num");
                    string part = Vit.GetFieldValue(drHdr, "Cust_Part_Num");

                    if (vend.Length > 0 && bol.Length > 0 && part.Length > 0)
                    {
                        string select = "Vendor_Order = '" + vend + "' AND BOL_Num = '" + bol + "' AND Cust_Part_Num = '" + part + "'";
                        SetFields(drHdr, dt, select, 3);
                    }
                }
                UpdateData(daHdr, dt);
            }
        }


     // *********************(856)**************** UPDATE EDI40025 TABLE **********************************

        private void UpdateEDI40025()
        {
            if (DtlTable != null && DtlTable.Rows.Count > 0)
            {
                DataTable dt = new DataTable();
                SqlDataAdapter daDtl = new SqlDataAdapter("select * from EDI40025", conn);
                cmdBuilder = new SqlCommandBuilder(daDtl);
                daDtl.Fill(dt);

                foreach (DataRow drDtl in DtlTable.Rows)
                {
                    string vend = Vit.GetFieldValue(drDtl, "Vendor_Order");
                    string bol = Vit.GetFieldValue(drDtl, "BOL_Num");
                    string part = Vit.GetFieldValue(drDtl, "Cust_Part_Num");
                    string serl = Vit.GetFieldValue(drDtl, "Bundle_Serial_Num");

                    if (vend.Length > 0 && bol.Length > 0 && part.Length > 0 && serl.Length > 0)
                    {
                        string select = "Vendor_Order = '" + vend + "' AND BOL_Num = '" + bol + "' AND Cust_Part_Num = '" + part + "' AND Bundle_Serial_Num = '" + serl + "'";
                        SetFields(drDtl, dt, select, 4);
                    }
                }
                UpdateData(daDtl, dt);
            }
        }



      //======================================================================================================

        private void SetFields(DataRow fromDr, DataTable dt, string select, int startIndex)
        {
            DataRow[] rows = dt.Select(select);
            DataRow dr = dt.NewRow();
            if (rows.Length == 0)
            {
                startIndex = 0;
                dt.Rows.Add(dr);
            }
            else
                dr = rows[0];

            for (int j = startIndex; j < dt.Columns.Count; j++)
            {
                if (Vit.GetFieldValue(fromDr, j).Length > 0 ||
                    dt.Columns[j].ColumnName != "Print_In_856" ||
                    dt.Columns[j].ColumnName != "Print_Steel_Rcv")
                {
                    if (dt.Columns[j].DataType.Equals(typeof(string)))
                    {
                        if (TabSelection.ToUpper() == "YES" && transType == "856" && (dt.Columns[j].ColumnName == "Print_In_856" || dt.Columns[j].ColumnName == "Print_Steel_Rcv"))
                        {
                            dr[j] = "N";
                        }
                        else
                        {
                            dr[j] = Vit.GetFieldValue(fromDr, j);
                        }
                    }
                    else
                    {
                        if (TabSelection.ToUpper() == "YES" && transType == "856" && (dt.Columns[j].ColumnName == "Print_In_856" || dt.Columns[j].ColumnName == "Print_Steel_Rcv"))
                        {
                            dr[j] = "N";
                        }
                        else
                        {
                            dr[j] = fromDr[j];
                        }
                    }
                }
            }
        }

        private void UpdateData(SqlDataAdapter da, DataTable dt)
        {
            try
            {                
                da.Update(dt);
            }
            catch (Exception e)
            {
                string m = e.Message;
            }
        }
                

        private void UpdateHeatNum(string heat)
        {
            string sql = "SELECT Cust_Heat_Num FROM EDI40029 WHERE (Mill_Heat_Num = N'" + heat + "')";
            string custHeat = Vit.GetScalar(sql);
            if (custHeat == null)
            {
                Vit.UpdateDB("UPDATE EDI40029 SET Mill_Heat_Num = N'" + heat +
                             "', Mill_Heat_Date = GETDATE() " +
                             "WHERE (Cust_Heat_Num = " +
                                  "(SELECT TOP (1) Cust_Heat_Num " +
                                  "FROM EDI40029 AS EDI40029_1 WHERE (Mill_Heat_Num IS NULL)))");
                custHeat = Vit.GetScalar(sql);
            }
            string part = Vit.GetFieldValue(LastHdrRow, "Cust_Part_Num");
            if (custHeat != null && part.Length > 0)
            {
                string exist = Vit.GetScalar("SELECT Cust_Part_Num FROM EDI40027 WHERE Cust_Part_Num = '" + part + "' AND Mill_Heat_Num = '" + heat + "'");
                if (exist == null)
                {
                    string insertSql = string.Format("INSERT INTO EDI40027 VALUES ('{0}', '{1}', '{2}',  CONVERT(VARCHAR, GETDATE(), 101))", part, heat, custHeat);
                    Vit.UpdateDB(insertSql);
                }
            }
        }


      //==================================================================================================================                    

        private string GetElementCodeDesc(string seg, string elemNum, string subElemNum, string elemCode)
        {
            elemCode = FormatString(elemCode);
            string elemDesc = null, SQL = null, SQLtype = null;
            if (elemCode != null && elemCode.Trim().Length > 0)
            {
                if (subElemNum == null || subElemNum.Trim().Length == 0)
                {
                    SQL = @"SELECT EDI00150.Elem_Code_Desc "
                        + @"FROM EDI00140 INNER JOIN "
                        + @"EDI00155 ON EDI00140.Elem_Id = EDI00155.Elem_Id INNER JOIN "
                        + @"EDI00150 ON EDI00155.Elem_Id = EDI00150.Elem_Id "
                        + @" WHERE (EDI00140.Version_No = '" + DictionaryVersion
                        + @"') AND (EDI00140.Seg_Id = '" + seg
                        + @"') AND (EDI00140.Elem_Num = '" + elemNum
                        + @"') AND (EDI00150.Elem_Code = '" + elemCode
                        + @"') AND (EDI00155.Elem_Type = 'ID')";

                    SQLtype = @"SELECT EDI00155.Elem_Type "
                        + @"FROM EDI00140 INNER JOIN "
                        + @"EDI00155 ON EDI00140.Elem_Id = EDI00155.Elem_Id "
                        + @"WHERE (EDI00140.Version_No = '" + DictionaryVersion
                        + @"') AND (EDI00140.Seg_Id = '" + seg
                        + @"') AND (EDI00140.Elem_Num = '" + elemNum
                        + @"')";
                }
                else
                {
                    SQL = @"SELECT EDI00150.Elem_Code_Desc "
                        + @"FROM EDI00140 INNER JOIN "
                        + @"EDI00155 ON EDI00140.Elem_Id = EDI00155.Elem_Id INNER JOIN "
                        + @"EDI00141 ON EDI00155.Elem_Id = EDI00141.Comp_Id INNER JOIN "
                        + @"EDI00155 EDI00155_1 ON EDI00141.Sub_Elem_Id = EDI00155_1.Elem_Id INNER JOIN "
                        + @"EDI00150 ON EDI00155_1.Elem_Id = dbo.EDI00150.Elem_Id "
                        + @"WHERE (EDI00140.Version_No = '" + DictionaryVersion
                        + @"') AND (EDI00140.Seg_Id = '" + seg
                        + @"') AND (EDI00140.Elem_Num = '" + elemNum
                        + @"') AND (EDI00141.Sub_Elem_No = '" + subElemNum
                        + @"') AND (EDI00150.Elem_Code = '" + elemCode
                        + @"') AND (EDI00155_1.Elem_Type = 'ID')";

                    SQLtype = @"SELECT EDI00155_1.Elem_Type "
                        + @"FROM EDI00140 INNER JOIN "
                        + @"EDI00155 ON EDI00140.Elem_Id = EDI00155.Elem_Id INNER JOIN "
                        + @"EDI00141 ON EDI00155.Elem_Id = EDI00141.Comp_Id INNER JOIN "
                        + @"EDI00155 EDI00155_1 ON EDI00141.Sub_Elem_Id = EDI00155_1.Elem_Id "
                        + @"WHERE (EDI00140.Version_No = '" + DictionaryVersion
                        + @"') AND (EDI00140.Seg_Id = '" + seg
                        + @"') AND (EDI00140.Elem_Num = '" + elemNum
                        + @"') AND (EDI00141.Sub_Elem_No = '" + subElemNum
                        + @"')";
                }

                string type = Vit.GetScalar(SQLtype);
                if (type != null && type.Trim() == "ID")
                {
                    string desc = Vit.GetScalar(SQL);
                    if (desc != null)
                        elemDesc = desc;
                }
            }
            return elemDesc;
        }

        private string FormatString(string val)
        {
            if (val.IndexOf("'") >= 0)
            {
                val = val.Replace("''", "^");
                val = val.Replace("'", "^");
                val = val.Replace("^", "''");
            }
            return val;
        }

        private string GetDictVersion()
        {
            string SQL = string.Empty;

            if (TsType == "UNB")
                SQL = @"SELECT Version_No FROM EDI40001 ";

            if (TsType == "ISA")
                SQL = @"SELECT Version_No FROM EDI40000 ";

            if (SQL.Length > 0)
            {
                SQL = SQL + @"WHERE (Tp_Id = '" + TpId
                    + @"') AND (Trans_Set_Id = '" + transType
                    + @"')";
                return Vit.GetScalar(SQL);
            }
            else
                return "";
        }
    }
}
