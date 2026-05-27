using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.IO;
using System.Text;
using FrontOffice.Edi.Components;

namespace FrontOffice.Edi
{
    /// <summary>
    /// Summary description for InManualViewFile.
    /// </summary>
    public partial class frminmanualviewfile : System.Web.UI.Page
    {

        byte nextByte = 0;      // sam 8/28/12 for ISA check.


        protected void Page_Load(object sender, System.EventArgs e)
        {
            this.Form.Action = Request.RawUrl;

            string sql = "SELECT * FROM EDI10000 WHERE File_Id = " + Request["FileId"].ToString();
            CreateFileFromImage file = null;
            string fileType = Request["FileType"];
            this.FileId.Text = Request["FileId"].ToString();
            string Page = Request["Page"];
            if (Page == "in")
            {
                lnkBack.HRef = "../Edi/frminmanual.aspx?Page=in";
                Session["BackIsRefresh"] = "1";
            }
            if (fileType == null)
            {
                this.LabelReportName.Text = "INBOUND";
                file = new CreateFileFromImage(sql, "File_Name", "File_Size", "File_Data", Server.MapPath(Request.ApplicationPath));
            }
            else if (fileType.Trim() == "log")
            {
                this.LabelReportName.Text = "INBOUND PROCESS LOG";
                file = new CreateFileFromImage(sql, "File_Name", "Log_Size", "Log_Data", Server.MapPath(Request.ApplicationPath), ".txt");
            }
            else if (fileType.Trim() == "out")
            {
                this.LabelReportName.Text = "OUTBOUND";
                sql = "SELECT * FROM EDI20000 WHERE File_Id = " + Request["FileId"].ToString();
                file = new CreateFileFromImage(sql, "File_Name", "File_Size", "File_Data", Server.MapPath(Request.ApplicationPath));
            }

            if (file != null && file.Path != null && File.Exists(file.Path))
            {
                this.FileName.Text = file.FileName;

                if (fileType == null || fileType.Trim() == "" || fileType.Trim() == "out")
                    WriteOutput(file.Path);
                else
                    WriteOutputTxt(file.Path);

                if (File.Exists(file.Path))
                    File.Delete(file.Path);
            }
            else
            {
                Label l = new Label();
                l.Text = "File Not Found.";
                l.CssClass = "labels";
                PlaceHolder1.Controls.Add(l);
            }
        }


        //======================== DISPLAY OUTBOUND ASN FILES ==========================================

        public void WriteOutput(string InputFilePath)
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
        private string GetTsType(string type, byte b)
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

        private void ResetSegSep(ref byte segSep, ref bool check1, ref bool check2, byte val, byte[] checkVal, ArrayList bufferList)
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


        // ======================== DISPLAY INBOUND EDI FILES ====================================

        public void WriteOutputTxt(string InputFilePath)
        {
            Stream inputStream = null;
            BufferedStream bufferedInput = null;

            const int SizeBuff = 1024;
            byte[] buffer = new Byte[SizeBuff];
            ArrayList bufferList = new ArrayList();

            int bytesRead;
            byte newLine = Convert.ToByte("0A", 16);

            try
            {
                inputStream = File.OpenRead(InputFilePath);
                bufferedInput = new BufferedStream(inputStream);

                while ((bytesRead = bufferedInput.Read(buffer, 0, SizeBuff)) > 0)
                {
                    for (int i = 0; i < bytesRead; i++)
                        bufferList.Add(buffer[i]);
                    ProcessOutput(bufferList, newLine);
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
        private void ProcessOutput(ArrayList buffer, byte sep)
        {
            int index;
            do
            {
                index = buffer.IndexOf(sep);
                if (index >= 0)
                {
                    CreateTableRow(buffer, index);
                    buffer.RemoveRange(0, index + 1);
                }
            } while (index >= 0);
        }
        private void CreateTableRow(ArrayList buffer, int index)
        {
            TableRow tr = new TableRow();
            TableCell tc = new TableCell();
            tc.Text = getStringFromArrayList(buffer, index);
            tr.Cells.Add(tc);
            tbl.Rows.Add(tr);
        }
        public bool IsAlphaNumeric(byte b)
        {
            if ((b < 48) || (b > 57 && b < 65) || (b > 90 && b < 97) || (b > 122))
                return false;
            else
                return true;
        }
        public string getStringFromArrayList(ArrayList byteArrayList, int count)
        {
            byte[] byteArray = new Byte[count];
            byteArrayList.CopyTo(0, byteArray, 0, count);
            ASCIIEncoding AE = new ASCIIEncoding();
            return AE.GetString(byteArray);
        }

        public void WriteOutput1(string InputFilePath)
        {
            Stream inputStream = null;
            BufferedStream bufferedInput = null;

            const int SizeBuff = 1024;
            byte[] buffer = new Byte[SizeBuff];
            ArrayList bufferList = new ArrayList();

            int bytesRead;
            byte newLine = Convert.ToByte("0A", 16);

            try
            {
                inputStream = File.OpenRead(InputFilePath);
                bufferedInput = new BufferedStream(inputStream);

                TableRow tr = new TableRow();
                TableCell tc = new TableCell();
                tr.Cells.Add(tc);
                tbl.Rows.Add(tr);

                while ((bytesRead = bufferedInput.Read(buffer, 0, SizeBuff)) > 0)
                {
                    for (int i = 0; i < bytesRead; i++)
                        bufferList.Add(buffer[i]);

                    tc.Text += getStringFromArrayList(bufferList, bufferList.Count);
                    bufferList.Clear();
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

        #region Web Form Designer generated code
        override protected void OnInit(EventArgs e)
        {
            //
            // CODEGEN: This call is required by the ASP.NET Web Form Designer.
            //
            InitializeComponent();
            base.OnInit(e);
        }

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {

        }
        #endregion
    }
}
