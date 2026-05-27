using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections;
using System.Text;
using System.Web.UI;
using System.IO;
using System.Globalization;
using FrontOffice.Components;
using System.Collections.Generic;

namespace FrontOffice.Edi.Components
{
	/// <summary>
	/// Summary description for OutboundMapProcess.
	/// </summary>

    public class OutboundMapProcess
	{
        private string ediIntgr = "";
        
		private SqlConnection cn;
		
		private string       _tpId;
		private string       _version;
		private string       _transSetId;
		private string       _shipperNum;
		private ArrayList    _map;
		private DataSet      _dataFiles;
		
		private string       _separator;
		private long         _tsetCtlNo;
		private long         _funcGrpCtlNo;
		private int          _numOfSeg;
		private string       _intchgHdrType;
		private string       _authQual;  
		private string       _authInfo;
		private string		 _secQual;
		private string		 _secInfo;
		private string	     _ourIntchgIdQual;
		private string		 _ourIntchgId;
		private string		 _theirIntchgIdQual;
		private string		 _theirIntchgId;
		private string       _segTerm;
		private string       _outboundFileName;
		private string		 _intchgStdId;
		private string       _intchgVersion;
		private string       _intchgCtlNo;
		private string		 _ackReq;
		private string		 _statusInd;
		private string		 _subElemSep;
		private string       _funcIdCode;
		private DateTime     _createDateTime;
		private string       _respAgencyCode;
		private int			 _GSGEcount;
		private int			 _STSEcount;
		private int          _UNBUNZcont;
		private string       _hdrName;
		private string       _dtlName;
        private string       _keyFilter;
		private int          _hashTotal;
		private int          _tsetCtlNoLen;
		private int          _intchgCtlNoLen;
		private int          _noOfIncGrps;
		private int          _dataIntchgCtlNo;
		private string       _dataIntchgDate;
        
        private DateTime     _shipDate;                 // sam new 10/11/2017
        ArrayList alhdr = new ArrayList();              // sam new 7/20/2020 FOR Chrysler Consolidate w/AETC Num
        private string bolnum;
	
		public event OutboundMapRowEventHandler RowCreated;
		
		public OutboundMapProcess() :
			this ("", "", "", "")
		{}
	
		public OutboundMapProcess(string tpId, string version, string transSetId, string shipperNum)
		{
			cn = new SqlConnection(System.Configuration.ConfigurationSettings.AppSettings["cn.ConnectionString"]);
			Separator         = "7E"; // ~ default
			SegTerm           = "0A";
			TpId              = tpId;
			Version           = version;
			TransSetId        = transSetId;
			ShipperNum        = shipperNum;
			DataFiles         = new DataSet();
			TsetCtlNo         = 1;
			FuncGrpCtlNo	   = 1;
			IntchgHdrType     = "ISA";
			AuthQual		  = "00";
			AuthInfo		  = string.Format("{0,10}", "");
			SecQual			  = "00";
			SecInfo			  = string.Format("{0,10}", "");
			OurIntchgIdQual   = "ZZ";
			OurIntchgId       = string.Format("{0,15}", "");
			TheirIntchgIdQual = "ZZ";
			TheirIntchgId     = string.Format("{0,15}", "");
			IntchgStdId       = "U";
			IntchgVersion     = "";
			IntchgCtlNo       = "1"; 
			AckReq			  = "";
			StatusInd		  = "";
			SubElemSep		  = "3A";
			FuncIdCode		  = "";
			RespAgencyCode    = "";
			OutboundFileName  = "OUTFILE";
			CreateDateTime    = DateTime.Now;
			NumOfSeg          = 0;
			GSGEcount		  = 0;
			STSEcount		  = 0;
			HashTotal        = 0;
			TsetCtlNoLen     = -1;
			IntchgCtlNoLen   = -1;
			NoOfIncGrps      = -1;
			DataIntchgCtlNo  = -1;
			DataIntchgDate   = "YYMMDD";
            HdrName = "";
            DtlName = "";
            KeyFilter = "";
        }
	
		public string Separator
		{
			get {return _separator;}
			set 
			{
				if(value != null && value.Trim() != "")
				{
					byte es      = Convert.ToByte(value.Trim(), 16);		// base 16
					char cc      = Convert.ToChar(es);
					_separator   = Convert.ToString(cc);
				}
			}		
		}
		public string SegTerm
		{
			get {return _segTerm;}
			set 
			{
				if(value != null && value.Trim() != "")
				{
					byte es   = Convert.ToByte(value.Trim(), 16);		// base 16
					char cc   = Convert.ToChar(es);
					_segTerm   = Convert.ToString(cc);
				}
			}		
		}
		public string SubElemSep
		{
			get {return _subElemSep;}
			set 
			{
				if(value != null && value.Trim() != "")
				{
					byte es     = Convert.ToByte(value.Trim(), 16);		// base 16
					char cc     = Convert.ToChar(es);
					_subElemSep = Convert.ToString(cc);
				}
			}		
		}

		public string TpId
		{
			get {return _tpId;}
			set {_tpId = value;} 
		}
	
		public string Version
		{
			get {return _version;}
			set {_version = value;} 
		}
	
		public string TransSetId
		{
			get {return _transSetId;}
			set {_transSetId = value;} 
		}
	
		public string ShipperNum
		{
			get {return _shipperNum;}
			set {_shipperNum = value;} 
		}

		public string MapName
		{
			get { return (this.IntchgHdrType == "UNB")?"EDI40016":"EDI40015";}
		}

		public long   TsetCtlNo
		{
			get {return _tsetCtlNo;}
			set {_tsetCtlNo = value;} 
		}
		public long   FuncGrpCtlNo
		{
			get {return _funcGrpCtlNo;}
			set {_funcGrpCtlNo = value;} 
		}
		public int    NumOfSeg
		{
			get {return _numOfSeg;}
			set {_numOfSeg = value;} 
		}
		public string IntchgHdrType
		{
			get {return _intchgHdrType;}
			set 
			{
				if (value != null)
					_intchgHdrType = value;
			}
		}
		public string AuthQual
		{
			get {return _authQual;}
			set 
			{
				if (value != null)
					_authQual = string.Format("{0,-2}", value);
			}
		}
		public string AuthInfo
		{
			get {return _authInfo;}
			set
			{
				if (value != null)
					_authInfo = string.Format("{0,-10}", value);

			}
		}
		public string SecQual
		{
			get {return _secQual;}
			set 
			{
				if (value != null)
					_secQual = string.Format("{0,-2}", value);
			}
		}
		public string SecInfo
		{
			get {return _secInfo;}
			set
			{
				if (value != null)
					_secInfo = string.Format("{0,-10}", value);
			}
		}
		
		public string OurIntchgIdQual
		{
			get {return _ourIntchgIdQual;}
			set 
			{
				if (value != null)
					_ourIntchgIdQual = string.Format("{0,-2}", value);
			}
		}
		public string OurIntchgId
		{
			get {return _ourIntchgId;}
			set
			{
				if (value != null)
					_ourIntchgId = string.Format("{0,-15}", value);

			}
		}
		public string TheirIntchgIdQual
		{
			get {return _theirIntchgIdQual;}
			set 
			{
				if (value != null)
					_theirIntchgIdQual = string.Format("{0,-2}", value);
			}
		}
		public string TheirIntchgId
		{
			get {return _theirIntchgId;}
			set
			{
				if (value != null)
					_theirIntchgId = string.Format("{0,-15}", value);
			}
		}
		public string IntchgStdId
		{
			get {return _intchgStdId;}
			set
			{
				if (value != null)
					_intchgStdId = string.Format("{0,1}", value.Trim());
			}
		}
		public string IntchgVersion
		{
			get {return _intchgVersion;}
			set
			{
				if (value != null)
					_intchgVersion = string.Format("{0,5:D5}", value.Trim());
			}
		}
		public string IntchgCtlNo
		{
			get {return _intchgCtlNo;}
			set 
			{
				if (value != null && value.Trim() != "")
					_intchgCtlNo = string.Format("{0,9:D9}", long.Parse(value.Trim()));} 
		}
		
		public string AckReq
		{
			get {return _ackReq;}
			set
			{
				if (value != null)
					_ackReq = string.Format("{0,1}", value.Trim());
			}
		}

		public string StatusInd
		{
			get {return _statusInd;}
			set
			{
				if (value != null)
					_statusInd = string.Format("{0,1}", value.Trim());
			}
		}
		
		public string FuncIdCode
		{
			get {return _funcIdCode;}
			set 
			{
				if (value != null)
					_funcIdCode = value;}
		}
		public string RespAgencyCode
		{
			get {return _respAgencyCode;}
			set 
			{
				if (value != null)
					_respAgencyCode = value;}
		}
		public DateTime CreateDateTime
		{
			get {return _createDateTime;}	
			set {_createDateTime = value;}
		}

        public DateTime ShipDate                    // sam new 10/11/2017
        {
            get { return _shipDate; }
            set { _shipDate = value; }
        }


		public string OutboundFileName
		{
			get {return _outboundFileName;}
			set 
			{
				if (value != null && value.Trim() != "")
					_outboundFileName = value.Trim();}
		}
       
        public string HdrName
        {
            get {return _hdrName;}
			set {_hdrName = value;}
        }

        public string DtlName
        {
            get {return _dtlName;}
			set {_dtlName = value;}
        }

        public string KeyFilter
        {
            get { return _keyFilter; }
            set { _keyFilter = value; }
        }
   
		public int GSGEcount
		{
			get {return _GSGEcount;}
			set {_GSGEcount = value;}
		}

		public int STSEcount
		{
			get {return _STSEcount;}
			set {_STSEcount = value;}
		}

		public int UNBUNZcount
		{
			get {return _UNBUNZcont;}
			set {_UNBUNZcont = value;}
		}

		 public int TsetCtlNoLen
		 {
			 get {return _tsetCtlNoLen;}
			 set {_tsetCtlNoLen = value;}
		 }

		 public int IntchgCtlNoLen
		 {
			 get {return _intchgCtlNoLen;}
			 set {_intchgCtlNoLen = value;}
		 }

		 public int NoOfIncGrps
		 {
			 get {return _noOfIncGrps;}
			 set {_noOfIncGrps = value;}
		 }

		 public int DataIntchgCtlNo
		 {
			 get {return _dataIntchgCtlNo;}
			 set {_dataIntchgCtlNo = value;}
		 }

		 public string DataIntchgDate
		 {
			 get {return _dataIntchgDate;}
			 set {_dataIntchgDate = value;}
		 }

//==========================================================

		public ArrayList Map
		{
			get
			{
				if(_map == null)
					_map = new ArrayList();
				return _map;
			}
			set {_map = value;}
		}	
	
		public DataSet   DataFiles
		{
			get {return _dataFiles;}
			set {_dataFiles = value;}
		}

		public int HashTotal
		{
			get {return _hashTotal;}
			set {_hashTotal = value;}
		}
		

//------------------------------ (1) called from OutManual.CreateFile -----------------------------------------------------

