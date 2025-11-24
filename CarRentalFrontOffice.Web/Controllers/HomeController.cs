using Microsoft.AspNetCore.Mvc;
using CarRentalFrontOffice.Data.Repositories;

namespace CarRentalFrontOffice.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly IVehiculeRepository _vehiculeRepository;
        
        public HomeController(IVehiculeRepository vehiculeRepository)
        {
            _vehiculeRepository = vehiculeRepository;
        }
        
        public async Task<IActionResult> Index()
        {
            var vehicules = await _vehiculeRepository.GetAvailableVehiclesAsync();
            return View(vehicules);
        }
        
        public IActionResult About()
        {
            return View();
        }
        
        public IActionResult Contact()
        {
            return View();
        }
        
        public IActionResult Privacy()
        {
            return View();
        }
    }
}