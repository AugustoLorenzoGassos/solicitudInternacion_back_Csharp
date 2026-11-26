using Microsoft.EntityFrameworkCore;
using SolicitudInternacion.DTO;
using SolicitudInternacion.Interfaces;
using SolicitudInternacion.Models;

namespace SolicitudInternacion.Servicios
{
    public class UppService: IUppService
    {
        private readonly SedarpaContext _context;

        public UppService(SedarpaContext context)
        {
            _context = context;
        }
        public async Task<UppDTO?> BuscarPorClaveAsync(string claveUpp)
        {
            return await _context.CatalogoProductoresUpps
            .Where(upp => upp.ClaveUpp == claveUpp)
            .Select(upp => new UppDTO
            {
                claveUpp = upp.ClaveUpp,
                nombreProductor = upp.IdProductorNavigation != null ? (upp.IdProductorNavigation.NombreProductor + " " +
                                    upp.IdProductorNavigation.ApellidoPaternoProductor + " " +
                                    upp.IdProductorNavigation.ApellidoMaternoProductor).Trim() : "SIN PRODUCTOR",
                nombrePredio = upp.NombreUpp != null ? upp.NombreUpp.ToUpper() : "SIN NOMBRE DE UPP",
                ubicacion = upp.Ubicacion != null ? upp.Ubicacion.ToUpper() : "SIN DATO",
                nombreMunicipio = upp.CatalogoLocalidade != null && upp.CatalogoLocalidade.ClaveMunicipioNavigation != null ? upp.CatalogoLocalidade.ClaveMunicipioNavigation.NombreMunicipio.ToUpper() : "SIN MUNICIPIO",
                nombreLocalidad = upp.CatalogoLocalidade != null ? upp.CatalogoLocalidade.NombreLocalidad : "SIN LOCALIDAD",
                nombreEstado = _context.CatalogoEntidadesFederativas
                    .Where(e => e.ClaveEstado == upp.ClaveUpp.Substring(0, 2))
                    .Select(e => e.NombreEstado.ToUpper())
                    .FirstOrDefault()!,
                tipoZona = upp.CatalogoLocalidade != null && upp.CatalogoLocalidade.ClaveMunicipioNavigation != null ? upp.CatalogoLocalidade.ClaveMunicipioNavigation.TipoZona : "SIN ZONA",
                tipoEstatus = "SIN DATO"
            })
            .FirstOrDefaultAsync();
        }
    }
}
