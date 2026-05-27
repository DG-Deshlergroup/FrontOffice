namespace FrontOffice.UserControls
{
	using System;
	using System.Data;
	using System.Drawing;
	using System.Web;
	using System.Web.UI.WebControls;
	using System.Web.UI.HtmlControls;

	/// <summary>
	///		Summary description for Menu.
	/// </summary>
	public partial  class Menu : System.Web.UI.UserControl
	{
		protected string _ImgPath = "";
		public string XmlMenuFile
		{
			set
			{
				if(value != null && value.Length > 0)
				{
					string intgr      = System.Configuration.ConfigurationSettings.AppSettings["Integrated"];
					string intgrComm  = System.Configuration.ConfigurationSettings.AppSettings["IntegratedCommunication"];
					if(intgr == "N")
					{
						if(intgrComm == "N")
							value = value.Replace(".xml", "NoCommNoVend.xml");
						else
							value = value.Replace(".xml", "NoVend.xml");
					}
					else
					{
						if(intgrComm == "N")
							value = value.Replace(".xml", "NoComm.xml");
					}
				}
				ViewState["MenuFile"] = value;
			}
			get
			{
				return (string) ViewState["MenuFile"];
			}
		}

		public string MenuSelection
		{
			set
			{
				ViewState["MenuSelection"] = value;
			}
			get
			{
				return (string) ViewState["MenuSelection"];
			}
		}

		public string ImgPath
		{
			set
			{
				_ImgPath = value;
			}
		}


		protected void Page_Load(object sender, System.EventArgs e)
		{
			btnBack.Attributes.Add("onmouseover", "this.src='/FrontOffice/images/btnBackOverLight.gif';this.style.borderColor='#005AA9'"); 
			btnBack.Attributes.Add("onmouseout", "this.src='/FrontOffice/images/btnBackLight.gif';this.style.borderColor='#93a4b9'");
			CreateMenu();
		}

		private void CreateMenu()
		{
			DataSet ds = new DataSet();
			string p = Server.MapPath(XmlMenuFile);
			ds.ReadXml(p);
			DataTable dtMenu = ds.Tables["menu"];
			DataTable dtItem = ds.Tables["item"];
			
			BuildMenu(dtMenu, dtItem);
		}

		private void BuildMenu(DataTable dtMenu, DataTable dtItem)
		{
			DataColumnCollection columns = dtMenu.Columns;
			for(int i = 0; i < dtMenu.Rows.Count; i++)
			{
				DataRow dr     = dtMenu.Rows[i];
				string hdr     = dr[columns[1]].ToString().Trim();
				string id      = "MenuControl" + (i + 1).ToString();
				DataRow[] rows = dtItem.Select(columns[0].ColumnName.Trim() + "=" + dr[columns[0]].ToString().Trim());

				if(i > 0)
					NewRowCell(MenuControl, Unit.Pixel(3), "0px");
				
				Table tbl = CreateMenuTable(id, hdr);

				TableCell tc = NewRowCell(MenuControl);
				tc.Controls.Add(tbl);

				BuildMenuTable(tbl, hdr, rows);
			}
		}

		private Table CreateMenuTable(string id, string hdr)
		{
			Table tbl = new Table();
			tbl.ID    = id;
			tbl.Width = Unit.Percentage(100);
			tbl.CellSpacing = 0;
			tbl.CellPadding = 0;
			tbl.BackColor   = Color.FromName("#FFF3D6");
			tbl.BorderStyle = BorderStyle.Outset;
			tbl.BorderWidth = Unit.Pixel(1);
			tbl.BorderColor = Color.FromName("LightSteelBlue");

			Page.RegisterStartupScript(id, 
				"<script language=javascript>OnLoadMenu('" 
				+ tbl.ClientID + "', '"
				+ hdr.Replace(" ", "") + "')</script>");

			return tbl;
		}

		private void BuildMenuTable(Table tbl, string hdr, DataRow[] rows)
		{
			TableCell tcHdr  = NewRowCell(tbl, Unit.Pixel(25), "4px");;
			tcHdr.Font.Bold  = true;
			tcHdr.Font.Name  = "Arial";
			tcHdr.Font.Size  = FontUnit.Point(10);
			tcHdr.ForeColor  = Color.FromName("White");
			tcHdr.BackColor  = Color.FromName("#5080A8");
			tcHdr.Text       = hdr;
			tcHdr.Style.Add("CURSOR", "hand");
			tcHdr.Attributes.Add("onmouseover","javascript:this.style.backgroundColor='#005AA9'");
			tcHdr.Attributes.Add("onmouseout", "javascript:this.style.backgroundColor='#5080A8'");
			tcHdr.Attributes.Add("onclick", "ShowHideMenu(this, '" + hdr.Replace(" ", "") + "')");
	
			foreach(DataRow dr in rows)
			{
				object[] o = dr.ItemArray;
				if(bool.Parse(o[1].ToString().Trim()))
				{
					TableCell tc = NewRowCell(tbl, Unit.Pixel(18), "8px");
					
					string text = o[2].ToString().Trim();
					string url  = "~/" + o[0].ToString().Trim();

					tc.Controls.Add(CreateLink(text, url));
				}
			}
		}

		private HyperLink CreateLink(string text, string url)
		{
			string color = (text == MenuSelection)?"#141191":"#004E93";
			
			HyperLink   hl = new HyperLink();
			hl.NavigateUrl = url;
			hl.Text        = text;
			hl.Width       = Unit.Percentage(100);
			hl.ForeColor   = Color.FromName(color);
			hl.Font.Name   = "Arial";
			hl.Font.Size   = FontUnit.Point(9);
			hl.Font.Bold   = true;
			hl.Attributes.Add("onmouseover","javascript:this.style.color='#D10000'");
			hl.Attributes.Add("onmouseout", "javascript:this.style.color='" + color + "'");
			hl.Style.Add("TEXT-DECORATION", "none");
			return hl;
		}
	
		private TableCell NewRowCell(Table tbl, Unit height, string leftPad)
		{
			TableCell tc = NewRowCell(tbl);
			tc.Height    = height;
			tc.Style.Add("PADDING-LEFT", leftPad);
			return tc;
		}

		private TableCell NewRowCell(Table tbl)
		{
			TableRow  tr = new TableRow();
			TableCell tc = new TableCell();
			tr.Cells.Add(tc);
			tbl.Rows.Add(tr);
			return tc;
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
			this.btnBack.Click += new System.Web.UI.ImageClickEventHandler(this.btnBack_Click);

		}
		#endregion

		private void btnBack_Click(object sender, System.Web.UI.ImageClickEventArgs e)
		{
			Response.Redirect("/FrontOffice/WebDefault.aspx");
		}
	}
}
