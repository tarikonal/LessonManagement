using System;

namespace Domain.DTOs.Installment
{
    public class InstallmentDto
    {
        public Guid Id { get; set; }
        public Guid PaymentPlanId { get; set; }
        public int InstallmentNumber { get; set; }
        public decimal Amount { get; set; }
        public DateTime DueDate { get; set; }
        public decimal PaidAmount { get; set; }
        public DateTime? PaidDate { get; set; }
        public int Status { get; set; } // InstallmentStatus enum index
        public string StudentName { get; set; }
        public string LessonName { get; set; }
        
        public int DaysOverdue
        {
            get
            {
                if (PaidAmount >= Amount) return 0;
                var delay = (DateTime.Now.Date - DueDate.Date).Days;
                return delay > 0 ? delay : 0;
            }
        }

        public Guid? EkleyenKullaniciId { get; set; }
        public DateTime? EklemeTarihi { get; set; }
    }

    public class UpdateInstallmentDto
    {
        public Guid Id { get; set; }
        public decimal Amount { get; set; }
        public DateTime DueDate { get; set; }
        public Guid? GuncelleyenKullaniciId { get; set; }
    }
}
