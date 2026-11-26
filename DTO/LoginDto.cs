namespace SolicitudInternacion.DTO
{
    public record LoginDto(string Usuario, string Password);

    public enum EstadoLogin
    {
        Ok = 1,
        UsuarioNoExiste = 2,
        PasswordIncorrecto = 3
    }

    public record ResultadoLoginDto(
        EstadoLogin Estado,
        string Mensaje,
        string? UsuarioId = null,
        string? NombreUsuario = null,
        string? Rol = null,
        string? RolNombre = null
    );
}
