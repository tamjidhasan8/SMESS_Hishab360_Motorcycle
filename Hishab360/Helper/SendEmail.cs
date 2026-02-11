using EASendMail;
using Hishab360.DTO.Entity;
using Microsoft.AspNetCore.Hosting;
using System;

namespace Hishab360.Helper
{
    public class SendEmail
    {
        private readonly EmailConfiguration _emailConfig;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public SendEmail(EmailConfiguration emailConfig, IWebHostEnvironment webHostEnvironment)
        {
            _emailConfig = emailConfig;
            _webHostEnvironment = webHostEnvironment;
        }

        public bool SendEmailwithData(string recipientEmail, string subject, string body, string attachmentFileName)
        {
            try
            {
                SmtpMail oMail = new SmtpMail("TryIt");

                // Set sender email address
                oMail.From = _emailConfig.From;

                // Set recipient email address
                oMail.To = recipientEmail;

                // Set email subject
                oMail.Subject = subject;

                // Set email body
                oMail.TextBody = body;

                // Add attachment
                string attachmentFilePath = _webHostEnvironment.WebRootPath + "/pdfs/" + attachmentFileName;
                oMail.AddAttachment(attachmentFilePath);

                // Configure SMTP server
                SmtpServer oServer = new SmtpServer(_emailConfig.SmtpServer)
                {
                    User = _emailConfig.UserName,
                    Password = _emailConfig.Password,
                    Port = _emailConfig.Port,
                    ConnectType = SmtpConnectType.ConnectSSLAuto
                };

                // Send the email
                SmtpClient oSmtp = new SmtpClient();
                oSmtp.SendMail(oServer, oMail);

                return true; // Email sent successfully
            }
            catch (Exception ex)
            {
                // Log exception (you can log to a file, database, etc.)
                Console.WriteLine("Error sending email: " + ex.Message);
                return false; // Email sending failed
            }
        }
    }
}
