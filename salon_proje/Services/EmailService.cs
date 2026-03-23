using System.Net;
using System.Net.Mail;

namespace MeetingApp.Services
{
    public static class EmailService
    {
        // Bu bilgileri appsettings veya config dosyasından okuyabilirsin
        private const string SmtpHost = "smtp.gmail.com";
        private const int SmtpPort = 587;
        private const string SmtpUser = "senin@gmail.com";
        private const string SmtpPass = "uygulama_sifresi";

        public static void SendEmail(string toEmail, string subject, string body)
        {
            try
            {
                var client = new SmtpClient(SmtpHost, SmtpPort)
                {
                    Credentials = new NetworkCredential(SmtpUser, SmtpPass),
                    EnableSsl = true
                };

                var mail = new MailMessage(SmtpUser, toEmail, subject, body)
                {
                    IsBodyHtml = true
                };

                client.Send(mail);
            }
            catch (Exception ex)
            {
                // Sessizce geç ya da loglama yap
                Console.WriteLine("Email hatası: " + ex.Message);
            }
        }

        public static void SendApprovalEmail(string toEmail, string name,
                                              string meetingTitle, bool approved)
        {
            string subject = approved
                ? "✅ Toplantı Başvurunuz Onaylandı"
                : "❌ Toplantı Başvurunuz Reddedildi";

            string body = approved
                ? $@"<h3>Merhaba {name},</h3>
                     <p><b>{meetingTitle}</b> toplantısına katılım başvurunuz 
                     <span style='color:green'><b>onaylandı</b></span>.</p>
                     <p>Toplantı gününde QR kod ile giriş yapabilirsiniz.</p>"
                : $@"<h3>Merhaba {name},</h3>
                     <p><b>{meetingTitle}</b> toplantısına katılım başvurunuz 
                     <span style='color:red'><b>reddedildi</b></span>.</p>";

            SendEmail(toEmail, subject, body);
        }

        public static void SendWelcomeEmail(string toEmail, string name,
                                             string username, string password)
        {
            string subject = "🎉 Hesabınız Oluşturuldu";
            string body = $@"
                <h3>Merhaba {name},</h3>
                <p>Sisteme kaydınız tamamlandı. Giriş bilgileriniz:</p>
                <ul>
                    <li><b>Kullanıcı Adı:</b> {username}</li>
                    <li><b>Şifre:</b> {password}</li>
                </ul>
                <p>İlk girişte şifrenizi değiştirmenizi öneririz.</p>";

            SendEmail(toEmail, subject, body);
        }
    }
}