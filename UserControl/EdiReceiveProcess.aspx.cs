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
using System.Diagnostics;
using FrontOffice.Components;
using FrontOffice.Edi.Components;
using System.Reflection;
using Dialup.RAS;
using System.Text;

namespace FrontOffice.UserControl
{
    /// <summary>
    /// Summary description for EdiReceiveProcess.
    /// </summary>

    public partial class EdiReceiveProcess : System.Web.UI.Page
    {
        MasterClass ObjMasterClass = new MasterClass();

        protected void Page_Load(object sender, System.EventArgs e)
        {
            string TpId = Request.QueryString["tp"];
            StringBuilder sb = new StringBuilder();
            //int exitCode = 0; 
            if (TpId != null && TpId.Length > 0)
            {
                string[] tpArr = TpId.Split('|');
                foreach (string tp in tpArr)
                {
                    try
                    {
                        Process p = new Process();      // start a new process
                        //Commented by Vishal on 5th March 2020
                        //if (tp.Length > 0)
                        //{
                        //    //System.Threading.Thread.Sleep(1000);
                        //    string filepath = Server.MapPath(Request.ApplicationPath) + "\\EdiDocs";

                        //    p.StartInfo.UseShellExecute = true;                  // tells OS to use a shell

                        //    // sam 5/24/2010 - corrected line below so to be able to receive multiple TP's at once.
                        //    // replaced "TpId" which contains one or multiple TP's with "tp" from the 'foreach' statement.

                        //    p.StartInfo.Arguments = "-r:" + tp;                   // command argument
                        //    p.StartInfo.FileName = "AMI.EDI.Communication.exe";  // the file name to invoke
                        //    p.StartInfo.CreateNoWindow = true;                  // do not show MS-DOS window
                        //    p.StartInfo.WindowStyle = ProcessWindowStyle.Hidden;
                        //    p.StartInfo.WorkingDirectory = filepath;             // directory where the process is to start
                        //    p.Start();                                           // start the process
                        //    p.WaitForExit();                                     // wait for all results.
                        //}
                        //Comment end

                        string receiveArgument = "-r";
                        Vit.ReceiveEDIFile(p, tp, receiveArgument); //Added the line by Vishal on 5th March 2020

                        if (sb.Length > 0)
                            sb.Append("|");

                        sb.Append(p.ExitCode);

                    }
                    catch (Exception ex)
                    {
                        ObjMasterClass.WriteLogToFile(ex);
                    }
                }
            }

            //Response.Redirect("EdiReceive.aspx?" + TpId + "=" + sb.ToString()); //sb.ToString());
            Response.Redirect("~/UserControl/frmedireceive.aspx?" + TpId + "=" + sb.ToString()); //sb.ToString());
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
