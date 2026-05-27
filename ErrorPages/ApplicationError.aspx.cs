using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;

namespace FrontOffice.ErrorPages
{
	/// <summary>
	/// Summary description for ApplicationError.
	/// </summary>
	public partial class ApplicationError : System.Web.UI.Page
	{
	
		protected void Page_Load(object sender, System.EventArgs e)
		{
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

		#region Web Form Designer generated code
		override protected void OnInit(EventArgs e)
		{
			this.banner.TOCClick += new FrontOffice.UserControls.Banner.TOCClickHandler(this.banner_TOCClick);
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
