using SALA_CINE.Model;
using SALA_CINE.Repositories;
using System.Threading.Tasks;

namespace SALA_CINE.Services
{
    public class PeliculaSalaCineService : IPeliculaSalaCineService
    {
        private readonly IPeliculaSalaCineRepository _repository;

        public PeliculaSalaCineService(IPeliculaSalaCineRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<pelicula_sala_cine>> GetAllAsync()
            => await _repository.GetAllAsync();

        public async Task<pelicula_sala_cine?> GetByIdAsync(int id)
            => await _repository.GetByIdAsync(id);

        public async Task AddAsync(pelicula_sala_cine entity)
            => await _repository.AddAsync(entity);

        public async Task UpdateAsync(pelicula_sala_cine entity)
            => await _repository.UpdateAsync(entity);

        public async Task DeleteAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity != null)
                await _repository.DeleteAsync(entity);
        }
    }
}