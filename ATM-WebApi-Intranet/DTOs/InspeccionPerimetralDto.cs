namespace ATM_WebApi_Intranet.DTOs
{
    public class InspeccionPerimetralDto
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
        public List<DetalleFallaDto>? DetallesFallas { get; set; }
    }

    public class DetalleFallaDto
    {
        public int IdDetalleFalla { get; set; }
        public int IdInspeccion { get; set; }
        public string? TipoFalla { get; set; }
        public string? UbicacionParte { get; set; }
    }
}
