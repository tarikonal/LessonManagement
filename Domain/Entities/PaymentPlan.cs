using System;
using System.Collections.Generic;
using Domain.Enums;

namespace Domain.Entities
{
    public class PaymentPlan : BaseEntity
    {
        public Guid EnrollmentId { get; set; }
        public Enrollment Enrollment { get; set; }

        public decimal TotalAmount { get; set; }
        public int InstallmentCount { get; set; }
        public DateTime PlanStartDate { get; set; }
        public PlanStatus Status { get; set; } = PlanStatus.Active;

        // Navigation properties
        public ICollection<Installment> Installments { get; set; } = new List<Installment>();
    }
}
