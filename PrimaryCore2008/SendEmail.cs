using System;
using System.Configuration;
using System.Diagnostics;
using System.Net;
using System.Net.Mail;

namespace PrimaryPageControls2008
{
    /// <summary>
    /// Summary description for SendEmail.
    /// </summary>
    public class SendEmail
	{
		public SendEmail()
		{
			//
			// TODO: Add constructor logic here
			//
		}
		public void SendEmailMsg(string strBody, string strSubject, string strTo, string strFrom, ref bool blnSend)
		{
			try
			{
                using (MailMessage mail = new MailMessage())
                {
                    if (string.IsNullOrEmpty(strFrom))
                    {
                        strFrom = ConfigurationSettings.AppSettings["EMailFrom"].ToString();
                    }

                    if (string.IsNullOrEmpty(strTo))
                    {
                        strTo = ConfigurationSettings.AppSettings["EMailTo"].ToString();
                    }

                    mail.From = new MailAddress("no-reply@medprosuite.com", "MedProSuite.com");
                    mail.Subject = strSubject;
                    mail.Body = strBody;
                    mail.IsBodyHtml = true;
                    mail.DeliveryNotificationOptions = DeliveryNotificationOptions.OnFailure;

                    MailAddress replyToParse = new MailAddress(strFrom);
                    if (!string.IsNullOrEmpty(replyToParse.DisplayName))
                    {
                        mail.ReplyTo = new MailAddress(replyToParse.Address, replyToParse.DisplayName);
                    }
                    else
                    {
                        mail.ReplyTo = new MailAddress(replyToParse.Address);
                    }

                    mail.To.Add(strTo);

                    NetworkCredential networkCredential = new NetworkCredential("Mitra US Computer Solutions", "wfFGbh8LpHeL72wAz1L6FA");
                    SmtpClient mailServer = new SmtpClient("smtp.mandrillapp.com", 587) { UseDefaultCredentials = false, Credentials = networkCredential };

                    mailServer.EnableSsl = true;
                    mailServer.DeliveryMethod = SmtpDeliveryMethod.Network;
                    mailServer.Send(mail);
                }

                blnSend = true;
			}
			catch (Exception ex)
			{
				blnSend	= false;
				string str = ex.ToString();
			}
		}

		public void SendEmailMsg(string strBody, string strSubject, string strTo, string strFrom, string strCC, string strBCC)
		{
            try
            {
                using (MailMessage mail = new MailMessage())
                {
                    if (string.IsNullOrEmpty(strFrom))
                    {
                        strFrom = ConfigurationSettings.AppSettings["EMailFrom"].ToString();
                    }

                    if (string.IsNullOrEmpty(strTo))
                    {
                        strTo = ConfigurationSettings.AppSettings["EMailTo"].ToString();
                    }

                    if (string.IsNullOrEmpty(strCC))
                    {
                        strCC = ConfigurationSettings.AppSettings["EMailCC"].ToString();
                    }

                    if (string.IsNullOrEmpty(strBCC))
                    {
                        strBCC = ConfigurationSettings.AppSettings["EMailBCC"].ToString();
                    }

                    mail.From = new MailAddress("no-reply@medprosuite.com", "MedProSuite.com");
                    mail.Subject = strSubject;
                    mail.Body = strBody;
                    mail.IsBodyHtml = true;
                    mail.DeliveryNotificationOptions = DeliveryNotificationOptions.OnFailure;

                    MailAddress replyToParse = new MailAddress(strFrom);
                    if (!string.IsNullOrEmpty(replyToParse.DisplayName))
                    {
                        mail.ReplyTo = new MailAddress(replyToParse.Address, replyToParse.DisplayName);
                    }
                    else
                    {
                        mail.ReplyTo = new MailAddress(replyToParse.Address);
                    }

                    mail.To.Add(strTo);

                    if (!string.IsNullOrEmpty(strCC))
                    {
                        mail.CC.Add(strCC);
                    }

                    if (!string.IsNullOrEmpty(strBCC))
                    {
                        mail.Bcc.Add(strBCC);
                    }

                    NetworkCredential networkCredential = new NetworkCredential("Mitra US Computer Solutions", "wfFGbh8LpHeL72wAz1L6FA");
                    SmtpClient mailServer = new SmtpClient("smtp.mandrillapp.com", 587) { UseDefaultCredentials = false, Credentials = networkCredential };

                    mailServer.EnableSsl = true;
                    mailServer.DeliveryMethod = SmtpDeliveryMethod.Network;
                    mailServer.Send(mail);
                }
            }
            catch (Exception exc)
            {
                GSACaughtException.GSACaughtException ce = new GSACaughtException.GSACaughtException(exc, new StackFrame().GetMethod().Name, (long)GSACaughtException.GSACaughtException.GlobalSeverityLevel.HighSeverity);
                throw;
            }

        }
        public void SendEmailMsg(string strBody, string strSubject, string strTo, string strFrom, string strCC, string strBCC, out bool blnSend)
        {
            try
            {
                using (MailMessage mail = new MailMessage())
                {
                    if (string.IsNullOrEmpty(strFrom))
                    {
                        strFrom = ConfigurationSettings.AppSettings["EMailFrom"].ToString();
                    }

                    if (string.IsNullOrEmpty(strTo))
                    {
                        strTo = ConfigurationSettings.AppSettings["EMailTo"].ToString();
                    }

                    if (string.IsNullOrEmpty(strCC))
                    {
                        strCC = ConfigurationSettings.AppSettings["EMailCC"].ToString();
                    }

                    if (string.IsNullOrEmpty(strBCC))
                    {
                        strBCC = ConfigurationSettings.AppSettings["EMailBCC"].ToString();
                    }

                    mail.From = new MailAddress("no-reply@medprosuite.com", "MedProSuite.com");
                    mail.Subject = strSubject;
                    mail.Body = strBody;
                    mail.IsBodyHtml = true;
                    mail.DeliveryNotificationOptions = DeliveryNotificationOptions.OnFailure;

                    MailAddress replyToParse = new MailAddress(strFrom);
                    if (!string.IsNullOrEmpty(replyToParse.DisplayName))
                    {
                        mail.ReplyTo = new MailAddress(replyToParse.Address, replyToParse.DisplayName);
                    }
                    else
                    {
                        mail.ReplyTo = new MailAddress(replyToParse.Address);
                    }

                    mail.To.Add(strTo);

                    if (!string.IsNullOrEmpty(strCC))
                    {
                        mail.CC.Add(strCC);
                    }

                    if (!string.IsNullOrEmpty(strBCC))
                    {
                        mail.Bcc.Add(strBCC);
                    }

                    NetworkCredential networkCredential = new NetworkCredential("Mitra US Computer Solutions", "wfFGbh8LpHeL72wAz1L6FA");
                    SmtpClient mailServer = new SmtpClient("smtp.mandrillapp.com", 587) { UseDefaultCredentials = false, Credentials = networkCredential };

                    mailServer.EnableSsl = true;
                    mailServer.DeliveryMethod = SmtpDeliveryMethod.Network;
                    mailServer.Send(mail);
                }

                blnSend = true;
            }
            catch (Exception ex)
            {
                blnSend = false;
                string str = ex.ToString();
            }
        }
		
