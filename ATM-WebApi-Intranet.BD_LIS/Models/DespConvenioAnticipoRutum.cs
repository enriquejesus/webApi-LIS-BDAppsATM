using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespConvenioAnticipoRutum
{
    public int IdConvenio { get; set; }

    public string IdModifico { get; set; } = null!;

    public DateTime FechaIngreso { get; set; }

    public string IdIngreso { get; set; } = null!;

    public DateTime FechaModifico { get; set; }

    public int IdConvanticipo { get; set; }

    public int IdTipoRuta { get; set; }

    public int IdRuta { get; set; }

    public int IdTipoUnidad { get; set; }

    public int Orden { get; set; }

    public int NoEjes { get; set; }

    public decimal LtsMaxCombustible { get; set; }

    public decimal MontoMaxAnticipo { get; set; }

    public virtual DespConvenioAnticipo IdConvanticipoNavigation { get; set; } = null!;

    public virtual TraficoRutum IdRutaNavigation { get; set; } = null!;

    public virtual TraficoTipoRutum IdTipoRutaNavigation { get; set; } = null!;

    public virtual MttoTiposUnidade IdTipoUnidadNavigation { get; set; } = null!;

    public virtual ICollection<TraficoConvenioCombustible> TraficoConvenioCombustibles { get; set; } = new List<TraficoConvenioCombustible>();
}
