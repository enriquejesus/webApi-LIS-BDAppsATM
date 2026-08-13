using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoLiquidacionPartidum
{
    public int IdArea { get; set; }

    public int NoLiquidacion { get; set; }

    public int? IdAreaAnt { get; set; }

    public int? NoLiquidacionAnt { get; set; }

    public decimal MontoTarjeta { get; set; }

    public decimal MontoNomina { get; set; }

    public string UsuarioCreacion { get; set; } = null!;

    public DateTime FechaCreacion { get; set; }

    public string UsuarioModificacion { get; set; } = null!;

    public DateTime FechaModificacion { get; set; }

    public int? IdCheque { get; set; }

    public int? IdChequeGasto { get; set; }

    public virtual TraficoLiquidacion TraficoLiquidacion { get; set; } = null!;

    public virtual TraficoLiquidacion? TraficoLiquidacionNavigation { get; set; }
}
