using System;
using System.Text;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Data.Common;
using FrontOffice.Components;

namespace FrontOffice.Edi.Components
{
	/// <summary>
	/// Summary description for DataSetUpdate.
	/// </summary>
	public class DataSetUpdate
	{
		public DataSetUpdate()
		{
			//
			// TODO: Add constructor logic here
			//
		}
		public static bool Update(DataSet ds)
		{
			bool status = true;
			SqlConnection conn = new SqlConnection();
			conn.ConnectionString = System.Configuration.ConfigurationSettings.AppSettings["cn.ConnectionString"];
			
			foreach(DataTable dt in ds.Tables)
			{
				SqlCommand sqlSelectCommand1   = new SqlCommand();
				SqlCommand sqlInsertCommand1   = new SqlCommand();
				SqlCommand sqlUpdateCommand1   = new SqlCommand();
				SqlCommand sqlDeleteCommand1   = new SqlCommand();

				SqlDataAdapter sqlDataAdapter1 = new SqlDataAdapter();

				((System.ComponentModel.ISupportInitialize)ds).BeginInit();
				
				string tname        = dt.TableName;

				DataTable infoTable = GetTableInfo(tname, "columns", conn);
				DataTable pkeyTable = GetTableInfo(tname, "pkeys", conn);

				string cols         = GetColumns(infoTable, "");
				string parms        = GetColumns(infoTable, "@");
				string wherekey     = GetWhere(pkeyTable, " AND ");
				string setcols      = GetWhere(infoTable, ", ");
				string setcolsorig  = GetWhereOrig(infoTable, pkeyTable.Rows.Count);

				string selectfrom   = string.Format(@"SELECT {0} FROM {1}", cols, tname);
				// 
				// sqlSelectCommand1
				// 
				sqlSelectCommand1.CommandText = selectfrom;
				sqlSelectCommand1.Connection  = conn;
				// 
				// sqlInsertCommand1
				// 
				sqlInsertCommand1.CommandText = string.Format(@"INSERT INTO {0}({1}) VALUES ({2}); {3} WHERE {4}", new object[]{tname, cols, parms, selectfrom, wherekey});
				sqlInsertCommand1.Connection = conn;
				AddCommandParam(sqlInsertCommand1, infoTable, false);
				// 
				// sqlUpdateCommand1
				//
				sqlUpdateCommand1.CommandText = string.Format(@"UPDATE {0} SET {1} WHERE {2}; {3} WHERE {4}", new object[]{tname, setcols, setcolsorig, selectfrom, wherekey});
				sqlUpdateCommand1.Connection = conn;
				AddCommandParam(sqlUpdateCommand1, infoTable, false);
				AddCommandParam(sqlUpdateCommand1, infoTable, true);
				// 
				// sqlDeleteCommand1
				// 
				sqlDeleteCommand1.CommandText = string.Format(@"DELETE FROM {0} WHERE {1}", tname, setcolsorig);
				sqlDeleteCommand1.Connection = conn;
				AddCommandParam(sqlDeleteCommand1, infoTable, true);
				// 
				// sqlDataAdapter1
				// 
				sqlDataAdapter1.DeleteCommand = sqlDeleteCommand1;
				sqlDataAdapter1.InsertCommand = sqlInsertCommand1;
				sqlDataAdapter1.SelectCommand = sqlSelectCommand1;
			
				DataColumnMapping[] dataColumnMapping = new DataColumnMapping[infoTable.Rows.Count];
				for(int i = 0; i < dataColumnMapping.Length; i++)
				{
					string cname = infoTable.Rows[i]["COLUMN_NAME"].ToString().Trim();
					dataColumnMapping[i] = new DataColumnMapping(cname, cname);
				}
			
				sqlDataAdapter1.TableMappings.AddRange(new System.Data.Common.DataTableMapping[] { new System.Data.Common.DataTableMapping("Table", tname, dataColumnMapping)});
				sqlDataAdapter1.UpdateCommand = sqlUpdateCommand1;
						
				// 
				// dataSet
				// 
				((System.ComponentModel.ISupportInitialize)ds).EndInit();
			
				try
				{
					sqlDataAdapter1.Update(ds,tname);
				}
				catch(Exception e)
				{
					string m = e.Message;
					string s = e.StackTrace;
					Exception l = e.InnerException;
					status = false;
				}
			}
			return status;
		}
	
