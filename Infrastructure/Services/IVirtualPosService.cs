using System.Threading.Tasks;
using Domain.DTOs.Payment;

namespace Infrastructure.Services
{
    public interface IVirtualPosService
    {
        Task<OnlinePaymentResultDto> ProcessPaymentAsync(ProcessOnlinePaymentDto paymentDto);
    }
}
