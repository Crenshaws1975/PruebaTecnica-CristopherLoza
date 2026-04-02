using Microsoft.AspNetCore.Mvc;
using SALA_CINE.DTOs;
using SALA_CINE.Model;
using SALA_CINE.Services;
using System.Threading.Tasks;

namespace SALA_CINE.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class sala_cineController : ControllerBase
    {
        private readonly ISalaCineService _salaService;

        public sala_cineController(ISalaCineService salaService)
        {
            _salaService = salaService;
        }

        // GET: api/sala_cine
        [HttpGet]
        public async Task<ActionResult<ApiResponse<IEnumerable<sala_cine>>>> Getsala_cines()
        {
            var salas = await _salaService.GetAllAsync();
            return Ok(ApiResponse<IEnumerable<sala_cine>>.SuccessResponse(salas, "Lista de salas obtenida correctamente"));
        }

        // GET: api/sala_cine/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<sala_cine>>> Getsala_cine(int id)
        {
            var sala = await _salaService.GetByIdAsync(id);
            return sala == null
                ? NotFound(ApiResponse<sala_cine>.ErrorResponse("Sala no encontrada"))
                : Ok(ApiResponse<sala_cine>.SuccessResponse(sala));
        }

        // PUT: api/sala_cine/5
        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponse<object>>> Putsala_cine(int id, sala_cine sala)
        {
            if (id != sala.id_sala)
                return BadRequest(ApiResponse<object>.ErrorResponse("El ID no coincide"));

            await _salaService.UpdateAsync(sala);
            return Ok(ApiResponse<object>.SuccessResponse(null, "Sala actualizada correctamente"));
        }

        // POST: api/sala_cine
        [HttpPost]
        public async Task<ActionResult<ApiResponse<sala_cine>>> Postsala_cine(sala_cine sala)
        {
            await _salaService.AddAsync(sala);
            return CreatedAtAction(nameof(Getsala_cine), new { id = sala.id_sala },
                ApiResponse<sala_cine>.SuccessResponse(sala, "Sala creada correctamente"));
        }

        // DELETE: api/sala_cine/5
        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse<object>>> Deletesala_cine(int id)
        {
            await _salaService.DeleteAsync(id);
            return Ok(ApiResponse<object>.SuccessResponse(null, "Sala eliminada correctamente"));
        }
    }
}