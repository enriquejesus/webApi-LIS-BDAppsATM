using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoGuiaOtroPermisionario
{
    public int IdArea { get; set; }

    public int NoGuia { get; set; }

    public int Consecutivo { get; set; }

    public string Descripcion { get; set; } = null!;

    public int IdIngreso { get; set; }

    public string Clasificacion { get; set; } = null!;

    public decimal Monto { get; set; }

    public decimal MontoIva { get; set; }

    public decimal MontoRetencion { get; set; }

    public decimal? Cantidad { get; set; }

    public int IdIva { get; set; }

    public int IdRetencion { get; set; }

    public int IdTipoMoneda { get; set; }

    public string TipoOrigen { get; set; } = null!;

    public int IdTercero { get; set; }

    public int IdRuta { get; set; }

    public virtual TercerosIngresoPerm IdIngresoNavigation { get; set; } = null!;

    public virtual TraficoRutum IdRutaNavigation { get; set; } = null!;

    public virtual TercerosTercero IdTerceroNavigation { get; set; } = null!;
}
