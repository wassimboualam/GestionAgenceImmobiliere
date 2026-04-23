using System.ComponentModel.DataAnnotations;

namespace GestionAgenceImmobiliere.Models
{
    public class Bien
    {
        public int Id { get; set; }
        public string Description {get; set;} = "";        
        public string Adresse {get; set;} = "";        
        public string Ville {get; set;} = "";        
        public float Surface {get; set;} = 0.00f;
        public float Loyer {get; set;} = 0.00f;
        public float Charges {get; set;} = 0.00f;
        public bool IsDisponible {get; set;}
        public string Type {get; set;} = "";
        public ICollection<Contrat> Contrats {get; set;} = new List<Contrat>();
    }
}