		public void BuildMap()
		{
			DataTable MapFile  = GetMap();              // adds mapping to table MapFile
		
			ArrayList pair_map = new ArrayList();
			int level          = 0;
		
            foreach(string area in new String[]{"H", "D", "S"})
			{
				string filter   = @"Trans_Set_Area = '" + area + @"'";
				DataRow[] rows  = MapFile.Select(filter);

				ArrayList map   = new ArrayList();
				DataRow prev_dr = null;
			
                foreach(DataRow dr in rows)                 // read mapping table 
				{
					if(map.Count > 0 && isNextSegment(prev_dr, dr))
						AddLevel(pair_map, map, level);    // adds 'map' to 'pair_map' array and clears 'map' array
														
					GetLevel(dr, ref level);

					map.Add(dr);
					prev_dr = dr;
				}
			
                if(map.Count > 0)
					AddLevel(pair_map, map, level);
			}
	
			int       index    = 0;
			ArrayList nest_map = CreateMapLevelNest(pair_map, ref index);
			this.Map           = nest_map;
		}


//-------------------------------------------------------------------------------------------------

		private void GetLevel(DataRow dr, ref int level)
		{
			string seg  = Vit.GetFieldValue(dr, "Seg_Id");
			
			if(TransSetId == "856")
			{
				string num  = Vit.GetFieldValue(dr, "Elem_Num");
				string code = Vit.GetFieldValue(dr, "Elem_Code");

                if (TpId == "HONDA" || TpId == "HONDATV" || TpId == "PLEX" || TpId == "MIDWAY" || TpId == "MINERVA" || TpId == "HYUNDAI" || TpId == "BRADFORD75" || TpId == "COVINGTON")     // SAM HYUNDAI ICI 12/17/2019
                {
                    if (seg == "HL" && num == "03" && code != "S")
                        level = 1;
                }
                else
                {
                    if (TpId == "WALMART")                      // sam added 8/18/2009 to put HL-O in header
                    {
                        if (seg == "HL" && num == "03" && code != "S" && code != "O")
                            level = 1;
                    }
                    else
                    {
                        if (seg == "HL" && num == "03" && code != "S" && code != "T")
                            level = 1;
                    }
                }

                if(seg == "CTT" || seg == "ST" || seg == "SE")
					level = 0;
			}
			if(TransSetId == "810")
			{
				if(seg == "IT1")
					level = 1;
				if(seg == "TDS" || seg == "ST" || seg == "SE")
					level = 0;
			}
            if (TransSetId == "846")
            {
                if (seg == "LIN")
                    level = 1;
                if (seg == "CTT" || seg == "ST" || seg == "SE")
                    level = 0;
            }
			if(TransSetId == "DSAD")
			{
				if(seg == "CPS")
					level = 1;
				if(seg == "CNT" || seg == "UNH" || seg == "UNT")
					level = 0;
			}
			if(TransSetId == "INVC")
			{
				if(seg == "IT1")
					level = 1;
				if(seg == "CNT" || seg == "UNH" || seg == "UNT")
					level = 0;
			}
		}


		private void AddLevel(ArrayList pair_map, ArrayList map, int level)
		{
			foreach(DataRow dr in map)
			{
				Pair p = new Pair(dr, level);
				pair_map.Add(p);
			}
			map.Clear();
		}


		private ArrayList CreateMapLevelNest(ArrayList pair_map, ref int index)
		{
			ArrayList nest_map = new ArrayList();
			int       prev_lev = -1;
			int              i;
			for(i = index; i < pair_map.Count; i ++)
			{
				Pair p = (Pair) pair_map[i];
				Object curr_map = p.First;
				int    curr_lev = Int32.Parse(p.Second.ToString());

				if(prev_lev == -1 || prev_lev == curr_lev)
				{
					nest_map.Add(new Pair(curr_map, curr_lev));
					prev_lev = curr_lev;
				}
				else
				{
					if(prev_lev > curr_lev)
						break; 
					else
					{
						nest_map.Add(new Pair(CreateMapLevelNest(pair_map, ref i), curr_lev));
						i--;
					}
				}	
			}
			index = i;
			return nest_map;
		}
		

//------------------------------ (2) called from OutManual.CreateFile ---------------------------------------------------------

		public ArrayList BindMap()
		{
			//SetShipperHeaderAndDetail(); vit

            // sam 7/25/2011 to check if EDI is Integrated with OSI or stand alone.
            ediIntgr = System.Configuration.ConfigurationSettings.AppSettings["Integrated"];
            
			DataFiles.Tables.Clear();
			DataFiles.Tables.Add(GetShipperHeader());
			DataFiles.Tables.Add(GetShipperDetail());

			ArrayList trans = new ArrayList(); 
			BindLevel(this.Map, trans);
			return trans;
		}
	

		private void SetShipperHeaderAndDetail()
		{
            if (TransSetId == "810")                // sam added '810' section new on 10/7/2014
            {
                string sql = @"SELECT Shipper_Num FROM EDI10020 WHERE Shipper_Num = " + this.ShipperNum;
                string sn = Vit.GetScalar(sql);
                if (sn != null)
                {
                    _hdrName = "EDI10020";
                    _dtlName = "EDI10025";
                }
                else
                {
                    _hdrName = "EDI10030";
                    _dtlName = "EDI10035";
                }

            }
            else
            {
                string sql = @"SELECT Shipper_Num FROM EDI10005 WHERE Shipper_Num = " + this.ShipperNum;
                string sn = Vit.GetScalar(sql);
                if (sn != null)
                {
                    _hdrName = "EDI10005";
                    _dtlName = "EDI10010";
                }
                else
                {
                    _hdrName = "EDI10006";
                    _dtlName = "EDI10011";
                }
            }
		}

		private DataTable GetMap()
		{
			string Sql;
			if(MapName == "EDI40016")
				Sql = @"SELECT Trans_Set_Area, Seq_No, Seg_Pos, Seg_Id, Elem_Num, Sub_Elem_No, Elem_Code, Table_Name, Column_Name " +
					@"FROM " + MapName + @" WHERE (Tp_Id = '" + TpId +
					@"') AND (Trans_Set_Id = '" + TransSetId + @"')";
			else
				 Sql = @"SELECT Trans_Set_Area, Seq_No, Seg_Pos, Seg_Id, Elem_Num, Elem_Code, Table_Name, Column_Name " +
					@"FROM " + MapName + @" WHERE (Tp_Id = '" + TpId +
					@"') AND (Trans_Set_Id = '" + TransSetId + @"')";
		
            DataTable dt = GetDataRecords(Sql);
			dt.TableName = MapName;
		
            return dt;
		}
	
		public DataTable GetTpId()
		{
			string Sql = @"SELECT * FROM " + "EDI00100" + " WHERE (Tp_Id = '" + TpId + @"')";
			DataTable dt = GetDataRecords(Sql);
			dt.TableName = "EDI00100";
			
			return dt;
		}
		
		private DataTable GetShipperHeader()
		{
			string Sql = @"SELECT * FROM " + _hdrName + " WHERE " + KeyFilter;
			DataTable dt = GetDataRecords(Sql);

            
            // SAM 7/20/2020 NEW Consolidated w/AETC Num ===============================================================

            bolnum = string.Empty;

            if (TpId == "CHRY" || TpId == "CHRYGS" || TpId == "CHRYAWT")
            {
                alhdr.Clear();

                       bolnum = Vit.GetFieldValue(dt.Rows[0], "Bol_Num");
                string consol = Vit.GetFieldValue(dt.Rows[0], "Consolidate");
                string aetcno = Vit.GetFieldValue(dt.Rows[0], "Aetc_Num");

                if (consol != null && consol.Length > 0 && aetcno.Length > 0)
                {
                    DataTable dthdr = Vit.GetDataRecords(@"SELECT * FROM " + _hdrName + " WHERE Bol_Num = '" + bolnum + "'");
                    if (dthdr != null && dthdr.Rows.Count > 0)
                    {
                        string shpno = "", shpto = "";

                        foreach (DataRow hdrow in dthdr.Rows)
                        {
                            shpno = Vit.GetFieldValue(hdrow, "Shipper_Num");
                            shpto = Vit.GetFieldValue(hdrow, "Asn_Destination");

                            alhdr.Add(shpno + "-" + shpto);
                        }
                    }
                }
            }

            // SAM =============================================================================
            
            dt.TableName = _hdrName;

            ShipDate = DateTime.Parse(Vit.GetFieldValue(dt.Rows[0], "Ship_Date"));

			return dt;
		}
	
//--------------------------------------------------------------------------------------------------

		private DataTable GetShipperDetail()
		{   
            string Sql = "";
            
        // SAM 7/20/2020 AETC MODS ---------------------------------------    
            string sidValues = "";      // SAM 7/20/2020 AETC NO MODS.

            if (alhdr.Count > 0)
            {
                for (int i = 0; i < alhdr.Count; i++)
                {
                    if (sidValues.Length > 0)
                        sidValues += ", ";

                    string key = alhdr[i].ToString();

                    int indx = key.IndexOf("-");
                    string sid = key.Substring(0, indx);
                    string plt = key.Substring(indx + 1);

                    sidValues += sid;
                }

                Sql = @"SELECT * FROM " + _dtlName + " WHERE Shipper_Num IN (" + sidValues + ")";
            }   // SAM 7/20/2020......
            else
            {
                if (TpId == "BENTELER" || TpId == "BENTAWT" || TpId == "BENTMEX")
                    Sql = @"SELECT * FROM " + _dtlName + " WHERE " + KeyFilter + " AND (Job_Code IS NULL OR Job_Code != '" + "R" + "')";
                else
                    Sql = @"SELECT * FROM " + _dtlName + " WHERE " + KeyFilter;    // select from EDI10010
            }

            DataTable dt = GetDataRecords(Sql);
            DataTable dtc = new DataTable(_dtlName);
            
            if ((this.TpId == "CHRY" || this.TpId == "CHRYAWT" || this.TpId == "CHRYGS") && this.TransSetId == "856" && dt.Rows.Count > 0)
            {
             // SAM NEW 7/20/2020 FOR Consolidate w/AETC Num......
                if (alhdr.Count > 0)                    
                {
                    dt = AddDetailShipTo(dt);           // SAM NEW 7/20/2020 FOR Consolidate w/AETC Num
                    dt = AddReturnablePartNumber(dt);
                    dtc = SortExpendableCntrs(dt);

                    dtc.TableName = _dtlName;
                    return dtc;
                }                                       // SAM 7/20/2020 END OF SECTION 
                else
                {
                    dt = AddReturnablePartNumber(dt);

                    dtc = SortExpendableCntrs(dt);
                    dtc.TableName = _dtlName;
                    return dtc;
                }
            }

            dt.TableName = _dtlName;
			return dt;
		}



//-------------- SAM NEW 6/22/2020 FOR Consolidate w/AETC Num -----------------------------------------------------------

