using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoSistemaPuntuacion
{
    public int IdArea { get; set; }

    public int Renglon { get; set; }

    public int IdCategoria { get; set; }

    public decimal PuntosMinimo { get; set; }

    public decimal PuntosMaximo { get; set; }

    public decimal Porcentaje { get; set; }

    public decimal MontoAcumulado { get; set; }
}
