using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TeknikServisOtomasyonu.Data;
using TeknikServisOtomasyonu.Models;
using static TeknikServisOtomasyonu.Data.Accounts;
namespace TeknikServisOtomasyonu.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController(TeknikServisDbContext db) : Controller
{
    IActionResult Back(string message) { TempData["Message"] = message; return RedirectToAction("Index"); }
    bool Self(User u) => User.FindFirst("uid")!.Value == u.UserID.ToString();
    public IActionResult Index()
    {
        ViewBag.Users = db.Users.OrderBy(u => u.FullName).ToList();
        var emails = db.Users.Select(u => u.Email).ToList();
        return View(db.AccountRequests.OrderByDescending(r => r.CreatedAt).ToList()
            .Where(r => !r.Approved || !emails.Contains(r.Email, StringComparer.OrdinalIgnoreCase)).ToList());
    }
    [HttpPost]
    public IActionResult Company(string company, [FromServices] IConfiguration config)
    {
        lock (AccountController.Gate)
        {
            if (string.IsNullOrWhiteSpace(company) || company.Length > 120) return Back("Firma adını kontrol edin.");
            var owner = db.Users.FirstOrDefault(x => x.Company != null) ?? db.Users.OrderBy(x => x.UserID).First();
            owner.Company = company.Trim(); db.SaveChanges(); config["Firma:Ad"] = owner.Company;
            return Back("Firma adı değiştirildi.");
        }
    }
    IActionResult Issue(User u)
    {
        var pass = Secret()[..16]; Set(u, pass, true); u.Recovery = null;
        db.SaveChanges(); ViewBag.Email = u.Email; ViewBag.Secret = pass; ViewBag.Temp = true;
        return View("~/Views/Account/Code.cshtml");
    }
    [HttpPost]
    public IActionResult Approve(int id)
    {
        lock (AccountController.Gate)
        {
            var r = db.AccountRequests.Find(id);
            if (r == null) return Back("Başvuru bulunamadı.");
            var email = Normalize(r.Email);
            if (!Valid(r.FullName, email) || db.Users.Any(x => x.Email == email)) return Back("Adres geçersiz veya zaten kayıtlı.");
            var u = new User { FullName = r.FullName, Email = email, Role = "Musteri" };
            db.Users.Add(u); r.Approved = true;
            return Issue(u);
        }
    }
    [HttpPost]
    public IActionResult Delete(int id)
    {
        var r = db.AccountRequests.Find(id);
        if (r != null) { db.AccountRequests.Remove(r); db.SaveChanges(); }
        return Back("Başvuru kaldırıldı.");
    }
    [HttpGet]
    public IActionResult Edit(int id = 0)
    {
        var u = id == 0 ? new User { Role = "Musteri" } : db.Users.Find(id);
        return u == null ? NotFound() : View(u);
    }
    [HttpPost]
    public IActionResult Save(int id, string name, string email, string role, string? password)
    {
        lock (AccountController.Gate)
        {
            email = Normalize(email);
            if (!Valid(name, email) || role == null || !Roles.ContainsKey(role)) return Back("Ad, e-posta veya rol geçersiz.");
            if (db.Users.Any(x => x.Email == email && x.UserID != id) || db.AccountRequests.Any(x => !x.Approved && x.Email == email))
                return Back("Bu adres kayıtlı veya başvuru bekliyor. Önce ilgili başvuruyu inceleyin.");
            if (id == 0)
            {
                var added = new User { FullName = name.Trim(), Email = email, Role = role };
                db.Users.Add(added);
                if (string.IsNullOrEmpty(password)) return Issue(added);
                if (!Strong(password)) return Back("En az 10 karakterli bir parola girin.");
                Set(added, password, true); db.SaveChanges(); return Back("Kullanıcı eklendi. İlk girişte parola değiştirilecek.");
            }
            var u = db.Users.Find(id);
            if (u == null || Self(u) && role != "Admin") return Back("Kendi yönetici yetkinizi kaldıramazsınız.");
            var old = u.Email;
            if (old != email)
            {
                foreach (var p in db.Products.Where(p => p.OwnerEmail == old)) p.OwnerEmail = email;
                foreach (var t in db.DestekTalepleri.Where(t => t.KullaniciAdi == old)) t.KullaniciAdi = email;
                foreach (var r in db.AccountRequests.Where(r => r.Email == old)) r.Email = email;
            }
            if (u.Role != role) u.Recovery = null;
            u.FullName = name.Trim(); u.Email = email; u.Role = role; u.Stamp = Guid.NewGuid();
            db.SaveChanges();
            return Self(u) ? RedirectToAction("Login", "Account") : Back("Kullanıcı güncellendi.");
        }
    }
    [HttpPost]
    public IActionResult Manage(int id, string operation)
    {
        lock (AccountController.Gate)
        {
            var u = db.Users.Find(id);
            if (u == null || Self(u)) return Back("Kendi hesabınız için Parolam menüsünü kullanın.");
            if (operation == "reset" && !u.Disabled) return Issue(u);
            if (operation != "toggle") return Back("İşlem yapılamadı.");
            u.Disabled = !u.Disabled; u.Stamp = Guid.NewGuid(); db.SaveChanges();
            return Back(u.Disabled ? "Hesap pasifleştirildi." : "Hesap etkinleştirildi.");
        }
    }
}