        private DataTable AddDetailShipTo(DataTable dt)
        {
            DataColumn dc1 = new DataColumn("SID_Num", typeof(string));
            dc1.MaxLength = 15;
            dt.Columns.Add(dc1);

            DataColumn dc2 = new DataColumn("Plant", typeof(string));
            dc2.MaxLength = 20;
            dt.Columns.Add(dc2);

            string shpId = "";

            for (int j = 0; j < alhdr.Count; j++)
            {
                string key = alhdr[j].ToString();

                int indx = key.IndexOf("-");
                string sid = key.Substring(0, indx);
                string plt = key.Substring(indx + 1);

                if (j == 0)
                    shpId = sid;                                 // save 1st shipper number in group to use as main SID

                for (int i = 0; i < dt.Rows.Count; i++)          // loop thru invoice detail records.
                {
                    if (sid == dt.Rows[i]["Shipper_Num"].ToString())
                    {
                        dt.Rows[i]["SID_Num"] = sid;
                        dt.Rows[i]["Plant"] = plt;
                    }
                }
            }

            for (int n = 0; n < dt.Rows.Count; n++)
            {
                dt.Rows[n]["Line_Num"] = (n + 1).ToString().Trim();
                dt.Rows[n]["Shipper_Num"] = shpId;
            }


            return dt;
        }

//------------------------ New Chrysler Procedure to Sort Returnables/Expendables -------------------

        private DataTable SortExpendableCntrs(DataTable dt)
        {

            //DataTable dtExp = new DataTable(_dtlName);
            //DataTable dtRet = new DataTable(_dtlName);
            //DataRow toExpRow;   // = dtExp.NewRow();
            //DataRow toRetRow;   // = dtRet.NewRow();

            //DataRow[] rows = dt.Select();
            //DataRow[] expRow = new DataRow[dt.Rows.Count];

            int ret = 100;
            int exp = 200;

            DataColumn dc1 = new DataColumn("Cntnr_Order", typeof(int));
         // dc1.MaxLength = 2;
            dt.Columns.Add(dc1);

            for (int i = 0; i < dt.Rows.Count; i++)          // loop thru invoice detail records.
            {               
                string part = dt.Rows[i]["Part_Number"].ToString().Trim();  // get part from EDI10010/11
                string jobc = dt.Rows[i]["Job_Code"].ToString().Trim();    
                string rtnb = dt.Rows[i]["Returnable_Part_Number"].ToString().Trim();
                              
                if (jobc == "R")
                {
                    if (part == "00000EXP")
                    {
                        dt.Rows[i]["Cntnr_Order"] = (exp + i);          // if part is NOT a returnable
                        exp = exp + i;               
                    }
                    else
                    {
                        dt.Rows[i]["Cntnr_Order"] = (ret + i);
                        ret = ret + i;                                                
                    }
                }
                else
                {
                    if (rtnb == "00000EXP")
                    {
                        dt.Rows[i]["Cntnr_Order"] = (exp + i);
                        exp = exp + i;                                                                        
                    }
                    else
                    {
                        dt.Rows[i]["Cntnr_Order"] = (ret + i);
                        ret = ret + i;
                    }
                }
            }


            DataView dv = dt.DefaultView;
            dv.Sort = "Cntnr_Order";
            dt = dv.ToTable();
            
           // dt.DefaultView.Sort = "Cntnr_Order";
          
            return dt;
        }

                    
        
//==================================== CHECK FOR CHRYSLER RETURNABLES =================================

		private DataTable AddReturnablePartNumber(DataTable dt)
		{
			string ship      = DataFiles.Tables[_hdrName].Rows[0]["Ship_To"].ToString().Trim();
            if (this.TpId == "CHRY")
                ship = "C-" + ship;                 // ABB Chrysler
                
            if (this.TpId == "CHRYAWT")
                ship = "A-" + ship;                 // AWT Chrysler
            
            if (this.TpId == "CHRYGS")
                ship = "G-" + ship;                 // GS3 Chrysler
                    
			DataTable dtShip = Vit.getTable("SELECT * FROM EDI40050 WHERE Mfg_Plant = '" + ship + "'"); 

			DataColumn dc1 = new DataColumn("Returnable_Cntr", typeof(string));
			dc1.MaxLength = 1;
			dt.Columns.Add(dc1);
			
			DataColumn dc2 = new DataColumn("Returnable_Part_Number", typeof(string));
			dc2.MaxLength = 20;
			dt.Columns.Add(dc2);

			for(int i = 0; i < dt.Rows.Count; i++)          // loop thru invoice detail records.
			{
				string part = dt.Rows[i]["Part_Number"].ToString().Trim();  // get part from EDI10010/11
                string jobc = dt.Rows[i]["Job_Code"].ToString().Trim();     // sam new 8/17/2011 for return.

                if (ediIntgr == "Y")
                {
                    if (jobc != "R")                // if NOT returnable
                    {
                        dt.Rows[i]["Returnable_Cntr"] = "N";                // if part is NOT a returnable
                        string rtrn = GetReturnablePartOsi(dt, i);          // then check inv. detail 
                        if (rtrn.Length > 0)                                // for the next returnable.
                            dt.Rows[i]["Returnable_Part_Number"] = rtrn;    // when found write it to
                    }                                                       // same row as part row.
                    else
                        dt.Rows[i]["Returnable_Cntr"] = "Y";      // if part is a returnable then set to "Y"
                }
                else
                {
                    if (!IsReturnableCntr(dtShip, part))                  // check if part is returnable
                    {
                        dt.Rows[i]["Returnable_Cntr"] = "N";                   // if part is NOT a returnable
                        string rtrn = GetReturnablePartNumber(dt, i, dtShip);  // then check inv. detail 
                        if (rtrn.Length > 0)                                   // for the next returnable.
                            dt.Rows[i]["Returnable_Part_Number"] = rtrn;    // when found write it to 
                    }                                                       // same row as part line.
                    else
                        dt.Rows[i]["Returnable_Cntr"] = "Y";      // if part is a returnable then set to "Y"
                }
			}
		
            
            DataRow[] rows = dt.Select("1 = 1", "Returnable_Cntr");     // sort on "Returnable_Cntr" flag
    		for(int i = 0; i < rows.Length; i++)
				rows[i]["Line_Num"] = (i + 1).ToString().Trim();        // re-number line_no in numeric order
                  
            return dt;
		}

//-----------------------------------------------------------------------------------------------
		private bool IsReturnableCntr(DataTable dtShip, string part)        // check part against table
		{                                                                   // EDI40050 to see if its a retn.
			DataRow[] rows = dtShip.Select("Part_Number = '" + part + "'"); // only one row per plant/part
		
            if(rows.Length > 0 && rows[0]["Returnable_Cntr"].ToString().Trim() == "Y")
				return true;            // if part is a returnable then return 'true'
			else
				return false;
		}

//------------------------------------------------------------------------------------------------

        private string GetReturnablePartOsi(DataTable dt, int index)    // sam 8/18/2011 new procedure
        {
            string rtrn = string.Empty;
            for (int i = index; i < dt.Rows.Count; i++)     // read thru rest of table EDI10010 to fine
            {                                               // the next returnable part.

                string part = dt.Rows[i]["Part_Number"].ToString().Trim();
                string jc   = dt.Rows[i]["Job_Code"].ToString().Trim();     // sam 8/17/2011 new way to
                if (jc == "R")                                              // check for return. cntrs.
                    return part;
            }
            return rtrn;
        }

		private string GetReturnablePartNumber(DataTable dt, int index, DataTable dtShip)
		{
			string rtrn = string.Empty;
			for(int i = index; i < dt.Rows.Count; i++)      // read thru rest of table EDI10010 to fine
			{                                               // the next returnable part.
                
                string part = dt.Rows[i]["Part_Number"].ToString().Trim();
				if(IsReturnableCntr(dtShip, part))                          // dtShip = EDI40050
					return part;
			}
			return rtrn;
		}
	

//---------------------------- (3) called from BindMap ----------------------------------------------

		private void BindLevel(ArrayList map, ArrayList trans)
		{
			int level       = GetFirstRowLevel(map);         // level is 0 or 1 for header/detail
			int levelRepeat = GetLevelRepeatCount(level);    // levelRepeat is the number of records in hdr/dtl

			for (int i = 0; i < levelRepeat; i++)            // repeat for each record in hdr and detail
			{
				DataRow prev_dr = null;
				ArrayList seg   = new ArrayList();
				ArrayList sep   = new ArrayList();
                
                            
                if (TpId == "HYUNDAI" && level == 1)                        // SAM 12/20/2019 FOR ICI
                {
                    ArrayList cldArray = GetCLDSerials(i);
                    if (cldArray.Count > 0)
                    {
                        foreach (CLDSerial cld in cldArray)
                        {
                            if (!cld.IsEmpty)
                            {
                                                    // SAM 01/26/2022 - Remmed below lines 
                                //string suppl = DataFiles.Tables[_hdrName].Rows[0]["Supplier"].ToString().Trim();
                                //string dt = DateTime.Now.ToString("yyMMdd");

                                foreach (string s in cld.Serials)
                                {
                                    ArrayList refSeg = new ArrayList();
                                    refSeg.Add("REF");
                                    refSeg.Add("LS");
                                    refSeg.Add(s.Trim());
                                 // refSeg.Add(suppl + dt + s.Trim().Substring(0, 4));  SAM 01/26/2022 getting entire string from new table OSI20360

                                    foreach (object o in map)              // loop thru 'map' array and add segments to 'trans'
                                    {
                                        Pair p = (Pair)o;
                                        if (p.First.GetType().Equals(typeof(DataRow)))
                                        {
                                            DataRow dr = (DataRow)p.First;
                                            if (isNextSegment(prev_dr, dr))              // if next segment then add prev segment 
                                            {
                                                if (seg.Count > 1 && seg[0].ToString().Trim() == "REF" && seg[1].ToString().Trim() == "LS")
                                                {
                                                    AddNewSegment(trans, refSeg, i);
                                                    seg.Clear();
                                                }
                                                else
                                                    AddSegmentLine(trans, seg, sep, i);        // add completed segment to 'trans' 

                                                seg.Add(Vit.GetFieldValue(dr, "Seg_Id"));  // start next new segment
                                            }

                                            sep.Add(Separator);                         // add the separator


                                            if (seg.Count > 1 && seg[0].ToString().Trim() == "SN1")  // sam 11/24/2021 to use container qty from OSI20120 instead of total ship-qty from detail
                                                seg.Add(cld.Qty);
                                            else
                                                seg.Add(GetElemValue(dr, i));      // "GetElemValue" gets the value from EDI10005/10 or EDI10006/11
                                                                    
                                            prev_dr = dr;                          // set previous row to current row
                                        }
                                        else
                                        {
                                            AddSegmentLine(trans, seg, sep, i);
                                            BindLevel((ArrayList)p.First, trans);
                                        }
                                    }
                                    AddSegmentLine(trans, seg, sep, i);

                                }
                            }
                        }
                    }
                }
                else
                {                                       
                    foreach (object o in map)              // loop thru 'map' array and add segments to 'trans'
                    {
                        Pair p = (Pair)o;
                        if (p.First.GetType().Equals(typeof(DataRow)))
                        {
                            DataRow dr = (DataRow)p.First;
                            
                            if (isNextSegment(prev_dr, dr))              // if next segment then add prev segment 
                            {
                                if (seg.Count > 0 && seg[0].ToString().Trim() == "IMD")
                                    AddSegmentLine(trans, seg, sep, i);
                                else
                                    AddSegmentLine(trans, seg, sep, i);        // add completed segment to 'trans' 

                                seg.Add(Vit.GetFieldValue(dr, "Seg_Id"));      // start next new segment
                            }

                            if (Vit.GetFieldValue(dr, "Sub_Elem_No") == "")    // if there is no sub element then
                                sep.Add(Separator);                            // add the separator
                            else
                                sep.Add(SubElemSep);                           // else add the sub-elem-sep

                          
                            // "GetElemValue" gets the value from EDI10005/10 or EDI10006/11
                            seg.Add(GetElemValue(dr, i));                    // add the element value.
                            prev_dr = dr;                                    // set previous row to current row
                        }
                        else
                        {
                            AddSegmentLine(trans, seg, sep, i);
                            BindLevel((ArrayList)p.First, trans);
                        }
                    }
                    AddSegmentLine(trans, seg, sep, i);
                }
			}
		}
			

//------------------------------------------------------------------------------------------------------

