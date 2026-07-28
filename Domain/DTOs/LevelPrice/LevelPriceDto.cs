using System;

namespace Domain.DTOs.LevelPrice
{
    public class LevelPriceDto
    {
        public Guid Id { get; set; }
        public int Level { get; set; } // Represented as int/enum index for client
        public string LevelName { get; set; } // Display name (Starter, A1, etc.)
        public decimal Price { get; set; }
        
        public Guid? EkleyenKullaniciId { get; set; }
        public Guid? GuncelleyenKullaniciId { get; set; }
        public DateTime? EklemeTarihi { get; set; }
    }

    public class UpdateLevelPriceDto
    {
        public Guid Id { get; set; }
        public decimal Price { get; set; }
        public Guid? GuncelleyenKullaniciId { get; set; }
    }
}
