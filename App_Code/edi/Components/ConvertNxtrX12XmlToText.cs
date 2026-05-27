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
    /// Summary description for ConvertNxtrX12XmlToText
    /// </summary>

    public class ConvertNxtrX12XmlToText
    {

        private static string txtFile = "";
        private static string filePath = "";

        public ConvertNxtrX12XmlToText()
        {            
        }

        //================================ Convert XML file to Flat Text File ================================

        public static void ConvertXmlToTextFile(string p)
        {
            filePath = AppDomain.CurrentDomain.BaseDirectory;       // "Inetpub/wwwroot/FrontOffice"
            txtFile = filePath + "Nexteer830.txt";                  // flat text file to write to

            FileStream fs = null;
            if (!File.Exists(txtFile))                              // if file doesn't exist
                using (fs = File.Create(txtFile)) ;                  // then create new

            //string fileFolder = "C:\\Inetpub\\wwwroot\\FrontOffice\\Integrated\\Out\\";
            string fileFolder =filePath + "Integrated\\Out\\";
            //string xmlpath = "C:\\Inetpub\\wwwroot\\FrontOffice\\Integrated\\Out\\" + "NEXTEER_830.xml";
            string xmlpath =filePath + "Integrated\\Out\\" + "NEXTEER_830.xml";

            if (File.Exists(xmlpath))
                Convert830ToText(fileFolder, xmlpath);

            //xmlpath = "C:\\Inetpub\\wwwroot\\FrontOffice\\Integrated\\Out\\" + "NEXTEER_862.xml";
            xmlpath =filePath + "Integrated\\Out\\" + "NEXTEER_862.xml";

            if (File.Exists(xmlpath))
            {
                txtFile = filePath + "Nexteer862.txt";                  // flat text file to write to

                fs = null;
                if (!File.Exists(txtFile))                              // if file doesn't exist
                    using (fs = File.Create(txtFile)) ;                  // then create new

                Convert862ToText(fileFolder, xmlpath);
            }
        }

        //============================== 830 XML TO TEXT ===============================================

        private static void Convert830ToText(string fileFolder, string xmlpath)
        {
            XmlTextReader reader = new XmlTextReader(xmlpath);
            XmlNodeType type;

            string[] elems830 = new string[7];
            ArrayList shpDt = new ArrayList();
            ArrayList shpQt = new ArrayList();

            int s1 = 0;             // ST segment counter.

            while (reader.Read())
            {
                type = reader.NodeType;

                if (type == XmlNodeType.Element)        // if the type is an element
                {

                    if (reader.Name == "ST")            // if on ST element
                    {
                        if (s1 == 1)
                            WriteTo830TextFile(elems830, shpDt, shpQt);     // was (elems, shpDt, shpQt)

                        s1 = 0;                         // reset level flag
                    }

                    if (reader.Name == "LIN")
                    {
                        if (s1 == 1)
                            WriteTo830TextFile(elems830, shpDt, shpQt);     // was (elems, shpDt, shpQt)

                        if (s1 == 0)
                            s1 = 1;
                    }


                    // Per Denise - only wants these fields.............................................

                    if (reader.Name == "Ship_To")
                    {
                        reader.Read();
                        elems830[0] = reader.Value;              // 1st element to add
                    }
                    if (reader.Name == "Part_Number")
                    {
                        reader.Read();
                        elems830[1] = reader.Value;              // 2nd element to add
                    }
                    if (reader.Name == "Po_No")
                    {
                        reader.Read();
                        elems830[2] = reader.Value;              // 3rd elem to add
                    }
                    if (reader.Name == "Dock_Code")
                    {
                        reader.Read();
                        elems830[3] = reader.Value;              // 4th elem
                    }
                    if (reader.Name == "Supplier_Code")
                    {
                        reader.Read();
                        elems830[4] = reader.Value;              // 5th
                    }
                    if (reader.Name == "Uom")
                    {
                        reader.Read();
                        elems830[5] = reader.Value;              // 6th elem
                    }
                    if (reader.Name == "Release_No")
                    {
                        reader.Read();
                        elems830[6] = reader.Value;              // 7th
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

            WriteTo830TextFile(elems830, shpDt, shpQt);
            reader.Close();
            FtpTextFile("ftpNext830.bat", txtFile, filePath);

            if (File.Exists(fileFolder + "nexteer830.xml"))         // delete temp file before renaming
                File.Delete(fileFolder + "nexteer830.xml");

            File.Move(fileFolder + "Nexteer_830.xml", fileFolder + "nexteer830.xml");   // rename file

        }


        //============================== 862 XML TO TEXT ================================================ 

        private static void Convert862ToText(string fileFolder, string xmlpath)
        {
            XmlTextReader reader = new XmlTextReader(xmlpath);
            XmlNodeType type;

            string[] elems862 = new string[15];
            ArrayList shpDt = new ArrayList();
            ArrayList shpQt = new ArrayList();

            int s1 = 0;             // ST segment counter.

            while (reader.Read())
            {
                type = reader.NodeType;

                if (type == XmlNodeType.Element)        // if the type is an element
                {

                    if (reader.Name == "ST")            // if on ST element
                    {
                        if (s1 == 1)
                            WriteTo862TextFile(elems862, shpDt, shpQt);     // was (elems, shpDt, shpQt)

                        s1 = 0;                         // reset level flag
                    }

                    if (reader.Name == "LIN")
                    {
                        if (s1 == 1)
                            WriteTo862TextFile(elems862, shpDt, shpQt);     // was (elems, shpDt, shpQt)

                        if (s1 == 0)
                            s1 = 1;
                    }

                    // Per Denise...only wants these fields.......................................

                    if (reader.Name == "Ship_To")
                    {
                        reader.Read();
                        elems862[0] = reader.Value;              // 1st element to add
                    }
                    if (reader.Name == "Part_Number")
                    {
                        reader.Read();
                        elems862[1] = reader.Value;              // 2nd element to add
                    }
                    if (reader.Name == "Po_No")
                    {
                        reader.Read();
                        elems862[2] = reader.Value;              // 3rd elem to add
                    }
                    if (reader.Name == "Dock_Code")
                    {
                        reader.Read();
                        elems862[3] = reader.Value;              // 4th elem
                    }
                    if (reader.Name == "Supplier_Code")
                    {
                        reader.Read();
                        elems862[4] = reader.Value;              // 5th
                    }
                    if (reader.Name == "Uom")
                    {
                        reader.Read();
                        elems862[5] = reader.Value;              // 6th elem
                    }
                    if (reader.Name == "Release_No")
                    {
                        reader.Read();
                        elems862[6] = reader.Value;              // 7th elem
                    }

                    if (reader.Name == "Beginning_Kanban_No")
                    {
                        reader.Read();
                        elems862[7] = reader.Value;
                    }
                    if (reader.Name == "Ending_Kanban_No")
                    {
                        reader.Read();
                        elems862[8] = reader.Value;
                    }

                    if (reader.Name == "Pkg11z_Delv_Loc")
                    {
                        reader.Read();
                        elems862[9] = reader.Value;
                    }
                    if (reader.Name == "Pkg12z_Plant_Dk")
                    {
                        reader.Read();
                        elems862[10] = reader.Value;
                        // if N1*ST (Ship To) not sent then use
                        elems862[0] = reader.Value;                // "Plant/Dock" as the Ship To
                    }
                    if (reader.Name == "Pkg13z_Plant_Addr1")
                    {
                        reader.Read();
                        elems862[11] = reader.Value;
                    }
                    if (reader.Name == "Pkg14z_Plant_Addr2")
                    {
                        reader.Read();
                        elems862[12] = reader.Value;
                    }
                    if (reader.Name == "Pkg15z_Plant_Addr3")
                    {
                        reader.Read();
                        elems862[13] = reader.Value;
                    }
                    if (reader.Name == "Pkg17z_Part_Desc")
                    {
                        reader.Read();
                        elems862[14] = reader.Value;               // 15th element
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

            WriteTo862TextFile(elems862, shpDt, shpQt);
            reader.Close();
            FtpTextFile("ftpNext862.bat", txtFile, filePath);

            if (File.Exists(fileFolder + "nexteer862.xml"))         // delete temp file before renaming
                File.Delete(fileFolder + "nexteer862.xml");

            File.Move(fileFolder + "Nexteer_862.xml", fileFolder + "nexteer862.xml");   // rename file

        }


        //---------------------- write to 830 text file ---------------------------------------------

        private static void WriteTo830TextFile(string[] elems, ArrayList shpDt, ArrayList shpQt)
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

        //---------------------- write to 862 text file ----------------------------------------------

        private static void WriteTo862TextFile(string[] elems, ArrayList shpDt, ArrayList shpQt)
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
            elems[10] = "";
            elems[11] = "";
            elems[12] = "";
            elems[13] = "";
        }


        //=================================== FTP Files to Feblo Unix box =================================

        private static void FtpTextFile(string batFile, string txtFile, string filePath)
        {
            Process proc = new Process();                             // start a new process

            proc.StartInfo.UseShellExecute = true;                   // SAM USE THIS LINE FOR PRODUCTION
            proc.StartInfo.FileName = "ftp";                  // the file name to invoke
            proc.StartInfo.Arguments = " -is:" + batFile;      // command argument
            proc.StartInfo.CreateNoWindow = true;                   // do not show MS-DOS window
            proc.StartInfo.WorkingDirectory = filePath;               // directory where the process is to start
            proc.StartInfo.WindowStyle = ProcessWindowStyle.Hidden;

            try
            {
                proc.Start();                                         // start the process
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
