using Microsoft.AspNetCore.Mvc;
using Solicitudes.Api.DTOS;
using Solicitudes.Application.Services;
using Solicitudes.Domain.Enums;

namespace Solicitudes.Api.Controllers
{
    [ApiController]
    [Route("solicitudes")]
    public class SolicitudesController : ControllerBase
    {
        private readonly SolicitudService _service;

        public SolicitudesController(SolicitudService service)
        {
            _service = service;
        }


        [HttpPost]
        public async Task<IActionResult> Crear([FromBody] CrearSolicitudDTO dto)
        {
            var id = await _service.CrearAsync(dto.Description);
            return CreatedAtAction(nameof(Obtener), new { id }, id);

        }

        [HttpGet("{id}")]
        public async Task<ActionResult<SolicitudDTO>> Obtener(Guid id)
        {
            var solicitud = await _service.ObtenerAsync(id);
            if (solicitud == null)
            { 
               return NotFound();
            }
               
            return new SolicitudDTO
                (
                  solicitud.Id,
                  solicitud.FechaCreacion,
                  solicitud.Estado,
                  solicitud.Descripcion
                );

        }

        [HttpPut]
        public async Task<IActionResult> CambiarEstado(Guid id, [FromBody]CambiarEstadoDTO dto)
        {

            await _service.CambiarEstadoAsync(id, dto.Estado);
            return NoContent();
        }

    }
}
