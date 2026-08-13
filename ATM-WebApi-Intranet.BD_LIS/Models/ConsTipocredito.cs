using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ConsTipocredito
{
    public int IdTipocredito { get; set; }

    public string Nombre { get; set; } = null!;

    public virtual ICollection<ConsCliente> ConsClientes { get; set; } = new List<ConsCliente>();

    public virtual ICollection<ConsFactura> ConsFacturas { get; set; } = new List<ConsFactura>();
}
