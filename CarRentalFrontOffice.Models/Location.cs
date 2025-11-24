using System;
using System.ComponentModel.DataAnnotations;

namespace CarRentalFrontOffice.Models
{
    public class Location
    {
        public int LocationId { get; set; }
        
        public int ClientId { get; set; }
        public Client Client { get; set; }
        
        public int VehiculeId { get; set; }
        public Vehicule Vehicule { get; set; }
        
        [Required]
        public DateTime DateDebut { get; set; }
        
        [Required]
        public DateTime DateFin { get; set; }
        
        public decimal MontantTotal { get; set; }
        
        [Required]
        [StringLength(50)]
        public string Statut { get; set; } // En attente, Confirmée, Annulée, Terminée
        
        public DateTime DateDemande { get; set; }
        
        public string QRCode { get; set; }
        
        public string NumeroReservation { get; set; }
        
        // Navigation
        public Paiement Paiement { get; set; }
    }
}
