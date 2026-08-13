namespace ATM_WebApi_Intranet.DTOs
{
    public class InspeccionRequestDto
    {
        public int IdInspeccion { get; set; }
        public string? Unidad { get; set; }
        public int NumeroResponsable { get; set; }
        public string? FotoFrontal { get; set; }
        public string? FotoLateralDerecha { get; set; }
        public string? FotoLateralIzquierda { get; set; }
        public string? FotoTrasera { get; set; }
        public string? ComentarioGeneral { get; set; }
        public DateTime FechaRegistro { get; set; }
        public bool Finalizado { get; set; }
        public List<InspeccionDetallesFallaRequestDto>? InspeccionDetallesFallas { get; set; }
    }

    public class InspeccionDetallesFallaRequestDto
    {
        public int IdDetalleFalla { get; set; }
        public int IdInspeccion { get; set; }
        public string? TipoFalla { get; set; }
        public string? UbicacionParte { get; set; }
    }
}
