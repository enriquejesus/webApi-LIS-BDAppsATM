using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class LlantasRenovado
{
    public string NoEconomico { get; set; } = null!;

    public DateTime Fecha { get; set; }

    public DateTime Hora { get; set; }

    public decimal ProfundidadEntrada { get; set; }

    public decimal ProfundidadSalida { get; set; }

    public string? TipoProfundidad { get; set; }

    public int? KmsAcumulados { get; set; }

    public decimal? CostoRenovado { get; set; }

    public int? NoRenovado { get; set; }

    public int? KmsEntrada { get; set; }

    public string IdMarcaRenovado { get; set; } = null!;

    public int IdModeloRenovado { get; set; }

    public int IdMedidaRenovado { get; set; }

    public int IdProveedor { get; set; }

    public int PisoTerminado { get; set; }

    public int Reparada { get; set; }

    public decimal CostosAcumulados { get; set; }

    public string? ObsRenovado { get; set; }

    public int? Infprovisional { get; set; }

    public string NumFactura { get; set; } = null!;

    public virtual ComprasProveedor IdProveedorNavigation { get; set; } = null!;

    public virtual LlantasMedidasRenovado LlantasMedidasRenovado { get; set; } = null!;

    public virtual Llanta NoEconomicoNavigation { get; set; } = null!;
}
