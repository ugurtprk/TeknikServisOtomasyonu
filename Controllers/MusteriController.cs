using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TeknikServisOtomasyonu.Data;
using TeknikServisOtomasyonu.Models;

namespace TeknikServisOtomasyonu.Controllers
{
    [Authorize(Roles = "Musteri,Admin")]
    public class MusteriController : Controller
    {
        private readonly TeknikServisDbContext _context;

        public MusteriController(TeknikServisDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var email = User.FindFirst(ClaimTypes.Email)?.Value;

            var urunler = _context.Products
                                  .Where(p => p.OwnerEmail == email)
                                  .ToList();

            return View(urunler);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("ProductName,SerialNumber")] Product product)
        {
            if (string.IsNullOrWhiteSpace(product.ProductName))
            {
                ModelState.AddModelError(nameof(product.ProductName), "Ürün adını girin.");
                return View(product);
            }
            if (string.IsNullOrWhiteSpace(product.SerialNumber) || product.SerialNumber.Length != 9)
            {
                ModelState.AddModelError(nameof(product.SerialNumber), "Seri numarası 9 karakter olmalıdır.");
                return View(product);
            }

            // Sol taraf seri numarasının ilk karakteri, sağ taraf kayda yazılan ürün tipidir.
            // Yeni bir kuralı varsayılan (_) satırının üstüne ekleyin. Eski kayıtlar değişmez.
            char first = product.SerialNumber[0];
            product.ProductType = first switch
            {
                '5' => "Ürün Tipi 1",
                '6' => "Ürün Tipi 2",
                '7' => "Ürün Tipi 3",
                '8' => "Ürün Tipi 4",
                '9' => "Ürün Tipi 5",
                _ => "Bilinmeyen"
            };

            var email = User.FindFirst(ClaimTypes.Email)?.Value;
            if (string.IsNullOrEmpty(email))
            {
                return Forbid();
            }

            product.OwnerEmail = email;
            product.Status = "Ürün kaydı açıldı, depoya göndermeniz bekleniyor.";

            _context.Products.Add(product);
            _context.SaveChanges();

            TempData["SuccessMessage"] = "Ürününüz başarıyla eklendi.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult KabulEt(int productId)
        {
            var product = _context.Products.FirstOrDefault(p => p.ProductID == productId && p.OwnerEmail == User.FindFirst(ClaimTypes.Email)!.Value && p.Status.Contains("Onarım bedeli"));
            if (product == null) return NotFound();
            if (product != null)
            {
                product.Status = "Müşteri kabul etti → Tamir edilecek";
                _context.SaveChanges();
            }

            TempData["Message"] = "Teklifi kabul ettiniz. Ürün tamire gönderildi.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult Reddet(int productId)
        {
            var product = _context.Products.FirstOrDefault(p => p.ProductID == productId && p.OwnerEmail == User.FindFirst(ClaimTypes.Email)!.Value && p.Status.Contains("Onarım bedeli"));
            if (product == null) return NotFound();
            if (product != null)
            {
                product.Status = "Müşteri reddetti → Depoya geri gönderildi";
                _context.SaveChanges();
            }

            TempData["Message"] = "Teklifi reddettiniz. Ürün depoya geri gönderildi.";
            return RedirectToAction(nameof(Index));
        }
    }
}
