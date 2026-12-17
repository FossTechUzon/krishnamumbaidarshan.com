using MailKit.Net.Smtp;
using MimeKit;
using MimeKit.Text;
using FossTech.Helpers;

namespace FossTech.Helpers
{
    public interface IEmailService
    {
        void Send(EmailService.EmailMessage emailMessage);
    }
    public class EmailService : IEmailService
    {
        private readonly IEmailConfiguration _emailConfiguration;

        public EmailService(IEmailConfiguration emailConfiguration)
        {
            _emailConfiguration = emailConfiguration;
        }

        public void Send(EmailMessage emailMessage)
        {
            var message = new MimeMessage();
            message.To.Add(new MailboxAddress(emailMessage.ToAddress?.Name ?? "Admin", emailMessage.ToAddress?.Address));

            // Ensure sender address is authenticated SMTP username so Gmail SMTP doesn't reject it
            string senderAddress = _emailConfiguration.SmtpUsername;
            string senderDisplayName = !string.IsNullOrWhiteSpace(emailMessage.FromAddress?.Name)
                ? emailMessage.FromAddress.Name
                : (_emailConfiguration.Name ?? "Chalo Mumbai Darshan");

            message.From.Add(new MailboxAddress(senderDisplayName, senderAddress));

            // If ReplyTo is specified or FromAddress is a different address, add it as ReplyTo
            if (emailMessage.ReplyToAddress != null && !string.IsNullOrWhiteSpace(emailMessage.ReplyToAddress.Address))
            {
                message.ReplyTo.Add(new MailboxAddress(emailMessage.ReplyToAddress.Name ?? "", emailMessage.ReplyToAddress.Address));
            }
            else if (emailMessage.FromAddress != null && !string.IsNullOrWhiteSpace(emailMessage.FromAddress.Address) && !string.Equals(emailMessage.FromAddress.Address, senderAddress, System.StringComparison.OrdinalIgnoreCase))
            {
                message.ReplyTo.Add(new MailboxAddress(emailMessage.FromAddress.Name ?? "", emailMessage.FromAddress.Address));
            }

            message.Date = System.DateTimeOffset.Now;
            try
            {
                message.MessageId = MimeKit.Utils.MimeUtils.GenerateMessageId();
            }
            catch { }
            message.Headers.Add("X-Mailer", "MDTechuzon-Mailer");

            message.Subject = emailMessage.Subject ?? "Notification";

            // Build multipart/alternative with both HTML and plain text for maximum deliverability and spam avoidance
            var bodyBuilder = new BodyBuilder
            {
                HtmlBody = emailMessage.Content ?? ""
            };

            try
            {
                // Convert HTML to simple readable plain text for non-HTML/spam filters
                string plainText = System.Text.RegularExpressions.Regex.Replace(emailMessage.Content ?? "", "<[^>]+>", " ");
                plainText = System.Net.WebUtility.HtmlDecode(plainText);
                plainText = System.Text.RegularExpressions.Regex.Replace(plainText, @"\s+", " ").Trim();
                bodyBuilder.TextBody = plainText;
            }
            catch
            {
                bodyBuilder.TextBody = emailMessage.Subject ?? "Notification";
            }

            message.Body = bodyBuilder.ToMessageBody();

            try
            {
                // Be careful that the SmtpClient class is the one from Mailkit not the framework!
                using var emailClient = new SmtpClient
                {
                    ServerCertificateValidationCallback = (s, c, h, e) => true
                };

                var socketOptions = _emailConfiguration.SmtpPort == 465
                    ? MailKit.Security.SecureSocketOptions.SslOnConnect
                    : (_emailConfiguration.SmtpPort == 587
                        ? MailKit.Security.SecureSocketOptions.StartTls
                        : MailKit.Security.SecureSocketOptions.Auto);

                emailClient.Connect(_emailConfiguration.SmtpServer, _emailConfiguration.SmtpPort, socketOptions);

                emailClient.AuthenticationMechanisms.Remove("XOAUTH2");

                emailClient.Authenticate(_emailConfiguration.SmtpUsername, _emailConfiguration.SmtpPassword);

                emailClient.Send(message);

                emailClient.Disconnect(true);

                LogEmail($"SUCCESS sending to '{emailMessage.ToAddress?.Address}', Subject: '{emailMessage.Subject}'");
            }
            catch (System.Exception ex)
            {
                LogEmail($"FAILED sending to '{emailMessage.ToAddress?.Address}', Subject: '{emailMessage.Subject}', Error: {ex}");
                throw;
            }
        }

        private static void LogEmail(string logText)
        {
            string entry = $"[{System.DateTime.Now:yyyy-MM-dd HH:mm:ss}] {logText}{System.Environment.NewLine}";
            
            // Try base directory (bin\Debug\...)
            try
            {
                string dir1 = System.IO.Path.Combine(System.AppDomain.CurrentDomain.BaseDirectory, "Logs");
                if (!System.IO.Directory.Exists(dir1)) System.IO.Directory.CreateDirectory(dir1);
                System.IO.File.AppendAllText(System.IO.Path.Combine(dir1, "EmailLog.txt"), entry);
            }
            catch { }

            // Also try current working directory (project root)
            try
            {
                string dir2 = System.IO.Path.Combine(System.IO.Directory.GetCurrentDirectory(), "Logs");
                if (!System.IO.Directory.Exists(dir2)) System.IO.Directory.CreateDirectory(dir2);
                System.IO.File.AppendAllText(System.IO.Path.Combine(dir2, "EmailLog.txt"), entry);
            }
            catch { }

            // Explicit project root fallback
            try
            {
                string dir3 = @"c:\FOSSTECH\krishnamumbaidarshan.com\Logs";
                if (System.IO.Directory.Exists(dir3))
                {
                    System.IO.File.AppendAllText(System.IO.Path.Combine(dir3, "EmailLog.txt"), entry);
                }
            }
            catch { }
        }

        public class EmailMessage
        {
            public EmailAddress ToAddress { get; set; }
            public EmailAddress FromAddress { get; set; }
            public EmailAddress ReplyToAddress { get; set; }
            public string Subject { get; set; }
            public string Content { get; set; }
        }

        public class EmailAddress
        {
            public string Name { get; set; }
            public string Address { get; set; }

        }
    }
}
