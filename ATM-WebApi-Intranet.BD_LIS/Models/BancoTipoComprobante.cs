using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class BancoTipoComprobante
{
    public int IdTipoCompro { get; set; }

    public string Descripcion { get; set; } = null!;

    public virtual ICollection<BancoEnvioComprobante> BancoEnvioComprobantes { get; set; } = new List<BancoEnvioComprobante>();
}
