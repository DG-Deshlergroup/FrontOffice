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
using System.Text;
using System.Web.Mail;

namespace FrontOffice
{
    public partial class ContactUs : System.Web.UI.Page
    {
        MasterClass ObjMasterClass = new MasterClass();

        protected void Page_Load(object sender, System.EventArgs e)
        {
            // Put user code to initialize the page here

            headerTitle.InnerHtml = "FrontOffice - <a href='Home.aspx' class='lnkhover'>Home</a> > Contact Us";

        }

        #region Web Form Designer generated code
        override protected void OnInit(EventArgs e)
        {
            //   this.banner.TOCClick += new FrontOffice.UserControls.Banner.TOCClickHandler(this.banner_TOCClick);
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
            this.btnSend.Click += new System.Web.UI.ImageClickEventHandler(this.btnSend_Click);
            this.btnClear.Click += new System.Web.UI.ImageClickEventHandler(this.btnClear_Click);

        }
        #endregion

        private void btnClear_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            ClearForm();
        }
        private void ClearForm()
        {
            this.Subject.ClearSelection();
            this.Company_Name.Text = string.Empty;//
            this.Contact_Name.Text = string.Empty;//
            this.eMail_Address.Text = string.Empty;
            this.Telephone.Text = string.Empty;//
            this.Comments.Text = string.Empty;
        }

        private void btnSend_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            bool status = false;
            if (IsValid)
            {
                string email = System.Configuration.ConfigurationSettings.AppSettings["ContactUsEmail"];
                string OutgoingEmailDomain = System.Configuration.ConfigurationSettings.AppSettings["OutgoingEmailDomain"];

                if (email != null && email.Trim().Length > 0)
                {
                    try
                    {
                        status = true;
                        MailMessage msg = new MailMessage();
                        msg.BodyFormat = MailFormat.Html;
                        msg.To = email.Trim();
                        msg.From = string.Format("\"{0}\" <{1}>", this.Contact_Name.Text.Trim(), this.eMail_Address.Text.Trim());
                        msg.Subject = string.Format("FrontOffice/ContactUs: {0}", this.Subject.SelectedItem.Text.Trim());

                        StringBuilder sb = new StringBuilder();
                        sb.Append("<b>Company Name: </b>");
                        sb.Append(this.Company_Name.Text.Trim());
                        sb.Append("<br>");
                        sb.Append("<b>Contact Name: </b>");
                        sb.Append(this.Contact_Name.Text.Trim());
                        sb.Append("<br>");
                        sb.Append("<b>e-Mail: </b>");
                        sb.Append(this.eMail_Address.Text.Trim());
                        sb.Append("<br>");
                        sb.Append("<b>Telephone: </b>");
                        sb.Append(this.Telephone.Text.Trim());
                        sb.Append("<br><br>");
                        sb.Append("--- ");
                        sb.Append(this.Subject.SelectedItem.Text.Trim());
                        sb.Append(" ---");
                        sb.Append("<br>");
                        sb.Append(this.Comments.Text.Trim().Replace("\n", "<br>"));
                        sb.Append("<br>");
                        msg.Body = sb.ToString();
                        SmtpMail.SmtpServer = OutgoingEmailDomain;
                        SmtpMail.Send(msg);
                        ClearForm();
                    }
                    catch (Exception ex)
                    {
                        status = false;
                        ObjMasterClass.WriteLogToFile(ex);
                    }
                }
            }
            Status.Visible = true;
            if (status)
                Status.Text = "Your email message was sent successfully";
            else
                Status.Text = "We were unable to send your email message";

        }
    }
}