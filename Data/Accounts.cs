using Microsoft.AspNetCore.Identity;
using System.Security.Cryptography;
using System.ComponentModel.DataAnnotations;
using TeknikServisOtomasyonu.Models;
namespace TeknikServisOtomasyonu.Data;

public static class Accounts
{
    public static readonly Dictionary<string, string> Roles = new()
    {
        ["Admin"] = "Yönetici",
        ["Teknisyen"] = "Teknisyen",
        ["Depocu"] = "Depocu",
        ["Musteri"] = "Müşteri"
    };
    public static string Normalize(string? e) => e?.Trim().ToLowerInvariant() ?? "";
    public static bool Valid(string? name, string email) => name?.Trim().Length is > 1 and <= 100 &&
        email.Length <= 254 && !email.Any(char.IsWhiteSpace) && new EmailAddressAttribute().IsValid(email);
    public static bool Strong(string? password) => password?.Trim().Length >= 10 && password.Length <= 128;
    public static string Secret() => Convert.ToHexString(RandomNumberGenerator.GetBytes(16));
    public static string Hash(User u, string value) => new PasswordHasher<User>().HashPassword(u, value);
    public static bool Matches(User u, string? hash, string? secret)
    {
        if (string.IsNullOrEmpty(hash) || string.IsNullOrEmpty(secret)) return false;
        try { return new PasswordHasher<User>().VerifyHashedPassword(u, hash, secret) != PasswordVerificationResult.Failed; }
        catch (FormatException) { return false; }
    }
    public static void Set(User u, string password, bool temporary = false)
    {
        u.Password = Hash(u, password); u.Temporary = temporary; u.Stamp = Guid.NewGuid();
    }
}
