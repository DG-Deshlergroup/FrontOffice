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
    /// Summary description for ConvertGmXmlToText
    /// </summary>

    public class ConvertGmXmlToText
    {
        private static string txtFile    = "";              // for rdeljitf and vdeljitf text files
        private static string txtCrossDk = "";              // for crossf text file
        private static string txtNote    = "";              // for NOTER and NOTEV text files
       
        private static string txt        = "";
        private static string vin        = "";
        private static string ultOrdNum  = "";

        private static string filePath   = "";


        public ConvertGmXmlToText()
        {
        }


        //========================================================================================

        public static void XmlFileToText(string appPath)
        {
            filePath = AppDomain.CurrentDomain.BaseDirectory;       // "Inetpub/wwwroot/FrontOffice"
            txtFile = filePath + "GmDLFR.txt";                 // flat text file to write to

            FileStream fs = null;
            if (!File.Exists(txtFile))                              // if file doesn't exist
                using (fs = File.Create(txtFile)) ;                  // then create new

            //string fileFolder = "C:\\Inetpub\\wwwroot\\FrontOffice\\Integrated\\Out\\";          //(Commented static path By Vishal)
            string fileFolder =filePath + "Integrated\\Out\\";          //Added dynamic path by Vishal(3rd jan 18)
            //string xmlpath = "C:\\Inetpub\\wwwroot\\FrontOffice\\Integrated\\Out\\" + "GM_DLFR.xml";
            string xmlpath =filePath + "Integrated\\Out\\" + "GM_DLFR.xml";

            if (File.Exists(xmlpath))
                ConvertDLFRtoText(fileFolder, xmlpath);

            //xmlpath = "C:\\Inetpub\\wwwroot\\FrontOffice\\Integrated\\Out\\" + "GM_DLJT.xml";
            xmlpath =filePath + "Integrated\\Out\\" + "GM_DLJT.xml";

            if (File.Exists(xmlpath))
            {
                txtFile = filePath + "rdljt.txt";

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

            string[] elemsDLFR = new string[4];
            ArrayList shpDt = new ArrayList();
            ArrayList shpQt = new ArrayList();
            string   shipDt = "";
            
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

                    if (reader.Name == "Po_No")
                    {
                        reader.Read();
                        elemsDLFR[0] = reader.Value;              // 1st elem to add
                    }

                    if (reader.Name == "Part_Number")
                    {
                        reader.Read();
                        elemsDLFR[1] = reader.Value;              // 2nd element to add
                    }

                    if (reader.Name == "Ship_To")
                    {
                        reader.Read();
                        elemsDLFR[2] = reader.Value;              // 3rd element to add
                    }
                                      
                    if (reader.Name == "Receiving_Dock")
                    {
                        reader.Read();
                        elemsDLFR[3] = reader.Value;              // 4th elem
                    }
                                     

                    if (reader.Name == "Ship_Quantity")
                    {
                        reader.Read();
                        shpQt.Add(reader.Value);
                    }
                    if (reader.Name == "Ship_Date")
                    {
                        reader.Read();
                        shipDt = reader.Value;
                        if (shipDt.Length >= 8)
                        {
                            shipDt = shipDt.Substring(4, 2) + "/" + shipDt.Substring(6, 2) + "/" + shipDt.Substring(0, 4);
                            shpDt.Add(shipDt);
                        }
                    }

                }
            }           // end of XML file

            WriteToDLFRTextFile(elemsDLFR, shpDt, shpQt);
            reader.Close();
            FtpTextFile("ftpGmDLFR.bat", txtFile, filePath);

            if (File.Exists(fileFolder + "gmDlfr.xml"))         // delete temp file before renaming
                File.Delete(fileFolder + "gmDlfr.xml");

            File.Move(fileFolder + "GM_DLFR.xml", fileFolder + "gmDLFR.xml");   // rename file

        }

        //============================== DELJIT XML TO TEXT ================================================ 

        private static void ConvertDLJTtoText(string fileFolder, string xmlpath)
        {
            XmlTextReader reader = new XmlTextReader(xmlpath);
            XmlNodeType type;

            string[] elemsDLJT = new string[15];            // sam was [16] removed element 15 contact per denise 5/29/2015
            string[] elemsXdoc = new string[6];
            string[] elemsNote = new string[5];

            ArrayList shpDt = new ArrayList();
            ArrayList shpQt = new ArrayList();

            string suCd = "";
            string addName1 = "";
            string addName2 = "";
            string rcvDt    = "";
            string shipDt   = "";
            
            int s1 = 0;             // UNH segment counter.

            while (reader.Read())
            {
                type = reader.NodeType;

                if (type == XmlNodeType.Element)        // if the type is an element
                {

                    if (reader.Name == "UNH")            // if on ST element
                    {
                        if (s1 == 1)
                        {
                            WriteToDLJTTextFile(elemsDLJT, shpDt, shpQt);     // was (elems, shpDt, shpQt)
                            WriteToXdocTextFile(elemsXdoc);
                            WriteToNoteTextFile(elemsNote);

                            elemsXdoc[4] = "";            // sam 11/12/2015 reset the header RFF+AEM for each new UNH header.
                            elemsXdoc[5] = "";            // sam 11/12/2015 reset the header RFF+AJY for each new UNH header.

                        }

                        s1 = 0;                         // reset level flag
                    }

                    if (reader.Name == "SEQ")
                    {
                        if (s1 == 1)
                        {
                            WriteToDLJTTextFile(elemsDLJT, shpDt, shpQt);     // was (elems, shpDt, shpQt)
                            WriteToXdocTextFile(elemsXdoc);
                            WriteToNoteTextFile(elemsNote);
                        }

                        if (s1 == 0)
                            s1 = 1;
                    }

                    // Per Denise...only wants these fields.......................................

                    if (reader.Name == "Supplier_Cd")
                    {
                        reader.Read();
                        suCd = reader.Value;

                        if (suCd == "04981" || suCd == "05869" || suCd == "08358" || suCd == "853094998")   //suCd = "853094998" Added by Vishal(2nd Jan 2018)
                        {
                            FileStream fs = null;
                            
                            txtFile = filePath + "rdljt.txt";
                            fs = null;
                            if (!File.Exists(txtFile))                       // if file doesn't exist
                                using (fs = File.Create(txtFile)) ;          // then create new

                            txtCrossDk = filePath + "crossdk.txt";
                            fs = null;
                            if (!File.Exists(txtCrossDk))                       
                                using (fs = File.Create(txtCrossDk)) ;

                            txtNote = filePath + "noteR.txt";
                            fs = null;
                            if (!File.Exists(txtNote))                       
                                using (fs = File.Create(txtNote)) ;

                        }

                        if (suCd == "99615")
                        {
                            FileStream fs = null;

                            txtFile = filePath + "vdljt.txt";
                            fs = null;
                            if (!File.Exists(txtFile))                       // if file doesn't exist
                                using (fs = File.Create(txtFile)) ;          // then create new

                            txtNote = filePath + "noteV.txt";
                            fs = null;
                            if (!File.Exists(txtNote))
                                using (fs = File.Create(txtNote)) ;

                        }
                    }


                    if (reader.Name == "Order_Number")
                    {
                        reader.Read();
                        elemsDLJT[0] = reader.Value;
                        elemsXdoc[0] = reader.Value;
                        elemsNote[0] = reader.Value;
                    }
                    if (reader.Name == "Ultimate_Cust_Cd")
                    {
                        reader.Read();
                        elemsDLJT[1] = reader.Value;
                        elemsXdoc[1] = reader.Value;
                    }
                    if (reader.Name == "Intern_Dest_Cd")
                    {
                        reader.Read();
                        elemsDLJT[2] = reader.Value;
                    }

                    if (reader.Name == "Transport_Route")           // RFF+AEM  (in header)
                    {
                        reader.Read();
                        elemsXdoc[4] = reader.Value;
                    }

                    if (reader.Name == "Cross_Dock")                // RFF+AJY  (in header)
                    {
                        reader.Read();
                        elemsXdoc[5] = reader.Value;
                    }

                    if (reader.Name == "Ult_Cust_Order_No")
                    {
                        reader.Read();
                        elemsDLJT[3] = reader.Value;
                        ultOrdNum = reader.Value;           
                    }

                    if (reader.Name == "Ultimate_Cust_Name1")
                    {
                        reader.Read();
                        elemsDLJT[4] = reader.Value;                // sam per denise 11/18/2015

                        //addName1 = reader.Value;              
                    }
                    if (reader.Name == "Ultimate_Cust_Name2")
                    {
                        reader.Read();
                        elemsDLJT[5] = reader.Value;                // sam per denise 11/18/2015 

                        //addName2 = reader.Value;
                    }

                    if (reader.Name == "Ultimate_Cust_City")
                    {
                        //if (addName1.Length > 0 && addName2.Length > 0)
                        //    elemsDLJT[4] = addName1 + " " + addName2;
                        //else
                        //    elemsDLJT[4] = addName1;

                        //elemsDLJT[5] = "";

                        reader.Read();
                        elemsDLJT[6] = reader.Value;
                    }

                    if (reader.Name == "Ultimate_Cust_State")
                    {
                        reader.Read();
                        elemsDLJT[7] = reader.Value;
                    }
                    if (reader.Name == "Ultimate_Cust_Zip")
                    {
                        reader.Read();
                        elemsDLJT[8] = reader.Value;
                    }

                    if (reader.Name == "Part_Number")
                    {                        
                        reader.Read();
                        elemsDLJT[9] = reader.Value;
                        elemsXdoc[2] = reader.Value;
                        elemsNote[1] = reader.Value;
                    }
                    
                    if (reader.Name == "Item_Desc")
                    {
                        reader.Read();
                        elemsDLJT[10] = reader.Value;              
                    }
                    
                    if (reader.Name == "Line_Item_No")
                    {
                        reader.Read();
                        elemsDLJT[11] = reader.Value;
                        elemsXdoc[3]  = reader.Value;
                        elemsNote[2]  = reader.Value;
                    }

                    if (reader.Name == "General_Info_Text")
                    {
                        reader.Read();
                        
                        if (reader.Value != "C")
                            txt = txt + reader.Value + " ";

                        elemsNote[3] = txt.Trim();
                    }

                    if (reader.Name == "Catalog_No")
                    {
                        reader.Read();
                        elemsDLJT[12] = reader.Value;              
                    }

                    if (reader.Name == "Promo_Deal_No")
                    {
                        reader.Read();
                        elemsDLJT[13] = reader.Value;
                    }

                    if (reader.Name == "Receive_Date")
                    {
                        reader.Read();
                        rcvDt = reader.Value;
                        if (rcvDt.Length >= 8)
                        {
                            rcvDt = rcvDt.Substring(4, 2) + "/" + rcvDt.Substring(6, 2) + "/" + rcvDt.Substring(0, 4);
                            elemsDLJT[14] = rcvDt;
                        }
                        else
                            elemsDLJT[14] = "";
                    }

                    if (reader.Name == "Order_Instructions")
                    {
                        reader.Read();
                        string txtInst = reader.Value;

                        //if (txtInst.Length > 70)
                        //    elemsDLJT[15] = txtInst.Substring(0, 70);
                        //else
                        //    elemsDLJT[15] = txtInst;
                    
                        int indx = txtInst.IndexOf("VIN");
                        if (indx > 0)
                        {
                            vin = txtInst.Substring(indx);
                            elemsNote[4] = ultOrdNum;
                        }
                        
                    }

                    //--------------------------------------------------------------

                    if (reader.Name == "Ship_Quantity")
                    {
                        reader.Read();
                        shpQt.Add(reader.Value);
                    }
                    if (reader.Name == "Ship_Date" || reader.Name == "Delv_Date" || reader.Name == "No_Later_Than_Dt")
                    {
                        reader.Read();
                        shipDt = reader.Value;
                        if (shipDt.Length >= 8)
                        {
                            shipDt = shipDt.Substring(4, 2) + "/" + shipDt.Substring(6, 2) + "/" + shipDt.Substring(0, 4);
                            shpDt.Add(shipDt);
                        }
                    }

                }
            }           // end of XML file

            WriteToDLJTTextFile(elemsDLJT, shpDt, shpQt);
            WriteToXdocTextFile(elemsXdoc);
            WriteToNoteTextFile(elemsNote);

            reader.Close();


            txtFile = filePath + "rdljt.txt";
            if (File.Exists(txtFile))                       // if file exist
                FtpTextFile("ftpGmRDLJT.bat", txtFile, filePath);

            txtFile = filePath + "vdljt.txt";
            if (File.Exists(txtFile))                       // if file exist
                FtpTextFile("ftpGmVDLJT.bat", txtFile, filePath);

            txtFile = filePath + "crossdk.txt";
            if (File.Exists(txtFile))                       // if file exist
                FtpTextFile("ftpGmCrossDk.bat", txtFile, filePath);

            txtFile = filePath + "noteR.txt";
            if (File.Exists(txtFile))                       // if file exist
                FtpTextFile("ftpGmNoteR.bat", txtFile, filePath);

            txtFile = filePath + "noteV.txt";
            if (File.Exists(txtFile))                       // if file exist
                FtpTextFile("ftpGmNoteV.bat", txtFile, filePath);


            if (File.Exists(fileFolder + "gmDLJT.xml"))         // delete temp file before renaming
                File.Delete(fileFolder + "gmDLJT.xml");

            File.Move(fileFolder + "GM_DLJT.xml", fileFolder + "gmDLJT.xml");   // rename file

        }

       

        //---------------------- write to DELFOR text file ---------------------------------------------

        private static void WriteToDLFRTextFile(string[] elems, ArrayList shpDt, ArrayList shpQt)
        {
            string txtStr = "";

            for (int i = 0; i < shpDt.Count; i++)
            {
                for (int x = 0; x < elems.Length; x++)
                {
                    txtStr = txtStr + "|" + elems[x];
                }

                txtStr = txtStr + "|" + shpDt[i] + "|" + shpQt[i] + "|";
                txtStr = txtStr + "\r\n";
            }

            System.IO.File.AppendAllText(txtFile, txtStr);

            shpDt.Clear();
            shpQt.Clear();
            elems[0] = "";            // reset the following detail values for each LIN part
            elems[1] = "";
            elems[3] = "";
               
        }

        //---------------------- write to DELJIT text file ----------------------------------------------

        private static void WriteToDLJTTextFile(string[] elems, ArrayList shpDt, ArrayList shpQt)
        {
            string txtStr = "";

            for (int i = 0; i < shpDt.Count; i++)
            {
                for (int x = 0; x < elems.Length; x++)
                {
                    txtStr = txtStr + "|" + elems[x];
                }

                txtStr = txtStr + "|" + shpDt[i] + "|" + shpQt[i] + "|" + "|";      // sam added another pipe at the end per Denise 05/29/2015
                txtStr = txtStr + "\r\n";
            }

            System.IO.File.AppendAllText(txtFile, txtStr);

            shpDt.Clear();
            shpQt.Clear();

            elems[2]  = "";            // reset the following detail values for each LIN part
            elems[9]  = "";
            elems[10] = "";
            elems[11] = "";
            elems[12] = "";
            elems[14] = "";
            
        }

//----------------------------- write to Notes Text File --------------------------------------------

        private static void WriteToNoteTextFile(string[] elemsNote)
        {
            if (txt.Trim().Length > 0 || vin.Length > 0)
            {
                string txtStr = "";

                for (int i = 0; i < elemsNote.Length; i++)
                {
                    txtStr = txtStr + elemsNote[i] + "|";
                }

                txtStr = txtStr + "\r\n";


                System.IO.File.AppendAllText(txtNote, txtStr);

                elemsNote[1] = "";            // reset the following detail values for each LIN part
                elemsNote[2] = "";
            }
        }

//------------------------------ write to Cross Dock Text File ---------------------------------------

        private static void WriteToXdocTextFile(string[] elemsXdoc)
        {
            string txtStr = "";

            for (int i = 0; i < elemsXdoc.Length; i++)
            {
                txtStr = txtStr + elemsXdoc[i] + "|";
            }

            txtStr = txtStr + "\r\n";


            System.IO.File.AppendAllText(txtCrossDk, txtStr);

            elemsXdoc[2] = "";            // reset the following detail values for each LIN part
            elemsXdoc[3] = "";
            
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

