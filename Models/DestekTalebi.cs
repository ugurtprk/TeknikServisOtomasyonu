using System;
using System.ComponentModel.DataAnnotations;

namespace TeknikServisOtomasyonu.Models
{
    public class DestekTalebi
    {
        [Key]
        public int Id { get; set; }

        public string KullaniciAdi { get; set; } = string.Empty;

        [Required(ErrorMessage = "Başlık boş olamaz.")]
        [MinLength(1, ErrorMessage = "Başlık en az 1 karakter olmalıdır.")]
        public string Baslik { get; set; } = string.Empty;

        [Required(ErrorMessage = "Mesaj boş olamaz.")]
        [MinLength(1, ErrorMessage = "Mesaj en az 1 karakter olmalıdır.")]
        public string Mesaj { get; set; } = string.Empty;

        public DateTime Tarih { get; set; } = DateTime.Now;
    }
}
