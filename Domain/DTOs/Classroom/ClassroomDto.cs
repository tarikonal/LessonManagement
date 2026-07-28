using System;

namespace Domain.DTOs.Classroom
{
    public class ClassroomDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public Guid? BranchId { get; set; }
        public string? BranchName { get; set; }
        
        public Guid? EkleyenKullaniciId { get; set; }
        public Guid? GuncelleyenKullaniciId { get; set; }
        public DateTime? EklemeTarihi { get; set; }
    }

    public class CreateClassroomDto
    {
        public string Name { get; set; }
        public Guid? BranchId { get; set; }
        public Guid? EkleyenKullaniciId { get; set; }
    }

    public class UpdateClassroomDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public Guid? BranchId { get; set; }
        public Guid? GuncelleyenKullaniciId { get; set; }
    }
}
