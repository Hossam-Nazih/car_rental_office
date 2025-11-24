using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using CarRentalFrontOffice.Models;

namespace CarRentalFrontOffice.Data.Repositories
{
    public class VehiculeRepository : Repository<Vehicule>, IVehiculeRepository
    {
        public VehiculeRepository(ApplicationDbContext context) : base(context)
        {
        }
        
        public async Task<IEnumerable<Vehicule>> GetAvailableVehiclesAsync()
        {
            return await _dbSet
                .Include(v => v.TypeVehicule)
                .Where(v => v.EstDisponible)
                .ToListAsync();
        }
        
        public async Task<IEnumerable<Vehicule>> GetVehiclesByTypeAsync(int typeId)
        {
            return await _dbSet
                .Include(v => v.TypeVehicule)
                .Where(v => v.TypeVehiculeId == typeId && v.EstDisponible)
                .ToListAsync();
        }
    }
}