using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoRenglonGuiaUbicacione
{
    public int IdUbicacion { get; set; }

    public int NoGuia { get; set; }

    public int IdArea { get; set; }

    public int Consecutivo { get; set; }

    public int IdClienteOrigen { get; set; }

    public int IdClienteDestino { get; set; }

    public DateTime? FechaInicio { get; set; }

    public DateTime? FechaLlegada { get; set; }

    public decimal Kms { get; set; }

    public string ClaveOr { get; set; } = null!;

    public string ClaveDe { get; set; } = null!;

    public virtual ICollection<TraficoRenglonGuium> TraficoRenglonGuia { get; set; } = new List<TraficoRenglonGuium>();
}
