using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoOperacionSueldo
{
    public int IdOperacion { get; set; }

    public string Descripcion { get; set; } = null!;

    public int NoEjes { get; set; }

    public decimal CargaMaxima { get; set; }
}
