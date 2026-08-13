namespace ATM_WebApi_Intranet.DTOs
{
    public class RegistroCreateDTO
    {
        public int IdOpcionPrincipal { get; set; }
        public int IdOpcionSecundaria { get; set; }
        public int IdOpcionTerciaria { get; set; }
        public string Unidad { get; set; } = string.Empty;
        public string CambioEstatus { get; set; } = string.Empty;
        public string Comentario { get; set; } = string.Empty;
        public string Usuario { get; set; } = string.Empty;
        public string? ImgReferencia1 { get; set; }  // Base64
        public DateTime? FechaAcambio { get; set; }
        public int? IdInspeccion { get; set; }
    }
}
