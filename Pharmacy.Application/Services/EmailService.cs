using System;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace Pharmacy.Application.Services
{
    public interface IEmailService
    {
        Task<bool> SendOtpAsync(string toEmail, string otp);
    }

    public class EmailService : IEmailService
    {
        private readonly EmailSettings _settings;

        public EmailService(EmailSettings settings)
        {
            _settings = settings;
        }

        public async Task<bool> SendOtpAsync(string toEmail, string otp)
        {
            if (string.IsNullOrWhiteSpace(_settings.Host) ||
                string.IsNullOrWhiteSpace(_settings.Username) ||
                string.IsNullOrWhiteSpace(_settings.Password))
            {
                WriteOtpLog(toEmail, otp);
                return true;
            }

            try
            {
                using var client = new SmtpClient(_settings.Host, _settings.Port)
                {
                    Credentials = new NetworkCredential(_settings.Username, _settings.Password),
                    EnableSsl = _settings.UseSsl,
                    Timeout = 15000
                };

                var message = new MailMessage
                {
                    From = new MailAddress(_settings.From),
                    Subject = "رمز استعادة كلمة المرور | صيدلية الوليد",
                    IsBodyHtml = true,
                    BodyEncoding = Encoding.UTF8,
                    SubjectEncoding = Encoding.UTF8,
                    Body = BuildOtpEmail(toEmail, otp)
                };
                message.To.Add(toEmail);

                await client.SendMailAsync(message);
                return true;
            }
            catch
            {
                WriteOtpLog(toEmail, otp);
                return true;
            }
        }

        private static string BuildOtpEmail(string toEmail, string otp)
        {
            var firstHalf = otp.Substring(0, 3);
            var secondHalf = otp.Substring(3, 3);

            return $@"<!DOCTYPE html>
<html lang=""ar"" dir=""rtl"">
<head>
    <meta charset=""utf-8"" />
    <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"" />
</head>
<body style=""margin:0;padding:0;background-color:#f1f5f9;font-family:'Segoe UI',Tahoma,Arial,sans-serif;"">
    <table role=""presentation"" width=""100%"" cellpadding=""0"" cellspacing=""0"" style=""background-color:#f1f5f9;padding:24px 12px;"">
        <tr>
            <td align=""center"">
                <table role=""presentation"" width=""100%"" style=""max-width:600px;background-color:#ffffff;border-radius:18px;overflow:hidden;box-shadow:0 8px 30px rgba(30,58,138,.12);"">
                    <!-- Header -->
                    <tr>
                        <td style=""background:linear-gradient(135deg,#1E3A8A,#2563EB);padding:32px 24px;text-align:center;"">
                            <table role=""presentation"" cellpadding=""0"" cellspacing=""0"" style=""margin:0 auto;"">
                                <tr>
                                    <td align=""center"" style=""background:rgba(255,255,255,.15);border-radius:50%;width:64px;height:64px;"">
                                        <span style=""font-size:30px;line-height:64px;display:block;"">&#128138;</span>
                                    </td>
                                </tr>
                            </table>
                            <h1 style=""margin:14px 0 4px;color:#ffffff;font-size:22px;font-weight:700;"">صيدلية الوليد</h1>
                            <p style=""margin:0;color:rgba(255,255,255,.85);font-size:14px;"">استعادة كلمة المرور</p>
                        </td>
                    </tr>
                    <!-- Body -->
                    <tr>
                        <td style=""padding:32px 28px;"">
                            <p style=""margin:0 0 6px;color:#0f172a;font-size:16px;font-weight:600;"">مرحباً،</p>
                            <p style=""margin:0 0 20px;color:#475569;font-size:14px;line-height:1.8;"">
                                استلمنا طلباً لإعادة تعيين كلمة المرور الخاصة بحسابك في <strong>صيدلية الوليد</strong>.
                                استخدم الرمز التالي لإكمال العملية:
                            </p>
                            <table role=""presentation"" cellpadding=""0"" cellspacing=""0"" style=""margin:0 auto 24px;"">
                                <tr>
                                    <td align=""center"" style=""background:#f8fafc;border:2px dashed #2563EB;border-radius:14px;padding:18px 36px;letter-spacing:14px;direction:ltr;font-size:32px;font-weight:700;color:#1E3A8A;font-family:'Courier New',monospace;"">{firstHalf}&nbsp;{secondHalf}</td>
                                </tr>
                            </table>
                            <p style=""margin:0 0 6px;color:#64748b;font-size:13px;line-height:1.8;"">
                                <strong style=""color:#ef4444;"">الرمز صالح لمدة 10 دقائق فقط.</strong><br />
                                إذا لم تطلب استعادة كلمة المرور، يمكنك تجاهل هذه الرسالة بأمان.
                            </p>
                        </td>
                    </tr>
                    <!-- Footer -->
                    <tr>
                        <td style=""background:#f8fafc;padding:18px 24px;text-align:center;border-top:1px solid #e2e8f0;"">
                            <p style=""margin:0 0 4px;color:#475569;font-size:13px;font-weight:600;"">صيدلية الوليد — صحتك أولويتنا</p>
                            <p style=""margin:0;color:#94a3b8;font-size:12px;"">هذه رسالة آلية، يرجى عدم الرد عليها. خدمة العملاء: <span style=""direction:ltr;unicode-bidi:embed;"">{toEmail}</span></p>
                        </td>
                    </tr>
                </table>
                <p style=""color:#94a3b8;font-size:11px;margin-top:14px;"">&copy; {DateTime.Now.Year} صيدلية الوليد. جميع الحقوق محفوظة.</p>
            </td>
        </tr>
    </table>
</body>
</html>";
        }

        private static void WriteOtpLog(string toEmail, string otp)
        {
            try
            {
                var dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Pharmacy");
                Directory.CreateDirectory(dir);
                var line = $"[{DateTime.Now:HH:mm:ss}] OTP for {toEmail}: {otp}";
                System.IO.File.AppendAllText(Path.Combine(dir, "otp.log"), line + Environment.NewLine);
            }
            catch
            {
            }
        }
    }

    public class EmailSettings
    {
        public string Host { get; set; } = string.Empty;
        public int Port { get; set; } = 587;
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string From { get; set; } = string.Empty;
        public bool UseSsl { get; set; } = true;
    }
}
