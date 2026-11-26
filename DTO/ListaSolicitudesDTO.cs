namespace SolicitudInternacion.DTO
{
    public class ListaSolicitudesDTO
    {
        public int? idSolicitudInternacion { get; set; }
        public DateOnly? fechaSolicitud { get; set; }
        public string? origen { get; set; }
        public string? destino { get; set; }
        public string? certificadoMovilizacion { get; set; }
        public string? nombreSolicitante { get; set; }
        public string? DescTipoGanado { get; set; }
        public string? DescMotivoTraslado { get; set; }
        public string? DescStatusSolicitud { get; set; }
        public int? TotalDocumentos { get; set; }

    }
}
