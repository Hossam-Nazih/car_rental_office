using System.Collections.Generic;
using System.Threading.Tasks;
using CarRentalFrontOffice.Models;

namespace CarRentalFrontOffice.Data.Repositories
{
    public interface IVehiculeRepository : IRepository<Vehicule>
    {
        Task<IEnumerable<Vehicule>> GetAvailableVehiclesAsync();
        Task<IEnumerable<Vehicule>> GetVehiclesByTypeAsync(int typeId);
    }
}
