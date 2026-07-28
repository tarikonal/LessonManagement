using Domain.Entities;

namespace Domain.DTOs.Student;

public class StudentDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public Guid? ParentId { get; set; }
    public string? ParentName { get; set; }
    public string? TcKimlikNo { get; set; }
    public string? Gender { get; set; }
    public Guid? BranchId { get; set; }
    public string? BranchName { get; set; }
    public int? Level { get; set; } // Represented as int/enum index for client
    public Guid? ClassroomId { get; set; }
    public string? ClassroomName { get; set; }
    public string? StudentNumber { get; set; }
    public Guid? EkleyenKullaniciId { get; set; }
    public Guid? GuncelleyenKullaniciId { get; set; }
    public DateTime? EklemeTarihi { get; set; }
}
