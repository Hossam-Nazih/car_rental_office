using Microsoft.AspNetCore.Mvc;
using CarRentalFrontOffice.Services;

namespace CarRentalFrontOffice.Web.Controllers
{
    public class ReservationController : Controller
    {
        private readonly ILocationService _locationService;

        public ReservationController(ILocationService locationService)
        {
            _locationService = locationService;
        }

        [HttpGet]
        public async Task<IActionResult> Verify(string code)
        {
            if (string.IsNullOrEmpty(code))
            {
                ViewBag.Error = "Code de réservation manquant";
                return View();
            }

            var location = await _locationService.GetLocationByReservationNumberAsync(code);

            if (location == null)
            {
                ViewBag.Error = "Réservation introuvable";
                return View();
            }

            return View(location);
        }
    }
}