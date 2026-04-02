using Microsoft.AspNetCore.Mvc;
using SALA_CINE.DTOs;
using SALA_CINE.Model;
using SALA_CINE.Services;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SALA_CINE.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class peliculasController : ControllerBase
    {
        private readonly IPeliculaService _peliculaService;

        public peliculasController(IPeliculaService peliculaService)
        {
            _peliculaService = peliculaService;
        }

        // GET: api/peliculas
        [HttpGet]
        public async Task<ActionResult<ApiResponse<IEnumerable<pelicula>>>> Getpeliculas()
        {
            var peliculas = await _peliculaService.GetAllAsync();
            return Ok(ApiResponse<IEnumerable<pelicula>>.SuccessResponse(peliculas, "Lista de películas obtenida correctamente"));
        }

        // GET: api/peliculas/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<pelicula>>> Getpelicula(int id)
        {
            var pelicula = await _peliculaService.GetByIdAsync(id);

            if (pelicula == null)
                return NotFound(ApiResponse<pelicula>.ErrorResponse("Película no encontrada", "El ID proporcionado no existe"));

            return Ok(ApiResponse<pelicula>.SuccessResponse(pelicula));
        }

        // POST: api/peliculas
        [HttpPost]
        public async Task<ActionResult<ApiResponse<pelicula>>> Postpelicula(pelicula pelicula)
        {
            await _peliculaService.AddAsync(pelicula);
            return CreatedAtAction(nameof(Getpelicula), new { id = pelicula.id_pelicula },
                ApiResponse<pelicula>.SuccessResponse(pelicula, "Película creada correctamente"));
        }

        // PUT: api/peliculas/5
        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponse<object>>> Putpelicula(int id, pelicula pelicula)
        {
            if (id != pelicula.id_pelicula)
                return BadRequest(ApiResponse<object>.ErrorResponse("El ID no coincide con la película"));

            await _peliculaService.UpdateAsync(pelicula);
            return Ok(ApiResponse<object>.SuccessResponse(null, "Película actualizada correctamente"));
        }

        // DELETE: api/peliculas/5
        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse<object>>> Deletepelicula(int id)
        {
            await _peliculaService.DeleteAsync(id);
            return Ok(ApiResponse<object>.SuccessResponse(null, "Película eliminada correctamente"));
        }


        [HttpGet("buscar-por-nombre")]
        public async Task<ActionResult<ApiResponse<IEnumerable<pelicula>>>> BuscarPorNombre([FromQuery] string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                return BadRequest(ApiResponse<IEnumerable<pelicula>>.ErrorResponse("El nombre es requerido"));

            var peliculas = await _peliculaService.BuscarPorNombreAsync(nombre);
            return Ok(ApiResponse<IEnumerable<pelicula>>.SuccessResponse(peliculas));
        }

        [HttpGet("buscar-por-fecha")]
        public async Task<ActionResult<ApiResponse<IEnumerable<pelicula>>>> BuscarPorFechaPublicacion([FromQuery] string fecha)
        {
            if (string.IsNullOrWhiteSpace(fecha))
                return BadRequest(ApiResponse<IEnumerable<pelicula>>.ErrorResponse("La fecha es requerida"));

            try
            {
                var peliculas = await _peliculaService.BuscarPorFechaAsync(fecha);
                return Ok(ApiResponse<IEnumerable<pelicula>>.SuccessResponse(peliculas));
            }
            catch (ArgumentException)
            {
                return BadRequest(ApiResponse<IEnumerable<pelicula>>.ErrorResponse("Fecha inválida. Use formato yyyy-MM-dd"));
            }
        }

        [HttpGet("buscar-por-sala")]
        public async Task<ActionResult<ApiResponse<object>>> BuscarPorSala([FromQuery] string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                return BadRequest(ApiResponse<object>.ErrorResponse("El nombre de la sala es requerido"));

            var resultado = await _peliculaService.BuscarPorSalaAsync(nombre);
            return Ok(ApiResponse<object>.SuccessResponse(resultado));
        }
    }
}