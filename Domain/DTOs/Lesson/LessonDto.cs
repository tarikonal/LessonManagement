namespace Domain.DTOs.Lesson
{
    public class LessonDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public Guid? BranchId { get; set; }
        public string? BranchName { get; set; }
        public int? Level { get; set; }
        public decimal Price { get; set; }
        public Guid? GuncelleyenKullaniciId { get; set; }
        public Guid? EkleyenKullaniciId { get; set; }
        public DateTime? EklemeTarihi { get; set; } 
    }
}

