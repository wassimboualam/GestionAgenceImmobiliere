using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using GestionAgenceImmobiliere.Models;
using GestionAgenceImmobiliere.Data;

namespace GestionAgenceImmobiliere.Controllers
{
    public class ContratController : Controller
    {
        private readonly AppDbContext _context;

        public ContratController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Contrats
        public async Task<IActionResult> Index()
        {
            var contrats = await _context.Contrats
                .Include(c => c.Bien)
                .Include(c => c.Locataire)
                .ToListAsync();
            return View(contrats);
        }

        // GET: Contrats/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var contrat = await _context.Contrats
                .Include(c => c.Bien)
                .Include(c => c.Locataire)
                .Include(c => c.Paiements)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (contrat == null)
            {
                return NotFound();
            }

            return View(contrat);
        }

        // GET: Contrats/Create
        public IActionResult Create(int? bienId)
        {
            if (bienId != null)
            {
                ViewData["BienId"] = new SelectList(_context.Biens.Where(b => b.Id == bienId), "Id", "TypeBien");
                ViewBag.BienFixe = true;
            }
            else
            {
                ViewData["BienId"] = new SelectList(_context.Biens.Where(b => b.IsDisponible), "Id", "TypeBien");
                ViewBag.BienFixe = false;
            }

            ViewData["LocataireId"] = new SelectList(_context.Locataires, "Id", "Nom");

            return View();
        }

        // POST: Contrats/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Contrat contrat)
        {
            if (ModelState.IsValid)
            {
                _context.Add(contrat);

                var bien = await _context.Biens.FindAsync(contrat.BienId);
                if (bien != null)
                {
                    bien.IsDisponible = false;
                }
                await _context.SaveChangesAsync();

                return RedirectToAction("Create", "Paiements", new { contratId = contrat.Id });
            }
            ViewData["BienId"] = new SelectList(_context.Biens, "Id", "TypeBien", contrat.BienId);
            ViewData["LocataireId"] = new SelectList(_context.Locataires, "Id", "Id", contrat.LocataireId);
            return View(contrat);
        }

        // GET: Contrats/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var contrat = await _context.Contrats.FindAsync(id);
            if (contrat == null)
            {
                return NotFound();
            }
            ViewData["BienId"] = new SelectList(_context.Biens, "Id", "TypeBien", contrat.BienId);
            ViewData["LocataireId"] = new SelectList(_context.Locataires, "Id", "Id", contrat.LocataireId);
            return View(contrat);
        }

        // POST: Contrats/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,DateDebut,DateFin,LoyerApplique,BienId,LocataireId")] Contrat contrat)
        {
            if (id != contrat.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(contrat);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ContratExists(contrat.Id))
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
            ViewData["BienId"] = new SelectList(_context.Biens, "Id", "TypeBien", contrat.BienId);
            ViewData["LocataireId"] = new SelectList(_context.Locataires, "Id", "Id", contrat.LocataireId);
            return View(contrat);
        }

        // GET: Contrats/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var contrat = await _context.Contrats
                .Include(c => c.Bien)
                .Include(c => c.Locataire)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (contrat == null)
            {
                return NotFound();
            }

            return View(contrat);
        }

        // POST: Contrats/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var contrat = await _context.Contrats.FindAsync(id);
            if (contrat != null)
            {
                _context.Contrats.Remove(contrat);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ContratExists(int id)
        {
            return _context.Contrats.Any(e => e.Id == id);
        }
    }
}
