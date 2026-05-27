using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Text;
using System.IO;
using FrontOffice.Components;
using FrontOffice.Edi.Components;

/// <summary>
/// Summary description for FrontOfficeTransactionSetList
/// Get the list of Transaction set by using the column File_id of the table 'EDI10000'
/// On this pagefile is created first without any extension having single large line containing details against FileId.
/// This file is read and converted to ASCII and stored in ArrayList and which is again written in the separatre file in the form of segments
/// one below the other. 
/// Once the segments are created in the file, that file is read to get the list of Transaction set by checking the format 'X12' or 'EDIFACT'.
/// Return the list of Transaction set Seperated by comma.
/// </summary>
public class FrontOfficeTransactionSetList
{
    protected static byte nextByte = 0;
    protected static string getFileId = string.Empty;

    public FrontOfficeTransactionSetList()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    //TODO: To get the list of transaction sets
    //This list is obtained by reading the segments line by line and finding to the available transaction sets in it. 
    public static string GetTransactioSetList(string fileId)
    {
        getFileId = fileId;
        CreateTransactionSetListsFile(fileId);

        StringBuilder builder = new StringBuilder();
        string TransSetNoList = string.Empty;

        string fileIdTextFilePath = AppDomain.CurrentDomain.BaseDirectory;
        fileIdTextFilePath = fileIdTextFilePath + "ErrorHandler\\" + getFileId;

        string[] allLinesOfTextFile = File.ReadAllLines(fileIdTextFilePath);
        File.Delete(fileIdTextFilePath);
        foreach (string line in allLinesOfTextFile)
        {
            if (line.Contains("ST")) // This is for the X12 format
            {
                string getVal = line.Substring(0, 2);
                if (getVal.ToLower() == "st")
                {
                    string[] getList = line.Split(new Char[] { '~', '*', '^' });
                    for (int i = 0; i < getList.Length; i++)
                    {
                        string getTransSetNo = getList[1];

                        if (!builder.ToString().Contains(getTransSetNo))
                            builder.Append(getTransSetNo).Append(",");
                    }
                }
            }
            else if (line.Contains("UNH")) // This is for the EDIFACT format
            {
                string getVal = line.Substring(0, 3);
                if (getVal.ToLower() == "unh")
                {
                    string[] getLineDetails = line.Split(new Char[] { '+' });
                    for (int i = 0; i < getLineDetails.Length; i++)
                    {
                        if (getLineDetails.Length >= 3)
                        {
                            string getTransSetContents = getLineDetails[2];

                            string[] getList = getTransSetContents.Split(new Char[] { ':' });
                            if (getList.Length >= 1)
                            {
                                string getTransSetNo = getList[0];

                                if (!builder.ToString().Contains(getTransSetNo))
                                    builder.Append(getTransSetNo).Append(",");
                            }
                        }
                    }
                }
            }
        }
        TransSetNoList = builder.ToString();
        TransSetNoList = TransSetNoList.Remove(TransSetNoList.Length - 1);

        return TransSetNoList;
    }

    private static void CreateTransactionSetListsFile(string fileId)
    {
        try
        {
            CreateFileFromImage file = null;
            string sql = "SELECT * FROM EDI10000 WHERE File_Id = " + fileId;
            file = new CreateFileFromImage(sql, "File_Name", "File_Size", "File_Data", HttpContext.Current.Server.MapPath(HttpContext.Current.Request.ApplicationPath));
            WriteOutput(file.Path);
        }
        catch (Exception ex)
        { 
        
        }
    }

