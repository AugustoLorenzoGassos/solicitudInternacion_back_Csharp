using Microsoft.EntityFrameworkCore;
using BCrypt.Net;
using SolicitudInternacion.Models;
using SolicitudInternacion.DTO;
using SolicitudInternacion.Interfaces;

namespace SolicitudInternacion.Servicios
{
    public class UsuarioService : IUsuarioService
    {
        private readonly SedarpaContext _context;

        public UsuarioService(SedarpaContext context)
        {
            _context = context;
        }

        public async Task<ResultadoLoginDto> ValidarUsuarioAsync(LoginDto dto)
        {
            var idusuario = dto.Usuario.Trim();

            var usuario = await _context.CatalogoUsuarios
                .AsNoTracking()
                .Include(r=>r.RolUsuarioNavigation)
                .FirstOrDefaultAsync(u => u.IdUsuario == idusuario);

            if (usuario == null)
            {
                return new ResultadoLoginDto(
                    EstadoLogin.UsuarioNoExiste,"El usuario no se encuentra registrado.");
            }

            bool passwordValido = BCrypt.Net.BCrypt.Verify(dto.Password, usuario.ContraseñaUsuario);
            if (!passwordValido)
            {
                return new ResultadoLoginDto(
                    EstadoLogin.PasswordIncorrecto,
                    "La contraseña ingresada es incorrecta."
                );
            }

            return new ResultadoLoginDto(
                            EstadoLogin.Ok,
                            "Inicio de sesión exitoso.",
                            usuario.IdUsuario,
                            usuario.NombreUsuario,
                            usuario.RolUsuario,
                            usuario.RolUsuarioNavigation?.DescRolUsuario
                        );
        }
    }
}
