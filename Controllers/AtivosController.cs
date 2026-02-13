using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SistemaAtivos.Data;
using SistemaAtivos.Models;

namespace SistemaAtivos.Controllers
{
    [Authorize]
    public class AtivosController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<Usuario> _userManager;

        public AtivosController(ApplicationDbContext context, UserManager<Usuario> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var ativos = await _context.Ativos
                .Include(a => a.Responsavel)
                .ToListAsync();
            return View(ativos);
        }

        public async Task<IActionResult> Create()
        {
            var usuarios = await _userManager.Users.ToListAsync();
            ViewBag.Usuarios = new SelectList(usuarios, "Id", "NomeCompleto");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Ativo ativo)
        {
            if (ModelState.IsValid)
            {
                _context.Add(ativo);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Ativo cadastrado com sucesso!";
                return RedirectToAction(nameof(Index));
            }

            var usuarios = await _userManager.Users.ToListAsync();
            ViewBag.Usuarios = new SelectList(usuarios, "Id", "NomeCompleto", ativo.ResponsavelId);
            return View(ativo);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ativo = await _context.Ativos.FindAsync(id);
            if (ativo == null)
            {
                return NotFound();
            }

            var usuarios = await _userManager.Users.ToListAsync();
            ViewBag.Usuarios = new SelectList(usuarios, "Id", "NomeCompleto", ativo.ResponsavelId);
            return View(ativo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Ativo ativo)
        {
            if (id != ativo.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(ativo);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Ativo atualizado com sucesso!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AtivoExists(ativo.Id))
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

            var usuarios = await _userManager.Users.ToListAsync();
            ViewBag.Usuarios = new SelectList(usuarios, "Id", "NomeCompleto", ativo.ResponsavelId);
            return View(ativo);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ativo = await _context.Ativos
                .Include(a => a.Responsavel)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (ativo == null)
            {
                return NotFound();
            }

            return View(ativo);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var ativo = await _context.Ativos.FindAsync(id);
            if (ativo != null)
            {
                _context.Ativos.Remove(ativo);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Ativo excluído com sucesso!";
            }

            return RedirectToAction(nameof(Index));
        }

        private bool AtivoExists(int id)
        {
            return _context.Ativos.Any(e => e.Id == id);
        }
    }
}