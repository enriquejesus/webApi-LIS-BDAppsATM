using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class Vistum
{
    public int IdVista { get; set; }

    public int IdVentana { get; set; }

    public string Nombre { get; set; } = null!;

    public int IdSeguimiento { get; set; }

    public virtual ICollection<AlarmaEnvio> AlarmaEnvios { get; set; } = new List<AlarmaEnvio>();

    public virtual Ventana IdVentanaNavigation { get; set; } = null!;

    public virtual ICollection<VistaConsultadet> VistaConsultadets { get; set; } = new List<VistaConsultadet>();

    public virtual ICollection<VistaQuery> VistaQueries { get; set; } = new List<VistaQuery>();
}
