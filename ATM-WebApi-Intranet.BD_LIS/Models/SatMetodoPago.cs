using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class SatMetodoPago
{
    public int IdMetodoPago { get; set; }

    public string Clave { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public bool Activo { get; set; }

    public virtual ICollection<ConsCliente> ConsClientes { get; set; } = new List<ConsCliente>();

    public virtual ICollection<FiscalCliente> FiscalClientes { get; set; } = new List<FiscalCliente>();

    public virtual ICollection<TraficoGuiaAdicionale> TraficoGuiaAdicionales { get; set; } = new List<TraficoGuiaAdicionale>();
}
