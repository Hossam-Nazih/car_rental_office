using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using CarRentalFrontOffice.Services;
using CarRentalFrontOffice.Data.Repositories;

namespace CarRentalFrontOffice.Web.Controllers
{
    [Authorize(AuthenticationSchemes = "ClientAuth")]
    public class LocationController : Controller
    {
        private readonly ILocationService _locationService;
        private readonly ILocationRepository _locationRepository;
        private readonly IVehiculeRepository _vehiculeRepository;
        private readonly IClientRepository _clientRepository;
        private readonly IEmailService _emailService;
        private readonly IPdfService _pdfService;
        
        public LocationController(
            ILocationService locationService,
            ILocationRepository locationRepository,
            IVehiculeRepository vehiculeRepository,
            IClientRepository clientRepository,
            IEmailService emailService,
            IPdfService pdfService)
        {
            _locationService = locationService;
            _locationRepository = locationRepository;
            _vehiculeRepository = vehiculeRepository;
            _clientRepository = clientRepository;
            _emailService = emailService;
            _pdfService = pdfService;
        }
        
        private int GetCurrentClientId()
        {
            var clientIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (clientIdClaim == null) return 0;
            return int.Parse(clientIdClaim);
        }
        
        public async Task<IActionResult> Index()
        {
            var clientId = GetCurrentClientId();
            var locations = await _locationService.GetClientLocationsAsync(clientId);
            return View(locations);
        }
        
