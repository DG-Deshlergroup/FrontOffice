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

namespace FrontOffice.VendorRelease
{
	/// <summary>
	/// Summary description for VendRelCreate.
	/// </summary>
	

	public partial class VendRelCreate : System.Web.UI.Page
	{
	
		protected void Page_Load(object sender, System.EventArgs e)
		{
			
			if(!IsPostBack)					
				BindVendorId();

			ShowHideTOC();
		}


		#region Table Of Contents
		public void banner_TOCClick(object sender, System.EventArgs e)
		{
			ShowHideTOC();
		}
		private void ShowHideTOC()
		{
			if (Session["TOC"] != null && ((string) Session["TOC"]).Equals("FALSE"))
				SetStyleTOC(false, "5px", "932px");
			else
				SetStyleTOC(true, "197px", "740px");
		}
		private void SetStyleTOC(bool hide, string left, string width)
		{
			nav.Visible = hide;
			tblMain.Style.Remove("LEFT");
			tblMain.Style.Add("LEFT", left);
			tblMain.Style.Remove("WIDTH");
			tblMain.Style.Add("WIDTH", width);
		}
		#endregion

//***********************************************************************************
			
		private void BindVendorId()
		{
			string SQL1 = @"SELECT Tp_Id FROM EDI00100";
			lbxVendor.DataSource = Vit.getArrayList(SQL1, "ALL");
			lbxVendor.DataBind();
						


			string SQL2 = @"SELECT PONUMBER FROM POP10100";
			lbxPo.DataSource = Vit.getArrayList(SQL2, "ALL");
			lbxPo.DataBind();

		}
	
//***************************************************************************************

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
			this.btnProcess.Click += new System.Web.UI.ImageClickEventHandler(this.btnProcess_Click);
			this.btnClear.Click += new System.Web.UI.ImageClickEventHandler(this.btnClear_Click);
			this.btnDelete.Click += new System.Web.UI.ImageClickEventHandler(this.btnDelete_Click);

		}
		#endregion

		
//***************************************************************************************
		
		private void btnProcess_Click(object sender, System.Web.UI.ImageClickEventArgs e)
		{
						
			foreach (ListItem li in lbxPo.Items)
			{
				if (li.Selected == true)
				{
					string sql = "select * from POP10100" + " where PONUMBER = '" + li.Value + "' AND POTYPE = '" + "B" + "'";
					DataTable dth = Vit.getTable(sql);
					if(dth.Rows.Count > 0)                    // if record found then
					{
						sql = "select * from POP10110" + " where PONUMBER = '" + li.Value + "' ";
						DataTable dtd = Vit.getTable(sql);
						if(dtd.Rows.Count > 0)
						{
							
							GetTimeFrames();
						}
					}
									
				}
						
			}

		}

//****************************************************************************************

		private void GetTimeFrames()
		{
			


		}


//****************************************************************************************

		private void btnClear_Click(object sender, System.Web.UI.ImageClickEventArgs e)
		{
		
		}


		private void btnDelete_Click(object sender, System.Web.UI.ImageClickEventArgs e)
		{
		
		}

		


//***********************************************************************************

		

	}
}
