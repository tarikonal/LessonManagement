using System;
using System.Threading.Tasks;
using Domain.DTOs.Reports;

namespace Infrastructure.Services
{
    public interface ICrmDashboardService
    {
        Task<CrmDashboardDto> GetDashboardStatsAsync(Guid userId);
    }
}
