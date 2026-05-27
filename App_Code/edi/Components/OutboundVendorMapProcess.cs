using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections;
using System.Text;
using System.Web.UI;
using System.IO;
using FrontOffice.Components;

namespace FrontOffice.Edi.Components
{
	/// <summary>
	/// Summary description for OutboundVendorMapProcess.
	/// </summary>
	
	public class OutboundVendorMapProcess
	{
		private SqlConnection cn;
		
		private string       _vend;
		private string       _poNo;
		private string       _relNo;
		private string       _itemNo;
		
		private string       _version;
		private string       _transSetId;
		
		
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
		private string		   _ackReq;
		private string		   _statusInd;
		private string		   _subElemSep;
		private string       _funcIdCode;
		private DateTime     _createDateTime;
		private string       _respAgencyCode;
		private int			   _GSGEcount;
		private int			   _STSEcount;
		private int          _UNBUNZcont;
		private string       _hdrName;
		private string       _dtlName;
		private int          _hashTotal;
		private int          _tsetCtlNoLen;
		private int          _intchgCtlNoLen;
		private int          _noOfIncGrps;
		private int          _dataIntchgCtlNo;
		private string       _dataIntchgDate;
		
	
		public event OutboundMapRowEventHandler RowCreated;
		
		public OutboundVendorMapProcess() : this ("", "", "", "", "", "")
		{
		}


		public OutboundVendorMapProcess(string vend, string poNo, string relNo, string itemNo, string version, string transSetId)
		{
			cn = new SqlConnection(System.Configuration.ConfigurationSettings.AppSettings["cn.ConnectionString"]);
			Separator         = "7E"; // ~ default
			SegTerm           = "0A";
			
			Vend              = vend;
			PoNum              = poNo;
			RelNo             = relNo;
			ItemNo            = itemNo;
			
			Version           = version;
			TransSetId        = transSetId;
			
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
		
		}

//******************************************************************************************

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
		
//----------------------------------------------------------------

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

//----------------------------------------------------------------	
		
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

//----------------------------------------------------------------	
		
		public string Vend
		{
			get {return _vend;}
			set {_vend = value;} 
		}
	
		public string PoNum
		{
			get {return _poNo;}
			set {_poNo = value;} 
		}
		
		public string RelNo
		{
			get {return _relNo;}
			set {_relNo = value;} 
		}

		public string ItemNo
		{
			get {return _itemNo;}
			set {_itemNo = value;} 
		}

//----------------------------------------------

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
	
		public string MapName
		{
			get { return "EDI40015";}             // X.12 Mapping Table

		  //get { return (this.IntchgHdrType == "UNB")?"EDI40016":"EDI40015";}
		}

//--------------------------------------------------------------------------------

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

