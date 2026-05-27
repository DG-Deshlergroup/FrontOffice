using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.IO;
using System.Text;
using System.Web.Mail;
using System.Net;
using ErrorLog;

/// <summary>
/// Summary description for MasterClass
/// </summary>
public class MasterClass
{
    public MasterClass()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    /// <summary>//Added by Vishal(13 Feb 2018)
    /// This will write the log for the exception obtained from whole application
    /// </summary>
    /// <param name="ExceptionError"></param>
    public void WriteLogToFile(Exception ExceptionError)
    {
        ErrorLog.ErrorLog _objErrorLog = new ErrorLog.ErrorLog();
        _objErrorLog.TraceError(ExceptionError);
    }

    /// <summary>
    /// Send the mail for the errors generated in the application as log file 
    /// </summary>
    public void SendMail(string ExceptionError)
    {
        string email = System.Configuration.ConfigurationSettings.AppSettings["ContactUsEmail"];
        string OutgoingEmailDomain = System.Configuration.ConfigurationSettings.AppSettings["OutgoingEmailDomain"];

        if (email != null && email.Trim().Length > 0)
        {
            try
            {
                MailMessage msg = new MailMessage();
                msg.BodyFormat = MailFormat.Html;
                msg.To = email.Trim();
                msg.From = "vishal.patil@netwinindia.biz";
                msg.Subject = "FrontOffice Module- Error Log";

                StringBuilder sb = new StringBuilder();
                sb.Append("<b>The error log for FrontOffice Module is as below :</b>");
                sb.Append("<br>");
                sb.Append(ExceptionError);
                msg.Body = sb.ToString();

                SmtpMail.SmtpServer = OutgoingEmailDomain;
                SmtpMail.Send(msg);
            }
            catch (Exception ex)
            {
                this.WriteLogToFile(ex);
            }
        }
    }
}
