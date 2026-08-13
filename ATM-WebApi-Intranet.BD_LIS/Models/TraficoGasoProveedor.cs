using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoGasoProveedor
{
    public int IdGas { get; set; }

    public string Nombre { get; set; } = null!;

    public string IdIngreso { get; set; } = null!;

    public DateTime? FechaIngreso { get; set; }

    public virtual SeguridadUsuario IdIngresoNavigation { get; set; } = null!;

    public virtual ICollection<TraficoGasoRutum> TraficoGasoRuta { get; set; } = new List<TraficoGasoRutum>();
}
