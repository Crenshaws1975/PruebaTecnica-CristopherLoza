using Microsoft.EntityFrameworkCore;
using SALA_CINE.Contexts;
using SALA_CINE.Model;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SALA_CINE.Repositories
{
    public class PeliculaSalaCineRepository : IPeliculaSalaCineRepository
    {
        private readonly PeliculaContext _context;

        public PeliculaSalaCineRepository(PeliculaContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<pelicula_sala_cine>> GetAllAsync()
            => await _context.pelicula_sala_cines.ToListAsync();

        public async Task<pelicula_sala_cine?> GetByIdAsync(int id)
            => await _context.pelicula_sala_cines.FindAsync(id);

        public async Task AddAsync(pelicula_sala_cine entity)
        {
            await _context.pelicula_sala_cines.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(pelicula_sala_cine entity)
        {
            _context.pelicula_sala_cines.Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(pelicula_sala_cine entity)
        {
            _context.pelicula_sala_cines.Remove(entity);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> ExistsAsync(int id)
            => await _context.pelicula_sala_cines.AnyAsync(e => e.id_pelicula_sala == id);
    }
}