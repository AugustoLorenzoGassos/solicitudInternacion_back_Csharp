using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SolicitudInternacion.Interfaces;

namespace SolicitudInternacion.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UPP : ControllerBase
    {
        private readonly IUppService _uppService;

        public UPP(IUppService uppService) {
            _uppService = uppService;
        }

        [HttpGet("ObtenerPorClave/{clave}")]
        public async Task<IActionResult> ObtenerPorClave(string clave)
        {
            if (string.IsNullOrWhiteSpace(clave))
                return BadRequest(new { mensaje = "Debe proporcionar una clave UPP/PSG." });

            var upp = await _uppService.BuscarPorClaveAsync(clave.Trim());

            if (upp is null)
                return NotFound(new { mensaje = "Clave UPP/PSG no encontrada." });

            return Ok(upp);
        }
    }
}
