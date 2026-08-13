using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_241.Models;

public partial class ConfiguracionesMtto
{
    public int IdConfig { get; set; }

    public string TipoConfig { get; set; } = null!;

    public string? IdTractor { get; set; }

    public string? IdTanque1 { get; set; }

    public string? IdDolly { get; set; }

    public string? IdTanque2 { get; set; }

    public DateTime FechaActualizacion { get; set; }

    public int IdUsuario { get; set; }

    public bool EstaActiva { get; set; }

    public virtual ICollection<ActivosMtto> ActivosMttos { get; set; } = new List<ActivosMtto>();
}
