using System.Threading.Tasks;

namespace SchedulerSystem.Infrastructure.Repositories
{
    public interface IQueueService
    {
        Task EnqueueJobAsync(int scheduleId);
    }
}
