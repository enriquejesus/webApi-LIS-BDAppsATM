namespace ATM_WebApi_Intranet.DTOs
{
    /// <summary>
    /// DTO para la validación de Tráfico de un movimiento
    /// </summary>
    public class ValidacionTraficoRequestDTO
    {
        /// <summary>
        /// ID del movimiento a validar
        /// </summary>
        public int IdMovimiento { get; set; }

        /// <summary>
        /// ¿El incidente era conocido por Tráfico?
        /// </summary>
        public bool IncidenteConocido { get; set; }

        /// <summary>
        /// Comentario breve sobre la validación
        /// </summary>
        public string? ComentarioBreve { get; set; }

        /// <summary>
        /// Evidencia en Base64 (captura de pantalla)
        /// </summary>
        public string? EvidenciaBase64 { get; set; }

        /// <summary>
        /// ID del personal de Tráfico que valida
        /// </summary>
        public int IdPersonalTrafico { get; set; }

        /// <summary>
        /// Nombre del personal de Tráfico que valida
        /// </summary>
        public string NombrePersonalTrafico { get; set; } = null!;
    }
}
