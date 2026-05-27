using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Xml;
using System.Text;
using System.Text.RegularExpressions;
using System.Collections;
using System.Globalization;
using System.Web.UI;
using FrontOffice.Components;
using FrontOffice.Edi.Components;

namespace FrontOffice.Edi.Reports
{
    public class InboundHistConvert
    {
        private static int _errorCount = 0;
        private static string _logFilePath = string.Empty;
        private static string _applPath = string.Empty;

        private static KeyValues key = null;
        private static DataTable map = null;

        private static ArrayList Segments = null;

        private static XmlTextWriter myXmlTextWriter = null;
        private static ArrayList xmlWriterArray = null;

        private static FileStream fsLog = null;
        private static StreamWriter wLog = null;

        private static bool flag = false;
        private static bool flagsub = false;

        private static string _tp = string.Empty;                   // SAM 8/19/2019
        private static string lstSeg = "";              // SAM 08/10/2023 For HYUNDAI 820 


//******************************** EDI CONVERT ********************************


        #region EDI Convert
        public static void EDIConvert(ArrayList fileId, string applicationPath)
        {
            DateTime now = DateTime.Now;
            string tp = "";                             // sam 12/17/13

            xmlWriterArray = new ArrayList();
            foreach (string fid in fileId)
            {
                string sql = "SELECT Tp_Id FROM EDI10000 WHERE File_Id = " + fid;           // SAM NEW 8/19/2019
                _tp = Vit.GetScalar(sql);                                                   // SAM NEW 8/19/2019

                sql = "SELECT * FROM EDI10000 WHERE File_Id = " + fid;
                CreateFileFromImage file = new CreateFileFromImage(sql, "File_Name", "File_Size", "File_Data", applicationPath);

                _errorCount = 0;
                _logFilePath = file.Path + ".txt";
                _applPath = applicationPath;

                if (file.Path != null)
                {
                    if (File.Exists(_logFilePath))
                        File.Delete(_logFilePath);

                    InboundEdiPreConvert iepc = new InboundEdiPreConvert(file.Path);
                    iepc.Process();

                    DataRow dr    = Vit.GetDataRecords(sql).Rows[0];
                    tp            = Vit.GetFieldValue(dr, "Tp_Id");
                    string update = Vit.GetFieldValue(dr, "Update_Flag");
                    object dt     = dr["Rec_Date"];

                    // Key Values
                    key = new KeyValues();
                    key.Tp = tp;
                    key.RecDate = (!Convert.IsDBNull(dt)) ? Convert.ToDateTime(dt) : now;
                    key.TsType = iepc.TsType;

                    fsLog = new FileStream(_logFilePath, FileMode.Create, FileAccess.ReadWrite);
                    wLog = new StreamWriter(fsLog);

                    FileConvert(iepc.Segments);

                    wLog.Flush();
                    wLog.Close();

                    UpdateLogData(int.Parse(fid));
                                  
                    //Update EDI40040 & EDI40050 for 862 Trans Set
                    //InShipTo862 ist862 = new InShipTo862(key.Tp, iepc.Segments);

                    if (File.Exists(file.Path))
                        File.Delete(file.Path);
                }
            }

            // sam 12/17/13 moved here so to clear out all old files per tp and write new ones
            Vit.UpdateDB(string.Format("DELETE FROM EDI10003 WHERE Tp_Id = '{0}' ", tp));

            UpdateXmlData();
        }

//------------------------------------------- CONVERT -----------------------------------------------

        public static void FileConvert(ArrayList segments)
        {
            // save processed segments
            Segments = new ArrayList();

            string logStart = string.Format("EDI Convert Started at {0} {1} ", DateTime.Now.ToLongTimeString(), DateTime.Now.ToLongDateString());
            WriteLog(logStart, true, false, false);
            try
            {
                foreach (Segment seg in segments)
                    if (seg.SegmentName != "UNA:")            // Skip first seg. for HBPO 
                        SegmentConvert(seg);                  // PROCESS EACH SEGMENT....
            }
            catch (Exception e)
            {
                WriteError("EDIConvert", e.ToString());
            }
            string logEnd = string.Format("EDI Convert Finished at {0} {1} ", DateTime.Now.ToLongTimeString(), DateTime.Now.ToLongDateString());
            WriteLog(logEnd, false, true, false);
        }



//--------------------------------------- UPDATE LOG FILE -------------------------------------------------


