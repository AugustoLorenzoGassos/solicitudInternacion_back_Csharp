namespace SolicitudInternacion.DTO
{
    public class DatosSolicitudDTO
    {
        public SolicitudInternacionDTO? solicitud { get; set; }
        public UppDTO? productor { get; set; }
        public UppDTO? productorDestino { get; set; }
    }
}