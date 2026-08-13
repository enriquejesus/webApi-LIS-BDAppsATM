using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DiarioRuta
{
    public int IdRuta { get; set; }

    public string DescRuta { get; set; } = null!;

    public int KmsRuta { get; set; }

    public int KmsManual { get; set; }

    public string Origen { get; set; } = null!;

    public string Destino { get; set; } = null!;

    public string? Activa { get; set; }

    public decimal? MaxAnticipo { get; set; }

    public decimal? MaxValeLtsCombustible { get; set; }

    public string DescTipoRuta { get; set; } = null!;
}
