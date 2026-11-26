using SolicitudInternacion.DTO;

namespace SolicitudInternacion.Interfaces
{
    public interface IUsuarioService
    {
        Task<ResultadoLoginDto> ValidarUsuarioAsync(LoginDto dto);
    }
}
