using System;
using System.Collections.Generic;
using Domain.DTOs.Installment;

namespace Domain.DTOs.PaymentPlan
{
    public class PaymentPlanDto
    {
        public Guid Id { get; set; }
        public Guid EnrollmentId { get; set; }
        public string StudentName { get; set; }
        public string LessonName { get; set; }
        public decimal TotalAmount { get; set; }
        public int InstallmentCount { get; set; }
        public DateTime PlanStartDate { get; set; }
        public int Status { get; set; } // PlanStatus enum index

        public List<InstallmentDto> Installments { get; set; } = new List<InstallmentDto>();

        public Guid? EkleyenKullaniciId { get; set; }
        public DateTime? EklemeTarihi { get; set; }
    }

    public class CreatePaymentPlanDto
    {
        public Guid EnrollmentId { get; set; }
        public int InstallmentCount { get; set; }
        public DateTime PlanStartDate { get; set; }
        public decimal? DownPaymentAmount { get; set; } // Optional down payment (peşinat)
        public Guid? EkleyenKullaniciId { get; set; }
    }

    public class CreateCustomPaymentPlanDto
    {
        public Guid EnrollmentId { get; set; }
        public List<CustomInstallmentRequestDto> CustomInstallments { get; set; } = new List<CustomInstallmentRequestDto>();
        public Guid? EkleyenKullaniciId { get; set; }
    }

    public class CustomInstallmentRequestDto
    {
        public decimal Amount { get; set; }
        public DateTime DueDate { get; set; }
    }
}
