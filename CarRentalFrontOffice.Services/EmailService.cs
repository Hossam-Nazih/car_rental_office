using System.Threading.Tasks;
using MailKit.Net.Smtp;
using MimeKit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace CarRentalFrontOffice.Services
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<EmailService> _logger;

        public EmailService(IConfiguration configuration, ILogger<EmailService> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        public async Task SendEmailAsync(string toEmail, string subject, string body)
        {
            try
            {
                var message = new MimeMessage();
                message.From.Add(new MailboxAddress("CarRental", _configuration["Email:Username"]));
                message.To.Add(new MailboxAddress("", toEmail));
                message.Subject = subject;

                var bodyBuilder = new BodyBuilder
                {
                    HtmlBody = body
                };
                message.Body = bodyBuilder.ToMessageBody();

                using var client = new SmtpClient();
                await client.ConnectAsync(
                    _configuration["Email:SmtpServer"],
                    int.Parse(_configuration["Email:Port"] ?? "587"),
                    MailKit.Security.SecureSocketOptions.StartTls
                );

                await client.AuthenticateAsync(
                    _configuration["Email:Username"],
                    _configuration["Email:Password"]
                );

                await client.SendAsync(message);
                await client.DisconnectAsync(true);
                
                _logger.LogInformation($"Email sent successfully to {toEmail}");
            }
            catch (System.Exception ex)
            {
                _logger.LogError(ex, $"Failed to send email to {toEmail}");
                // En développement, on continue sans bloquer l'application
            }
        }

        public async Task SendReservationConfirmationAsync(string toEmail, string clientName, string reservationNumber)
        {
            var subject = "Confirmation de réservation";
            var body = $@"
                <html>
                <body>
                    <h2>Confirmation de réservation</h2>
                    <p>Bonjour {clientName},</p>
                    <p>Votre demande de réservation a été enregistrée avec succès.</p>
                    <p><strong>Numéro de réservation:</strong> {reservationNumber}</p>
                    <p>Vous recevrez une confirmation définitive après validation.</p>
                    <br/>
                    <p>Cordialement,<br/>L'équipe CarRental</p>
                </body>
                </html>
            ";

            await SendEmailAsync(toEmail, subject, body);
        }
    }
}