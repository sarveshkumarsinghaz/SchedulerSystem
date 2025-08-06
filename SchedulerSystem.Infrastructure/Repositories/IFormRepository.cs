using System.Collections.Generic;
using System.Threading.Tasks;
using SchedulerSystem.Core.Entities;

namespace SchedulerSystem.Infrastructure.Repositories
{
    public interface IFormRepository
    {
        Task<List<Form>> GetAllFormsAsync();
        Task<Form> GetFormByIdAsync(int id);
        Task<Form> CreateFormAsync(Form form);
        Task<Form> UpdateFormAsync(Form form);
        Task DeleteFormAsync(int id);
    }
}
