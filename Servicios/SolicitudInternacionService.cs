using Microsoft.Identity.Client;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using SolicitudInternacion.DTO;
using SolicitudInternacion.Interfaces;
using SolicitudInternacion.Models;

using EntidadSolicitud = SolicitudInternacion.Models.SolicitudInternacion;
using System.Net.Http.Headers;

namespace SolicitudInternacion.Servicios
{
    public class SolicitudInternacionService:ISolicitudInternacionService
    {
        private readonly SedarpaContext _context;

        public SolicitudInternacionService(SedarpaContext context) {
            _context = context;
        }

        public async Task<SolicitudInternacionDTO> CrearSolicitudAsync(SolicitudInternacionDTO dto)
        {

            /*var claveBuscadaOrigen = (string.IsNullOrWhiteSpace(dto.origen) ? dto.origen : dto.claveUpp)?.Trim().ToUpper();
            var claveBuscadaDestino = (string.IsNullOrWhiteSpace(dto.destino) ? dto.destino : dto.claveUpp)?.Trim().ToUpper();

            // Buscamos el registro en el catálogo para asegurar que exista y obtener la llave exacta
            var uppOrigen = await _context.CatalogoProductoresUpps
                .FirstOrDefaultAsync(u => u.ClaveUpp == claveBuscadaOrigen);
            var uppDestino = await _context.CatalogoProductoresUpps
                .FirstOrDefaultAsync(u => u.ClaveUpp == claveBuscadaDestino);

            if (uppOrigen is null)
            {
                throw new InvalidOperationException($"La clave UPP de origen '{claveBuscadaOrigen}' no existe en el catálogo de productores.");

            }
            if (uppDestino is null)
            {
                throw new InvalidOperationException($"La clave UPP de destino '{claveBuscadaDestino}' no existe en el catálogo de productores.");
            }*/

            var entidad = new EntidadSolicitud
            {
                FechaSolicitud = dto.fechaSolicitud,
                Origen = dto.origen?.Trim().ToUpper(),
                Destino = dto.destino?.Trim().ToUpper(),
                CorreoElectronico = string.IsNullOrWhiteSpace(dto.correoElectronico) ? null : dto.correoElectronico.Trim(),
                NumeroCelular = string.IsNullOrWhiteSpace(dto.numeroCelular) ? null : dto.numeroCelular.Trim(),
                MotivoTraslado = dto.motivoTraslado,
                GuiaTraslado = dto.guiaTraslado?.Trim().ToUpper(),
                FolioReemo = dto.folioReemo?.Trim().ToUpper(),
                TipoGanado = dto.tipoGanado,
                HembrasMovilizar = dto.hembrasMovilizar ?? 0,
                MachosMovilizar = dto.machosMovilizar ?? 0,
                MarcaVehiculo = dto.marcaVehiculo?.Trim().ToUpper(),
                PlacasVehiculo = dto.placasVehiculo?.Trim().ToUpper(),
                NombreChofer = dto.nombreChofer?.Trim().ToUpper(),
                PuntosVerificacion = dto.puntosVerificacion?.Trim().ToUpper(),
                CertificadoMovilizacion = dto.certificadoMovilizacion?.Trim().ToUpper(),
                DictamenTb = dto.dictamenTb?.Trim().ToUpper(),
                DictamenBr = dto.dictamenBr?.Trim().ToUpper(),
                NumeroFlejes = dto.numeroFlejes?.Trim().ToUpper(),
                Factura = dto.factura?.Trim().ToUpper(),
                MarcajeCn = dto.marcajeCn?.Trim().ToUpper(),
                FechaCaptura = DateTime.Now,
                StatusSolicitud = dto.statusSolicitud ?? 1,
                IdUsuario = string.IsNullOrWhiteSpace(dto.idUsuario) ? null : dto.idUsuario.Trim(),
                NombreSolicitante = dto.nombreSolicitante?.Trim().ToUpper(),
                //ClaveUpp = string.IsNullOrWhiteSpace(dto.claveUpp) ? dto.origen?.Trim().ToUpper() : dto.claveUpp.Trim().ToUpper()
            };

            _context.SolicitudInternacions.Add(entidad);
            await _context.SaveChangesAsync();

            dto.idSolicitudInternacion = entidad.IdSolicitudInternacion;
            dto.fechaCaptura = entidad.FechaCaptura;
            dto.statusSolicitud = entidad.StatusSolicitud;

            return dto;
        }

