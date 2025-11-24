using System;
using System.IO;
using System.Threading.Tasks;
using iTextSharp.text;
using iTextSharp.text.pdf;
using CarRentalFrontOffice.Models;

namespace CarRentalFrontOffice.Services
{
    // Interface
    public interface IPdfService
    {
        Task<byte[]> GenerateReservationPdfAsync(Location location);
    }
    
    // Implémentation
    public class PdfService : IPdfService
    {
        public async Task<byte[]> GenerateReservationPdfAsync(Location location)
        {
            return await Task.Run(() =>
            {
                using var memoryStream = new MemoryStream();
                var document = new Document(PageSize.A4, 50, 50, 25, 25);
                var writer = PdfWriter.GetInstance(document, memoryStream);
                
                document.Open();
                
                // Titre
                var titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 18);
                var title = new Paragraph("BON DE RÉSERVATION", titleFont)
                {
                    Alignment = Element.ALIGN_CENTER,
                    SpacingAfter = 20
                };
                document.Add(title);
                
                // Informations de réservation
                var normalFont = FontFactory.GetFont(FontFactory.HELVETICA, 12);
                var boldFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12);
                
                document.Add(new Paragraph($"Numéro de réservation: {location.NumeroReservation}", boldFont));
                document.Add(new Paragraph($"Date de demande: {location.DateDemande:dd/MM/yyyy}", normalFont));
                document.Add(new Paragraph($"Statut: {location.Statut}", normalFont));
                document.Add(new Paragraph(" ")); // Ligne vide
                
                // Informations client
                if (location.Client != null)
                {
                    document.Add(new Paragraph("INFORMATIONS CLIENT", boldFont));
                    document.Add(new Paragraph($"Nom: {location.Client.Nom} {location.Client.Prenom}", normalFont));
                    document.Add(new Paragraph($"Email: {location.Client.Email}", normalFont));
                    document.Add(new Paragraph($"Téléphone: {location.Client.Telephone}", normalFont));
                    document.Add(new Paragraph(" ")); // Ligne vide
                }
                
                // Informations véhicule
                if (location.Vehicule != null)
                {
                    document.Add(new Paragraph("INFORMATIONS VÉHICULE", boldFont));
                    document.Add(new Paragraph($"Véhicule: {location.Vehicule.Marque} {location.Vehicule.Modele}", normalFont));
                    document.Add(new Paragraph($"Immatriculation: {location.Vehicule.Immatriculation}", normalFont));
                    if (location.Vehicule.TypeVehicule != null)
                    {
                        document.Add(new Paragraph($"Type: {location.Vehicule.TypeVehicule.Nom}", normalFont));
                    }
                    document.Add(new Paragraph(" ")); // Ligne vide
                }
                
                // Détails de location
                document.Add(new Paragraph("DÉTAILS DE LA LOCATION", boldFont));
                document.Add(new Paragraph($"Date de début: {location.DateDebut:dd/MM/yyyy}", normalFont));
                document.Add(new Paragraph($"Date de fin: {location.DateFin:dd/MM/yyyy}", normalFont));
                document.Add(new Paragraph($"Durée: {(location.DateFin - location.DateDebut).Days} jours", normalFont));
                document.Add(new Paragraph(" ")); // Ligne vide
                
                // Montant total
                var montantParagraph = new Paragraph($"MONTANT TOTAL: {location.MontantTotal:C}", boldFont)
                {
                    SpacingBefore = 10,
                    SpacingAfter = 10
                };
                document.Add(montantParagraph);
                
                document.Close();
                
                return memoryStream.ToArray();
            });
        }
    }
}