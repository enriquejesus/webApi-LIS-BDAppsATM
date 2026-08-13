namespace ATM_WebApi_Intranet.DTOs
{
    public class GuardarIngresoRequestDTO
    {
        public bool EsManual { get; set; }
        public string? Ruta { get; set; }
        public string? Cliente { get; set; }
        public string? Producto { get; set; }
        public string? Operador { get; set; }
        public int? IdEstatusViaje { get; set; }
        public string? DescripcionEstatus { get; set; }
        public DateTime? FechaEstatus { get; set; }

        // Datos del guardia que está usando la app
        public int IdPersonalRegistro { get; set; }
        public string NombrePersonalRegistro { get; set; }

        // Unidades que llegaron
        public string? IdTractor { get; set; }
        public string? IdTanque1 { get; set; }
        public string? IdDolly { get; set; }
        public string? IdTanque2 { get; set; }

        // Lista de fallas con sus fotos
        public List<FallaEvidenciaDTO> Fallas { get; set; } = new List<FallaEvidenciaDTO>();
    }

    public class FallaEvidenciaDTO
    {
        public string EconomicoUnidad { get; set; }
        public int IdComponente { get; set; }
        public int IdFalla { get; set; }
        public string? Comentarios { get; set; }
        public string? FotoBase64 { get; set; } // Flutter manda la foto en texto
    }
}
