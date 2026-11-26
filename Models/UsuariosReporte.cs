using System;
using System.Collections.Generic;

namespace SolicitudInternacion.Models;

public partial class UsuariosReporte
{
    public string IdUsuario { get; set; } = null!;

    public short MesReporte { get; set; }

    public short AñoReporte { get; set; }

    public DateTime? FrechaAperturaReporte { get; set; }

    public short? StatusReporte { get; set; }

    public virtual CatalogoUsuario IdUsuarioNavigation { get; set; } = null!;

    public virtual ICollection<UsuariosReporteActividade> UsuariosReporteActividades { get; set; } = new List<UsuariosReporteActividade>();
}
