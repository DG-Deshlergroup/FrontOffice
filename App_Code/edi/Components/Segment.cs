using System;
using System.Collections;

namespace FrontOffice.Edi.Components
{
	/// <summary>
	/// Summary description for Segment.
	/// </summary>
	public class Segment
	{
		private string    _segmentName;
		private ArrayList _elements;
	
        public string SegmentName
		{
			set {_segmentName = value;}
			get {return _segmentName;}
		}
		
        public string[] Elements
		{
			get 
			{
				string[] elements = new string[this.Count];
				_elements.CopyTo(elements);
				return elements;
			}
		}
		
        public int    Count
		{
			get {return _elements.Count;}
		}
		public        Segment():
			this(string.Empty)
		{}
		public        Segment(string segmentName)
		{
			SegmentName = segmentName;
			_elements = new ArrayList();
		}
		public int    AddElement(string elementValue)
		{
			return _elements.Add(elementValue);
		}
		public bool   RemoveElementAt(int index)
		{
			if(index < _elements.Count)
                _elements.RemoveAt(index);
			else
				return false;
			return true;
		}
		public bool   ClearElementAt(int index)
		{
			if(index < _elements.Count)
				_elements[index] = "";
			else
				return false;
			return true;
		}
		public bool   SetElementAt(string elementValue, int index)
		{
			if(index < _elements.Count)
				_elements[index] = elementValue;
			else
				return false;
			return true;
		}
		public string GetElementAt(int index)
		{
			if(index < _elements.Count)
				return _elements[index].ToString();
			else
				return null;
		}
	}
}