		private int GetFirstRowLevel(ArrayList al)
		{
			int level = - 1;
			if (al.Count > 0)
			{
				Pair p = (Pair) al[0];
				level = Int32.Parse(p.Second.ToString());
			}
			return level;
		}
	

		private int GetLevelRepeatCount(int level)
		{
			return (level != 1) ? DataFiles.Tables[_hdrName].Rows.Count : DataFiles.Tables[_dtlName].Rows.Count;
		}
	
	
	
//*******************************************************************************************************		
		
		private void      AddSegmentLine(ArrayList trans, ArrayList seg, ArrayList sep, int index)
		{
			if(seg.Count > 0)
			{
				string segment = seg[0].ToString().Trim();

                bool doCase = true;

                //............................sam 10/30/2012 added this section to skip CLD/REF segments for pallet/tare levels.
                                       
                if ((this.TpId == "PLEX" || this.TpId == "MIDWAY" || this.TpId == "MINERVA" || this.TpId == "COOPER") && segment == "CLD" && seg[1].ToString().Trim() == "PL")   // sam added "MINERVA" 9/27/2016, COOPER 10/27/2021
                {
                    seg[1] = "1";           // change to "1" - have "PL" in map to distinguish between
                    doCase = false;         // tare/item levels. Skip case below so not to add new CLD Seg.
                }
            //...........sam end of mod................................................


                if (this.TpId == "MODINE" && segment == "MAN" && seg[1].ToString().Trim() == "SMP")
                {
                    seg[1] = "SM";          // change to "1" - have "SMP" in map to distinguish between
                    doCase = false;         // tare/item levels. 
                }

            //------------------------------------------------------------------------------------------

                //if (this.TpId == "OMMC" && segment == "REF" && seg[1].ToString().Trim() == "LSS")
                //{
                //    seg[1] = "SM";          // change to "1" - have "SMP" in map to distinguish between
                //    doCase = false;         // tare/item levels. 
                //}


                AddLine(trans, seg, sep, index);                // seg = entire segment BSN*00*123456*....after line is added 'seg' variable is cleared.

                if (doCase)                                     // sam 10/30/2012 added if statement (doCase)....
                {
                    switch (segment)
                    {
                        case "TD1":
                            AddSegmentLineTD1(trans, seg, sep, index);
                            break;
                        case "GIR":
                            AddSegmentLineGIR(trans, seg, sep, index);
                            break;
                        case "CLD":
                            AddSegmentLineCLD(trans, seg, sep, index);
                            break;
                        case "MAN":
                            AddSegmentLineMAN(trans, seg, sep, index);
                            break;
                        case "PAC":                                         // sam 5/21/2012 new for GM Cntrs
                            AddSegmentLinePAC(trans, seg, sep, index);      // sam 
                            break;
                    }
                }
			}
		}

		
		private void      AddLine(ArrayList trans, ArrayList seg, ArrayList sep, int index)
		{
			string s = GetSegRow(seg, sep, index);    // s contains entire segment i.e. BSN*00*123456*20080422*1030
			if (s != "")
				trans.Add(s);                         // add segment to "trans" arraylist.
		}
	
//***************************************** ADD PAC SEGMENT ******************************************


        private void AddSegmentLinePAC(ArrayList trans, ArrayList seg, ArrayList sep, int index)
        {

            if (this.TpId.Substring(0,2) == "GM")           //  || this.TpId == "GMAWT")      // SAM ADDED FOR GM 05/21/2012
            {
                ArrayList pac = GetContainerCds(index);         // index is zero based line no of detail
                if (pac.Count > 0)
                {
                    foreach (Pair p in pac)
                    {
                        ArrayList pacSeg = new ArrayList();
                        pacSeg.Add("PAC");
                        pacSeg.Add(p.First.ToString().Trim());
                        pacSeg.Add("");
                        pacSeg.Add(p.Second.ToString().Trim());

                        AddNewSegment(trans, pacSeg, index);
                    }
                }
            }



            // SAM 8/14/2019 ADDED "FAURECIA" BELOW.

            if (this.TpId == "FAURECIA")                        // SAM ADDED FOR FAURECIA 08/12/2019
            {
                DataRow dr = GetRow(_dtlName, index);
                if (dr != null)
                {
                    int pkgs = 0;
                    string code    = string.Empty;
                    string prim    = Vit.GetFieldValue(dr, "Prim_Container_Desc");      // sam 12/8/11 was Code
                    string primNum = Vit.GetFieldValue(dr, "Num_Prim_Containers");
                    string sec     = Vit.GetFieldValue(dr, "Sec_Container_Desc");       // sam 12/8/11 was Code
                    string secNum  = Vit.GetFieldValue(dr, "Num_Sec_Containers");
                    string prtNum  = Vit.GetFieldValue(dr, "Part_Number");

                    if (NumExist(primNum) && prim.Length > 0)
                        code = prim;
                    else if (NumExist(secNum) && sec.Length > 0)
                        code = sec;
                    else if (prim.Length > 0)
                        code = prim;
                    else if (sec.Length > 0)
                        code = sec;

                    
                    // sam 2/7/2020 new ------------------------------------------------------
                    string shpto = "";
                    string cntrStyle = "";

                    DataRow hdrRow = GetRow(_hdrName, 0);
                    if (hdrRow != null)
                    {
                        shpto = Vit.GetFieldValue(hdrRow, "Asn_Destination");

                        string sql5 = string.Format("SELECT * FROM EDI40050" +
                                     " WHERE (Mfg_Plant = '{0}') AND (Part_Number = '{1}')", shpto, prtNum);

                        DataTable dt5 = Vit.GetDataRecords(sql5);
                        if (dt5.Rows.Count > 0)
                            cntrStyle = Vit.GetFieldValue(dt5.Rows[0], "Container_Style");
                    }

                    if (cntrStyle != null && cntrStyle.Trim().Length > 0)
                        code = cntrStyle.Trim() + "::92";
                    else
                        code = code + "::92";
                    // sam 2/7/2020 end of mod.-------------------------------------------------



                    if (NumExist(primNum))
                        pkgs = int.Parse(primNum);
                    else
                        pkgs = int.Parse(secNum);

                   
                    // Build PAC Segment...........................................

                    ArrayList pacSeg = new ArrayList();
                    pacSeg.Add("PAC");
                    pacSeg.Add(pkgs.ToString());
                    pacSeg.Add("");
                    pacSeg.Add(code.Trim());
                    AddNewSegment(trans, pacSeg, index);


                    // Build QTY+52 Segment.......................................................

                    string sql = string.Format("SELECT Ship_Quantity FROM OSI20120" +
                       " WHERE (INVCNMBR = {0}) AND (Part_Number = '{1}')", ShipperNum, prtNum);

                    DataTable dt = Vit.GetDataRecords(sql);
                    if (dt.Rows.Count > 0)
                    {
                        string stdpk = "";

                        foreach (DataRow drw in dt.Rows)
                        {
                            stdpk = Vit.GetFieldValue(drw, "Ship_Quantity");
                        }

                        string elemnt = "52:" + stdpk + ":PCE";
                        ArrayList qtySeg = new ArrayList();
                        qtySeg.Add("QTY");
                        qtySeg.Add(elemnt);
                        AddNewSegment(trans, qtySeg, index);
                    }


                    // Build PCI+17 / RFF+AAT / GIR+3 Segments (Serial Numbers)....................................

                    ArrayList rffArray = GetRFFSerials(index);
                    if (rffArray.Count > 0)
                    {
                        foreach (CLDSerial cld in rffArray)
                        {
                            if (!cld.IsEmpty)
                            {
                                foreach (string s in cld.Serials)
                                {
                                    ArrayList pciSeg = new ArrayList();
                                    pciSeg.Add("PCI");
                                    pciSeg.Add("17");
                                    AddNewSegment(trans, pciSeg, index);

                                    ArrayList rffSeg = new ArrayList();
                                    rffSeg.Add("RFF");                          // add Segment
                                    rffSeg.Add("AAT" + ":" + s.Trim());         // add Elem1
                                    AddNewSegment(trans, rffSeg, index);

                                    ArrayList girSeg = new ArrayList();
                                    girSeg.Add("GIR");
                                    girSeg.Add("3");
                                    girSeg.Add(s.Trim() + ":ML");
                                    AddNewSegment(trans, girSeg, index);
                                }
                            }
                        }
                    }


                    //for (int i = 0; i < pkgs; i++)
                    //{


                    //}

                }
            }

        }


//=========================================================== SAM NEW 8/14/2019 FOR FAURECIA ASN Serial Numbers.

        private ArrayList GetRFFSerials(int index)
        {
            string sql = "";

            ArrayList al = new ArrayList();
            ArrayList alTemp = new ArrayList();

            DataRow hdrRow = GetRow(_hdrName, 0);
            DataRow dtlRow = GetRow(_dtlName, index);

            if (hdrRow != null && dtlRow != null)
            {
                string inv = Vit.GetFieldValue(hdrRow, "Invoice_Num");
                string part = Vit.GetFieldValue(dtlRow, "Part_Number");

                if (inv.Length > 0 && part.Length > 0)
                {
                    if (ediIntgr == "Y")
                        sql = @"SELECT Serial_Num, Ship_Quantity FROM OSI20120" +
                            " WHERE INVCNMBR = '" + inv + "' AND Part_Number = '" + part + "'";
                    else
                        sql = string.Format("SELECT Serial_Num, Ship_Quantity FROM EDI20120" +
                               " WHERE (Invoice_Num = {0}) AND (Part_Number = '{1}')", inv, part);


                    DataTable dt = Vit.GetDataRecords(sql);
                    if (dt.Rows.Count > 0)
                    {
                        string code = GetContainerCode(dtlRow);
                        string ser = "";
                        string qty = "";

                        foreach (DataRow dr in dt.Rows)
                        {
                            ser = Vit.GetFieldValue(dr, "Serial_Num");
                            qty = Vit.GetFieldValue(dr, "Ship_Quantity");

                            int i = alTemp.IndexOf(qty);
                            CLDSerial cldSer;
                            if (i >= 0)
                                cldSer = (CLDSerial)al[i];
                            else
                            {
                                cldSer = new CLDSerial();
                                al.Add(cldSer);
                                alTemp.Add(qty);
                                cldSer.Qty = qty;
                                cldSer.CntrCode = code;
                            }
                            cldSer.AddSerial(ser);
                        }
                    }
                }
            }
            return al;
        }


//***************************************** ADD TD1 SEGMENT ******************************************
  
