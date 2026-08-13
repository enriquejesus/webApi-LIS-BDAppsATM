namespace ATM_WebApi_Intranet.DTOs
{
    /// <summary>
    /// DTO para el registro de Mantenimiento de un movimiento
    /// </summary>
    public class MantenimientoRequestDTO
    {
        /// <summary>
        /// ID del movimiento a procesar
        /// </summary>
        public int IdMovimiento { get; set; }

        /// <summary>
        /// ID de la opción de mantenimiento seleccionada (catálogo)
        /// </summary>
        public int IdOpcionMantenimiento { get; set; }

        /// <summary>
        /// Comentario sobre el mantenimiento
        /// </summary>
        public string? Comentario { get; set; }

        /// <summary>
        /// Costo de la pieza (si aplica)
        /// </summary>
        public decimal CostoPieza { get; set; }

        /// <summary>
        /// ¿Es atribuible a la operación?
        /// </summary>
        public bool AtribuibleOperacion { get; set; }

        /// <summary>
        /// Costo total del mantenimiento
        /// </summary>
        public decimal CostoTotal { get; set; }

        /// <summary>
        /// ID del personal de Mantenimiento
        /// </summary>
        public int IdPersonalMantenimiento { get; set; }

        /// <summary>
        /// Nombre del personal de Mantenimiento
        /// </summary>
        public string NombrePersonalMantenimiento { get; set; } = null!;

        /// <summary>
        /// Evidencia en Base64 (foto de la reparación)
        /// </summary>
        public string? EvidenciaBase64 { get; set; }
    }
}
