using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using GestionAgenceImmobiliere.Models;
using GestionAgenceImmobiliere.Data;
using Newtonsoft.Json;

namespace GestionAgenceImmobiliere.Controllers
{
    public class BienController : Controller
    {
        private readonly AppDbContext _context;

        public BienController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Biens
        public async Task<IActionResult> Index()
        {
            Console.WriteLine($"BienController.Index");
            return View(await _context.Biens.ToListAsync());
        }

        // GET: Biens/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var bien = await _context.Biens
                .Include(b => b.Contrats)
                .ThenInclude(c => c.Locataire)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (bien == null)
            {
                return NotFound();
            }

            return View(bien);
        }

        // GET: Biens/Create
        public IActionResult Create()
        {
            ViewBag.Types = new SelectList(new[] { "Appartement", "Studio", "Villa" });
            return View();
        }

        // POST: Biens/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Description,Adresse,Ville,Surface,Loyer,Charges,IsDisponible,Type")] Bien bien)
        {
            Bien newBien = bien.Type switch
            {
                "Appartement" => new Appartement(),
                "Studio" => new Studio(),
                "Villa" => new Villa(),
                _ => null
            };
            if (newBien == null) return BadRequest("Type invalide");

            newBien.Description = bien.Description;
            newBien.Adresse = bien.Adresse;
            newBien.Ville = bien.Ville;
            newBien.Surface = bien.Surface;
            newBien.Loyer = bien.Loyer;
            newBien.Charges = bien.Charges;
            newBien.IsDisponible = bien.IsDisponible;
            newBien.Type = bien.Type;

            _context.Add(newBien);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));

            /*  if (ModelState.IsValid)
               {
                   _context.Add(bien);
                   await _context.SaveChangesAsync();
                   return RedirectToAction(nameof(Index));
               }
               return View(bien);
            */
        }

        // GET: Biens/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var bien = await _context.Biens.FindAsync(id);
            if (bien == null)
            {
                return NotFound();
            }
            return View(bien);
        }

        // POST: Biens/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Description,Adresse,Ville,Surface,Loyer,Charges,IsDisponible")] Bien bien)
        {
            if (id != bien.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(bien);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BienExists(bien.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(bien);
        }

        // GET: Biens/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var bien = await _context.Biens
                .FirstOrDefaultAsync(m => m.Id == id);
            if (bien == null)
            {
                return NotFound();
            }

            return View(bien);
        }

        // POST: Biens/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var bien = await _context.Biens.FindAsync(id);
            if (bien != null)
            {
                _context.Biens.Remove(bien);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool BienExists(int id)
        {
            return _context.Biens.Any(e => e.Id == id);
        }
    }
}
