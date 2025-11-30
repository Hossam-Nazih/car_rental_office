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
        private readonly IQRCodeService _qrCodeService;
        
        public LocationService(
            ILocationRepository locationRepository,
            IVehiculeRepository vehiculeRepository,
            IEmailService emailService,
            IQRCodeService qrCodeService)
        {
            _locationRepository = locationRepository;
            _vehiculeRepository = vehiculeRepository;
            _emailService = emailService;
            _qrCodeService = qrCodeService;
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
    
    // ✅ REPLACE WITH YOUR ACTUAL IP ADDRESS
    var qrContent = $"http://192.168.1.10:5235/Reservation/Verify?code={numeroReservation}";
    // Change 192.168.1.10 to YOUR computer's IP address!
    
    var qrCodeBase64 = await _qrCodeService.GenerateQRCodeAsync(qrContent);
    
    var location = new Location
    {
        ClientId = clientId,
        VehiculeId = vehiculeId,
        DateDebut = dateDebut,
        DateFin = dateFin,
        MontantTotal = montantTotal,
        Statut = "En attente",
        DateDemande = DateTime.Now,
        NumeroReservation = numeroReservation,
        QRCode = qrCodeBase64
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
        
        public async Task<Location?> GetLocationByReservationNumberAsync(string numeroReservation)
{
    var locations = await _locationRepository.FindAsync(l => l.NumeroReservation == numeroReservation);
    return locations.FirstOrDefault();
}
public async Task<Location> UpdateLocationAsync(int locationId, DateTime dateDebut, DateTime dateFin)
{
    var location = await _locationRepository.GetByIdAsync(locationId);
    
    if (location == null)
    {
        throw new ArgumentException("Location introuvable.");
    }
    
    // Only allow updating if status is "En attente"
    if (location.Statut != "En attente")
    {
        throw new InvalidOperationException("Seules les réservations en attente peuvent être modifiées.");
    }
    
    // Check if new dates are valid
    if (dateFin <= dateDebut)
    {
        throw new ArgumentException("La date de fin doit être postérieure à la date de début.");
    }
    
    // Check availability for new dates (excluding current reservation)
    var vehicule = await _vehiculeRepository.GetByIdAsync(location.VehiculeId);
    if (vehicule == null || !vehicule.EstDisponible)
    {
        throw new InvalidOperationException("Le véhicule n'est plus disponible.");
    }
    
    var conflictingLocations = await _locationRepository.FindAsync(l => 
        l.VehiculeId == location.VehiculeId && 
        l.LocationId != locationId && // Exclude current reservation
        l.Statut != "Annulée" &&
        ((dateDebut >= l.DateDebut && dateDebut < l.DateFin) ||
         (dateFin > l.DateDebut && dateFin <= l.DateFin) ||
         (dateDebut <= l.DateDebut && dateFin >= l.DateFin))
    );
    
    if (conflictingLocations.Any())
    {
        throw new InvalidOperationException("Le véhicule n'est pas disponible pour ces nouvelles dates.");
    }
    
    // Update dates and recalculate cost
    location.DateDebut = dateDebut;
    location.DateFin = dateFin;
    location.MontantTotal = await CalculateTotalCostAsync(location.VehiculeId, dateDebut, dateFin);
    
    await _locationRepository.UpdateAsync(location);
    
    return location;
}

public async Task<bool> CancelLocationAsync(int locationId)
{
    var location = await _locationRepository.GetByIdAsync(locationId);
    
    if (location == null)
    {
        return false;
    }
    
    // Only allow canceling if status is "En attente" or "Confirmée"
    if (location.Statut == "Annulée" || location.Statut == "Terminée")
    {
        throw new InvalidOperationException($"Impossible d'annuler une réservation {location.Statut.ToLower()}.");
    }
    
    location.Statut = "Annulée";
    await _locationRepository.UpdateAsync(location);
    
    return true;
}

public async Task<bool> CanModifyLocationAsync(int locationId)
{
    var location = await _locationRepository.GetByIdAsync(locationId);
    
    if (location == null)
    {
        return false;
    }
    
    // Can only modify if status is "En attente" and start date is in the future
    return location.Statut == "En attente" && location.DateDebut > DateTime.Now;
    }
    }
    }