using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Xml;
using System.Text;
using System.Drawing;
using System.ComponentModel;
using System.Globalization;
using System.Diagnostics;
using System.Collections;
using System.IO;
using FrontOffice.Components;
using FrontOffice.Edi.Components;


namespace FrontOffice.Edi.Components
{
    /// <summary>
    /// Summary description for ConvertNexteerXmlToText
    /// </summary>
    
   
    public class ConvertNexteerXmlToText
    {
        private static string txtFile  = "";
        private static string filePath = "";
                    
        public ConvertNexteerXmlToText()
        {
        }


//========================================================================================

        public static void XmlFileToText(string appPath)
        {            
            filePath = AppDomain.CurrentDomain.BaseDirectory;       // "Inetpub/wwwroot/FrontOffice"
             txtFile = filePath + "NexteerDLFR.txt";                 // flat text file to write to

            FileStream fs = null;
            if (!File.Exists(txtFile))                              // if file doesn't exist
                using (fs = File.Create(txtFile)) ;                  // then create new

            //string fileFolder = "C:\\Inetpub\\wwwroot\\FrontOffice\\Integrated\\Out\\";
            string fileFolder = filePath + "Integrated\\Out\\";
            //string xmlpath = "C:\\Inetpub\\wwwroot\\FrontOffice\\Integrated\\Out\\" + "NEXTEER_DLFR.xml";
            string xmlpath = filePath + "Integrated\\Out\\" + "NEXTEER_DLFR.xml";

            if (File.Exists(xmlpath))
                ConvertDLFRtoText(fileFolder, xmlpath);

            //xmlpath = "C:\\Inetpub\\wwwroot\\FrontOffice\\Integrated\\Out\\" + "NEXTEER_DLJT.xml";
            xmlpath = filePath + "Integrated\\Out\\" + "NEXTEER_DLJT.xml";

            if (File.Exists(xmlpath))
            {
                txtFile = filePath + "NexteerDLJT.txt";

                fs = null;
                if (!File.Exists(txtFile))                              // if file doesn't exist
                    using (fs = File.Create(txtFile)) ;                  // then create new

                ConvertDLJTtoText(fileFolder, xmlpath);
            }
        }

//============================== DELFOR XML TO TEXT ===============================================

        private static void ConvertDLFRtoText(string fileFolder, string xmlpath)
        {
            XmlTextReader reader = new XmlTextReader(xmlpath);
            XmlNodeType type;

            string[] elemsDLFR = new string[7];
            ArrayList shpDt = new ArrayList();
            ArrayList shpQt = new ArrayList();

            int s1 = 0;             // UNH segment counter.

            while (reader.Read())
            {
                type = reader.NodeType;

                if (type == XmlNodeType.Element)        // if the type is an element
                {

                    if (reader.Name == "UNH")            // if on ST element
                    {
                        if (s1 == 1)
                            WriteToDLFRTextFile(elemsDLFR, shpDt, shpQt);     // was (elems, shpDt, shpQt)

                        s1 = 0;                         // reset level flag
                    }

                    if (reader.Name == "LIN")
                    {
                        if (s1 == 1)
                            WriteToDLFRTextFile(elemsDLFR, shpDt, shpQt);     // was (elems, shpDt, shpQt)

                        if (s1 == 0)
                            s1 = 1;
                    }


                    // Per Denise - only wants these fields.............................................

                    if (reader.Name == "Ship_To")
                    {
                        reader.Read();
                        elemsDLFR[0] = reader.Value;              // 1st element to add
                    }
                    if (reader.Name == "Part_Number")
                    {
                        reader.Read();
                        elemsDLFR[1] = reader.Value;              // 2nd element to add
                    }
                    if (reader.Name == "Po_No")
                    {
                        reader.Read();
                        elemsDLFR[2] = reader.Value;              // 3rd elem to add
                    }
                    if (reader.Name == "Receiving_Dock")
                    {
                        reader.Read();
                        elemsDLFR[3] = reader.Value;              // 4th elem
                    }
                    if (reader.Name == "Supplier_Code")
                    {
                        reader.Read();
                        elemsDLFR[4] = reader.Value;              // 5th
                    }
                    if (reader.Name == "Ship_Qty_Uom")
                    {
                        reader.Read();
                        elemsDLFR[5] = reader.Value;              // 6th elem
                    }
                    if (reader.Name == "Msg_Number")
                    {
                        reader.Read();
                        elemsDLFR[6] = reader.Value;              // 7th
                    }



                    if (reader.Name == "Ship_Quantity")
                    {
                        reader.Read();
                        shpQt.Add(reader.Value);
                    }
                    if (reader.Name == "Ship_Date")
                    {
                        reader.Read();
                        shpDt.Add(reader.Value);
                    }

                }
            }           // end of XML file

            WriteToDLFRTextFile(elemsDLFR, shpDt, shpQt);
            reader.Close();
            FtpTextFile("ftpNextDLFR.bat", txtFile, filePath);

            if (File.Exists(fileFolder + "nexteerDlfr.xml"))         // delete temp file before renaming
                File.Delete(fileFolder + "nexteerDlfr.xml");

            File.Move(fileFolder + "Nexteer_DLFR.xml", fileFolder + "nexteerDLFR.xml");   // rename file

        }

//============================== DELJIT XML TO TEXT ================================================ 

