using System.ComponentModel.DataAnnotations;

namespace GestionAgenceImmobiliere.Models
{
    public class Studio : Bien
    {
        public int Etage {get; set;}
        public bool HasKitchenette {get; set;}
        public bool BathroomIsPrivate {get; set;}


    }
}