        private void AddSegmentLineTD1(ArrayList trans, ArrayList seg, ArrayList sep, int index)
		{

            if (this.TpId != "HONDA" && this.TpId != "HONDATV" && this.TpId != "WALMART")      // SAM ADDED FOR HONDA 04/10/2008
            {
                ArrayList td1 = GetPrimSecCont();
               
                if (td1.Count > 0)
                {
                    foreach (Pair p in td1)
                    {
                        ArrayList td1Seg = new ArrayList();
                        td1Seg.Add("TD1");

                        // SAM 4/5/2018 Mods to add space between RCK90 code and SUPPLIER Code if it exists. for ICI only they add supplier code to Cntr code.
                        if (this.TpId == "FORD" && p.First.ToString().Trim().Length >= 5 && p.First.ToString().Substring(0, 5) == "RCK90")
                        {
                            if (p.First.ToString().Trim().Length > 5)
                                td1Seg.Add(p.First.ToString().Substring(0, 5) + " " + p.First.ToString().Substring(5));
                            else
                                td1Seg.Add(p.First.ToString().Trim());

                        }
                        else
                            td1Seg.Add(p.First.ToString().Trim());
                        // SAM End of mods..........

                        td1Seg.Add(p.Second.ToString().Trim());

                        AddNewSegment(trans, td1Seg, index);
                    }
                }
            }
            else
            {
                if (this.TpId == "WALMART")
                {
                    ArrayList td1 = GetPrimSecCont();
                    if (td1.Count > 0)
                    {
                        string sql = @"SELECT Total_Gross_Weight FROM " + HdrName + " WHERE Shipper_Num = " + this.ShipperNum;
                        string gw = Vit.GetScalar(sql);
                                       
                        foreach (Pair p in td1)
                        {
                            ArrayList td1Seg = new ArrayList();
                            td1Seg.Add("TD1");
                            td1Seg.Add(p.First.ToString().Trim());
                            td1Seg.Add(p.Second.ToString().Trim());
                            td1Seg.Add("");
                            td1Seg.Add("");
                            td1Seg.Add("");
                            td1Seg.Add("G");
                            td1Seg.Add(gw);
                            td1Seg.Add("LB");

                            AddNewSegment(trans, td1Seg, index);
                        }
                    }
                    
                }
            }
		}

//*************************************** ADD GIR SEGMENT ******************************************

		private void AddSegmentLineGIR(ArrayList trans, ArrayList seg, ArrayList sep, int index)
		{
            if (this.TpId != "AAM" && this.TpId != "FAURECIA")              // SAM ADDED "FAURECIA" 8/14/2019
            {
                DataRow dr = GetRow(_dtlName, index);
                if (dr != null)
                {
                    string prim = Vit.GetFieldValue(dr, "Num_Prim_Containers");
                    string sec = Vit.GetFieldValue(dr, "Num_Sec_Containers");

                    int num = 0;
                    if (NumExist(sec))
                        num = int.Parse(sec);
                    else if (NumExist(prim))
                        num = int.Parse(prim);

                    for (int i = 0; i < num; i++)
                    {
                        ArrayList girSeg = new ArrayList();
                        girSeg.Add("GIR");
                        girSeg.Add("3");
                        girSeg.Add(string.Format("S{0:D5}:AL", i + 1));
                        AddNewSegment(trans, girSeg, index);
                    }
                }
            }
		}

//***************************************** ADD CLD SEGMENT ****************************************

		private void AddSegmentLineCLD(ArrayList trans, ArrayList seg, ArrayList sep, int index)
		{                        
            ArrayList cldArray = GetCLDSerials(index);
         
            if (cldArray.Count > 0)
            {
                foreach (CLDSerial cld in cldArray)
                {
                    if (this.TpId != "OMMC" && this.TpId != "OMMCGS")   // SAM 12/29/14 new. If OMMC or OMMCGS then skip only add REF~LS segments for containers, skip CLD not used.
                    {
                        if (!cld.IsEmpty)
                        {

                            ArrayList cldSeg = new ArrayList();
                            cldSeg.Add("CLD");                          // add Segment
                            cldSeg.Add(cld.SerialsCount);               // add Elem1
                            cldSeg.Add(cld.Qty);                        // add Elem2

                            // SAM 4/5/2018 To add a space between the Container code and the supplier code for ICI only.
                            if (this.TpId == "FORD")
                            {
                                if (cld.CntrCode.Length >= 5 && cld.CntrCode.Substring(0, 5) == "RCK90")
                                {
                                    if (cld.CntrCode.Trim().Length > 5)
                                        cld.CntrCode = cld.CntrCode.Substring(0, 5) + " " + cld.CntrCode.Substring(5);
                                }
                            }
                            // SAM End of mods......


                            if (this.TpId == "PISTON")          // piston group only.
                            {
                                cldSeg.Add("");                         // add Elem3
                                cldSeg.Add("");                         // add Elem4
                                cldSeg.Add("EA");                       // add Elem5  = UOM
                            }
                            else if (this.TpId != "BENTELER")           // SAM NEW 09/14/2023
                                cldSeg.Add(cld.CntrCode);               // add Elem3 if not "PISTON"

                            AddNewSegment(trans, cldSeg, index);


                            foreach (string s in cld.Serials)
                            {
                                ArrayList refSeg = new ArrayList();
                                refSeg.Add("REF");

                                if (this.TpId == "PISTON" || this.TpId == "DECOMA")   // SAM - added 12/02/2009 
                                    refSeg.Add("SE");                                 // sam - ""
                                else
                                    refSeg.Add("LS");


                                if (this.TpId == "PLEX")
                                    refSeg.Add("AM" + s.Trim());
                                else
                                {
                                    if (this.TpId == "MIDWAY")               // sam added "MIDWAY" 9/22/15
                                        refSeg.Add("AMM" + s.Trim());
                                    else
                                    {
                                        if (this.TpId == "COOPER")           // sam COOPER 10/27/2021
                                        {
                                            string supl = "";
                                            DataRow hdrRow = GetRow(_hdrName, 0);
                                            if (hdrRow != null)
                                                supl = Vit.GetFieldValue(hdrRow, "Supplier").Trim();

                                            string yr = DateTime.Now.Year.ToString();

                                            if (supl != null && supl.Trim().Length >= 6)
                                                supl = supl.Substring(supl.Length - 6);

                                            refSeg.Add("S" + supl + yr + s.Trim().PadLeft(9, '0'));
                                        }
                                        else
                                        {
                                            if (this.TpId == "BENTELER")            // SAM NEW 09/14/2023 ADDED SECTION FOR BENTELER
                                            {                                                
                                                refSeg.Add(s.Trim());
                                                refSeg.Add(cld.CntrCode);
                                            }
                                            else
                                                refSeg.Add(s.Trim());
                                        }
                                    }
                                }

                                AddNewSegment(trans, refSeg, index);
                            }
                        }
                    }
                    else                                 // sam 12/29/14 do if 'OMMC'
                    {
                        if (!cld.IsEmpty)
                        {
                            foreach (string s in cld.Serials)
                            {
                                ArrayList refSeg = new ArrayList();
                                refSeg.Add("REF");
                                refSeg.Add("LS");
                                refSeg.Add("S" + s.Trim());
                               
                                AddNewSegment(trans, refSeg, index);
                            }
                        }
                    }
                }
            }
		}
		
	
//-------------------------------------- ADD MAN SEGMENT ----------------------------------------


        private void AddSegmentLineMAN(ArrayList trans, ArrayList seg, ArrayList sep, int index)
        {
            ArrayList manArray = GetMANSerials(index);
            if (manArray.Count > 0)
            {
                string sql = @"SELECT Asn_Supplier FROM " + HdrName + " WHERE Shipper_Num = " + this.ShipperNum;
                string asnSupl = Vit.GetScalar(sql);
                
                foreach (MANSerial man in manArray)
                {
                    if (!man.IsEmpty)
                    {
                        if (this.TpId == "MODINE")                           // SAM NEW 12/8/2014
                        {
                            foreach (string s in man.Serials)
                            {
                                string s6 = "S" + s.Trim();

                                ArrayList manSeg = new ArrayList();
                                manSeg.Add("MAN");
                                manSeg.Add("SM");
                                manSeg.Add(s6);                              // s.Trim());

                                AddNewSegment(trans, manSeg, index);
                            }
                        }
                        else
                        {
                            foreach (string s in man.Serials)
                            {
                                string s7 = "00" + asnSupl.Trim() + s.Trim();

                                ArrayList manSeg = new ArrayList();
                                manSeg.Add("MAN");
                                manSeg.Add("UC");
                                manSeg.Add(s7);                              // s.Trim());

                                AddNewSegment(trans, manSeg, index);
                            }
                        }
                    }
                }
            }
        }
        
        
//----------------------------------------------------------------------------------------------------
        
		private void AddNewSegment(ArrayList trans, ArrayList alSeg, int index)
		{
			if(alSeg.Count > 0)
			{
				ArrayList alSep = new ArrayList();
							
				for(int i = 0; i < alSeg.Count - 1; i++)
					alSep.Add(Separator);
					
				AddLine(trans, alSeg, alSep, index);
			}
		}

//**************************************** GET PAC CONTAINER CODES **********************************

        private ArrayList GetContainerCds(int index)    // sam 5/22/12 zero based index...number of dtl lines
        {
            ArrayList al = new ArrayList();
            if (DataFiles.Tables[_dtlName] != null)
            {
                ArrayList code = new ArrayList();
                ArrayList num = new ArrayList();
                int f1 = 0;
                string skipFlg = "";

                string Sql = @"SELECT * FROM " + _dtlName + " WHERE " + KeyFilter;  // select from EDI10010
                DataTable dt = GetDataRecords(Sql);
//              DataTable dt = DataFiles.Tables[_dtlName];
   
                foreach (DataRow dr in dt.Rows)
                {
                    string prtno = Vit.GetFieldValue(dr, "Part_Number");
                    string qty   = Vit.GetFieldValue(dr, "Qty_Shipped");
                    string line  = Vit.GetFieldValue(dr, "Line_Num");
                    string jc    = Vit.GetFieldValue(dr, "Job_Code");
                    
                    int ln = (int.Parse(line) - 1);   // not zero based so subtract to match index

                    if (jc == "R" && ln == index)     // if line we are processing is a returnable then skip
                        return al;

                    if (ln >= index)
                    {
                        if (jc != "R" && f1 == 1)     // if reached another part number after adding 
                        {                             // returnables then skip the rest of the lines
                            skipFlg = "Y";
                            continue;                 // skips everything after "continue" and goes to
                        }                             // top of foreach loop to read next record.

                        if (jc == "R" && skipFlg == "")     // if item is a returnable/expendable then add
                        {
                            code.Add(prtno);
                            num.Add(qty);
                            f1 = 1;
                        }
                    }
                }

                for (int i = 0; i < code.Count; i++)
                    al.Add(new Pair(num[i].ToString().Trim(), code[i]));
            }
            return al;
        }


//************************************ GET TD1 CONTAINERS *********************************************
	
