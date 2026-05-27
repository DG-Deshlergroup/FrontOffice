using System;
using System.IO;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Collections;
using FrontOffice.Edi.Components;
using System.Collections.Generic;

namespace FrontOffice.Components
{
	/// <summary>
	/// Summary description for ImportExportFiles.
	/// </summary>
	
	public class ImportExportFilesOut
	{
		string _dirPath;
		
		public ImportExportFilesOut(string dirPath)
		{
			_dirPath = dirPath;
		}
		
		public int ImportCount()
		{
			return ImportCount("*");
		}
		public int ImportCount(string tp)
		{
			return CountFiles(tp, "Inbox");
		}
        public int ExportCount()
		{
			return ExportCount("*");
			//			string s = Vit.GetScalar("SELECT COUNT(File_Id) AS Count_Ready_To_Send " +
			//					   "FROM (SELECT DISTINCT EDI10005.File_Id " +
			//                       "FROM EDI10005 INNER JOIN dbo.EDI20000 " + 
			//					   "ON dbo.EDI10005.File_Id = dbo.EDI20000.File_Id) DERIVEDTBL");
			//			
			//			if(s != null && s.Trim() != "")
			//				count = int.Parse(s);
		}
		public int ExportCount(string tp)
		{
			return CountFiles(tp, "Outbox");
		}
		// tp = "*" for all, folder = "Inbox" or "Outbox" 
		private int CountFiles(string tp, string folder)
		{
			int count = 0;
			try	
			{
				foreach (string d in Directory.GetDirectories(_dirPath, "*Docs")) 
				{
					if(PathName(d).Length > 4)
					{
						foreach (string sd in Directory.GetDirectories(d, "*" + folder)) 
						{
                            if (tp == "*")
                            {
                                string[] files = Directory.GetFiles(sd);
                                foreach (string path in files)
                                {                                    
                                    if (!path.Contains(".scc"))
                                    {
                                        count++;
                                    }
                                }    

                                //count += Directory.GetFiles(sd).Length;
                            }
                            else
                            {
                                string[] split = sd.Split(new char[] { '\\', '/' });
                                if (split.Length > 1)
                                {
                                    string s = split[split.Length - 2];
                                    if (tp == s.Replace("Docs", "").ToUpper())
                                    {
                                        int fcount = 0;
                                        string[] files = Directory.GetFiles(sd);
                                        foreach (string path in files)
                                        {
                                            // Remove file from the select location.
                                            if (!path.Contains(".scc"))
                                            {
                                                fcount++;
                                            }
                                        }
                                        return fcount;                                       
                                    }
                                }
                                //string[] split = sd.Split(new char[] { '\\', '/' });
                                //if (split.Length > 1)
                                //{
                                //    string s = split[split.Length - 2];
                                //    if (tp == s.Replace("Docs", "").ToUpper())
                                //        return Directory.GetFiles(sd).Length;
                                //}
                            }
						}
					}
				}
			}
			catch {}
			return count;
		}

		public bool Import() 
		{
			bool status = true;
			try	
			{
				foreach (string d in Directory.GetDirectories(_dirPath, "*Docs")) 
				{
					string dname = PathName(d);
					if(dname.Length > 4)
					{
						string TpId = dname.Substring(0, dname.Length - 4).ToUpper();
						foreach (string sd in Directory.GetDirectories(d, "*Inbox")) 
						{
							foreach (string f in Directory.GetFiles(sd)) 
							{
								if(!UploadFile(f, TpId))
									status = false;
							}
						}
					}
				}
			}
			catch
			{
				status = false;
			}
			return status;
		}


    //==================================== Export files to OutBox ========================================================

		public ArrayList Export(ArrayList al) 
		{
			ArrayList statusArray = new ArrayList();
			foreach(Pair p in al)
			{
				bool status = true;
				string fileId = p.First.ToString();
				string folder = GetTpFolder(p.Second.ToString());
				if(folder != "")
				{
					string fullPath = _dirPath + "\\" + folder + "\\Outbox\\";
					
					string sql = "SELECT * FROM EDI20000 WHERE File_Id = " + fileId;
					CreateFileFromImageOut	file = new CreateFileFromImageOut(sql, "File_Name", "File_Size", "File_Data", fullPath, null, false);
						
					if (file == null || file.Path == null || !File.Exists(file.Path))
						status = false;
				}
				else
					status = false;
				statusArray.Add(status);
			}
			return statusArray;
		}

