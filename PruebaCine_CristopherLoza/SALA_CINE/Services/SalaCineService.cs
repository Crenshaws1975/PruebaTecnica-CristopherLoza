using SALA_CINE.Model;
using SALA_CINE.Repositories;
using System.Threading.Tasks;

namespace SALA_CINE.Services
{
    public class SalaCineService : ISalaCineService
    {
        private readonly ISalaCineRepository _repository;

        public SalaCineService(ISalaCineRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<sala_cine>> GetAllAsync()
            => await _repository.GetAllAsync();

        public async Task<sala_cine?> GetByIdAsync(int id)
            => await _repository.GetByIdAsync(id);

        public async Task AddAsync(sala_cine sala)
            => await _repository.AddAsync(sala);

        public async Task UpdateAsync(sala_cine sala)
            => await _repository.UpdateAsync(sala);

        public async Task DeleteAsync(int id)
        {
            var sala = await _repository.GetByIdAsync(id);
            if (sala != null)
                await _repository.DeleteAsync(sala);
        }
    }
}