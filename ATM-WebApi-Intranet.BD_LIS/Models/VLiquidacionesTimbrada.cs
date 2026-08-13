using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class VLiquidacionesTimbrada
{
    public string? MedioPago { get; set; }

    public string? NumReferencia { get; set; }

    public string NombreOperador { get; set; } = null!;

    public int IdPersonal { get; set; }

    public string? IdLiquidacion { get; set; }

    public int? NoLiquidacion { get; set; }

    public int IdLiqdir { get; set; }

    public int IdCheque { get; set; }

    public int IdComp { get; set; }

    public decimal? Importe { get; set; }

    public DateTime? Fecha { get; set; }

    public string Departamento { get; set; } = null!;

    public string Categoria { get; set; } = null!;

    public string? Estatus { get; set; }

    public string Status { get; set; } = null!;

    public string NombreArchivo { get; set; } = null!;

    public string Uuid { get; set; } = null!;

    public int IdArea { get; set; }

    public int Accion { get; set; }

    public int IdAgrupacion { get; set; }

    public int? Agrupacion { get; set; }
}
