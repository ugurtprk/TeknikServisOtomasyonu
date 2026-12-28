namespace TeknikServisOtomasyonu.Models
{
    public class Part
    {
        public int PartID { get; set; }

        public string PartName { get; set; } = null!;
        public decimal Price { get; set; }
        public int StockQty { get; set; }

        public int? ProductID { get; set; }
        public Product? Product { get; set; }

    }
}
