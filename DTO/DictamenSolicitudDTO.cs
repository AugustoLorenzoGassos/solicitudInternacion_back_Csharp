namespace SolicitudInternacion.DTO
{
    public class DictamenSolicitudDto
    {
        public int StatusSolicitud { get; set; }
        public string? Observaciones { get; set; }
        public List<DocumentoStatusDto> Documentos { get; set; } = new();
    }

    public class DocumentoStatusDto
    {
        public int IdSolicitudInternacionDocumento { get; set; } 
        public bool StatusDocumento { get; set; }
    }

}
