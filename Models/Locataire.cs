using System.ComponentModel.DataAnnotations;

namespace GestionAgenceImmobiliere.Models
{
    public class Locataire
    {
        public int Id { get; set; }
        public string Nom {get; set;} = "";        
        public string Prenom {get; set;} = "";        
        public string CIN {get; set;} = "";        
        public float Telephone {get; set;} = 0.00f;
        public float Email {get; set;} = 0.00f;
        public float Profession {get; set;} = 0.00f;
        public ICollection<Contrat> Contrats {get; set;} = new List<Contrat>();
    }
}
