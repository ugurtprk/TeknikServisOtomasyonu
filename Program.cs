using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using TeknikServisOtomasyonu.Data;
using TeknikServisOtomasyonu.Models;
using System.Diagnostics;

var builder = WebApplication.CreateBuilder(args);
const string url = "http://127.0.0.1:5259";
builder.WebHost.UseUrls(url);
builder.Services.AddControllersWithViews(o => o.Filters.Add(new Microsoft.AspNetCore.Mvc.AutoValidateAntiforgeryTokenAttribute()));
builder.Services.AddDbContext<TeknikServisDbContext>(o => o.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(o =>
    {
        o.LoginPath = "/Account/Login";
        o.AccessDeniedPath = "/Account/AccessDenied";
        o.Cookie.Name = "TeknikServis12";
        o.Events.OnValidatePrincipal = async ctx =>
        {
            var id = ctx.Principal?.FindFirst("uid")?.Value;
            var db = ctx.HttpContext.RequestServices.GetRequiredService<TeknikServisDbContext>();
            if (!int.TryParse(id, out var key) || await db.Users.FindAsync(key) is not User u ||
                u.Disabled || ctx.Principal?.FindFirst("stamp")?.Value != u.Stamp.ToString())
                ctx.RejectPrincipal();
        };
    });
var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<TeknikServisDbContext>();
    try
    {
        db.Database.EnsureCreated();

        // Önceki kurulumlarda eksik hesap alanlarını verileri silmeden ekle.
        if (db.Database.IsSqlServer())
        {
            using var tx = db.Database.BeginTransaction();
            db.Database.ExecuteSqlRaw("""
              IF COL_LENGTH('dbo.Users','Disabled') IS NULL ALTER TABLE dbo.Users ADD Disabled bit NOT NULL DEFAULT 0;
              IF COL_LENGTH('dbo.Users','Temporary') IS NULL ALTER TABLE dbo.Users ADD Temporary bit NOT NULL DEFAULT 0;
              IF COL_LENGTH('dbo.Users','Recovery') IS NULL ALTER TABLE dbo.Users ADD Recovery nvarchar(max) NULL;
              IF COL_LENGTH('dbo.Users','Company') IS NULL ALTER TABLE dbo.Users ADD Company nvarchar(max) NULL;
              IF COL_LENGTH('dbo.Users','Stamp') IS NULL ALTER TABLE dbo.Users ADD Stamp uniqueidentifier NOT NULL DEFAULT NEWID();
              """);
            tx.Commit();
        }
        var company = db.Users.Where(u => u.Company != null).Select(u => u.Company).FirstOrDefault();
        if (company != null) app.Configuration["Firma:Ad"] = company;
    }
    catch (Exception e)
    {
        Console.Error.WriteLine("Kurulum başarısız. SQL Express sunucu adını, hizmeti ve veritabanı yetkisini kontrol edin.");
        Console.Error.WriteLine(e.Message);
        Environment.ExitCode = 1;
        return;
    }
}
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.Use(async (ctx, next) =>
{
    ctx.Response.Headers.CacheControl = "no-cache, no-store";
    ctx.Response.Headers.Pragma = "no-cache";
    var path = ctx.Request.RouteValues["action"]?.ToString();
    if (ctx.User.HasClaim("temporary", "yes") &&
        !(ctx.Request.RouteValues["controller"]?.ToString() == "Account" && path is "Change" or "Logout"))
    {
        ctx.Response.Redirect("/Account/Change"); return;
    }
    try { await next(); }
    catch (DbUpdateConcurrencyException) when (!ctx.Response.HasStarted)
    {
        ctx.Response.StatusCode = 409;
        await ctx.Response.WriteAsync("Kayit degisti. Sayfayi yenileyin.");
    }
});
app.MapControllerRoute("default", "{controller=Account}/{action=Index}/{id?}");
app.Lifetime.ApplicationStarted.Register(() =>
{
    Console.WriteLine($"Teknik Servis • {url} • Durdurmak için Ctrl+C");
    if (OperatingSystem.IsWindows())
    {
        try { Process.Start(new ProcessStartInfo(url) { UseShellExecute = true }); } catch { Console.WriteLine("Adresi tarayıcıda açın."); }
    }
});
app.Run();
