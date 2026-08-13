using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DiarioAtmRuta
{
    public string DescTipoRuta { get; set; } = null!;

    public int NoRuta { get; set; }

    public string Ruta { get; set; } = null!;

    public int KmsRuta { get; set; }

    public int KmsManual { get; set; }

    public decimal? MaxAnticipo { get; set; }

    public decimal? MaxValeLtsCombustible { get; set; }
}
