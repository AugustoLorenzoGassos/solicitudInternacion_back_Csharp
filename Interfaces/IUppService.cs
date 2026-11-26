using SolicitudInternacion.DTO;

namespace SolicitudInternacion.Interfaces
{
    public interface IUppService
    {
        Task<UppDTO?> BuscarPorClaveAsync(string claveUpp);
    }
}
