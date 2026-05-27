using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using FrontOffice.Components;
using FrontOffice.Edi.Components;

namespace FrontOffice.UserControl
{
    /// <summary>
    /// Summary description for Setpasswords
    /// </summary>
    public class Setpasswords
    {
        public string Setup_DB_Save { set; get; }
        public string Processing_Inbound { set; get; }
        public string Processing_Outbound { set; get; }
        public string DocMgr_Purge_Process { set; get; }
        public string Comm_Save { set; get; }
        public string Extra { set; get; }

        public Setpasswords()
        {
            //
            // TODO: Add constructor logic here
            //
        }

        public string GetSetPasswordValue(string param)
        {
            string ParamSavePwd = string.Empty;
            DataTable dt = GetSetPwdsEDI41000();
            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                ParamSavePwd = Vit.GetFieldValue(dr, param);
                return ParamSavePwd;
            }
            else
                return null;
        }

        public static DataTable GetSetPwdsEDI41000()
        {
            MasterClass ObjMasterClass = new MasterClass();
            DataTable dt = new DataTable();
            string sqlQuery = string.Format("SELECT * FROM EDI41000 WHERE [Key] = '{0}'", "Key");
            try
            {
                dt = Vit.GetDataRecords(sqlQuery);
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
            return dt;
        }
    }
}
