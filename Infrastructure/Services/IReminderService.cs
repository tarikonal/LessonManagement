using System;
using System.Threading.Tasks;

namespace Infrastructure.Services
{
    public interface IReminderService
    {
        Task<int> SendOverdueRemindersAsync(Guid userId);
    }
}
