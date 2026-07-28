using System;

namespace Domain.DTOs.Payment
{
    public class PaymentDto
    {
        public Guid Id { get; set; }
        public Guid EnrollmentId { get; set; }
        public string StudentName { get; set; }
        public string LessonName { get; set; }
        
        public Guid? InstallmentId { get; set; }
        public int? InstallmentNumber { get; set; }

        public Guid ParentId { get; set; }
        public string ParentName { get; set; }

        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; }
        public int PaymentMethod { get; set; } // PaymentMethod enum index
        
        public string? TransactionReference { get; set; }
        public string? PosTransactionId { get; set; }
        
        public int Status { get; set; } // PaymentStatus enum index
        public string? Notes { get; set; }

        public Guid? EkleyenKullaniciId { get; set; }
        public DateTime? EklemeTarihi { get; set; }
    }

    public class CreatePaymentDto
    {
        public Guid EnrollmentId { get; set; }
        public Guid? InstallmentId { get; set; }
        public Guid ParentId { get; set; }
        public decimal Amount { get; set; }
        public int PaymentMethod { get; set; }
        public string? TransactionReference { get; set; }
        public string? Notes { get; set; }
        public Guid? EkleyenKullaniciId { get; set; }
    }

    public class ProcessOnlinePaymentDto
    {
        public List<Guid> InstallmentIds { get; set; } = new List<Guid>();
        public Guid ParentId { get; set; }
        public string CardHolderName { get; set; }
        public string CardNumber { get; set; }
        public string ExpMonth { get; set; }
        public string ExpYear { get; set; }
        public string Cvv { get; set; }
        public decimal Amount { get; set; }
    }

    public class OnlinePaymentResultDto
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public string? TransactionId { get; set; }
        public string? RedirectUrl { get; set; } // For 3D secure if applicable
    }
}
