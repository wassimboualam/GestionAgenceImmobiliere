using System.ComponentModel.DataAnnotations;

namespace GestionAgenceImmobiliere.Models
{
    public class Villa : Bien
    {
        public int Chambres {get; set;} = 0;
        public int Salons {get; set;} = 0;
        public int Bathrooms {get; set;} = 0;
        public int Etages {get; set;} = 0;
        public bool HasJardin {get; set;}
        public bool HasPiscine {get; set;}
        public bool HasGarage {get; set;}


    }
}