        //private ArrayList GetPrimSecCont()                    // Original...sam remmed and moded below.
        //{
        //    ArrayList al = new ArrayList();
        //    if(DataFiles.Tables[_dtlName] != null)
        //    {
        //        ArrayList code = new ArrayList();
        //        ArrayList num  = new ArrayList();

        //        DataTable dt = DataFiles.Tables[_dtlName];
        //        foreach(DataRow dr in dt.Rows)
        //        {
        //            string prim    = Vit.GetFieldValue(dr, "Prim_Container_Code");
        //            string primNum = Vit.GetFieldValue(dr, "Num_Prim_Containers");
        //            string sec     = Vit.GetFieldValue(dr, "Sec_Container_Code");
        //            string secNum  = Vit.GetFieldValue(dr, "Num_Sec_Containers");

        //            if(!AddPrimSecCont(code, num, prim, primNum))       // try to add prim cntrs...if not
        //                AddPrimSecCont(code, num, sec ,  secNum);       // exist then add sec. cntrs.
        //        }
        //        for (int i = 0; i < code.Count; i++)
        //            al.Add(new Pair(code[i].ToString().Trim(), Convert.ToInt64(num[i])));
                            
        //    }
        //    return al;
        //}


        private ArrayList GetPrimSecCont()
        {
            ArrayList al = new ArrayList();
            if (DataFiles.Tables[_dtlName] != null)
            {
                ArrayList code = new ArrayList();
                ArrayList num = new ArrayList();

                DataTable dt = DataFiles.Tables[_dtlName];
                foreach (DataRow dr in dt.Rows)
                {
                    string prim = Vit.GetFieldValue(dr, "Prim_Container_Desc");     //SAM 12/8/11 was Code
                    string primNum = Vit.GetFieldValue(dr, "Num_Prim_Containers");
                    string sec = Vit.GetFieldValue(dr, "Sec_Container_Desc");       // SAM 12/8/11 was Code
                    string secNum = Vit.GetFieldValue(dr, "Num_Sec_Containers");

                 //   if (!AddPrimSecCont(code, num, prim, primNum))       // try to add prim cntrs...if not
                 //       AddPrimSecCont(code, num, sec, secNum);       // exist then add sec. cntrs.

                    bool sf, pf;
                    if (TpId == "BRADFORD75" || TpId == "COVINGTON")                           // SAM 12/07/2023 FOR Flex-n-Gate only want cntr types.
                        sf = AddPrimSecCont(code, num, sec, secNum);
                    else
                    {
                        pf = AddPrimSecCont(code, num, prim, primNum);   // sam 8/10/2011 remmed above and  
                        sf = AddPrimSecCont(code, num, sec, secNum);     // added these 2 lines
                    }
                }

                if (TpId == "CHRY" || TpId == "CHRYAWT" || TpId == "CHRYGS")  // SAM 8/10/2011 ADDED THIS CHECK
                {

                    int tot = 0;                                
                    for (int x = 0; x < num.Count; x++)
                        tot = tot + Convert.ToInt32(num[x]);
                    
                    if (code.Count > 1)         // check how many container codes got added to array
                    {                           // if more than one then 
                        code.Clear();           // clear both arraylists and add only "MIX90" container
                        num.Clear();            // with total number of containers for all.

                        code.Add("MIX90");                  // Chrysler only allows one TD1 seg, so if
                        num.Add(Convert.ToInt64(tot));      // multi pallets/cntrs are used then use code
                    }                                       // "MIX90" and combine all quantities.
                }
               
                for (int i = 0; i < code.Count; i++)
                    al.Add(new Pair(code[i].ToString().Trim(), Convert.ToInt64(num[i])));
                
            }
            return al;
        }


	
		private bool AddPrimSecCont(ArrayList alCode, ArrayList alNum, string code, string num)
		{
			if(NumExist(num))                       // if num is a number and is greater than zero
			{
                if (code.Trim().Length > 0)         // sam 6/5/2012 if cntnr code is not blank then add
                {
                    int index = alCode.IndexOf(code);       // check if code already added...if so then
                    if (index >= 0)                          // add cntr qty to existing qty.
                        alNum[index] = Convert.ToInt64(alNum[index]) + Convert.ToInt64(num);
                    else
                    {
                        alCode.Add(code);                   // if cntr not added then add new.
                        alNum.Add(Convert.ToInt64(num));    // add qty
                    }
                    return true;
                }
                else
                    return false;                   // sam 6/5/2012 to check if cntr desc is not empty
			}
			else
				return false;
		}

//************************************ GET CLD CONTAINERS *********************************************
		
        private ArrayList GetCLDSerials(int index)
		{
            string sql = "";

			ArrayList al     = new ArrayList();
			ArrayList alTemp = new ArrayList();

			DataRow hdrRow = GetRow(_hdrName, 0);
			DataRow dtlRow = GetRow(_dtlName, index);

			if(hdrRow != null && dtlRow != null)
			{
				string inv  = Vit.GetFieldValue(hdrRow, "Invoice_Num");
				string part = Vit.GetFieldValue(dtlRow, "Part_Number");

                int totqty = int.Parse(Vit.GetFieldValue(dtlRow, "Qty_Shipped"));              // SAM NEW 08/09/2023 for HYUNDAI to check qty shipped against serial qty's.
                int qtyshp = 0;                                                                // SAM ""


                string mstSerl = Vit.GetFieldValue(dtlRow, "Pallet_Serial_No");     // sam 11/29/12 for PLEX

                if(inv.Length > 0 && part.Length > 0)
				{
                    if (TpId == "PLEX" || TpId == "MIDWAY" || TpId == "MINERVA" || TpId == "BENTELER")    // || TpId == "BRADFORD75")   //  || TpId == "OMMC" || TpId == "OMMCGS" || TpId == "COOPER")     // DO if scanning masters & containers  
                    {

                        sql = @"SELECT Container_Serial_Num, Container_Qty FROM OSI20160" +
                               " WHERE Master_Serial_Num = '" + mstSerl + "'";
                    }
                    else
                    {
                        if (TpId == "HYUNDAI")          // sam new 01/26/2022 to use new table 
                        {
                            sql = @"SELECT Handling_Unit, Quantity_Due FROM OSI20360" +
                                    " WHERE INVCNMBR = '" + inv + "' AND Part_Number = '" + part + "'";
                                                
                        }
                        else
                        {
                            if (ediIntgr == "Y")
                            {
                                sql = @"SELECT Serial_Num, Ship_Quantity FROM OSI20120" +
                                    " WHERE INVCNMBR = '" + inv + "' AND Part_Number = '" + part + "'";
                            }
                            else
                                sql = string.Format("SELECT Serial_Num, Ship_Quantity FROM EDI20120" +
                                       " WHERE (Invoice_Num = {0}) AND (Part_Number = '{1}')", inv, part);
                        }
                    }
                    
                    
                    DataTable dt = Vit.GetDataRecords(sql);
					if(dt.Rows.Count > 0)
					{
						string code = GetContainerCode(dtlRow);

                        string ser = "";
                        string qty = "";
                        
                        foreach(DataRow dr in dt.Rows)
						{                                       // SAM ADDED "MINERVA" 9/27/2016
                            if (TpId == "PLEX" || TpId == "MIDWAY" || TpId == "MINERVA" || TpId == "BENTELER")   // || TpId == "BRADFORD75")   // || TpId == "OMMC" || TpId == "OMMCGS" || TpId == "COOPER")   // If scanning Master & Container labels.
                            {
                                ser = Vit.GetFieldValue(dr, "Container_Serial_Num");
                                qty = Vit.GetFieldValue(dr, "Container_Qty");
                            }
                            else
                            {
                                if (TpId == "HYUNDAI")                              // sam new 01/26/2022 for new Hyundai table
                                {
                                    ser = Vit.GetFieldValue(dr, "Handling_Unit");
                                    qty = Vit.GetFieldValue(dr, "Quantity_Due");

                                    qtyshp += int.Parse(qty);                       // SAM 08/09/2023 HYUNDAI serials
                                }
                                else
                                {
                                    ser = Vit.GetFieldValue(dr, "Serial_Num");
                                    qty = Vit.GetFieldValue(dr, "Ship_Quantity");
                                }
                            }

                            if (TpId == "HYUNDAI")               // SAM 08/09/2023 Added this section for HYUNDAI new 
                            {
                                if (qtyshp <= totqty)            // if cumd serial qty is still less than total ship qty for that part then add serial number.
                                {
                                    int i = alTemp.IndexOf(qty);
                                    CLDSerial cldSer;
                                    if (i >= 0)
                                        cldSer = (CLDSerial)al[i];
                                    else
                                    {
                                        cldSer = new CLDSerial();
                                        al.Add(cldSer);
                                        alTemp.Add(qty);
                                        cldSer.Qty = qty;
                                        cldSer.CntrCode = code;
                                    }
                                    cldSer.AddSerial(ser);
                                }
                            }
                            else
                            {
                                int i = alTemp.IndexOf(qty);
                                CLDSerial cldSer;
                                if (i >= 0)
                                    cldSer = (CLDSerial)al[i];
                                else
                                {
                                    cldSer = new CLDSerial();
                                    al.Add(cldSer);
                                    alTemp.Add(qty);
                                    cldSer.Qty = qty;
                                    cldSer.CntrCode = code;
                                }
                                cldSer.AddSerial(ser);
                            }
						}
					}
				}
			}
			return al;
		}
				
//------------------------------------------ GET MAN SERIALS ---------------------------------------

