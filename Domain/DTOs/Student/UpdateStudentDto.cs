using System.ComponentModel.DataAnnotations;

namespace Domain.DTOs.Student;

public class UpdateStudentDto
{
    public Guid Id { get; set; }
    [Required]
    public string Name { get; set; }
    public Guid? ParentId { get; set; }
    public string? TcKimlikNo { get; set; }
    public string? Gender { get; set; }
    public Guid? BranchId { get; set; }
    public int? Level { get; set; }
    public Guid? ClassroomId { get; set; }
    public string? StudentNumber { get; set; }
    public Guid? GuncelleyenKullaniciId { get; set; }
    public Guid? EkleyenKullaniciId { get; set; }
    public DateTime? EklemeTarihi { get; set; }
}
