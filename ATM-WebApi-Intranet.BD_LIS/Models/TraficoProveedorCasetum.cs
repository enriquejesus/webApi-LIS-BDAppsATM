using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoProveedorCasetum
{
    public int IdProveedor { get; set; }

    public string? Nombre { get; set; }

    public int? ConcepProv { get; set; }

    public string? NumTercero { get; set; }

    public int? IdTercero { get; set; }

    public decimal? PorcIva { get; set; }

    public int IdCveIave { get; set; }

    public int? ConcepIave { get; set; }

    public int IdIva { get; set; }

    public int IdProvIave { get; set; }

    public int? IdTipoMoneda { get; set; }

    public virtual ComprasTipoMonedum? IdTipoMonedaNavigation { get; set; }

    public virtual ICollection<TraficoCasetum> TraficoCaseta { get; set; } = new List<TraficoCasetum>();

    public virtual ICollection<TraficoFacturaIave> TraficoFacturaIaves { get; set; } = new List<TraficoFacturaIave>();

    public virtual ICollection<TraficoLiquidacionCaSeta> TraficoLiquidacionCaSeta { get; set; } = new List<TraficoLiquidacionCaSeta>();
}
