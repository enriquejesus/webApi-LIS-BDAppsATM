using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoTipoRutum
{
    public int IdTipoRuta { get; set; }

    public string DescTipoRuta { get; set; } = null!;

    public string? CatRend { get; set; }

    public int IdOperacion { get; set; }

    public int? KClasificacionContable { get; set; }

    public virtual ICollection<DespConvenioAnticipoRutum> DespConvenioAnticipoRuta { get; set; } = new List<DespConvenioAnticipoRutum>();

    public virtual ICollection<TraficoRutum> TraficoRuta { get; set; } = new List<TraficoRutum>();

    public virtual ICollection<TraficoSalario> TraficoSalarios { get; set; } = new List<TraficoSalario>();
}
