using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespSeguimiento
{
    public int IdSeguimiento { get; set; }

    public string NombreCorto { get; set; } = null!;

    public string? Descripcion { get; set; }

    public string Status { get; set; } = null!;

    public int IdTipoSeg { get; set; }

    public int ConSeguimiento { get; set; }

    public string Opcionacciones1 { get; set; } = null!;

    public string Opcionacciones2 { get; set; } = null!;

    public string Opcionacciones3 { get; set; } = null!;

    public string Opcionacciones4 { get; set; } = null!;

    public string Opcionacciones5 { get; set; } = null!;

    public int IdTipoOperacion { get; set; }

    public virtual ICollection<DespAsignacion> DespAsignacions { get; set; } = new List<DespAsignacion>();

    public virtual ICollection<DespRegistroEntsalTiposeg> DespRegistroEntsalTiposegs { get; set; } = new List<DespRegistroEntsalTiposeg>();

    public virtual ICollection<DespSeguimientoAsignacion> DespSeguimientoAsignacions { get; set; } = new List<DespSeguimientoAsignacion>();

    public virtual DespTipooperacion IdTipoOperacionNavigation { get; set; } = null!;

    public virtual DespTiposeg IdTipoSegNavigation { get; set; } = null!;

    public virtual ICollection<TraficoViajeTiposervicio> TraficoViajeTiposervicios { get; set; } = new List<TraficoViajeTiposervicio>();
}
