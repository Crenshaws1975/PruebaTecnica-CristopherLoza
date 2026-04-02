using SALA_CINE.Model;
using SALA_CINE.Repositories;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SALA_CINE.Services
{
    public class PeliculaService : IPeliculaService
    {
        private readonly IPeliculaRepository _repository;

        public PeliculaService(IPeliculaRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<pelicula>> GetAllAsync()
            => await _repository.GetAllAsync();

        public async Task<pelicula?> GetByIdAsync(int id)
            => await _repository.GetByIdAsync(id);

        public async Task AddAsync(pelicula pelicula)
            => await _repository.AddAsync(pelicula);

        public async Task UpdateAsync(pelicula pelicula)
            => await _repository.UpdateAsync(pelicula);

        public async Task DeleteAsync(int id)
        {
            var pelicula = await _repository.GetByIdAsync(id);
            if (pelicula != null)
                await _repository.DeleteAsync(pelicula);
        }

        public async Task<IEnumerable<pelicula>> BuscarPorNombreAsync(string nombre)
            => await _repository.GetByNombreAsync(nombre);

        public async Task<IEnumerable<pelicula>> BuscarPorFechaAsync(string fecha)
        {
            if (string.IsNullOrWhiteSpace(fecha) || !DateOnly.TryParse(fecha, out DateOnly fechaPublicacion))
                throw new ArgumentException("Fecha inválida. Use formato yyyy-MM-dd");

            return await _repository.GetByFechaPublicacionAsync(fechaPublicacion);
        }

        public async Task<object> BuscarPorSalaAsync(string nombre)
        {
            var sala = await _repository.GetSalaByNombreAsync(nombre);
            if (sala == null)
                return new { mensaje = "No se encontró ninguna sala activa con ese nombre." };

            var cantidad = await _repository.CountPeliculasBySalaAsync(sala.id_sala);

            string mensaje = cantidad < 3 ? "Sala disponible" :
                             cantidad <= 5 ? $"Sala con {cantidad} películas asignadas" :
                             "Sala no disponible";

            return new
            {
                sala = sala.nombre,
                numeroPeliculasAsignadas = cantidad,
                mensaje
            };
        }

        public async Task<object> SalaMenos3PeliculasAsync(string nombre)
        {
            var resultado = await BuscarPorSalaAsync(nombre);
            if (resultado is { } res && res.GetType().GetProperty("mensaje")?.GetValue(res)?.ToString() == "Sala disponible")
                return resultado;

            return new { mensaje = "La sala no cumple la condición de disponibilidad (< 3 películas)." };
        }

        public async Task<object> SalaCon3a5PeliculasAsync(string nombre)
        {
            var resultado = await BuscarPorSalaAsync(nombre);
            if (resultado is { } res && res.GetType().GetProperty("mensaje")?.GetValue(res)?.ToString()?.Contains("con") == true)
                return resultado;

            return new { mensaje = "La sala no cumple la condición (3 a 5 películas)." };
        }

        public async Task<object> SalaMas5NoDisponibleAsync(string nombre)
        {
            var resultado = await BuscarPorSalaAsync(nombre);
            if (resultado is { } res && res.GetType().GetProperty("mensaje")?.GetValue(res)?.ToString() == "Sala no disponible")
                return resultado;

            return new { mensaje = "La sala no cumple la condición de no disponibilidad (> 5 películas)." };
        }
    }
}