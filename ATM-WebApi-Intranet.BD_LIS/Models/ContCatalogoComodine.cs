using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContCatalogoComodine
{
    public int IdComodin { get; set; }

    public string? ClaveComodin { get; set; }

    public string? NombreComodin { get; set; }

    public string? DescripcionComodin { get; set; }

    public string? EstatusComodin { get; set; }

    public bool? ContActivosfijos { get; set; }

    public bool? ContAlmacen { get; set; }

    public bool? ContBancos { get; set; }

    public bool? ContCaja { get; set; }

    public bool? ContCxp { get; set; }

    public bool? ContTrafico { get; set; }
}
