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
        Task<Location?> GetLocationDetailsAsync(int locationId);
        Task<Location?> GetLocationByReservationNumberAsync(string numeroReservation);
        Task<decimal> CalculateTotalCostAsync(int vehiculeId, DateTime dateDebut, DateTime dateFin);
        Task<bool> IsVehicleAvailableAsync(int vehiculeId, DateTime dateDebut, DateTime dateFin);
        
        // NEW METHODS
        Task<Location> UpdateLocationAsync(int locationId, DateTime dateDebut, DateTime dateFin);
        Task<bool> CancelLocationAsync(int locationId);
        Task<bool> CanModifyLocationAsync(int locationId);
    }
}