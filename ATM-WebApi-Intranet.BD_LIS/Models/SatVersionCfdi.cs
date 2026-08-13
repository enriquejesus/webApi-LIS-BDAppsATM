using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class SatVersionCfdi
{
    public int IdVersion { get; set; }

    public string NumVersion { get; set; } = null!;

    public string StatusVersion { get; set; } = null!;

    public virtual ICollection<FiscalClienteMetodoPago> FiscalClienteMetodoPagos { get; set; } = new List<FiscalClienteMetodoPago>();

    public virtual ICollection<TraficoSerieGuium> TraficoSerieGuia { get; set; } = new List<TraficoSerieGuium>();

    public virtual ICollection<TraficoSeries> TraficoSeries { get; set; } = new List<TraficoSeries>();
}
