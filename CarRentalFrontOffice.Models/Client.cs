using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CarRentalFrontOffice.Models
{
    public class Client
    {
        public int ClientId { get; set; }
        
        [Required(ErrorMessage = "Le nom est obligatoire")]
        [StringLength(100)]
        public string Nom { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Le prénom est obligatoire")]
        [StringLength(100)]
        public string Prenom { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "L'email est obligatoire")]
        [EmailAddress(ErrorMessage = "Format d'email invalide")]
        public string Email { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Le téléphone est obligatoire")]
        [Phone(ErrorMessage = "Format de téléphone invalide")]
        public string Telephone { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "L'adresse est obligatoire")]
        [StringLength(200)]
        public string Adresse { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Le numéro de permis est obligatoire")]
        [StringLength(50)]
        public string NumeroPermis { get; set; } = string.Empty;
        
        public DateTime DateInscription { get; set; }
        
        [Required]
        public string MotDePasse { get; set; } = string.Empty;
        
        public bool IsActive { get; set; }
        
        // Navigation
        public ICollection<Location>? Locations { get; set; }
    }
}