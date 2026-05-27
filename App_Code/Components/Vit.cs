using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Collections;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Web;

namespace FrontOffice.Components
{
    // Summary description for Class1.


    public class Vit
    {
        public Vit()
        {
            // Add constructor logic here
        }


        // Takes table column, remove same values, output ArrayList

        public static ArrayList BuildArrayList(DataTable table, int column, string InitialValue)
        {
            ArrayList al = new ArrayList();

            if (table.Rows.Count > 0 && (!InitialValue.Equals("")))
                al.Add(InitialValue);

            string currentValue = "";

            for (int i = 0; i < table.Rows.Count; i++)
            {
                string tmp = table.Rows[i].ItemArray[column].ToString();
                if (!tmp.Equals(currentValue))
                {
                    al.Add(tmp);
                    currentValue = tmp;
                }
            }
            return al;
        }


        public static ArrayList BuildArrayList(DataTable table, int column)
        {
            return BuildArrayList(table, column, "");
        }

        public static ArrayList BuildArrayList(DataTable table, string InitialValue)
        {
            return BuildArrayList(table, 0, InitialValue);
        }

        public static ArrayList BuildArrayList(DataTable table)
        {
            return BuildArrayList(table, 0, "");
        }

        /// <summary>
        /// This function is used for bulk insertion into database specific table
        /// </summary>
        /// <param name="tblSource"></param>
        /// <param name="tblDest"></param>
        /// <returns></returns>
        public static bool BulkInsertionToTable(DataTable tblSource, string tblDest)
        {
            bool success = false;
            MasterClass objMasterClass = new MasterClass();

            SqlConnection cn = new SqlConnection();
            cn.ConnectionString = System.Configuration.ConfigurationSettings.AppSettings["cn.ConnectionString"];

            try
            {
                if (cn.ConnectionString != null)
                {
                    using (var bulkCopy = new SqlBulkCopy(cn.ConnectionString, SqlBulkCopyOptions.KeepIdentity))
                    {
                        // my DataTable column names match my SQL Column names, so I simply made this loop. However if your column names don't match, just pass in which datatable name matches the SQL column name in Column Mappings
                        foreach (DataColumn col in tblSource.Columns)
                        {
                            bulkCopy.ColumnMappings.Add(col.ColumnName, col.ColumnName);
                        }

                        bulkCopy.BulkCopyTimeout = 600;
                        bulkCopy.DestinationTableName = tblDest;
                        bulkCopy.WriteToServer(tblSource);
                        success = true;
                    }
                }
            }
            catch (Exception ex)
            {
                objMasterClass.WriteLogToFile(ex);
                success = false;
            }

            return success;
        }

        public static Process ReceiveEDIFile(Process objProcess, string tpId, string argument)
        {
            if (tpId.Length > 0)
            {
                //System.Threading.Thread.Sleep(1000);
                string filepath = HttpContext.Current.Server.MapPath(HttpContext.Current.Request.ApplicationPath) + "\\EdiDocs";

                objProcess.StartInfo.UseShellExecute = true;                  // tells OS to use a shell

                // sam 5/24/2010 - corrected line below so to be able to receive multiple TP's at once.
                // replaced "TpId" which contains one or multiple TP's with "tp" from the 'foreach' statement.

                //objProcess.StartInfo.Arguments = "-r:" + tpId;                   // command argument
                objProcess.StartInfo.Arguments = argument + ":" + tpId;           
                objProcess.StartInfo.FileName = "AMI.EDI.Communication.exe";  // the file name to invoke
                objProcess.StartInfo.CreateNoWindow = true;                  // do not show MS-DOS window
                objProcess.StartInfo.WindowStyle = ProcessWindowStyle.Hidden;
                objProcess.StartInfo.WorkingDirectory = filepath;             // directory where the process is to start
                objProcess.Start();                                           // start the process
                objProcess.WaitForExit();                                     // wait for all results.
            }

            return objProcess;
        }

        public static ArrayList getArrayList(string SQL, int column, string InitialValue)
        {
            return BuildArrayList(getTable(SQL), column, InitialValue);
        }

        public static ArrayList getArrayList(string SQL, string InitialValue)
        {
            return BuildArrayList(getTable(SQL), InitialValue);
        }

        public static ArrayList getArrayList(string SQL)
        {
            return BuildArrayList(getTable(SQL));
        }