        [HttpGet]
        public async Task<IActionResult> Create(int vehiculeId)
        {
            var vehicule = await _vehiculeRepository.GetByIdAsync(vehiculeId);
            
            if (vehicule == null)
            {
                TempData["Error"] = "Véhicule introuvable.";
                return RedirectToAction("Index", "Vehicule");
            }
            
            if (!vehicule.EstDisponible)
            {
                TempData["Error"] = "Ce véhicule n'est pas disponible.";
                return RedirectToAction("Details", "Vehicule", new { id = vehiculeId });
            }
            
            return View(vehicule);
        }
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int vehiculeId, DateTime dateDebut, DateTime dateFin)
        {
            try
            {
                var clientId = GetCurrentClientId();
                
                // Validate dates
                if (dateDebut < DateTime.Today)
                {
                    TempData["Error"] = "La date de début ne peut pas être dans le passé.";
                    return RedirectToAction("Create", new { vehiculeId });
                }
                
                if (dateFin <= dateDebut)
                {
                    TempData["Error"] = "La date de fin doit être postérieure à la date de début.";
                    return RedirectToAction("Create", new { vehiculeId });
                }
                
                // Vérifier la disponibilité
                var isAvailable = await _locationService.IsVehicleAvailableAsync(vehiculeId, dateDebut, dateFin);
                if (!isAvailable)
                {
                    TempData["Error"] = "Le véhicule n'est pas disponible pour ces dates.";
                    return RedirectToAction("Create", new { vehiculeId });
                }
                
                // Créer la location
                var location = await _locationService.CreateLocationAsync(clientId, vehiculeId, dateDebut, dateFin);
                
                // Envoyer l'email de confirmation
                var client = await _clientRepository.GetByIdAsync(clientId);
                if (client != null)
                {
                    try
                    {
                        await _emailService.SendReservationConfirmationAsync(
                            client.Email,
                            $"{client.Prenom} {client.Nom}",
                            location.NumeroReservation ?? "N/A"
                        );
                    }
                    catch
                    {
                        // Email failure shouldn't block reservation
                    }
                }
                
                TempData["Success"] = "Votre demande de location a été enregistrée avec succès!";
                return RedirectToAction("Details", new { id = location.LocationId });
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Erreur: {ex.Message}";
                return RedirectToAction("Create", new { vehiculeId });
            }
        }
        [HttpGet]
public async Task<IActionResult> Edit(int id)
{
    var location = await _locationService.GetLocationDetailsAsync(id);
    
    if (location == null)
    {
        return NotFound();
    }
    
    var clientId = GetCurrentClientId();
    if (location.ClientId != clientId)
    {
        return Forbid();
    }
    
    // Check if can be modified
    if (!await _locationService.CanModifyLocationAsync(id))
    {
        TempData["Error"] = "Cette réservation ne peut plus être modifiée.";
        return RedirectToAction("Details", new { id });
    }
    
    ViewBag.Location = location;
    return View(location);
}

[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Edit(int id, DateTime dateDebut, DateTime dateFin)
{
    try
    {
        var location = await _locationService.GetLocationDetailsAsync(id);
        
        if (location == null)
        {
            return NotFound();
        }
        
        var clientId = GetCurrentClientId();
        if (location.ClientId != clientId)
        {
            return Forbid();
        }
        
        // Validate dates
        if (dateDebut < DateTime.Today)
        {
            TempData["Error"] = "La date de début ne peut pas être dans le passé.";
            return RedirectToAction("Edit", new { id });
        }
        
        if (dateFin <= dateDebut)
        {
            TempData["Error"] = "La date de fin doit être postérieure à la date de début.";
            return RedirectToAction("Edit", new { id });
        }
        
        // Update the location
        await _locationService.UpdateLocationAsync(id, dateDebut, dateFin);
        
        TempData["Success"] = "Réservation mise à jour avec succès!";
        return RedirectToAction("Details", new { id });
    }
    catch (Exception ex)
    {
        TempData["Error"] = $"Erreur: {ex.Message}";
        return RedirectToAction("Edit", new { id });
    }
}

[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Cancel(int id)
{
    try
    {
        var location = await _locationService.GetLocationDetailsAsync(id);
        
        if (location == null)
        {
            return NotFound();
        }
        
        var clientId = GetCurrentClientId();
        if (location.ClientId != clientId)
        {
            return Forbid();
        }
        
        await _locationService.CancelLocationAsync(id);
        
        TempData["Success"] = "Réservation annulée avec succès.";
        return RedirectToAction("Index");
    }
    catch (Exception ex)
    {
        TempData["Error"] = $"Erreur: {ex.Message}";
        return RedirectToAction("Details", new { id });
    }
}
        
        public async Task<IActionResult> Details(int id)
        {
            var location = await _locationService.GetLocationDetailsAsync(id);
            
            if (location == null)
            {
                return NotFound();
            }
            
            var clientId = GetCurrentClientId();
            if (location.ClientId != clientId)
            {
                return Forbid();
            }
            
            return View(location);
        }
        
        public async Task<IActionResult> DownloadPdf(int id)
        {
            var location = await _locationService.GetLocationDetailsAsync(id);
            
            if (location == null)
            {
                return NotFound();
            }
            
            var clientId = GetCurrentClientId();
            if (location.ClientId != clientId)
            {
                return Forbid();
            }
            
            var pdfBytes = await _pdfService.GenerateReservationPdfAsync(location);
            
            return File(pdfBytes, "application/pdf", $"Reservation_{location.NumeroReservation}.pdf");
        }
        
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> CheckAvailability(int vehiculeId, string dateDebut, string dateFin)
        {
            try
            {
                if (!DateTime.TryParse(dateDebut, out DateTime dateDebutParsed))
                {
                    return Json(new { available = false, error = "Date de début invalide" });
                }
                
                if (!DateTime.TryParse(dateFin, out DateTime dateFinParsed))
                {
                    return Json(new { available = false, error = "Date de fin invalide" });
                }
                
                var isAvailable = await _locationService.IsVehicleAvailableAsync(vehiculeId, dateDebutParsed, dateFinParsed);
                var cost = isAvailable ? await _locationService.CalculateTotalCostAsync(vehiculeId, dateDebutParsed, dateFinParsed) : 0;
                
                return Json(new { available = isAvailable, cost });
            }
            catch (Exception ex)
            {
                return Json(new { available = false, error = ex.Message });
            }
        }
    }
}