        private ArrayList GetMANSerials(int index)
        {
            string sql = "";

            ArrayList al = new ArrayList();
            ArrayList alTemp = new ArrayList();

            DataRow hdrRow = GetRow(_hdrName, 0);
            DataRow dtlRow = GetRow(_dtlName, index);

            if (hdrRow != null && dtlRow != null)
            {
                string inv  = Vit.GetFieldValue(hdrRow, "Invoice_Num");
                string part = Vit.GetFieldValue(dtlRow, "Part_Number");

                string mstSerl = Vit.GetFieldValue(dtlRow, "Pallet_Serial_No");     // sam 12/15/2014 for MODINE

                if (inv.Length > 0 && part.Length > 0)
                {

                    if (TpId == "MODINE")                   // SAM new 12/15/2014
                    {
                        sql = @"SELECT Container_Serial_Num, Container_Qty FROM OSI20160" +
                               " WHERE Master_Serial_Num = '" + mstSerl + "'";

                    }
                    else
                    {
                        if (ediIntgr == "Y")
                        {
                            sql = @"SELECT Serial_Num, Ship_Quantity FROM OSI20120" +
                                  " WHERE INVCNMBR = '" + inv + "' AND Part_Number = '" + part + "'";
                        }
                        else
                            sql = string.Format("SELECT Serial_Num FROM EDI20120" +
                                  " WHERE (Invoice_Num = {0}) AND (Part_Number = '{1}')", inv, part);
                    }
                 
                    
                    DataTable dt = Vit.GetDataRecords(sql);
                    if (dt.Rows.Count > 0)
                    {
                        string ser = "";
                        string qty = "";


                        foreach (DataRow dr in dt.Rows)
                        {
                            if (TpId == "MODINE")                 // sam 12/15/2015 for MODINE serial numbers
                            {
                                ser = Vit.GetFieldValue(dr, "Container_Serial_Num");
                                qty = Vit.GetFieldValue(dr, "Container_Qty");

                                int i = alTemp.IndexOf(qty);
                                MANSerial manSer;

                                if (i >= 0)
                                    manSer = (MANSerial)al[i];
                                else
                                {
                                    manSer = new MANSerial();
                                    al.Add(manSer);
                                    alTemp.Add(qty);
                                    manSer.Qty = qty;
                                }
                                manSer.AddSerial(ser);
                            }
                            else
                            {
                                ser = Vit.GetFieldValue(dr, "Serial_Num");
                                qty = Vit.GetFieldValue(dr, "Ship_Quantity");

                                MANSerial manSer;
                                                              
                                manSer = new MANSerial();
                                al.Add(manSer);
                                                              
                                manSer.AddSerial(ser);
                            }
                        }
                    }
                }
            }
            return al;
        }

        

//----------------------------------------------------------------------------------------------------
        
		private DataRow GetRow(string tname, int index)
		{
			DataTable dt = DataFiles.Tables[tname];
			return (dt != null && dt.Rows.Count > 0)?dt.Rows[index]:null;
		}
	
		private string GetContainerCode(DataRow dr)
		{
			string code    = string.Empty;
			string prim    = Vit.GetFieldValue(dr, "Prim_Container_Desc");      // sam 12/8/11 was Code
			string primNum = Vit.GetFieldValue(dr, "Num_Prim_Containers");
			string sec     = Vit.GetFieldValue(dr, "Sec_Container_Desc");       // sam 12/8/11 was Code
			string secNum  = Vit.GetFieldValue(dr, "Num_Sec_Containers");


            if (TpId.Trim() == "KARMAX" || TpId.Trim() == "RADAR" || TpId.Trim() == "PLEX" ||     
                TpId.Trim() == "MIDWAY" || TpId.Trim() == "MINERVA" || TpId.Trim() == "SONORA" || TpId.Trim() == "COOPER" || TpId == "BRADFORD75" || TpId == "MODATEK" || TpId == "COVINGTON")    //  SAM - added this section for (COOPER 10/27/2021)
            {                                                                                          //    KARMAX, RADAR, MIDWAY MINERVA SONORA & PLEX so to use
                if (NumExist(secNum) && sec.Length > 0)                                                //    secondary container codes    
                    code = sec;                                                                        //    first if they exist. For
                else if (NumExist(primNum) && prim.Length > 0)                                         //    the CLD segment.
                    code = prim;                                            
                else if (sec.Length > 0)                                
                    code = sec;
                else if (prim.Length > 0)
                    code = prim;
            }                                                               //
            else
            {
                if (NumExist(primNum) && prim.Length > 0)
                    code = prim;
                else if (NumExist(secNum) && sec.Length > 0)
                    code = sec;
                else if (prim.Length > 0)
                    code = prim;
                else if (sec.Length > 0)
                    code = sec;
            }

			return code;
		}
	
		private bool NumExist(string num)
		{
			num = num.Trim();
			if(num.Length > 0 && Vit.IsNumber(num) && Convert.ToInt64(num) > 0)
				return true;
			else
				return false;
		}

//**************************************************************************************************
		private int       GetAreaRepeatCount(string area)
		{
			return (area != "D") ? DataFiles.Tables[_hdrName].Rows.Count : DataFiles.Tables[_dtlName].Rows.Count;
		}
		
		private bool      isNextSegment(DataRow prev_dr, DataRow dr)
		{
			bool flag = true;
			if (prev_dr != null &&
				Vit.GetFieldValue(dr, "Trans_Set_Area")       == Vit.GetFieldValue(prev_dr, "Trans_Set_Area")     &&
				Vit.GetFieldValue(dr, "Seg_Pos")              == Vit.GetFieldValue(prev_dr, "Seg_Pos"))
			{
				int elem      = Int32.Parse(Vit.GetFieldValue(dr, "Elem_Num"));
				int prev_elem = Int32.Parse(Vit.GetFieldValue(prev_dr, "Elem_Num"));
				
                if(elem > prev_elem)
					flag = false;
				else if(elem == prev_elem)
				{
					int sub      = 0;
					int prev_sub = 0;
					
                    if (Vit.GetFieldValue(dr, "Sub_Elem_No") != "")
						sub = Int32.Parse(Vit.GetFieldValue(dr, "Sub_Elem_No"));
					if (Vit.GetFieldValue(prev_dr, "Sub_Elem_No") != "")
						prev_sub = Int32.Parse(Vit.GetFieldValue(prev_dr, "Sub_Elem_No"));
					if (sub > prev_sub)
						flag = false;
				}
			}
			return flag;
		}
	
//============================= Get Elem Value from Map ===================================================

		private string    GetElemValue(DataRow dr, int index)
		{
			string val  = "";
			string code = Vit.GetFieldValue(dr, "Elem_Code");
			string tab  = Vit.GetFieldValue(dr, "Table_Name");
			string col  = Vit.GetFieldValue(dr, "Column_Name");

			if (code != "")
				val = GetCodeValue(code, index);
			else if (tab != "" && col != "")
			{
				if(DataFiles.Tables[tab] == null)
				{
                    if (TransSetId == "810")                // sam new check for '810' on 10/7/2014
                    {
                        if (tab == "EDI10020")
                            tab = this._hdrName;
                        if (tab == "EDI10025")
                            tab = this._dtlName;
                    }
                    else
                    {
                        if (tab == "EDI10005")
                            tab = this._hdrName;
                        if (tab == "EDI10010")
                            tab = this._dtlName;
                    }
                }

				val = GetTableValue(DataFiles.Tables[tab], index, col);

                
        // SAM NEW 10/12/2017 Mods to use Ship_Date (from EDI10005/6) on ASN instead of System Date. Using "ShipDate" in mapping for BSN/DTM segments.
                if (col == "Ship_Date")
                {
                    if (val.Length > 0)
                    {
                        string frmt = "";

                        if (IntchgHdrType == "UNB")
                        {
                            DateTime sDate = DateTime.Parse(val);
                            DateTime dtmins = DateTime.Now;
                            val = sDate.ToString("yyyyMMdd") + dtmins.ToString("HHmm");

                        }
                        else
                        {                            
                            if (Version.Substring(0, 3) == "004" || Version.Substring(0, 3) == "005")
                                frmt = "yyyyMMdd";
                            else
                                frmt = "yyMMdd";

                            DateTime sDate = DateTime.Parse(val);
                            val = sDate.ToString(frmt);
                        }
                    }
                }

        // SAM END OF MOD..................................................................................................


                if (col == "Delivery_Arrival_Date")         // Sam added on 10/16/2008 to format date/time
                {
                    if (val.Length > 0)
                    {
                        DateTime aDate = DateTime.Parse(val);
                        val = aDate.ToString("yyMMdd");
                    }
                }
                if (col == "Delivery_Arrival_Time")
                {
                    if (val.Length > 0)
                    {
                        DateTime aTime = DateTime.Parse(val);
                        val = aTime.ToString("HHmm");
                    }
                }                                           // Sam - end of mods              
                
			}
			return val;
		}
	
		private string    GetTableValue(DataTable dt, int index, string columnName)
		{
			if(dt != null)
			{
				if(dt.Rows.Count <= index)
					index = 0;

				return Vit.GetFieldValue(dt.Rows[index], columnName);
			}
			else
				return "";
		}
		
//=====================================================================================================

		private string    GetCodeValue(string code, int index)
		{
			string val        = code;
			if (code.Trim().Length > 0 && code.Trim().Substring(0,1) == "&")
			{
				DateTime now = DateTime.Now;
				if(code.Trim() == "&ST")
					val = now.ToString("HHmm");
				else if(code.Trim() == "&ST6")
					val = now.ToString("HHmmss");
				else if(code.Trim() == "&SD")
					val = now.ToString("yyMMdd");
				else if(code.Trim() == "&SD8")
					val = now.ToString("yyyyMMdd");
				else if(code.Trim() == "&FSD")
					val = now.ToString("yyyyMMddHHmm");
				else
				{
					//String[] mathStr  = new String[]{"+","-","*","/"};
					val        = "";
					string sign       = "";
					ArrayList al      = GetFormulaArrayList(code.Trim(), index);
					bool isNum        = IsAllElementsNumbers(al);
					for(int i = 0; i < al.Count; i++)
					{
						if (isNum)
						{
							if(i%2 == 0)
							{
								if(i == 0)
									val = al[i].ToString();
								else if (sign != "")
								{
									int nVal = 0;
									if (val != "")
										nVal  = Int32.Parse(val); 		
									int n    = 0;
									if (al[i].ToString() != "")  
										n    = Int32.Parse(al[i].ToString());
									switch (sign)
									{
										case "+":
											nVal += n;
											goto OutputFormat;
										case "-":
											nVal -= n;
											goto OutputFormat;
										case "*":
											nVal *= n;
											goto OutputFormat;						
										case "/":
											nVal /= n;
											goto OutputFormat;
											OutputFormat:
												val = nVal.ToString();
											sign = "";
											break;
									}
								}
							}
							else
								sign = al[i].ToString();
						}
						else
							val += al[i].ToString();
					}
				}
			}
			return val;
		}
		
		private ArrayList GetFormulaArrayList(string formula, int index)
		{
			Char[] mathChars  = new Char[]{'+','-','*','/'};
			Char[] splitChars = new Char[]{' ','&','(',')'};
			
			StringBuilder sb = new StringBuilder();
			ArrayList al     = new ArrayList();
			Char[] c         = formula.ToCharArray();
	
			for(int i = 0; i < c.Length; i++)
			{
				if(IsExist(c[i], mathChars))
				{
					AddToArrayList(al, sb, index);
					al.Add(c[i].ToString());
				}
				else if(IsExist(c[i], splitChars))
					AddToArrayList(al, sb, index);
				else
					sb.Append(c[i]);
			}
			AddToArrayList(al, sb, index);
			return al;
		}
	
		private bool      IsExist(char c, char[] arr)
		{		
			for(int i = 0; i < arr.Length; i++)
			{
				if(arr[i] == c)
					return true;
			}
			return false;
		}
	
		private bool      IsExist(string s, string[] arr)
		{
			for(int i = 0; i < arr.Length; i++)
			{
				if(arr[i] == s)
					return true;
			}
			return false;
		}
	