        private static void ConvertDLJTtoText(string fileFolder, string xmlpath)
        {
            XmlTextReader reader = new XmlTextReader(xmlpath);
            XmlNodeType type;

            string[] elemsDLJT = new string[10];
            ArrayList shpDt = new ArrayList();
            ArrayList shpQt = new ArrayList();

            int s1 = 0;             // UNH segment counter.

            while (reader.Read())
            {
                type = reader.NodeType;

                if (type == XmlNodeType.Element)        // if the type is an element
                {

                    if (reader.Name == "UNH")            // if on ST element
                    {
                        if (s1 == 1)
                            WriteToDLJTTextFile(elemsDLJT, shpDt, shpQt);     // was (elems, shpDt, shpQt)

                        s1 = 0;                         // reset level flag
                    }

                    if (reader.Name == "SEQ")
                    {
                        if (s1 == 1)
                            WriteToDLJTTextFile(elemsDLJT, shpDt, shpQt);     // was (elems, shpDt, shpQt)

                        if (s1 == 0)
                            s1 = 1;
                    }

                    // Per Denise...only wants these fields.......................................

                    if (reader.Name == "Ship_To_Cd")
                    {
                        reader.Read();
                        elemsDLJT[0] = reader.Value;              // 1st element to add
                    }
                    if (reader.Name == "Part_Number")
                    {
                        reader.Read();
                        elemsDLJT[1] = reader.Value;              // 2nd element to add
                    }
                    if (reader.Name == "Order_Number")
                    {
                        reader.Read();
                        elemsDLJT[2] = reader.Value;              // 3rd elem to add
                    }
                    if (reader.Name == "Dock_Code")
                    {
                        reader.Read();
                        elemsDLJT[3] = reader.Value;              // 4th elem
                    }
                    if (reader.Name == "Supplier_Cd")
                    {
                        reader.Read();
                        elemsDLJT[4] = reader.Value;              // 5th
                    }
                    if (reader.Name == "Qty_Uom")
                    {
                        reader.Read();
                        elemsDLJT[5] = reader.Value;              // 6th elem
                    }
                    if (reader.Name == "Msg_Number")
                    {
                        reader.Read();
                        elemsDLJT[6] = reader.Value;              // 7th elem
                    }

                    //if (reader.Name == "Beginning_Kanban_No")
                    //{
                    //    reader.Read();
                    //    elemsDLJT[7] = reader.Value;
                    //}
                    //if (reader.Name == "Ending_Kanban_No")
                    //{
                    //    reader.Read();
                    //    elemsDLJT[8] = reader.Value;
                    //}

                    if (reader.Name == "Mtrl_Handling_Cd")
                    {
                        reader.Read();
                        elemsDLJT[7] = reader.Value;                    // was 9
                    }
                    if (reader.Name == "Plant_Dock")
                    {
                        reader.Read();
                        elemsDLJT[8] = reader.Value;                    // was 10
                    }
                    //if (reader.Name == "Pkg13z_Plant_Addr1")
                    //{
                    //    reader.Read();
                    //    elemsDLJT[11] = reader.Value;
                    //}
                    //if (reader.Name == "Pkg14z_Plant_Addr2")
                    //{
                    //    reader.Read();
                    //    elemsDLJT[12] = reader.Value;
                    //}
                    //if (reader.Name == "Pkg15z_Plant_Addr3")
                    //{
                    //    reader.Read();
                    //    elemsDLJT[13] = reader.Value;
                    //}
                    if (reader.Name == "Pkg_Description")
                    {
                        reader.Read();
                        elemsDLJT[9] = reader.Value;               // was 14
                    }

                    //--------------------------------------------------------------

                    if (reader.Name == "Ship_Quantity")
                    {
                        reader.Read();
                        shpQt.Add(reader.Value);
                    }
                    if (reader.Name == "Ship_Date")
                    {
                        reader.Read();
                        shpDt.Add(reader.Value);
                    }

                }
            }           // end of XML file

            WriteToDLJTTextFile(elemsDLJT, shpDt, shpQt);
            reader.Close();
            FtpTextFile("ftpNextDLJT.bat", txtFile, filePath);

            if (File.Exists(fileFolder + "nexteerDLJT.xml"))         // delete temp file before renaming
                File.Delete(fileFolder + "nexteerDLJT.xml");

            File.Move(fileFolder + "Nexteer_DLJT.xml", fileFolder + "nexteerDLJT.xml");   // rename file

        }

//---------------------- write to DELFOR text file ---------------------------------------------

