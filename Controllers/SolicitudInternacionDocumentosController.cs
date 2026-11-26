using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;
using SolicitudInternacion.Interfaces;

namespace SolicitudInternacion.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SolicitudInternacionDocumentosController : ControllerBase
    {
        private readonly ISolicitudInternacionDocumentosService _docService;

        public SolicitudInternacionDocumentosController(ISolicitudInternacionDocumentosService docService)
        {
            _docService = docService;
        }

        [HttpGet("Catalogo/{idSolicitud:int}")]
        public async Task<IActionResult> ObtenerCatalogo(int idSolicitud)
        {
            var catalogo = await _docService.ObtenerCatalogoDocumentosDisponiblesAsync(idSolicitud);
            return Ok(catalogo);
        }

        [HttpGet("Cargados/{idSolicitud:int}")]
        public async Task<IActionResult> ObtenerCargados(int idSolicitud)
        {
            var lista = await _docService.ObtenerDocumentosPorSolicitudAsync(idSolicitud);
            return Ok(lista);
        }

        [HttpPost("Subir")]
        public async Task<IActionResult> SubirDocumento(
            [FromForm] IFormFile archivo,
            [FromForm] int idDocumento,
            [FromForm] int idSolicitud,
            [FromForm] string? observaciones)
        {
            try
            {
                await _docService.SubirDocumentoAsync(archivo, idDocumento, idSolicitud, observaciones);
                return Ok(new { mensaje = "Documento guardado exitosamente." });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error interno del servidor: " + ex.Message });
            }
        }

        [HttpGet("obtener-documento/{nombreArchivo}")]
        public IActionResult ObtenerDocumento(string nombreArchivo)
        {
            // Ruta donde el otro proyecto guarda las imágenes
            string rutaBase = @"C:\SEDARPA\Proyectos\solicitudInternacion\wwwroot\uploads";
            string rutaCompleta = Path.Combine(rutaBase, nombreArchivo);

            if (!System.IO.File.Exists(rutaCompleta))
            {
                return NotFound("El archivo no existe.");
            }

            // Obtener el tipo de contenido (image/png, application/pdf, etc.)
            var provider = new FileExtensionContentTypeProvider();
            if (!provider.TryGetContentType(rutaCompleta, out string contentType))
            {
                contentType = "application/octet-stream"; // Valor por defecto si no reconoce la extensión
            }

            byte[] bytesArchivo = System.IO.File.ReadAllBytes(rutaCompleta);

            return File(bytesArchivo, contentType); // O usa un proveedor de tipos MIME
        }
    }
}