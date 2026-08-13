using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class SatTasaCuotum
{
    public int IdTasaCuota { get; set; }

    public int IdTipoFactor { get; set; }

    public int IdImpuesto { get; set; }

    public decimal ValorMaximo { get; set; }

    public bool Activo { get; set; }

    public virtual SatImpuesto IdImpuestoNavigation { get; set; } = null!;

    public virtual SatTipoFactor IdTipoFactorNavigation { get; set; } = null!;
}
