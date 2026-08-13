using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class MttoRendigastmp
{
    public string IdUnidad { get; set; } = null!;

    public DateTime Fecha { get; set; }

    public int Kms { get; set; }

    public string Modelo { get; set; } = null!;

    public string Marca { get; set; } = null!;

    public string Tipo { get; set; } = null!;

    public string? Referencia { get; set; }

    public decimal? ConsumoCombustible { get; set; }

    public decimal? PrecioCombustible { get; set; }

    public int? IdAreaDestino { get; set; }

    public int? IdDeptoDestino { get; set; }

    public decimal? KmsAcumulados { get; set; }

    public decimal? KmsRecorridos { get; set; }

    public decimal HrsAcumuladas { get; set; }

    public decimal HrsTrabajadas { get; set; }

    public decimal Hrs { get; set; }

    public string KmsHrs { get; set; } = null!;
}
