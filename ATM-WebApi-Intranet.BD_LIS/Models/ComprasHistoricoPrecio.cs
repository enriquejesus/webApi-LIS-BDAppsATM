using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ComprasHistoricoPrecio
{
    public int IdProveedor { get; set; }

    public int IdLocalidad { get; set; }

    public string IdInsumo { get; set; } = null!;

    public string EstadoInsumo { get; set; } = null!;

    public DateTime Fecha { get; set; }

    public decimal PrecioAnterior { get; set; }

    public decimal PrecioNuevo { get; set; }

    public string? Observaciones { get; set; }

    public int? IdTipoMoneda { get; set; }

    public decimal? TipoCambio { get; set; }

    public int IdHistoricoPrecio { get; set; }

    public decimal? PrecioCotizacion { get; set; }

    public virtual ComprasProvinsumo? ComprasProvinsumo { get; set; }
}
