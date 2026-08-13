using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TlocalTipocarga
{
    public int IdTipocarga { get; set; }

    public string Descripcion { get; set; } = null!;

    public virtual ICollection<TlocalSolicitud> TlocalSolicituds { get; set; } = new List<TlocalSolicitud>();

    public virtual ICollection<TlocalTarifaDetalle> TlocalTarifaDetalles { get; set; } = new List<TlocalTarifaDetalle>();
}
