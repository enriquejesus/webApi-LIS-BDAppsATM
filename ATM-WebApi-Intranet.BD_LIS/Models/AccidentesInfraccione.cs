using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class AccidentesInfraccione
{
    public int IdInfraccion { get; set; }

    public DateTime? Fecha { get; set; }

    public int? IdOperador { get; set; }

    public string? IdUnidad { get; set; }

    public string? IdRemolque { get; set; }

    public decimal? PagoOperador { get; set; }

    public decimal? PagoEmpresa { get; set; }

    public string? Ubicacion { get; set; }

    public string? Causa { get; set; }

    public string? Descripcion { get; set; }

    public string? Referencia { get; set; }

    public DateTime? FechaPago { get; set; }

    public string? Pagada { get; set; }

    public string? DescontarOperador { get; set; }

    public int? IdTipo { get; set; }

    public virtual InfraccionesTipo? IdTipoNavigation { get; set; }
}
