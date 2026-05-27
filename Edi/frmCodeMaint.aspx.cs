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
using FrontOffice.Components;

namespace FrontOffice.Edi
{
	/// <summary>
    /// Summary description for frmCodemaint.
	/// </summary>
    public partial class frmCodemaint : System.Web.UI.Page
	{

	
		protected System.Data.SqlClient.SqlConnection cn;
		protected DataSet dsCode = new DataSet();
	
		protected void Page_Load(object sender, System.EventArgs e)
		{
			Vit.AddTabAttributes(new Object[]{btnDict, btnSeg, btnElem, btnSubElem, btnCode, btnTool});

            this.Form.Action = Request.RawUrl;

			if (!this.Page.IsPostBack)
				BindElemId();
			else
				RebindDataGridNewRow(dgCode, dsCode, "Code", InsertRows);

			ShowHideTOC();
		}
	
	//***********************************************************************************		
		public void banner_TOCClick(object sender, System.EventArgs e)
		{
			ShowHideTOC();
		}
		private void ShowHideTOC()
		{
			if (Session["TOC"] != null && ((string) Session["TOC"]).Equals("FALSE"))
			{
				nav.Visible = false;
				tblMain.Style.Remove("LEFT");
				tblMain.Style.Add("LEFT", "5px");
				tblMain.Style.Remove("WIDTH"); 
				tblMain.Style.Add("WIDTH","932px"); 
				tab.Style.Remove("LEFT");
				tab.Style.Add("LEFT", "5px");
			}
			else
			{
				nav.Visible = true;
				tblMain.Style.Remove("LEFT");
				tblMain.Style.Add("LEFT", "197px");
				tblMain.Style.Remove("WIDTH"); 
				tblMain.Style.Add("WIDTH","740px");
				tab.Style.Remove("LEFT");
				tab.Style.Add("LEFT", "197px");
			}
		}
	
	//****************************************************************************	
	
		#region DataGrid Insert New Row
		protected int numberEmptyRows = 1;
		protected int minRows		  = 6;

		private void BindDataGridNewRow(DataGrid dgNewRow, DataSet dsNewRow, string tableName)
		{
			ArrayList columnNames = new ArrayList();
			for(int i=0; i < dsNewRow.Tables[tableName].Columns.Count; i++)
				columnNames.Add(dsNewRow.Tables[tableName].Columns[i].ColumnName);			
			ViewState[tableName] = columnNames;
			
			AddEmptyRows(dsNewRow.Tables[tableName], columnNames.Count);
			dgNewRow.DataBind();
			AddOnChangeEvent(0, dgNewRow, columnNames);
		}
		private bool RebindDataGridNewRow(DataGrid dgNewRow, DataSet dsNewRow, string tableName, HtmlInputHidden hiddenField)
		{
			if (hiddenField != null && !hiddenField.Value.Equals("0") && !hiddenField.Value.Trim().Equals(""))
			{
				ArrayList columnNames = (ArrayList)ViewState[tableName];

				int nextField = Int32.Parse(hiddenField.Value) + 1;
				hiddenField.Value = "0";
				int countColumns = dgNewRow.Columns.Count;
				
				dsNewRow.Tables.Add(tableName);
				for (int j = 0; j < columnNames.Count; j++)
					dsNewRow.Tables[tableName].Columns.Add(columnNames[j].ToString());
				
				for (int i = 0; i < dgNewRow.Items.Count; i++)
				{
					String[] column = new String[columnNames.Count];
					bool empty = true;
					for (int j = 0; j < columnNames.Count; j++)
					{
						column[j] = ((TextBox)dgNewRow.Items[i].FindControl(columnNames[j].ToString())).Text;
						if (column[j] != null && !column[j].Trim().Equals(""))
							empty = false;
					}
					if(!empty)
						dsNewRow.Tables[tableName].Rows.Add(column);
					else
					{
						if ((i + 1) * countColumns <  nextField)
							nextField -= countColumns;
					}
				}
				AddEmptyRows(dsNewRow.Tables[tableName], columnNames.Count);
				dgNewRow.DataBind();
				AddOnChangeEvent(nextField, dgNewRow, columnNames);
				return true;
			}
			else
				return false;
		}
		private void AddEmptyRows(DataTable dataTable, int numberColumns)
		{
			int rowsCount = dataTable.Rows.Count;
			int rowsToAdd = (rowsCount >= minRows)?numberEmptyRows:(minRows - rowsCount);
			for(int i = 0; i < rowsToAdd; i++)
				dataTable.Rows.Add(new String[numberColumns]);
		}
		private void AddOnChangeEvent(int focusCell, DataGrid dgNewRow, ArrayList columnNames)
		{
			int count = 0;
			for (int i = 0; i < dgNewRow.Items.Count; i++)
			{
				for (int j = 0; j < columnNames.Count; j++)
					//		Trace.Warn(i.ToString() , columnNames[j].ToString());
					AddSetFocus((TextBox)dgNewRow.Items[i].FindControl(columnNames[j].ToString()), focusCell, ref count, dgNewRow.ID);
			}																															
		}
		private void AddSetFocus(TextBox tb, int focusCell, ref int count, string DataGridId)
		{
			tb.Attributes.Add("onfocus", "OnFocusGrid(this.name)");
			tb.Attributes.Add("onblur", "OnBlurGrid(this.name," + minRows + ")");
			count++;
			if (focusCell > 1 && focusCell == count)
				RegisterStartupScript("FocusSelect", Vit.SetFocusSelect(tb.ClientID));
		}
		#endregion
	
		
		private void BindElemId()
		{
			string SQL = @"SELECT Elem_Id FROM EDI00155 " +
						 @"WHERE (EDI00155.Elem_Type = 'ID')";			
			ElemId.DataSource = Vit.getArrayList(SQL, "-Select One-");
			ElemId.DataBind();
		}
	
