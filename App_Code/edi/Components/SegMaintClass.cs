namespace FrontOffice.Edi.Components
{
	/// <summary>
	/// Summary description for SegMaintClass.
	/// </summary>

	public class SegMaintClass
	{
		private string _VersNo;
		private string _SegId;
		private string _SegRefNo;
		private string _SegRefReq;
		private string _ElemId;
		private string _ElemName;
		private string _ElemType;
		private string _ElemMinLen;
		private string _ElemMaxLen;
		private string _ElemCode;
		private string _ElemCodeDesc;

		public SegMaintClass()
		{
			//
			// TODO: Add constructor logic here
			//

			_VersNo       = string.Empty;
			_SegId        = string.Empty;
			_SegRefNo     = string.Empty;
			_SegRefReq    = string.Empty;
			_ElemId       = string.Empty;
			_ElemName     = string.Empty;
			_ElemType     = string.Empty;
			_ElemMinLen   = string.Empty;
			_ElemMaxLen   = string.Empty;
			_ElemCode     = string.Empty;
			_ElemCodeDesc = string.Empty;

		}


		public string VersNo
		{
			get {return _VersNo;}
			set {_VersNo = value;}
		}

		public string SegId
		{
			get {return _SegId;}
			set {_SegId = value;}
		}
		
		public string SegRefNo
		{
			get {return _SegRefNo;}
			set {_SegRefNo = value;}
		}

		public string SegRefReq
		{
			get {return _SegRefReq;}
			set {_SegRefReq = value;}
		}

		public string ElemId
		{
			get {return _ElemId;}
			set {_ElemId = value;}
		}
		
		public string ElemName
		{
			get {return _ElemName;}
			set {_ElemName = value;}
		}
		
		public string ElemType
		{
			get {return _ElemType;}
			set {_ElemType = value;}
		}

		public string ElemMinLen
		{
			get {return _ElemMinLen;}
			set {_ElemMinLen = value;}
		}

		public string ElemMaxLen
		{
			get {return _ElemMaxLen;}
			set {_ElemMaxLen = value;}
		}

		public string ElemCode
		{
			get {return _ElemCode;}
			set {_ElemCode = value;}
		}

		public string ElemCodeDesc
		{
			get {return _ElemCodeDesc;}
			set {_ElemCodeDesc = value;}
		}

	}
}
