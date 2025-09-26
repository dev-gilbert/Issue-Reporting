using System.Net;
using System.Net.Mail;
using UmuturageApp.Models;

namespace UmuturageApp.Services
{
    public interface IEmailService
    {
        Task SendStatusChangeNotificationAsync(Issue issue, string oldStatus, string newStatus);
        Task SendNewIssueNotificationAsync(Issue issue);
    }

    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<EmailService> _logger;

        public EmailService(IConfiguration configuration, ILogger<EmailService> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        public async Task SendStatusChangeNotificationAsync(Issue issue, string oldStatus, string newStatus)
        {
            try
            {
                var subject = $"Impinduka ku kibazo #{issue.Id}: {issue.Title}";
                var body = $@"
                    <h2>Muraho {issue.ReporterName},</h2>
                    
                    <p>Ikibazo cyawe cyahinduye uko kigenda:</p>
                    
                    <div style='border: 1px solid #ddd; padding: 15px; margin: 10px 0; background-color: #f9f9f9;'>
                        <h3>Ikibazo: {issue.Title}</h3>
                        <p><strong>Ibisobanuro:</strong> {issue.Description}</p>
                        <p><strong>Icyiciro:</strong> {issue.Category}</p>
                        <p><strong>Mbere:</strong> {GetStatusInKinyarwanda(oldStatus)}</p>
                        <p><strong>Ubu:</strong> {GetStatusInKinyarwanda(newStatus)}</p>
                        <p><strong>Igihe cyahinduwe:</strong> {DateTime.Now:dd/MM/yyyy HH:mm}</p>
                    </div>
                    
                    <p>Murakoze guhanga raporo. Tukomeje gukora ku ikibazo.</p>
                    
                    <p>Ubwiyunge,<br>
                    Ubutegetsi bw'Umudugudu</p>
                ";

                await SendEmailAsync(issue.ReporterEmail, subject, body);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send status change notification for issue {IssueId}", issue.Id);
            }
        }

        public async Task SendNewIssueNotificationAsync(Issue issue)
        {
            try
            {
                var adminEmail = _configuration["Email:AdminEmail"];
                if (string.IsNullOrEmpty(adminEmail)) return;

                var subject = $"Ikibazo gishya #{issue.Id}: {issue.Title}";
                var body = $@"
                    <h2>Ikibazo gishya cyatanzwe</h2>
                    
                    <div style='border: 1px solid #ddd; padding: 15px; margin: 10px 0; background-color: #f9f9f9;'>
                        <h3>Ikibazo: {issue.Title}</h3>
                        <p><strong>Ibisobanuro:</strong> {issue.Description}</p>
                        <p><strong>Icyiciro:</strong> {issue.Category}</p>
                        <p><strong>Watanze raporo:</strong> {issue.ReporterName}</p>
                        <p><strong>Email:</strong> {issue.ReporterEmail}</p>
                        <p><strong>Telefone:</strong> {issue.ReporterPhone}</p>
                        <p><strong>Igihe:</strong> {issue.CreatedAt:dd/MM/yyyy HH:mm}</p>
                    </div>
                    
                    <p>Kanda hano kugira ngo ubone ikibazo: <a href='https://your-app-url.com/admin'>Dashboard</a></p>
                ";

                await SendEmailAsync(adminEmail, subject, body);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send new issue notification for issue {IssueId}", issue.Id);
            }
        }

        private async Task SendEmailAsync(string toEmail, string subject, string body)
        {
            var smtpServer = _configuration["Email:SmtpServer"];
            var smtpPort = int.Parse(_configuration["Email:SmtpPort"] ?? "587");
            var fromEmail = _configuration["Email:FromEmail"];
            var fromPassword = _configuration["Email:FromPassword"];

            if (string.IsNullOrEmpty(smtpServer) || string.IsNullOrEmpty(fromEmail) || string.IsNullOrEmpty(fromPassword))
            {
                _logger.LogWarning("Email configuration is incomplete. Cannot send email.");
                return;
            }

            using var client = new SmtpClient(smtpServer, smtpPort);
            client.EnableSsl = true;
            client.UseDefaultCredentials = false;
            client.Credentials = new NetworkCredential(fromEmail, fromPassword);

            var mailMessage = new MailMessage
            {
                From = new MailAddress(fromEmail, "Ubutegetsi bw'Umudugudu"),
                Subject = subject,
                Body = body,
                IsBodyHtml = true
            };

            mailMessage.To.Add(toEmail);

            await client.SendMailAsync(mailMessage);
            _logger.LogInformation("Email sent successfully to {ToEmail}", toEmail);
        }

        private string GetStatusInKinyarwanda(string status)
        {
            return status switch
            {
                "Gishya" => "Gishya",
                "Kirimo gukurikiranwa" => "Kirimo gukurikiranwa",
                "Cyakemuwe" => "Cyakemuwe",
                "Gifunze" => "Gifunze",
                _ => status
            };
        }
    }
}