        private static void UpdateLogData(int fileId)
        {
            try
            {
                fsLog = File.Open(_logFilePath, FileMode.Open);
                int logSize = (int)fsLog.Length;
                if (logSize != 0)
                {
                    byte[] logData = new byte[logSize];
                    fsLog.Seek(0, SeekOrigin.Begin);
                    fsLog.Read(logData, 0, logSize);

                    SqlCommand command = new SqlCommand("UPDATE EDI10000 SET Log_Errors = @Log_Errors, Log_Data = @Log_Data, Log_Size = @Log_Size, Log_Date = @Log_Date, Update_Flag = @Update_Flag" +
                        " WHERE File_Id = @File_Id");
                    command.CommandType = CommandType.Text;
                    command.CommandTimeout = 30;
                    command.Parameters.Add("@File_Id", SqlDbType.Int, 4, "File_Id");
                    command.Parameters.Add("@Log_Errors", SqlDbType.Real, 4, "Log_Errors");
                    command.Parameters.Add("@Log_Data", SqlDbType.Image, 2147483647, "Log_Data");
                    command.Parameters.Add("@Log_Size", SqlDbType.Real, 4, "Log_Size");
                    command.Parameters.Add("@Log_Date", SqlDbType.DateTime, 8, "Log_Date");
                    command.Parameters.Add("@Update_Flag", SqlDbType.NChar, 3, "Update_Flag");

                    command.Parameters["@File_Id"].Value = fileId;
                    command.Parameters["@Log_Errors"].Value = _errorCount;
                    command.Parameters["@Log_Data"].Value = logData;
                    command.Parameters["@Log_Size"].Value = logSize;
                    command.Parameters["@Log_Date"].Value = DateTime.Now;
                    command.Parameters["@Update_Flag"].Value = (_errorCount > 0) ? "No" : "Yes";
                    Vit.UpdateDB(command);
                }
            }
            finally
            {
                fsLog.Close();
                if (File.Exists(_logFilePath))
                    File.Delete(_logFilePath);
            }
        }


//-----------------------------------------------------------------------------

        private static void UpdateXmlData()
        {
            foreach (XmlTextWriter xmlWriter in xmlWriterArray)
            {
                if ((FileStream)xmlWriter.BaseStream == null)
                    continue;

                string path = ((FileStream)xmlWriter.BaseStream).Name;
                try
                {
                    xmlWriter.WriteEndDocument();
                    xmlWriter.Flush();
                }
                finally
                {
                    if (xmlWriter != null)
                        xmlWriter.Close();

                    XmlAddTables.GroupXml(path);
                    UpdateXmlDataFile(path);
                    UpdateIntegratedXmlDataFile(path);

                    if (File.Exists(path))
                        File.Delete(path);
                }
            }
        }

//-----------------------------------------------------------------------------

        private static void UpdateIntegratedXmlDataFile(string path)
        {
            string[] split = path.Split(new char[] { '\\', '/' });
            if (split.Length > 0)
            {
                string fileName = split[split.Length - 1];
                string integPath = _applPath + @"\Integrated\Out\" + fileName;
                File.Copy(path, integPath, true);

                //string updateOsi = System.Configuration.ConfigurationSettings.AppSettings["Integrated"];
                //if (updateOsi == "Y")
                //{
                //    AMI.OSI.XmlOsi xmlOsi = new AMI.OSI.XmlOsi(integPath);
                //    xmlOsi.Update();		// UPDATE OSI TABLES OSI20000...	
                //}
                
            }
        }


//-----------------------------------------------------------------------------


        private static void UpdateXmlDataFile(string path)
        {
            string[] split = path.Split(new char[] { '\\', '/', '.', '_' });
            if (split.Length > 2)
            {
                string tp = split[split.Length - 3];
                string ts = split[split.Length - 2];
                
                // Sam - 3/14/2013 created new file (EDI10003) for History processing and remmed line below
                //       and replaced with other line to delete all Trans Sets per T.P. so we can clear 
                //       out all Trans Sets whenever they convert an old release from history.

                //  Vit.UpdateDB(string.Format("DELETE FROM EDI10003 WHERE Tp_Id = '{0}' AND Trans_Set_Id = '{1}'", tp, ts));
                

                    // sam 12/17/13 remmed line below
                //  Vit.UpdateDB(string.Format("DELETE FROM EDI10003 WHERE Tp_Id = '{0}' ", tp));

                FileStream fs = null;
                try
                {
                    fs = File.Open(path, FileMode.Open);
                    int xmlSize = (int)fs.Length;
                    if (xmlSize != 0)
                    {
                        byte[] xmlData = new byte[xmlSize];
                        fs.Read(xmlData, 0, xmlSize);

                        SqlCommand command = new SqlCommand("INSERT INTO EDI10003 (Tp_Id, Trans_Set_Id, File_Name, File_Size, File_Data) VALUES (@Tp_Id, @Trans_Set_Id, @File_Name, @File_Size, @File_Data)");

                        command.CommandType = CommandType.Text;
                        command.CommandTimeout = 30;
                        command.Parameters.Add("@Tp_Id", SqlDbType.Char, 10, "Tp_Id");
                        command.Parameters.Add("@Trans_Set_Id", SqlDbType.Char, 4, "Trans_Set_Id");
                        command.Parameters.Add("@File_Name", SqlDbType.NVarChar, 255, "File_Name");
                        command.Parameters.Add("@File_Size", SqlDbType.Real, 4, "File_Size");
                        command.Parameters.Add("@File_Data", SqlDbType.Image, 2147483647, "File_Data");

                        command.Parameters["@Tp_Id"].Value = tp;
                        command.Parameters["@Trans_Set_Id"].Value = ts;
                        command.Parameters["@File_Name"].Value = tp + "_" + ts;
                        command.Parameters["@File_Size"].Value = xmlSize;
                        command.Parameters["@File_Data"].Value = xmlData;

                        Vit.UpdateDB(command);
                    }
                }
                finally
                {
                    fs.Close();
                }
            }
        }


//----------------------------- MAIN PROCESSING  ----------------------------------


