using System;
using System.Collections.Generic;

namespace SolicitudInternacion.Models;

public partial class UsuariosReporteActividadesEvidencia
{
    public string IdUsuario { get; set; } = null!;

    public short MesReporte { get; set; }

    public short AñoReporte { get; set; }

    public int IdActividad { get; set; }

    public int IdActividadEvidencia { get; set; }

    public string? NombreEvicencia { get; set; }

    public string? TipoMime { get; set; }

    public DateOnly? FechaCaptura { get; set; }

    public virtual UsuariosReporteActividade UsuariosReporteActividade { get; set; } = null!;
}
