using System;
using System.IO;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Collections;
using FrontOffice.Edi.Components;
using System.Collections.Generic;

namespace FrontOffice.Components
{
	/// <summary>
	/// Summary description for ImportExportFiles.
	/// </summary>
	
	public class ImportExportFiles
	{
        MasterClass ObjMasterClass = new MasterClass();
		string _dirPath;
		
		public ImportExportFiles(string dirPath)
		{
			_dirPath = dirPath;
		}
		
		public int ImportCount()
		{
			return ImportCount("*");
		}
		public int ImportCount(string tp)
		{
			return CountFiles(tp, "Inbox");
		}
        public int ExportCount()
		{
			return ExportCount("*");
			//			string s = Vit.GetScalar("SELECT COUNT(File_Id) AS Count_Ready_To_Send " +
			//					   "FROM (SELECT DISTINCT EDI10005.File_Id " +
			//                       "FROM EDI10005 INNER JOIN dbo.EDI20000 " + 
			//					   "ON dbo.EDI10005.File_Id = dbo.EDI20000.File_Id) DERIVEDTBL");
			//			
			//			if(s != null && s.Trim() != "")
			//				count = int.Parse(s);
		}
		public int ExportCount(string tp)
		{
			return CountFiles(tp, "Outbox");
		}
		// tp = "*" for all, folder = "Inbox" or "Outbox" 
		private int CountFiles(string tp, string folder)
		{
			int count = 0;
			try	
			{
				foreach (string d in Directory.GetDirectories(_dirPath, "*Docs")) 
				{
					if(PathName(d).Length > 4)
					{
						foreach (string sd in Directory.GetDirectories(d, "*" + folder)) 
						{
                            if (tp == "*")
                            {                               
                                string[] files = Directory.GetFiles(sd);
                                foreach (string path in files)
                                {
                                    // Remove file from the select location.
                                    if (!path.Contains(".scc"))
                                    {
                                        count++;
                                    }
                                }    

                                //count += Directory.GetFiles(sd).Length;
                            }
                            else
                            {
                                string[] split = sd.Split(new char[] { '\\', '/' });
                                if (split.Length > 1)
                                {
                                    string s = split[split.Length - 2];
                                    if (tp == s.Replace("Docs", "").ToUpper())
                                    {
                                        int fcount = 0;
                                        string[] files = Directory.GetFiles(sd);
                                        foreach (string path in files)
                                        {
                                            // Remove file from the select location.
                                            if (!path.Contains(".scc"))
                                            {
                                                fcount++;
                                            }
                                        }
                                        return fcount;

                                        //int fcount = Directory.GetFiles(sd).Length;
                                        //return fcount;
                                    }
                                }
                            }                            
						}
					}
				}
			}
			catch {}
			return count;
		}

		public bool Import() 
		{
			bool status = true;
			try	
			{
				foreach (string d in Directory.GetDirectories(_dirPath, "*Docs")) 
				{
					string dname = PathName(d);
					if(dname.Length > 4)
					{
						string TpId = dname.Substring(0, dname.Length - 4).ToUpper();
						foreach (string sd in Directory.GetDirectories(d, "*Inbox")) 
						{
							foreach (string f in Directory.GetFiles(sd)) 
							{
								if(!UploadFile(f, TpId))
									status = false;
							}
						}
					}
				}
			}
			catch
			{
				status = false;
			}
			return status;
		}

		public ArrayList Export(ArrayList al) 
		{
			ArrayList statusArray = new ArrayList();
			foreach(Pair p in al)
			{
				bool status = true;
				string fileId = p.First.ToString();
				string folder = GetTpFolder(p.Second.ToString());
				if(folder != "")
				{
					string fullPath = _dirPath + "\\" + folder + "\\Outbox\\";
					
					string sql = "SELECT * FROM EDI20000 WHERE File_Id = " + fileId;
					CreateFileFromImage	file = new CreateFileFromImage(sql, "File_Name", "File_Size", "File_Data", fullPath, null, false);
						
					if (file == null || file.Path == null || !File.Exists(file.Path))
						status = false;
				}
				else
					status = false;
				statusArray.Add(status);
			}
			return statusArray;
		}

