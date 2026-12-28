using System.Collections.Generic;

namespace TeknikServisOtomasyonu.Models
{
    public class Product
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; } = null!;
        public string SerialNumber { get; set; } = null!;
        public string ProductType { get; set; } = null!; 
        public string Status { get; set; } = "Ürün kaydı açıldı, depoya göndermeniz bekleniyor.";
        public string OwnerEmail { get; set; } = null!;  // hangi müşteri ekledi

        public ICollection<Part> Parts { get; set; } = new List<Part>();
    }
}
