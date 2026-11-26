using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SolicitudInternacion.Interfaces;
using SolicitudInternacion.Servicios;
using SolicitudInternacion.Models;
using SolicitudInternacion.DTO;

namespace SolicitudInternacion.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuarioController : ControllerBase
    {
        private readonly IUsuarioService _usuarioService;

        public UsuarioController(IUsuarioService usuarioService ) {
            _usuarioService = usuarioService;
        }

        [HttpPost("validar-usuario")]
        public async Task<IActionResult> validarUsuario([FromBody] LoginDto dto) {

            if (string.IsNullOrWhiteSpace(dto.Usuario) || string.IsNullOrWhiteSpace(dto.Password))
            {
                return BadRequest(new
                {
                    estado = 0,
                    mensaje = "Debe proporcionar un usuario y contraseña para poder iniciar la sesión."
                });
            }

            var resultado = await _usuarioService.ValidarUsuarioAsync(dto);

            if (resultado.Estado == EstadoLogin.Ok)
            {
                HttpContext.Session.SetString("IdUsuario", dto.Usuario);
            }

            return resultado.Estado switch
            {
                EstadoLogin.Ok => Ok(resultado),
                EstadoLogin.PasswordIncorrecto => Unauthorized(resultado),
                EstadoLogin.UsuarioNoExiste => NotFound(resultado),
                _ => BadRequest(resultado)
            };

        }

    }
}
