using Microsoft.AspNetCore.Mvc;
using SALA_CINE.DTOs;
using SALA_CINE.Model;
using SALA_CINE.Services;
using System.Threading.Tasks;

namespace SALA_CINE.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class pelicula_sala_cineController : ControllerBase
    {
        private readonly IPeliculaSalaCineService _service;

        public pelicula_sala_cineController(IPeliculaSalaCineService service)
        {
            _service = service;
        }

        // GET: api/pelicula_sala_cine
        [HttpGet]
        public async Task<ActionResult<ApiResponse<IEnumerable<pelicula_sala_cine>>>> Getpelicula_sala_cines()
        {
            var asignaciones = await _service.GetAllAsync();
            return Ok(ApiResponse<IEnumerable<pelicula_sala_cine>>.SuccessResponse(asignaciones, "Lista de asignaciones obtenida correctamente"));
        }

        // GET: api/pelicula_sala_cine/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<pelicula_sala_cine>>> Getpelicula_sala_cine(int id)
        {
            var entity = await _service.GetByIdAsync(id);
            return entity == null
                ? NotFound(ApiResponse<pelicula_sala_cine>.ErrorResponse("Asignación no encontrada"))
                : Ok(ApiResponse<pelicula_sala_cine>.SuccessResponse(entity));
        }

        // PUT: api/pelicula_sala_cine/5
        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponse<object>>> Putpelicula_sala_cine(int id, pelicula_sala_cine entity)
        {
            if (id != entity.id_pelicula_sala)
                return BadRequest(ApiResponse<object>.ErrorResponse("El ID no coincide"));

            await _service.UpdateAsync(entity);
            return Ok(ApiResponse<object>.SuccessResponse(null, "Asignación actualizada correctamente"));
        }

        // POST: api/pelicula_sala_cine
        [HttpPost]
        public async Task<ActionResult<ApiResponse<pelicula_sala_cine>>> Postpelicula_sala_cine(pelicula_sala_cine entity)
        {
            await _service.AddAsync(entity);
            return CreatedAtAction(nameof(Getpelicula_sala_cine), new { id = entity.id_pelicula_sala },
                ApiResponse<pelicula_sala_cine>.SuccessResponse(entity, "Asignación creada correctamente"));
        }

        // DELETE: api/pelicula_sala_cine/5
        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse<object>>> Deletepelicula_sala_cine(int id)
        {
            await _service.DeleteAsync(id);
            return Ok(ApiResponse<object>.SuccessResponse(null, "Asignación eliminada correctamente"));
        }
    }
}