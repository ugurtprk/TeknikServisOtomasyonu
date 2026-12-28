namespace TeknikServisOtomasyonu.Models
{
    public class User
    {
        public int UserID { get; set; }
        public bool Disabled { get; set; }
        public bool Temporary { get; set; }
        public string? Recovery { get; set; }
        [System.ComponentModel.DataAnnotations.ConcurrencyCheck]
        public Guid Stamp { get; set; } = Guid.NewGuid();
        public string? Company { get; set; }
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string Role { get; set; } = null!;
    }
}
