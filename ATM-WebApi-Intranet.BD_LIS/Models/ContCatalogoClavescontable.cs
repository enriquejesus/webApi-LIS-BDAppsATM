using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContCatalogoClavescontable
{
    public int IdClave { get; set; }

    public string? NombreClave { get; set; }

    public string? DescripcionClavecontable { get; set; }

    public string? EstatusClave { get; set; }

    public bool? ContActivosfijos { get; set; }

    public bool? ContAlmacen { get; set; }

    public bool? ContBancos { get; set; }

    public bool? ContCaja { get; set; }

    public bool? ContCxp { get; set; }

    public bool? ContTrafico { get; set; }
}
