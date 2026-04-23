using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GestionAgenceImmobiliere.Models;
using GestionAgenceImmobiliere.Data;

namespace GestionAgenceImmobiliere.Controllers
{
    public class LocataireController : Controller
    {
        private readonly AppDbContext _context;

        public LocataireController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Locataires
        public async Task<IActionResult> Index()
        {
            return View(await _context.Locataires.ToListAsync());
        }

        // GET: Locataires/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var locataire = await _context.Locataires
                 .Include(l => l.Contrats)
                 .ThenInclude(c => c.Bien)
                 .FirstOrDefaultAsync(m => m.Id == id);
            if (locataire == null)
            {
                return NotFound();
            }

            return View(locataire);
        }

        // GET: Locataires/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Locataires/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Nom,Prenom,NCIN,Tel,Email,Profession")] Locataire locataire)
        {
            if (ModelState.IsValid)
            {
                _context.Add(locataire);
                await _context.SaveChangesAsync();
                TempData["success"] = "Locataire ajouté avec succès ";
                return RedirectToAction(nameof(Index));
            }
            return View(locataire);
        }

        // GET: Locataires/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var locataire = await _context.Locataires.FindAsync(id);
            if (locataire == null)
            {
                return NotFound();
            }
            return View(locataire);
        }

        // POST: Locataires/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nom,Prenom,NCIN,Tel,Email,Profession")] Locataire locataire)
        {
            if (id != locataire.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(locataire);
                    await _context.SaveChangesAsync();
                    TempData["success"] = "Locataire modifié avec succès ";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!LocataireExists(locataire.Id))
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
            return View(locataire);
        }

        // GET: Locataires/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var locataire = await _context.Locataires
                .FirstOrDefaultAsync(m => m.Id == id);
            if (locataire == null)
            {
                return NotFound();
            }

            return View(locataire);
        }

        // POST: Locataires/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var locataire = await _context.Locataires.FindAsync(id);
            if (locataire != null)
            {
                _context.Locataires.Remove(locataire);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool LocataireExists(int id)
        {
            return _context.Locataires.Any(e => e.Id == id);
        }
        public async Task<IActionResult> Historique(int id)
        {
            var locataire = await _context.Locataires
                .Include(l => l.Contrats)
                    .ThenInclude(c => c.Bien)
                .FirstOrDefaultAsync(l => l.Id == id);

            if (locataire == null)
                return NotFound();

            return View(locataire);
        }
    }
}
