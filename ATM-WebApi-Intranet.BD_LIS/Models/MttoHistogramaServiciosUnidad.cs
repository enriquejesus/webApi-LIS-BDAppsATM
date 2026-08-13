using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class MttoHistogramaServiciosUnidad
{
    public int IdHistograma { get; set; }

    public decimal FrecuenciaUsoEstimada { get; set; }

    public decimal? FrecuenciaUsoReal { get; set; }

    public DateTime FechaEstimada { get; set; }

    public DateTime? FechaReal { get; set; }

    public DateTime? FechaFrecuenciaUso { get; set; }

    public DateTime? FechaTiempo { get; set; }

    public int? IdOrden { get; set; }

    public int? IdArea { get; set; }

    public string IdUnidad { get; set; } = null!;

    public int IdIteracion { get; set; }

    public int? Pendiente { get; set; }

    public string? IdCiclo { get; set; }

    public int IdServicio { get; set; }

    public virtual MttoIteracione IdIteracionNavigation { get; set; } = null!;

    public virtual MttoUnidade IdUnidadNavigation { get; set; } = null!;

    public virtual ICollection<MttoHistogramaDetalle> MttoHistogramaDetalles { get; set; } = new List<MttoHistogramaDetalle>();

    public virtual MttoOrden? MttoOrden { get; set; }

    public virtual ICollection<MttoUnidade> MttoUnidadeIdHistogramaSigNavigations { get; set; } = new List<MttoUnidade>();

    public virtual ICollection<MttoUnidade> MttoUnidadeIdHistogramaUltimoNavigations { get; set; } = new List<MttoUnidade>();
}
