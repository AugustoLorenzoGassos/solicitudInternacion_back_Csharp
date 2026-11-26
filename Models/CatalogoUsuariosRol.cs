using System;
using System.Collections.Generic;

namespace SolicitudInternacion.Models;

public partial class CatalogoUsuariosRol
{
    public string RolUsuario { get; set; } = null!;

    public string? DescRolUsuario { get; set; }

    public virtual ICollection<CatalogoUsuario> CatalogoUsuarios { get; set; } = new List<CatalogoUsuario>();
}
