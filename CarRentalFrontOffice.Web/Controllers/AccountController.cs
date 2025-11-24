using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using CarRentalFrontOffice.Data.Repositories;
using CarRentalFrontOffice.Models;

namespace CarRentalFrontOffice.Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly IClientRepository _clientRepository;
        private readonly ILogger<AccountController> _logger;

        public AccountController(IClientRepository clientRepository, ILogger<AccountController> logger)
        {
            _clientRepository = clientRepository;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string email, string password)
        {
            try
            {
                var client = await _clientRepository.AuthenticateAsync(email, password);
                
                if (client == null)
                {
                    TempData["Error"] = "Email ou mot de passe incorrect.";
                    return View();
                }

                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, client.ClientId.ToString()),
                    new Claim(ClaimTypes.Email, client.Email),
                    new Claim(ClaimTypes.Name, $"{client.Prenom} {client.Nom}")
                };

                var claimsIdentity = new ClaimsIdentity(claims, "ClientAuth");
                var authProperties = new AuthenticationProperties
                {
                    IsPersistent = true,
                    ExpiresUtc = DateTimeOffset.UtcNow.AddHours(2)
                };

                await HttpContext.SignInAsync("ClientAuth", 
                    new ClaimsPrincipal(claimsIdentity), authProperties);

                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during login");
                TempData["Error"] = "Une erreur s'est produite lors de la connexion.";
                return View();
            }
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(Client client)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return View(client);
                }

                // Vérifier si l'email existe déjà
                var existingClient = await _clientRepository.GetByEmailAsync(client.Email);
                if (existingClient != null)
                {
                    TempData["Error"] = "Cet email est déjà utilisé.";
                    return View(client);
                }

                client.DateInscription = DateTime.Now;
                client.IsActive = true;

                await _clientRepository.AddAsync(client);

                TempData["Success"] = "Inscription réussie! Vous pouvez maintenant vous connecter.";
                return RedirectToAction("Login");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during registration");
                TempData["Error"] = "Une erreur s'est produite lors de l'inscription.";
                return View(client);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync("ClientAuth");
            return RedirectToAction("Index", "Home");
        }

        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}