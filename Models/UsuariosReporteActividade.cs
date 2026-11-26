using System;
using System.Collections.Generic;

namespace SolicitudInternacion.Models;

public partial class UsuariosReporteActividade
{
    public string IdUsuario { get; set; } = null!;

    public short MesReporte { get; set; }

    public short AñoReporte { get; set; }

    public int IdActividad { get; set; }

    public string? DescActividad { get; set; }

    public DateOnly? FechaInicioActividad { get; set; }

    public DateOnly? FechaFinActividad { get; set; }

    public DateOnly? FechaCpatura { get; set; }

    public virtual UsuariosReporte UsuariosReporte { get; set; } = null!;

    public virtual ICollection<UsuariosReporteActividadesEvidencia> UsuariosReporteActividadesEvidencia { get; set; } = new List<UsuariosReporteActividadesEvidencia>();
}