		private bool UploadFile(string path, string TpId)
		{
			bool delFlag = true;
			FileStream fs = null;
			try
			{
				string fname  = PathName(path);
				
				fs = File.Open(path, FileMode.Open);
				int len = (int) fs.Length;
				if (len == 0) 
					return false;
				
				byte[] bytContent = new byte[len]; 
				fs.Read(bytContent, 0, len);
					
				SqlCommand cmd = new SqlCommand();
				cmd.CommandText = "INSERT INTO EDI10000 (Tp_Id, File_Name, File_Size, File_Data, Content_Type) VALUES (@Tp_Id, @File_Name, @File_Size, @File_Data, @Content_Type)";
				cmd.Parameters.Add("@Tp_Id",        SqlDbType.VarChar,  10,          "Tp_Id");
				cmd.Parameters.Add("@File_Name",    SqlDbType.NVarChar,  255,        "File_Name");
				cmd.Parameters.Add("@File_Size",    SqlDbType.Real,      4,          "File_Size");
				cmd.Parameters.Add("@File_Data",    SqlDbType.VarBinary, 2147483647, "File_Data");
				cmd.Parameters.Add("@Content_Type", SqlDbType.NVarChar,  30,         "Content_Type");

				cmd.Parameters["@Tp_Id"].Value = TpId;
				cmd.Parameters["@File_Name"].Value = fname;
				cmd.Parameters["@File_Size"].Value = len;
				cmd.Parameters["@File_Data"].Value = bytContent;
				cmd.Parameters["@Content_Type"].Value = "text/plain";
				if(!Vit.UpdateDB(cmd))
					delFlag = false;
			}
			catch
			{
				delFlag = false;
			}
			finally
			{
				if(fs != null)
					fs.Close();
			}
			if(delFlag)
				return DeleteFile(path);
			else
				return false;
		}
		
		private string PathName(string path)
		{
			string[] s = path.Split(new char[]{'\\','/'});
			if(s.Length > 0)
				return s[s.Length - 1].Trim();
			return "";
		}
		
		private bool DeleteFile(string path)
		{
			bool status = true;
			try
			{ 
				if(File.Exists(path))
					File.Delete(path);
				else
					status = false;
			}
			catch
			{
				status = false;
			}
			return status;
		}

		private string GetTpFolder(string tp)
		{
			string folder = "";
			tp = tp.Trim();
			if(tp.Length > 0)
			{
				folder = tp.Substring(0,1).ToUpper();
				if(tp.Length > 1)
					folder += tp.Substring(1).ToLower();
				folder += "Docs";
			}
			return folder;
		}

        public List<string> TradingPartnerList()
        {
            return TradingPartnerList("*", "Outbox");
        }

        private List<string> TradingPartnerList(string tp, string folder)
        {          
            List<string> TradingPartner = new List<string>();
            try
            {
                foreach (string d in Directory.GetDirectories(_dirPath, "*Docs"))
                {
                    if (PathName(d).Length > 4)
                    {
                        foreach (string sd in Directory.GetDirectories(d, "*" + folder))
                        {
                            if (tp == "*")
                            {
                                if (Directory.GetFiles(sd).Length > 0)
                                {
                                    int count = 0;
                                    string[] files = Directory.GetFiles(sd);
                                    foreach (string path in files)
                                    {
                                        // Remove file from the select location.
                                        if (!path.Contains(".scc"))
                                        {
                                            count++;
                                        }
                                    }                                        

                                    string tPartner = d.Substring(d.LastIndexOf('\\')+1).Replace("Docs", "").ToUpper();
                                    tPartner = tPartner + " (" + count + ")";
                                    TradingPartner.Add(tPartner);
                                }                               
                            }
                            else
                            {                                
                                if (Directory.GetFiles(sd).Length > 0)
                                {
                                    int count = 0;
                                    string[] files = Directory.GetFiles(sd);
                                    foreach (string path in files)
                                    {
                                        // Remove file from the select location.
                                        if (!path.Contains(".scc"))
                                        {
                                            count++;
                                        }
                                    }     

                                    string tPartner = d.Substring(d.LastIndexOf('\\') + 1).Replace("Docs", "").ToUpper();
                                    tPartner = tPartner + " (" + count + ")";
                                    TradingPartner.Add(tPartner);
                                }  
                            }
                        }
                    }
                }
            }
            catch { }
            return TradingPartner;
        }

