using System;
using System.Collections;

namespace FrontOffice.Edi.Reports
{
	public class KeyValues
	{
		private string _tp;
		private string _version;
		private string _dversion;
		private string _trans;
		private string _tsType;
		private string _contr;
		private string _segment;
		private string _rlseNo;
		private DateTime _recDate;
		private ArrayList _elements;
		private string _sendId;
		private string _recvId;
		private string _transDate;
		private string _transTime;
		private string _schedType;
		
		public KeyValues()
		{
			_tp = ""; _version = ""; _dversion = ""; _trans = ""; _tsType = ""; _contr = ""; _segment = ""; _rlseNo = "";
			_recDate = new DateTime();
			_elements = new ArrayList();
			_sendId = ""; _recvId = ""; _transDate = ""; _transTime = ""; _schedType = "";
		}
		public string Tp
		{
			set { _tp = value; }
			get { return _tp; }
		}
		public string Version
		{
			set { _version = value; }
			get { return _version; }
		}
		public string DictionaryVersion
		{
			set { _dversion = value; }
			get { return _dversion; }
		}
		public string TransSet
		{
			set { _trans = value; }
			get { return _trans; }
		}
		public string TsType
		{
			set { _tsType = value; }
			get { return _tsType; }
		}
		public string ControlNo
		{
			set { _contr = value; }
			get { return _contr; }
		}
		public string Segment
		{
			set { _segment = value; }
			get { return _segment; }
		}
		public DateTime RecDate
		{
			set { _recDate = value; }
			get { return _recDate; }
		}
		public string SendId
		{
			set { _sendId = value; }
			get { return _sendId; }
		}
		public string RecvId
		{
			set { _recvId = value; }
			get { return _recvId; }
		}
		public string TransDate
		{
			set { _transDate = value; }
			get { return _transDate; }
		}
		public string TransTime
		{
			set { _transTime = value; }
			get { return _transTime; }
		}
		public string ReleaseNo
		{
			set { _rlseNo = value; }
			get { return _rlseNo; }
		}
		public string SchedType
		{
			set { _schedType = value; }
			get { return _schedType; }
		}
		public string GetElement(int pos, int subPos)
		{
			if (pos > 0 && pos <= _elements.Count) 
			{
				object o = _elements[pos];
				if (o != null)
				{
					string s = o.ToString();
					if (subPos > 0)
					{
						string[] se = s.Split(new char[]{':'});
						if(subPos <= se.Length)
						{
							//special case
							if(this.TransSet == "GNRL" && this.Segment == "FTX")
							{
								s  = s.Replace("?:", "^");
								se = s.Split(new Char[]{':'});
					
								for(int i = 0; i < se.Length; i++)
								{
									se[i] = se[i].Replace("^", ":");
									if(se[i] == ".")
										se[i] = "";
								}
							}

							return se[subPos - 1];
						}
					}
					else
						return s;
				}
			}
			return null;
		}
		public void ClearElements()
		{
			_elements.Clear();
		}
		public void AddElement(object e)
		{
			_elements.Add(e);
		}
		public int CountElements()
		{
			return _elements.Count; 
		}
	}

}
