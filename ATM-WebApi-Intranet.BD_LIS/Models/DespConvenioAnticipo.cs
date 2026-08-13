using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespConvenioAnticipo
{
    public int IdConvanticipo { get; set; }

    public string Descripcion { get; set; } = null!;

    public string Status { get; set; } = null!;

    public string IdModifico { get; set; } = null!;

    public DateTime FechaIngreso { get; set; }

    public string IdIngreso { get; set; } = null!;

    public DateTime FechaModifico { get; set; }

    public string Observaciones { get; set; } = null!;

    public virtual ICollection<DespConvenioAnticipoRutum> DespConvenioAnticipoRuta { get; set; } = new List<DespConvenioAnticipoRutum>();

    public virtual ICollection<DespConvenioAnticipodet> DespConvenioAnticipodets { get; set; } = new List<DespConvenioAnticipodet>();

    public virtual SeguridadUsuario IdIngresoNavigation { get; set; } = null!;

    public virtual SeguridadUsuario IdModificoNavigation { get; set; } = null!;

    public virtual ICollection<TraficoConvenioCombustible> TraficoConvenioCombustibles { get; set; } = new List<TraficoConvenioCombustible>();
}
