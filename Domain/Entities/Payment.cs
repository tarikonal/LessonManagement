using System;
using Domain.Enums;

namespace Domain.Entities
{
    public class Payment : BaseEntity
    {
        public Guid EnrollmentId { get; set; }
        public Enrollment Enrollment { get; set; }

        public Guid? InstallmentId { get; set; }
        public Installment? Installment { get; set; }

        public Guid ParentId { get; set; }
        public Parent Parent { get; set; }

        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; } = DateTime.Now;
        public PaymentMethod PaymentMethod { get; set; }
        
        public string? TransactionReference { get; set; } // EFT ref, Bank transfer receipt, etc.
        public string? PosTransactionId { get; set; } // Sanal POS transition code
        
        public PaymentStatus Status { get; set; } = PaymentStatus.Completed;
        public string? Notes { get; set; }
    }
}
