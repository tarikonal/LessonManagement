using System;

namespace Domain.DTOs.Branch
{
    public class BranchDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string? Address { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        
        public Guid? EkleyenKullaniciId { get; set; }
        public Guid? GuncelleyenKullaniciId { get; set; }
        public DateTime? EklemeTarihi { get; set; }
    }

    public class CreateBranchDto
    {
        public string Name { get; set; }
        public string? Address { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public Guid? EkleyenKullaniciId { get; set; }
    }

    public class UpdateBranchDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string? Address { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public Guid? GuncelleyenKullaniciId { get; set; }
    }
}
