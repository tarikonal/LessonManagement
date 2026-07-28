using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Domain.DTOs.Reports;

namespace Infrastructure.Services
{
    public interface IAgingReportService
    {
        Task<List<AgingReportDto>> GetAgingReportAsync(Guid userId);
        Task<List<AgingBucketDto>> GetAgingSummaryAsync(Guid userId);
    }
}
