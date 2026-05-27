using System;
using System.Collections;
using System.Data;

namespace FrontOffice.Edi.Components
{
	/// <summary>
	/// Summary description for OutboundMapRowEventArgs.
	/// </summary>
	public class OutboundMapRowEventArgs : EventArgs
	{
		private ArrayList _row;
		private DataRow   _hdrrow;
		private DataRow   _dtlrow;
		private DataSet   _dataFiles;
		public OutboundMapRowEventArgs(ArrayList row, DataRow hdrrow, DataRow dtlrow, DataSet dataFiles)
		{
			_row		= row;
			_hdrrow		= hdrrow;
			_dtlrow		= dtlrow;
			_dataFiles	= dataFiles;
		}
		public ArrayList Row
		{
			get { return _row; }
			set { _row = value; }
		}
		public DataRow HdrRow
		{
			get { return _hdrrow; }
		}
		public DataRow DtlRow
		{
			get { return _dtlrow; }
		}
		public DataSet DataFiles
		{
			get { return _dataFiles; }
		}
	}
}
