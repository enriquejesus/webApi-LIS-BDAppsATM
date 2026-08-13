namespace ATM_WebApi_Intranet.DTOs
{
    public class InformacionCompletaCLS
    {
        public int IdPersonal { get; set; }
        public string? IdGrupo { get; set; }
        public string? Nombre { get; set; }
        public string? Email { get; set; }
        public int IdCategoria { get; set; }
        public string? Descripcion { get; set; }
        public byte[]? FotoPersonal { get; set; }
        public byte[]? FirmaPersonal { get; set; }
    }
}