		public string OutboundFileName
		{
			get {return _outboundFileName;}
			set 
			{
				if (value != null && value.Trim() != "")
					_outboundFileName = value.Trim();}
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
		
		
//================================================================================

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
		

//----------------------------------------------------------------------------------------------------


		public void BuildMap()
		{
			DataTable MapFile  = GetMap();
		
			ArrayList pair_map = new ArrayList();
			int level          = 0;
			foreach(string area in new String[]{"H", "D", "S"})
			{
				string filter   = @"Trans_Set_Area = '" + area + @"'";
				DataRow[] rows  = MapFile.Select(filter);

				ArrayList map   = new ArrayList();
				DataRow prev_dr = null;
				foreach(DataRow dr in rows)
				{
					if(map.Count > 0 && isNextSegment(prev_dr, dr))
						AddLevel(pair_map, map, level);
														
					GetLevel(dr, ref level);                        // get level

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
		
//----------------------------------------------------------------------------------
		
		private void GetLevel(DataRow dr, ref int level)
		{
			string seg  = Vit.GetFieldValue(dr, "Seg_Id");
			
			if(TransSetId == "830")
			{
				string num  = Vit.GetFieldValue(dr, "Elem_Num");
				string code = Vit.GetFieldValue(dr, "Elem_Code");

		//		if(seg == "LIN")
		//			level = 1;
				if(seg == "CTT" || seg == "ST" || seg == "SE" || seg == "SHP")
					level = 0;
			}
		}
	
//--------------------------------------------------------------------------------
		
		private void AddLevel(ArrayList pair_map, ArrayList map, int level)
		{
			foreach(DataRow dr in map)
			{
				Pair p = new Pair(dr, level);
				pair_map.Add(p);
			}
			map.Clear();
		}
	
//---------------------------------------------------------------------------------		
		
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
		
//----------------------------------------- BIND MAP ---------------------------------------------

		public ArrayList BindMap()
		{
			SetVendorHeaderAndDetail();

			DataFiles.Tables.Clear();
			DataFiles.Tables.Add(GetVendorHeader());
			

			DataFiles.Tables.Add(GetVendorDetail());
			ArrayList trans = new ArrayList(); 
			BindLevel(this.Map, trans);
			return trans;
		}
	

		private void SetVendorHeaderAndDetail()
		{
			string sql = "SELECT * FROM EDI70001 " + "WHERE (VENDORID  = '" + this.Vend   + "' AND " +
                                                            "PONUMBER  = '" + this.PoNum   + "' AND " +
															"RELEASENO = '" + this.RelNo  + "' AND " +
                                                            "ITEMNMBR  = '" + this.ItemNo + "')";
 
			string vn  = Vit.GetScalar(sql);
			if(vn != null)
			{
				_hdrName = "EDI70001";
				_dtlName = "EDI70002";
			}
			else
			{
				_hdrName = "EDI70003";                 // add history files here
				_dtlName = "EDI70004";
			}
		}


//--------------------------------------------------------------------------------------------

		private DataTable GetMap()
		{
			string Sql;
			
			Sql = "SELECT Trans_Set_Area, Seq_No, Seg_Pos, Seg_Id, Elem_Num, Elem_Code, Table_Name, Column_Name " +
	              "FROM " + MapName + " WHERE (Tp_Id = '" + Vend +
				  "' AND Trans_Set_Id = '" + TransSetId + "')";
			
			DataTable dt = GetDataRecords(Sql);
			dt.TableName = MapName;
			return dt;
		}
	
//-------------------------------------------------------------------------------------

		public DataTable GetTpId()
		{
			string Sql = "SELECT * FROM EDI00100" + " WHERE (Tp_Id = '" + Vend + "')";
			DataTable dt = GetDataRecords(Sql);
			dt.TableName = "EDI00100";
			
			return dt;
		}
		
//----------------------------------------------------------------------------------------

		private DataTable GetVendorHeader()
		{
			string Sql = "SELECT * FROM " + _hdrName + " WHERE (VENDORID  = '" + Vend   + "' AND " +
                                                               "PONUMBER  = '" + PoNum   + "' AND " +
														       "RELEASENO = '" + RelNo  + "' AND " +
                                                               "ITEMNMBR  = '" + ItemNo + "')";
			DataTable dt = GetDataRecords(Sql);
			dt.TableName = _hdrName;
			return dt;
		}
	

		private DataTable GetVendorDetail()
		{
			string Sql = "SELECT * FROM " + _dtlName + " WHERE (VENDORID  = '" + Vend   + "' AND " +
                                                               "PONUMBER  = '" + PoNum   + "' AND " +
                                                               "RELEASENO = '" + RelNo  + "' AND " +
                                                               "ITEMNMBR  = '" + ItemNo + "')";
			DataTable dt = GetDataRecords(Sql);
			dt.TableName = _dtlName;
			return dt;
		}
	
				
//---------------------------------------------------------------------------------------
		
			
		private void BindLevel(ArrayList map, ArrayList trans)
		{
			int level       = GetFirstRowLevel(map);
			int levelRepeat = GetLevelRepeatCount(level);

			for (int i = 0; i < levelRepeat; i++)
			{
				DataRow prev_dr = null;
				ArrayList seg   = new ArrayList();
				ArrayList  sep   = new ArrayList();
				foreach(object o in map)
				{
					Pair p       = (Pair) o;
					if (p.First.GetType().Equals(typeof(DataRow)))
					{
						DataRow dr = (DataRow) p.First;
						if(isNextSegment(prev_dr, dr))
						{
							AddSegmentLine(trans, seg, sep, i);
							seg.Add(Vit.GetFieldValue(dr, "Seg_Id"));
						}

						if(Vit.GetFieldValue(dr, "Sub_Elem_No") == "")
							sep.Add(Separator);
						else
							sep.Add(SubElemSep);

						seg.Add(GetElemValue(dr, i));
						prev_dr = dr;
					}
					else
					{
						AddSegmentLine(trans, seg, sep, i);
						BindLevel((ArrayList) p.First, trans);
					}
				}
				AddSegmentLine(trans, seg, sep, i);
			}
		}
			
//---------------------------------------------------------------------------------------
		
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
	
		private int       GetLevelRepeatCount(int level)
		{
			return (level != 1) ? DataFiles.Tables[_hdrName].Rows.Count : DataFiles.Tables[_dtlName].Rows.Count;
		}
	
	
	
//*****************************************************************************************		
		
		private void  AddSegmentLine(ArrayList trans, ArrayList seg, ArrayList sep, int index)
		{
			if(seg.Count > 0)
			{
				string segment = seg[0].ToString().Trim();
				AddLine(trans, seg, sep, index);
				
								
				switch(segment)
				{
					case "FST":
						AddSegmentFST(trans, seg, sep, index);
						break;
			
            //      case "N1":
			//			AddSegmentN1(trans, seg, sep, index);
			//			break;
				}
		
			}
		}
		

		private void      AddLine(ArrayList trans, ArrayList seg, ArrayList sep, int index)
		{
			string s = GetSegRow(seg, sep, index);
			if (s != "")
				trans.Add(s);
		}
	

//*********************************** FST SEGMENT *******************************************
		
		private void AddSegmentFST(ArrayList trans, ArrayList seg, ArrayList sep, int index)
		{
			DataTable dt = DataFiles.Tables[_dtlName];
			if(dt != null && dt.Rows.Count > 0)
			{
				
				string Dflt_Vnd = "DEFAULT        ";
				string Dflt_Itm = "                               ";
				int fa = 0;
				
                //DataTable tset  = Vit.GetDataRecords("SELECT * FROM EDI70010 WHERE VENDORID = '" + Vend + "' AND ITEMNMBR = '" + ItemNo + "'");
                //DataTable tsetd = Vit.GetDataRecords("SELECT * FROM EDI70010 WHERE VENDORID = '" + Dflt_Vnd + "' AND ITEMNMBR = '" + Dflt_Itm + "'");

                DataTable tset = Vit.GetDataRecords("SELECT * FROM VRD20005 WHERE VENDORID = '" + Vend + "' AND ITEMNMBR = '" + ItemNo + "'");
                DataTable tsetd = Vit.GetDataRecords("SELECT * FROM VRD20005 WHERE VENDORID = '" + Dflt_Vnd + "' AND ITEMNMBR = '" + Dflt_Itm + "'");
                
				if(tset != null && tset.Rows.Count > 0)          // if record exists in TMSET table
					fa = Vit.GetFieldValueInt(tset.Rows[0], "Fab_Authorization");     // "FABAUTHPERIOD");    // get period from Vendor file   
				else
				{
					if(tsetd != null && tsetd.Rows.Count > 0)
						fa = Vit.GetFieldValueInt(tsetd.Rows[0], "Fab_Authorization");  //"FABAUTHPERIOD");   // get period from default vendor file
				}
				
				int n = 1;							
				foreach(DataRow drDtl in dt.Rows)
				{
					DateTime rqd = (DateTime) drDtl["REQDATE"];
					string reqdt = rqd.ToString("yyyyMMdd");
					
					int netq = Vit.GetFieldValueInt(drDtl, "NETQTYREQD");
				
					ArrayList fstSeg = new ArrayList(); 
					
					fstSeg.Add("FST");
					fstSeg.Add(netq);

                    if (n <= fa)
                    {
                        fstSeg.Add("C");
                        fstSeg.Add("W");
                    }
                    else
                    {
                        fstSeg.Add("D");
                        fstSeg.Add("M");
                    }

					//fstSeg.Add("W");
					
                    fstSeg.Add(reqdt);
					AddNewSegment(trans, fstSeg, index);
					
					n += 1;
					HashTotal += netq;

				}
			}
		}


//************************************ N1 SEGMENT **********************************************

/*		private void AddSegmentN1(ArrayList trans, ArrayList seg, ArrayList sep, int index)
		{
			DataRow dr = GetRow(_dtlName, index);
			if(dr != null)
			{
				string Sql = "SELECT * FROM EDI00100" + " WHERE (Tp_Id = '" + Vend + "')";
				DataTable dt = GetDataRecords(Sql);
				DataRow rw = dt.Rows[0];

				string oii = (string) rw["Our_Intchg_Id"];
				string tii = (string) rw["Their_Intchg_Id"];
			
				if(trans[1].ToString().StartsWith("N1*MI") || trans[1].ToString().StartsWith("N1*ST") || trans[1].ToString().StartsWith("N1*SU"))
				{
					if(trans[1].ToString().StartsWith("N1*MI"))
					{
						ArrayList n1Seg = new ArrayList(); 
						n1Seg.Add("N1");
						n1Seg.Add("MI");
						n1Seg.Add("");
						n1Seg.Add("1");
						n1Seg.Add(oii);
						AddNewSegment(trans, n1Seg, index);

					}
				}
			}
		}
 */
         
					
//----------------------------------------------------------------------------------------		
		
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


		
//----------------------------------------------------------------------------------------
		
		private DataRow GetRow(string tname, int index)
		{
			DataTable dt = DataFiles.Tables[tname];
			return (dt != null && dt.Rows.Count > 0)?dt.Rows[index]:null;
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
					if(tab == "EDI70001")
						tab = this._hdrName;
					if(tab == "EDI70002")
						tab = this._dtlName;
				}
				val = GetTableValue(DataFiles.Tables[tab], index, col);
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
					String[] mathStr  = new String[]{"+","-","*","/"};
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
	
//-------------------------------------------------------------------------------------
	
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
				al.Add(GetCodeField(sb.ToString(), index));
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
	
		
//------------------------------------------------------------------------------------------

		private string    GetSegRow(ArrayList seg, int index)
		{
			if (seg.Count == 0)
				return "";

			DataRow hdrRow = GetRow(_hdrName, 0);
			DataRow dtlRow = GetRow(_dtlName, index);
			
			OutboundMapRowEventArgs e = new OutboundMapRowEventArgs(seg, hdrRow, dtlRow, DataFiles);
			OnRowCreated(e); 

			string s = RemoveEmptyElem(seg);
			seg.Clear();
			return s;
		}
	
		
		private string    GetSegRow(ArrayList seg, ArrayList sep, int index)
		{
			if (seg.Count == 0)
				return "";

			StringBuilder sb = new StringBuilder();
			for(int i=0; i < seg.Count; i++)
			{
				if(sb.Length != 0)
				{
					sb.Append(sep[i - 1].ToString());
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
				if(sb.Length > 0)
					sb.Append(sep);
				sb.Append(al[i]);
			}
			return sb.ToString();
		}
	
		
		protected int     GetLastValueIndex(ArrayList al)
		{
			int lastIndex = -1;
			for(int i = 0; i < al.Count; i++)
			{
                if (al[i].ToString() != "")       // sam 6/9/08 was - if(al[i].ToString().Trim() != "")
					lastIndex = i;                // to correct problem with 10 spaces in ISA 02 & 04
			}
			return lastIndex;
		}
	
		
		protected virtual void OnRowCreated(OutboundMapRowEventArgs e)
		{
			if (RowCreated != null)
				RowCreated(this, e);
		}

//===================================================================================

		public void AddSegmentStart(ArrayList map, ArrayList segment)
		{
			AddSegmentAt(map, segment, 0);
		}
	
		public void AddSegmentEnd(ArrayList map, ArrayList segment)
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
	
		
//-----------------------------------------------------------------------------------
	
		private ArrayList CreateSegment(ArrayList segment)
		{
			ArrayList seg    = new ArrayList();
			ArrayList segs   = new ArrayList();  
			int       maxRep = GetMaxRepeat(GetElementsAreaRepeat(segment));
			for (int i = 0; i < maxRep; i++)
			{
				for (int j = 0; j < segment.Count; j++)
					seg.Add(GetCodeValue(segment[j].ToString(), i)); //seg.Add(GetCodeValue(segment[j].ToString().Trim(), i));
				
				segs.Add(GetSegRow(seg, i));
				seg.Clear();
			}
			return segs;
		}
	
	
//**************************** GetElementsAreaRepeat *************************************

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
	
		private string GetFieldArea(string val) //!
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
	
		
//*********************************************************************************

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
	
		
//------------------------------- Read DataBase -------------------------------------
	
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
	
	
//----------------------------------------------- E N D -----------------------------------------

	}
}