		private static DataTable GetTableInfo(string tableName, string type, SqlConnection conn)
		{			
			SqlCommand command = new SqlCommand("sp_" + type + " " + tableName, conn);
			command.CommandType = CommandType.Text;
			return Vit.GetDataRecords(command);
		}
		private static string GetColumns(DataTable tbl, string pref)
		{
			StringBuilder sb = new StringBuilder();
			for(int i = 0; i < tbl.Rows.Count; i++)
			{
				string cname = tbl.Rows[i]["COLUMN_NAME"].ToString().Trim();
				sb.Append(pref);
				sb.Append(cname);
				if(i != tbl.Rows.Count - 1)
					sb.Append(", ");
			}
			return sb.ToString();
		}
		private static string GetWhere(DataTable tbl, string and)
		{
			StringBuilder sb = new StringBuilder();
			for(int i = 0; i < tbl.Rows.Count; i++)
			{
				string cname = tbl.Rows[i]["COLUMN_NAME"].ToString().Trim();
				if(and == " AND ")
					sb.Append("(");
				sb.Append(cname);
				sb.Append(" = @");
				sb.Append(cname);
				if(and == " AND ")
					sb.Append(")");
				if(i != tbl.Rows.Count - 1)
					sb.Append(and);
			}
			return sb.ToString();
		}
		private static string GetWhereOrig(DataTable tbl, int keynum)
		{
			StringBuilder sb = new StringBuilder();
			for(int i = 0; i < tbl.Rows.Count; i++)
			{
				string cname = tbl.Rows[i]["COLUMN_NAME"].ToString().Trim();
				
				sb.Append("(");
				sb.Append(cname);
				sb.Append(" = @Original_");
				sb.Append(cname);
				if(i >= keynum)
				{
					sb.Append(" OR @Original_");
					sb.Append(cname);
					sb.Append(" IS NULL AND ");
					sb.Append(cname);
					sb.Append(" IS NULL");
				}
				sb.Append(")");
				
				if(i != tbl.Rows.Count - 1)
					sb.Append("  AND ");
			}
			return sb.ToString();
		}
		private static SqlDbType GetTypes(string type)
		{
			SqlDbType dbtype = new SqlDbType();
			switch (type)
			{
				case "char":
					dbtype = System.Data.SqlDbType.VarChar;
					break;
				case "datetime":
					dbtype = System.Data.SqlDbType.DateTime;
					break;
				case "int":
					dbtype = System.Data.SqlDbType.Int;
					break;
				case "decimal":
					dbtype = System.Data.SqlDbType.Decimal;
					break;
				case "numeric":
					goto case "decimal";
				default :
					dbtype = System.Data.SqlDbType.VarChar;
					break;
			}
			return dbtype;
		}
		private static void AddCommandParam(SqlCommand command, DataTable table, bool orig)
		{
			foreach(DataRow row in table.Rows)
			{
				string cname = row["COLUMN_NAME"].ToString().Trim();
				string type  = row["TYPE_NAME"].ToString().Trim();
				int		len  = int.Parse(row["LENGTH"].ToString().Trim());
				if(type == "datetime")
					len = 8;
				if(orig)
					command.Parameters.Add(new SqlParameter("@Original_" + cname, GetTypes(type), len, ParameterDirection.Input, false, ((System.Byte)(0)), ((System.Byte)(0)), cname, DataRowVersion.Original, null));
				else
					command.Parameters.Add(new SqlParameter("@" + cname, GetTypes(type), len, cname));
			}
		}
	}
}
