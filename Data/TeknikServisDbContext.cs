using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using TeknikServisOtomasyonu.Models;

namespace TeknikServisOtomasyonu.Data
{
    public class TeknikServisDbContext : DbContext
    {
        public TeknikServisDbContext(DbContextOptions<TeknikServisDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder builder)
            => builder.Entity<Part>().Property(x => x.Price).HasPrecision(18, 2);

        public DbSet<User> Users { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Part> Parts { get; set; }
        public DbSet<AccountRequest> AccountRequests { get; set; }
        public DbSet<DestekTalebi> DestekTalepleri { get; set; }



    }
}
