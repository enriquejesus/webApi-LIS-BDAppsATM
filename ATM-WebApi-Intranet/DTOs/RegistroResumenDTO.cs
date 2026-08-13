namespace ATM_WebApi_Intranet.DTOs
{
    public class RegistroResumenDTO
    {
        public int IdRegistro { get; set; }
        public string Unidad { get; set; } = string.Empty;
        public string CambioEstatus { get; set; } = string.Empty;
        public DateTime FechaRegistro { get; set; }
        public string OpcionTerciariaNombre { get; set; } = string.Empty;
        public string? ImgReferencia1 { get; set; }  // Base64
        public string? ImgReferencia2 { get; set; }  // Base64
        public string Comentario { get; set; } = string.Empty;
        public int ODM { get; set; }
    }
}
