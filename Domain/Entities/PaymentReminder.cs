using System;
using Domain.Enums;

namespace Domain.Entities
{
    public class PaymentReminder : BaseEntity
    {
        public Guid InstallmentId { get; set; }
        public Installment Installment { get; set; }

        public DateTime SentDate { get; set; } = DateTime.Now;
        public ReminderChannel Channel { get; set; }
        public string Status { get; set; } // e.g. Sent, Failed
        public string Message { get; set; }
    }
}
