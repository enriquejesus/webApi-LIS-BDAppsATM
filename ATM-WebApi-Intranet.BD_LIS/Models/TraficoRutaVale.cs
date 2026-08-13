using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoRutaVale
{
    public int Consecutivo { get; set; }

    public int? IdRuta { get; set; }

    public int? IdTipoMotor { get; set; }

    public int? NoEjesViaje { get; set; }

    public string? Estatus { get; set; }

    public string? Observaciones { get; set; }

    public virtual TraficoRutum? IdRutaNavigation { get; set; }

    public virtual TraficoMotor? IdTipoMotorNavigation { get; set; }

    public virtual ICollection<TraficoRutaValesdet> TraficoRutaValesdets { get; set; } = new List<TraficoRutaValesdet>();
}
