using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class VLiquidacionesPortimbrar
{
    public int ReferenciaOrigen { get; set; }

    public string? MedioPago { get; set; }

    public string? IdIngreso { get; set; }

    public string? NumReferencia { get; set; }

    public int IdPersonal { get; set; }

    public string NombreOperador { get; set; } = null!;

    public string? Email { get; set; }

    public int? NoLiquidacion { get; set; }

    public string NosDeLiq { get; set; } = null!;

    public int IdLiqdir { get; set; }

    public int IdCheque { get; set; }

    public int IdComp { get; set; }

    public string? IdLiquidacion { get; set; }

    public decimal? Importe { get; set; }

    public DateTime? Fecha { get; set; }

    public string Departamento { get; set; } = null!;

    public string Categoria { get; set; } = null!;

    public string? Estatus { get; set; }

    public int IdArea { get; set; }
}
