using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class AtmViajesRuta
{
    public int NoViaje { get; set; }

    public int IdRuta { get; set; }

    public string DescRuta { get; set; } = null!;

    public int IdTipoRuta { get; set; }

    public string DescTipoRuta { get; set; } = null!;

    public DateTime? FechaRealViaje { get; set; }

    public string? IdRemolque1 { get; set; }

    public string? IdRemolque2 { get; set; }

    public string? IdUnidad { get; set; }

    public string Origen { get; set; } = null!;

    public string Destino { get; set; } = null!;

    public int KmsRuta { get; set; }

    public int KmsManual { get; set; }

    public decimal? MaxAnticipo { get; set; }

    public decimal? MaxValeLtsCombustible { get; set; }
}