        public static DataTable getTable(string SQL)
        {
            SqlConnection cn = new SqlConnection();
            cn.ConnectionString = System.Configuration.ConfigurationSettings.AppSettings["cn.ConnectionString"];
            SqlDataAdapter cmd = new SqlDataAdapter(SQL, cn);
            DataTable dt = new DataTable();
            cmd.Fill(dt);
            return dt;
        }

        //***************************************************************************************************************		

        public static DataTable GetDataRecords(string SQL)
        {
            SqlConnection cn = new SqlConnection();
            cn.ConnectionString = System.Configuration.ConfigurationSettings.AppSettings["cn.ConnectionString"];
            SqlCommand command = new SqlCommand(SQL, cn);
            command.CommandType = CommandType.Text;
            DataTable dt = GetDataRecords(command);
            return dt;
        }

        public static DataTable GetDataRecords(SqlCommand command)
        {
            SqlDataAdapter da = new SqlDataAdapter(command);
            return GetDataRecords(da);
        }

        public static DataTable GetDataRecords(SqlDataAdapter da)
        {
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public static DataTable GetDataReader(string SQL)
        {
            MasterClass ObjMasterClass = new MasterClass();
            SqlConnection cn = new SqlConnection();
            cn.ConnectionString = System.Configuration.ConfigurationSettings.AppSettings["cn.ConnectionString"];
            DataTable dt = new DataTable();

            SqlDataReader sdr = null;
            try
            {
                cn.Open();
                SqlCommand cm = new SqlCommand(SQL, cn);
                sdr = cm.ExecuteReader();
                bool firstRecord = true;
                while (sdr.Read())
                {
                    if (firstRecord)
                    {
                        firstRecord = false;
                        for (int i = 0; i < sdr.FieldCount; i++)
                            dt.Columns.Add(sdr.GetName(i), typeof(string)); //sdr.GetFieldType(i));
                    }
                    DataRow dr = dt.NewRow();
                    for (int i = 0; i < sdr.FieldCount; i++)
                        dr[i] = sdr[i];
                    dt.Rows.Add(dr);
                }

            }
            catch (Exception e)
            {
                ObjMasterClass.WriteLogToFile(e);
            }
            finally
            {
                sdr.Close();
                cn.Close();
            }
            return dt;
        }

        private static string GetScalar1(string sql)
        {
            SqlCommand command = new SqlCommand(sql);
            return GetScalar(command);
        }

        public static string GetScalar(string SQL)
        {
            MasterClass ObjMasterClass = new MasterClass();
            SqlConnection cn = new SqlConnection();
            cn.ConnectionString = System.Configuration.ConfigurationSettings.AppSettings["cn.ConnectionString"];
            string s = null;
            try
            {
                cn.Open();
                SqlCommand cm = new SqlCommand(SQL, cn);
                object o = cm.ExecuteScalar();
                if (o != null)
                    s = o.ToString().Trim();
            }
            catch (SqlException e)
            {
                string t = e.StackTrace;
                string m = e.Message;
                ObjMasterClass.WriteLogToFile(e);
            }
            finally
            {
                cn.Close();
            }
            return s;
        }

        public static string GetScalar(SqlCommand command)
        {
            MasterClass ObjMasterClass = new MasterClass();
            SqlConnection cn = new SqlConnection();
            cn.ConnectionString = System.Configuration.ConfigurationSettings.AppSettings["cn.ConnectionString"];
            command.Connection = cn;
            string s = null;
            try
            {
                cn.Open();
                object o = command.ExecuteScalar();
                if (o != null)
                    s = o.ToString().Trim();
            }
            catch (SqlException e)
            {
                string t = e.StackTrace;
                string m = e.Message;
                ObjMasterClass.WriteLogToFile(e);
            }
            finally
            {
                cn.Close();
            }
            return s;
        }

        //***************************************************************************************************************		

        public static bool UpdateDB(string SQL)
        {
            MasterClass ObjMasterClass = new MasterClass();
            SqlConnection cn = new SqlConnection();
            cn.ConnectionString = System.Configuration.ConfigurationSettings.AppSettings["cn.ConnectionString"];
            bool status = true;
            try
            {
                cn.Open();
                SqlCommand command = new SqlCommand(SQL, cn);
                command.ExecuteNonQuery();
            }
            catch (SqlException e)
            {
                string s = e.StackTrace;
                string m = e.Message;
                status = false;
                ObjMasterClass.WriteLogToFile(e);
            }
            finally
            {
                cn.Close();
            }
            return status;
        }

        public static bool UpdateDB(SqlCommand command)
        {
            MasterClass ObjMasterClass = new MasterClass();
            SqlConnection cn = new SqlConnection();
            cn.ConnectionString = System.Configuration.ConfigurationSettings.AppSettings["cn.ConnectionString"];
            command.Connection = cn;

            bool status = true;
            try
            {
                cn.Open();
                command.ExecuteNonQuery();
            }
            catch (Exception e)
            {
                string m = e.Message;
                string s = e.StackTrace;
                status = false;
                ObjMasterClass.WriteLogToFile(e);
            }
            finally
            {
                cn.Close();
            }
            return status;
        }

        public static string GetFieldValue(DataRow dr, string fieldName)
        {
            string field = "";

            if (dr != null && dr.Table.Columns.Contains(fieldName) && dr[fieldName] != null && !Convert.IsDBNull(dr[fieldName]))
                field = dr[fieldName].ToString().Trim();

            return field;
        }

        public static string GetFieldValue(DataRow dr, int fieldIndex)
        {
            string field = "";
            if (dr != null && dr.Table.Columns.Count > fieldIndex && dr[fieldIndex] != null && !Convert.IsDBNull(dr[fieldIndex]))
                field = dr[fieldIndex].ToString().Trim();
            return field;
        }

        public static string GetFieldValueLoop(DataRow dr, string fieldName)
        {

            MasterClass ObjMasterClass = new MasterClass();
            try
            {
                if (dr != null)
                {
                    foreach (DataColumn dc in dr.Table.Columns)
                    {
                        if (dc.ColumnName == fieldName)
                        {
                            object o = dr[fieldName];
                            if (o != null && !Convert.IsDBNull(o))
                                return o.ToString().Trim();
                        }
                    }
                }
                return string.Empty;
            }
            catch (Exception e)
            {
                ObjMasterClass.WriteLogToFile(e);
                return string.Empty;
            }
        }

        public static int GetFieldValueInt(DataRow dr, string fieldName)
        {
            string field = GetFieldValue(dr, fieldName);
            if (IsNumber(field))
                return int.Parse(field);
            else
                return -1;
        }

        // Set focus
        public static string SetFocus(string name)
        {
            StringBuilder strBuilder = new StringBuilder();
            strBuilder.Append("<script language='javascript'>");
            strBuilder.Append(" document.getElementById('" + name + "').focus();");
            strBuilder.Append("</script>");
            return strBuilder.ToString();
        }

        // Set focus
        public static string SetFocusSelect(string name)
        {
            StringBuilder strBuilder = new StringBuilder();
            strBuilder.Append("<script language='javascript'>");
            strBuilder.Append(" document.getElementById('" + name + "').focus();");
            strBuilder.Append(" if(document.getElementById('" + name + "').tagName != \"SELECT\")");
            strBuilder.Append(" document.getElementById('" + name + "').select();");
            strBuilder.Append("</script>");
            return strBuilder.ToString();
        }

        // Clear TextBoxes
        public static void changeTextBoxes(Control control, String parm)
        {
            MasterClass ObjMasterClass = new MasterClass();
            try
            {
                foreach (Control cnt in control.Controls)
                {
                    if (cnt.GetType().ToString().Equals("System.Web.UI.WebControls.TextBox"))
                    {
                        TextBox tb = (TextBox)cnt;
                        if (parm.Equals("Clear"))
                            tb.Text = "";
                        if (parm.Equals("ReadOnlyFalse"))
                            tb.ReadOnly = false;
                        if (parm.Equals("ReadOnlyTrue"))
                            tb.ReadOnly = true;
                    }
                    else
                    {
                        changeTextBoxes(cnt, parm);
                    }
                }
            }
            catch (Exception e)
            {
                ObjMasterClass.WriteLogToFile(e);
            }
        }

        //****************************************************

        public static void AddTabAttributes(object[] tabs)
        {
            foreach (object tab in tabs)
            {
                ((WebControl)tab).Attributes.Add("onmouseover", "javascript:this.style.color='red'");
                ((WebControl)tab).Attributes.Add("onmouseout", "javascript:this.style.color='MidnightBlue'");
            }
        }

        //*******************************************************

        public static bool IsNumber(string s)
        {
            if (s != null && s.Trim() != "")
            {
                char[] arr = s.ToCharArray();
                foreach (char c in arr)
                {
                    if (!char.IsNumber(c))
                        return false;
                }
            }
            else
                return false;
            return true;
        }
    }
}
