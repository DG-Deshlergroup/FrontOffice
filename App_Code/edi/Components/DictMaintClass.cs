namespace FrontOffice.Edi.Components
{
	/// <summary>
	/// Summary description for DictMaintClass.
	/// </summary>

	public class DictMaintClass
	{
		private string _VersNo;
		private string _TsId;
		private string _TsArea;
		private string _TsPos;
		private string _SegId;
		private string _SegName;
		private string _TsName;
		private string _TsReq;
		private string _TsMaxUse;
		private string _TsLoopId;
		private string _TsLoopRpt;
			
		public DictMaintClass()
		{
			//
			// TODO: Add constructor logic here
			//
				
			_VersNo    = string.Empty;
			_TsId      = string.Empty;
			_TsArea    = string.Empty;
			_TsPos     = string.Empty;
			_SegId     = string.Empty;
			_SegName   = string.Empty;
			_TsName    = string.Empty;
			_TsReq     = string.Empty;
			_TsMaxUse  = string.Empty;
			_TsLoopId  = string.Empty;
			_TsLoopRpt = string.Empty;

		}

		public string VersNo
		{
			get {return _VersNo;}
			set {_VersNo = value;}
		}

		public string TsId
		{
			get {return _TsId;}
			set {_TsId = value;}
		}
		
		public string TsArea
		{
			get {return _TsArea;}
			set {_TsArea = value;}
		}

		public string TsPos
		{
		    get {return _TsPos;}
			set {_TsPos = value;}
		}

		public string SegId
		{
			get {return _SegId;}
			set {_SegId = value;}
		}
		
		public string SegName
		{
			get {return _SegName;}
			set {_SegName = value;}
		}
		
		public string TsName
		{
			get {return _TsName;}
			set {_TsName = value;}
		}

		public string TsReq
		{
			get {return _TsReq;}
			set {_TsReq = value;}
		}

		public string TsMaxUse
		{
			get {return _TsMaxUse;}
			set {_TsMaxUse = value;}
		}

		public string TsLoopId
		{
			get {return _TsLoopId;}
			set {_TsLoopId = value;}
		}

		public string TsLoopRpt
		{
			get {return _TsLoopRpt;}
			set {_TsLoopRpt = value;}
		}

	}
}

