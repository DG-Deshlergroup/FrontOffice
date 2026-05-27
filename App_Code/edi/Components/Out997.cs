using System;
using System.Globalization;
using System.Collections;
using System.Data;
using System.Web;
using System.IO;
using FrontOffice.Components;
using FrontOffice.Edi.Components;

namespace FrontOffice.Edi.Components
{
	/// <summary>
	/// Summary description for Out997.
	/// </summary>
	public class Out997
	{
		private static OutboundMapProcess  mp;
		private static InboundEdiPreConvert iepc;

		private static Segment ISA;
		private static Segment GS;
		private static Segment ST;
		
		private static Segment UNB;
		private static Segment UNH;
					
		public Out997()
		{
			
		}

		public static void Create997(InboundEdiPreConvert inboundEdiPreConvert, string Tp, string path)
		{
			iepc = inboundEdiPreConvert;
			ISA = null; GS  = null;	ST  = null;
			UNB = null; UNH = null;

			string folder = GetTpFolder(Tp);

			if(Tp != "" && folder != "")
			{
				mp = new OutboundMapProcess();
				mp.Separator           = Convert.ToString(iepc.ElemSep, 16);
				mp.SegTerm			   = Convert.ToString(iepc.SegSep, 16);
				
				string sql   = @"SELECT * FROM EDI00100 WHERE Tp_Id = '" + Tp + "'";
				DataTable dt = Vit.GetDataRecords(sql);
				if(dt.Rows.Count > 0)
				{
					mp.OutboundFileName  = ((string) dt.Rows[0]["Outbound_File_Name"]).Trim() + ((iepc.TsType == "X12")?"_997":"_CONTRL");
					mp.SubElemSep		 =  (string) dt.Rows[0]["Sub_Elem_Sep"];
				}
				else
					return;

				ArrayList al  = new ArrayList();
				for(int i = 0; i < iepc.Segments.Count; i++)
				{
					if(iepc.TsType == "X12")
						BuildX12(iepc.Segments, i, al);

					if(iepc.TsType == "EDIFACT")
						BuildEDIFACT(iepc.Segments, i, al);
				}
			
				if(al.Count > 0)
				{
					Stream outputStream = null;
					try
					{
						outputStream = File.Open(path + "\\EdiDocs\\" + folder + "\\Outbox\\" + mp.OutboundFileName, FileMode.Append, FileAccess.Write, FileShare.ReadWrite);
						foreach(string s in al)
						{
							char[] charArray = s.ToCharArray();
							foreach(char c in charArray)
								outputStream.WriteByte(Convert.ToByte(c));
							if(s.Substring(0,3) == "ISA")
							{
								outputStream.WriteByte(Convert.ToByte(mp.Separator.ToCharArray()[0]));
								outputStream.WriteByte(Convert.ToByte(mp.SubElemSep.ToCharArray()[0]));
							}
							if(s.Substring(0,3) == "UNB")
							{
								for(int j=0; j < 2; j++)
									outputStream.WriteByte(Convert.ToByte(mp.Separator.ToCharArray()[0]));
							}
							outputStream.WriteByte(Convert.ToByte(mp.SegTerm.ToCharArray()[0]));
						}
					}
					catch(Exception e)
					{
						string m = e.Message;
						string t = e.StackTrace;
					}
					finally
					{
						outputStream.Close();
					}
				}
			}
		}
		private static void BuildX12(ArrayList seg, int i, ArrayList al)
		{
			Segment s = (Segment) seg[i];
			switch (s.SegmentName)
			{
				case "ISA":
					ClearSegments(0);
					if (IsNot997(seg, i + 1, "IEA"))
					{
						ISA = s;
						BuildISA(al);
					}
					break;
				case "GS":
					ClearSegments(1);
					if (IsNot997(seg, i + 1, "GE"))
					{
						GS = s;
						BuildGS(al);
					}
					break;
				case "ST":
					ClearSegments(2);
					if (IsNot997(seg, i, "ST"))
					{
						ST = s;
						BuildST(al);
						BuildAK1(al);
						BuildAK2(al);
						BuildAK5(al);
						BuildAK9(al, NextGE(seg, i + 1));
					}
					break;
				case "SE":
					BuildSE(al);
					ClearSegments(2);
					break;
				case "GE":
					BuildGE(al);
					break;
				case "IEA":
					BuildIEA(al, s);
					ClearSegments(0);
					break;
			}
		}
		private static void BuildEDIFACT(ArrayList seg, int i, ArrayList al)
		{
			Segment s = (Segment) seg[i];
			switch (s.SegmentName)
			{
				case "UNB":
					ClearSegments(0);
					if (IsNot997(seg, i + 1, "UNZ"))
					{
						UNB = s;
						BuildUNB(al);
					}
					break;
				case "UNG":
					mp.UNBUNZcount++;
					break;
				case "UNH":
					ClearSegments(2);
					if (IsNot997(seg, i, "UNH"))
					{
						UNH = s;
						BuildUNH(al);
						BuildUCI(al);
						BuildUCM(al);
					}
					break;
				case "UNT":
					BuildUNT(al);
					ClearSegments(2);
					break;
				case "UNZ":
					BuildUNZ(al, s);
					mp.UNBUNZcount = 0;
					ClearSegments(0);
					break;
			}
		}
		private static bool IsNot997(ArrayList seg, int fromIndex, string toSeg)
		{
			bool status = false;
			for(int i = fromIndex; i < seg.Count; i++)
			{
				Segment s = (Segment) seg[i];
				
				if(iepc.TsType == "X12" && 
				   s.SegmentName == "ST" && 
				   s.Elements.Length > 0 &&
				   s.Elements[0] != "997")
				    status = true;
				
				if(iepc.TsType == "EDIFACT" && 
					s.SegmentName == "UNH" && 
					s.Elements.Length > 1 &&
					s.Elements[1].Split(new char[]{':'})[0] != "CONTRL")
					status = true;

				if(s.SegmentName == toSeg)
                    break;	
			}
			return status;
		}
		private static Segment NextGE(ArrayList seg, int fromIndex)
		{
			for(int i = fromIndex; i < seg.Count; i++)
			{
				Segment s = (Segment) seg[i];
				if(s.SegmentName == "GE")
					return s;
			}
			return null;
		}
		private static void ClearSegments(int level)
		{
			switch (level)
			{
				case 0:
					ISA  = null;
					UNB  = null;
					goto case 1;
				case 1:
					GS  = null;
					goto case 2;
				case 2:
                    ST  = null;
					UNH = null;
					break;
			}
		}
		private static void BuildAK1(ArrayList al)
		{
			if(GS != null && GS.Elements.Length > 5)
			{
				string[] s = new string[]{"AK1", GS.Elements[0],
											 GS.Elements[5]};
				mp.AddSegmentEnd(al, new ArrayList(s));
			}
		}
		private static void BuildAK2(ArrayList al)
		{
			if(ST != null && ST.Elements.Length > 1)
			{
				string[] s = new string[]{"AK2", ST.Elements[0],
											 ST.Elements[1]};
				mp.AddSegmentEnd(al, new ArrayList(s));
			}
		}
		private static void BuildAK5(ArrayList al)
		{
			string[] s = new string[]{"AK5", "A"};
			mp.AddSegmentEnd(al, new ArrayList(s));
		}
		private static void BuildAK9(ArrayList al, Segment GE)
		{
			if(GE != null && GE.Elements.Length > 0)
			{
				string[] s = new string[]{"AK9", "A",
											 GE.Elements[0],
											 GE.Elements[0],
											 GE.Elements[0]};
				mp.AddSegmentEnd(al, new ArrayList(s));
			}
		}
		private static void BuildIEA(ArrayList al, Segment IEA)
		{
			if(ISA != null && GS != null && IEA != null && GS.Elements.Length > 5 && IEA.Elements.Length > 0)
			{
				string[] s = new string[]{"IEA", IEA.Elements[0], ISA.Elements[12]};            // SAM 2/4/2015 was  GS.Elements[5]};
				mp.AddSegmentEnd(al, new ArrayList(s));
			}
		}

//=================================== SAM - 9/1/2010 MADE CORRECTION TO ISA Segment for 997.

