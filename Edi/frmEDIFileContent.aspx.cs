using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Text;

public partial class Edi_frmEDIFileContent : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

       // string fileName = Request.QueryString["filename"];
        string fileid = Request.QueryString["fileid"];
       // lblFileName.Text = fileName;
       // Page.Title = fileName;
        
        SqlDataReader dr;
        string sql = "SELECT File_Name,File_Data FROM EDI10000 WHERE File_Id =" + fileid;

        SqlConnection con = new SqlConnection(System.Configuration.ConfigurationSettings.AppSettings["cn.ConnectionString"]);
        SqlCommand cmd = new SqlCommand(sql, con);
        con.Open();
        dr = cmd.ExecuteReader();
        if (dr.Read())
        {
            byte[] b = (byte[])dr["File_Data"];
            ASCIIEncoding AE = new ASCIIEncoding();
            string fileData = AE.GetString(b);
            lblFileContent.Text = fileData;
            string fileName = Convert.ToString(dr["File_Name"]);
            lblFileName.Text = fileName;
            Page.Title = fileName;
        }

    }
}
