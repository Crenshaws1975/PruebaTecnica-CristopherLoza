using SALA_CINE.Model;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SALA_CINE.Repositories
{
    public interface ISalaCineRepository
    {
        Task<IEnumerable<sala_cine>> GetAllAsync();
        Task<sala_cine?> GetByIdAsync(int id);
        Task AddAsync(sala_cine sala);
        Task UpdateAsync(sala_cine sala);
        Task DeleteAsync(sala_cine sala);
        Task<bool> ExistsAsync(int id);
    }
}