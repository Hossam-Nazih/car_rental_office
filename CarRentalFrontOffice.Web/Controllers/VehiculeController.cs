using Microsoft.AspNetCore.Mvc;
using CarRentalFrontOffice.Data.Repositories;

namespace CarRentalFrontOffice.Web.Controllers
{
    public class VehiculeController : Controller
    {
        private readonly IVehiculeRepository _vehiculeRepository;
        
        public VehiculeController(IVehiculeRepository vehiculeRepository)
        {
            _vehiculeRepository = vehiculeRepository;
        }
        
        public async Task<IActionResult> Index(int? typeId, string marque, decimal? prixMax)
        {
            var vehicules = await _vehiculeRepository.GetAvailableVehiclesAsync();
            
            // Filtrage
            if (typeId.HasValue)
            {
                vehicules = vehicules.Where(v => v.TypeVehiculeId == typeId.Value);
            }
            
            if (!string.IsNullOrEmpty(marque))
            {
                vehicules = vehicules.Where(v => v.Marque.Contains(marque, StringComparison.OrdinalIgnoreCase));
            }
            
            if (prixMax.HasValue)
            {
                vehicules = vehicules.Where(v => v.TarifJournalier <= prixMax.Value);
            }
            
            return View(vehicules.ToList());
        }
        
        public async Task<IActionResult> Details(int id)
        {
            var vehicule = await _vehiculeRepository.GetByIdAsync(id);
            
            if (vehicule == null)
            {
                return NotFound();
            }
            
            return View(vehicule);
        }
    }
}