		private void     AddToArrayList(ArrayList al, StringBuilder sb, int index)
		{
			if(sb.Length > 0)
			{
				string s = sb.ToString();
				int    i = s.IndexOf(":");
				if(i >= 0)
				{
					string f = s.Substring(i + 1);
					if(f.Length > 0)
					{
						f = f.Replace("Y", "y");
						f = f.Replace("m", "M");
						f = f.Replace("D", "d");
						f = f.Replace("h", "H");
						f = f.Replace("S", "s");
						f = f.Replace("HHMM", "HHmm");
					}
					else
						f = "yyyyMMdd";
					
					s = GetCodeField(s.Substring(0, i), index);
					if(s.Length > 0)
					{
						try
						{
							s = DateTime.Parse(s).ToString(f, DateTimeFormatInfo.InvariantInfo);
						}
						catch{}
					}
				}
				al.Add(GetCodeField(s, index));
				sb.Remove(0,sb.Length);
			}
		}

		private string    GetCodeField(string s, int index) //!
		{
			foreach(DataTable dt in DataFiles.Tables)
			{
				foreach(DataColumn dc in dt.Columns)
				{
					if(dc.ColumnName == s)
						return GetTableValue(dt, index, s);
				}
			}
			return s;
		}
	
		private bool      IsAllElementsNumbers(ArrayList al)
		{
			String[] mathStr  = new String[]{"+","-","*","/"};
			for(int i = 0; i < al.Count; i++)
			{
				string s = al[i].ToString();
				if(i%2 == 0)
				{
					if (!IsNumber(s))
						return false;
				}
				else
				{
					if (!IsExist(s, mathStr))
						return false;
				}
			}
			return true;
		}
	
		private bool      IsNumber(string s)
		{
			bool dot = false;
			for(int i = 0; i < s.Length; i++)
			{
				if(!Char.IsNumber(s, i) && (s != "." || (s == "." && dot == false)))
					return false;
				if (s == ".")
					dot = true;
			}
			return true;
		}
	
		
//---------------------------------------------------------------------------------------------
		
        private string    GetSegRow(ArrayList seg, int index)
		{
			if (seg.Count == 0)
				return "";

			DataRow hdrRow = GetRow(_hdrName, 0);
			DataRow dtlRow = GetRow(_dtlName, index);
			
			OutboundMapRowEventArgs e = new OutboundMapRowEventArgs(seg, hdrRow, dtlRow, DataFiles);
			
            OnRowCreated(e);            // calls procedure 'MapProcess_RowCreated' in OutManual.aspx.cs

			string s = RemoveEmptyElem(seg);        // remove empty trailing elements and sub-elements
			seg.Clear();                            // clear the current seg array
			return s;                               // return the completed segment to add to 'trans'
		}


		private string    GetSegRow(ArrayList seg, ArrayList sep, int index)
		{
			if (seg.Count == 0)                         // 'seg' contains only one segment at a time
				return "";                              // with each element in its own array[]

			StringBuilder sb = new StringBuilder();     // create a string out of the 'seg' array and 
			for(int i=0; i < seg.Count; i++)            // append them together and add to the 'sb'
			{
				if(sb.Length != 0)
				{
					sb.Append(sep[i - 1].ToString());       // take each elem from array & append as string
					// pick element or first sub element
					if(sep[i - 1].ToString().Trim() == Separator && i + 1 < seg.Count && sep[i].ToString() == SubElemSep && Separator != SubElemSep)
					{
						if(seg[i].ToString().Trim() != "" || seg[i + 1].ToString().Trim() == "")
						{
							sb.Append(seg[i].ToString());
							i++;
						}
						else
						{
							i++;
							sb.Append(seg[i].ToString());	
						}
					}
					else
						sb.Append(seg[i].ToString());
				}
				else
					sb.Append(seg[i].ToString());
			}
			seg.Clear();
			sep.Clear();
	
			string[] splitSeg  = sb.ToString().Split(Separator.ToCharArray());
			seg                = ConvertToArrayList(splitSeg);
				
			return GetSegRow(seg, index);
		}



		private string    RemoveEmptyElem(ArrayList seg)
		{
			ArrayList alSeg = new ArrayList();

			for(int i = 0; i < seg.Count; i++)
			{
                if (seg[i] == null)
                    seg[i] = string.Empty;

                string[] elem = seg[i].ToString().Split(SubElemSep.ToCharArray());

				ArrayList alElem = ConvertToArrayList(elem);
				alSeg.Add(RemoveEmptyToString(alElem, SubElemSep));
			}

			string s = RemoveEmptyToString(alSeg, Separator);
			return (s.IndexOf(Separator) >= 0)?s:string.Empty;
		}

		private ArrayList ConvertToArrayList(string[] arr)
		{
			ArrayList al = new ArrayList();
            foreach(string s in arr)
				al.Add(s);
			return al;
		}


		private string RemoveEmptyToString(ArrayList al, string sep)
		{
			StringBuilder sb = new StringBuilder();

			int lastIndex    = GetLastValueIndex(al);

			for(int i = 0; i <= lastIndex; i++)
			{
                if (IntchgHdrType == "UNB")                 // SAM 9/25/2019 Modified section to add sub-element separator ":" to elements 
                {                                           //               if sub-elements have no data. Was removing before.
                    if (sep == ":" && lastIndex >= i)       // example: Element 3 of IMD segment should be IMD+++:::DESCRIPTION, but it was removing and 
                    {                                       //          writing segment as: IMD+++DESCRIPTION
                        sb.Append(al[i]);

                        if (lastIndex > i)
                            sb.Append(sep);
                    }
                    else
                    {
                        if (sb.Length > 0)
                            sb.Append(sep);

                        sb.Append(al[i]);
                    }
                }
                else
                {
                    if (sb.Length > 0)
                        sb.Append(sep);

                    sb.Append(al[i]);
                }

                //sb.Append(al[i]);
			}
			return sb.ToString();
		}



		protected int     GetLastValueIndex(ArrayList al)
		{
			int lastIndex = -1;
			for(int i = 0; i < al.Count; i++)
			{
				if(al[i].ToString() != "") // (al[i].ToString().Trim() != "") vit 05/20/08 ISA 02, 04 ten spaces fix  
					lastIndex = i;
			}
			return lastIndex;
		}


		protected virtual void OnRowCreated(OutboundMapRowEventArgs e)
		{
			if (RowCreated != null)
				RowCreated(this, e);            // goes to procedure OutManual.MapProcess_RowCreated()
		}                                       // 'this' contains OutboundMapProcess variables

//==========================================================================================

        public void AddSegmentStart(ArrayList map, ArrayList segment)                   // called from frmoutmanual.AddSegment(....)
		{
			AddSegmentAt(map, segment, 0);
		}

        public void AddSegmentEnd(ArrayList map, ArrayList segment)                     // called from frmoutmanual.AddSegment(....)
		{
			ArrayList segments = CreateSegment(segment);
			foreach(object o in segments)
				map.Add(o);
		}
	
		public void AddSegmentAt(ArrayList map, ArrayList segment, int index)
		{
			if (index <= map.Count - 1)
			{
				ArrayList segments = CreateSegment(segment);
				map.InsertRange(index, segments);
			}
			else
				AddSegmentEnd(map, segment);
		}
	
		
//-------------------------------------------------------------------------------------------
		
        private ArrayList CreateSegment(ArrayList segment)
		{
			ArrayList seg    = new ArrayList();
			ArrayList segs   = new ArrayList();  
			int       maxRep = GetMaxRepeat(GetElementsAreaRepeat(segment));
			for (int i = 0; i < maxRep; i++)
			{
				for (int j = 0; j < segment.Count; j++)
					seg.Add(GetCodeValue(segment[j].ToString(), i));    //seg.Add(GetCodeValue(segment[j].ToString().Trim(), i));

                segs.Add(GetSegRow(seg, i));                            // calls frmoutmanual.MapProcess_RowCreated(...) and executes overlay for each segment.
				seg.Clear();
			}
			return segs;
		}
	
	
//*********************** GetElementsAreaRepeat *************************************

        private int[] GetElementsAreaRepeat(ArrayList al) 
		{
			int[] rep = new int[al.Count];
			for(int i=0; i < al.Count; i++)
			{
				string area = GetFieldArea(al[i].ToString().Trim());
				if (area != "")
					rep[i] = GetAreaRepeatCount(area);
				else
					rep[i] = 1;	
			}	
			return rep;
		}
	
		private string GetFieldArea(string val) 
		{
			string area = "";
			if(val.Length > 0 && val.Substring(0,1) == "&")
			{
				foreach(DataTable dt in DataFiles.Tables)
				{
					foreach(DataColumn dc in dt.Columns)
					{
						if(val.IndexOf(dc.ColumnName) >= 0)
						{
							if(dt.TableName == _hdrName)
								area = "H";
							if(dt.TableName == _dtlName)
								return "D";
						}
					}
				}
			}
			return area;
		}
	
		
//***********************************************************************************
		
        private int GetMaxRepeat(int[] rep)
		{
			int maxRep = 1;
			foreach(int i in rep)
			{
				if(maxRep < i)
					maxRep = i;
			}
			return maxRep;
		}
	
		
//------------------------ Read DataBase -------------------------------------
		
        private DataTable GetDataRecords(string SQL)
		{
			SqlDataAdapter da = new SqlDataAdapter(SQL,cn);
			return GetDataRecords(da);
		}
		private DataTable GetDataRecords(SqlCommand command)
		{
			SqlDataAdapter da = new SqlDataAdapter(command);
			return GetDataRecords(da);
		}
		private DataTable GetDataRecords(SqlDataAdapter da)
		{
			DataTable dt = new DataTable();
			da.Fill(dt);
			return dt;
		}
	}


	public class CLDSerial
	{
		private string    _qty;
		private string    _cntrCode;
		private ArrayList _serials;

		public CLDSerial()
		{
			_qty      = string.Empty;
			_cntrCode = string.Empty;
			_serials  = new ArrayList();
		}

		public string Qty
		{
			set{_qty = value;}
			get{return _qty;}
		}
		public string CntrCode
		{
			set{_cntrCode = value;}
			get{return _cntrCode;}
		}
		public ArrayList Serials
		{
			get{return _serials;}
		}
		public int SerialsCount
		{
			get{return _serials.Count;}
		}
		public bool IsEmpty
		{
			get{ return (SerialsCount == 0)?true:false;}
		}
		public void AddSerial(string serial)
		{
			_serials.Add(serial);
		}
	}

//--------------------------------------------------------------------------------------------------

    public class MANSerial
    {
        private string    _qty;
        private ArrayList _serials;

        public MANSerial()
        {
            _qty     = string.Empty;
            _serials = new ArrayList();
        }

        public string Qty
        {
            set { _qty = value; }
            get { return _qty; }
        }

        public ArrayList Serials
        {
            get { return _serials; }
        }
        public int SerialsCount
        {
            get { return _serials.Count; }
        }
        public bool IsEmpty
        {
            get { return (SerialsCount == 0) ? true : false; }
        }
        public void AddSerial(string serial)
        {
            _serials.Add(serial);
        }
    }




//----------------------------------------------------------------------------------------------------

}
