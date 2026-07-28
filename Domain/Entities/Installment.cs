using System;
using System.Collections.Generic;
using Domain.Enums;

namespace Domain.Entities
{
    public class Installment : BaseEntity
    {
        public Guid PaymentPlanId { get; set; }
        public PaymentPlan PaymentPlan { get; set; }

        public int InstallmentNumber { get; set; }
        public decimal Amount { get; set; }
        public DateTime DueDate { get; set; }
        
        public decimal PaidAmount { get; set; } = 0;
        public DateTime? PaidDate { get; set; }
        public InstallmentStatus Status { get; set; } = InstallmentStatus.Pending;

        // Navigation properties
        public ICollection<Payment> Payments { get; set; } = new List<Payment>();
    }
}
