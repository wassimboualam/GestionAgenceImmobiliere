using System.ComponentModel.DataAnnotations;

namespace GestionAgenceImmobiliere.Models
{
    public class Appartement : Bien
    {
        public int Etage {get; set;}
        public int Chambres {get; set;} = 0;
        public int Salons {get; set;} = 0;
        public int Bathrooms {get; set;} = 0;
        public bool HasAscenseur {get; set;}
        public bool HasBalcon {get; set;}
        public bool HasParking {get; set;}


    }
}
