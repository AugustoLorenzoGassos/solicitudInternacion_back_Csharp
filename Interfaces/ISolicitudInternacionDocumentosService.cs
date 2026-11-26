using Microsoft.AspNetCore.Http;
using SolicitudInternacion.DTO;

namespace SolicitudInternacion.Interfaces
{
    public interface ISolicitudInternacionDocumentosService
    {
        Task<List<CatalogoDocumentoDto>> ObtenerCatalogoDocumentosDisponiblesAsync(int idSolicitudInternacion);
        Task<bool> SubirDocumentoAsync(IFormFile archivo, int idDocumento, int idSolicitud, string? observaciones);
        Task<List<SolicitudInternacionDocumentosListaDTO>> ObtenerDocumentosPorSolicitudAsync(int idSolicitudInternacion);
    }
}
