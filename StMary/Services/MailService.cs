using MailKit.Net.Smtp;
using Microsoft.Extensions.Options;
using MimeKit;
using Serilog;
using StMary.Models;

namespace StMary.Services
{
    public interface IMailService
    {
        bool SendMail(MailData Mail_Data);
        bool ReceiveMail(MailData Mail_Data);
        Task<bool> SendAsync(MailData Mail_Data);
    }
    public class MailService : IMailService
    {
        EmailSettings _settings = null;
        public MailService(IOptions<EmailSettings> options)
        {
            _settings = options.Value;
        }
        public bool SendMail(MailData Mail_Data)
        {
            try
            {
                //MimeMessage - a class from Mimekit
                MimeMessage email_Message = new MimeMessage();
                MailboxAddress email_From = new MailboxAddress(_settings.Name, _settings.EmailId);
                email_Message.From.Add(email_From);
                MailboxAddress email_To = new MailboxAddress(Mail_Data.RecipientName, Mail_Data.RecipientEmailId);
                email_Message.To.Add(email_To);
                email_Message.Subject = Mail_Data.EmailSubjectLine;
                BodyBuilder emailBodyBuilder = new BodyBuilder();
                emailBodyBuilder.TextBody = Mail_Data.EmailMessageBody;
                email_Message.Body = emailBodyBuilder.ToMessageBody();
                //this is the SmtpClient class from the Mailkit.Net.Smtp namespace, not the System.Net.Mail one
                SmtpClient MailClient = new SmtpClient();
                MailClient.Connect(_settings.Host, _settings.Port, _settings.UseSSL);
                MailClient.Authenticate(_settings.EmailId, _settings.Password);
                MailClient.Send(email_Message);
                MailClient.Disconnect(true);
                MailClient.Dispose();
                return true;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error in sending email");
                // Exception Details
                return false;
            }
        }
        public bool ReceiveMail(MailData Mail_Data)
        {
            try
            {
                //MimeMessage - a class from Mimekit
                MimeMessage email_Message = new MimeMessage();
                MailboxAddress email_From = new MailboxAddress(Mail_Data.RecipientName, Mail_Data.RecipientEmailId);
                email_Message.From.Add(email_From);
                MailboxAddress email_To = new MailboxAddress(_settings.Name, _settings.EmailId);
                email_Message.To.Add(email_To);
                email_Message.Subject = Mail_Data.EmailSubjectLine;
                BodyBuilder emailBodyBuilder = new BodyBuilder();
                emailBodyBuilder.TextBody = Mail_Data.EmailMessageBody;
                email_Message.Body = emailBodyBuilder.ToMessageBody();
                //this is the SmtpClient class from the Mailkit.Net.Smtp namespace, not the System.Net.Mail one
                SmtpClient MailClient = new SmtpClient();
                MailClient.Connect(_settings.Host, _settings.Port, _settings.UseSSL);
                MailClient.Authenticate(_settings.EmailId, _settings.Password);
                MailClient.Send(email_Message);
                MailClient.Disconnect(true);
                MailClient.Dispose();
                return true;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error in sending email");
                // Exception Details
                return false;
            }
        }
        //string mailTo, string subject, string message, string[] attachments, bool isHtml
        public async Task<bool> SendAsync(MailData Mail_Data)
        {
            try
            {
                //MimeMessage - a class from Mimekit
                MimeMessage email_Message = new MimeMessage();
                MailboxAddress email_From = new MailboxAddress(_settings.Name, _settings.EmailId);
                email_Message.From.Add(email_From);
                MailboxAddress email_To = new MailboxAddress(Mail_Data.RecipientName, Mail_Data.RecipientEmailId);
                email_Message.To.Add(email_To);
                email_Message.Subject = Mail_Data.EmailSubjectLine;
                BodyBuilder emailBodyBuilder = new BodyBuilder();
                emailBodyBuilder.TextBody = Mail_Data.EmailMessageBody;

                // Add attachments
                foreach (var attachment in Mail_Data.EmailAttachments)
                {
                    emailBodyBuilder.Attachments.Add(attachment);
                }

                email_Message.Body = emailBodyBuilder.ToMessageBody();

                //this is the SmtpClient class from the Mailkit.Net.Smtp namespace, not the System.Net.Mail one
                using (SmtpClient MailClient = new SmtpClient())
                {
                    await MailClient.ConnectAsync(_settings.Host, _settings.Port, _settings.UseSSL);
                    await MailClient.AuthenticateAsync(_settings.EmailId, _settings.Password);
                    await MailClient.SendAsync(email_Message);
                    await MailClient.DisconnectAsync(true);
                }

                return true;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error in sending email");
                // Exception Details
                return false;
            }
        }

    }
}
