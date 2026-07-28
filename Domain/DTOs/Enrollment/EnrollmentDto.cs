using System;

namespace Domain.DTOs.Enrollment
{
    public class EnrollmentDto
    {
        public Guid Id { get; set; }
        public Guid StudentId { get; set; }
        public string StudentName { get; set; }
        
        public Guid LessonId { get; set; }
        public string LessonName { get; set; }

        public string ContractNumber { get; set; }
        public DateTime EnrollmentDate { get; set; }
        
        public decimal TotalAmount { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal NetAmount { get; set; }

        public Guid? AcademicPeriodId { get; set; }
        public string? AcademicPeriodName { get; set; }

        public Guid? EkleyenKullaniciId { get; set; }
        public Guid? GuncelleyenKullaniciId { get; set; }
        public DateTime? EklemeTarihi { get; set; }
        
        // Helper properties
        public bool HasPaymentPlan { get; set; }
        public decimal TotalPaid { get; set; }
        public decimal TotalRemaining { get; set; }
    }

    public class CreateEnrollmentDto
    {
        public Guid StudentId { get; set; }
        public Guid LessonId { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal DiscountAmount { get; set; } = 0;
        public Guid? AcademicPeriodId { get; set; }
        public Guid? EkleyenKullaniciId { get; set; }
    }

    public class UpdateEnrollmentDto
    {
        public Guid Id { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal DiscountAmount { get; set; }
        public Guid? AcademicPeriodId { get; set; }
        public Guid? GuncelleyenKullaniciId { get; set; }
    }
}
