using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TercerosIngresoCpago
{
    public int IdPago { get; set; }

    public int IdIngreso { get; set; }

    public decimal MontoIngreso { get; set; }

    public decimal MontoIvaIn { get; set; }

    public string? Clasificacion { get; set; }

    public string? DescIngreso { get; set; }

    public string? NumReferencia { get; set; }

    public int Consecutivo { get; set; }

    public decimal MontoRetencion { get; set; }

    public string TipoOrigen { get; set; } = null!;

    public int IdTipoMoneda { get; set; }

    public virtual TercerosIngresoPerm IdIngresoNavigation { get; set; } = null!;

    public virtual TercerosCartaPago IdPagoNavigation { get; set; } = null!;
}
