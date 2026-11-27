using SolicitudInternacion.DTO;

namespace SolicitudInternacion.Interfaces
{
    public interface ISolicitudInternacionService
    {
        Task<SolicitudInternacionDTO> CrearSolicitudAsync(SolicitudInternacionDTO dto);
        Task<SolicitudInternacionDTO?> ObtenerDetalleSolicitudSoloLecturaAsync(int id);
        Task<SolicitudInternacionDTO?> ObtenerSolicitudInternacionAsync(int id, string usuario);
        Task<List<ListaSolicitudesDTO>> ListaSolicitudes(string usuario);
        Task<(bool Encontrada, string Mensaje)> DictaminarSolicitudAsync(int id, DictamenSolicitudDto dto);
    }
}