        public async Task<List<ListaSolicitudesDTO>> ListaSolicitudes(string usuario)
        {
            return await _context.SolicitudInternacions
                .Where(s => s.IdUsuario == usuario || s.IdUsuario == null)
                .AsNoTracking()
                .Select(s => new ListaSolicitudesDTO
                {
                    idSolicitudInternacion = s.IdSolicitudInternacion,
                    certificadoMovilizacion = s.CertificadoMovilizacion,
                    fechaSolicitud = s.FechaSolicitud,
                    origen = s.Origen,
                    destino = s.Destino,
                    nombreSolicitante = _context.CatalogoProductoresUpps
                        .Where(u => u.ClaveUpp == s.Origen)
                        .Select(u => $"{u.IdProductorNavigation.NombreProductor} {u.IdProductorNavigation.ApellidoPaternoProductor} {u.IdProductorNavigation.ApellidoMaternoProductor}")
                        .FirstOrDefault(),
                    DescTipoGanado = s.TipoGanado != null ? s.TipoGanadoNavigation.DescTipoGanado : string.Empty ,
                    DescMotivoTraslado = s.MotivoTraslado != null ? s.MotivoTrasladoNavigation.DescMotivoTraslado : string.Empty,
                    DescStatusSolicitud = s.StatusSolicitud != null ? s.StatusSolicitudNavigation.DescStatusSolicitud : string.Empty,
                    TotalDocumentos = s.SolicitudInternacionDocumentos.Count()
                })
                .ToListAsync();
        }

