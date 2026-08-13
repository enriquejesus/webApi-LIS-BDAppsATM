using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class CRelacionadosDoc
{
    public int IdAreaDoc { get; set; }

    public int NoDocumento { get; set; }

    public int TipoRelacion { get; set; }

    public int? IdArea { get; set; }

    public int? NoViaje { get; set; }

    public int? IdOperador { get; set; }

    public DateTime FechaRelacion { get; set; }

    public decimal? Cantidad { get; set; }

    public int? IdCaja { get; set; }

    public int TipoContabilizado { get; set; }

    public DateTime? FechaContabilizado { get; set; }

    public string? NoPoliza { get; set; }

    public string? IdIngreso { get; set; }

    public string? NoDocliqcomp { get; set; }

    public decimal? MontoTipoCambioDlls { get; set; }

    public virtual CCaja? IdCajaNavigation { get; set; }
}
