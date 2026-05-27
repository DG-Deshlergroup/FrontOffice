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
    /// Summary description for ConvertSaturnXmlToText
    /// </summary>

    public class ConvertSaturnXmlToText
    {
        private static string txtFile = "";              // for rdeljitf and vdeljitf text files
        private static string filePath = "";
        private static int skb = 0;                        // starting kanban no
        private static int ekb = 0;                        // ending kanban no

        public ConvertSaturnXmlToText()
        {
        }


        //========================================================================================

        public static void XmlFileToText(string appPath)
        {
            filePath = AppDomain.CurrentDomain.BaseDirectory;      // "Inetpub/wwwroot/FrontOffice"
            txtFile = filePath + "SatDLJT.txt";                     // flat text file to write to
           
            FileStream fs = null;
            if (!File.Exists(txtFile))                              // if file doesn't exist
                using (fs = File.Create(txtFile)) ;                  // then create new

            //string fileFolder = "C:\\Inetpub\\wwwroot\\FrontOffice\\Integrated\\Out\\";
            string fileFolder = filePath + "Integrated\\Out\\";
            //string xmlpath = "C:\\Inetpub\\wwwroot\\FrontOffice\\Integrated\\Out\\" + "SATURN_DLJT.xml";
            string xmlpath = filePath + "Integrated\\Out\\" + "SATURN_DLJT.xml";

            if (File.Exists(xmlpath))
                ConvertDLJTtoText(fileFolder, xmlpath);

            //xmlpath = "C:\\Inetpub\\wwwroot\\FrontOffice\\Integrated\\Out\\" + "SATURN_GNRL.xml";
            //if (File.Exists(xmlpath))
            //{
            //    txtFile = filePath + "SatGNRL.txt";

            //    fs = null;
            //    if (!File.Exists(txtFile))                              // if file doesn't exist
            //        using (fs = File.Create(txtFile)) ;                  // then create new

            //    ConvertGNRLtoText(fileFolder, xmlpath);
            //}
        }
      

        //============================== DELJIT XML TO TEXT ================================================ 

        private static void ConvertDLJTtoText(string fileFolder, string xmlpath)
        {
            XmlTextReader reader = new XmlTextReader(xmlpath);
            XmlNodeType type;

            string[] elemsDLJT = new string[16];
            ArrayList shpDt = new ArrayList();              // ship date     qlf=10
            ArrayList delDt = new ArrayList();              // delivery date qlf=2
            ArrayList shpQt = new ArrayList();

            string strKb = "";
            string endKb = "";

            int s1 = 0;             // UNH segment counter.

            while (reader.Read())
            {
                type = reader.NodeType;

                if (type == XmlNodeType.Element)        // if the type is an element
                {

                    if (reader.Name == "UNH")            // if on ST element
                    {
                        if (s1 == 1)
                            WriteToDLJTTextFile(elemsDLJT, shpDt, delDt, shpQt);     // was (elems, shpDt, shpQt)

                        s1 = 0;                         // reset level flag
                    }

                    if (reader.Name == "SEQ")
                    {
                        if (s1 == 1)
                            WriteToDLJTTextFile(elemsDLJT, shpDt, delDt, shpQt);     // was (elems, shpDt, shpQt)

                        if (s1 == 0)
                            s1 = 1;
                    }

                    // Per Denise...only wants these fields.......................................


                    if (reader.Name == "Kanban_Start_No")
                    {
                        reader.Read();
                        strKb = reader.Value;
                        if (strKb.Length > 1)
                            strKb = strKb.Substring(1);     // remove "S" in front of kanban no.

                        skb = int.Parse(strKb);
                        ekb = int.Parse(strKb);             // set ending kanban here incase it doesn't exist     

                        elemsDLJT[0] = strKb;
                    }
                    if (reader.Name == "Kanban_End_No")
                    {
                        reader.Read();
                        endKb = reader.Value;
                        if (endKb.Length > 1)
                            endKb = endKb.Substring(1);
                        
                        ekb = int.Parse(endKb);             // if ending kanban exists then re-add here.

                        elemsDLJT[0] = strKb + ":" + endKb;
                    }

                    if (reader.Name == "Part_Number")
                    {
                        reader.Read();
                        elemsDLJT[1] = reader.Value;
                    }

                    if (reader.Name == "Pkg_Description")
                    {
                        reader.Read();
                        elemsDLJT[2] = reader.Value;
                    }

                    if (reader.Name == "Qty_Per_Pack")
                    {
                        reader.Read();
                        elemsDLJT[3] = reader.Value;
                    }

                    if (reader.Name == "Delv_Schedule_No")
                    {
                        reader.Read();
                        elemsDLJT[4] = reader.Value;
                    }

                    if (reader.Name == "Delv_Order_No")
                    {
                        reader.Read();
                        elemsDLJT[5] = reader.Value;
                    }

                    if (reader.Name == "Order_Number")
                    {
                        reader.Read();
                        elemsDLJT[6] = reader.Value;
                    }
                    if (reader.Name == "Po_Line_No")
                    {
                        reader.Read();
                        elemsDLJT[7] = reader.Value;
                    }

                    if (reader.Name == "Document_Date")
                    {
                        reader.Read();
                        string docDt = reader.Value;
                        if (docDt.Length > 8)
                            docDt = docDt.Substring(0, 8);

                        elemsDLJT[8] = docDt;
                    }
                    if (reader.Name == "Horz_Start_Dt")
                    {
                        reader.Read();
                        string hsd = reader.Value;
                        if (hsd.Length > 8)
                            hsd = hsd.Substring(0, 8);

                        elemsDLJT[9] = hsd;
                    }
                    if (reader.Name == "Horz_End_Dt")
                    {
                        reader.Read();
                        string hed = reader.Value;
                        if (hed.Length > 8)
                            hed = hed.Substring(0, 8);

                        elemsDLJT[10] = hed;
                    }
                    
                    if (reader.Name == "Ship_To_Cd")
                    {
                        reader.Read();
                        string stCd = reader.Value;
                        if (stCd.Length > 5)
                            elemsDLJT[11] = stCd.Substring(0, 5);

                        elemsDLJT[15] = stCd;
                    }
                                                            
                    if (reader.Name == "Plant_Dock")
                    {
                        reader.Read();
                        elemsDLJT[12] = reader.Value;
                    }
                    
                    if (reader.Name == "Loc_Build_Area")
                    {
                        reader.Read();
                        elemsDLJT[13] = reader.Value;
                    }
                                        
                    if (reader.Name == "Storage_Loc")
                    {
                        reader.Read();
                        elemsDLJT[14] = reader.Value;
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
                        string sd = reader.Value;
                        if (sd.Length > 8)
                            sd = sd.Substring(0, 8);

                        shpDt.Add(sd);
                    }
                    if (reader.Name == "Delv_Date")
                    {
                        reader.Read();
                        string dd = reader.Value;
                        if (dd.Length > 8)
                            dd = dd.Substring(0, 8);

                        delDt.Add(dd);
                    }
                }
            }           // end of XML file

            WriteToDLJTTextFile(elemsDLJT, shpDt, delDt, shpQt);
            reader.Close();
            //FtpTextFile("ftpSatDLJT.bat", txtFile, filePath);

            //if (File.Exists(fileFolder + "SatDLJT.xml"))         // delete temp file before renaming
            //    File.Delete(fileFolder + "SatDLJT.xml");

            //File.Move(fileFolder + "SATURN_DLJT.xml", fileFolder + "SatDLJT.xml");   // rename file

        }
                       
        
        //---------------------- write to DELJIT text file ----------------------------------------------

        private static void WriteToDLJTTextFile(string[] elems, ArrayList shpDt, ArrayList delDt, ArrayList shpQt)
        {
            string txtStr = "";

            for (int i = 0; i < shpDt.Count; i++)
            {
                for (int k = skb; k <= ekb; k++)
                {
                    txtStr = txtStr + elems[0] + "|" + k.ToString() + "|" + elems[1] + "|" + elems[2] + "|" +
                                      shpQt[i] + "|" + elems[3] + "|" + elems[4] + "|" + elems[5] + "|" +
                                      elems[6] + "|" + elems[7] + "|" + delDt[i] + "|" + shpDt[i] + "|" +
                                      elems[8] + "|" + elems[9] + "|" + elems[10] + "|" + elems[11] + "|" +
                                      elems[12] + "|" + elems[13] + "|" + elems[14] + "|" +
                                      elems[15] + "||||" + "\r\n";
                }

                //for (int x = 0; x < elems.Length; x++)
                //{
                //    txtStr = txtStr + "|" + elems[x];
                //}

                //txtStr = txtStr + "|" + shpDt[i] + "|" + shpQt[i] + "|";
                //txtStr = txtStr + "\r\n";
            }


            System.IO.File.AppendAllText(txtFile, txtStr);

            shpDt.Clear();
            delDt.Clear();
            shpQt.Clear();

            elems[0] = "";            // reset the following detail values for each LIN part
            elems[1] = "";
            elems[2] = "";
            elems[3] = "";
            //elems[4] = "";
            elems[5] = "";
            elems[6] = "";
            elems[7] = "";
            //elems[8]  = "";
            //elems[9]  = "";
            //elems[10] = "";
            elems[12] = "";
            elems[13] = "";
            elems[14] = "";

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


