using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using FrontOffice.Components;
using FrontOffice.Edi.Components;

public partial class UserControl_SetPasswords : System.Web.UI.UserControl
{
    MasterClass ObjMasterClass = new MasterClass();
    FrontOffice.UserControl.Setpasswords ObjSetpasswords = new FrontOffice.UserControl.Setpasswords();

    protected void Page_Load(object sender, EventArgs e)
    {
        
    }

    protected void btnSetPasswords_Click(object sender, EventArgs e)
    {
        string sqlQuery = string.Empty;
        object[] arraySetPwds = new object[] { "Key", txtdbSavePwd.Text.Trim(), txtProcessInbndPwd.Text.Trim(), txtProcessOutbndPwd.Text.Trim(), txtDocMgrPurgePwd.Text.Trim(), txtCommSavePwd.Text.Trim(), txtExtra.Text.Trim() };
        DataTable dt = FrontOffice.UserControl.Setpasswords.GetSetPwdsEDI41000();
        if (dt != null && dt.Rows.Count > 0)
        {
            sqlQuery = string.Format("UPDATE EDI41000 SET Setup_DB_Save = '{1}', Processing_Inbound = '{2}',  Processing_Outbound = '{3}',DocMgr_Purge_Process = '{4}', Comm_Save = '{5}', Extra = '{6}' WHERE [Key] = '{0}'", arraySetPwds);
            try
            {
                Vit.UpdateDB(sqlQuery);
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }
        else
        {
            sqlQuery = string.Format("INSERT INTO EDI41000 VALUES ('{0}','{1}','{2}','{3}','{4}','{5}','{6}')", arraySetPwds);
            try
            {
                Vit.UpdateDB(sqlQuery);
            }
            catch (Exception ex)
            {
                ObjMasterClass.WriteLogToFile(ex);
            }
        }
    }
}