        private static void SegmentConvert(Segment s)
        {

            CheckStartEndTag(s.SegmentName);
            StartNewSegment(s.SegmentName);

            for (int i = 0; i < s.Elements.Length; i++)
            {
                if (IsHeader(key.Segment))
                    SetKeys(i + 1, s.Elements[i]);
                else
                {
                    key.AddElement(s.Elements[i]);
                    ProcessElements(i + 1, s.Elements[i].TrimEnd());
                }
            }
        }


//-----------------------------------------------------------------------------

        private static void CheckStartEndTag(string val)
        {
            StTag();

            if ("810,997,DLFR,DLJT".IndexOf(key.TransSet) >= 0)
                EndDetail(val);

            if ("830,862,864".IndexOf(key.TransSet) >= 0)
                StartEndOneLineDetail(val);

            StartEndDetail(val);
            SeTag(val);
        }



//********************************************************************


        private static void StTag()
        {
            if ((key.Segment == "ST" && key.TsType == "X12") ||
                (key.Segment == "UNH" && key.TsType == "EDIFACT"))
            {
                map = GetMapFile();                                  // GET THE MAP FILE
                key.DictionaryVersion = GetDictVersion();
                myXmlTextWriter = GetXmlTextWriter();
                myXmlTextWriter.WriteStartElement(key.Segment);
                WriteHeader();
            }
        }


        private static void SeTag(string val)
        {
            if ((val == "SE" && key.TsType == "X12") ||
                (val == "UNT" && key.TsType == "EDIFACT"))
                StartEndTag("dtl", false, val);
        }



        private static void StartEndDetail(string val)
        {
            if ((val == "IT1" && key.TransSet == "810") ||
                //(val == "ADX" && key.TransSet == "820") ||        // SAM 08/10/2023 REMMED AND CHANGED BELOW
                //(val == "RMR" && key.TransSet == "820") ||
                (val == "OTI" && key.TransSet == "824") ||
                (val == "LIN" && key.TransSet == "830") ||
                (val == "PO1" && key.TransSet == "850") ||
                (val == "TD5" && key.TransSet == "853") ||
                (val == "LIN" && key.TransSet == "856") ||
                (val == "POC" && key.TransSet == "860") ||
                (val == "RCD" && key.TransSet == "861") ||
                (val == "LIN" && key.TransSet == "862") ||
                (val == "MIT" && key.TransSet == "864") ||
                (val == "AK2" && key.TransSet == "997") ||
                (val == "LIN" && key.TransSet == "DLFR") ||

                (val == "SEQ" && key.TransSet == "DLJT") ||
                (val == "LIN" && key.TransSet == "DLJT" && _tp == "FAURECIA") ||
                                
                (val == "CPS" && key.TransSet == "DSAD") ||
                (val == "FTX" && key.TransSet == "GNRL"))
                StartEndTag("dtl", true, val);


            // SAM 08/10/2023 CHANGES TO PRINT ALL "IT1" Lines after each RMR. Was not printing the IT1 segments before this.
            if ((val == "ADX" && key.TransSet == "820"))
            {
                lstSeg = "ADX";
                StartEndTag("dtl", true, val);
            }

            if ((val == "RMR" && key.TransSet == "820"))
            {
                lstSeg = "RMR";
                StartEndTag("dtl", true, val);
            }

            if ((val == "IT1" && key.TransSet == "820"))
            {
                if (lstSeg == "RMR")
                {
                    val = "RMR_1";
                    StartEndTag("sub", true, val);
                }

                if (lstSeg == "ADX")
                {
                    val = "ADX_1";
                    StartEndTag("sub", true, val);
                }
            }

            // SAM END OF MODS..................................................................................................


            if ((val == "TED" && key.TransSet == "824") ||
                (val == "SCC" && key.TransSet == "DLFR") ||
                (val == "QTY" && key.TransSet == "DLJT"))       // SAM 3/5/12 was "LIN" changed to "QTY"
                StartEndTag("sub", true, val);
        }


//******************************************************************************************


        private static void EndDetail(string val)
        {
            if ((val == "TDS" && key.TransSet == "810") ||
               (val == "AK9" && key.TransSet == "997"))
                EndTag("dtl", false);

            if ((val == "PAC" && key.TransSet == "DLFR"))// ||
                //(val == "UNT" && key.TransSet == "DLJT"))
                EndTag("sub", false);
        }


        private static void StartEndOneLineDetail(string val)
        {
            if (val == "SDQ")         // SAM 6/8/2010 - added for Navistar/International Truck so that
                val = "FST";          // the SDQ segment will print under its corresponding FST seg.
                                      // Changing the Segment value to FST if it is SDQ so it can write
                                      // it as a subdtl of the FST segment on the XML file.


            if ((key.Segment == "FST" && key.TransSet == "830") ||
                (key.Segment == "FST" && key.TransSet == "862") ||
                (key.Segment == "MSG" && key.TransSet == "864") ||
                (key.Segment == "SDQ" && key.TransSet == "830"))        // SAM 6/8/2010 added SDQ line
                myXmlTextWriter.WriteEndElement();

            if ((val == "FST" && key.TransSet == "830") ||
                (val == "FST" && key.TransSet == "862") ||
                (val == "MSG" && key.TransSet == "864"))
                myXmlTextWriter.WriteStartElement(val);
        }


//************************************************************************************************

