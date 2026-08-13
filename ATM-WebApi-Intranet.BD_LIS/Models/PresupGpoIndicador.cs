using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class PresupGpoIndicador
{
    public int IdGrupoInd { get; set; }

    public int IdGpoPadre { get; set; }

    public int? IdResponsable { get; set; }

    public int? NivelGrupo { get; set; }

    public string? Descripcion { get; set; }

    public int? Orden { get; set; }

    public string? NumGpoConcepto { get; set; }

    public int? IdGpoRaiz { get; set; }

    public string? Afectacion { get; set; }

    public int? IdRangoCuenta { get; set; }

    public int? IdRangoIni { get; set; }

    public int? IdRangoFin { get; set; }

    public int? GrupoContable { get; set; }

    public virtual PresupGrupo? IdResponsableNavigation { get; set; }

    public virtual ICollection<PresupIndicador> PresupIndicadors { get; set; } = new List<PresupIndicador>();
}
