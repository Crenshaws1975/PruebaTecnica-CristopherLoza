using Microsoft.EntityFrameworkCore;
using SALA_CINE.Contexts;
using SALA_CINE.Model;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SALA_CINE.Repositories
{
    public class SalaCineRepository : ISalaCineRepository
    {
        private readonly PeliculaContext _context;

        public SalaCineRepository(PeliculaContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<sala_cine>> GetAllAsync()
            => await _context.sala_cines.ToListAsync();

        public async Task<sala_cine?> GetByIdAsync(int id)
            => await _context.sala_cines.FindAsync(id);

        public async Task AddAsync(sala_cine sala)
        {
            await _context.sala_cines.AddAsync(sala);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(sala_cine sala)
        {
            _context.sala_cines.Update(sala);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(sala_cine sala)
        {
            _context.sala_cines.Remove(sala);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> ExistsAsync(int id)
            => await _context.sala_cines.AnyAsync(e => e.id_sala == id);
    }
}