		private static void BuildISA(ArrayList al)
		{
			if(ISA != null && ISA.Elements.Length > 14)
			{
				string[] s = new string[]{"ISA", ISA.Elements[0],
											 mp.AuthInfo,           // ISA.Elements[1],         // sam 2/4/2015 
											 ISA.Elements[2],
											 mp.SecInfo,            // ISA.Elements[3],         // sam 2/4/2015
											 ISA.Elements[6],       // SAM WAS 4, CHANGED TO 6
											 string.Format("{0,-15}", ISA.Elements[7]),         // sam 2/4/2015
											 ISA.Elements[4],       // SAM WAS 6, CHANGED TO 4
											 string.Format("{0,-15}", ISA.Elements[5]),         // sam 2/4/2015

											 mp.CreateDateTime.ToString("yyMMdd", DateTimeFormatInfo.InvariantInfo), 
											 mp.CreateDateTime.ToString("HHmm", DateTimeFormatInfo.InvariantInfo),
											 ISA.Elements[10],
											 ISA.Elements[11],
											 ISA.Elements[12],
											 ISA.Elements[13],
											 ISA.Elements[14]};
				mp.AddSegmentEnd(al, new ArrayList(s));
			}
		}
		private static void BuildGE(ArrayList al)
		{
			if(GS != null && GS.Elements.Length > 5)
			{
				string[] s = new string[]{"GE", "1", 
											 GS.Elements[5]};
				mp.AddSegmentEnd(al, new ArrayList(s));
			}
		}
		private static void BuildGS(ArrayList al)
		{
			if(GS != null && GS.Elements.Length > 7)
			{
				string[] s = new string[]{"GS", "FA",
											 GS.Elements[2],
											 GS.Elements[1],
											 GS.Elements[3],        //   mp.CreateDateTime.ToString("yyMMdd", DateTimeFormatInfo.InvariantInfo),  // sam 2/4/2015
											 mp.CreateDateTime.ToString("HHmm", DateTimeFormatInfo.InvariantInfo),
											 GS.Elements[5],
											 GS.Elements[6],
											 GS.Elements[7]};

				mp.AddSegmentEnd(al, new ArrayList(s));
			}
		}
		private static void BuildSE(ArrayList al)
		{
			if(ST != null && ST.Elements.Length > 1)
			{
				string[] s = new string[]{"SE", "6", ST.Elements[1]};
				mp.AddSegmentEnd(al, new ArrayList(s));
			}
		}
		private static void BuildST(ArrayList al)
		{
			if(ST != null && ST.Elements.Length > 1)
			{
				string[] s = new string[]{"ST", "997", ST.Elements[1]};
				mp.AddSegmentEnd(al, new ArrayList(s));
			}
		}
		private static void BuildUCI(ArrayList al)
		{
			if(UNB != null && UNB.Elements.Length > 4)
			{
				string[] s = new string[]{"UCI", UNB.Elements[4],
											 UNB.Elements[2],
											 UNB.Elements[1],
											 "7"};
				mp.AddSegmentEnd(al, new ArrayList(s));
			}
		}
		private static void BuildUCM(ArrayList al)
		{
			if(UNH != null && UNH.Elements.Length > 1)
			{
				string[] s = new string[]{"UCM", UNH.Elements[0],
											 UNH.Elements[1],
											 "7"};
				mp.AddSegmentEnd(al, new ArrayList(s));
			}
		}
		private static void BuildUNB(ArrayList al)
		{
			if(UNB != null && UNB.Elements.Length > 6)
			{
				string[] s = new string[]{"UNB", UNB.Elements[0],
											 UNB.Elements[2],
											 UNB.Elements[1],
											 string.Format("{0}:{1}",
											 mp.CreateDateTime.ToString("yyMMdd", DateTimeFormatInfo.InvariantInfo), 
											 mp.CreateDateTime.ToString("HHmm", DateTimeFormatInfo.InvariantInfo)),
											 UNB.Elements[4],
											 UNB.Elements[5],
											 UNB.Elements[6],
											};
				mp.AddSegmentEnd(al, new ArrayList(s));
			}
		}
		private static void BuildUNH(ArrayList al)
		{
			if(UNH != null && UNH.Elements.Length > 0)
			{
				string[] s = new string[]{"UNH", UNH.Elements[0], "CONTRL:2:2:UN"};
				mp.AddSegmentEnd(al, new ArrayList(s));
			}
		}
		private static void BuildUNT(ArrayList al)
		{
			if(UNH != null && UNH.Elements.Length > 0)
			{
				string[] s = new string[]{"UNT", "4", UNH.Elements[0]};
				mp.AddSegmentEnd(al, new ArrayList(s));
			}
		}
		private static void BuildUNZ(ArrayList al, Segment UNZ)
		{
			if(UNB != null && UNZ != null && UNZ.Elements.Length > 1)
			{
				string[] s = new string[]{"UNZ", (mp.UNBUNZcount == 0)?"1":mp.UNBUNZcount.ToString(), UNZ.Elements[1]};
				mp.AddSegmentEnd(al, new ArrayList(s));
			}
		}
		private static Segment FindFromBeginning(string segName, ArrayList segments)
		{
			for(int i = 0; i < segments.Count; i++)
			{
				Segment s = (Segment) segments[i];
				if(s.SegmentName == segName)
					return s;
			}
			return null;
		}
		private static Segment FindFromEnd(string segName, ArrayList segments)
		{
			for(int i = segments.Count - 1; i >= 0; i--)
			{
				Segment s = (Segment) segments[i];
				if(s.SegmentName == segName)
					return s;
			}
			return null;
		}
		private static string GetTpFolder(string tp)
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
	}
}
