namespace FrontOffice.UserControls
{
	using System;
	using System.Data;
	using System.Drawing;
	using System.Web;
	using System.Web.UI.WebControls;
	using System.Web.UI.HtmlControls;

	/// <summary>
	///		Summary description for navigate.
	/// </summary>
	public partial  class navigate : System.Web.UI.UserControl
	{
	    private int PagePosition;
		public int NumRec = 0;

		protected void Page_Load(object sender, System.EventArgs e)
		{
			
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
			this.btnLast.Click += new System.Web.UI.ImageClickEventHandler(this.btnLast_Click);
			this.btnNext.Click += new System.Web.UI.ImageClickEventHandler(this.btnNext_Click);
			this.btnPrevious.Click += new System.Web.UI.ImageClickEventHandler(this.btnPrevious_Click);
			this.btnFirst.Click += new System.Web.UI.ImageClickEventHandler(this.btnFirst_Click);

		}
		#endregion

		private void btnLast_Click(object sender, System.Web.UI.ImageClickEventArgs e)
		{
			PagePosition = (int) ViewState["pagePosition"];
			if (NumRec > 0)
			{
				this.PagePosition = NumRec - 1;
				ViewState["pagePosition"] = this.PagePosition;
				this.DataBind();
			}
		}

		private void btnPrevious_Click(object sender, System.Web.UI.ImageClickEventArgs e)
		{
			PagePosition = (int) ViewState["pagePosition"];
			if (NumRec > 0)
			{
				if(this.PagePosition > 0)
				{
					this.PagePosition--;
					ViewState["pagePosition"] = this.PagePosition;
					this.DataBind();
				}
			}
		}

		private void btnNext_Click(object sender, System.Web.UI.ImageClickEventArgs e)
		{
			PagePosition = (int) ViewState["pagePosition"];
			if (NumRec > 0)
			{
				if (this.PagePosition < NumRec - 2)
					this.PagePosition++;
				else
					this.PagePosition = NumRec - 1;
				
				ViewState["pagePosition"] = this.PagePosition;
				this.DataBind();
			}
		}

		private void btnFirst_Click(object sender, System.Web.UI.ImageClickEventArgs e)
		{
			PagePosition = (int) ViewState["pagePosition"];
			if (NumRec > 0)
			{
				this.PagePosition = 0;
				ViewState["pagePosition"] = this.PagePosition;
				this.DataBind();
			}
		}
	}
}
