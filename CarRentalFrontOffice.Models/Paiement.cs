using System;
using System.ComponentModel.DataAnnotations;

namespace CarRentalFrontOffice.Models
{
    public class Paiement
    {
        public int PaiementId { get; set; }
        
        public int LocationId { get; set; }
        public Location? Location { get; set; }
        
        public decimal Montant { get; set; }
        
        [Required]
        public DateTime DatePaiement { get; set; }
        
        [Required]
        [StringLength(50)]
        public string MethodePaiement { get; set; } = string.Empty;
        
        [Required]
        [StringLength(50)]
        public string Statut { get; set; } = string.Empty;
        
        [StringLength(100)]
        public string? Reference { get; set; }
    }
}