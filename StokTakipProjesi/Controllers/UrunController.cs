using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StokTakipProjesi.Data;
using StokTakipProjesi.Models;
using System.Collections.Generic;
using System.Linq;

namespace StokTakipProjesi.Controllers
{
    public class UrunController : Controller
    {
        private readonly ApplicationDbContext _context;

        public UrunController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<ActionResult> Index()
        {
            var urunler = await _context.Urunler.ToListAsync();
            return View(urunler);
        }

        public ActionResult Ekle()
        {
            return View();
        }

        [HttpPost]
        public async Task<ActionResult> Ekle(Urun yeniUrun)
        {
            if (ModelState.IsValid)
            {
                _context.Urunler.Add(yeniUrun);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            return View(yeniUrun);
        }

        public async Task<ActionResult> Guncelle(int id)
        {
            var urun = await _context.Urunler.FindAsync(id);
            if (urun == null)
            {
                return NotFound();
            }
            return View(urun);
        }

        [HttpPost]
        public async Task<ActionResult> Guncelle(Urun guncelUrun)
        {
            if (ModelState.IsValid)
            {
                _context.Update(guncelUrun);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            return View(guncelUrun);
        }

        public async Task<ActionResult> Sil(int id)
        {
            var urun = await _context.Urunler.FindAsync(id);
            if (urun == null)
            {
                return NotFound();
            }
            return View(urun);
        }

        [HttpPost, ActionName("Sil")]
        public async Task<ActionResult> SilOnay(int id)
        {
            var urun = await _context.Urunler.FindAsync(id);
            if (urun != null)
            {
                _context.Urunler.Remove(urun);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }
    }
}
