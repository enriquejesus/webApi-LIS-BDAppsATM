using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class MttoIteracione
{
    public int IdIteracion { get; set; }

    public string IdCiclo { get; set; } = null!;

    public decimal? FrecuenciaUso { get; set; }

    public decimal? FrecuenciaTiempo { get; set; }

    public int? Secuencia { get; set; }

    public string? NombresServicios { get; set; }

    public string? TipoCalculo { get; set; }

    public virtual ICollection<MttoHistogramaServiciosUnidad> MttoHistogramaServiciosUnidads { get; set; } = new List<MttoHistogramaServiciosUnidad>();

    public virtual ICollection<MttoIteracionesServicio> MttoIteracionesServicios { get; set; } = new List<MttoIteracionesServicio>();
}
