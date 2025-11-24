using System.Threading.Tasks;

namespace CarRentalFrontOffice.Services
{
    public interface IQRCodeService
    {
        Task<string> GenerateQRCodeAsync(string content);
    }
}