        private static void StartEndTag(string qlf, bool setFlag, string val)
        {
            EndTag(qlf, setFlag);

            if ((qlf == "dtl" && flag) || (qlf == "sub" && flagsub))
                myXmlTextWriter.WriteStartElement(val);
            else
                myXmlTextWriter.WriteEndElement();
        }


        private static void EndTag(string qlf, bool setFlag)
        {
            if ((qlf == "dtl" && flag) || (qlf == "sub" && flagsub))
            {
                if (qlf == "dtl" && flagsub)
                {
                    flagsub = false;
                    myXmlTextWriter.WriteEndElement();
                }
                myXmlTextWriter.WriteEndElement();
            }

            if (qlf == "dtl")
                flag = setFlag;
            else
                flagsub = setFlag;
        }


//--------------------------------------------------------------------------------------------------

        private static bool IsHeader(string seg)
        {
            if (key.TsType == "EDIFACT")
            {
                if (key.Segment.Equals("UNA") || key.Segment.Equals("UNB") || key.Segment.Equals("UNH"))
                    return true;
            }
            if (key.TsType == "X12")
            {
                if (key.Segment.Equals("GS") || key.Segment.Equals("ST") || key.Segment.Equals("ISA"))
                    return true;
            }
            return false;
        }


        private static void SetKeys(int count, string elem)
        {
            if (key.Segment.Equals("ISA"))
            {
                switch (count)
                {
                    case 6:
                        key.SendId = elem;   // sender id
                        break;
                }
            }
            if (key.Segment.Equals("GS"))
            {
                switch (count)
                {
                    //case 2:
                    //	key.SendId    = elem;   // sender id
                    //	break;
                    case 3:
                        key.RecvId = elem;   // receiver id
                        break;
                    case 4:
                        key.TransDate = elem;   // transmission date
                        break;
                    case 5:
                        key.TransTime = elem;   // transmission time
                        break;
                    case 8:
                        key.Version = elem;   // version
                        break;
                }
            }
            if (key.Segment.Equals("ST"))
            {
                switch (count)
                {
                    case 1:
                        key.TransSet = elem;   // transaction set
                        break;
                    case 2:
                        key.ControlNo = elem;   // control no
                        break;
                }
            }


            string[] subElem = elem.Split(new char[] { ':' });

            if (key.Segment.Equals("UNA"))
            {
                switch (count)
                {
                    case 2:
                        key.SendId = subElem[0];   // sender id
                        break;
                    case 3:
                        key.RecvId = subElem[0];   // receiver id
                        break;
                    case 4:
                        key.TransDate = subElem[0];   // transmission date
                        key.TransTime = subElem[1];
                        break;
                }
            }

            if (key.Segment.Equals("UNB"))
            {
                switch (count)
                {
                    case 2:
                        key.SendId = subElem[0];   // sender id
                        break;
                    case 3:
                        key.RecvId = subElem[0];   // receiver id
                        break;
                    case 4:
                        key.TransDate = subElem[0];   // transmission date
                        key.TransTime = subElem[1];
                        break;
                }
            }
            if (key.Segment.Equals("UNH"))
            {
                switch (count)
                {
                    case 1:
                        key.ControlNo = subElem[0];   // control ref
                        break;
                    case 2:
                        key.TransSet = GetTransSetCode(subElem[0]); // transaction set
                        key.Version = subElem[1];					 // Msg Vers No
                        key.ReleaseNo = subElem[2];					 // Msg Rlse No
                        break;
                    case 3:
                        key.SchedType = subElem[0];
                        break;
                }
            }
        }


//-----------------------------------------------------------------------------------------------------------------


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


    //====================== SAM NEW MODS 8/21/2024 ===================================================

        private static void ProcessElements(int pos, string updateVal)
        {
           // string[] subElem = updateVal.Split(new Char[] { ':' });

            //-------------------------------------------------------

            string[] subElem;

            if (key.Segment == "LOC" && updateVal != null && updateVal.Contains("?:"))          // SAM 8/21/24 NEW to remove "?" and keep ":" in the data if send in LOC+159
            {
                string elemVal = "";                                                            // SAM ...example data LOC+159+1M-7?:12 in this case GM wants to keep the ":" in the data
                //        and not intend it as a sub-element delimiter so they put a "?" preceding it.
                string[] splt = updateVal.Split(new Char[] { '?' });      // split by ? char
                if (splt != null && splt.Length > 1)
                {
                    for (int x = 0; x < splt.Length; x++)                 // append data back together without the "?"
                        elemVal += splt[x];
                }

                updateVal = elemVal;
                subElem = elemVal.Split(new Char[] { '?' });
            }
            else
                subElem = updateVal.Split(new Char[] { ':' });            // SAM END OF MOD..........

            //------------------------------------------------------




            if (key.TsType == "EDIFACT" && subElem.Length > 1)
            {
                //special case
                if (key.TransSet == "GNRL" && key.Segment == "FTX")
                {
                    updateVal = updateVal.Replace("?:", "^");
                    subElem = updateVal.Split(new Char[] { ':' });

                    for (int i = 0; i < subElem.Length; i++)
                    {
                        subElem[i] = subElem[i].Replace("^", ":");
                        if (subElem[i] == ".")
                            subElem[i] = "";
                    }
                }

                for (int i = 0; i < subElem.Length; i++)
                {
                    int subPos = i + 1;
                    MapProcessing(pos, subPos.ToString().Trim(), subElem[i]);
                }
            }
            else
            {
                bool update = MapProcessing(pos, "", updateVal);
                if (!update && key.TsType != "X12")
                    MapProcessing(pos, "1", updateVal);
            }
        }

