using System.ComponentModel.DataAnnotations;

namespace GestionAgenceImmobiliere.Models
{
    public class Paiement
    {
        public int Id { get; set; }
        public DateOnly DatePaiement {get; set;}
        public string Mois {get; set;} = "";
        public int Montant {get; set;}
        
        // Foreign keys
        public required int ContratId {get; set;}
        public required Contrat? Contrat {get; set;}
    }
}
