using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class Ventana
{
    public int IdVentana { get; set; }

    public int VentanaQuery { get; set; }

    public string Descripcion { get; set; } = null!;

    public int TipoConfigurador { get; set; }

    public string Dfrom { get; set; } = null!;

    public string Dwhere { get; set; } = null!;

    public string Dorderby { get; set; } = null!;

    public string? Alarmas { get; set; }

    public int Afectar { get; set; }

    public virtual ICollection<AlarmaEnvio> AlarmaEnvios { get; set; } = new List<AlarmaEnvio>();

    public virtual ICollection<FiltroPantalla> FiltroPantallas { get; set; } = new List<FiltroPantalla>();

    public virtual ICollection<Tooltip> Tooltips { get; set; } = new List<Tooltip>();

    public virtual ICollection<VentanaColumna> VentanaColumnas { get; set; } = new List<VentanaColumna>();

    public virtual ICollection<VentanaFiltroalarma> VentanaFiltroalarmas { get; set; } = new List<VentanaFiltroalarma>();

    public virtual ICollection<Vistum> Vista { get; set; } = new List<Vistum>();

    public virtual ICollection<Video> IdVideos { get; set; } = new List<Video>();
}
