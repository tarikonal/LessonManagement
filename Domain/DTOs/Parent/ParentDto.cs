using System;
using System.Collections.Generic;

namespace Domain.DTOs.Parent
{
    public class ParentDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string? TcKimlikNo { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
        public string? Occupation { get; set; }
        public string? PortalUserId { get; set; }
        public bool HasPortalAccess => !string.IsNullOrEmpty(PortalUserId);

        public List<ParentStudentDto> Children { get; set; } = new List<ParentStudentDto>();
        
        public Guid? EkleyenKullaniciId { get; set; }
        public Guid? GuncelleyenKullaniciId { get; set; }
        public DateTime? EklemeTarihi { get; set; }
    }

    public class ParentStudentDto
    {
        public Guid StudentId { get; set; }
        public string StudentName { get; set; }
        public int RelationshipType { get; set; }
        public bool IsPrimaryContact { get; set; }
        public bool IsFinancialResponsible { get; set; }
    }

    public class CreateParentDto
    {
        public string Name { get; set; }
        public string? TcKimlikNo { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
        public string? Occupation { get; set; }
        public Guid? EkleyenKullaniciId { get; set; }
        
        // Portal Credentials
        public bool CreatePortalAccount { get; set; }
        public string? PortalUsername { get; set; }
        public string? PortalPassword { get; set; }
    }

    public class UpdateParentDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string? TcKimlikNo { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
        public string? Occupation { get; set; }
        public Guid? GuncelleyenKullaniciId { get; set; }

        // Portal Credentials
        public bool CreatePortalAccount { get; set; }
        public string? PortalUsername { get; set; }
        public string? PortalPassword { get; set; }
        public bool DeletePortalAccount { get; set; }
    }

    public class AssignStudentDto
    {
        public Guid StudentId { get; set; }
        public int RelationshipType { get; set; }
        public bool IsPrimaryContact { get; set; }
        public bool IsFinancialResponsible { get; set; }
    }
}
