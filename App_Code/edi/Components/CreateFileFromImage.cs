using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using FrontOffice.Components;

namespace FrontOffice.Edi.Components
{
	/// <summary>
	/// Summary description for CreateFileFromImage.
	/// </summary>
	
	public class CreateFileFromImage
	{
		private string _path;
		private string _fileName;
		private string _tpId;

		public CreateFileFromImage(string sql, string nameField, string sizeField, string dataField, string applicationPath, string fileExt, bool temp)
		{
			SqlDataReader dr;
			SqlConnection con = new SqlConnection(System.Configuration.ConfigurationSettings.AppSettings["cn.ConnectionString"]);
			SqlCommand    cmd = new SqlCommand(sql, con);
			con.Open();
			dr = cmd.ExecuteReader();
			
			if (dr.Read())
			{
				if (fileExt == null)
					fileExt = "";
				
				_fileName = dr[nameField].ToString().Trim() + fileExt;

				if(temp)
					Path = applicationPath + "\\Temp\\" + FileName;
				else
					Path = applicationPath + FileName;

				FileStream s = null;
                try
                {
                    s = new FileStream(Path, FileMode.Create);
                    if (dr[sizeField] != null && dr[sizeField].ToString() != "" && Int32.Parse(dr[sizeField].ToString()) > 0)
                    {
                        byte[] b = (byte[])dr[dataField];
                        int l = b.Length;
                        int l2 = Int32.Parse(dr[sizeField].ToString());
                        s.Write((byte[])dr[dataField], 0, Int32.Parse(dr[sizeField].ToString()));
                    }
                }               
				finally
				{
					if (s != null)
						s.Close();
				}
			}
		}
		public string GetField(SqlDataReader dr, string fieldName)
		{
			for(int i = 0; i < dr.FieldCount; i++)
			{
				if(dr.GetName(i) == fieldName)
					return dr[fieldName].ToString();
			}
			return string.Empty;
			
		}

		public CreateFileFromImage(string sql, string nameField, string sizeField, string dataField, string applicationPath, string fileExt) :
			this(sql, nameField, sizeField, dataField, applicationPath, fileExt, true)
		{}
		public CreateFileFromImage(string sql, string nameField, string sizeField, string dataField, string applicationPath) :
			this(sql, nameField, sizeField, dataField, applicationPath, null, true)
		{}
		
		public string Path
		{
			set{ _path = value; }
			get{ return _path; }
		}
		public string FileName
		{
			get{ return _fileName; }
		}
		public string TpId
		{
			get{ return _tpId; }
		}
	
	}
}
