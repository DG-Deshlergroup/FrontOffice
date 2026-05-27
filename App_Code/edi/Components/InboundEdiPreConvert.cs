using System;
using System.Collections;
using System.Text;
using System.IO;
using FrontOffice.Edi.Components;

namespace FrontOffice.Edi.Components
{
	/// <summary>
	/// Summary description for InboundEdiPreConvert.
	/// </summary>
	public class InboundEdiPreConvert
	{
        byte nextByte = 0;                  // SAM 8/29/12


		private string	  _filepath;
		private ArrayList _segments;
		private byte      _segSep;
		private byte      _elemSep;
		private string    _tsType;

		public string FilePath
		{
			set {_filepath = value;}
			get {return _filepath;}
		}
		public byte SegSep
		{
			get {return _segSep;}
		}
		public byte ElemSep
		{
			get {return _elemSep;}
		}
		public ArrayList Segments
		{
			get {return _segments;}
		}
		public string TsType
		{
			get {return _tsType;}
		}
		public InboundEdiPreConvert() :
			this(string.Empty)
		{}
		public InboundEdiPreConvert(string InputFilePath)
		{
			_filepath = InputFilePath;
			_segments = new ArrayList();
			_segSep   = 0;
			_elemSep   = 0;
		}
		public ArrayList Process()
		{
			_segments.Clear();
			_segSep  = 0;
			_elemSep = 0;
			_tsType  = string.Empty;

			if (File.Exists(_filepath))
			{	
				Stream inputStream			  = null;
				BufferedStream bufferedInput  = null;
			
				const int SizeBuff = 1024;
				byte[] buffer = new Byte[SizeBuff];
				ArrayList bufferList = new ArrayList();

				int bytesRead;
				const byte A = 65, B = 66, G = 71, H = 72, I = 73, N = 78, S = 83, U = 85; 
				bool checkForS = false;
				bool checkForN = false;
				bool checkForH = false;

				bool check_I = false;
				bool check_S = false;

				bool check_U = false;
				bool check_N = false;

                string elemFlag = "N";

                try
                {
                    inputStream = File.OpenRead(_filepath);
                    bufferedInput = new BufferedStream(inputStream);

                    while ((bytesRead = bufferedInput.Read(buffer, 0, SizeBuff)) > 0)
                    {
                        for (int i = 0; i < bytesRead; i++)
                        {
                            byte b = buffer[i];                 // check each char in file

                            if ((i + 1) < bytesRead)
                                nextByte = buffer[i + 1];       // sam to check next char after ISA

                            _tsType = GetTsType(_tsType, b);    // if first char of file is "I" then ISA..."U" = UNB

                            if (_tsType == "X12") // at ISA
                                ResetSegSep(ref _segSep, ref check_I, ref check_S, b, new byte[] { I, S, A }, bufferList);

                            if (_tsType == "EDIFACT") // at UNB
                                ResetSegSep(ref _segSep, ref check_U, ref check_N, b, new byte[] { U, N, B }, bufferList);

                            if (_tsType != string.Empty)
                                bufferList.Add(b);              // add each char read to bufferList

                            if (elemFlag == "Y")            // sam 8/10/12 new check
                            {
                                _elemSep = b;               // get elemsep and
                                elemFlag = "N";             // reset flag for next ISA or UNB
                            }

                            if (_segSep == 0)
                            {
                                if (_tsType == "X12")
                                {
                                    if (checkForS)               // if "G" is found in "GS" then get _segSep
                                    {
                                        checkForS = false;
                                        if (b == S && bufferList.Count >= 3)    // if next char is an "S" for "GS"
                                        {

                                            if (IsAlphaNumeric((byte)bufferList[bufferList.Count - 3]) == false)
                                            {                                                                                            
                                                _segSep = (byte)bufferList[bufferList.Count - 3];   // get sep

                                                //if (_segSep == (byte)10 || _segSep == (byte)13)             // SAM 10/31/23 if segment contains 'LF' OR 'CR' Then check previous byte for segment terminator.
                                                //    _segSep = (byte)bufferList[bufferList.Count - 4];

                                                //if (_segSep == (byte)10 || _segSep == (byte)13)             // SAM "" same thing ....
                                                //    _segSep = (byte)bufferList[bufferList.Count - 5];
                                            }

                                            elemFlag = "Y";     // SAM 8/10/12 set flag for elemsep

                                        }
                                    }
                                    if (b == G)                  // searching for "G" in "GS" segment
                                        checkForS = true;       // set flag to true when found
                                }

                                if (_tsType == "EDIFACT")
                                {
                                    if (checkForH)
                                    {
                                        checkForH = false;
                                        if (b == H && bufferList.Count >= 4)
                                        {
                                            if (IsAlphaNumeric((byte)bufferList[bufferList.Count - 4]) == false)
                                                //_segSep = (byte) bufferList[bufferList.Count - 4];
                                                _segSep = (byte)39;     // hex(27) '

                                            elemFlag = "Y";     // sam 8/10/12 set flag for elemsep
                                        }
                                    }
                                    if (checkForN)
                                    {
                                        checkForN = false;
                                        if (b == N)                     // N=78  for UNH
                                            checkForH = true;
                                    }
                                    if (b == U)                          // U=85  for UNH
                                        checkForN = true;
                                }
                            }

                        }
                        if (_segSep != 0)
                            ProcessOutput(bufferList, _segSep);     // process each set of 1024 bytes.
                    }
                }
                catch (Exception e)                     // sam 1/11/2016 added "Exception e"
                {
                    string s = e.StackTrace;            // sam 1/11/2016 added messages to Exception so to see errors
                    string m = e.Message;
                }
				finally
				{
					if (bufferedInput != null)
						bufferedInput.Close();
					if (inputStream != null)
						inputStream.Close();
				}
			}
			return _segments;
		}

