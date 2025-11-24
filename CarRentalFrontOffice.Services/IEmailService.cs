using System.Threading.Tasks;

namespace CarRentalFrontOffice.Services
{
    public interface IEmailService
    {
        Task SendEmailAsync(string toEmail, string subject, string body);
        Task SendReservationConfirmationAsync(string toEmail, string clientName, string reservationNumber);
    }
}