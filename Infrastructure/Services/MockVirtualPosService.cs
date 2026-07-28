using System;
using System.Threading.Tasks;
using Domain.DTOs.Payment;

namespace Infrastructure.Services
{
    public class MockVirtualPosService : IVirtualPosService
    {
        public Task<OnlinePaymentResultDto> ProcessPaymentAsync(ProcessOnlinePaymentDto paymentDto)
        {
            // Simulate processing latency
            System.Threading.Thread.Sleep(500);

            // Basic validation
            if (string.IsNullOrEmpty(paymentDto.CardNumber) || paymentDto.CardNumber.Length < 16)
            {
                return Task.FromResult(new OnlinePaymentResultDto
                {
                    Success = false,
                    Message = "Geçersiz Kart Numarası"
                });
            }

            if (paymentDto.Amount <= 0)
            {
                return Task.FromResult(new OnlinePaymentResultDto
                {
                    Success = false,
                    Message = "Tutar 0'dan büyük olmalıdır"
                });
            }

            // Return simulated success
            return Task.FromResult(new OnlinePaymentResultDto
            {
                Success = true,
                Message = "İşlem Başarılı",
                TransactionId = "TXN-" + Guid.NewGuid().ToString().Substring(0, 8).ToUpper()
            });
        }
    }
}
