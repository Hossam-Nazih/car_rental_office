using System.Threading.Tasks;
using CarRentalFrontOffice.Models;

namespace CarRentalFrontOffice.Data.Repositories
{
    public interface IClientRepository : IRepository<Client>
    {
        Task<Client?> GetByEmailAsync(string email);
        Task<Client?> AuthenticateAsync(string email, string password);
    }
}