namespace TeknikServisOtomasyonu.Models
{
    public class AccountRequest
    {
        public int Id { get; set; }
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string? Message { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public bool Approved { get; set; } = false;
    }
}
