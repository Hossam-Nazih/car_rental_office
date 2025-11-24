using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CarRentalFrontOffice.Models;
using CarRentalFrontOffice.Data.Repositories;

namespace CarRentalFrontOffice.Services
{
    public class LocationService : ILocationService
    {
        private readonly ILocationRepository _locationRepository;
        private readonly IVehiculeRepository _vehiculeRepository;
        private readonly IEmailService _emailService;
        
        public LocationService(
            ILocationRepository locationRepository,
            IVehiculeRepository vehiculeRepository,
            IEmailService emailService)
        {
            _locationRepository = locationRepository;
            _vehiculeRepository = vehiculeRepository;
            _emailService = emailService;
        }
        
        public async Task<Location> CreateLocationAsync(int clientId, int vehiculeId, DateTime dateDebut, DateTime dateFin)
        {
            // Vérifier la disponibilité
            if (!await IsVehicleAvailableAsync(vehiculeId, dateDebut, dateFin))
            {
                throw new InvalidOperationException("Le véhicule n'est pas disponible pour ces dates.");
            }
            
            // Calculer le montant total
            var montantTotal = await CalculateTotalCostAsync(vehiculeId, dateDebut, dateFin);
            
            // Générer un numéro de réservation unique
            var numeroReservation = $"RES-{DateTime.Now:yyyyMMddHHmmss}-{vehiculeId}";
            
            var location = new Location
            {
                ClientId = clientId,
                VehiculeId = vehiculeId,
                DateDebut = dateDebut,
                DateFin = dateFin,
                MontantTotal = montantTotal,
                Statut = "En attente",
                DateDemande = DateTime.Now,
                NumeroReservation = numeroReservation
            };
            
            return await _locationRepository.AddAsync(location);
        }
        
        public async Task<IEnumerable<Location>> GetClientLocationsAsync(int clientId)
        {
            return await _locationRepository.GetClientLocationsAsync(clientId);
        }
        
        public async Task<Location?> GetLocationDetailsAsync(int locationId)
        {
            return await _locationRepository.GetLocationWithDetailsAsync(locationId);
        }
        
        public async Task<decimal> CalculateTotalCostAsync(int vehiculeId, DateTime dateDebut, DateTime dateFin)
        {
            var vehicule = await _vehiculeRepository.GetByIdAsync(vehiculeId);
            if (vehicule == null)
            {
                throw new ArgumentException("Véhicule non trouvé.");
            }
            
            var nombreJours = (dateFin - dateDebut).Days;
            if (nombreJours <= 0)
            {
                throw new ArgumentException("La date de fin doit être postérieure à la date de début.");
            }
            
            return vehicule.TarifJournalier * nombreJours;
        }
        
        public async Task<bool> IsVehicleAvailableAsync(int vehiculeId, DateTime dateDebut, DateTime dateFin)
        {
            var vehicule = await _vehiculeRepository.GetByIdAsync(vehiculeId);
            if (vehicule == null || !vehicule.EstDisponible)
            {
                return false;
            }
            
            // Vérifier les locations existantes
            var locations = await _locationRepository.FindAsync(l => 
                l.VehiculeId == vehiculeId && 
                l.Statut != "Annulée" &&
                ((dateDebut >= l.DateDebut && dateDebut < l.DateFin) ||
                 (dateFin > l.DateDebut && dateFin <= l.DateFin) ||
                 (dateDebut <= l.DateDebut && dateFin >= l.DateFin))
            );
            
            return !locations.Any();
        }
    }
}