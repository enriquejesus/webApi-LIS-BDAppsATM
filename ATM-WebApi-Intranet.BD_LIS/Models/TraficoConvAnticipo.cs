using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoConvAnticipo
{
    public int IdConvanticipo { get; set; }

    public int IdArea { get; set; }

    public int IdRuta { get; set; }

    public int? NoEjes { get; set; }

    public int? IdTipoMotor { get; set; }

    public int CuentaNoEjes { get; set; }

    public int CuentaTipoMotor { get; set; }

    public decimal ImporteAnticipomax { get; set; }

    public decimal MontoAnticipoIva { get; set; }

    public decimal MontoAnticipo { get; set; }

    public int SegundoOperador { get; set; }

    public virtual ICollection<TraficoConvAnticipoDet> TraficoConvAnticipoDets { get; set; } = new List<TraficoConvAnticipoDet>();
}
