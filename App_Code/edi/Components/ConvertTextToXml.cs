using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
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
    /// Summary description for ConvertTextToXml
    /// </summary>
        
    public class ConvertTextToXml
    {

        private static ArrayList xmlWriterArray = null;
        private static XmlTextWriter myXmlHdrWriter = null;
        private static XmlTextWriter myXmlDtlWriter = null;
        

        public ConvertTextToXml()
        {
        }

        public static void IntegrateTextToXml(string appPath)
        {
            string fileName = "seasnf.txt";               // name of the flat text file to read

            string path = string.Format("{0}/Integrated/FlatFiles/{1}", appPath, fileName);

            xmlWriterArray = new ArrayList();
            myXmlHdrWriter = GetXmlHdrWriter(appPath);        // initialize XML Header file and write heading
            myXmlDtlWriter = GetXmlDtlWriter(appPath);        // initialize XML Detail file and write heading

            Read_TxtFile(path);              // pass text file name to read & write to XML

            UpdateXmlData();
          
        }



//------------------------- Initialize XML Header file and write heading -----------------------------

        private static XmlTextWriter GetXmlHdrWriter(string filepath)
        {
            string hdrFile = "ShippingHeader.xml";          // check if file exists, if not then create

            string path = string.Format("{0}/Integrated/FlatFiles/{1}", filepath, hdrFile);

            foreach (XmlTextWriter xtw in xmlWriterArray)
            {
                if ((FileStream)xtw.BaseStream == null)
                    continue;

                if (((FileStream)xtw.BaseStream).Name == path)
                    return xtw;
            }

            XmlTextWriter xmlWriter = new XmlTextWriter(path, Encoding.UTF8);
            xmlWriter.WriteStartDocument(true);
            xmlWriter.Formatting = Formatting.Indented;
            xmlWriter.WriteDocType("Flat_File_Conversion", null, null, null);
            xmlWriter.WriteComment("This File Represents ASN Header Data");
            xmlWriter.WriteStartElement("list");
            xmlWriterArray.Add(xmlWriter);
            return xmlWriter;
        }


//-------------------- Initialize XML Detail File and write heading ---------------------------

        private static XmlTextWriter GetXmlDtlWriter(string filepath)
        {
            string dtlFile = "ShippingDetail.xml";          // check if file exists, if not then create

            string path = string.Format("{0}/Integrated/FlatFiles/{1}", filepath, dtlFile);
        
            foreach (XmlTextWriter xtw in xmlWriterArray)
            {
                if ((FileStream)xtw.BaseStream == null)
                    continue;

                if (((FileStream)xtw.BaseStream).Name == path)
                    return xtw;
            }

            XmlTextWriter xmlWriter = new XmlTextWriter(path, Encoding.UTF8);
            xmlWriter.WriteStartDocument(true);
            xmlWriter.Formatting = Formatting.Indented;
            xmlWriter.WriteDocType("Flat_File_Conversion", null, null, null);
            xmlWriter.WriteComment("This File Represents ASN Detail Data");
            xmlWriter.WriteStartElement("list");
            xmlWriterArray.Add(xmlWriter);
            return xmlWriter;
        }


//---------------------------- READ TEXT FILE AND WRITE AS XML ------------------------------

        private static void Read_TxtFile(string filename)       // includes entire path with filename
        {
            StreamReader reader = null;
            string line = null;
            string delim = "|";

            char[] delimiter = delim.ToCharArray();

            try
            {

                if (File.Exists(filename))
                {
                    reader = new StreamReader(filename);            // read flat text file

                    string sn = "";
                    string prev_sn = "";

                    while ((line = reader.ReadLine()) != null)      // reads text line one by one
                    {
                        string[] elems = line.Split(delimiter);     // split line into elements

                        // write XML header file

                        sn = elems[0].Trim();

                        if (sn != prev_sn)
                        {
                            myXmlHdrWriter.WriteStartElement("OSI_XML_EDI10005");
                            myXmlHdrWriter.WriteElementString("Shipper_Num", elems[0].Trim());
                            myXmlHdrWriter.WriteElementString("Invoice_Num", elems[0].Trim());
                            myXmlHdrWriter.WriteElementString("Ship_Date", elems[1].Trim());
                            myXmlHdrWriter.WriteElementString("Supplier", elems[2].Trim());
                            myXmlHdrWriter.WriteElementString("Bol_Num", elems[3].Trim());
                            myXmlHdrWriter.WriteElementString("Cust_Code", "");
                            myXmlHdrWriter.WriteElementString("Cust_Name", "");
                            myXmlHdrWriter.WriteElementString("Ship_To", elems[4].Trim());
                            myXmlHdrWriter.WriteElementString("Cust_Ship_To_Name", "");
                            myXmlHdrWriter.WriteElementString("Term_Code", "01");
                            myXmlHdrWriter.WriteElementString("Mfg_Source", elems[6].Trim());
                            myXmlHdrWriter.WriteElementString("Asn_Destination", elems[4].Trim());
                            myXmlHdrWriter.WriteElementString("Asn_Mode", elems[7].Trim());
                            myXmlHdrWriter.WriteElementString("Source", "");
                            myXmlHdrWriter.WriteElementString("Container_Weight", elems[9].Trim());
                            myXmlHdrWriter.WriteElementString("Total_Containers", "");
                            myXmlHdrWriter.WriteElementString("Total_Gross_Weight", elems[10].Trim());
                            myXmlHdrWriter.WriteElementString("Total_Prim_Containers", "");
                            myXmlHdrWriter.WriteElementString("Total_Sec_Containers", "");
                            myXmlHdrWriter.WriteElementString("Asn_Supplier", elems[2].Trim());
                            myXmlHdrWriter.WriteElementString("Asn_Pickup", elems[8].Trim());
                            myXmlHdrWriter.WriteElementString("Dock_Code", elems[5].Trim());
                            myXmlHdrWriter.WriteElementString("Consolidate", "");
                            myXmlHdrWriter.WriteElementString("Window_Time", "");
                            myXmlHdrWriter.WriteElementString("Aetc_Num", "");
                            myXmlHdrWriter.WriteElementString("Aetc_Code", "");
                            myXmlHdrWriter.WriteElementString("File_Id", "0");
                            myXmlHdrWriter.WriteEndElement();                // write closing tab
                            xmlWriterArray.Add(myXmlHdrWriter);              // add closing tab    
                        }

                        // write XML detail file

                        myXmlDtlWriter.WriteStartElement("OSI_XML_EDI10010");
                        myXmlDtlWriter.WriteElementString("Shipper_Num", elems[0].Trim());
                        myXmlDtlWriter.WriteElementString("Line_Num", elems[11].Trim());
                        myXmlDtlWriter.WriteElementString("Item_Code", elems[12].Trim());
                        myXmlDtlWriter.WriteElementString("Po_No", elems[13].Trim());
                        myXmlDtlWriter.WriteElementString("Part_Number", elems[12].Trim());
                        myXmlDtlWriter.WriteElementString("Part_Desc", elems[14].Trim());
                        myXmlDtlWriter.WriteElementString("Cum_Shipped", elems[17].Trim());
                        myXmlDtlWriter.WriteElementString("Gross_Weight", "");
                        myXmlDtlWriter.WriteElementString("Qty_Shipped", elems[15].Trim());
                        myXmlDtlWriter.WriteElementString("Unit_Price", "");
                        myXmlDtlWriter.WriteElementString("Extension", "");
                        myXmlDtlWriter.WriteElementString("Num_Prim_Containers", elems[18].Trim());
                        myXmlDtlWriter.WriteElementString("Prim_Container_Code", elems[19].Trim());
                        myXmlDtlWriter.WriteElementString("Prim_Container_Desc", elems[20].Trim());
                        myXmlDtlWriter.WriteElementString("Prim_Container_Weight", "");
                        myXmlDtlWriter.WriteElementString("Num_Sec_Containers", elems[21].Trim());
                        myXmlDtlWriter.WriteElementString("Sec_Container_Code", elems[22].Trim());
                        myXmlDtlWriter.WriteElementString("Sec_Container_Desc", elems[23].Trim());
                        myXmlDtlWriter.WriteElementString("Sec_Container_Weight", "");
                        myXmlDtlWriter.WriteElementString("Uom", elems[16].Trim());
                        myXmlDtlWriter.WriteElementString("Unit_Cost", "");
                        myXmlDtlWriter.WriteElementString("Salesman_Comm", "");
                        myXmlDtlWriter.WriteElementString("Sales_Rep", "");
                        myXmlDtlWriter.WriteElementString("Lot_Number", "");
                        myXmlDtlWriter.WriteElementString("Deviation_Num", "");
                        myXmlDtlWriter.WriteElementString("Loose_Container", "");
                        myXmlDtlWriter.WriteElementString("Handling_Charge", "");
                        myXmlDtlWriter.WriteElementString("Setup_Charge", "");
                        myXmlDtlWriter.WriteElementString("Job_Code", "");
                        myXmlDtlWriter.WriteElementString("Model_Year", "");
                        myXmlDtlWriter.WriteEndElement();                // write closing tab
                        xmlWriterArray.Add(myXmlDtlWriter);              // add closing tab

                        prev_sn = sn;
                    }
                }
            }
            catch (Exception ex)
            {

            }

            reader.Close();
        }

        
//-------------------------------------- Update XML Writer ----------------------------------------

        private static void UpdateXmlData()
        {
            foreach (XmlTextWriter xmlWriter in xmlWriterArray)
            {
                if ((FileStream)xmlWriter.BaseStream != null)
                {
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

                      //  if (File.Exists(path))              // delete ShippingHeader/Detail.xml after 
                      //      File.Delete(path);              // importing to EDI.
                    }
                }
            }
        }
          

//---------------------------------------- E.N.D.-------------------------------------------

    }
}
