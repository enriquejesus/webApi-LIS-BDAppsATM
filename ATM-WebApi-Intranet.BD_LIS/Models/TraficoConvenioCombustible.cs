using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoConvenioCombustible
{
    public int IdCliente { get; set; }

    public int IdConvenio { get; set; }

    public int IdConvenioAnticipo { get; set; }

    public int IdConvenioAnticipoRuta { get; set; }

    public int? IdProveedor { get; set; }

    public int? LtsCombustible { get; set; }

    public virtual DespConvenioAnticipo IdConvenioAnticipoNavigation { get; set; } = null!;

    public virtual DespConvenioAnticipoRutum IdConvenioAnticipoRutaNavigation { get; set; } = null!;

    public virtual TraficoProveedor? IdProveedorNavigation { get; set; }
}
