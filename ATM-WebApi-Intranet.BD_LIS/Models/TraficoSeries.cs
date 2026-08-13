using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoSeries
{
    public int IdSerie { get; set; }

    public int IdArea { get; set; }

    public string NumSerie { get; set; } = null!;

    public int TipoDoc { get; set; }

    public int ConsecSerie { get; set; }

    public string Consecutivo { get; set; } = null!;

    public int TipoFacturacion { get; set; }

    public int IdPlaza { get; set; }

    public int? IdCompania { get; set; }

    public string? Cp { get; set; }

    public int IdVersionCfdi { get; set; }

    public int DifHorario { get; set; }

    public string Estatus { get; set; } = null!;

    public int? IdSucursal { get; set; }

    public virtual Companium? IdCompaniaNavigation { get; set; }

    public virtual SatVersionCfdi IdVersionCfdiNavigation { get; set; } = null!;

    public virtual ICollection<TraficoNotaCreditog> TraficoNotaCreditogs { get; set; } = new List<TraficoNotaCreditog>();
}