        public bool DeleteFiles(string tp,string process)
        {
            return DeleteFiles(tp, "Outbox", process);
        }
        private bool DeleteFiles(string tp, string folder,string process)
        {
            bool IsDelete = false;
            try
            {
                foreach (string d in Directory.GetDirectories(_dirPath, "*Docs"))
                {
                    if (PathName(d).Length > 4)
                    {
                        foreach (string sd in Directory.GetDirectories(d, "*" + folder))
                        {
                            string[] split = sd.Split(new char[] { '\\', '/' });
                            if (split.Length > 1)
                            {
                                string s = split[split.Length - 2];
                                if (tp == s.Replace("Docs", "").ToUpper())
                                {
                                    if (Directory.Exists(sd))
                                    {
                                        // Get the list of files in the folder
                                        string[] files = Directory.GetFiles(sd);
                                        if (files.Length > 0)
                                        {
                                            foreach (string path in files)
                                            {
                                                if (File.Exists(path))
                                                {
                                                    string shipper_Number = string.Empty;

                                                    using (StreamReader file = new StreamReader(path))
                                                    {
                                                        int counter = 0;
                                                        string ln;                                                        
                                                        while ((ln = file.ReadLine()) != null)
                                                        {
                                                            if (ln.IndexOf("BSN") > -1)
                                                            { 
                                                                if(ln.IndexOf("~") > -1)
                                                                {
                                                                    string[] lnlist = ln.Split('~');
                                                                    for (int i = 0; i < lnlist.Length; i++)
                                                                    {
                                                                        if (lnlist[i].IndexOf("BSN") > -1)
                                                                        {
                                                                            if (lnlist[i].IndexOf("*") > -1)
                                                                            {
                                                                                string[] objShip = lnlist[i].Split('*');
                                                                                if (objShip.Length > 2)
                                                                                    shipper_Number = objShip[2];
                                                                            }
                                                                            else if (lnlist[i].IndexOf("~") > -1)
                                                                            {
                                                                                string[] objShip = lnlist[i].Split('*');
                                                                                if (objShip.Length > 2)
                                                                                    shipper_Number = objShip[2];
                                                                            }
                                                                            else {
                                                                                shipper_Number = lnlist[i+2];
                                                                            }
                                                                            break;
                                                                        }
                                                                        else if (lnlist[i].IndexOf("REF") > -1)
                                                                        {
                                                                            if (lnlist[i].IndexOf("*") > -1)
                                                                            {
                                                                                string[] objShip = lnlist[i].Split('*');
                                                                                if (objShip.Length > 2)
                                                                                    shipper_Number = objShip[2];
                                                                            }
                                                                            else if (lnlist[i].IndexOf("~") > -1)
                                                                            {
                                                                                string[] objShip = lnlist[i].Split('*');
                                                                                if (objShip.Length > 2)
                                                                                    shipper_Number = objShip[2];
                                                                            }
                                                                            else
                                                                            {
                                                                                shipper_Number = lnlist[i + 2];
                                                                            }
                                                                            break;
                                                                        }
                                                                    }
                                                                }
                                                                else if (ln.IndexOf("*") > -1)
                                                                {
                                                                    string[] lnlist = ln.Split('*');
                                                                    for (int i = 0; i < lnlist.Length; i++)
                                                                    {
                                                                        if (lnlist[i].IndexOf("BSN") > -1)
                                                                        {
                                                                            if (lnlist[i].IndexOf("*") > -1)
                                                                            {
                                                                                string[] objShip = lnlist[i].Split('*');
                                                                                if (objShip.Length > 2)
                                                                                    shipper_Number = objShip[2];
                                                                            }
                                                                            else if (lnlist[i].IndexOf("~") > -1)
                                                                            {
                                                                                string[] objShip = lnlist[i].Split('*');
                                                                                if (objShip.Length > 2)
                                                                                    shipper_Number = objShip[2];
                                                                            }
                                                                            else {
                                                                                shipper_Number = lnlist[i + 2];
                                                                            }
                                                                            break;
                                                                        }
                                                                        else if (lnlist[i].IndexOf("REF") > -1)
                                                                        {
                                                                            if (lnlist[i].IndexOf("*") > -1)
                                                                            {
                                                                                string[] objShip = lnlist[i].Split('*');
                                                                                if (objShip.Length > 2)
                                                                                    shipper_Number = objShip[2];
                                                                            }
                                                                            else if (lnlist[i].IndexOf("~") > -1)
                                                                            {
                                                                                string[] objShip = lnlist[i].Split('*');
                                                                                if (objShip.Length > 2)
                                                                                    shipper_Number = objShip[2];
                                                                            }
                                                                            else
                                                                            {
                                                                                shipper_Number = lnlist[i + 2];
                                                                            }
                                                                            break;
                                                                        }
                                                                    }
                                                                }
                                                            }
                                                            if (ln.IndexOf("REF") > -1 && string.IsNullOrEmpty(shipper_Number))
                                                            {
                                                                if (ln.IndexOf("~") > -1)
                                                                {
                                                                    string[] lnlist = ln.Split('~');
                                                                    for (int i = 0; i < lnlist.Length; i++)
                                                                    {
                                                                        if (lnlist[i].IndexOf("BSN") > -1)
                                                                        {
                                                                            if (lnlist[i].IndexOf("*") > -1)
                                                                            {
                                                                                string[] objShip = lnlist[i].Split('*');
                                                                                if (objShip.Length > 2)
                                                                                    shipper_Number = objShip[2];
                                                                            }
                                                                            else if (lnlist[i].IndexOf("~") > -1)
                                                                            {
                                                                                string[] objShip = lnlist[i].Split('*');
                                                                                if (objShip.Length > 2)
                                                                                    shipper_Number = objShip[2];
                                                                            }
                                                                            else {
                                                                                shipper_Number = lnlist[i + 2];
                                                                            }
                                                                            break;
                                                                        }
                                                                        else if (lnlist[i].IndexOf("REF") > -1)
                                                                        {
                                                                            if (lnlist[i].IndexOf("*") > -1)
                                                                            {
                                                                                string[] objShip = lnlist[i].Split('*');
                                                                                if (objShip.Length > 2)
                                                                                    shipper_Number = objShip[2];
                                                                            }
                                                                            else if (lnlist[i].IndexOf("~") > -1)
                                                                            {
                                                                                string[] objShip = lnlist[i].Split('*');
                                                                                if (objShip.Length > 2)
                                                                                    shipper_Number = objShip[2];
                                                                            }
                                                                            else
                                                                            {
                                                                                shipper_Number = lnlist[i + 2];
                                                                            }
                                                                            break;
                                                                        }
                                                                    }
                                                                }
                                                                else if (ln.IndexOf("*") > -1)
                                                                {
                                                                    string[] lnlist = ln.Split('*');
                                                                    for (int i = 0; i < lnlist.Length; i++)
                                                                    {
                                                                        if (lnlist[i].IndexOf("BSN") > -1)
                                                                        {
                                                                            if (lnlist[i].IndexOf("*") > -1)
                                                                            {
                                                                                string[] objShip = lnlist[i].Split('*');
                                                                                if (objShip.Length > 2)
                                                                                    shipper_Number = objShip[2];
                                                                            }
                                                                            else if (lnlist[i].IndexOf("~") > -1)
                                                                            {
                                                                                string[] objShip = lnlist[i].Split('*');
                                                                                if (objShip.Length > 2)
                                                                                    shipper_Number = objShip[2];
                                                                            }
                                                                            else {
                                                                                shipper_Number = lnlist[i + 2];
                                                                            }
                                                                            break;
                                                                        }
                                                                        else if (lnlist[i].IndexOf("REF") > -1)
                                                                        {
                                                                            if (lnlist[i].IndexOf("*") > -1)
                                                                            {
                                                                                string[] objShip = lnlist[i].Split('*');
                                                                                if (objShip.Length > 2)
                                                                                    shipper_Number = objShip[2];
                                                                            }
                                                                            else if (lnlist[i].IndexOf("~") > -1)
                                                                            {
                                                                                string[] objShip = lnlist[i].Split('*');
                                                                                if (objShip.Length > 2)
                                                                                    shipper_Number = objShip[2];
                                                                            }
                                                                            else
                                                                            {
                                                                                shipper_Number = lnlist[i + 2];
                                                                            }
                                                                            break;
                                                                        }
                                                                    }
                                                                }
                                                            }
                                                        }
                                                        file.Close();

                                                    }
                                                    if (!string.IsNullOrEmpty(shipper_Number) && process.ToLower() == "810")
                                                    {
                                                        try
                                                        {
                                                            if (tp.Trim().ToUpper() == "TOYOTA")
                                                            {
                                                                string query1 = @"if not exists(select 1 from EDI10020 where Shipper_Num = " + shipper_Number + ")" +
    "begin " +
        " INSERT INTO EDI10020( Shipper_Num,Invoice_Num,Ship_Date,Supplier,Bol_Num,Cust_Code,Cust_Name,Cust_Addr1,Cust_Addr2,Cust_City,Cust_State,Cust_Zip_Code," +
    "Ship_To,Cust_Ship_To_Name,Cust_Ship_To_Addr1,Cust_Ship_To_Addr2,Cust_Ship_To_City,Cust_Ship_To_State,Cust_Ship_To_Zip_Code," +
    "Container_Weight,Total_Containers,Total_Gross_Weight,Sales_Tax,Freight,Handling,Setup_Charge,Sub_Total,Other,Total,Lines,Ship_Code,Total_Prim_Containers," +
    "Total_Sec_Containers,Bol_Msg_Cd,Asn_Flag,Asn_Supplier,Asn_Pickup,Asn_Deliver,Abbr_Plt_Name,Consignee_Code,Consigned_To,Delvr_Name,Delvr_Addr1,Delvr_Addr2," +
    "Delvr_Addr3,Consolidate,Aiag_Asn_Flag,Ship_Method,Ship_Method_Desc,Asn_Plant,Prt_Shipper,Prt_Bol,Prt_Invoice,Prt_Export_Paper,Send_Asn,Export_Paper," +
    "Premium_Trans,Window_Time,Depart_Time,Pool_Point,Dealer_Direct,Dealer_Order_Num,Dealer_Code,Carrier_Pro_Num,Broker_Carrier,Broker_Scac_Code,Trailer_Num," +
    "Airbill_Tracking_Num,Dock_Code,Line_Feed,Kanban,Plant_Code,Final_Dest,Mixed_Master_Serial_Num,Aetc_Num,Aetc_Code,Payment_Method,Order_Num,Delivery_Arrival_Date," +
    "Delivery_Arrival_Time,File_Id,Ready_To_Send,Create_Trans_Set,Equipment_Code,Service_Plant,Sli_Number,Draw_Rev_Num,Tracking_Number,Valid_Ship_To,Seal_Number," +
    "Cust_Ref_No,Purp_Code,Orig_Asn_Date,Orig_Asn_Time,Shipment_Id,Tp_Id,Third_Party_Destination)" +
    " SELECT Shipper_Num,Invoice_Num,Ship_Date,Supplier,Bol_Num,Cust_Code,Cust_Name,Cust_Addr1,Cust_Addr2,Cust_City,Cust_State,Cust_Zip_Code," +
    "Ship_To,Cust_Ship_To_Name,Cust_Ship_To_Addr1,Cust_Ship_To_Addr2,Cust_Ship_To_City,Cust_Ship_To_State,Cust_Ship_To_Zip_Code," +
    "Carrier_Addr1,Carrier_Addr2,Ship_Via_Code,Ship_Via_Desc,Term_Code,Term_Desc,Mfg_Source,Asn_Destination,Asn_Mode,Source," +
    "Container_Weight,Total_Containers,Total_Gross_Weight,Sales_Tax,Freight,Handling,Setup_Charge,Sub_Total,Other,Total,Lines,Ship_Code,Total_Prim_Containers," +
    "Total_Sec_Containers,Bol_Msg_Cd,Asn_Flag,Asn_Supplier,Asn_Pickup,Asn_Deliver,Abbr_Plt_Name,Consignee_Code,Consigned_To,Delvr_Name,Delvr_Addr1,Delvr_Addr2," +
    "Delvr_Addr3,Consolidate,Aiag_Asn_Flag,Ship_Method,Ship_Method_Desc,Asn_Plant,Prt_Shipper,Prt_Bol,Prt_Invoice,Prt_Export_Paper,Send_Asn,Export_Paper," +
    "Premium_Trans,Window_Time,Depart_Time,Pool_Point,Dealer_Direct,Dealer_Order_Num,Dealer_Code,Carrier_Pro_Num,Broker_Carrier,Broker_Scac_Code,Trailer_Num," +
    "Airbill_Tracking_Num,Dock_Code,Line_Feed,Kanban,Plant_Code,Final_Dest,Mixed_Master_Serial_Num,Aetc_Num,Aetc_Code,Payment_Method,Order_Num,Delivery_Arrival_Date," +
    "Delivery_Arrival_Time,File_Id,Ready_To_Send,Create_Trans_Set,Equipment_Code,Service_Plant,Sli_Number,Draw_Rev_Num,Tracking_Number,Valid_Ship_To,Seal_Number," +
    "Cust_Ref_No,Purp_Code,Orig_Asn_Date,Orig_Asn_Time,Shipment_Id,Tp_Id,Third_Party_Destination FROM EDI10030 WHERE Shipper_Num = " + shipper_Number + " end";

                                                                string query2 = @"if not exists (select 1 from EDI10025 WHERE Shipper_Num = " + shipper_Number + ")" +
    "begin " +
        " INSERT INTO EDI10025( Shipper_Num,Line_Num,Item_Code,Po_No,Part_Number,Part_Desc,Cum_Shipped,Gross_Weight,Qty_Shipped,Unit_Price,Extension,Num_Prim_Containers,Prim_Container_Code," +
    "Prim_Container_Desc,Prim_Container_Weight,Num_Sec_Containers,Sec_Container_Code,Sec_Container_Desc,Sec_Container_Weight,Uom,Unit_Cost,Salesman_Comm,Sales_Rep," +
    "Heat_Number,Lot_Number,Warehouse_Code,Deviation_Num,Invoice_Num,Loose_Container,Handling_Charge,Setup_Charge,Job_Code,Model_Year,Eng_Change,Misc_Charges," +
    "Clause_No1,Charge_Amt1,Clause_No2,Charge_Amt2,Clause_No3,Charge_Amt3,Ipp_Reason_Cd1,Ipp_Tag_No1,Ipp_Reason_Cd2,Ipp_Tag_No2,Sort_Tag_No1,Sort_Tag_No2,Pallet_Serial_No," +
    "Cntr_Serial_No,Sellers_Lot_No,Valid_Part_Number,Valid_Qty_Shipped,Valid_Eng_Change,Valid_Batch_No) " +
    " SELECT Shipper_Num,Line_Num,Item_Code,Po_No,Part_Number,Part_Desc,Cum_Shipped,Gross_Weight,Qty_Shipped,Unit_Price,Extension,Num_Prim_Containers,Prim_Container_Code," +
    "Prim_Container_Desc,Prim_Container_Weight,Num_Sec_Containers,Sec_Container_Code,Sec_Container_Desc,Sec_Container_Weight,Uom,Unit_Cost,Salesman_Comm,Sales_Rep," +
    "Heat_Number,Lot_Number,Warehouse_Code,Deviation_Num,Invoice_Num,Loose_Container,Handling_Charge,Setup_Charge,Job_Code,Model_Year,Eng_Change,Misc_Charges," +
    "Clause_No1,Charge_Amt1,Clause_No2,Charge_Amt2,Clause_No3,Charge_Amt3,Ipp_Reason_Cd1,Ipp_Tag_No1,Ipp_Reason_Cd2,Ipp_Tag_No2,Sort_Tag_No1,Sort_Tag_No2,Pallet_Serial_No," +
    "Cntr_Serial_No,Sellers_Lot_No,Valid_Part_Number,Valid_Qty_Shipped,Valid_Eng_Change,Valid_Batch_No FROM EDI10035 WHERE Shipper_Num =" + shipper_Number + " end";



                                                                if (Vit.UpdateDB(query1))
                                                                {
                                                                    Vit.UpdateDB(query2);

                                                                    Vit.UpdateDB("DELETE FROM EDI10035 WHERE Shipper_Num = " + shipper_Number);

                                                                    Vit.UpdateDB("DELETE FROM EDI10030 WHERE Shipper_Num = " + shipper_Number);
                                                                }

                                                                string strviewquery = @"if not exists(select 1 from EDI1002V where Shipper_Num = " + shipper_Number + ")" +
    "begin" +
        "INSERT INTO EDI1002V( Shipper_Num,Ship_Date,Cust_Code,Ship_To,File_Id,File_Name,File_Size,Create_Date,Ready_To_Send,Tp_Id)" +
        "SELECT Shipper_Num,Ship_Date,Cust_Code,Ship_To,File_Id,File_Name,File_Size,Create_Date,Ready_To_Send,Tp_Id FROM EDI1003V WHERE Shipper_Num =" + shipper_Number + " end";

                                                                if (Vit.UpdateDB(strviewquery))
                                                                {
                                                                    Vit.UpdateDB("DELETE FROM EDI1003V WHERE Shipper_Num = " + shipper_Number);
                                                                }
                                                            }
                                                        }
                                                        catch (Exception ex)
                                                        { 
                                                        
                                                        }
                                                    }
                                                    else if (!string.IsNullOrEmpty(shipper_Number) && process.ToLower() != "810")
                                                    {                                                        
                                                        try
                                                        {                                                            
                                                            
                                                            string query1 = @"if not exists(select 1 from EDI10005 where Shipper_Num = "+shipper_Number+")"+
"begin "+
	" INSERT INTO EDI10005( Shipper_Num,Invoice_Num,Ship_Date,Supplier,Bol_Num,Cust_Code,Cust_Name,Cust_Addr1,Cust_Addr2,Cust_City,Cust_State,Cust_Zip_Code,Ship_To,Cust_Ship_To_Name,Cust_Ship_To_Addr1,Cust_Ship_To_Addr2,Cust_Ship_To_City,Cust_Ship_To_State,Cust_Ship_To_Zip_Code,Carrier_Addr1,Carrier_Addr2,Ship_Via_Code,Ship_Via_Desc,Term_Code,Term_Desc,Mfg_Source,Asn_Destination,Asn_Mode,Source,Container_Weight,Total_Containers,Total_Gross_Weight,Sales_Tax,Freight,Handling,Setup_Charge,Sub_Total,Other,Total,Lines,Ship_Code,Total_Prim_Containers,Total_Sec_Containers,Bol_Msg_Cd,Asn_Flag,Asn_Supplier,Asn_Pickup,Asn_Deliver,Abbr_Plt_Name,Consignee_Code,Consigned_To,Delvr_Name,Delvr_Addr1,Delvr_Addr2,Delvr_Addr3,Consolidate, "+
" Aiag_Asn_Flag,Ship_Method,Ship_Method_Desc,Asn_Plant,Prt_Shipper,Prt_Bol,Prt_Invoice,Prt_Export_Paper,Send_Asn,Export_Paper,Premium_Trans,Window_Time,Depart_Time,Pool_Point,Dealer_Direct,Dealer_Order_Num,Dealer_Code,Carrier_Pro_Num,Broker_Carrier,Broker_Scac_Code,Trailer_Num,Airbill_Tracking_Num,Dock_Code,Line_Feed,Kanban,Plant_Code,Final_Dest,Mixed_Master_Serial_Num,Aetc_Num,Aetc_Code,Payment_Method,Order_Num,Delivery_Arrival_Date,Delivery_Arrival_Time,File_Id,Ready_To_Send,Create_Trans_Set,Equipment_Code,Service_Plant,Sli_Number,Draw_Rev_Num,Tracking_Number,Valid_Ship_To,Seal_Number,Cust_Ref_No,Purp_Code,Orig_Asn_Date,Orig_Asn_Time,Shipment_Id,Tp_Id,Third_Party_Destination )"+ 
" SELECT Shipper_Num,Invoice_Num,Ship_Date,Supplier,Bol_Num,Cust_Code,Cust_Name,Cust_Addr1,Cust_Addr2,Cust_City,Cust_State,Cust_Zip_Code,Ship_To,Cust_Ship_To_Name,Cust_Ship_To_Addr1,Cust_Ship_To_Addr2,Cust_Ship_To_City,Cust_Ship_To_State,Cust_Ship_To_Zip_Code,Carrier_Addr1,Carrier_Addr2,Ship_Via_Code,Ship_Via_Desc,Term_Code,Term_Desc,Mfg_Source,Asn_Destination,Asn_Mode,Source,Container_Weight,Total_Containers,Total_Gross_Weight,Sales_Tax,Freight,Handling,Setup_Charge,Sub_Total,Other,Total,Lines,Ship_Code,Total_Prim_Containers,Total_Sec_Containers,Bol_Msg_Cd,Asn_Flag,Asn_Supplier,Asn_Pickup,Asn_Deliver,Abbr_Plt_Name,Consignee_Code,Consigned_To,Delvr_Name,Delvr_Addr1,Delvr_Addr2, "+
" 2024Delvr_Addr3,Consolidate,Aiag_Asn_Flag,Ship_Method,Ship_Method_Desc,Asn_Plant,Prt_Shipper,Prt_Bol,Prt_Invoice,Prt_Export_Paper,Send_Asn,Export_Paper,Premium_Trans,Window_Time,Depart_Time,Pool_Point,Dealer_Direct,Dealer_Order_Num,Dealer_Code,Carrier_Pro_Num,Broker_Carrier,Broker_Scac_Code,Trailer_Num,Airbill_Tracking_Num,Dock_Code,Line_Feed,Kanban,Plant_Code,Final_Dest,Mixed_Master_Serial_Num,Aetc_Num,Aetc_Code,Payment_Method,Order_Num,Delivery_Arrival_Date,Delivery_Arrival_Time,File_Id,Ready_To_Send,Create_Trans_Set,Equipment_Code,Service_Plant,Sli_Number,Draw_Rev_Num,Tracking_Number,Valid_Ship_To,Seal_Number,Cust_Ref_No,Purp_Code,Orig_Asn_Date,Orig_Asn_Time,Shipment_Id,Tp_Id,Third_Party_Destination FROM EDI10006 WHERE Shipper_Num = "+shipper_Number+" end";
                                                            string query2 = @"if not exists (select 1 from EDI10010 WHERE Shipper_Num = "+shipper_Number+")"+
"begin "+
	" INSERT INTO EDI10010( Shipper_Num,Line_Num,Item_Code,Po_No,Part_Number,Part_Desc,Cum_Shipped,Gross_Weight,Qty_Shipped,Unit_Price,Extension,Num_Prim_Containers,Prim_Container_Code,Prim_Container_Desc,Prim_Container_Weight,Num_Sec_Containers,Sec_Container_Code,Sec_Container_Desc,Sec_Container_Weight,Uom,Unit_Cost,Salesman_Comm,Sales_Rep,Heat_Number,Lot_Number,Warehouse_Code,Deviation_Num,Invoice_Num,Loose_Container,Handling_Charge,Setup_Charge,Job_Code,Model_Year,Eng_Change,Misc_Charges,Clause_No1,Charge_Amt1,Clause_No2,Charge_Amt2,Clause_No3,Charge_Amt3,Ipp_Reason_Cd1, "+
" Ipp_Tag_No1,Ipp_Reason_Cd2,Ipp_Tag_No2,Pallet_Fixed_Asset_Tag,Cntnr_Fixed_Asset_Tag,Pallet_Serial_No,Cntr_Serial_No,Sellers_Lot_No,Valid_Part_Number,Valid_Qty_Shipped,Valid_Eng_Change,Valid_Batch_No ) "+
" SELECT Shipper_Num,Line_Num,Item_Code,Po_No,Part_Number,Part_Desc,Cum_Shipped,Gross_Weight,Qty_Shipped,Unit_Price,Extension,Num_Prim_Containers,Prim_Container_Code,Prim_Container_Desc,Prim_Container_Weight,Num_Sec_Containers,Sec_Container_Code,Sec_Container_Desc,Sec_Container_Weight,Uom,Unit_Cost,Salesman_Comm,Sales_Rep,Heat_Number,Lot_Number,Warehouse_Code,Deviation_Num,Invoice_Num,Loose_Container,Handling_Charge,Setup_Charge,Job_Code,Model_Year,Eng_Change,Misc_Charges,Clause_No1,Charge_Amt1,Clause_No2,Charge_Amt2,Clause_No3,Charge_Amt3,Ipp_Reason_Cd1,Ipp_Tag_No1, "+
" Ipp_Reason_Cd2,Ipp_Tag_No2,Pallet_Fixed_Asset_Tag,Cntnr_Fixed_Asset_Tag,Pallet_Serial_No,Cntr_Serial_No,Sellers_Lot_No,Valid_Part_Number,Valid_Qty_Shipped,Valid_Eng_Change,Valid_Batch_No FROM EDI10011 WHERE Shipper_Num ="+ shipper_Number+" end";

                                                            if (Vit.UpdateDB(query1))
                                                            {
                                                                Vit.UpdateDB(query2);

                                                                Vit.UpdateDB("DELETE FROM EDI10011 WHERE Shipper_Num = " + shipper_Number);

                                                                Vit.UpdateDB("DELETE FROM EDI10006 WHERE Shipper_Num = " + shipper_Number);
                                                            }
                                                            
                                                        }
                                                        catch (Exception ex)
                                                        {                                                           
                                                            ObjMasterClass.WriteLogToFile(ex);
                                                        }
                                                    }
                                                    
                                                    // Remove file from the select location.
                                                    IsDelete = DeleteFile(path);
                                                }
                                            }
                                        }
                                        else
                                            IsDelete = true;
                                                                              
                                    }
                                    
                                }
                            }
                        }
                    }
                }
            }
            catch {
                return false;
            }
            return IsDelete;
        }

	}
}
