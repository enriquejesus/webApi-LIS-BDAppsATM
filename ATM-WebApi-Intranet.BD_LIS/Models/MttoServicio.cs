using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class MttoServicio
{
    public string IdServicio { get; set; } = null!;

    public string? Nombre { get; set; }

    public string? Descripcion { get; set; }

    public decimal? KmsHrs { get; set; }

    public decimal? Costo { get; set; }

    public string? TipoMedida { get; set; }

    public string? TipoMtto { get; set; }

    public string? NombreCorto { get; set; }

    public int? Tiempo { get; set; }

    public string? Reprogramable { get; set; }

    public string? TipoCalculo { get; set; }

    public decimal? Duracion { get; set; }

    public string Archivo { get; set; } = null!;

    public virtual ICollection<MttoCicloServicio> MttoCicloServicios { get; set; } = new List<MttoCicloServicio>();

    public virtual ICollection<MttoHistogramaDetalle> MttoHistogramaDetalles { get; set; } = new List<MttoHistogramaDetalle>();

    public virtual ICollection<MttoIteracionesServicio> MttoIteracionesServicios { get; set; } = new List<MttoIteracionesServicio>();

    public virtual ICollection<MttoSerEntreSer> MttoSerEntreSers { get; set; } = new List<MttoSerEntreSer>();

    public virtual ICollection<MttoServiciosTarea> MttoServiciosTareas { get; set; } = new List<MttoServiciosTarea>();
}
