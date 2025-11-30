using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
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

        private int GetCurrentClientId()
        {
            var clientIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (clientIdClaim == null) return 0;
            return int.Parse(clientIdClaim);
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

        // ============ NEW CRUD METHODS ============

        [Authorize(AuthenticationSchemes = "ClientAuth")]
        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            var clientId = GetCurrentClientId();
            var client = await _clientRepository.GetByIdAsync(clientId);
            
            if (client == null)
            {
                return NotFound();
            }

            return View(client);
        }

        [Authorize(AuthenticationSchemes = "ClientAuth")]
        [HttpGet]
        public async Task<IActionResult> Edit()
        {
            var clientId = GetCurrentClientId();
            var client = await _clientRepository.GetByIdAsync(clientId);
            
            if (client == null)
            {
                return NotFound();
            }

            return View(client);
        }

        [Authorize(AuthenticationSchemes = "ClientAuth")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Client client)
        {
            try
            {
                var currentClientId = GetCurrentClientId();
                
                if (client.ClientId != currentClientId)
                {
                    return Forbid();
                }

                if (!ModelState.IsValid)
                {
                    return View(client);
                }

                // Check if email is taken by another user
                var existingClient = await _clientRepository.GetByEmailAsync(client.Email);
                if (existingClient != null && existingClient.ClientId != currentClientId)
                {
                    TempData["Error"] = "Cet email est déjà utilisé par un autre compte.";
                    return View(client);
                }

                await _clientRepository.UpdateAsync(client);

                TempData["Success"] = "Profil mis à jour avec succès!";
                return RedirectToAction("Profile");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating profile");
                TempData["Error"] = "Une erreur s'est produite lors de la mise à jour.";
                return View(client);
            }
        }

        [Authorize(AuthenticationSchemes = "ClientAuth")]
        [HttpGet]
        public async Task<IActionResult> ChangePassword()
        {
            var clientId = GetCurrentClientId();
            var client = await _clientRepository.GetByIdAsync(clientId);
            
            if (client == null)
            {
                return NotFound();
            }

            return View();
        }

        [Authorize(AuthenticationSchemes = "ClientAuth")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(string currentPassword, string newPassword, string confirmPassword)
        {
            try
            {
                if (newPassword != confirmPassword)
                {
                    TempData["Error"] = "Les mots de passe ne correspondent pas.";
                    return View();
                }

                var clientId = GetCurrentClientId();
                var client = await _clientRepository.GetByIdAsync(clientId);

                if (client == null)
                {
                    return NotFound();
                }

                // Verify current password
                if (client.MotDePasse != currentPassword)
                {
                    TempData["Error"] = "Mot de passe actuel incorrect.";
                    return View();
                }

                // Update password
                client.MotDePasse = newPassword;
                await _clientRepository.UpdateAsync(client);

                TempData["Success"] = "Mot de passe modifié avec succès!";
                return RedirectToAction("Profile");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error changing password");
                TempData["Error"] = "Une erreur s'est produite.";
                return View();
            }
        }

        [Authorize(AuthenticationSchemes = "ClientAuth")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete()
        {
            try
            {
                var clientId = GetCurrentClientId();
                await _clientRepository.DeleteAsync(clientId);
                await HttpContext.SignOutAsync("ClientAuth");
                
                TempData["Success"] = "Votre compte a été supprimé.";
                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting account");
                TempData["Error"] = "Impossible de supprimer le compte. Veuillez annuler vos réservations d'abord.";
                return RedirectToAction("Profile");
            }
        }
    }
}