    private static void WriteOutput(string InputFilePath)
    {
        Stream inputStream = null;
        BufferedStream bufferedInput = null;

        const int SizeBuff = 1024;
        byte[] buffer = new Byte[SizeBuff];
        ArrayList bufferList = new ArrayList();

        string tsType = string.Empty;

        int bytesRead;
        byte segSep = 0;
        const byte A = 65, B = 66, G = 71, H = 72, I = 73, N = 78, S = 83, U = 85;

        bool checkForS = false;
        bool checkForN = false;
        bool checkForH = false;

        bool check_I = false;
        bool check_S = false;

        bool check_U = false;
        bool check_N = false;

        try
        {
            inputStream = File.OpenRead(InputFilePath);
            bufferedInput = new BufferedStream(inputStream);
            while ((bytesRead = bufferedInput.Read(buffer, 0, SizeBuff)) > 0)
            {
                for (int i = 0; i < bytesRead; i++)
                {
                    byte b = buffer[i];

                    if ((i + 1) < bytesRead)
                        nextByte = buffer[i + 1];       // sam to check next char after ISA

                    tsType = GetTsType(tsType, b);

                    if (tsType == "X12") // at ISA
                        ResetSegSep(ref segSep, ref check_I, ref check_S, b, new byte[] { I, S, A }, bufferList);

                    if (tsType == "EDIFACT") // at UNB
                        ResetSegSep(ref segSep, ref check_U, ref check_N, b, new byte[] { U, N, B }, bufferList);

                    if (tsType != string.Empty)
                        bufferList.Add(b);

                    if (segSep == 0)
                    {
                        if (tsType == "X12")
                        {
                            if (checkForS)
                            {
                                checkForS = false;
                                if (buffer[i] == S && bufferList.Count >= 3)
                                {
                                    if (IsAlphaNumeric((byte)bufferList[bufferList.Count - 3]) == false)
                                        segSep = (byte)bufferList[bufferList.Count - 3];
                                }
                            }
                            if (buffer[i] == G)
                                checkForS = true;
                        }

                        if (tsType == "EDIFACT")
                        {
                            if (checkForH)
                            {
                                checkForH = false;
                                if (buffer[i] == H && bufferList.Count >= 4)
                                {
                                    if (IsAlphaNumeric((byte)bufferList[bufferList.Count - 4]) == false)
                                        segSep = (byte)bufferList[bufferList.Count - 4];
                                }
                            }
                            if (checkForN)
                            {
                                checkForN = false;
                                if (buffer[i] == N)
                                    checkForH = true;
                            }
                            if (buffer[i] == U)
                                checkForN = true;
                        }
                    }
                }
                if (segSep != 0)
                    ProcessOutput(bufferList, segSep);
            }
        }
        finally
        {
            if (bufferedInput != null)
                bufferedInput.Close();
            if (inputStream != null)
                inputStream.Close();
        }
    }

    private static string GetTsType(string type, byte b)
    {
        if (type == string.Empty)
        {
            if (b == 73) // I
                type = "X12";
            if (b == 85) // U
                type = "EDIFACT";
        }
        return type;
    }

    private static void ResetSegSep(ref byte segSep, ref bool check1, ref bool check2, byte val, byte[] checkVal, ArrayList bufferList)
    {

        if (val == checkVal[0])
            check1 = true;
        else if (check1 && val == checkVal[1])
            check2 = true;
        else if (check1 && check2 && val == checkVal[2])         // IF EQUALS "I S A"
        {
            if (segSep != 0)
            {
                if (bufferList.Count > 2)  // 1/28/13 if new ISA being processed and only I & S are in bufferlist
                {
                    if (IsAlphaNumeric((byte)nextByte) == false)    // sam added 8/15/12 to check next char
                    {                                               // after ISA because was hitting here
                        // if next char after ISA is not a space and if the char before ISA is not alphanumberic then write
                        if (nextByte != 32 && IsAlphaNumeric((byte)bufferList[bufferList.Count - 3]) == false)
                        {
                            ProcessOutput(bufferList, segSep);          // if word was "DISAGREES".
                            segSep = 0;
                        }
                    }
                }
                else
                    segSep = 0;         // sam 1/28/2013 - then reset segSep for new ISA
            }
        }
        else
        {
            check1 = false;
            check2 = false;
        }
    }

    private static bool IsAlphaNumeric(byte b)
    {
        if ((b < 48) || (b > 57 && b < 65) || (b > 90 && b < 97) || (b > 122))
            return false;
        else
            return true;
    }

    private static void ProcessOutput(ArrayList buffer, byte sep)
    {
        int index;
        do
        {
            index = buffer.IndexOf(sep);
            if (index >= 0)
            {
                WriteSegmentInTextFile(buffer, index);
                buffer.RemoveRange(0, index + 1);
            }
        } while (index >= 0);
    }

    private static void WriteSegmentInTextFile(ArrayList buffer, int index)
    {
        string segment = GetStringFromArrayList(buffer, index);
        WriteSegmentFile(segment);
    }

    private static string GetStringFromArrayList(ArrayList byteArrayList, int count)
    {
        byte[] byteArray = new Byte[count];
        byteArrayList.CopyTo(0, byteArray, 0, count);
        ASCIIEncoding AE = new ASCIIEncoding();
        return AE.GetString(byteArray);
    }

    private static void WriteSegmentFile(string getSegment)
    {
        string fileIdTextFilePath = AppDomain.CurrentDomain.BaseDirectory;
        fileIdTextFilePath = fileIdTextFilePath + "ErrorHandler\\" + getFileId;

        if (!File.Exists(fileIdTextFilePath))
        {
            File.Create(fileIdTextFilePath).Dispose();
            using (StreamWriter sw = new StreamWriter(fileIdTextFilePath))
            {
                sw.WriteLine(getSegment);
                sw.Close();
            }
        }
        else if (File.Exists(fileIdTextFilePath))
        {
            using (StreamWriter sw = File.AppendText(fileIdTextFilePath))
            {
                var fileInfo = new FileInfo(fileIdTextFilePath);
                sw.WriteLine(getSegment);
                sw.Close();
            }
        }
    }
}
