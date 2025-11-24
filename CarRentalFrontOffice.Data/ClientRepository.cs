using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using CarRentalFrontOffice.Models;

namespace CarRentalFrontOffice.Data.Repositories
{
    public class ClientRepository : Repository<Client>, IClientRepository
    {
        public ClientRepository(ApplicationDbContext context) : base(context)
        {
        }
        
        public async Task<Client?> GetByEmailAsync(string email)
        {
            return await _dbSet.FirstOrDefaultAsync(c => c.Email == email);
        }
        
        public async Task<Client?> AuthenticateAsync(string email, string password)
        {
            // Note: En production, utilisez un hashage approprié (BCrypt, etc.)
            return await _dbSet.FirstOrDefaultAsync(
                c => c.Email == email && c.MotDePasse == password && c.IsActive
            );
        }
    }
}