using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;
using Microsoft.EntityFrameworkCore;
using TeknikServisOtomasyonu.Data;
using TeknikServisOtomasyonu.Models;

namespace TeknikServisOtomasyonu.Controllers
{
    [Authorize(Roles = "Depocu,Admin")]
    public class DepoController : Controller
    {
        private readonly TeknikServisDbContext _context;

        public DepoController(TeknikServisDbContext context)
        {
            _context = context;
        }

        public IActionResult Index() => Products(false);
        public IActionResult AllProducts() => Products(true);

        private IActionResult Products(bool all)
        {
            var query = _context.Products.OrderByDescending(p => p.ProductID);
            // On birinci kayıt, tüm ürünler bağlantısının gerekip gerekmediğini gösterir.
            var products = all ? query.ToList() : query.Take(11).ToList();
            ViewBag.Parts = _context.Parts.ToList();
            ViewBag.ShowMoreProducts = !all && products.Count > 10;
            ViewBag.IsAllView = all;
            return View("Index", all ? products : products.Take(10).ToList());
        }

        [HttpPost]
        public IActionResult UpdateStatus(int productId, string status)
        {
            var product = _context.Products.FirstOrDefault(p => p.ProductID == productId);
            if (product == null) return NotFound();

            product.Status = status;
            _context.SaveChanges();

            TempData["Message"] = $"Ürün durumu '{status}' olarak güncellendi.";

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult DeleteProduct(int productId)
        {
            var product = _context.Products.FirstOrDefault(p => p.ProductID == productId);
            if (product == null) return NotFound();

            _context.Products.Remove(product);
            _context.SaveChanges();

            TempData["Message"] = "Ürün silindi.";

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult NewPart(string name, int? stock, string price)
        {
            var label = name?.Trim();
            if (string.IsNullOrWhiteSpace(label) || label.Length > 100 ||
                stock is null or < 0 ||
                !decimal.TryParse(price?.Trim().Replace(',', '.'), NumberStyles.AllowDecimalPoint,
                    CultureInfo.InvariantCulture, out var amount) ||
                amount >= 10000000000000000m || decimal.Round(amount, 2) != amount)
                TempData["Error"] = "Parça adı, sıfır veya üzeri tam adet ve en fazla iki ondalıklı fiyat girin.";
            else if (_context.Parts.Any(x => x.PartName == label))
                TempData["Error"] = "Bu parça zaten var. Stok eklemek için tablodaki Ekle düğmesini kullanın.";
            else
            {
                _context.Parts.Add(new Part { PartName = label, StockQty = stock.Value, Price = amount });
                _context.SaveChanges();
                TempData["Stock"] = $"{label} kaydedildi. Başlangıç stoğu {stock} adet.";
            }
            return Redirect(Url.Action("Index", "Depo") + "#stok");
        }

        [HttpPost]
        public IActionResult AddStock(int partId, int qty)
        {
            if (qty < 1 || _context.Parts.Where(p => p.PartID == partId && p.StockQty <= int.MaxValue - qty)
                .ExecuteUpdate(u => u.SetProperty(p => p.StockQty, p => p.StockQty + qty)) == 0)
                TempData["Error"] = "Stok artırılamadı. Parçayı ve girdiğiniz adedi kontrol edin.";
            else TempData["Stock"] = $"{qty} adet eklendi.";
            return Redirect(Url.Action("Index", "Depo") + "#stok");
        }
    }
}
