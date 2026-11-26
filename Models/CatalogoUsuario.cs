using System;
using System.Collections.Generic;

namespace SolicitudInternacion.Models;

public partial class CatalogoUsuario
{
    public string IdUsuario { get; set; } = null!;

    public string? ContraseñaUsuario { get; set; }

    public string? NombreUsuario { get; set; }

    public string? CorreoUsuario { get; set; }

    public string? TelefonoUsuario { get; set; }

    public string? RolUsuario { get; set; }

    public string? StatusUsuario { get; set; }

    public virtual ICollection<ProduccionUpp> ProduccionUpps { get; set; } = new List<ProduccionUpp>();

    public virtual CatalogoUsuariosRol? RolUsuarioNavigation { get; set; }

    public virtual ICollection<SolicitudInternacion> SolicitudInternacions { get; set; } = new List<SolicitudInternacion>();

    public virtual ICollection<TblBitacoraElectronica> TblBitacoraElectronicas { get; set; } = new List<TblBitacoraElectronica>();

    public virtual ICollection<TblRegistroMensual> TblRegistroMensuals { get; set; } = new List<TblRegistroMensual>();

    public virtual ICollection<UsuariosProcesosCarga> UsuariosProcesosCargas { get; set; } = new List<UsuariosProcesosCarga>();

    public virtual ICollection<UsuariosReporte> UsuariosReportes { get; set; } = new List<UsuariosReporte>();
}
