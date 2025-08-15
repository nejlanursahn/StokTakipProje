using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StokTakipProjesi.Data;
using StokTakipProjesi.Models;

namespace StokTakipProjesi.Controllers
{
    public class ProductsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProductsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var urunler = await _context.Urunler.ToListAsync();
            return View(urunler);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Urun urun)
        {
            if (ModelState.IsValid)
            {
                _context.Urunler.Add(urun);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            return View(urun);
        }
    }
}
