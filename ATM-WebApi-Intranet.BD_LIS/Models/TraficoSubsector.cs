using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoSubsector
{
    public int? IdSector { get; set; }

    public int IdSubsector { get; set; }

    public string Descripcion { get; set; } = null!;

    public int? IdIndkmscargado { get; set; }

    public int? IdIndkmsvacio { get; set; }

    public int? IdIndtoneladas { get; set; }

    public decimal? Toneladas { get; set; }

    public int? IdDescsbsector { get; set; }

    public virtual TraficoSector? IdDescsbsectorNavigation { get; set; }

    public virtual PresupIndicador? IdIndkmscargadoNavigation { get; set; }

    public virtual PresupIndicador? IdIndkmsvacioNavigation { get; set; }

    public virtual PresupIndicador? IdIndtoneladasNavigation { get; set; }

    public virtual TraficoSector? IdSectorNavigation { get; set; }

    public virtual ICollection<PresupGastosSector> PresupGastosSectors { get; set; } = new List<PresupGastosSector>();

    public virtual ICollection<PresupIngresosSector> PresupIngresosSectors { get; set; } = new List<PresupIngresosSector>();

    public virtual ICollection<PresupRutasSector> PresupRutasSectors { get; set; } = new List<PresupRutasSector>();
}
