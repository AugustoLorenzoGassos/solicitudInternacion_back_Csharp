using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.EntityFrameworkCore;
using System.Net.Mime;
using System.IO;
using SolicitudInternacion.DTO;
using SolicitudInternacion.Interfaces;
using SolicitudInternacion.Models;

namespace SolicitudInternacion.Servicios
{
    public class SolicitudInternacionDocumentosService : ISolicitudInternacionDocumentosService
    {
        private readonly SedarpaContext _context;
        private readonly IWebHostEnvironment _env;
        private static readonly string[] ExtensionesPermitidas = { ".jpg", ".jpeg", ".png", ".pdf" };

        public SolicitudInternacionDocumentosService(SedarpaContext context, IWebHostEnvironment env, IConfiguration configuration)
        {
            _context = context;
            _env = env;
            _rutaExpedientes = configuration["AlmacenamientoDocumentos:RutaExpedientes"]
                ?? throw new InvalidOperationException("Falta configurar AlmacenamientoDocumentos:RutaExpedientes en appsettings.json.");

        }
        private readonly string _rutaExpedientes;

        public async Task<List<CatalogoDocumentoDto>> ObtenerCatalogoDocumentosDisponiblesAsync(int idSolicitudInternacion)
        {
            // IDs de documentos que ya fueron cargados para esta solicitud
            var idsCargados = await _context.SolicitudInternacionDocumentos
                .Where(d => d.IdSolicitudInternacion == idSolicitudInternacion && d.IdDocumento != null)
                .Select(d => d.IdDocumento!.Value)
                .ToListAsync();

            // Devuelve los que faltan por subir (ajusta el nombre de propiedad si difiere en tu CatalogoDocumento.cs)
            return await _context.CatalogoDocumentos
                .Where(c => !idsCargados.Contains(c.IdDocumento))
                .AsNoTracking()
                .Select(c => new CatalogoDocumentoDto
                {
                    IdDocumento = c.IdDocumento,
                    DescDocumento = c.DescDocumento
                })
                .ToListAsync();
        }

        public async Task<bool> SubirDocumentoAsync(IFormFile archivo, int idDocumento, int idSolicitud, string? observaciones)
        {
            if (archivo == null || archivo.Length == 0)
                throw new InvalidOperationException("Debe seleccionar un archivo válido.");

            var extension = Path.GetExtension(archivo.FileName).ToLowerInvariant();
            if (!ExtensionesPermitidas.Contains(extension))
                throw new InvalidOperationException("Formato no permitido. Solo se aceptan .jpg, .jpeg, .png y .pdf.");

            var solicitudExiste = await _context.SolicitudInternacions
                .AnyAsync(s => s.IdSolicitudInternacion == idSolicitud);
            if (!solicitudExiste)
                throw new InvalidOperationException($"No existe la solicitud con ID {idSolicitud}.");

            // Buscamos el documento en el catálogo para obtener su nombre corto
            var docCatalogo = await _context.CatalogoDocumentos
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.IdDocumento == idDocumento);

            if (docCatalogo == null)
                throw new InvalidOperationException($"No existe el tipo de documento con ID {idDocumento} en el catálogo.");

            // Ajusta 'NombreCorto' al nombre exacto de la propiedad en tu CatalogoDocumento.cs (ej. NombreCorto o DescDocumento)
            var nombreCorto = (docCatalogo.DescDocumentoCorto ?? docCatalogo.DescDocumento ?? "Documento")
                .Trim()
                .Replace(" ", "");

            // Carpeta física: wwwroot/documentos_solicitudes/{idSolicitud}
            //var carpetaDestino = _env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
            //var carpetaDestino = Path.Combine(webRoot, "documentos_solicitudes", idSolicitud.ToString());
            //Directory.CreateDirectory(carpetaDestino);
            
            Directory.CreateDirectory(_rutaExpedientes);
            var nombreArchivoFisico = $"{idSolicitud}_{nombreCorto}{extension}";
            var rutaCompleta = Path.Combine(_rutaExpedientes, nombreArchivoFisico);

            await using (var stream = new FileStream(rutaCompleta, FileMode.Create))
            {
                await archivo.CopyToAsync(stream);
            }

            var entidad = new SolicitudInternacionDocumento
            {
                IdSolicitudInternacion = idSolicitud,
                IdDocumento = idDocumento,
                NombreDocumento = nombreArchivoFisico,
                Observaciones = string.IsNullOrWhiteSpace(observaciones) ? null : observaciones.Trim(),
                FechaCarga = DateTime.Now,
                TipoMime = archivo.ContentType,
                StatusDocumento = true
            };

            _context.SolicitudInternacionDocumentos.Add(entidad);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<SolicitudInternacionDocumentosListaDTO>> ObtenerDocumentosPorSolicitudAsync(int idSolicitudInternacion)
        {
            return await _context.SolicitudInternacionDocumentos
                .Where(d => d.IdSolicitudInternacion == idSolicitudInternacion)
                .AsNoTracking()
                .Select(d => new SolicitudInternacionDocumentosListaDTO
                {
                    IdSolicitudInternacionDocumento = d.IdSolicitudInternacionDocumento,
                    IdDocumento = d.IdDocumento,
                    NombreDocumento = d.NombreDocumento,
                    TipoMime = d.TipoMime,
                    Observaciones = d.Observaciones,
                    tipoDocumento = d.IdDocumentoNavigation != null
                        ? d.IdDocumentoNavigation.DescDocumento
                        : "DOCUMENTO NO IDENTIFICADO",
                    FechaCarga = d.FechaCarga,
                    StatusDocumento = d.StatusDocumento
                })
                .ToListAsync();
        }

    }
}