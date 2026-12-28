using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TeknikServisOtomasyonu.Data;
using TeknikServisOtomasyonu.Models;

namespace TeknikServisOtomasyonu.Controllers
{
    [Authorize]
    public class DestekController : Controller
    {
        private readonly TeknikServisDbContext _context;

        public DestekController(TeknikServisDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var query = _context.DestekTalepleri.AsQueryable();
            if (!User.IsInRole("Admin"))
            {
                var email = User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value;
                if (string.IsNullOrEmpty(email)) return Forbid();
                query = query.Where(t => t.KullaniciAdi == email);
            }
            return View(query.OrderByDescending(t => t.Tarih).ToList());
        }

        public IActionResult Yeni()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Yeni([Bind("Baslik,Mesaj")] DestekTalebi talep)
        {
            if (!ModelState.IsValid)
            {
                TempData["Message"] = "Formda hata var. Lütfen kontrol edin.";
                return RedirectToAction("Yeni");
            }

            talep.KullaniciAdi = User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value
                              ?? "Anonim";
            talep.Tarih = DateTime.Now;

            _context.DestekTalepleri.Add(talep);
            _context.SaveChanges();

            TempData["Message"] = "Destek talebiniz başarıyla gönderildi.";
            return RedirectToAction("Index");
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public IActionResult Sil(int id)
        {
            var talep = _context.DestekTalepleri.Find(id);
            if (talep == null)
            {
                TempData["Message"] = "Talep bulunamadı.";
                return RedirectToAction("Index");
            }

            _context.DestekTalepleri.Remove(talep);
            _context.SaveChanges();

            TempData["Message"] = "Talep başarıyla silindi.";
            return RedirectToAction("Index");
        }
    }
}
