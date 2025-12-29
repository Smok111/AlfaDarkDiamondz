using AlfaDarkDiamondz.Data;
using AlfaDarkDiamondz.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AlfaDarkDiamondz.Controllers
{
    public class JoyasController : Controller
    {
        private readonly ApplicationDbContext _context;

        public JoyasController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var joyas = _context.Joyas.Include(j => j.Categoria);
            return View(await joyas.ToListAsync());
        }

        public IActionResult Create()
        {
            ViewData["IdCategoria"] = new SelectList(_context.Categorias, "IdCategoria", "NombreCategoria");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Joya joya)
        {
            if (ModelState.IsValid)
            {
                _context.Add(joya);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["IdCategoria"] = new SelectList(_context.Categorias, "IdCategoria", "NombreCategoria", joya.IdCategoria);
            return View(joya);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var joya = await _context.Joyas.FindAsync(id);
            ViewData["IdCategoria"] = new SelectList(_context.Categorias, "IdCategoria", "NombreCategoria", joya.IdCategoria);
            return View(joya);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Joya joya)
        {
            if (id != joya.IdJoya) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(joya);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(joya);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var joya = await _context.Joyas.Include(j => j.Categoria).FirstOrDefaultAsync(j => j.IdJoya == id);
            return View(joya);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var joya = await _context.Joyas.FindAsync(id);
            _context.Joyas.Remove(joya);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}