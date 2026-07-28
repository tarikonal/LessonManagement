using System;
using System.Collections.Generic;

namespace Domain.DTOs.Reports
{
    public class CrmDashboardDto
    {
        public int TotalStudents { get; set; }
        public int ActiveEnrollments { get; set; }
        public decimal MonthlyRevenue { get; set; }
        public decimal TotalOutstanding { get; set; }
        public decimal OverdueAmount { get; set; }
        public int OverdueInstallmentCount { get; set; }
        public decimal CollectionRate { get; set; } // (Paid / (Paid + Unpaid)) * 100

        public List<UpcomingInstallmentDto> UpcomingInstallments { get; set; } = new List<UpcomingInstallmentDto>();
        public List<AgingBucketDto> AgingSummary { get; set; } = new List<AgingBucketDto>();
        public List<MonthlyRevenueItemDto> MonthlyRevenueChart { get; set; } = new List<MonthlyRevenueItemDto>();
    }

    public class UpcomingInstallmentDto
    {
        public Guid InstallmentId { get; set; }
        public int InstallmentNumber { get; set; }
        public string StudentName { get; set; }
        public string LessonName { get; set; }
        public string ParentName { get; set; }
        public string ParentPhone { get; set; }
        public decimal Amount { get; set; }
        public DateTime DueDate { get; set; }
    }

    public class AgingBucketDto
    {
        public string BucketName { get; set; } // e.g. "Current", "1-30 Days", "31-60 Days", "61-90 Days", "90+ Days"
        public decimal Amount { get; set; }
        public int Count { get; set; }
    }

    public class MonthlyRevenueItemDto
    {
        public string MonthName { get; set; } // e.g. "May 2026"
        public decimal Amount { get; set; }
    }

    public class AgingReportDto
    {
        public Guid ParentId { get; set; }
        public string ParentName { get; set; }
        public decimal Current { get; set; }
        public decimal Days1_30 { get; set; }
        public decimal Days31_60 { get; set; }
        public decimal Days61_90 { get; set; }
        public decimal Days90Plus { get; set; }
        public decimal TotalOverdue { get; set; }
        public decimal TotalOutstanding { get; set; }
    }
}
