using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class VwAtmEficienciaCliente
{
    public int NoViaje { get; set; }

    public int IdCliente { get; set; }

    public double? HrsEsperaCarga { get; set; }

    public double? HrsManiobraCarga { get; set; }

    public double? HrsEsperaDestino { get; set; }

    public double? HrsManiobraDescarga { get; set; }
}
