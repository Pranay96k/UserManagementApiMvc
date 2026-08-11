using System.Net;
using System.Net.Mail;

namespace UserManagementApiMvc.Services
{
    public class EmailService
    {
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public void SendVerificationEmail(string toEmail, string name, string language, string verificationLink)
        {
            string subject;
            string body;

            if (language == "DE")
            {
                subject = "E-Mail-Bestätigung";
                body = $"Lieber {name},<br/><br/>Bitte <a href='{verificationLink}'>klicken Sie hier</a>, um Ihre E-Mail-Adresse zu bestätigen.<br/><br/>Vielen Dank";
            }
            else
            {
                subject = "Email Verification";
                body = $"Dear {name},<br/><br/>Please <a href='{verificationLink}'>click here</a> to verify your email.<br/><br/>Thanks";
            }

            string smtpHost = _configuration["EmailSettings:SmtpHost"];
            int smtpPort = int.Parse(_configuration["EmailSettings:SmtpPort"]);
            string fromEmail = _configuration["EmailSettings:FromEmail"];
            string fromPassword = _configuration["EmailSettings:FromPassword"];
            bool enableSsl = bool.Parse(_configuration["EmailSettings:EnableSsl"]);

            using (MailMessage mail = new MailMessage())
            {
                mail.From = new MailAddress(fromEmail);
                mail.To.Add(toEmail);
                mail.Subject = subject;
                mail.Body = body;
                mail.IsBodyHtml = true;

                using (SmtpClient smtp = new SmtpClient(smtpHost, smtpPort))
                {
                    smtp.Credentials = new NetworkCredential(fromEmail, fromPassword);
                    smtp.EnableSsl = enableSsl;
                    smtp.Send(mail);
                }
            }
        }
    }
}
