using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using CarRentalFrontOffice.Models;

namespace CarRentalFrontOffice.Data.Repositories
{
    public class LocationRepository : Repository<Location>, ILocationRepository
    {
        public LocationRepository(ApplicationDbContext context) : base(context)
        {
        }
        
        public async Task<IEnumerable<Location>> GetClientLocationsAsync(int clientId)
        {
            return await _dbSet
                .Include(l => l.Vehicule)
                .Include(l => l.Paiement)
                .Where(l => l.ClientId == clientId)
                .OrderByDescending(l => l.DateDemande)
                .ToListAsync();
        }
        
        public async Task<Location?> GetLocationWithDetailsAsync(int locationId)
        {
            return await _dbSet
                .Include(l => l.Client)
                .Include(l => l.Vehicule)
                    .ThenInclude(v => v.TypeVehicule)
                .Include(l => l.Paiement)
                .FirstOrDefaultAsync(l => l.LocationId == locationId);
        }
    }
}