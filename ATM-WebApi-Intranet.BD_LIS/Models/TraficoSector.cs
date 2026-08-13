using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoSector
{
    public int IdSector { get; set; }

    public string Descripcion { get; set; } = null!;

    public int? Tipo { get; set; }

    public virtual ICollection<TraficoSubsector> TraficoSubsectorIdDescsbsectorNavigations { get; set; } = new List<TraficoSubsector>();

    public virtual ICollection<TraficoSubsector> TraficoSubsectorIdSectorNavigations { get; set; } = new List<TraficoSubsector>();

    public virtual ICollection<PresupArmado> IdArmados { get; set; } = new List<PresupArmado>();
}
