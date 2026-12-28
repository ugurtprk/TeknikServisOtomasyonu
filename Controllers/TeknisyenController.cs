using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TeknikServisOtomasyonu.Data;
using TeknikServisOtomasyonu.Models;

namespace TeknikServisOtomasyonu.Controllers
{
    [Authorize(Roles = "Teknisyen,Admin")]
    public class TeknisyenController : Controller
    {
        private readonly TeknikServisDbContext _context;

        public TeknisyenController(TeknikServisDbContext context)
        {
            _context = context;
        }

        private IQueryable<Product> ActiveProducts() => _context.Products
            .Where(p => p.Status.Contains("teknisyende") || p.Status.Contains("Onarım bedeli")
                || p.Status.Contains("Müşteri cevabı bekleniyor") || p.Status.Contains("Müşteri kabul etti"))
            .OrderByDescending(p => p.ProductID);

        public IActionResult Index()
        {
            // On birinci kayıt, tüm ürünler bağlantısının gerekip gerekmediğini gösterir.
            var products = ActiveProducts().Take(11).ToList();
            ViewBag.ShowMoreProducts = products.Count > 10;
            return View(products.Take(10).ToList());
        }

        public IActionResult AllProducts() => View("Index", ActiveProducts().ToList());

        [HttpPost]
        public IActionResult TeklifOlustur(int productId, List<int> selectedParts)
        {
            var product = _context.Products.FirstOrDefault(p => p.ProductID == productId);
            if (product == null) return NotFound();

            if (!product.Status.Contains("teknisyende") || selectedParts.Count == 0)
            {
                TempData["Message"] = "Teklif için ürün teknisyende olmalı ve en az bir parça seçilmelidir.";
                return RedirectToAction("Index");
            }
            var ids = selectedParts.Distinct().ToArray();
            // Teklif her farklı parçayı bir kez fiyatlandırır. Stok yalnızca tamir tamamlanınca düşer.
            var prices = _context.Parts.Where(p => ids.Contains(p.PartID)).Select(p => p.Price).ToList();
            if (prices.Count != ids.Length) return NotFound();
            decimal toplamFiyat = prices.Sum();

            product.Status = $"Onarım bedeli: {toplamFiyat} ₺ → Müşteri cevabı bekleniyor";
            _context.SaveChanges();

            TempData["Message"] = "Teklif oluşturuldu ve müşteri cevabı bekleniyor.";
            return RedirectToAction("Details", new { id = productId });
        }

        public IActionResult Details(int id)
        {
            var product = _context.Products
                .FirstOrDefault(p => p.ProductID == id);

            if (product == null)
                return NotFound();

            ViewBag.Parts = _context.Parts.ToList();
            return View(product);
        }

        [HttpPost]
        public IActionResult TamirEt(int productId, List<int> selectedParts)
        {
            using var tx = _context.Database.BeginTransaction();
            if (_context.Products.Where(p => p.ProductID == productId && p.Status.Contains("Müşteri kabul etti"))
                .ExecuteUpdate(u => u.SetProperty(p => p.Status, "Ürün tamir edildi → Depoya gönderildi")) != 1 || selectedParts.Count == 0)
            {
                TempData["Message"] = "Müşteri onayı ve parça seçimi gerekli.";
                return RedirectToAction("Index");
            }
            foreach (var partId in selectedParts.Distinct().OrderBy(x => x))
            {
                if (_context.Parts.Where(p => p.PartID == partId && p.StockQty > 0)
                    .ExecuteUpdate(u => u.SetProperty(p => p.StockQty, p => p.StockQty - 1)) != 1)
                {
                    TempData["Message"] = "Parça stoğu yetersiz. Tamir kaydedilmedi.";
                    return RedirectToAction("Index");
                }
            }
            tx.Commit();
            TempData["Message"] = "Ürün tamir edildi ve depoya gönderildi.";
            return RedirectToAction("Index");
        }

        public IActionResult Gecmis_Islem()
        {
            var products = _context.Products
                .Where(p => p.Status.Contains("tamir edildi"))
                .OrderByDescending(p => p.ProductID)
                .ToList();

            return View(products);
        }
    }
}
