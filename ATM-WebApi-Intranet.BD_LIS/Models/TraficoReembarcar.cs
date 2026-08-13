using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoReembarcar
{
    public int IdArea { get; set; }

    public int NoGuia { get; set; }

    public int Viaje1 { get; set; }

    public int Viaje2 { get; set; }

    public int KmsRuta1 { get; set; }

    public int KmsRuta2 { get; set; }

    public int IdAreaguia { get; set; }

    public int? IdAreaviaje1 { get; set; }

    public int? IdAreaviaje2 { get; set; }
}
