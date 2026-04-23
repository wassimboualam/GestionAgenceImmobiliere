using System.ComponentModel.DataAnnotations;

namespace GestionAgenceImmobiliere.Models
{
    public class ContactDto
    {
        [Required(ErrorMessage = "First Name is required")]
        public string FirstName {get; set;} = "";
        
        [Required(ErrorMessage = "Last Name is required")]
        public string LastName {get; set;} = "";
        
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress]
        public string Email {get; set;} = "";
        
        [Required(ErrorMessage = "Message is required")]
        public string Message {get; set;} = "";
        
    }
}
