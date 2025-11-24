using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CarRentalFrontOffice.Models
{
    public class TypeVehicule
    {
        public int TypeVehiculeId { get; set; }
        
        [Required]
        [StringLength(50)]
        public string Nom { get; set; } = string.Empty;
        
        [StringLength(200)]
        public string? Description { get; set; }
        
        // Navigation
        public ICollection<Vehicule>? Vehicules { get; set; }
    }
}