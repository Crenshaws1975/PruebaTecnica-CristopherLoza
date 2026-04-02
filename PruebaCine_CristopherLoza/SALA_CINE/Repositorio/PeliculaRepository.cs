using Microsoft.EntityFrameworkCore;
using SALA_CINE.Contexts;
using SALA_CINE.Model;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SALA_CINE.Repositories
{
    public class PeliculaRepository : IPeliculaRepository
    {
        private readonly PeliculaContext _context;

        public PeliculaRepository(PeliculaContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<pelicula>> GetAllAsync()
            => await _context.peliculas.ToListAsync();

        public async Task<pelicula?> GetByIdAsync(int id)
            => await _context.peliculas.FindAsync(id);

        public async Task AddAsync(pelicula pelicula)
        {
            await _context.peliculas.AddAsync(pelicula);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(pelicula pelicula)
        {
            _context.peliculas.Update(pelicula);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(pelicula pelicula)
        {
            _context.peliculas.Remove(pelicula);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> ExistsAsync(int id)
            => await _context.peliculas.AnyAsync(e => e.id_pelicula == id);

        // Métodos específicos
        public async Task<IEnumerable<pelicula>> GetByNombreAsync(string nombre)
            => await _context.peliculas
                .Where(p => p.nombre.Contains(nombre) && p.estado == true)
                .ToListAsync();

        public async Task<IEnumerable<pelicula>> GetByFechaPublicacionAsync(DateOnly fecha)
            => await _context.peliculas
                .Where(p => p.estado == true &&
                            _context.pelicula_sala_cines
                                .Any(ps => ps.id_pelicula == p.id_pelicula &&
                                           ps.fecha_publicacion == fecha &&
                                           ps.estado == true))
                .ToListAsync();

        public async Task<IEnumerable<pelicula>> GetPeliculasBySalaNombreAsync(string nombreSala)
        {
            var sala = await GetSalaByNombreAsync(nombreSala);
            if (sala == null) return new List<pelicula>();

            return await _context.peliculas
                .Where(p => p.estado == true &&
                            _context.pelicula_sala_cines
                                .Any(ps => ps.id_pelicula == p.id_pelicula &&
                                           ps.id_sala == sala.id_sala &&
                                           ps.estado == true))
                .ToListAsync();
        }

        public async Task<int> CountPeliculasBySalaAsync(int idSala)
            => await _context.pelicula_sala_cines
                .CountAsync(ps => ps.id_sala == idSala && ps.estado == true);

        public async Task<sala_cine?> GetSalaByNombreAsync(string nombre)
            => await _context.sala_cines
                .FirstOrDefaultAsync(s => s.nombre.Contains(nombre) && s.estado == true);
    }
}