    //=====================================================================================================

        private static bool MapProcessing(int pos, string subPos, string updateVal)
        {
            DataRow[] rowsCheck = ReadMapFile(ToCodeString(pos), subPos);
            if (rowsCheck.Length == 0)
                return false;

            if (updateVal != null)
                updateVal = RemoveHexFromData(updateVal);       // sam 12/21/2011 new to remove hex(27)

            string ecode = "";
            string ecodeDesc = GetElementCodeDesc(ToCodeString(pos), subPos, updateVal);
            if (ecodeDesc != null)
                ecode = updateVal.TrimEnd();

            DataRow[] rows = ReadMapFile(ToCodeString(pos), subPos, ecode);     // read map file with: Elem_Num / Sub_Elem / Elem_Code
            foreach (DataRow row in rows)
            {
                string cname = Vit.GetFieldValue(row, "Column_Name");
                string cnameDesc = Vit.GetFieldValue(row, "Column_Name_Desc");
                string cnameRef = Vit.GetFieldValue(row, "Column_Name_Ref");
                string enumRef = Vit.GetFieldValue(row, "Elem_Num_Ref");
                string snumRef = Vit.GetFieldValue(row, "Sub_Elem_No_Ref");
                string qlf = Vit.GetFieldValue(row, "Add_Qlf");

                if (cname.Length > 0)
                    UpdateProcessing(cname, updateVal, qlf);

                if (enumRef.Length > 0)
                {
                    int numRef = int.Parse(enumRef);
                    if (cnameRef.Length == 0 && pos >= numRef)
                        UpdateRefType(pos, subPos, updateVal, enumRef, snumRef);

                    if (cnameRef.Length > 0 && pos > numRef)
                    {
                        string val = (snumRef.Length == 0) ? key.GetElement(numRef, -1) : key.GetElement(numRef, int.Parse(snumRef));
                        UpdateRefType(numRef, snumRef, val, ToCodeString(pos), subPos);
                    }
                }

                if (cnameDesc.Length > 0)
                    UpdateProcessing(cnameDesc, ecodeDesc, qlf);
            }
            return (rows.Length > 0) ? true : false;
        }



        private static void UpdateRefType(int pos, string subPos, string updateVal, string numRef, string subRef)
        {
            DataRow[] rows = null;
            if (subRef.Length == 0)
                rows = GetRefRows(Int32.Parse(numRef), -1);
            else
                rows = GetRefRows(Int32.Parse(numRef), Int32.Parse(subRef));

            if (rows != null)
            {
                foreach (DataRow row in rows)
                {
                    string ecode = Vit.GetFieldValue(row, "Elem_Code");
                    string cname = Vit.GetFieldValue(row, "Column_Name_Ref");
                    string eref = Vit.GetFieldValue(row, "Elem_Num_Ref");
                    int num = (eref.Length > 0) ? Int32.Parse(eref) : -1;
                    string sub = Vit.GetFieldValue(row, "Sub_Elem_No_Ref");
                    string qlf = Vit.GetFieldValue(row, "Add_Qlf");

                    if (pos == num && subPos == sub)
                        UpdateProcessing(cname, updateVal, qlf);
                }
            }
            else
            {
                string posDesc = string.Format("Line: {0} Version: {1} Segment: {2} Pos: {3} SubPos: {4} ", new object[] { Segments.Count, key.DictionaryVersion, key.Segment, pos, subPos });
                WriteError(posDesc, string.Format("Can't Find Reference Element {0} And Sub Element {1}", numRef, subRef));
            }
        }


//============================ Special Cases - get previous row values ========================


        private static bool SpecialCase(string seg, string qlf)
        {
            bool update = true;
            if (qlf != null && qlf.Length > 0 && Segments.Count > 0)
            {
                string prev = GetPrevRowVal(FindOffset(seg), 1, -1, seg);

                if (prev != null)
                    prev = RemoveHexFromData(prev);             // sam 12/21/2011 new to remove hex(27)

                if ((prev == null && qlf != "NA") || (prev != null && prev != qlf))
                    update = false;
            }
            return update;
        }

