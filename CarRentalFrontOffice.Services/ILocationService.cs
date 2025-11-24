using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CarRentalFrontOffice.Models;

namespace CarRentalFrontOffice.Services
{
    public interface ILocationService
    {
        Task<Location> CreateLocationAsync(int clientId, int vehiculeId, DateTime dateDebut, DateTime dateFin);
        Task<IEnumerable<Location>> GetClientLocationsAsync(int clientId);
        Task<Location> GetLocationDetailsAsync(int locationId);
        Task<decimal> CalculateTotalCostAsync(int vehiculeId, DateTime dateDebut, DateTime dateFin);
        Task<bool> IsVehicleAvailableAsync(int vehiculeId, DateTime dateDebut, DateTime dateFin);
    }
}
