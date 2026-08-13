using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TercerosFaltante
{
    public int IdFaltante { get; set; }

    public int? IdArea { get; set; }

    public int TipoFaltante { get; set; }

    public int? IdTercero { get; set; }

    public string? NumTercero { get; set; }

    public int? IdPersonal { get; set; }

    public DateTime? Fecha { get; set; }

    public string? NumFaltante { get; set; }

    public string? Estado { get; set; }

    public string? NumGuia { get; set; }

    public int? NoGuia { get; set; }

    public string? Observaciones { get; set; }

    public string? NumReferencia { get; set; }

    public string? SistOrigen { get; set; }

    public string? IdIngreso { get; set; }

    public DateTime? FechaIngreso { get; set; }

    public virtual TercerosTercero? IdTerceroNavigation { get; set; }

    public virtual ICollection<TercerosFaltanteRenglon> TercerosFaltanteRenglons { get; set; } = new List<TercerosFaltanteRenglon>();
}
