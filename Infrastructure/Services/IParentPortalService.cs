using System.Collections.Generic;
using System.Threading.Tasks;
using Domain.DTOs.Parent;
using Domain.DTOs.Payment;
using Domain.DTOs.Installment;
using Domain.DTOs.Reports;

namespace Infrastructure.Services
{
    public interface IParentPortalService
    {
        Task<ParentDto> GetParentProfileAsync(string portalUserId);
        Task<List<ParentStudentDto>> GetMyChildrenAsync(string portalUserId);
        Task<List<PaymentDto>> GetMyPaymentsAsync(string portalUserId);
        Task<List<InstallmentDto>> GetMyInstallmentsAsync(string portalUserId);
        Task<OnlinePaymentResultDto> PayInstallmentsOnlineAsync(string portalUserId, ProcessOnlinePaymentDto dto);
    }
}
