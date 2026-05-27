using System;
using System.IO;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using Dialup.RAS;
using System.Diagnostics;
using FrontOffice.Components;
using FrontOffice.Edi.Components;

namespace FrontOffice.UserControl
{
	/// <summary>
	/// Summary description for EdiTransmitProcess.
	/// </summary>
	public partial class EdiTransmitProcess : System.Web.UI.Page
	{
		protected void Page_Load(object sender, System.EventArgs e)
		{
			string TpId = Request.QueryString["tp"];
			if(TpId != null)
			{
				TpId = TpId.Trim();

				ImportExportFiles ieFiles = new ImportExportFiles(Server.MapPath(Request.ApplicationPath) + "\\EdiDocs");
				int count = ieFiles.ExportCount(TpId);
				
				if(count > 0)
				{
					string filepath = Server.MapPath(Request.ApplicationPath) + "\\EdiDocs";
			
					Process p = new Process();                           // start a new process
					p.StartInfo.UseShellExecute = true;                  // tells OS to use a shell
					p.StartInfo.Arguments = "-s:" + TpId;                // command argument
					p.StartInfo.FileName = "AMI.EDI.Communication.exe";  // the file name to invoke
					p.StartInfo.CreateNoWindow = true;                   // do not show MS-DOS window
					p.StartInfo.WindowStyle = ProcessWindowStyle.Hidden;
					p.StartInfo.WorkingDirectory = filepath;             // directory where the process is to start
					p.Start();                                           // start the process
					p.WaitForExit();                                     // wait for all results.
				
					int exitCode = p.ExitCode;
				}
			}
            Response.Redirect("~/UserControl/EdiTransmit.aspx?msg=" + "File transferred successfully!"); 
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
