using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class GeneralSubfamilia
{
    public int IdArticulo { get; set; }

    public int IdFamilia { get; set; }

    public int IdSubfamilia { get; set; }

    public string Descripcion { get; set; } = null!;

    public string? IdComprador { get; set; }

    public string? CveFamilia { get; set; }

    public string? CveGrupo { get; set; }

    public virtual ICollection<ComprasInsumo> ComprasInsumos { get; set; } = new List<ComprasInsumo>();

    public virtual GeneralFamilia GeneralFamilia { get; set; } = null!;

    public virtual ICollection<MttoActividad> MttoActividads { get; set; } = new List<MttoActividad>();

    public virtual ICollection<MttoComponente> MttoComponentes { get; set; } = new List<MttoComponente>();
}
