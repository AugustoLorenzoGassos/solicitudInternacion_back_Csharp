using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SolicitudInternacion.DTO;
using SolicitudInternacion.Interfaces;
using SolicitudInternacion.Servicios;

namespace SolicitudInternacion.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SolicitudInternacionController : ControllerBase
    {
        private readonly ISolicitudInternacionService _solicitudService;
        private readonly IUppService _uppService;

        public SolicitudInternacionController(ISolicitudInternacionService solicitudService, IUppService uppService)
        {
            _solicitudService = solicitudService;
            _uppService = uppService;
        }

        [HttpGet("ObtenerSolicitud/{id:int}")]
        public async Task<ActionResult<SolicitudInternacionDTO>> ObtenerSolicitudPorId(int id)
        {
            var usuario = HttpContext.Session.GetString("IdUsuario");
            var solicitud = await _solicitudService.ObtenerSolicitudInternacionAsync(id, usuario);

            if (solicitud is null)
            {
                return NotFound(new { mensaje = $"No se encontró la solicitud con ID {id}." });
            }

            return Ok(solicitud);
        }

        [HttpPost]
        public async Task<IActionResult> CrearSolicitud([FromBody] SolicitudInternacionDTO dto)
        {
            if (dto is null)
                return BadRequest(new { mensaje = "Los datos de la solicitud son requeridos." });

            if (string.IsNullOrWhiteSpace(dto.origen) || string.IsNullOrWhiteSpace(dto.destino))
                return BadRequest(new { mensaje = "Las claves UPP/PSG de origen y destino son obligatorias." });

            if (string.IsNullOrWhiteSpace(dto.correoElectronico) && string.IsNullOrWhiteSpace(dto.numeroCelular))
                return BadRequest(new { mensaje = "Debe proporcionar al menos un correo electrónico o un número de celular." });

            var hembras = dto.hembrasMovilizar ?? 0;
            var machos = dto.machosMovilizar ?? 0;
            if (hembras < 0 || machos < 0 || (hembras + machos) <= 0)
                return BadRequest(new { mensaje = "La cantidad de animales a movilizar debe ser mayor a cero." });

            var creada = await _solicitudService.CrearSolicitudAsync(dto);

            return Ok(creada);
        }

        [HttpGet("CerrarTramite/{id:int}")]
        public async Task<IActionResult> CerrarTramite(int id)
        {
            var usuario = HttpContext.Session.GetString("IdUsuario");
            if (usuario == null)
            {
                return NotFound(new { mensaje = "No se tiene una sesión de usaurio activa." });
            }

            var registroSolicitud = await _solicitudService.ObtenerSolicitudInternacionAsync(id,usuario );

            if (registroSolicitud == null)
            {
                return NotFound(new { mensaje = $"No se encontró la solicitud con ID {id}" });
            }

            var registroProductorOrigen = await _uppService.BuscarPorClaveAsync(registroSolicitud.origen!);
            var registroProductorDestino = await _uppService.BuscarPorClaveAsync(registroSolicitud.destino!);

            if (registroProductorOrigen == null || registroProductorDestino == null)
            {
                return NotFound(new { mensaje = "No se encontró la información de la UPP de Origen o Destino asociada a la solicitud." });
            }

            var resultado = new DatosSolicitudDTO
            {
                solicitud = registroSolicitud,
                productor = registroProductorOrigen,
                productorDestino = registroProductorDestino
            };

            return Ok(resultado);
        }

        [HttpGet("CerrarTramitePublico/{id:int}")]
        public async Task<IActionResult> ResumenTramitePublico(int id)
        {
            var registroSolicitud = await _solicitudService.ObtenerDetalleSolicitudSoloLecturaAsync(id);

            if (registroSolicitud == null)
            {
                return NotFound(new { mensaje = $"No se encontró la solicitud con ID {id}" });
            }

            var registroProductorOrigen = await _uppService.BuscarPorClaveAsync(registroSolicitud.origen!);
            var registroProductorDestino = await _uppService.BuscarPorClaveAsync(registroSolicitud.destino!);

            if (registroProductorOrigen == null || registroProductorDestino == null)
            {
                return NotFound(new { mensaje = "No se encontró la información de la UPP de Origen o Destino asociada a la solicitud." });
            }

            var resultado = new DatosSolicitudDTO
            {
                solicitud = registroSolicitud,
                productor = registroProductorOrigen,
                productorDestino = registroProductorDestino
            };

            return Ok(resultado);
        }

        [HttpGet("lista-solicitudes")]
        public async Task<IActionResult> listaSolicitudes(){
            var usuario = HttpContext.Session.GetString("IdUsuario");
            if (usuario == null) {
                return NotFound(new { mensaje = "No se tiene una sesión de usuario activa" });
            }
            var lista = await _solicitudService.ListaSolicitudes(usuario);
            return Ok(lista);
        }

        [HttpPatch("dictaminar/{id}")]
        public async Task<IActionResult> DictaminarSolicitud(int id, [FromBody] DictamenSolicitudDto dto)
        {
            var (encontrada, mensaje) = await _solicitudService.DictaminarSolicitudAsync(id, dto);

            if (!encontrada)
                return NotFound(new { mensaje });

            return Ok(new { mensaje });
        }
    }
}