        private static bool SpecialCaseQTY(string seg, string qlf)
        {
            bool update = true;
            if (qlf != null && qlf.Length > 0 && Segments.Count > 0)
            {
                string prev = GetPrevRowVal(FindOffset(seg), 1, 0, seg);
                if (prev != null)
                {
                    prev = RemoveHexFromData(prev);             // sam 12/21/2011 new to remove hex(27) 

                    if (prev == "4" || prev == "1")                 // previous SCC qualifier
                    {
                        string prevScc = GetPrevRowVal(FindOffset("SCC"), 1, -1, "SCC");
                        if (prevScc != null)
                        {
                            prevScc = RemoveHexFromData(prevScc);       // sam 12/21/2011 new to remove hex(27)

                            if (prevScc != qlf)
                                update = false;
                        }
                        else if (qlf != "NA")
                            update = false;
                    }
                    else if (prev != qlf)
                        update = false;
                }
                else if (qlf != "NA")
                    update = false;
            }
            return update;
        }

        private static bool SpecialCaseDTM(string seg, string qlf)
        {
            bool update = true;
            if (qlf != null && qlf.Length > 0 && Segments.Count > 0)
            {
                string prev = GetPrevRowVal(FindOffset(seg), 1, 0, seg);

                if (prev != null)
                {
                    prev = RemoveHexFromData(prev);             // sam 12/21/2011 new to remove hex(27)

                    if (prev == "3" || prev == "79")                  // previous QTY qualifier
                    {
                        string prevScc = GetPrevRowVal(FindOffset("SCC"), 1, -1, "SCC");
                        if (prevScc != null)
                        {
                            prevScc = RemoveHexFromData(prevScc);       // sam 12/21/2011 new to remove hex(27)
                            if (prevScc != qlf)
                                update = false;
                        }
                        else if (qlf != "NA")
                            update = false;
                    }
                    else if (prev != qlf)
                        update = false;
                }
                else if (qlf != "NA")
                    update = false;
            }
            return update;
        }

//====================================================================================================

        private static int FindOffset(string seg)
        {
            string[] segEnd = new String[] { "ST", "UNH", "LIN", "SCC" };
            bool search = true;

            int numSegs = Segments.Count;
            for (int i = 1; i < numSegs; i++)     // Sam 12/22/2011 changed... was (int i = 1; i < 40; i++)
            {
                if (i < Segments.Count && search)
                {
                    Segment curr_seg = ((Segment)Segments[Segments.Count - i]);
                    if (curr_seg.SegmentName.Trim().Equals(seg))
                        return i;
                    if (segEnd != null)
                    {
                        foreach (string s in segEnd)
                        {
                            if (curr_seg.SegmentName.Trim().Equals(s))
                            {
                                search = false;
                                break;
                            }
                        }
                    }
                }
            }
            return -1;
        }



        private static string GetPrevRowVal(int offset, int pos, int subpos, string expSeg)
        {
            string prevVal = null;
            if (offset > 0 && offset < Segments.Count && pos > 0)
            {
                Segment seg = ((Segment)Segments[Segments.Count - offset]);
                if (seg.SegmentName == expSeg && seg.Count > 1 && seg.Count > pos)
                {
                    string elem = seg.GetElementAt(pos);
                    string[] sub = elem.Split(new char[] { ':' });
                    if (subpos < 0)
                        prevVal = elem;
                    else
                    {
                        if (sub.Length > subpos)
                            prevVal = sub[subpos];
                    }
                }
            }
            return prevVal;
        }



        private static DataRow[] GetRefRows(int pos, int subPos)
        {
            DataRow[] rows = null;
            string code = key.GetElement(pos, subPos).Trim();

            if (code != null)
            {
                code = RemoveHexFromData(code);          // sam 12/21/2011 new 

                if (code.Trim().Length > 0)
                {
                    string sub = (subPos == -1) ? string.Empty : subPos.ToString();
                    string desc = GetElementCodeDesc(ToCodeString(pos), sub, code);
                    if (desc != null && desc.Trim().Length > 0)
                        rows = ReadMapFile(ToCodeString(pos), sub, code);
                }
                else
                    rows = new DataRow[0];
            }
            return rows;
        }



        private static void StartNewSegment(string newSeg)
        {
            // save old segment
            if (key != null && key.Segment != null && key.Segment.Trim().Length > 0)
            {
                Segment seg = new Segment(key.Segment);
                if (key.CountElements() > 0)
                {
                    seg.AddElement("");
                    for (int i = 1; i < key.CountElements(); i++)
                        seg.AddElement(key.GetElement(i, -1));
                }
                Segments.Add(seg);
            }

            key.Segment = newSeg;
            key.ClearElements(); // key elements needed to insert empty fields for missing elem.
            key.AddElement("");
        }



        private static string ToCodeString(int i)
        {
            string s = i.ToString();
            if (s.Length == 1)
                s = "0" + s;
            return s;
        }

