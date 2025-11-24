using System;
using System.ComponentModel.DataAnnotations;

namespace CarRentalFrontOffice.Models
{
    public class Vehicule
    {
        public int VehiculeId { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Marque { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Modele { get; set; }
        
        [Required]
        [StringLength(50)]
        public string Immatriculation { get; set; }
        
        public int Annee { get; set; }
        
        [Required]
        [StringLength(50)]
        public string Couleur { get; set; }
        
        public int NombrePlaces { get; set; }
        
        public int TypeVehiculeId { get; set; }
        public TypeVehicule TypeVehicule { get; set; }
        
        public decimal TarifJournalier { get; set; }
        
        public bool EstDisponible { get; set; }
        
        public string ImageUrl { get; set; }
        
        public DateTime DateAjout { get; set; }
        
        // Navigation
        public ICollection<Location> Locations { get; set; }
    }
}