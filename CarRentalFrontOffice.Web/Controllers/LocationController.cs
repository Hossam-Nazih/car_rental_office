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
                return NotFound();
            }
            
            ViewBag.Vehicule = vehicule;
            return View();
        }
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int vehiculeId, DateTime dateDebut, DateTime dateFin)
        {
            try
            {
                var clientId = GetCurrentClientId();
                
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
                    await _emailService.SendReservationConfirmationAsync(
                        client.Email,
                        $"{client.Prenom} {client.Nom}",
                        location.NumeroReservation ?? "N/A"
                    );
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
        
        public async Task<IActionResult> Details(int id)
        {
            var location = await _locationService.GetLocationDetailsAsync(id);
            
            if (location == null)
            {
                return NotFound();
            }
            
            // Vérifier que c'est bien le client de cette location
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
        public async Task<IActionResult> CheckAvailability(int vehiculeId, DateTime dateDebut, DateTime dateFin)
        {
            var isAvailable = await _locationService.IsVehicleAvailableAsync(vehiculeId, dateDebut, dateFin);
            var cost = isAvailable ? await _locationService.CalculateTotalCostAsync(vehiculeId, dateDebut, dateFin) : 0;
            
            return Json(new { available = isAvailable, cost });
        }
    }
}