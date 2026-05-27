using System;
using System.Web.UI;

namespace FrontOffice.Edi.Components
{
	/// <summary>
	/// Summary description for TpTsInfo.
	/// </summary>
	public class TpTsInfo
	{
		private Pair _tp;
		private Pair _ts;
		
		public string Tp_Column
		{
			set
			{
				if(value != null)
					_tp.First = value.Trim();
			}
			get{return (string) _tp.First;}
		}
		
		public string Tp_Value
		{
			set
			{
				if(value != null)
					_tp.Second = value.Trim();
			}
			get{return (string) _tp.Second;}
		}

		public string Ts_Column
		{
			set
			{
				if(value != null)
					_ts.First = value.Trim();
			}
			get{return (string) _ts.First;}
		}

		public string Ts_Value
		{
			set
			{
				if(value != null)
					_ts.Second = value.Trim();
			}
			get{return (string) _ts.Second;}
		}

		public TpTsInfo()
		{
			_tp = new Pair("", "");
			_ts = new Pair("", "");
		}

		public bool IsExist()
		{
			if(this.TpIsExist() && this.TsIsExist())
				return true;
			return false;
 		}

		public bool TpIsExist()
		{
			if(this.Tp_Column != "" && this.Tp_Value != "")
				return true;
			return false;
		}

		public bool TsIsExist()
		{
			if(this.Ts_Column != "" && this.Ts_Value != "")
				return true;
			return false;
		}

		public bool Equals(TpTsInfo another)
		{
			if(this.Tp_Value == another.Tp_Value && this.Ts_Value == another.Ts_Value)
				return true;
			return false;
		}

	}
}
