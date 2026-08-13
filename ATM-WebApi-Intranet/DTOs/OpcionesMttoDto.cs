namespace ATM_WebApi_Intranet.DTOs
{
    public class OpcionPrincipalDto
    {
        public int Id { get; set; }
        public string Opcion { get; set; } = string.Empty;
    }

    public class OpcionSecundariaDto
    {
        public int Id { get; set; }
        public string Descripcion { get; set; } = string.Empty;
    }

    public class OpcionTerciariaDto
    {
        public int Id { get; set; }
        public string Opcion { get; set; } = string.Empty;
    }
}
