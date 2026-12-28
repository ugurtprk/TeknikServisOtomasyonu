using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TeknikServisOtomasyonu.Data;
using TeknikServisOtomasyonu.Models;
using static TeknikServisOtomasyonu.Data.Accounts;
namespace TeknikServisOtomasyonu.Controllers;

public class AccountController(TeknikServisDbContext db, IConfiguration settings) : Controller
{
    internal static readonly object Gate = new();
    User Current() => db.Users.Single(x => x.UserID == int.Parse(User.FindFirst("uid")!.Value));
    IActionResult Error(string text, string view = "Security") { ViewBag.Error = text; return View(view); }
    IActionResult Code(User u, string code)
    {
        ViewBag.Secret = code; ViewBag.Email = u.Email;
        return View("Code");
    }
    [HttpGet] public IActionResult Index() => RedirectToAction("Login");
    [HttpGet] public IActionResult AccessDenied() => View();
    [HttpGet] public IActionResult Setup() => db.Users.Any() ? RedirectToAction("Login") : View("Security");
    [HttpPost]
    public IActionResult Setup(string company, string name, string email, string password, string repeat)
    {
        lock (Gate)
        {
            if (db.Users.Any()) return RedirectToAction("Login");
            email = Normalize(email);
            if (!Valid(name, email) || string.IsNullOrWhiteSpace(company) || company.Length > 120 || !Strong(password) || password != repeat)
                return Error("Firma, ad soyad ve e-postayı kontrol edin. Parolalar aynı ve 10–128 karakter olmalı.");
            var u = new User { FullName = name.Trim(), Email = email, Role = "Admin", Company = company.Trim() };
            Set(u, password);
            var key = Secret(); u.Recovery = Hash(u, key);
            db.Users.Add(u); db.SaveChanges();
            settings["Firma:Ad"] = u.Company;
            return Code(u, key);
        }
    }
    [HttpGet]
    public IActionResult Login()
    {
        if (!db.Users.Any()) return RedirectToAction("Setup");
        if (User.Identity?.IsAuthenticated == true) return Dashboard(User.FindFirst(ClaimTypes.Role)!.Value);
        return View();
    }
    IActionResult Dashboard(string role) => RedirectToAction("Index", role == "Depocu" ? "Depo" : role);
    [HttpPost]
    public async Task<IActionResult> Login(string email, string password, bool rememberMe)
    {
        email = Normalize(email);
        var u = db.Users.FirstOrDefault(x => x.Email == email);
        if (u == null || u.Disabled || !Matches(u, u.Password, password)) return Error("E-posta veya parola hatalı ya da hesap pasif.", "Login");
        var claims = new List<Claim> {
            new("uid",u.UserID.ToString()),new("stamp",u.Stamp.ToString()),new(ClaimTypes.Name,u.FullName),
            new(ClaimTypes.Email,u.Email),new(ClaimTypes.Role,u.Role)
        };
        if (u.Temporary) claims.Add(new("temporary", "yes"));
        await HttpContext.SignInAsync(new ClaimsPrincipal(new ClaimsIdentity(claims, "Cookies")),
            new AuthenticationProperties { IsPersistent = rememberMe && !u.Temporary, ExpiresUtc = DateTimeOffset.UtcNow.AddHours(8) });
        if (u.Temporary) return RedirectToAction("Change");
        if (u.Role == "Admin" && u.Recovery == null) return RedirectToAction("Key");
        return Dashboard(u.Role);
    }
    [HttpPost]
    public IActionResult Register(string fullName, string email, string? message)
    {
        lock (Gate)
        {
            email = Normalize(email);
            if (!db.Users.Any()) return RedirectToAction("Setup");
            if (!Valid(fullName, email) || message?.Length > 2000) return Error("Ad, e-posta veya mesaj geçersiz.", "Login");
            if (db.Users.Any(x => x.Email == email) || db.AccountRequests.Any(x => x.Email == email && !x.Approved))
                return Error("Bu adres kayıtlı veya başvurusu bekliyor.", "Login");
            db.AccountRequests.Add(new AccountRequest { FullName = fullName.Trim(), Email = email, Message = message, CreatedAt = DateTime.Now });
            db.SaveChanges(); TempData["Notice"] = "Başvuru alındı. Onaydan sonra geçici parolanızı yöneticiden alın.";
            return RedirectToAction("Login");
        }
    }
    [Authorize, HttpGet] public IActionResult Change() => View("Security");
    [Authorize, HttpPost]
    public async Task<IActionResult> Change(string current, string password, string repeat)
    {
        var u = Current();
        if (!Matches(u, u.Password, current) || !Strong(password) || password != repeat || current == password)
            return Error("Mevcut parolayı kontrol edin. Yeni parola farklı, tekrarıyla aynı ve en az 10 karakter olmalı.");
        Set(u, password); db.SaveChanges();
        await HttpContext.SignOutAsync(); TempData["Notice"] = "Parola değiştirildi. Yeni parolanızla giriş yapın.";
        return RedirectToAction("Login");
    }
    [Authorize(Roles = "Admin"), HttpGet] public IActionResult Key() => View("Security");
    [Authorize(Roles = "Admin"), HttpPost]
    public IActionResult Key(string current)
    {
        var u = Current();
        if (!Matches(u, u.Password, current)) return Error("Mevcut parola hatalı.");
        var key = Secret(); u.Recovery = Hash(u, key); db.SaveChanges();
        return Code(u, key);
    }
    [HttpGet] public IActionResult Recover() => View("Security");
    [HttpPost]
    public IActionResult Recover(string email, string code, string password, string repeat)
    {
        email = Normalize(email);
        var u = db.Users.FirstOrDefault(x => x.Email == email && !x.Disabled && x.Role == "Admin");
        if (u == null || !Matches(u, u.Recovery, code?.Trim()) || !Strong(password) || password != repeat)
            return Error("E-posta, kurtarma kodu ve yeni parolaları kontrol edin.");
        Set(u, password); var key = Secret(); u.Recovery = Hash(u, key); db.SaveChanges();
        return Code(u, key);
    }
    [HttpPost] public async Task<IActionResult> Logout() { await HttpContext.SignOutAsync(); return RedirectToAction("Login"); }
}
