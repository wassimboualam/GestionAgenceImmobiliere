using System.ComponentModel.DataAnnotations;

namespace GestionAgenceImmobiliere.Models
{
    public class Contrat
    {
        public int Id { get; set; }
        public DateOnly DateDebut {get; set;}
        public DateOnly DateFin {get; set;}
        public float LoyerApplique {get; set;}

        // Foreign keys
        public required int BienId {get; set;}
        public required Bien? Bien {get; set;}
        public required int LocataireId {get; set;}
        public required Locataire? Locataire {get; set;}

        // Navigation
        public ICollection<Paiement> Paiements {get; set;} = new List<Paiement>();

    }
}
