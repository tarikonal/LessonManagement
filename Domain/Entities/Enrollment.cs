using System;
using System.Collections.Generic;

namespace Domain.Entities
{
    public class Enrollment : BaseEntity
    {
        public Guid StudentId { get; set; }
        public Student Student { get; set; }

        public Guid LessonId { get; set; }
        public Lesson Lesson { get; set; }

        public string ContractNumber { get; set; } // Auto-generated contract/agreement number
        public DateTime EnrollmentDate { get; set; } = DateTime.UtcNow;
        
        public decimal TotalAmount { get; set; } // Original lesson price
        public decimal DiscountAmount { get; set; } = 0; // Discount applied
        public decimal NetAmount { get; set; } // Net amount to be paid (TotalAmount - DiscountAmount)

        public Guid? AcademicPeriodId { get; set; }
        public AcademicPeriod? AcademicPeriod { get; set; }

        // Navigation properties
        public PaymentPlan? PaymentPlan { get; set; }
        public ICollection<Payment> Payments { get; set; } = new List<Payment>();
    }
}