        private static string GetElementCodeDesc(string elemNum, string subElemNum, string elemCode)
        {
            elemCode = elemCode.Trim();             // sam added 5/25/2011 to remove hex codes from elemcode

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
                        + @" WHERE (EDI00140.Version_No = '" + key.DictionaryVersion
                        + @"') AND (EDI00140.Seg_Id = '" + key.Segment
                        + @"') AND (EDI00140.Elem_Num = '" + elemNum
                        + @"') AND (EDI00150.Elem_Code = '" + elemCode
                        + @"') AND (EDI00155.Elem_Type = 'ID')";

                    SQLtype = @"SELECT EDI00155.Elem_Type "
                        + @"FROM EDI00140 INNER JOIN "
                        + @"EDI00155 ON EDI00140.Elem_Id = EDI00155.Elem_Id "
                        + @"WHERE (EDI00140.Version_No = '" + key.DictionaryVersion
                        + @"') AND (EDI00140.Seg_Id = '" + key.Segment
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
                        + @"WHERE (EDI00140.Version_No = '" + key.DictionaryVersion
                        + @"') AND (EDI00140.Seg_Id = '" + key.Segment
                        + @"') AND (EDI00140.Elem_Num = '" + elemNum
                        + @"') AND (EDI00141.Sub_Elem_No = '" + subElemNum
                        + @"') AND (EDI00150.Elem_Code = '" + elemCode
                        + @"') AND (EDI00155_1.Elem_Type = 'ID')";

                    SQLtype = @"SELECT EDI00155_1.Elem_Type "
                        + @"FROM EDI00140 INNER JOIN "
                        + @"EDI00155 ON EDI00140.Elem_Id = EDI00155.Elem_Id INNER JOIN "
                        + @"EDI00141 ON EDI00155.Elem_Id = EDI00141.Comp_Id INNER JOIN "
                        + @"EDI00155 EDI00155_1 ON EDI00141.Sub_Elem_Id = EDI00155_1.Elem_Id "
                        + @"WHERE (EDI00140.Version_No = '" + key.DictionaryVersion
                        + @"') AND (EDI00140.Seg_Id = '" + key.Segment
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
                    else
                    {
                        string posDesc = string.Format("Line: {0} Version: {1} Segment: {2} Pos: {3} SubPos: {4} ", new object[] { Segments.Count, key.DictionaryVersion, key.Segment, elemNum, subElemNum });
                        WriteError(posDesc, "Element Code '" + elemCode + "' Missing from Data Dictionary");
                    }
                }
            }
            return elemDesc;
        }


//---------------------------------------- READ MAP FILES ----------------------------------------

        private static DataTable GetMapFile()
        {
            string SQL = string.Empty;
            string versN = string.Empty;                // SAM 6/17/2010 new to check on version_no also

            if (key.TsType == "EDIFACT")
            {
                versN = key.Version + key.ReleaseNo;    // SAM 6/17/2010

                SQL = @"SELECT Seg_Id, Elem_Num, Sub_Elem_No, Elem_Code, Seq_No, Column_Name, Column_Name_Desc, Column_Name_Ref, Elem_Num_Ref, Sub_Elem_No_Ref, Add_Qlf "
                    + @"FROM EDI40001 ";
            }

            if (key.TsType == "X12")
            {
                versN = key.Version.Substring(0, 6);    // SAM 6/17/2010

                SQL = @"SELECT Seg_Id, Elem_Num, Elem_Code, Seq_No, Column_Name, Column_Name_Desc, Column_Name_Ref, Elem_Num_Ref, Add_Qlf "
                    + @"FROM EDI40000 ";
            }

            // SAM 6/8/2010 - included the Version_No below as part of key in SQL stmnt
            if (SQL.Length > 0)
            {
                SQL = SQL + @"WHERE (Tp_Id = '" + key.Tp
                    + @"') AND (Version_No = '" + versN + @"') AND (Trans_Set_Id = '" + key.TransSet + @"')";

                return Vit.GetDataRecords(SQL);
            }
            else
                return null;
        }


        private static string GetDictVersion()
        {
            string SQL = string.Empty;
            string versN = string.Empty;                     // SAM 6/17/2010

            if (key.TsType == "EDIFACT")
            {
                versN = key.Version + key.ReleaseNo;         // SAM 6/17/2010
                SQL = @"SELECT Version_No FROM EDI40001 ";
            }

            if (key.TsType == "X12")
            {
                versN = key.Version.Substring(0, 6);         // SAM 6/17/2010
                SQL = @"SELECT Version_No FROM EDI40000 ";
            }

            // SAM 6/8/2010 - include the Version_No below as part of key in SQL Stmnt
            if (SQL.Length > 0)
            {
                SQL = SQL + @"WHERE (Tp_Id = '" + key.Tp
                    + @"') AND (Version_No = '" + versN + @"')  AND (Trans_Set_Id = '" + key.TransSet + @"')";

                return Vit.GetScalar(SQL);
            }
            else
                return "";
        }

//===================================================================================================


        private static DataRow[] ReadMapFile(string elemNum, string subElemNum, string elemCode)
        {
            string filter = null;
            if (key.TsType == "X12")
                filter = string.Format("Seg_Id = '{0}' AND Elem_Num = '{1}' AND Elem_Code = '{2}'", key.Segment, elemNum, elemCode);
            else
                filter = string.Format("Seg_Id = '{0}' AND Elem_Num = '{1}' AND Elem_Code = '{2}' AND Sub_Elem_No = '{3}'", new object[] { key.Segment, elemNum, elemCode, subElemNum });
            return map.Select(filter);
        }



        private static DataRow[] ReadMapFile(string elemNum, string subElemNum)
        {
            string filter = null;
            if (key.TsType == "X12")
                filter = string.Format("Seg_Id = '{0}' AND Elem_Num = '{1}'", key.Segment, elemNum);
            else
                filter = string.Format("Seg_Id = '{0}' AND Elem_Num = '{1}' AND Sub_Elem_No = '{2}'", key.Segment, elemNum, subElemNum);
            return map.Select(filter);
        }



