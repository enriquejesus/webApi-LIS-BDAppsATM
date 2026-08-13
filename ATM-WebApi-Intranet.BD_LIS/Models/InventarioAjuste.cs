using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class InventarioAjuste
{
    public int IdArea { get; set; }

    public int IdAlmacen { get; set; }

    public int IdVale { get; set; }

    public DateTime? Fecha { get; set; }

    public string? IdIngreso { get; set; }

    public int? IdPersonal { get; set; }

    public int? EdoDoc { get; set; }

    public DateTime? FechaEdoDoc { get; set; }

    public string? Idcr1 { get; set; }

    public string? Idcr2 { get; set; }

    public string? Idcr3 { get; set; }

    public string? Idcr4 { get; set; }

    public string? Idcr5 { get; set; }

    public string? Idcr6 { get; set; }

    public int? Reorden { get; set; }

    public decimal? Iva { get; set; }

    public string? Observaciones { get; set; }

    public string? NoPoliza { get; set; }

    public DateTime? FechaContabilizado { get; set; }

    public decimal? MontoTipoCambioDlls { get; set; }

    public int NoConforme { get; set; }

    public string Motivo { get; set; } = null!;

    public bool PreConteo { get; set; }

    public virtual ICollection<InventarioAjusteDet> InventarioAjusteDets { get; set; } = new List<InventarioAjusteDet>();
}
