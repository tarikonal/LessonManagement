namespace Domain.DTOs.Lesson
{
    public class CreateLessonDto
    {
        public string Name { get; set; }
        public Guid? BranchId { get; set; }
        public int? Level { get; set; }
        public decimal Price { get; set; }
        public Guid? EkleyenKullaniciId { get; set; }
    }
}

