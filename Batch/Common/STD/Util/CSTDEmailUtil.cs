using Common.STD.DTO;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Net.Mime;

namespace Common.STD.Util
{
    [SuppressMessage("Microsoft.Design", "CA1053:StaticHolderTypesShouldNotHaveConstructors")]
    public class CSTDEmailUtil
    {
        //private static CSTDSystemConfig _systemConfig = new CSTDSystemConfig();

        public static void SendEmail(CSTDEmailDTO emailDTO)
        {
            String[] emailTo = emailDTO.To.Split(';');

            /** Added by FID)Praditha, 21-05-2014
             *  Purpose: Remove any empty values
             * **/
            emailTo = emailTo.Where(val => !String.IsNullOrEmpty(val)).ToArray();

            String[] emailCc = null;
            if (!String.IsNullOrEmpty(emailDTO.CC))
            {
                emailCc = emailDTO.CC.Split(';');
            }

            var xmlConfig = new CSTDXMLConfig(@"SystemConfig.xml");

            using (SmtpClient client = new SmtpClient(xmlConfig.Get("smtp_server"))) //smtp_server ("smtp.gmail.com", 587)
            {
                client.Port = CSTDNumberUtil.GetNumber(xmlConfig.Get("smtp_port"));
                ServicePointManager.ServerCertificateValidationCallback += (o, c, ch, er) => true;
                client.EnableSsl = false;

                MailMessage message = new MailMessage();
                message.IsBodyHtml = true;

                if (string.IsNullOrEmpty(emailDTO.From))
                    message.From = new MailAddress(CSTDSystemMasterHelper.GetValue("EMAIL_SETTING", "SMTP_MAIL_FROM"));
                else
                    message.From = new MailAddress(emailDTO.From);

                foreach (string to in emailTo)
                {
                    message.To.Add(new MailAddress(to));
                }

                if (emailCc != null)
                {
                    foreach (string cc in emailCc)
                    {
                        message.CC.Add(new MailAddress(cc));
                    }
                }
                message.Subject = emailDTO.Subject;
                message.Body = emailDTO.Content;
                if (emailDTO.AttachmentFile != null)
                {
                    foreach (string filePath in emailDTO.AttachmentFile)
                    {
                        Attachment data = new Attachment(filePath, MediaTypeNames.Application.Pdf);
                        message.Attachments.Add(data);
                    }
                }

                client.Send(message);
                message.Dispose();//need dispose,if not, will be error in used when moved
            }

        }
    }
}
