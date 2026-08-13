using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class SatMonedum
{
    public int IdMoneda { get; set; }

    public string Clave { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public decimal PorcentajeVariacion { get; set; }

    public bool Activo { get; set; }
}