		private bool UploadFile(string path, string TpId)
		{
			bool delFlag = true;
			FileStream fs = null;
			try
			{
				string fname  = PathName(path);
				
				fs = File.Open(path, FileMode.Open);
				int len = (int) fs.Length;
				if (len == 0) 
					return false;
				
				byte[] bytContent = new byte[len]; 
				fs.Read(bytContent, 0, len);
					
				SqlCommand cmd = new SqlCommand();
				cmd.CommandText = "INSERT INTO EDI10000 (Tp_Id, File_Name, File_Size, File_Data, Content_Type) VALUES (@Tp_Id, @File_Name, @File_Size, @File_Data, @Content_Type)";
				cmd.Parameters.Add("@Tp_Id",        SqlDbType.VarChar,  10,          "Tp_Id");
				cmd.Parameters.Add("@File_Name",    SqlDbType.NVarChar,  255,        "File_Name");
				cmd.Parameters.Add("@File_Size",    SqlDbType.Real,      4,          "File_Size");
				cmd.Parameters.Add("@File_Data",    SqlDbType.VarBinary, 2147483647, "File_Data");
				cmd.Parameters.Add("@Content_Type", SqlDbType.NVarChar,  30,         "Content_Type");

				cmd.Parameters["@Tp_Id"].Value = TpId;
				cmd.Parameters["@File_Name"].Value = fname;
				cmd.Parameters["@File_Size"].Value = len;
				cmd.Parameters["@File_Data"].Value = bytContent;
				cmd.Parameters["@Content_Type"].Value = "text/plain";
				if(!Vit.UpdateDB(cmd))
					delFlag = false;
			}
			catch
			{
				delFlag = false;
			}
			finally
			{
				if(fs != null)
					fs.Close();
			}
			if(delFlag)
				return DeleteFile(path);
			else
				return false;
		}
		
		private string PathName(string path)
		{
			string[] s = path.Split(new char[]{'\\','/'});
			if(s.Length > 0)
				return s[s.Length - 1].Trim();
			return "";
		}
		
		private bool DeleteFile(string path)
		{
			bool status = true;
			try
			{ 
				if(File.Exists(path))
					File.Delete(path);
				else
					status = false;
			}
			catch
			{
				status = false;
			}
			return status;
		}

		private string GetTpFolder(string tp)
		{
			string folder = "";
			tp = tp.Trim();
			if(tp.Length > 0)
			{
				folder = tp.Substring(0,1).ToUpper();
				if(tp.Length > 1)
					folder += tp.Substring(1).ToLower();
				folder += "Docs";
			}
			return folder;
		}

        public List<string> TradingPartnerList()
        {
            return TradingPartnerList("*", "Outbox");
        }

        private List<string> TradingPartnerList(string tp, string folder)
        {
            List<string> TradingPartner = new List<string>();
            try
            {
                foreach (string d in Directory.GetDirectories(_dirPath, "*Docs"))
                {
                    if (PathName(d).Length > 4)
                    {
                        foreach (string sd in Directory.GetDirectories(d, "*" + folder))
                        {
                            if (tp == "*")
                            {
                                if (Directory.GetFiles(sd).Length > 0)
                                {
                                    int count = 0;
                                    string[] files = Directory.GetFiles(sd);
                                    foreach (string path in files)
                                    {
                                        // Remove file from the select location.
                                        if (!path.Contains(".scc"))
                                        {
                                            count++;
                                        }
                                    }

                                    string tPartner = d.Substring(d.LastIndexOf('\\') + 1).Replace("Docs", "").ToUpper();
                                    tPartner = tPartner + " (" + count + ")";
                                    TradingPartner.Add(tPartner);
                                }
                            }
                            else
                            {
                                if (Directory.GetFiles(sd).Length > 0)
                                {
                                    int count = 0;
                                    string[] files = Directory.GetFiles(sd);
                                    foreach (string path in files)
                                    {
                                        // Remove file from the select location.
                                        if (!path.Contains(".scc"))
                                        {
                                            count++;
                                        }
                                    }

                                    string tPartner = d.Substring(d.LastIndexOf('\\') + 1).Replace("Docs", "").ToUpper();
                                    tPartner = tPartner + " (" + count + ")";
                                    TradingPartner.Add(tPartner);
                                }
                            }
                        }
                    }
                }
            }
            catch { }
            return TradingPartner;
        }

        public bool DeleteFiles(string tp)
        {
            return DeleteFiles(tp, "Outbox");
        }
        private bool DeleteFiles(string tp, string folder)
        {
            bool IsDelete = false;
            try
            {
                foreach (string d in Directory.GetDirectories(_dirPath, "*Docs"))
                {
                    if (PathName(d).Length > 4)
                    {
                        foreach (string sd in Directory.GetDirectories(d, "*" + folder))
                        {
                            string[] split = sd.Split(new char[] { '\\', '/' });
                            if (split.Length > 1)
                            {
                                string s = split[split.Length - 2];
                                if (tp == s.Replace("Docs", "").ToUpper())
                                {
                                    if (Directory.Exists(sd))
                                    {
                                        // Get the list of files in the folder
                                        string[] files = Directory.GetFiles(sd);
                                        foreach (string path in files)
                                        {
                                            // Remove file from the select location.
                                            IsDelete = DeleteFile(path);
                                        }
                                    }

                                }
                            }
                        }
                    }
                }
            }
            catch { }
            return IsDelete;
        }
	}
}
