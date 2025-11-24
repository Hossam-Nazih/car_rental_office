using System.Collections.Generic;
using System.Threading.Tasks;
using CarRentalFrontOffice.Models;

namespace CarRentalFrontOffice.Data.Repositories
{
    public interface ILocationRepository : IRepository<Location>
    {
        Task<IEnumerable<Location>> GetClientLocationsAsync(int clientId);
        Task<Location?> GetLocationWithDetailsAsync(int locationId);
    }
}