	//***************************************************************************		
		private DataTable GetDataRecords(string SQL)
		{			
			SqlCommand command = new SqlCommand(SQL, cn);
			command.CommandType = CommandType.Text;
			DataTable dt = GetDataRecords(command);
			return dt;
		}
		private DataTable GetDataRecords(SqlCommand command)
		{
			SqlDataAdapter da = new SqlDataAdapter(command);
			return GetDataRecords(da);
		}
		private static DataTable GetDataRecords(SqlDataAdapter da)
		{
			DataTable dt = new DataTable();
			da.Fill(dt);
			return dt;
		}
	
	//***************************************************************************		
		private bool UpdateDB(string SQL)
		{
			bool status = true;
			try
			{
				cn.Open();
				SqlCommand command = new SqlCommand(SQL, cn);
				command.ExecuteNonQuery();
			}
			catch 
			{
				status = false;
			}
			finally
			{
				cn.Close();
			}
			return status;
		}

	//******************************************************************************	
		
		#region Web Form Designer generated code
		override protected void OnInit(EventArgs e)
		{
			this.banner.TOCClick += new FrontOffice.UserControls.Banner.TOCClickHandler(this.banner_TOCClick);
			//
			// CODEGEN: This call is required by the ASP.NET Web Form Designer.
			//
			InitializeComponent();
			cn = new  System.Data.SqlClient.SqlConnection(System.Configuration.ConfigurationSettings.AppSettings["cn.ConnectionString"]);
			base.OnInit(e);
		}
		
		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{    
			this.btnSave.Click += new System.Web.UI.ImageClickEventHandler(this.btnSave_Click);
			this.btnDelete.Click += new System.Web.UI.ImageClickEventHandler(this.btnDelete_Click);
			this.btnClear.Click += new System.Web.UI.ImageClickEventHandler(this.btnClear_Click);

		}
		#endregion

		protected void btnDict_Click(object sender, System.EventArgs e)
		{
            Response.Redirect("frmdictmaint.aspx");
		}

		protected void btnSeg_Click(object sender, System.EventArgs e)
		{
            Response.Redirect("frmsegmaint.aspx");
		}

		protected void btnElem_Click(object sender, System.EventArgs e)
		{
            Response.Redirect("frmelemmaint.aspxs");
		}

		protected void btnSubElem_Click(object sender, System.EventArgs e)
		{
            Response.Redirect("frmsubelemmaint.aspx");
		}

		protected void btnCode_Click(object sender, System.EventArgs e)
		{
			Response.Redirect("frmCodeMaint.aspx");
		}
	
		protected void btnTool_Click(object sender, System.EventArgs e)
		{
            Response.Redirect("frmdicttool.aspx");
		}
		
		protected void ElemId_SelectedIndexChanged(object sender, System.EventArgs e)
		{
			SelectedIndexChanged();
		}

	
	//**********************************************************************************	
		
		private void SelectedIndexChanged()
		{
			if(ElemId.SelectedIndex > 0)
			{
				string SQL = @"SELECT EDI00150.Elem_Code, EDI00150.Elem_Code_Desc " +
					@"FROM   EDI00155 LEFT OUTER JOIN " +
					@"EDI00150 ON EDI00150.Elem_Id = EDI00155.Elem_Id " +
					@"WHERE (EDI00155.Elem_Id = '" + ElemId.SelectedItem.Value + @"')";
				DataTable dt = GetDataRecords(SQL);
				dt.TableName = "Code";
				dsCode.Tables.Add(dt);
				BindDataGridNewRow(dgCode, dsCode, "Code");
			}
		}
		private bool DeleteCode()
		{
			string SQL = @"DELETE FROM EDI00150 WHERE (Elem_Id = '" + ElemId.SelectedItem.Value + @"')";
			return UpdateDB(SQL);
		}
		private void AddCode()
		{
			string QT = @"','";
			for(int i = 0; i < dgCode.Items.Count; i++)
			{
				string elemCode     = ((TextBox)dgCode.Items[i].FindControl("Elem_Code")).Text.Trim();
				string elemCodeDesc = ((TextBox)dgCode.Items[i].FindControl("Elem_Code_Desc")).Text.Trim();
				if(elemCode != "")
				{
					string SQL = @"INSERT INTO EDI00150 VALUES ('" + 
							ElemId.SelectedItem.Value		       + QT    +
							elemCode							   + QT    + 
							elemCodeDesc						   + @"')";
					UpdateDB(SQL);
				}
			}
		}
		private void btnSave_Click(object sender, System.Web.UI.ImageClickEventArgs e)
		{
			DeleteCode();
			AddCode();
		}
		private void btnDelete_Click(object sender, System.Web.UI.ImageClickEventArgs e)
		{
			DeleteCode();
			SelectedIndexChanged();
		}
		private void btnClear_Click(object sender, System.Web.UI.ImageClickEventArgs e)
		{
			SelectedIndexChanged();
		}


	}
}