        public async Task<SolicitudInternacionDTO?> ObtenerDetalleSolicitudSoloLecturaAsync(int id)
        {
            return await _context.SolicitudInternacions
                .Where(s => s.IdSolicitudInternacion == id)
                .AsNoTracking()
                .Select(s => new SolicitudInternacionDTO
                {
                    idSolicitudInternacion = s.IdSolicitudInternacion,
                    fechaSolicitud = s.FechaSolicitud,
                    origen = s.Origen,
                    destino = s.Destino,
                    correoElectronico = s.CorreoElectronico,
                    numeroCelular = s.NumeroCelular,
                    motivoTraslado = s.MotivoTraslado,
                    descMotivoTraslado = s.MotivoTrasladoNavigation.DescMotivoTraslado,
                    guiaTraslado = s.GuiaTraslado,
                    folioReemo = s.FolioReemo,
                    tipoGanado = s.TipoGanado,
                    descTipoGanado = s.TipoGanadoNavigation.DescTipoGanado,
                    hembrasMovilizar = s.HembrasMovilizar,
                    machosMovilizar = s.MachosMovilizar,
                    marcaVehiculo = s.MarcaVehiculo,
                    placasVehiculo = s.PlacasVehiculo,
                    nombreChofer = s.NombreChofer,
                    puntosVerificacion = s.PuntosVerificacion,
                    certificadoMovilizacion = s.CertificadoMovilizacion,
                    dictamenTb = s.DictamenTb,
                    dictamenBr = s.DictamenBr,
                    numeroFlejes = s.NumeroFlejes,
                    factura = s.Factura,
                    marcajeCn = s.MarcajeCn,
                    fechaCaptura = s.FechaCaptura,
                    statusSolicitud = s.StatusSolicitud,
                    idUsuario = s.IdUsuario,
                    nombreSolicitante = _context.CatalogoProductoresUpps
                        .Where(u => u.ClaveUpp == s.Origen)
                        .Select(u => $"{u.IdProductorNavigation.NombreProductor} {u.IdProductorNavigation.ApellidoPaternoProductor} {u.IdProductorNavigation.ApellidoMaternoProductor}")
                        .FirstOrDefault()
                })
                .FirstOrDefaultAsync();
        }
        public async Task<SolicitudInternacionDTO?> ObtenerSolicitudInternacionAsync(int id, string usuario)
        {

            var solicitud = await _context.SolicitudInternacions
                    .FirstOrDefaultAsync(s => s.IdSolicitudInternacion == id);

            if (solicitud is null)
            {
                return null;
            }

            // Solo registramos fecha y usuario de apertura la primera vez que se abre
            if (solicitud.StatusSolicitud == 1)
            {
                solicitud.IdUsuario = usuario;
                solicitud.FechaCaptura = DateTime.Now;
                solicitud.StatusSolicitud = 2;
                await _context.SaveChangesAsync();
            }

            return await _context.SolicitudInternacions
                .Where(s => s.IdSolicitudInternacion == id)
                .AsNoTracking()
                .Select(s => new SolicitudInternacionDTO
                {
                    idSolicitudInternacion = s.IdSolicitudInternacion,
                    fechaSolicitud = s.FechaSolicitud,
                    origen = s.Origen,
                    destino = s.Destino,
                    correoElectronico = s.CorreoElectronico,
                    numeroCelular = s.NumeroCelular,
                    motivoTraslado = s.MotivoTraslado,
                    descMotivoTraslado = s.MotivoTrasladoNavigation.DescMotivoTraslado,
                    guiaTraslado = s.GuiaTraslado,
                    folioReemo = s.FolioReemo,
                    tipoGanado = s.TipoGanado,
                    descTipoGanado = s.TipoGanadoNavigation.DescTipoGanado,
                    hembrasMovilizar = s.HembrasMovilizar,
                    machosMovilizar = s.MachosMovilizar,
                    marcaVehiculo = s.MarcaVehiculo,
                    placasVehiculo = s.PlacasVehiculo,
                    nombreChofer = s.NombreChofer,
                    puntosVerificacion = s.PuntosVerificacion,
                    certificadoMovilizacion = s.CertificadoMovilizacion,
                    dictamenTb = s.DictamenTb,
                    dictamenBr = s.DictamenBr,
                    numeroFlejes = s.NumeroFlejes,
                    factura = s.Factura,
                    marcajeCn = s.MarcajeCn,
                    fechaCaptura = s.FechaCaptura,
                    statusSolicitud = s.StatusSolicitud,
                    idUsuario = s.IdUsuario,
                    nombreSolicitante = _context.CatalogoProductoresUpps
                        .Where(u => u.ClaveUpp == s.Origen)
                        .Select(u => $"{u.IdProductorNavigation.NombreProductor} {u.IdProductorNavigation.ApellidoPaternoProductor} {u.IdProductorNavigation.ApellidoMaternoProductor}")
                        .FirstOrDefault()
                })
                .FirstOrDefaultAsync();
        }

        public async Task<(bool Encontrada, string Mensaje)> DictaminarSolicitudAsync(int id, DictamenSolicitudDto dto)
        {
            var solicitud = await _context.SolicitudInternacions.FindAsync(id);
            if (solicitud == null)
                return (false, "Solicitud no encontrada.");

            // 1. Actualizar los 3 campos de la solicitud
            solicitud.StatusSolicitud = dto.StatusSolicitud;
            solicitud.Observaciones = dto.Observaciones;
            solicitud.FechaCierreAtencion = DateTime.Now;

            // 2. Actualizar el status de cada documento asociado en lote
            if (dto.Documentos != null && dto.Documentos.Any())
            {
                var idsDocs = dto.Documentos.Select(d => d.IdSolicitudInternacionDocumento).ToList();
                var docsDb = await _context.SolicitudInternacionDocumentos
                    .Where(d => d.IdSolicitudInternacion == id && idsDocs.Contains(d.IdSolicitudInternacionDocumento))
                    .ToListAsync();

                foreach (var docDb in docsDb)
                {
                    var docDto = dto.Documentos.FirstOrDefault(x => x.IdSolicitudInternacionDocumento == docDb.IdSolicitudInternacionDocumento);
                    if (docDto != null)
                    {
                        docDb.StatusDocumento = docDto.StatusDocumento;
                    }
                }
            }

            await _context.SaveChangesAsync();
            return (true, "Dictamen guardado correctamente.");

        }

    }
}
