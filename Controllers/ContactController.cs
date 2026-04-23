using GestionAgenceImmobiliere.Models;
using Microsoft.AspNetCore.Mvc;

namespace GestionAgenceImmobiliere.Controllers
{
    public class ContactController : Controller
    {
        public IActionResult Index()
        {
            ViewData["Email"] = "email@test.com";
            ViewBag.Address = "Street, City, Country";
            return View();
        }

        [HttpPost]
        public IActionResult Index(ContactDto model)
        {
            ViewData["Email"] = "email@test.com";
            ViewBag.Address = "Street, City, Country";

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Store model in db
            /*
            db api code
             */

            ViewData["Message"] = "Your message has been recieved successfully";
            
            ModelState.Clear();

            return View();
        }

    }
}
