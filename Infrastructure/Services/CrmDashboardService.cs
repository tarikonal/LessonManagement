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
    public class CrmDashboardService : ICrmDashboardService
    {
        private readonly AppDbContext _context;
        private readonly IAgingReportService _agingService;

        public CrmDashboardService(AppDbContext context, IAgingReportService agingService)
        {
            _context = context;
            _agingService = agingService;
        }

        public async Task<CrmDashboardDto> GetDashboardStatsAsync(Guid userId)
        {
            var today = DateTime.UtcNow.Date;
            var startOfMonth = new DateTime(today.Year, today.Month, 1, 0, 0, 0, DateTimeKind.Utc);
            var endOfMonth = startOfMonth.AddMonths(1).AddDays(-1);

            // 1. Core KPIs
            int totalStudents = await _context.Students.CountAsync(s => s.EkleyenKullaniciId == userId);
            
            // For Enrollments, load them
            var enrollments = await _context.Enrollments
                .Include(e => e.Payments)
                .Where(e => e.EkleyenKullaniciId == userId)
                .ToListAsync();

            int activeEnrollments = enrollments.Count;

            // Monthly Revenue (payments completed in the current month)
            var monthlyPayments = await _context.Payments
                .Where(p => p.EkleyenKullaniciId == userId && 
                            p.Status == PaymentStatus.Completed && 
                            p.PaymentDate >= startOfMonth && 
                            p.PaymentDate <= endOfMonth)
                .ToListAsync();
            
            decimal monthlyRevenue = monthlyPayments.Sum(p => p.Amount);

            // Installments query
            var installments = await _context.Installments
                .Include(i => i.PaymentPlan)
                .Where(i => i.PaymentPlan.EkleyenKullaniciId == userId)
                .ToListAsync();

            decimal totalOutstanding = installments.Sum(i => i.Amount - i.PaidAmount);
            decimal overdueAmount = installments
                .Where(i => i.DueDate.Date < today && i.PaidAmount < i.Amount)
                .Sum(i => i.Amount - i.PaidAmount);

            int overdueCount = installments
                .Count(i => i.DueDate.Date < today && i.PaidAmount < i.Amount);

            // Collection Rate
            decimal totalPaid = installments.Sum(i => i.PaidAmount);
            decimal totalBilled = installments.Sum(i => i.Amount);
            decimal collectionRate = totalBilled > 0 ? Math.Round((totalPaid / totalBilled) * 100, 2) : 100;

            // 2. Upcoming Installments (Top 10)
            var upcomingInstallmentEntities = await _context.Installments
                .Include(i => i.PaymentPlan)
                    .ThenInclude(p => p.Enrollment)
                        .ThenInclude(e => e.Student)
                            .ThenInclude(s => s.StudentParents)
                                .ThenInclude(sp => sp.Parent)
                .Include(i => i.PaymentPlan)
                    .ThenInclude(p => p.Enrollment)
                        .ThenInclude(e => e.Lesson)
                .Where(i => i.PaymentPlan.EkleyenKullaniciId == userId && i.PaidAmount < i.Amount && i.DueDate.Date >= today)
                .OrderBy(i => i.DueDate)
                .Take(10)
                .ToListAsync();

            var upcomingInstallments = upcomingInstallmentEntities.Select(i => {
                var student = i.PaymentPlan.Enrollment.Student;
                var parent = student.StudentParents
                    .Where(sp => sp.IsPrimaryContact || sp.IsFinancialResponsible)
                    .Select(sp => sp.Parent)
                    .FirstOrDefault() ?? student.StudentParents.Select(sp => sp.Parent).FirstOrDefault();

                return new UpcomingInstallmentDto
                {
                    InstallmentId = i.Id,
                    InstallmentNumber = i.InstallmentNumber,
                    StudentName = student.Name,
                    LessonName = i.PaymentPlan.Enrollment.Lesson.Name,
                    ParentName = parent != null ? parent.Name : "Veli Atanmamış",
                    ParentPhone = parent != null ? (parent.Phone ?? string.Empty) : string.Empty,
                    Amount = i.Amount - i.PaidAmount,
                    DueDate = i.DueDate
                };
            }).ToList();

            // 3. Aging Summary
            var agingSummary = await _agingService.GetAgingSummaryAsync(userId);

            // 4. Monthly Revenue Chart (Last 6 Months)
            var monthlyRevenueChart = new List<MonthlyRevenueItemDto>();
            for (int i = 5; i >= 0; i--)
            {
                var monthStart = startOfMonth.AddMonths(-i);
                var monthEnd = monthStart.AddMonths(1).AddDays(-1);
                var monthName = monthStart.ToString("MMMM yyyy", new System.Globalization.CultureInfo("tr-TR"));

                var monthPayments = await _context.Payments
                    .Where(p => p.EkleyenKullaniciId == userId && 
                                p.Status == PaymentStatus.Completed && 
                                p.PaymentDate >= monthStart && 
                                p.PaymentDate <= monthEnd)
                    .SumAsync(p => p.Amount);

                monthlyRevenueChart.Add(new MonthlyRevenueItemDto
                {
                    MonthName = monthName,
                    Amount = monthPayments
                });
            }

            return new CrmDashboardDto
            {
                TotalStudents = totalStudents,
                ActiveEnrollments = activeEnrollments,
                MonthlyRevenue = monthlyRevenue,
                TotalOutstanding = totalOutstanding,
                OverdueAmount = overdueAmount,
                OverdueInstallmentCount = overdueCount,
                CollectionRate = collectionRate,
                UpcomingInstallments = upcomingInstallments,
                AgingSummary = agingSummary,
                MonthlyRevenueChart = monthlyRevenueChart
            };
        }
    }
}
