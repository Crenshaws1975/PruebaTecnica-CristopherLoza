using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SALA_CINE.Contexts;
using SALA_CINE.Model;

namespace SALA_CINE.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class peliculasController : ControllerBase
    {
        private readonly PeliculaContext _context;

        public peliculasController(PeliculaContext context)
        {
            _context = context;
        }

        // GET: api/peliculas
        [HttpGet]
        public async Task<ActionResult<IEnumerable<pelicula>>> Getpeliculas()
        {
            return await _context.peliculas.ToListAsync();
        }

        // GET: api/peliculas/5
        [HttpGet("{id}")]
        public async Task<ActionResult<pelicula>> Getpelicula(int id)
        {
            var pelicula = await _context.peliculas.FindAsync(id);

            if (pelicula == null)
            {
                return NotFound();
            }

            return pelicula;
        }

        // PUT: api/peliculas/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> Putpelicula(int id, pelicula pelicula)
        {
            if (id != pelicula.id_pelicula)
            {
                return BadRequest();
            }

            _context.Entry(pelicula).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!peliculaExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/peliculas
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<pelicula>> Postpelicula(pelicula pelicula)
        {
            _context.peliculas.Add(pelicula);
            await _context.SaveChangesAsync();

            return CreatedAtAction("Getpelicula", new { id = pelicula.id_pelicula }, pelicula);
        }

        // DELETE: api/peliculas/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Deletepelicula(int id)
        {
            var pelicula = await _context.peliculas.FindAsync(id);
            if (pelicula == null)
            {
                return NotFound();
            }

            _context.peliculas.Remove(pelicula);
            await _context.SaveChangesAsync();

            return NoContent();
        }
        //BUSCAR POR NOMBRE
        [HttpGet("buscar-por-nombre")]
        public async Task<ActionResult<IEnumerable<pelicula>>> BuscarPorNombre([FromQuery] string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
            {
                return BadRequest("El nombre es requerido.");
            }

            var peliculas = await _context.peliculas
                .Where(p => p.nombre.Contains(nombre) && p.estado == true)
                .ToListAsync();

            return peliculas;
        }
        //BUSCAR POR FECHA
        [HttpGet("buscar-por-fecha")]
        public async Task<ActionResult<IEnumerable<pelicula>>> BuscarPorFechaPublicacion([FromQuery] string fecha)
        {
            if (string.IsNullOrWhiteSpace(fecha) || !DateOnly.TryParse(fecha, out DateOnly fechaPublicacion))
            {
                return BadRequest("Fecha inválida o requerida. Use formato yyyy-MM-dd (ejemplo: 2025-01-05).");
            }

            // fecha_publicacion está en la tabla pelicula_sala_cine (tipo DATE → DateOnly)
            var peliculas = await _context.peliculas
                .Where(p => p.estado == true &&
                            _context.pelicula_sala_cines
                                   .Any(ps => ps.id_pelicula == p.id_pelicula &&
                                              ps.fecha_publicacion == fechaPublicacion &&   // ← ahora ambos son DateOnly
                                              ps.estado == true))
                .ToListAsync();

            return peliculas;
        }
        //BUSCAR POR SALA
        [HttpGet("buscar-por-sala")]
        public async Task<IActionResult> BuscarPorSala([FromQuery] string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
            {
                return BadRequest("El nombre de la sala es requerido.");
            }

            // Buscar sala activa
            var sala = await _context.sala_cines
                .FirstOrDefaultAsync(s => s.nombre.Contains(nombre) && s.estado == true);

            if (sala == null)
            {
                return NotFound("No se encontró ninguna sala activa con ese nombre.");
            }

            // Contar películas asignadas activas a esa sala
            var cantidadPeliculas = await _context.pelicula_sala_cines
                .CountAsync(ps => ps.id_sala == sala.id_sala && ps.estado == true);

            string mensaje;
            if (cantidadPeliculas < 3)
            {
                mensaje = "Sala disponible";
            }
            else if (cantidadPeliculas <= 5)
            {
                mensaje = $"Sala con {cantidadPeliculas} películas asignadas";
            }
            else
            {
                mensaje = "Sala no disponible";
            }

            return Ok(new
            {
                sala = sala.nombre,
                numeroPeliculasAsignadas = cantidadPeliculas,
                mensaje = mensaje
            });
        }

        // SALA DISPONIBLE --->menos de 3 películas
        [HttpGet("sala-menos3-peliculas")]
        public async Task<IActionResult> SalaDisponible([FromQuery] string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                return BadRequest("El nombre de la sala es requerido.");

            var sala = await _context.sala_cines
                .FirstOrDefaultAsync(s => s.nombre.Contains(nombre) && s.estado == true);

            if (sala == null)
                return NotFound("No se encontró ninguna sala activa con ese nombre.");

            var cantidadPeliculas = await _context.pelicula_sala_cines
                .CountAsync(ps => ps.id_sala == sala.id_sala && ps.estado == true);

            if (cantidadPeliculas < 3)
            {
                return Ok(new
                {
                    sala = sala.nombre,
                    numeroPeliculasAsignadas = cantidadPeliculas,
                    mensaje = "Sala disponible"
                });
            }

            return BadRequest("La sala no cumple la condición de disponibilidad.");
        }

        // SALA CON 3 A 5 PELÍCULAS
        [HttpGet("sala-con-3a5-peliculas")]
        public async Task<IActionResult> SalaConPeliculas([FromQuery] string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                return BadRequest("El nombre de la sala es requerido.");

            var sala = await _context.sala_cines
                .FirstOrDefaultAsync(s => s.nombre.Contains(nombre) && s.estado == true);

            if (sala == null)
                return NotFound("No se encontró ninguna sala activa con ese nombre.");

            var cantidadPeliculas = await _context.pelicula_sala_cines
                .CountAsync(ps => ps.id_sala == sala.id_sala && ps.estado == true);

            if (cantidadPeliculas >= 3 && cantidadPeliculas <= 5)
            {
                return Ok(new
                {
                    sala = sala.nombre,
                    numeroPeliculasAsignadas = cantidadPeliculas,
                    mensaje = $"Sala con {cantidadPeliculas} películas asignadas"
                });
            }

            return BadRequest("La sala no cumple la condición (3 a 5 películas).");
        }

        // SALA NO DISPONIBLE (más de 5 películas)
        [HttpGet("sala-mas5-no-disponible")]
        public async Task<IActionResult> SalaNoDisponible([FromQuery] string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                return BadRequest("El nombre de la sala es requerido.");

            var sala = await _context.sala_cines
                .FirstOrDefaultAsync(s => s.nombre.Contains(nombre) && s.estado == true);

            if (sala == null)
                return NotFound("No se encontró ninguna sala activa con ese nombre.");

            var cantidadPeliculas = await _context.pelicula_sala_cines
                .CountAsync(ps => ps.id_sala == sala.id_sala && ps.estado == true);

            if (cantidadPeliculas > 5)
            {
                return Ok(new
                {
                    sala = sala.nombre,
                    numeroPeliculasAsignadas = cantidadPeliculas,
                    mensaje = "Sala no disponible"
                });
            }

            return BadRequest("La sala no cumple la condición de no disponibilidad.");
        }
        private bool peliculaExists(int id)
        {
            return _context.peliculas.Any(e => e.id_pelicula == id);
        }
    }
}
