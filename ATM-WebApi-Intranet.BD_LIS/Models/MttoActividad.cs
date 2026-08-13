using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class MttoActividad
{
    public string IdActividad { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    public decimal? Duracion { get; set; }

    public decimal? CostoInsumos { get; set; }

    public decimal? CostoManoObra { get; set; }

    public string? TipoActividad { get; set; }

    public int? IdTaller { get; set; }

    public int IdFamilia { get; set; }

    public int IdArticulo { get; set; }

    public int IdSubfamilia { get; set; }

    public string? TipoMtto { get; set; }

    public string? Express { get; set; }

    public int? TipoUnidad { get; set; }

    public string? Seccion { get; set; }

    public string? IdIngreso { get; set; }

    public DateTime? FechaEdoDoc { get; set; }

    public int Actmaestra { get; set; }

    public int Estatus { get; set; }

    public string? IdComponente { get; set; }

    public string? DescripcionComponente { get; set; }

    public virtual GeneralSubfamilia GeneralSubfamilia { get; set; } = null!;

    public virtual ICollection<MttoActividadCategorium> MttoActividadCategoria { get; set; } = new List<MttoActividadCategorium>();

    public virtual ICollection<MttoActividadIndice> MttoActividadIndices { get; set; } = new List<MttoActividadIndice>();

    public virtual ICollection<MttoActividadOrden> MttoActividadOrdens { get; set; } = new List<MttoActividadOrden>();

    public virtual ICollection<MttoActividadServicio> MttoActividadServicios { get; set; } = new List<MttoActividadServicio>();

    public virtual ICollection<MttoInsumosActividad> MttoInsumosActividads { get; set; } = new List<MttoInsumosActividad>();

    public virtual ICollection<MttoActividad> IdActividads { get; set; } = new List<MttoActividad>();

    public virtual ICollection<MttoActividad> IdSubactividads { get; set; } = new List<MttoActividad>();
}
