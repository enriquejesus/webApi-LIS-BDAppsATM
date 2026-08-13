using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class MttoTarea
{
    public int IdTarea { get; set; }

    public string IdComponente { get; set; } = null!;

    public int IdAccion { get; set; }

    public decimal? Duracion { get; set; }

    public decimal? CostoInsumos { get; set; }

    public decimal? CostoManoObra { get; set; }

    public int DiasGarantia { get; set; }

    public string NombreArchivo { get; set; } = null!;

    public decimal Destajo { get; set; }

    public virtual MttoAccione IdAccionNavigation { get; set; } = null!;

    public virtual MttoComponente IdComponenteNavigation { get; set; } = null!;

    public virtual ICollection<MttoServiciosTarea> MttoServiciosTareas { get; set; } = new List<MttoServiciosTarea>();

    public virtual ICollection<MttoTareasCategoria> MttoTareasCategoria { get; set; } = new List<MttoTareasCategoria>();

    public virtual ICollection<MttoTareasInsumo> MttoTareasInsumos { get; set; } = new List<MttoTareasInsumo>();
}
