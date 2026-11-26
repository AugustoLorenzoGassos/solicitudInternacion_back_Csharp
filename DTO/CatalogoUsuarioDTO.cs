namespace SolicitudInternacion.DTO
{
    public class CatalogoUsuarioDTO
    {
        public string IdUsuario { get; set; } = null!;

        public string? ContraseñaUsuario { get; set; }

        public string? NombreUsuario { get; set; }

        public string? CorreoUsuario { get; set; }

        public string? TelefonoUsuario { get; set; }

        public string? RolUsuario { get; set; }

        public string? StatusUsuario { get; set; }
    }
}
