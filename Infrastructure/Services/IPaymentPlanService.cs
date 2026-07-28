using System;
using System.Threading.Tasks;
using Domain.DTOs.PaymentPlan;

namespace Infrastructure.Services
{
    public interface IPaymentPlanService
    {
        Task<PaymentPlanDto> GetPlanByIdAsync(Guid id);
        Task<PaymentPlanDto> GetPlanByEnrollmentIdAsync(Guid enrollmentId);
        Task<PaymentPlanDto> CreatePlanAsync(CreatePaymentPlanDto dto);
        Task<PaymentPlanDto> CreateCustomPlanAsync(CreateCustomPaymentPlanDto dto);
        Task<bool> DeletePlanAsync(Guid id);
    }
}