		private string GetTsType(string type, byte b)
		{
			if(type == string.Empty)            // if type = empty then check first letter of file.
			{
				if(b == 73)           // I
					type = "X12";
				if(b == 85)           // U
					type = "EDIFACT";
			}
			return type;
		}

//=====================================================================================================

		private void ResetSegSep(ref byte segSep, ref bool check1, ref bool check2, byte val, byte[] checkVal, ArrayList bufferList)
		{
			
			if(val == checkVal[0])
				check1 = true;
			else if(check1 && val == checkVal[1])
				check2 = true;
			else if(check1 && check2 && val == checkVal[2])
			{
				if(segSep != 0)
				{
                    if (IsAlphaNumeric((byte)nextByte) == false)    // sam added 8/15/12 to check next char
                    {                                               // after ISA because was hitting here

                        // if next char after ISA is not a space and if the char before ISA is not alphanumberic then write
                        if (nextByte != 32 && bufferList.Count >= 3 && IsAlphaNumeric((byte)bufferList[bufferList.Count - 3]) == false)     // sam 1/11/2016 checked count of bufferlist
                        {
                            ProcessOutput(bufferList, segSep);          // if word was "DISAGREES".
                            segSep   = 0;
                            _elemSep = 0;       // sam 3/8/12 added line to reset _elemSep for each new ISA/UNB
                        }   
                    }
				}
			}
			else
			{
				check1 = false;
				check2 = false;
			}
		}

//================================================================================================
        
        private void ProcessOutput(ArrayList buffer, byte sep)
		{
			int index;
			do
			{
				index = buffer.IndexOf(sep);
				if(index >= 0)
				{
					ArrayList byteArrayList = new ArrayList();

					for(int i=0; i < index; i++)
						byteArrayList.Add(buffer[i]);

					buffer.RemoveRange(0,index + 1);
					writeSegment(byteArrayList); 
				}
			}while(index >= 0);
		}


		private void writeSegment(ArrayList byteArrayList)
		{
                                // sam 8/10/12 remmed 3 lines below so not check for elemsep.
                                //     doing that above in "Process()" procedure.
            //if(_elemSep == 0)                          // sam 3/8/12 was not getting reset for
            //    _elemSep = getElemSep(byteArrayList);  // each new ISA. Reset above in "ResetSegSep" proc. 
            //                                           // If two files had two diff elemsep it was
                                                         // causing the second file to not get processed.
			if(_elemSep != 0)                                                                   
			{
				Segment seg = new Segment();
				int pos = 0;
				int index;
				do
				{
					index = byteArrayList.IndexOf(_elemSep);
					string element = "";
					if(index >= 0)
					{
						element = getStringFromArrayList(byteArrayList, index);
						byteArrayList.RemoveRange(0,index + 1);
					}
					else
					{
						int count = byteArrayList.Count;
						if (count > 0)
						{
							element = getStringFromArrayList(byteArrayList, count);
							byteArrayList.RemoveRange(0,count);
						}
					}
					if (pos == 0)
                        seg.SegmentName = element.Trim(); // mod vit DSAD 
					else
						seg.AddElement(element.Trim());     // SAM - 9/5/12 added "Trim()" 
					
					pos++;
				}
               	while(index >= 0);

                string lastseg = "N";
                if (!seg.SegmentName.Equals(string.Empty))
                {
                    if (seg.SegmentName == "UNZ" && seg.Elements[0].Trim() == "1" && seg.Elements[1].Trim() == "18004")
                        lastseg = "Y";

                    _segments.Add(seg);
                }
			}
		}

		private string getStringFromArrayList(ArrayList byteArrayList, int count)
		{
			byte[] byteArray = new Byte[count];
			byteArrayList.CopyTo(0, byteArray, 0, count);
			ASCIIEncoding AE = new ASCIIEncoding();
			return AE.GetString(byteArray);
		}

		private byte getElemSep(ArrayList byteArrayList)
		{
            if (byteArrayList.Count >= 3 && (byte) byteArrayList[0] == 85
                && (byte) byteArrayList[1] == 78 && (byte) byteArrayList[2] == 65) // skip UNA segment EDIFACT
                return 0;
            
            for (int i=0; i < byteArrayList.Count; i++)
			{
				if (IsAlphaNumeric((byte) byteArrayList[i]) == false)
					return (byte) byteArrayList[i];
			}
			return 0;
		}
		private bool IsAlphaNumeric(byte b)
		{
			if ((b < 48) || (b > 57 && b < 65) || (b > 90 && b < 97) || (b > 122))
				return false;
			else
				return true;
		}
	}
}