        private static void WriteToDLFRTextFile(string[] elems, ArrayList shpDt, ArrayList shpQt)
        {
            string txtStr = "";

            for (int i = 0; i < shpDt.Count; i++)
            {
                for (int x = 0; x < elems.Length; x++)
                {
                    txtStr = txtStr + elems[x] + "|";
                }

                txtStr = txtStr + shpDt[i] + "|" + shpQt[i] + "||";     // two pipes at end per denise..
                txtStr = txtStr + "\r\n";
            }

            System.IO.File.AppendAllText(txtFile, txtStr);

            shpDt.Clear();
            shpQt.Clear();
            elems[1] = "";            // reset the following detail values for each LIN part
            elems[2] = "";
            elems[3] = "";
            elems[5] = "";
        }

//---------------------- write to DELJIT text file ----------------------------------------------

        private static void WriteToDLJTTextFile(string[] elems, ArrayList shpDt, ArrayList shpQt)
        {
            string txtStr = "";

            for (int i = 0; i < shpDt.Count; i++)
            {
                for (int x = 0; x < elems.Length; x++)
                {
                    txtStr = txtStr + elems[x] + "|";
                }

                txtStr = txtStr + shpDt[i] + "|" + shpQt[i] + "||";
                txtStr = txtStr + "\r\n";
            }

            System.IO.File.AppendAllText(txtFile, txtStr);

            shpDt.Clear();
            shpQt.Clear();

            elems[1] = "";            // reset the following detail values for each LIN part
            elems[2] = "";
            elems[3] = "";
            elems[5] = "";

            elems[7] = "";
            elems[8] = "";
            elems[9] = "";

        }

//=================================== FTP Files to Feblo Unix box =================================

        private static void FtpTextFile(string batFile, string txtFile, string filePath)
        {
            Process proc = new Process();                          // start a new process

            proc.StartInfo.UseShellExecute = true;                 // SAM USE THIS LINE FOR PRODUCTION
            proc.StartInfo.FileName = "ftp";                       // the file name to invoke
            proc.StartInfo.Arguments = " -is:" + batFile;          // command argument
            proc.StartInfo.CreateNoWindow = true;                  // do not show MS-DOS window
            proc.StartInfo.WorkingDirectory = filePath;            // directory where the process is to start
            proc.StartInfo.WindowStyle = ProcessWindowStyle.Hidden;

            try
            {
                proc.Start();                                      // start the process
                proc.WaitForExit();
                proc.Close();
            }
            catch (Exception e)
            {
                string m = e.Message;
            }

            File.Delete(txtFile);
        }


    }
}
