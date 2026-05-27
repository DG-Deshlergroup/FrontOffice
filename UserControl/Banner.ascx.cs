namespace FrontOffice.UserControls
{
	using System;
	using System.Data;
	using System.Drawing;
	using System.Web;
	using System.Web.UI.WebControls;
	using System.Web.UI.HtmlControls;

	/// <summary>
	///		Summary description for Banner.
	/// </summary>
	public partial  class Banner : System.Web.UI.UserControl
	{
		public string HeaderName
		{
			set
			{
				lblHeader.Text = value;
			}
			get
			{
				return lblHeader.Text;
			}
		}
		public delegate void TOCClickHandler(object sender, EventArgs e);
		public event TOCClickHandler TOCClick;

		protected virtual void OnTOCClick(EventArgs e)
		{
			if (TOCClick != null)
				TOCClick(this, e);
		}

		protected void Page_Load(object sender, System.EventArgs e)
		{
			//lnkLogin.Attributes.Add("onmouseover", "javascript:this.style.color='#E62018'");  
			//lnkLogin.Attributes.Add("onmouseout", "javascript:this.style.color='white'");
			lnkHome.Attributes.Add("onmouseover", "javascript:this.style.color='#E62018'"); 
			lnkHome.Attributes.Add("onmouseout", "javascript:this.style.color='white'");
			lnkContact.Attributes.Add("onmouseover", "javascript:this.style.color='#E62018'");  
			lnkContact.Attributes.Add("onmouseout", "javascript:this.style.color='white'");
			//btnTOC.Attributes.Add("onmouseover", "javascript:this.style.color='#E62018'"); 
			//btnTOC.Attributes.Add("onmouseout", "javascript:this.style.color='white'");

            Page.RegisterStartupScript("OnLoadBanner", "<script language=javascript>OnLoadBanner()</script>");
        }

		#region Web Form Designer generated code
		override protected void OnInit(EventArgs e)
		{
			//
			// CODEGEN: This call is required by the ASP.NET Web Form Designer.
			//
			InitializeComponent();
			base.OnInit(e);
		}
		
		///		Required method for Designer support - do not modify
		///		the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{

		}
		#endregion

		protected void btnTOC_Click(object sender, System.EventArgs e)
		{
			if (Session["TOC"] == null || ((string) Session["TOC"]).Equals("TRUE"))
				Session["TOC"] = "FALSE";
			else
				Session["TOC"] = "TRUE";
			OnTOCClick(e);
		}
	}
}
