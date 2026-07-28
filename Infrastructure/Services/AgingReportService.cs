using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Domain.DTOs.Reports;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services
{
    public class AgingReportService : IAgingReportService
    {
        private readonly AppDbContext _context;

        public AgingReportService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<AgingReportDto>> GetAgingReportAsync(Guid userId)
        {
            // Load all unpaid/partially paid installments with parent relations
            var unpaidInstallments = await _context.Installments
                .Include(i => i.PaymentPlan)
                    .ThenInclude(p => p.Enrollment)
                        .ThenInclude(e => e.Student)
                            .ThenInclude(s => s.StudentParents)
                                .ThenInclude(sp => sp.Parent)
                .Where(i => i.PaymentPlan.EkleyenKullaniciId == userId && i.PaidAmount < i.Amount)
                .ToListAsync();

            var parentAgingDict = new Dictionary<Guid, AgingReportDto>();

            foreach (var inst in unpaidInstallments)
            {
                var enrollment = inst.PaymentPlan.Enrollment;
                var student = enrollment.Student;
                
                // Find financially responsible parent(s)
                var responsibleParents = student.StudentParents
                    .Where(sp => sp.IsFinancialResponsible)
                    .Select(sp => sp.Parent)
                    .ToList();

                // If none marked, take the primary contact(s)
                if (!responsibleParents.Any())
                {
                    responsibleParents = student.StudentParents
                        .Where(sp => sp.IsPrimaryContact)
                        .Select(sp => sp.Parent)
                        .ToList();
                }

                // If still none, take any parent
                if (!responsibleParents.Any())
                {
                    responsibleParents = student.StudentParents
                        .Select(sp => sp.Parent)
                        .ToList();
                }

                // If no parents linked at all, we create a dummy "Öğrenci Kendi Öder" or skip/group as Student
                var parentsToProcess = responsibleParents.Any() 
                    ? responsibleParents 
                    : new List<Parent> { new Parent { Id = Guid.Empty, Name = student.Name + " (Veli Atanmamış)" } };

                foreach (var parent in parentsToProcess)
                {
                    if (!parentAgingDict.TryGetValue(parent.Id, out var reportRow))
                    {
                        reportRow = new AgingReportDto
                        {
                            ParentId = parent.Id,
                            ParentName = parent.Name,
                            Current = 0,
                            Days1_30 = 0,
                            Days31_60 = 0,
                            Days61_90 = 0,
                            Days90Plus = 0,
                            TotalOverdue = 0,
                            TotalOutstanding = 0
                        };
                        parentAgingDict[parent.Id] = reportRow;
                    }

                    decimal unpaidAmount = inst.Amount - inst.PaidAmount;
                    reportRow.TotalOutstanding += unpaidAmount;

                    if (inst.DueDate.Date >= DateTime.Today.Date)
                    {
                        reportRow.Current += unpaidAmount;
                    }
                    else
                    {
                        int delay = (DateTime.Today - inst.DueDate.Date).Days;
                        reportRow.TotalOverdue += unpaidAmount;

                        if (delay <= 30)
                            reportRow.Days1_30 += unpaidAmount;
                        else if (delay <= 60)
                            reportRow.Days31_60 += unpaidAmount;
                        else if (delay <= 90)
                            reportRow.Days61_90 += unpaidAmount;
                        else
                            reportRow.Days90Plus += unpaidAmount;
                    }
                }
            }

            return parentAgingDict.Values.OrderByDescending(r => r.TotalOverdue).ToList();
        }

        public async Task<List<AgingBucketDto>> GetAgingSummaryAsync(Guid userId)
        {
            var report = await GetAgingReportAsync(userId);
            
            var summary = new List<AgingBucketDto>
            {
                new AgingBucketDto { BucketName = "Vadesi Gelmemiş", Amount = report.Sum(r => r.Current), Count = 0 },
                new AgingBucketDto { BucketName = "1-30 Gün Gecikmiş", Amount = report.Sum(r => r.Days1_30), Count = 0 },
                new AgingBucketDto { BucketName = "31-60 Gün Gecikmiş", Amount = report.Sum(r => r.Days31_60), Count = 0 },
                new AgingBucketDto { BucketName = "61-90 Gün Gecikmiş", Amount = report.Sum(r => r.Days61_90), Count = 0 },
                new AgingBucketDto { BucketName = "90+ Gün Gecikmiş", Amount = report.Sum(r => r.Days90Plus), Count = 0 }
            };

            // Count number of parents in each bucket
            foreach (var row in report)
            {
                if (row.Current > 0) summary[0].Count++;
                if (row.Days1_30 > 0) summary[1].Count++;
                if (row.Days31_60 > 0) summary[2].Count++;
                if (row.Days61_90 > 0) summary[3].Count++;
                if (row.Days90Plus > 0) summary[4].Count++;
            }

            return summary;
        }
    }
}