//--------------------------------------- WRITE XML HEADER ----------------------------------------------

        private static void WriteHeader()
        {
            if (key.Tp.Length > 0)
                myXmlTextWriter.WriteElementString("Tp_Id", key.Tp);
            if (key.TransSet.Length > 0)
                myXmlTextWriter.WriteElementString("Trans_Set_Id", key.TransSet);
            if (!key.RecDate.Equals(new DateTime()))
                myXmlTextWriter.WriteElementString("Rec_Date", key.RecDate.ToString("f"));
            if (key.ControlNo.Length > 0)
                myXmlTextWriter.WriteElementString("Control_No", key.ControlNo);
            if (key.SendId.Length > 0)
                myXmlTextWriter.WriteElementString("Sender_Id", key.SendId);
            if (key.RecvId.Length > 0)
                myXmlTextWriter.WriteElementString("Rec_Id", key.RecvId);
            if (key.TransDate.Length > 0)
                myXmlTextWriter.WriteElementString("Trans_Date", key.TransDate);
            if (key.TransTime.Length > 0)
                myXmlTextWriter.WriteElementString("Trans_Time", key.TransTime);
            if (key.Version.Length > 0)
                myXmlTextWriter.WriteElementString("Version_No", key.Version);
            if (key.ReleaseNo.Length > 0)
                myXmlTextWriter.WriteElementString("Msg_Rlse_No", key.ReleaseNo);
            if (key.SchedType.Length > 0)
                myXmlTextWriter.WriteElementString("Sched_Type", key.SchedType);
        }



        private static XmlTextWriter GetXmlTextWriter()
        {
            string filePath = _applPath + "\\Temp\\" + string.Format("{0}_{1}.xml", key.Tp, key.TransSet);
            foreach (XmlTextWriter xtw in xmlWriterArray)
            {
                if ((FileStream)xtw.BaseStream == null)
                    continue;

                if (((FileStream)xtw.BaseStream).Name == filePath)
                    return xtw;
            }

            XmlTextWriter xmlWriter = new XmlTextWriter(filePath, Encoding.UTF8);
            xmlWriter.WriteStartDocument(true);
            xmlWriter.Formatting = Formatting.Indented;
            xmlWriter.WriteDocType("EDI_Convert", null, null, null);
            xmlWriter.WriteComment("This file represent EDI transaction");
            xmlWriter.WriteStartElement("File");
            xmlWriterArray.Add(xmlWriter);
            return xmlWriter;
        }



        private static void UpdateProcessing(string columnName, string updateValue, string qlf)
        {
            if (columnName != null && columnName.Length > 0)
            {
                bool update = true;
                if (qlf != null && qlf.Length > 0)
                {
                    if ("DTM".IndexOf(key.Segment) >= 0)			  // EDIFACT 
                        update = SpecialCaseDTM("QTY", qlf);

                    if ("QTY".IndexOf(key.Segment) >= 0)	          // EDIFACT
                        update = SpecialCase("SCC", qlf);                // SpecialCase("SCC", qlf);

                    if ("N2,N3,N4,PER".IndexOf(key.Segment) >= 0) // X12
                        update = SpecialCase("N1", qlf);
                }

                if (update)
                    myXmlTextWriter.WriteElementString(columnName, updateValue);
            }
        }



        private static string FormatString(string val)
        {
            if (val.IndexOf("'") >= 0)
            {
                val = val.Replace("''", "^");
                val = val.Replace("'", "^");
                val = val.Replace("^", "''");
            }
            return val;
        }


        private static string RemoveHexFromData(string val)
        {
            string ter = "";                            // sam 12/19/2011 added to remove hex(27)
            string sg1 = val.Trim();                    //     from end of value cause GMCH 
            int l1 = sg1.Length;                        //     EDIFACT files contained an ' 
            if (l1 > 0)                                 //
                ter = sg1.Substring(l1 - 1, 1);         //
            //
            if (ter == "'")                             //
                val = sg1.Substring(0, l1 - 1);         // sam..... end of mods for hex(27)

            return val;
        }


//------------- Write Log --------------------------------------------------------------------------

        public static void WriteLog(string input)
        {
            WriteLog(input, false, false, false);
        }


        public static void WriteError(string proc, String input)
        {
            _errorCount++;
            WriteLog(proc + " -> " + input, false, false, true);
        }


        public static void WriteLog(string input, bool Header, bool Footer, bool Error)
        {
            if (Header || Footer)
            {
                wLog.Write("------------------------------------------------------------------\n");
                if (Footer)
                {
                    wLog.Write("Error Count : ");
                    wLog.Write("{0} \n", _errorCount);
                }
            }
            if (Error)
                wLog.Write("*********************** ERROR ****************************\n");

            wLog.Write(input + "\n");

            if (Header || Footer)
                wLog.Write("------------------------------------------------------------------\n");
            if (Error)
                wLog.Write("**********************************************************\n");
        }


//----------------------------------------------------------------------------------------------
        #endregion
    }
}

