using System.Net;
using System.Net.Mail;

namespace RC.Services
{
    public class EmailS
    {
        private readonly IConfiguration _config;

        public EmailS(IConfiguration config)
        {
            _config = config;
        }

        public async Task SendVerificationCode(string toEmail, string code)
        {
            var host = _config["EmailSettings:Host"]!;
            var port = int.Parse(_config["EmailSettings:Port"]!);
            var email = _config["EmailSettings:Email"]!;
            var password = _config["EmailSettings:Password"]!;

            var smtpClient = new SmtpClient(host)
            {
                Port = port,
                Credentials = new NetworkCredential(email, password),
                EnableSsl = true,
            };

            var mailMessage = new MailMessage
            {
                From = new MailAddress(email, "RUGER Cars"),
                Subject = "كود التحقق الخاص بك - RUGER",
                Body = $@"
                    <div style='font-family: Arial; text-align: center; background-color: #0a0a0a; color: white; padding: 20px;'>
                        <h2 style='color: #a855f7;'>مرحباً بك في RUGER</h2>
                        <p>كود التحقق الخاص بك هو:</p>
                        <h1 style='background: #1e3a8a; padding: 10px; display: inline-block; border-radius: 8px;'>{code}</h1>
                        <p>لا تشارك هذا الكود مع أي شخص.</p>
                    </div>",
                IsBodyHtml = true,
            };

            mailMessage.To.Add(toEmail);

            await smtpClient.SendMailAsync(mailMessage);
        }
    }
}