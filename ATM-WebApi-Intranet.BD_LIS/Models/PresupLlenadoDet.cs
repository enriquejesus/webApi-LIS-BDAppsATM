using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class PresupLlenadoDet
{
    public int IdPresupuesto { get; set; }

    public int Renglon { get; set; }

    public decimal? Periodo1 { get; set; }

    public int? IdAjuste { get; set; }

    public decimal? Periodo2 { get; set; }

    public int? IdSector { get; set; }

    public decimal? Periodo3 { get; set; }

    public int? IdSbsector { get; set; }

    public decimal? Periodo4 { get; set; }

    public decimal? Periodo5 { get; set; }

    public int? StatusDet { get; set; }

    public decimal? Periodo6 { get; set; }

    public decimal? Periodo7 { get; set; }

    public decimal? Periodo8 { get; set; }

    public decimal? Periodo9 { get; set; }

    public decimal? Periodo10 { get; set; }

    public decimal? Periodo11 { get; set; }

    public decimal? Periodo12 { get; set; }

    public decimal? Periodo13 { get; set; }

    public decimal? Periodo14 { get; set; }

    public decimal? Periodo15 { get; set; }

    public decimal? Periodo16 { get; set; }

    public int? IdIndicador { get; set; }

    public int? IdMetodoPresup { get; set; }

    public virtual PresupAjuste? IdAjusteNavigation { get; set; }

    public virtual PresupIndicador? IdIndicadorNavigation { get; set; }

    public virtual PresupLlenado IdPresupuestoNavigation { get; set; } = null!;
}
