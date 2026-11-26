namespace SolicitudInternacion.DTO
{
    public class SolicitudInternacionDTO
    {
        public int? idSolicitudInternacion { get; set; }
        public DateOnly? fechaSolicitud { get; set; }
        public string? origen { get; set; }
        public string? destino { get; set; }
        public string? correoElectronico { get; set; }
        public string? numeroCelular { get; set; }
        public short? motivoTraslado { get; set; }
        public string? descMotivoTraslado { get; set; }
        public string? guiaTraslado { get; set; }
        public string? folioReemo { get; set; }
        public short? tipoGanado { get; set; }
        public string? descTipoGanado { get; set; }
        public short? hembrasMovilizar { get; set; }
        public short? machosMovilizar { get; set; }
        public string? marcaVehiculo { get; set; }
        public string? placasVehiculo { get; set; }
        public string? nombreChofer { get; set; }
        public string? puntosVerificacion { get; set; }
        public string? certificadoMovilizacion { get; set; }
        public string? dictamenTb { get; set; }
        public string? dictamenBr { get; set; }
        public string? numeroFlejes { get; set; }
        public string? factura { get; set; }
        public string? marcajeCn { get; set; }
        public DateTime? fechaCaptura { get; set; }
        public int? statusSolicitud { get; set; }
        public string? idUsuario { get; set; }
        public string? nombreSolicitante { get; set; }
        public string? claveUpp { get; set; }
    }
}