		public void SendEmailMsg(string strBody, string strSubject, string strTo, string strFrom)
		{
            using (MailMessage mail = new MailMessage())
            {
                if (string.IsNullOrEmpty(strFrom))
                {
                    strFrom = ConfigurationSettings.AppSettings["EMailFrom"].ToString();
                }

                if (string.IsNullOrEmpty(strTo))
                {
                    strTo = ConfigurationSettings.AppSettings["EMailTo"].ToString();
                }

                mail.From = new MailAddress("no-reply@medprosuite.com", "MedProSuite.com");
                mail.Subject = strSubject;
                mail.Body = strBody;
                mail.IsBodyHtml = true;
                mail.DeliveryNotificationOptions = DeliveryNotificationOptions.OnFailure;

                MailAddress replyToParse = new MailAddress(strFrom);
                if (!string.IsNullOrEmpty(replyToParse.DisplayName))
                {
                    mail.ReplyTo = new MailAddress(replyToParse.Address, replyToParse.DisplayName);
                }
                else
                {
                    mail.ReplyTo = new MailAddress(replyToParse.Address);
                }

                mail.To.Add(strTo);

                NetworkCredential networkCredential = new NetworkCredential("Mitra US Computer Solutions", "wfFGbh8LpHeL72wAz1L6FA");
                SmtpClient mailServer = new SmtpClient("smtp.mandrillapp.com", 587) { UseDefaultCredentials = false, Credentials = networkCredential };

                mailServer.EnableSsl = true;
                mailServer.DeliveryMethod = SmtpDeliveryMethod.Network;
                mailServer.Send(mail);
            }
        }

		public void SendEmailMsg(string strBody, string strSubject, string strTo, string strFrom, string strBCC)
		{
            using (MailMessage mail = new MailMessage())
            {
                if (string.IsNullOrEmpty(strFrom))
                {
                    strFrom = ConfigurationSettings.AppSettings["EMailFrom"].ToString();
                }

                if (string.IsNullOrEmpty(strTo))
                {
                    strTo = ConfigurationSettings.AppSettings["EMailTo"].ToString();
                }

                if (string.IsNullOrEmpty(strBCC))
                {
                    strBCC = ConfigurationSettings.AppSettings["EMailBCC"].ToString();
                }

                mail.From = new MailAddress("no-reply@medprosuite.com", "MedProSuite.com");
                mail.Subject = strSubject;
                mail.Body = strBody;
                mail.IsBodyHtml = true;
                mail.DeliveryNotificationOptions = DeliveryNotificationOptions.OnFailure;

                MailAddress replyToParse = new MailAddress(strFrom);
                if (!string.IsNullOrEmpty(replyToParse.DisplayName))
                {
                    mail.ReplyTo = new MailAddress(replyToParse.Address, replyToParse.DisplayName);
                }
                else
                {
                    mail.ReplyTo = new MailAddress(replyToParse.Address);
                }

                mail.To.Add(strTo);

                if (!string.IsNullOrEmpty(strBCC))
                {
                    mail.Bcc.Add(strBCC);
                }

                NetworkCredential networkCredential = new NetworkCredential("Mitra US Computer Solutions", "wfFGbh8LpHeL72wAz1L6FA");
                SmtpClient mailServer = new SmtpClient("smtp.mandrillapp.com", 587) { UseDefaultCredentials = false, Credentials = networkCredential };

                mailServer.EnableSsl = true;
                mailServer.DeliveryMethod = SmtpDeliveryMethod.Network;
                mailServer.Send(mail);
            }
        }
	}
}
